using System;
using System.Runtime.InteropServices;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

static class MonitorApp
{
    static Window win;
    static HwndSourceHook shellIcon;
    static T Get<T>(string name) where T:class { return (T)win.FindName(name); }
    static Button Btn(string name) { return Get<Button>(name); }
    static void Text(string name,string value) { Get<TextBlock>(name).Text=value; }
    static readonly DispatcherTimer timer=new DispatcherTimer { Interval=TimeSpan.FromSeconds(1) };
    static bool busy, closed, pending, paused, profileDue;
    static DateTime nextSnapshot, retryAfter;
    static Protocol.Snapshot snapshot;

    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr hwnd,int attribute,ref int value,int size);
    [DllImport("user32.dll")]
    static extern int GetWindowLong(IntPtr hwnd,int index);
    [DllImport("user32.dll")]
    static extern int SetWindowLong(IntPtr hwnd,int index,int value);
    [DllImport("user32.dll")]
    static extern IntPtr SendMessage(IntPtr hwnd,int message,IntPtr kind,IntPtr icon);
    static void StyleFrame()
    {
        var hwnd=new WindowInteropHelper(win).Handle;
        // Suppress the default caption icon while keeping the native system menu.
        const int GWL_EXSTYLE=-20, WS_EX_DLGMODALFRAME=1, WM_SETICON=0x80;
        SetWindowLong(hwnd,GWL_EXSTYLE,GetWindowLong(hwnd,GWL_EXSTYLE)|WS_EX_DLGMODALFRAME);
        SendMessage(hwnd,WM_SETICON,IntPtr.Zero,IntPtr.Zero);
        // Keep the caption clear. Supply the original large icon to shell queries.
        var large=SendMessage(hwnd,WM_SETICON,new IntPtr(1),IntPtr.Zero);
        if(large!=IntPtr.Zero){
            shellIcon=delegate(IntPtr h,int msg,IntPtr kind,IntPtr param,ref bool handled){
                const int WM_GETICON=0x7f;
                if(msg==WM_GETICON && kind.ToInt64()==1){handled=true;return large;}
                return IntPtr.Zero;
            };
            HwndSource.FromHwnd(hwnd).AddHook(shellIcon);
        }
        if(SystemParameters.HighContrast)return;
        // Older Windows builds can reject these optional attributes.
        int dark=1, caption=0x202020;
        if(DwmSetWindowAttribute(hwnd,20,ref dark,4)!=0)
            DwmSetWindowAttribute(hwnd,19,ref dark,4);
        DwmSetWindowAttribute(hwnd,35,ref caption,4);
    }

    [StructLayout(LayoutKind.Sequential)]
    struct LastInput { public uint Size, Time; }
    [DllImport("user32.dll")]
    static extern bool GetLastInputInfo(ref LastInput value);
    static bool Idle()
    {
        var input=new LastInput { Size=(uint)Marshal.SizeOf(typeof(LastInput)) };
        return GetLastInputInfo(ref input) && unchecked((uint)Environment.TickCount-input.Time)>=60000;
    }
    sealed class BusyException : IOException
    {
        internal BusyException():base("Another Joro operation is running.") {}
    }
    static T Query<T>(Func<Func<byte[],byte[]>,T> read)
    {
        using(var gate=new Mutex(false,@"Local\JoroHyperSpeed00FD")){
            // Called on a worker. Let a short status or info read complete first.
            if(!gate.WaitOne(2500))throw new BusyException();
            try { using(var receiver=new Receiver())return read(receiver.Exchange); }
            finally { gate.ReleaseMutex(); }
        }
    }
    static string Percent(int x) { return ((x*100+127)/255)+"%"; }
    static void Light(int value)
    {
        Text("Brightness",value<0?"--":Percent(value));
        Text("Raw",value<0?"Brightness unavailable":(snapshot!=null && snapshot.Profile==-1?"Profile 1 fallback    /    ":"")+value+" of 255");
        Get<Border>("Fill").RenderTransform=new ScaleTransform(Math.Max(0,value)/255.0,1);
    }
    static bool CanReadLight()
    {
        return snapshot!=null && snapshot.ShowLighting;
    }
    static void Live(Protocol.Snapshot info)
    {
        int number=info==null?-1:info.Profile;
        if(snapshot!=null){
            snapshot.Profile=number;
            snapshot.IdleSeconds=info==null?-1:info.IdleSeconds;
        }
        Text("Idle",info==null || info.IdleSeconds<0?"--":info.IdleSeconds%60==0?info.IdleSeconds/60+" min":info.IdleSeconds+" s");
        string color=Protocol.ProfileColor(number);
        Text("ProfileLabel",info==null?"Profile --":color=="Unknown"?"Profile unknown":"Profile "+number+" / "+color);
        Get<System.Windows.Shapes.Ellipse>("ProfileDot").Fill=number==1?Brushes.White:
            number==2?Brushes.Tomato:number==3?Brushes.LimeGreen:number==4?Brushes.DodgerBlue:
            number==5?Brushes.Cyan:Brushes.Gray;
        bool on=info!=null && info.Reduced;
        bool off=info!=null && info.OneK;
        Text("Rate",info==null?"--":off?"1,000 Hz":on?"Reduced":"Unknown");
        Text("Saving","Power saving "+(on?"ON":off?"OFF":"—"));
        Get<TextBlock>("Saving").Foreground=on?Brushes.LightGreen:Brushes.Gainsboro;
        Light(CanReadLight()?info.Light:-1);
        Text("Effect",CanReadLight() && info.Effect!=null?"Effect: "+info.Effect:"");
        if(info!=null && !CanReadLight())Text("Raw","Lighting unavailable for this profile code.");
        if(info!=null){
            bool partial=snapshot!=null && snapshot.Details!=null && snapshot.Details.StartsWith("Partial");
            Text("State","Last updated "+DateTime.Now.ToString("T")+"    /    1532:00FD    /    Joro 02DA"+
                (partial?"    /    Partial snapshot":""));
        }
    }
    static void Display(Protocol.Snapshot info)
    {
        snapshot=info;
        Text("Power",info==null || info.BatteryPercent<0?"--":info.BatteryPercent+"%"+(info.Charging?" +":""));
        Get<TextBox>("Details").Text=info==null?"No current reading.":
            "Snapshot at "+DateTime.Now.ToString("T")+Environment.NewLine+info.Details;
        Live(info);
    }
    static void Link(string state,Brush color)
    {
        Text("Link",state);
        Get<System.Windows.Shapes.Ellipse>("LinkDot").Fill=color;
    }
    static void LinkError(Exception error)
    {
        Display(null);
        Link(error is BusyException?"RECEIVER BUSY":error is MissingReceiverException?"NO RECEIVER":
            error is InactiveJoroException?"JORO DISCONNECTED":"STATUS UNKNOWN",Brushes.Salmon);
    }
    static async void Update(bool force)
    {
        if(closed || !win.IsVisible || win.WindowState==WindowState.Minimized)return;
        if(busy){pending|=force;return;}
        if(!force && Idle()){
            Link("CHECKS PAUSED",Brushes.LightGray);
            if(!paused)Text("State","Idle    /    Showing last readings. Updates resume with activity.");
            paused=true;return;
        }
        var now=DateTime.UtcNow;
        if(!force && !paused && now<retryAfter)return;
        bool full=force || paused || snapshot==null || now>=nextSnapshot;
        paused=false;
        busy=true;
        try {
            if(full){
                Btn("Refresh").IsEnabled=false;
                if(snapshot==null)Text("State","Reading the Joro through 1532:00FD...");
                var info=await Task.Run(()=>Query<Protocol.Snapshot>(Protocol.Dashboard));
                if(closed)return;
                Display(info);
                profileDue=false;
                nextSnapshot=DateTime.UtcNow.AddMinutes(1);
            } else {
                int previous=snapshot.Profile;
                int idle=snapshot.IdleSeconds;
                bool readProfile=profileDue;
                profileDue=!profileDue;
                var live=await Task.Run(()=>Query<Protocol.Snapshot>(q=>Protocol.TrackLive(q,previous,readProfile,idle)));
                if(!closed)Live(live);
            }
            if(!closed)Link("JORO CONNECTED",Brushes.LightGreen);
            retryAfter=DateTime.MinValue;
        } catch(Exception e) {
            if(!closed){
                LinkError(e.GetBaseException());
                Text("State",e.GetBaseException().Message+" Retrying in 5 seconds.");
                retryAfter=DateTime.UtcNow.AddSeconds(5);
            }
        } finally {
            busy=false;
            if(!closed){
                Btn("Refresh").IsEnabled=true;
                if(pending){pending=false;Update(true);}
            }
        }
    }
    static void Build()
    {
        using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Monitor.xaml"))
            win=(Window)XamlReader.Load(stream);
        win.SourceInitialized+=delegate{StyleFrame();};
        win.Height=Math.Min(win.Height,SystemParameters.WorkArea.Height);
        Get<Expander>("More").Expanded+=delegate{
            win.Dispatcher.BeginInvoke(DispatcherPriority.Loaded,new Action(delegate{
                Get<Expander>("More").BringIntoView();
            }));
        };
        Btn("Refresh").Click+=delegate{Update(true);};
        timer.Tick+=delegate{Update(false);};
        win.StateChanged+=delegate{
            if(win.WindowState==WindowState.Minimized)timer.Stop();
            else if(win.IsVisible){timer.Start();Update(true);}
        };
        win.Closed+=delegate{closed=true;timer.Stop();};
        Display(null);
    }
    static void Test(string output)
    {
        if(Percent(12)!="5%" || Percent(255)!="100%" || CanReadLight())throw new Exception("Initial state failed");
        var sample=new Protocol.Snapshot { BatteryPercent=100, OneK=true, IdleSeconds=900, Light=12, Profile=1, Effect="Static" };
        Display(sample);
        if(!CanReadLight() || Get<TextBlock>("Brightness").Text!="5%")throw new Exception("Preview failed");
        if(Get<TextBlock>("Raw").Text!="12 of 255" || !Get<TextBlock>("State").Text.StartsWith("Last updated "))
            throw new Exception("Update timestamp placement failed");
        string details=Get<TextBox>("Details").Text;
        if(!details.StartsWith("Snapshot at "))throw new Exception("Missing snapshot time");
        Text("State","Offline sample    /    "+Get<TextBlock>("State").Text);
        Link("JORO CONNECTED",Brushes.LightGreen);
        if(Get<TextBlock>("Link").Text!="JORO CONNECTED")throw new Exception("Connection heading failed");
        if(output!=null){
            win.Show();win.UpdateLayout();
            var client=(FrameworkElement)win.Content;
            var image=new RenderTargetBitmap((int)client.ActualWidth,(int)client.ActualHeight,96,96,PixelFormats.Pbgra32);
            image.Render(client);
            var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(image));
            using(var f=File.Create(output))png.Save(f);
        }
        win.Width=win.MinWidth;
        Link("JORO DISCONNECTED",Brushes.Salmon);
        if(win.IsVisible){
            win.UpdateLayout();
            var heading=Get<TextBlock>("Link");
            if(heading.DesiredSize.Width>heading.ActualWidth+1 || heading.ActualHeight>24)
                throw new Exception("Connection heading does not fit");
        }
        Light(0);
        if(Get<TextBlock>("Brightness").Text!="0%")throw new Exception("Brightness update failed");
        var live=new Protocol.Snapshot { Light=12, Profile=1, Effect="Spectrum cycling" };
        live.DecodePolling(new byte[]{1},new byte[]{0,0x20});Live(live);
        if(!Get<TextBlock>("State").Text.StartsWith("Last updated ") || Get<TextBox>("Details").Text!=details)
            throw new Exception("Live refresh changed snapshot details or missed the footer");
        if(Get<TextBlock>("Effect").Text!="Effect: Spectrum cycling")throw new Exception("Effect update failed");
        if(Get<TextBlock>("Rate").Text!="Reduced" || Get<TextBlock>("Saving").Text!="Power saving ON")throw new Exception("Power saving display failed");
        Live(sample);
        if(Get<TextBlock>("Saving").Text!="Power saving OFF")throw new Exception("Power saving restore failed");
        live.DecodePolling(null,new byte[]{0,0x20});Live(live);
        if(Get<TextBlock>("Rate").Text!="Unknown" || Get<TextBlock>("Saving").Text!="Power saving —")throw new Exception("Missing rate display failed");
        sample.Profile=-1;sample.BatteryPercent=-1;Display(sample);
        if(!CanReadLight() || Get<TextBlock>("Power").Text!="--")throw new Exception("Partial dashboard failed");
        sample.Profile=2;Display(sample);
        if(!CanReadLight() || Get<TextBlock>("Brightness").Text!="5%")throw new Exception("Red brightness failed");
        foreach(int n in new[]{2,3,4,5,1}){
            live.Profile=n;live.IdleSeconds=n==3?60:900;Live(live);
            if(Get<TextBlock>("Idle").Text!=(n==3?"1 min":"15 min"))throw new Exception("Timer transition failed");
            if(Get<TextBlock>("ProfileLabel").Text!="Profile "+n+" / "+Protocol.ProfileColor(n)
                || !CanReadLight() || Get<TextBlock>("Brightness").Text!="5%")throw new Exception("Profile change failed");
        }
        live.Profile=99;Live(live);
        if(Get<TextBlock>("ProfileLabel").Text!="Profile unknown" || CanReadLight())throw new Exception("Unknown profile");
        LinkError(new InactiveJoroException());
        if(CanReadLight() || !Get<TextBlock>("Link").Text.EndsWith("JORO DISCONNECTED"))throw new Exception("Stale reading");
        LinkError(new MissingReceiverException());
        if(!Get<TextBlock>("Link").Text.EndsWith("NO RECEIVER"))throw new Exception("Missing receiver label");
        LinkError(new BusyException());
        if(!Get<TextBlock>("Link").Text.EndsWith("RECEIVER BUSY"))throw new Exception("Busy receiver label");
        LinkError(new IOException());
        if(!Get<TextBlock>("Link").Text.EndsWith("STATUS UNKNOWN"))throw new Exception("Ambiguous connection label");
        win.Close();Console.WriteLine("Dashboard offline checks passed.");
    }
    [STAThread] public static int Main(string[] args)
    {
        try {
            Build();
            if(args.Length>0 && args[0]=="test"){Test(args.Length>1?args[1]:null);return 0;}
            if(args.Length>0 && args[0]=="check"){
                var s=Query<Protocol.Snapshot>(Protocol.Dashboard);Display(s);
                Console.WriteLine(s.Details);
                Live(Query<Protocol.Snapshot>(q=>Protocol.TrackLive(q,s.Profile,true)));
                Console.WriteLine(Get<TextBlock>("ProfileLabel").Text);
                Console.WriteLine(Get<TextBlock>("Saving").Text+" / "+Get<TextBlock>("Rate").Text+" / "+Get<TextBlock>("Brightness").Text);
                win.Close();return 0;
            }
            win.ContentRendered+=delegate { timer.Start(); Update(true); };
            win.ShowDialog();return 0;
        }catch(Exception e){
            if(args.Length>0)Console.Error.WriteLine(e.GetBaseException().Message);
            else MessageBox.Show(e.GetBaseException().Message,"Joro Monitor");
            return 1;
        }
    }
}
