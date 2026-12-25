using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

// Separate research diagnostic. Only a fixed Get Device Mode query is supported.
static class WiredMode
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

    static string Select(string[] paths)
    {
        const string prefix=@"\\?\HID#VID_1532&PID_";
        if(paths.Any(x=>x.StartsWith(prefix+"00FD&",StringComparison.OrdinalIgnoreCase)))
            throw new IOException("Unplug the generic receiver first.");
        var targets=paths.Where(x=>x.StartsWith(prefix+"02CD&MI_03#",StringComparison.OrdinalIgnoreCase)).ToArray();
        if(targets.Length!=1) throw new IOException("Expected one wired 1532:02CD MI_03.");
        return targets[0];
    }

    static byte Decode(byte[] r)
    {
        if(r.Length!=91 || r[0]!=0 || r[1]!=2 || r[2]!=0x1f || r[3]!=0 || r[4]!=0 ||
           r[5]!=0 || r[6]!=1 || r[7]!=0 || r[8]!=0x84 ||
           r[89]!=r.Skip(3).Take(86).Aggregate((byte)0,(a,b)=>(byte)(a^b)))
            throw new InvalidDataException("No validated mode. Wait for Synapse to settle before retrying.");
        return r[9];
    }

    static byte Read()
    {
        var cls=new Guid("4d1e55b2-f16f-11cf-88cb-001111000030");
        int size;
        if(CM_Get_Device_Interface_List_SizeW(out size,ref cls,null,0)!=0 || size<1)
            throw new IOException("Cannot enumerate HID devices.");
        var list=new char[size];
        if(CM_Get_Device_Interface_ListW(ref cls,null,list,size,0)!=0)
            throw new IOException("Device list changed.");
        string path=Select(new string(list).Split('\0'));
        using(var h=CreateFile(path,0,3,IntPtr.Zero,3,0,IntPtr.Zero)) {
            var a=new byte[12]; a[0]=12;
            IntPtr p;
            if(h.IsInvalid || !HidD_GetAttributes(h,a) || BitConverter.ToUInt16(a,4)!=0x1532 ||
               BitConverter.ToUInt16(a,6)!=0x02cd || !HidD_GetPreparsedData(h,out p))
                throw new IOException("Cannot verify wired Joro.");
            try {
                var c=new ushort[32];
                if(HidP_GetCaps(p,c)!=0x110000 || c[0]!=1 || c[1]!=12 || c[4]!=91)
                    throw new IOException("Unexpected collection or feature length.");
            } finally { HidD_FreePreparsedData(p); }
            // SetFeature transports the getter request. There is no mode setter here.
            var q=new byte[91]; q[2]=0x1f; q[6]=2; q[8]=0x84; q[89]=0x86;
            if(!HidD_SetFeature(h,q,91))throw new IOException("Mode query failed.");
            Thread.Sleep(80);
            var r=new byte[91];
            if(!HidD_GetFeature(h,r,91))throw new IOException("Mode read failed.");
            return Decode(r);
        }
    }

    static void Reject(Action action)
    {
        try { action(); } catch(IOException) { return; } catch(InvalidDataException) { return; }
        throw new Exception("Invalid test input accepted.");
    }

    static void Test()
    {
        string path=@"\\?\HID#VID_1532&PID_02CD&MI_03#test";
        if(Select(new[]{path})!=path)throw new Exception("Selection failed.");
        Reject(()=>Select(new[]{path,path}));
        Reject(()=>Select(new[]{path.Replace("MI_03","MI_02")}));
        Reject(()=>Select(new[]{path,path.Replace("02CD","00FD")}));
        var r=new byte[91]; r[1]=2; r[2]=0x1f; r[6]=1; r[8]=0x84; r[89]=0x85;
        if(Decode(r)!=0)throw new Exception("Normal mode failed.");
        r[9]=3; r[89]=0x86;
        if(Decode(r)!=3)throw new Exception("Driver mode failed.");
        r[1]=1; Reject(()=>Decode(r)); r[1]=2;
        r[2]=0x9f; Reject(()=>Decode(r)); r[2]=0x1f;
        r[89]^=1; Reject(()=>Decode(r));
        Console.WriteLine("Wired mode offline tests passed.");
    }

    static int Main(string[] args)
    {
        try {
            if(args.Length==1 && args[0]=="test") Test();
            else if(args.Length==1 && args[0]=="read")
                Console.WriteLine("Wired Joro mode: "+Read().ToString("X2"));
            else throw new ArgumentException("Specify read or test.");
            return 0;
        } catch(Exception e) { Console.Error.WriteLine("Stopped. "+e.Message); return 1; }
    }
}
