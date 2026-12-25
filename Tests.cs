using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

// Offline. Synthesized full frames use observed prefixes from REPORT.md.
static class Tests
{
    static int count;
    static void Check(bool ok, string name)
    {
        if (!ok) throw new Exception("Failed: "+name);
        count++;
        Console.WriteLine("PASS "+name);
    }
    static byte[] Reply(string prefix)
    {
        var b = new byte[91];
        var bytes=prefix.Split(' ').Select(x=>Convert.ToByte(x,16)).ToArray();
        bytes.CopyTo(b,0);
        for (int k=3;k<=88;k++) b[89]^=b[k];
        return b;
    }
    static readonly byte[] empty=Reply("00 02 1F 00 00 00 31 00 BF 02 00 00 FD 00 FF FF");
    static readonly byte[] active=Reply("00 02 1F 00 00 00 31 00 BF 02 00 00 FD 01 02 DA");
    static readonly byte[] start=Reply("00 02 9F 00 00 00 01 00 46 01");
    static readonly byte[] hit=Reply("00 02 9F 00 00 00 10 00 C6 01 01 02 DA 01");
    static readonly byte[] ack=Reply("00 02 9F 00 00 00 03 00 41 01 02 DA");
    static void Battery(string name, string expected, params byte[][] frames)
    {
        var queue=new Queue<byte[]>(frames);
        string message;
        try {
            message=Protocol.Battery(q=>{
                var r=queue.Dequeue();
                if (!q.Skip(2).Take(7).SequenceEqual(r.Skip(2).Take(7)) ||
                    q.Skip(9).Take(80).Any(x=>x!=0) || q[89]!=Protocol.Checksum(q))
                    throw new Exception("Unexpected battery query");
                return r;
            });
        } catch (InvalidDataException e) { message=e.Message; }
        Check(queue.Count==0 && message.Contains(expected),name);
    }
    static void Run(string name, string expected, bool pair, bool consent, params byte[][] frames)
    {
        var q=new Queue<byte[]>(frames);
        Func<byte[],byte[]> mock = request => {
            var next=q.Dequeue();
            if (next.Length==91 && next[8]!=request[8]) throw new Exception("Wrong request order");
            return next;
        };
        string message;
        try { message=Protocol.Run(mock,pair,()=>consent,ms=>{},s=>{}); }
        catch (InvalidDataException e) { message=e.Message; }
        catch (IOException e) { message=e.Message; }
        Check(q.Count==0 && message.Contains(expected), name);
    }
    static void Reject(string name, params string[] paths)
    {
        try { Receiver.SelectPath(paths); }
        catch (IOException) { Check(true,name); return; }
        throw new Exception(name);
    }
    static void Main()
    {
        string path=@"\\?\hid#vid_1532&pid_00fd&mi_00#example";
        Check(Receiver.SelectPath(new[]{path})==path,"case-insensitive path");
        Reject("no receiver");
        Reject("two receivers",path,path+"2");
        Reject("wired Joro",path,path.Replace("00fd","02cd"));
        Reject("wrong receiver",path.Replace("00fd","00a8"));
        Reject("wrong interface",path.Replace("mi_00","mi_04"));
        foreach(var reply in new[]{empty,start,hit,ack}) {
            var b=Protocol.Request(reply[8]);
            Check(b.Length==91 && b[0]==0 && b[1]==0 && b[90]==0 &&
                  b.Skip(2).Take(7).SequenceEqual(reply.Skip(2).Take(7)) &&
                  b[89]==b.Skip(3).Take(86).Aggregate((byte)0,(x,y)=>(byte)(x^y)) &&
                  (b[8]==0x41 || b[8]==0x46 ? b.Skip(9).Take(80).SequenceEqual(reply.Skip(9).Take(80))
                                             : b.Skip(9).Take(80).All(x=>x==0)), "request "+b[8].ToString("X2"));
        }
        Run("status","empty",false,true,empty);
        Run("decline","Cancelled",true,false,empty);
        Run("already paired","No changes",true,true,active);
        Run("stored inactive","occupied",true,true,Reply("00 02 1F 00 00 00 31 00 BF 02 00 00 FD 00 02 DA"));
        Run("changed during prompt","changed",true,true,empty,active);
        Run("unexpected PID","Unexpected wireless",true,true,empty,empty,start,Reply("00 02 9F 00 00 00 10 00 C6 01 01 02 CD 01"));
        var stale=Reply("00 02 9F 00 00 00 10 00 C6 02 01 02 DA 01");
        Run("cached ID ignored","No live",true,true,empty,empty,start,stale,start,stale,start,stale,start,stale);
        var bad=(byte[])hit.Clone(); bad[89]^=1;
        Run("checksum","Invalid reply",true,true,empty,empty,start,bad);
        Run("short reply","Invalid reply",true,true,new byte[8]);
        Run("transaction","Invalid reply",true,true,Reply("00 02 9F 00 00 00 31 00 BF"));
        Run("device error","Invalid reply",true,true,Reply("00 04 1F 00 00 00 31 00 BF"));
        Run("live enrollment","Verify typing",true,true,empty,empty,start,
            Reply("00 02 9F 00 00 00 10 00 C6 01"),hit,ack,empty,active);
        Run("ack alone insufficient","unconfirmed",true,true,
            new[]{empty,empty,start,hit,ack}.Concat(Enumerable.Repeat(empty,10)).ToArray());
        var full=Reply("00 02 9F 00 00 00 02 07 80 00 FF");
        var unplugged=Reply("00 02 9F 00 00 00 02 07 84 00 00");
        Battery("full","100% (raw 255/255), not charging",active,full,unplugged,active);
        Battery("half","50% (raw 128/255), charging",active,
            Reply("00 02 9F 00 00 00 02 07 80 00 80"),Reply("00 02 9F 00 00 00 02 07 84 00 01"),active);
        Battery("empty slot","No active",empty);
        Battery("lost connection","disconnected",active,full,unplugged,empty);
        Battery("invalid flag","Unrecognized",active,full,Reply("00 02 9F 00 00 00 02 07 84 00 02"));
        Battery("battery error","Invalid reply",active,Reply("00 04 9F 00 00 00 02 07 80"));
        Console.WriteLine(count+" checks passed. No USB access.");
    }
}
