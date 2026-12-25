using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

// Foreground only. Request just RAWINPUTHEADER, never the key payload.
class Timing : Form {
    [StructLayout(LayoutKind.Sequential)]
    struct Device { public ushort page, usage; public uint flags; public IntPtr target; }
    [StructLayout(LayoutKind.Sequential)]
    struct Header { public uint type, size; public IntPtr device, param; }
    [DllImport("user32.dll")] static extern bool RegisterRawInputDevices(Device[] d,uint n,int size);
    [DllImport("user32.dll")] static extern uint GetRawInputData(IntPtr p,uint cmd,out Header h,ref uint bytes,uint size);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]
    static extern uint GetRawInputDeviceInfo(IntPtr d,uint cmd,StringBuilder name,ref uint length);
    readonly Label label = new Label { Dock=DockStyle.Fill, TextAlign=System.Drawing.ContentAlignment.MiddleCenter };
    readonly Timer timer = new Timer { Interval=200 };
    readonly List<double> gaps = new List<double>();
    readonly List<string> results = new List<string>();
    IntPtr source;
    long start, last;
    bool armed;
    string mode;
    const string prompt="Click here to arm a 15 second run. First Joro input starts timing.\nRoll and release ASDF and JKL rapidly. Avoid holding keys.\nOne connection per run. Click again after switching modes.\nClose with X when finished.";
    static string Mode(IntPtr d) {
        uint n=1024;
        var b=new StringBuilder((int)n);
        if(GetRawInputDeviceInfo(d,0x20000007,b,ref n)==uint.MaxValue)return null;
        return Identify(b.ToString());
    }
    static string Identify(string path) {
        string s=path.ToUpperInvariant();
        if(s.Contains("VID_1532&PID_00FD&"))return "HyperSpeed";
        if(s.Contains("VID_1532&PID_02CD&"))return "USB";
        if(s.Contains("VID&02068E_PID&02CE_"))return "Bluetooth";
        return null;
    }
    static double Ms(long t){ return 1000.0*t/Stopwatch.Frequency; }
    static string Summary(string name,List<double> g) {
        int[] bins=new int[6];
        foreach(double x in g)bins[x<0.5?0:x<1.5?1:x<2.5?2:x<4.5?3:x<10?4:5]++;
        return name+" gaps="+g.Count+" bins (<0.5 / <1.5 / <2.5 / <4.5 / <10 / rest ms) "+string.Join(" / ",bins);
    }
    void Finish(string result) {
        armed=false;
        results.Add(result);
        Console.WriteLine(result);
        label.Text=string.Join("\n",results.ToArray())+"\n\n"+prompt;
    }
    protected override void WndProc(ref Message m) {
        if(armed && m.Msg==255 && m.WParam==IntPtr.Zero && Form.ActiveForm==this) {
            long now=Stopwatch.GetTimestamp();
            Header h;
            uint size=(uint)Marshal.SizeOf(typeof(Header)), bytes=size;
            if(GetRawInputData(m.LParam,0x10000005,out h,ref bytes,size)==size && h.type==1) {
                if(source==IntPtr.Zero) {
                    mode=Mode(h.device);
                    if(mode!=null){ source=h.device; start=last=now; }
                    else label.Text="Input ignored. Check the Joro connection.";
                } else if(source==h.device && Ms(now-start)<15000) {
                    gaps.Add(Ms(now-last)); last=now;
                }
            }
        }
        base.WndProc(ref m);
    }
    Timing() {
        Text="Joro | Foreground event timing only";
        ClientSize=new System.Drawing.Size(730,330);
        Controls.Add(label);
        var copy=new Button { Text="Copy aggregate results", Dock=DockStyle.Bottom, Height=40 };
        copy.Click+=delegate {
            if(results.Count>0 && !armed) {
                try { Clipboard.SetText(string.Join(Environment.NewLine,results.ToArray())); }
                catch(ExternalException) { MessageBox.Show("Clipboard busy. Try again."); }
            }
        };
        Controls.Add(copy);
        label.Text=prompt;
        label.Click+=delegate {
            if(armed)return;
            gaps.Clear(); source=IntPtr.Zero; armed=true;
            label.Text="Ready. Roll the letter keys on the Joro now.";
        };
        Deactivate+=delegate { if(armed)Finish("Focus lost. Run discarded."); };
        timer.Tick+=delegate {
            if(!armed || source==IntPtr.Zero)return;
            double elapsed=Ms(Stopwatch.GetTimestamp()-start);
            if(elapsed>=15000)Finish(Summary(mode,gaps));
            else label.Text=mode+"   "+Math.Ceiling(15-elapsed/1000)+" s left   "+gaps.Count+" gaps\nKeep rolling and releasing the letter keys.";
        };
        timer.Start();
    }
    [STAThread] static int Main(string[] args) {
        if(args.Length==1 && args[0]=="usb")return JoroHubInfo.Show();
        if(args.Length==1 && args[0]=="test"){
            string s=Summary("test",new List<double>{0,0.49,0.5,1.5,2.5,4.5,10});
            Console.WriteLine(s);
            bool ok=s.EndsWith("2 / 1 / 1 / 1 / 1 / 1")
                && Identify("vid_1532&pid_00fd&mi_02")=="HyperSpeed"
                && Identify("VID_1532&PID_02CD&MI_00")=="USB"
                && Identify("Dev_VID&02068e_PID&02ce_REV&0001")=="Bluetooth"
                && Identify("VID_1532&PID_029F&MI_00")==null;
            Console.WriteLine(ok?"PASS bins and source matching":"FAIL");
            return ok?0:1;
        }
        var f=new Timing();
        var device=new Device{page=1,usage=6,target=f.Handle};
        if(!RegisterRawInputDevices(new[]{device},1,Marshal.SizeOf(typeof(Device))))return 1;
        Application.Run(f);
        return 0;
    }
}
