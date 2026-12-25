using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

sealed class MissingReceiverException : IOException
{
    internal MissingReceiverException() : base("Expected exactly one generic 1532:00FD receiver. Found 0.") {}
}
sealed class InactiveJoroException : IOException
{
    internal InactiveJoroException() : base("Wake the Joro or switch to HyperSpeed with F1 + F3.") {}
}

// Windows HID. Keep one verified handle throughout, even if the USB topology changes.
sealed class Receiver : IDisposable
{
    [DllImport("cfgmgr32.dll", CharSet=CharSet.Unicode)]
    static extern int CM_Get_Device_Interface_List_SizeW(out int size, ref Guid cls, string id, int flags);
    [DllImport("cfgmgr32.dll", CharSet=CharSet.Unicode)]
    static extern int CM_Get_Device_Interface_ListW(ref Guid cls, string id, [Out] char[] list, int size, int flags);
    [DllImport("kernel32.dll", CharSet=CharSet.Unicode, SetLastError=true)]
    static extern SafeFileHandle CreateFile(string path, uint access, int share, IntPtr sa, int mode, int flags, IntPtr template);
    [DllImport("hid.dll")] static extern bool HidD_GetPreparsedData(SafeFileHandle h, out IntPtr p);
    [DllImport("hid.dll")] static extern bool HidD_FreePreparsedData(IntPtr p);
    [DllImport("hid.dll")] static extern int HidP_GetCaps(IntPtr p, [Out] ushort[] caps);
    [DllImport("hid.dll")] static extern bool HidD_GetAttributes(SafeFileHandle h, [In,Out] byte[] attr);
    [DllImport("hid.dll", SetLastError=true)] static extern bool HidD_GetFeature(SafeFileHandle h, [In,Out] byte[] b, int size);
    [DllImport("hid.dll", SetLastError=true)] static extern bool HidD_SetFeature(SafeFileHandle h, byte[] b, int size);

    readonly SafeFileHandle handle;
    public void Dispose() { handle.Dispose(); }

    internal static string SelectPath(string[] paths)
    {
        const string prefix = @"\\?\HID#VID_1532&PID_";
        if (paths.Any(s => s.StartsWith(prefix+"02CD&", StringComparison.OrdinalIgnoreCase)))
            throw new IOException("Disconnect the Joro USB cable and try again.");
        var found = paths.Where(s => s.StartsWith(prefix+"00FD&MI_00#", StringComparison.OrdinalIgnoreCase)).ToArray();
        if (found.Length == 0)throw new MissingReceiverException();
        if (found.Length != 1)
            throw new IOException("Expected exactly one generic 1532:00FD receiver. Found " + found.Length + ".");
        return found[0];
    }

    public Receiver()
    {
        var cls = new Guid("4d1e55b2-f16f-11cf-88cb-001111000030");
        int size;
        if (CM_Get_Device_Interface_List_SizeW(out size, ref cls, null, 0) != 0 || size < 1)
            throw new IOException("Cannot enumerate present HID interfaces.");
        var list = new char[size];
        if (CM_Get_Device_Interface_ListW(ref cls, null, list, size, 0) != 0)
            throw new IOException("USB device list changed. Retry.");
        var path = SelectPath(new string(list).Split('\0'));
        handle = CreateFile(path, 0, 3, IntPtr.Zero, 3, 0, IntPtr.Zero);
        try {
            var attr = new byte[12];
            attr[0] = 12;
            if (handle.IsInvalid || !HidD_GetAttributes(handle, attr) ||
                BitConverter.ToUInt16(attr,4) != 0x1532 || BitConverter.ToUInt16(attr,6) != 0x00fd)
                throw new IOException("Could not verify the receiver identity.");
            IntPtr p;
            if (!HidD_GetPreparsedData(handle, out p)) throw new IOException("No HID descriptor.");
            try {
                var caps = new ushort[32];
                if (HidP_GetCaps(p,caps) != 0x110000 || caps[0] != 2 || caps[1] != 1 || caps[4] != 91)
                    throw new IOException("Unexpected receiver interface or feature length.");
            } finally { HidD_FreePreparsedData(p); }
        } catch { handle.Dispose(); throw; }
    }

    public byte[] Exchange(byte[] request)
    {
        if (!HidD_SetFeature(handle, request, 91)) throw new IOException("HID request failed. Close other pairing utilities.");
        Thread.Sleep(80);
        var response = new byte[91];
        if (!HidD_GetFeature(handle, response, 91)) throw new IOException("No HID response. Check receiver status before retrying.");
        return response;
    }
}

static class Protocol
{
    internal const byte Slots=0xbf, Start=0x46, Scan=0xc6, Enroll=0x41;
    internal const byte Level=0x80, Charging=0x84;
    internal static byte Checksum(byte[] b)
    {
        byte sum=0;
        for (int i=3; i<=88; i++) sum ^= b[i];
        return sum;
    }

    internal static byte[] Request(byte cmd)
    {
        var b = new byte[91];
        b[2] = (byte)(cmd == Slots ? 0x1f : 0x9f);
        b[8] = cmd;
        switch (cmd) {
            case Slots: b[6]=49; break;
            case Level:
            case Charging: b[6]=2; b[7]=7; break;
            case Start: b[6]=1; b[9]=1; break;
            case Scan: b[6]=16; break;
            case Enroll: b[6]=3; b[9]=1; b[10]=2; b[11]=0xda; break;
            default: throw new InvalidDataException("Unsupported command.");
        }
        b[89]=Checksum(b);
        return b;
    }

    static byte[] Ask(Func<byte[],byte[]> exchange, byte cmd)
    {
        byte[] q=Request(cmd), r=exchange((byte[])q.Clone());
        if (r==null || r.Length!=91 || r[0]!=0 || r[1]!=2 || r[89]!=Checksum(r) ||
            !r.Skip(2).Take(7).SequenceEqual(q.Skip(2).Take(7)))
            throw new InvalidDataException("Invalid reply for command "+cmd.ToString("X2")+". Stop and check status.");
        return r.Skip(9).Take(q[6]).ToArray();
    }

    static bool Begins(byte[] data, params byte[] prefix)
    {
        return data.Take(prefix.Length).SequenceEqual(prefix);
    }
    static bool Active(byte[] s) { return Begins(s,2,0,0,0xfd,1,2,0xda,0); }
    static bool Empty(byte[] s) { return Begins(s,2,0,0,0xfd,0,255,255,0); }

    internal static string Battery(Func<byte[],byte[]> exchange)
    {
        int percent;
        bool charging;
        return Battery(exchange,out percent,out charging);
    }

    static string Battery(Func<byte[],byte[]> exchange,out int percent,out bool plugged)
    {
        if (!Active(Ask(exchange,Slots)))
            throw new InvalidDataException("No active Joro. Wake it on HyperSpeed and retry.");
        var level=Ask(exchange,Level);
        var charging=Ask(exchange,Charging);
        if (level[0]!=0 || charging[0]!=0 || charging[1]>1)
            throw new InvalidDataException("Unrecognized battery data.");
        if (!Active(Ask(exchange,Slots)))
            throw new InvalidDataException("Joro disconnected during query.");
        percent=(level[1]*100+127)/255;
        plugged=charging[1]==1;
        return "Joro battery estimate: "+percent+"% (raw "+level[1]+"/255), "+
               (charging[1]==1 ? "charging." : "not charging.");
    }

    // Separate from Ask: two observed getters return a different length from the request.
    static byte[] ReadInfo(Func<byte[],byte[]> exchange, byte cls, byte cmd,
                           byte requestLength, byte responseLength, params byte[] selector)
    {
        var q=new byte[91];
        q[2]=0x9f; q[6]=requestLength; q[7]=cls; q[8]=cmd;
        selector.CopyTo(q,9);
        q[89]=Checksum(q);
        var r=exchange((byte[])q.Clone());
        if(cls==0x0f && cmd==0x82 && r!=null && r.Length==91 && r[6]==6 && r[11]==3 && r[14]==0)
            responseLength=6;
        q[6]=responseLength;
        if (r==null || r.Length!=91 || r[0]!=0 || r[1]!=2 || r[89]!=Checksum(r) ||
            !r.Skip(2).Take(7+selector.Length).SequenceEqual(q.Skip(2).Take(7+selector.Length)))
            throw new InvalidDataException("Invalid info reply for "+cls.ToString("X2")+"/"+cmd.ToString("X2")+".");
        return r.Skip(9).Take(responseLength).ToArray();
    }

    internal sealed class Snapshot
    {
        internal int BatteryPercent, IdleSeconds, Light, Profile;
        internal bool ShowLighting { get { return Profile==-1 || (Profile>=1 && Profile<=5); } }
        internal bool Charging, OneK, Reduced;
        internal void DecodePolling(byte[] legacy, byte[] extended)
        {
            bool known = legacy!=null && extended!=null && legacy[0]==1 && extended[0]==0;
            OneK = known && extended[1]==8;
            Reduced = known && extended[1]==0x20;
        }
        internal string Details, Effect;
    }

    static string ReadEffect(Func<byte[],byte[]> exchange,byte profile)
    {
        byte[] data;
        try { data=ReadInfo(exchange,0x0f,0x82,3,9,profile,5); }
        catch(InvalidDataException) { return "Unavailable"; }
        switch(data[2]){
            case 0:return "Off";
            case 1:return "Static";
            case 2:return "Breathing";
            case 3:return "Spectrum cycling";
            default:return "Unknown ("+data[2].ToString("X2")+")";
        }
    }

    // Only dashboard getters use retries. Never resend a pairing transaction.
    static T RetryRead<T>(Func<T> read)
    {
        for(int i=0;;i++) {
            try { return read(); }
            catch(InvalidDataException) {
                if(i>=2)throw;
                Thread.Sleep(110);
            }
        }
    }

    static byte[] OptionalRead(Func<byte[]> read)
    {
        try { return RetryRead(read); }
        catch(InvalidDataException) { return null; }
    }

    static void RequireActive(Func<byte[],byte[]> exchange)
    {
        var slots=RetryRead(()=>Ask(exchange,Slots));
        if(Begins(slots,2,0,0,0xfd,0,2,0xda,0) || Empty(slots))
            throw new InactiveJoroException();
        if(!Active(slots))throw new InvalidDataException("Unexpected receiver slot data.");
    }

    internal static string ProfileColor(int number)
    {
        switch(number){
            case 1:return "White";
            case 2:return "Red";
            case 3:return "Green";
            case 4:return "Blue";
            case 5:return "Cyan";
            default:return "Unknown";
        }
    }

    internal static Snapshot TrackLive(Func<byte[],byte[]> exchange, int profile, bool checkProfile, int idleSeconds=-1)
    {
        RequireActive(exchange);
        var live=new Snapshot { Light=-1, Profile=profile, IdleSeconds=idleSeconds };
        if(checkProfile){
            // A single optional read. Retry on the next profile interval.
            try { live.Profile=ReadInfo(exchange,5,0x84,1,1)[0]; }
            catch(InvalidDataException){ live.Profile=-1; }
            if(live.Profile>=1 && live.Profile<=5 && (live.Profile!=profile || idleSeconds<0)){
                // Read the device timer again. No profile selector is known for 07/83.
                try {
                    var idle=ReadInfo(exchange,7,0x83,2,2);
                    live.IdleSeconds=idle[0]*256+idle[1];
                } catch(InvalidDataException){ live.IdleSeconds=-1; }
            }
        }
        live.DecodePolling(OptionalRead(()=>ReadInfo(exchange,0,0x85,1,1)),
                           OptionalRead(()=>ReadInfo(exchange,0,0xc0,1,2)));
        if(live.ShowLighting){
            ReadLighting(exchange,live);
        }
        RequireActive(exchange);
        return live;
    }

    static void ReadLighting(Func<byte[],byte[]> exchange,Snapshot s)
    {
        byte selector=(byte)(s.Profile==-1?1:s.Profile);
        var light=OptionalRead(()=>ReadInfo(exchange,0x0f,0x84,3,3,selector,5));
        if(light!=null)s.Light=light[2];
        s.Effect=ReadEffect(exchange,selector);
    }

    internal static int TrackLight(Func<byte[],byte[]> exchange)
    {
        RequireActive(exchange);
        // This standalone check uses profile 1. Keep the optional
        // profile-detection request out of the tracking loop.
        var light=RetryRead(()=>ReadInfo(exchange,0x0f,0x84,3,3,1,5));
        RequireActive(exchange);
        return light[2];
    }

    internal static Snapshot Dashboard(Func<byte[],byte[]> exchange)
    {
        RequireActive(exchange);
        try { return ReadSnapshot(exchange); }
        catch(InvalidDataException) { RequireActive(exchange); }
        // A rejected optional field must never invalidate unrelated readings.
        var s=new Snapshot { BatteryPercent=-1, IdleSeconds=-1, Light=-1, Profile=-1 };
        var battery=OptionalRead(()=>Ask(exchange,Level));
        var charging=OptionalRead(()=>Ask(exchange,Charging));
        if(battery!=null && battery[0]==0)s.BatteryPercent=(battery[1]*100+127)/255;
        s.Charging=charging!=null && charging[0]==0 && charging[1]==1;
        var rate=OptionalRead(()=>ReadInfo(exchange,0,0x85,1,1));
        var rate2=OptionalRead(()=>ReadInfo(exchange,0,0xc0,1,2));
        s.DecodePolling(rate,rate2);
        var idle=OptionalRead(()=>ReadInfo(exchange,7,0x83,2,2));
        if(idle!=null)s.IdleSeconds=idle[0]*256+idle[1];
        var profile=OptionalRead(()=>ReadInfo(exchange,5,0x84,1,1));
        if(profile!=null)s.Profile=profile[0];
        if(s.ShowLighting)ReadLighting(exchange,s);
        RequireActive(exchange);
        s.Details="Partial snapshot. Some queries failed validation. Only verified fields are displayed. "+
            "Refresh to retry all details. Active profile: "+(s.Profile<0?"unknown":s.Profile.ToString());
        return s;
    }

    internal static string Info(Func<byte[],byte[]> exchange)
    {
        return ReadSnapshot(exchange).Details;
    }

    internal static Snapshot ReadSnapshot(Func<byte[],byte[]> exchange)
    {
        var snapshot=new Snapshot();
        string battery=Battery(exchange,out snapshot.BatteryPercent,out snapshot.Charging);
        var fw=ReadInfo(exchange,0,0x81,2,2);
        var rate=ReadInfo(exchange,0,0x85,1,1);
        var rate2=ReadInfo(exchange,0,0xc0,1,2);
        var idle=ReadInfo(exchange,7,0x83,2,2);
        var threshold=ReadInfo(exchange,7,0x81,1,1);
        var profile=ReadInfo(exchange,5,0x84,1,1);
        if(profile[0]<1 || profile[0]>5)throw new InvalidDataException("Unrecognized profile.");
        var light=ReadInfo(exchange,0x0f,0x84,3,3,profile[0],5);
        var game=ReadInfo(exchange,3,0x80,3,3,1,8);
        var mode=ReadInfo(exchange,0,0x84,2,1);
        var layout=ReadInfo(exchange,0,0x86,2,2);
        snapshot.Effect=ReadEffect(exchange,profile[0]);
        if (!Active(Ask(exchange,Slots)))
            throw new InvalidDataException("Joro disconnected during query.");
        int seconds=idle[0]*256+idle[1];
        snapshot.DecodePolling(rate,rate2);
        snapshot.IdleSeconds=seconds;
        snapshot.Light=light[2];
        snapshot.Profile=profile[0];
        snapshot.Details=string.Join(Environment.NewLine,new[]{
            "Joro 02DA on 1532:00FD (experimental readout)",
            battery,
            "Firmware response: "+fw[0]+"."+fw[1].ToString("D2")+" (major.minor)",
            "Reported polling setting: "+(snapshot.OneK?"1000 Hz":snapshot.Reduced?
                "reduced, consistent with power saving":"unverified")+" (codes "+
                BitConverter.ToString(rate)+" / "+BitConverter.ToString(rate2)+")",
            "Sleep interval: "+seconds+" seconds"+(seconds%60==0?" ("+seconds/60+" min)":"")+" (enable state unknown)",
            "Low battery threshold: raw "+threshold[0]+"/255",
            "Profile query: "+BitConverter.ToString(profile)+" ("+ProfileColor(profile[0])+")",
            "Backlight setting: "+light[2]+"/255",
            "Lighting effect: "+snapshot.Effect,
            "Profile 1 game LED flag: "+game[2],
            "Device mode: "+(mode[0]==0?"likely normal":mode[0]==3?"likely driver":"unknown")+
                " (code "+BitConverter.ToString(mode)+")",
            "Physical layout: "+(layout[0]==1?"US English (en_US)":"unmapped")+
                " (code "+layout[0].ToString("X2")+")",
            "Edition: "+(layout[1]==0?"possibly black":"unmapped")+
                " (code "+layout[1].ToString("X2")+", raw layout "+BitConverter.ToString(layout)+")"
        });
        return snapshot;
    }

    internal static string Run(Func<byte[],byte[]> exchange, bool pair, Func<bool> confirm,
                               Action<int> wait, Action<string> log)
    {
        byte[] s=Ask(exchange,Slots);
        if (Active(s)) return "Joro active on 1532:00FD. No changes needed.";
        if (!Empty(s)) throw new InvalidDataException("Slot occupied or unfamiliar. Wake the keyboard and check its mode. No overwrite.");
        if (!pair) return "Generic receiver found. Second slot empty.";
        if (!confirm()) return "Cancelled.";
        if (!Empty(Ask(exchange,Slots))) throw new InvalidDataException("Receiver state changed.");
        for (int round=1; round<=4; round++) {
            if (!Begins(Ask(exchange,Start),1)) throw new InvalidDataException("Discovery refused.");
            log("Scan "+round+"/4. Hold F1 + F3 together for 3 seconds NOW.");
            for (int i=0;i<32;i++) {
                byte[] d=Ask(exchange,Scan);
                if (d[0]==2) break; // The last candidate can remain cached after expiry.
                if (Begins(d,1,1,2,0xda,1,0,0,0)) {
                    if (!Begins(Ask(exchange,Enroll),1,2,0xda))
                        throw new InvalidDataException("Unexpected enrollment reply. Check status.");
                    for (int j=0;j<10;j++) {
                        wait(500);
                        s=Ask(exchange,Slots);
                        if (Active(s)) return "Joro active. Verify typing with PC Bluetooth off and USB cable detached.";
                        if (!Empty(s)) break;
                    }
                    throw new IOException("Enrollment unconfirmed. Check status before retrying.");
                }
                if (!Begins(d,1,0)) throw new InvalidDataException("Unexpected wireless candidate. Stopped.");
                wait(300);
            }
        }
        throw new IOException("No live Joro found. Move it closer and retry.");
    }
}

static class Program
{
    static bool Confirm()
    {
        Console.WriteLine("Empty slot on 1532:00FD. Pairing stores a wireless connection.");
        Console.WriteLine("Keep only your Joro nearby in wireless mode. Leave its cable out.");
        Console.Write("Type PAIR and press Enter to begin, or press Enter to cancel: ");
        return Console.ReadLine()=="PAIR";
    }

    static int Main(string[] args)
    {
        try {
            if (args.Length>1 || (args.Length==1 && args[0]!="status" && args[0]!="pair" && args[0]!="battery" && args[0]!="info"))
                throw new ArgumentException("Use status, battery, info or pair.");
            using (var gate=new Mutex(false, @"Local\JoroHyperSpeed00FD")) {
                if (!gate.WaitOne(0)) throw new IOException("Another copy is running.");
                try {
                    using (var r=new Receiver())
                        Console.WriteLine(args.Length==1 && args[0]=="info" ? Protocol.Info(r.Exchange) :
                                          args.Length==1 && args[0]=="battery" ? Protocol.Battery(r.Exchange) :
                                          Protocol.Run(r.Exchange,args.Length==1 && args[0]=="pair",
                                                      Confirm,Thread.Sleep,Console.WriteLine));
                } finally { gate.ReleaseMutex(); }
            }
            return 0;
        } catch (Exception e) { Console.Error.WriteLine("Stopped. "+e.Message); return 1; }
    }
}
