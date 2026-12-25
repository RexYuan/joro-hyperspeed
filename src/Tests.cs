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
    static void InfoTest(string name, string expected, int change, string replacement)
    {
        var frames=new[]{
            active, Reply("00 02 9F 00 00 00 02 07 80 00 FF"),
            Reply("00 02 9F 00 00 00 02 07 84 00 00"),active,
            Reply("00 02 9F 00 00 00 02 00 81 01 03"),
            Reply("00 02 9F 00 00 00 01 00 85 01"),
            Reply("00 02 9F 00 00 00 02 00 C0 00 08"),
            Reply("00 02 9F 00 00 00 02 07 83 03 84"),
            Reply("00 02 9F 00 00 00 01 07 81 16"),
            Reply("00 02 9F 00 00 00 01 05 84 01"),
            Reply("00 02 9F 00 00 00 03 0F 84 01 05 00"),
            Reply("00 02 9F 00 00 00 03 03 80 01 08 00"),
            Reply("00 02 9F 00 00 00 01 00 84 00"),
            Reply("00 02 9F 00 00 00 02 00 86 01 00"),
            Reply("00 02 9F 00 00 00 09 0F 82 01 05 01 00 00 01 00 FF 00"),active
        };
        int i=0;
        string result;
        try {
            result=Protocol.Info(q=>{
                int index=i++;
                var r=frames[index];
                int length=index==6?1:index==12?2:index==14?3:r[6];
                if(q[2]!=r[2] || q[6]!=length || q[7]!=r[7] || q[8]!=r[8] ||
                   q[89]!=Protocol.Checksum(q) || q[9]!=(index==10||index==11||index==14?1:0) ||
                   q[10]!=(index==10||index==14?5:index==11?8:0) || q.Skip(11).Take(78).Any(x=>x!=0))
                    throw new Exception("Unexpected info query at "+index);
                if(index!=change)return r;
                if(replacement!=null)return Reply(replacement);
                var corrupt=(byte[])r.Clone(); corrupt[89]^=1; return corrupt;
            });
            if(i!=frames.Length || !result.Contains("900 seconds (15 min)") || !result.Contains("1.03"))
                throw new Exception("Incomplete info result");
        } catch(InvalidDataException e) { result=e.Message; }
        Check(result.Contains(expected),name);
    }
    static void DashboardFailureTest()
    {
        int profileAttempts=0;
        var s=Protocol.Dashboard(q=>{
            if(q[8]<0x80)throw new Exception("Unexpected write");
            if(q[8]==0xbf)return active;
            var r=(byte[])q.Clone();
            r[1]=2;
            if(q[7]==5 && q[8]==0x84){r[1]=4;profileAttempts++;}
            if(q[7]==7 && q[8]==0x80)r[10]=255;
            if(q[7]==7 && q[8]==0x83){r[9]=3;r[10]=132;}
            if(q[8]==0x85)r[9]=1;
            if(q[8]==0xc0){r[6]=2;r[10]=8;}
            if(q[7]==15 && q[8]==0x84)r[11]=12;
            r[89]=Protocol.Checksum(r);
            return r;
        });
        Check(s.Profile==-1 && profileAttempts==4,"05/84 failure is bounded and marked unknown");
        Check(s.Light==12 && s.IdleSeconds==900 && s.OneK && s.BatteryPercent==100,
              "05/84 failure preserves validated dashboard readings");
    }
    static void LightTest(string name,string expected,params byte[][] frames)
    {
        int index=0;
        string result;
        try {
            result=Protocol.TrackLive(q=>{
                if(q[7]==0 && q[8]==0x85)return Reply("00 02 9F 00 00 00 01 00 85 01");
                if(q[7]==0 && q[8]==0xc0)return Reply("00 02 9F 00 00 00 02 00 C0 00 08");
                if(q[7]==15 && q[8]==0x82)return Reply("00 02 9F 00 00 00 09 0F 82 01 05 00");
                var reply=frames[index++];
                if(q[89]!=Protocol.Checksum(q) || !q.Skip(2).Take(7).SequenceEqual(reply.Skip(2).Take(7)) ||
                   q[8]<0x80 || (q[7]==15 && (q[9]!=1 || q[10]!=5)) || q[11]!=0)
                    throw new Exception("Unexpected light request");
                return reply;
            },1,false).Light.ToString();
        } catch(InvalidDataException e) { result=e.Message; }
        catch(InactiveJoroException e) { result=e.Message; }
        Check(index==frames.Length && result.StartsWith(expected),name);
    }
    internal static int RunOffline()
    {
        try { RunTests(); return 0; }
        catch(Exception e) {
            Console.Error.WriteLine("Offline test failed after "+count+" checks. "+e);
            return 1;
        }
    }
    static void RunTests()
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
        InfoTest("info snapshot","1000 Hz",-1,null);
        InfoTest("normal mode","likely normal (code 00)",-1,null);
        InfoTest("driver mode inference","likely driver (code 03)",12,"00 02 9F 00 00 00 01 00 84 03");
        InfoTest("unknown mode","unknown (code 7F)",12,"00 02 9F 00 00 00 01 00 84 7F");
        InfoTest("mode reply length","Invalid info",12,"00 02 9F 00 00 00 02 00 84 00 00");
        InfoTest("US layout","US English (en_US) (code 01)",-1,null);
        InfoTest("edition inference","possibly black (code 00, raw layout 01-00)",-1,null);
        InfoTest("unmapped layout","Physical layout: unmapped (code FE)",13,"00 02 9F 00 00 00 02 00 86 FE 00");
        InfoTest("unmapped edition","Edition: unmapped (code FE, raw layout 01-FE)",13,"00 02 9F 00 00 00 02 00 86 01 FE");
        InfoTest("poll disagreement","unverified",6,"00 02 9F 00 00 00 02 00 C0 00 10");
        InfoTest("power saving","reduced, consistent with power saving",6,"00 02 9F 00 00 00 02 00 C0 00 20");
        InfoTest("poll reply length","Invalid info",6,"00 02 9F 00 00 00 01 00 C0 00 08");
        InfoTest("wrong LED","Invalid info",10,"00 02 9F 00 00 00 03 0F 84 01 08 00");
        InfoTest("info checksum","Invalid info",7,null);
        InfoTest("info disconnected","disconnected",15,"00 02 1F 00 00 00 31 00 BF 02 00 00 FD 00 02 DA");
        InfoTest("static effect","effect: Static",-1,null);
        InfoTest("off effect","effect: Off",14,"00 02 9F 00 00 00 09 0F 82 01 05 00 00 00 01 00 FF 00");
        InfoTest("breathing effect","effect: Breathing",14,"00 02 9F 00 00 00 09 0F 82 01 05 02 00 00 01 00 FF 00");
        InfoTest("reject truncated static","effect: Unavailable",14,"00 02 9F 00 00 00 06 0F 82 01 05 01 00 00 00");
        InfoTest("wrong effect selector","effect: Unavailable",14,"00 02 9F 00 00 00 09 0F 82 01 08 01 00 00 01 00 FF 00");
        InfoTest("effect checksum","effect: Unavailable",14,null);
        InfoTest("unknown effect","effect: Unknown",14,"00 02 9F 00 00 00 09 0F 82 01 05 EF 00 00 01 00 FF 00");

        var lit=Reply("00 02 9F 00 00 00 03 0F 84 01 05 0C");
        var legacy=Reply("00 02 9F 00 00 00 01 00 85 01");
        var saving=Reply("00 02 9F 00 00 00 02 00 C0 00 20");
        var normal=Reply("00 02 9F 00 00 00 02 00 C0 00 08");
        var cycle=Reply("00 02 9F 00 00 00 09 0F 82 01 05 03 00 00 01 00 FF 00");
        var frames=new Queue<byte[]>(new[]{active,legacy,saving,lit,cycle,active,
            active,legacy,normal,Reply("00 02 9F 00 00 00 03 0F 84 02 05 0C"),Reply("00 02 9F 00 00 00 09 0F 82 02 05 00 00 00 01 00 FF 00"),active,active,legacy,lit,lit,lit,lit,cycle,active});
        Func<byte[],byte[]> next=q=>frames.Dequeue();
        var live=Protocol.TrackLive(next,1,false);
        Check(live.Reduced && live.Light==12,"live power saving and light");
        Check(live.Effect=="Spectrum cycling","live cycling effect");
        live=Protocol.TrackLive(next,2,false);
        Check(live.OneK && !live.Reduced && live.Light==12,"live restore on red");
        live=Protocol.TrackLive(next,1,false);
        Check(!live.OneK && !live.Reduced && live.Light==12 && frames.Count==0,"invalid polling clears mode only");
        string[] colors={"Unknown","White","Red","Green","Blue","Cyan"};
        for(int n=1;n<=5;n++){
            frames.Enqueue(active);
            frames.Enqueue(Reply("00 02 9F 00 00 00 01 05 84 0"+n));
            if(n!=5)frames.Enqueue(Reply("00 02 9F 00 00 00 02 07 83 03 84"));
            frames.Enqueue(legacy);frames.Enqueue(normal);
            frames.Enqueue(Reply("00 02 9F 00 00 00 03 0F 84 0"+n+" 05 0C"));
            frames.Enqueue(Reply(n>=4?"00 02 9F 00 00 00 06 0F 82 0"+n+" 05 03 00 00 00":"00 02 9F 00 00 00 09 0F 82 0"+n+" 05 03 00 00 01 00 FF 00"));
            frames.Enqueue(active);
            live=Protocol.TrackLive(next,5,true,900);
            Check(live.Profile==n && Protocol.ProfileColor(n)==colors[n] && live.OneK &&
                live.Light==12 && live.Effect=="Spectrum cycling" && frames.Count==0,"profile "+colors[n]);
        }
        var green=Reply("00 02 9F 00 00 00 01 05 84 03");
        var greenLight=Reply("00 02 9F 00 00 00 03 0F 84 03 05 B3");
        var greenStatic=Reply("00 02 9F 00 00 00 09 0F 82 03 05 01 00 00 01 00 FF 00");
        var minute=Reply("00 02 9F 00 00 00 02 07 83 00 3C");
        frames=new Queue<byte[]>(new[]{active,green,minute,legacy,normal,greenLight,greenStatic,active});
        live=Protocol.TrackLive(next,2,true,900);
        Check(live.Light==179 && live.Effect=="Static","green lighting selectors");
        Check(live.Profile==3 && live.IdleSeconds==60,"timer refreshed on profile change");
        frames=new Queue<byte[]>(new[]{active,green,Reply("00 04 9F 00 00 00 02 07 83 00 00"),legacy,normal,greenLight,greenStatic,active});
        live=Protocol.TrackLive(next,2,true,900);
        Check(live.Profile==3 && live.OneK && live.IdleSeconds==-1,"failed timer clears old value");
        frames=new Queue<byte[]>(new[]{active,green,minute,legacy,normal,greenLight,greenStatic,active});
        live=Protocol.TrackLive(next,3,true,live.IdleSeconds);
        Check(live.IdleSeconds==60,"retry unavailable timer");
        frames=new Queue<byte[]>(new[]{active,Reply("00 04 9F 00 00 00 01 05 84 00"),legacy,normal,lit,cycle,active});
        live=Protocol.TrackLive(next,4,true);
        Check(live.Profile==-1 && live.OneK && live.Light==12 && frames.Count==0,"profile failure isolated");
        Check(Protocol.ProfileColor(6)=="Unknown" && Protocol.ProfileColor(0)=="Unknown","unrecognized profiles");
        LightTest("one brightness step","12",active,lit,active);
        LightTest("backlight restored","0",active,Reply("00 02 9F 00 00 00 03 0F 84 01 05 00"),active);
        LightTest("inactive light guard","Wake",Reply("00 02 1F 00 00 00 31 00 BF 02 00 00 FD 00 02 DA"));
        DashboardFailureTest();
        LightTest("light interrupted","Wake",active,lit,empty);
        var wrong=Reply("00 02 9F 00 00 00 03 0F 84 01 08 0C");
        LightTest("light wrong selector","-1",active,wrong,wrong,wrong,active);
        LightTest("light retry","12",active,wrong,lit,active);
        Console.WriteLine(count+" checks passed. No USB access.");
    }
}
