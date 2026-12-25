using System;
using System.IO;
using System.Threading;

static class Program
{
    static bool Confirm()
    {
        Console.WriteLine("Empty slot on 1532:00FD. Pairing persists. There is no tested undo.");
        Console.WriteLine("Keep only your Joro nearby in wireless mode. Leave its USB cable out.");
        Console.Write("Type PAIR and press Enter to begin, or press Enter to cancel: ");
        return Console.ReadLine()=="PAIR";
    }

    static int Main(string[] args)
    {
        if(args.Length==1 && args[0]=="test")return Tests.RunOffline();
        if(args.Length>1 || (args.Length==1 && args[0]!="pair" && args[0]!="status" &&
           args[0]!="info" && args[0]!="battery")){
            Console.WriteLine("JoroPair.exe [pair | status | battery | info | test]");
            Console.WriteLine("No arguments opens interactive pairing. Use test for offline checks.");
            return args.Length==1 && args[0]=="--help" ? 0 : 1;
        }
        string mode=args.Length==0?"pair":args[0];
        if(mode=="pair"){
            Console.WriteLine("Joro HyperSpeed pairing  |  Experimental  |  Generic receiver 1532:00FD");
            if(Console.IsInputRedirected){
                Console.Error.WriteLine("Pairing requires an interactive console.");
                return 1;
            }
        }
        int result=0;
        try {
            using(var gate=new Mutex(false,@"Local\JoroHyperSpeed00FD")){
                if(!gate.WaitOne(0))throw new IOException("Another Joro operation is running.");
                try {
                    using(var r=new Receiver())
                        Console.WriteLine(mode=="info"?Protocol.Info(r.Exchange):
                            mode=="battery"?Protocol.Battery(r.Exchange):
                            Protocol.Run(r.Exchange,mode=="pair",Confirm,Thread.Sleep,Console.WriteLine));
                } finally { gate.ReleaseMutex(); }
            }
        } catch(Exception e){ Console.Error.WriteLine("Stopped. "+e.Message);result=1; }
        if(args.Length==0){
            Console.Write("Press Enter to close.");
            Console.ReadLine();
        }
        return result;
    }
}
