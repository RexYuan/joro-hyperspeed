using System;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
internal static class JoroHubInfo {
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]static extern SafeFileHandle CreateFile(string path,uint access,int share,IntPtr sa,int mode,int flags,IntPtr template);
 [DllImport("kernel32.dll",SetLastError=true)]static extern bool DeviceIoControl(SafeFileHandle h,uint code,byte[] input,int n,[Out] byte[] output,int len,out int used,IntPtr overlapped);
 static byte[] Read(string path,int port){
 using(var h=CreateFile(path,0,3,IntPtr.Zero,3,0,IntPtr.Zero)){
 if(h.IsInvalid)return null;
 var b=new byte[4096];var q=new byte[4096];q[0]=(byte)port;int used;
 if(!DeviceIoControl(h,0x220448,q,q.Length,b,b.Length,out used,IntPtr.Zero))return null;
 if(used<35 || BitConverter.ToUInt16(b,12)!=0x1532)return null;
 int pid=BitConverter.ToUInt16(b,14);
 if(pid!=0x02cd && pid!=0xfd)return null;
 Array.Resize(ref b,used); return b;
 }}
 [DllImport("cfgmgr32.dll",CharSet=CharSet.Unicode)]
 static extern int CM_Get_Device_Interface_List_Size(out uint n,ref Guid g,string id,uint flags);
 [DllImport("cfgmgr32.dll",CharSet=CharSet.Unicode)]
 static extern int CM_Get_Device_Interface_List(ref Guid g,string id,[Out] char[] list,uint n,uint flags);
 public static int Show(){
    var g=new Guid("f18a0e88-c30c-11d0-8815-00a0c906bed8");
    uint n;
    if(CM_Get_Device_Interface_List_Size(out n,ref g,null,0)!=0)return 1;
    char[] paths=new char[n];
    if(CM_Get_Device_Interface_List(ref g,null,paths,n,0)!=0)return 1;
    bool found=false;
    foreach(string path in new string(paths).Split(new[]{'\0'},StringSplitOptions.RemoveEmptyEntries)){
        for(int port=1;port<=32;port++){
            // IOCTL_USB_GET_NODE_CONNECTION_INFORMATION_EX with packed USB_PIPE_INFO entries.
            byte[] b=Read(path,port);
            if(b==null)continue;
            uint count=BitConverter.ToUInt32(b,27);
            for(int i=0;i<count;i++){
                int p=35+11*i;
                if(p+7>b.Length)break;
                if(b[p+1]!=5 || (b[p+3]&3)!=3 || b[p+2]<128)continue;
                found=true;
                Console.WriteLine("1532:{0:X4} speedCode={1} endpoint=0x{2:X2} maxBytes={3} bInterval={4}",
                    BitConverter.ToUInt16(b,14),b[23],b[p+2],BitConverter.ToUInt16(b,p+4),b[p+6]);
            }
        }
    }
    if(!found)Console.WriteLine("No matching interrupt IN pipes visible. Check connection and hub access.");
    return found?0:1;
 }
}
