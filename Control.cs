using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

static class ControlApp
{
    static Window win;
    static T Get<T>(string name) where T:class { return (T)win.FindName(name); }
    static Button Btn(string name) { return Get<Button>(name); }
    static void Text(string name,string value) { Get<TextBlock>(name).Text=value; }
    static readonly DispatcherTimer timer=new DispatcherTimer { Interval=TimeSpan.FromSeconds(1) };
    static readonly Stopwatch elapsed=new Stopwatch();
    static readonly string file=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                             "JoroControl","brightness.txt");
    static int saved=-1, current=-1, target=-1;
    static bool busy, tracking, closed;
    static int session;
    static Protocol.Snapshot snapshot;
    static DateTime sampled;

    static T Query<T>(Func<Func<byte[],byte[]>,T> read)
    {
        using(var gate=new Mutex(false,@"Local\JoroHyperSpeed00FD")){
            if(!gate.WaitOne(0))throw new IOException("Another Joro operation is running. Refresh when it finishes.");
            try { using(var receiver=new Receiver())return read(receiver.Exchange); }
            finally { gate.ReleaseMutex(); }
        }
    }
    static string Percent(int x) { return ((x*100+127)/255)+"%"; }
    static string Instruction(int actual,int goal)
    {
        if(goal<0)return "Adjust the keys with F10 or F11. Use Fn if needed.";
        if(actual==goal)return "Matched "+Percent(goal)+" ("+goal+"/255).";
        return "Tap "+(actual<goal?"F11 to brighten":"F10 to dim")+" toward "+Percent(goal)+
               " ("+goal+"/255). Wait for each reading.";
    }
    static void Buttons()
    {
        bool ready=snapshot!=null && current>=0 && !busy && !tracking;
        Btn("Track").Content=tracking?"Stop tracking":"Track for 30 s";
        Btn("Track").IsEnabled=ready || tracking;
        Btn("Save").IsEnabled=ready;
        Btn("Recall").IsEnabled=ready && saved>=0;
        Btn("Dark").IsEnabled=ready;
        Btn("Refresh").IsEnabled=!busy && !tracking;
        Text("Saved",saved<0?"No saved level. Save the current reading to use it as a target.":
            "Saved on this PC    "+Percent(saved)+"    /    "+saved+" of 255");
    }
    static void Light(int value)
    {
        current=value;
        Text("Brightness",value<0?"--":Percent(value));
        Text("Raw",value<0?"Profile 1 unavailable":"Profile 1    /    "+value+" of 255    /    "+DateTime.Now.ToString("T"));
        Get<Border>("Fill").RenderTransform=new ScaleTransform(Math.Max(0,value)/255.0,1);
    }
    static void Display(Protocol.Snapshot info)
    {
        snapshot=info;
        Text("Power",info==null || info.BatteryPercent<0?"--":info.BatteryPercent+"%"+(info.Charging?" +":""));
        Text("Rate",info==null?"--":info.OneK?"1,000 Hz":"Unknown");
        Text("Idle",info==null || info.IdleSeconds<0?"--":info.IdleSeconds%60==0?info.IdleSeconds/60+" min":info.IdleSeconds+" s");
        Get<TextBox>("Details").Text=info==null?"No current reading.":info.Details;
        Light(info==null || (info.Profile!=-1 && info.Profile!=1)?-1:info.Light);
        Text("Guide",info==null?"Check the receiver, wake the Joro and refresh.":
            info.Light<0?"Backlight unavailable. Wake the keyboard and refresh.":
            info.Profile==-1?"Active profile unknown. Tracking reads profile 1 only (white).":
            info.Profile!=1?"Profile 1 required. Cycle to the white profile using Fn + Right Alt, then refresh.":
            "Start tracking, then use F10 or F11 on the Joro. The bar shows the reported level.");
        Buttons();
    }
    static void Stop()
    {
        tracking=false;session++;timer.Stop();elapsed.Reset();
        Buttons();
    }
    static void Fail(Exception e)
    {
        Stop();Display(null);Text("State",e.GetBaseException().Message);
    }
    static async void Refresh()
    {
        if(busy || tracking)return;
        busy=true;Display(null);Text("State","Reading the Joro through 1532:00FD...");
        try{
            var value=await Task.Run(()=>Query<Protocol.Snapshot>(Protocol.Dashboard));
            if(closed)return;
            sampled=DateTime.Now;
            Display(value);
            Text("State",(value.Details.StartsWith("Partial")?"Partial snapshot at ":"Snapshot at ")+sampled.ToString("T")+"    /    1532:00FD    /    Joro 02DA");
        }catch(Exception e){if(!closed)Fail(e);}
        finally{busy=false;if(!closed)Buttons();}
    }
    static async void Tick()
    {
        if(!tracking || busy)return;
        if(elapsed.Elapsed.TotalSeconds>=30){Stop();Text("Guide","Tracking ended. Refresh for a new snapshot.");return;}
        int generation=session;
        busy=true;Buttons();
        try{
            int value=await Task.Run(()=>Query<int>(Protocol.TrackLight));
            if(closed || generation!=session)return;
            Light(value);
            string guidance=Instruction(value,target);
            if(target==value)Stop();
            Text("Guide",guidance+(tracking?"    "+Math.Max(0,30-(int)elapsed.Elapsed.TotalSeconds)+" s remaining":""));
        }catch(Exception e){if(!closed && generation==session)Fail(e);}
        finally{busy=false;if(!closed)Buttons();}
    }
    static void Start(int goal)
    {
        if(tracking){Stop();Text("Guide","Tracking stopped. Last level shown.");return;}
        if(busy || snapshot==null || current<0)return;
        target=goal;session++;tracking=true;elapsed.Restart();timer.Start();Tick();
    }
    static void Save()
    {
        if(current<0 || busy || tracking)return;
        try{
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            File.WriteAllText(file,current.ToString());
            saved=current;Buttons();
        }catch(Exception){Text("Saved","Could not save this local target. Check folder permissions.");}
    }
    static void Build()
    {
        using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Control.xaml"))
            win=(Window)XamlReader.Load(stream);
        win.MaxHeight=SystemParameters.WorkArea.Height;
        Btn("Refresh").Click+=delegate{Refresh();};
        Btn("Save").Click+=delegate{Save();};
        Btn("Track").Click+=delegate{Start(-1);};
        Btn("Dark").Click+=delegate{Start(0);};
        Btn("Recall").Click+=delegate{Start(saved);};
        timer.Tick+=delegate{Tick();};
        win.Closed+=delegate{closed=true;timer.Stop();};
        Display(null);
    }
    static void Test(string output)
    {
        if(Percent(12)!="5%" || Percent(255)!="100%" || !Instruction(0,12).Contains("F11") ||
           !Instruction(12,0).Contains("F10") || !Instruction(12,12).StartsWith("Matched"))
            throw new Exception("Target guidance failed");
        if(Btn("Track").IsEnabled)throw new Exception("Missing device guard");
        var sample=new Protocol.Snapshot { BatteryPercent=100, OneK=true, IdleSeconds=900, Light=12, Profile=1 };
        saved=0;Display(sample);
        if(current!=12 || !Btn("Recall").IsEnabled)throw new Exception("Preview failed");
        Text("State","Offline sample    /    1532:00FD    /    Joro 02DA");
        if(output!=null){
            win.Show();win.UpdateLayout();
            var image=new RenderTargetBitmap((int)win.ActualWidth,(int)win.ActualHeight,96,96,PixelFormats.Pbgra32);
            image.Render(win);
            var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(image));
            using(var f=File.Create(output))png.Save(f);
        }
        sample.Profile=-1;sample.BatteryPercent=-1;Display(sample);
        if(!Btn("Track").IsEnabled || Get<TextBlock>("Power").Text!="--")throw new Exception("Partial dashboard failed");
        sample.Profile=2;Display(sample);
        if(current!=-1 || Btn("Track").IsEnabled)throw new Exception("Profile guard");
        Display(null);
        if(Btn("Save").IsEnabled || Btn("Recall").IsEnabled)throw new Exception("Stale controls");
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
                Console.WriteLine("Second light sample: "+Query<int>(Protocol.TrackLight));
                win.Close();return 0;
            }
            win.ContentRendered+=delegate { Refresh(); };
            win.ShowDialog();return 0;
        }catch(Exception e){
            if(args.Length>0)Console.Error.WriteLine(e.GetBaseException().Message);
            else MessageBox.Show(e.GetBaseException().Message,"Joro Control");
            return 1;
        }
    }
}
