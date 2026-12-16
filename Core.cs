using System;
using System.IO;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Diagnostics;
using System.Threading;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Windows.Forms;
partial class Ark {
 static string root; const string file="ASADedicatedManager.exe";
 static string home=AppDomain.CurrentDomain.BaseDirectory, path, log=Path.Combine(home,"SteamCheck.log");
 static string Hash(byte[] bytes){using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(bytes)).Replace("-","");}
 static void Log(string s){try{File.AppendAllText(log,DateTime.Now.ToString("s")+" "+s+Environment.NewLine);}catch{}}
 static string Parse(string s){
 string v=s.Replace("\"","").Replace("{"," ").Replace("}"," ");
 var m=Regex.Match(v,@"\b2430931\s+manifests\s+public\s+gid\s+(\d{10,20})\b[\s\S]{0,8000}?\bbranches\s+public\s+buildid\s+(\d+)\s+timeupdated\s+(\d{10})\b");
 if(!m.Success)throw new Exception("Нет данных public для ARK в ответе SteamCMD.");
 string gid=m.Groups[1].Value,build=m.Groups[2].Value,time=m.Groups[3].Value;
 Log("build "+build+" gid "+gid+" time "+time);
 return "{'status':'success','data':{'2430930':{'depots':{'2430931':{'manifests':{'public':{'gid':'G'}}},'branches':{'public':{'buildid':'B','timeupdated':'T'}}}}}}".Replace("'","\"").Replace("G",gid).Replace("B",build).Replace("T",time);
 }
 static string Fetch(){
 string dir=SteamDir();
 var pi=new ProcessStartInfo(Path.Combine(dir,"steamcmd.exe"),"+login anonymous +app_info_update 1 +app_info_print 2430930 +quit");
 pi.WorkingDirectory=dir;pi.UseShellExecute=false;pi.CreateNoWindow=true;pi.RedirectStandardOutput=true;
 using(var p=Process.Start(pi)){
 var output=p.StandardOutput.ReadToEndAsync();
 if(!p.WaitForExit(180000)){p.Kill();throw new Exception("SteamCMD timeout");}
 if(p.ExitCode!=0||!output.Wait(4000)||!output.Result.Contains("Waiting for user info...OK"))throw new Exception("SteamCMD login failed");
 return Parse(output.Result);}
 }
 static string data;static DateTime last;static int busy;
 static void Refresh(){
 if(Interlocked.Exchange(ref busy,1)!=0)return;
 try{var s=Fetch();lock(home){data=s;last=DateTime.UtcNow;}}
 catch(Exception e){Log(e.Message);}
 finally{Interlocked.Exchange(ref busy,0);}
 }
 static void Respond(TcpClient c){
 using(c){try{c.ReceiveTimeout=2500;c.SendTimeout=2500;var st=c.GetStream();var reader=new StreamReader(st,Encoding.ASCII);
 string line=reader.ReadLine();if(line==null||!line.StartsWith("GET /v1/info/2430930 "))return;
 for(int i=0;i<80;i++)if(String.IsNullOrEmpty(reader.ReadLine()))break;
 string body;double age;lock(home){age=(DateTime.UtcNow-last).TotalSeconds;body=data;}
 if(age>90)ThreadPool.QueueUserWorkItem(x=>Refresh());
 if(age>300)body=null;
 string code=body==null?"503 Service Unavailable":"200 OK";body=body??"{\"status\":\"failed\"}";
 byte[] b=Encoding.ASCII.GetBytes("HTTP/1.1 "+code+"\r\nContent-Type: application/json\r\nContent-Length: "+body.Length+"\r\nConnection: close\r\n\r\n"+body);
 st.Write(b,0,b.Length);Log(code);
 }catch(Exception e){Log(e.Message);}}
 }

 static byte[] Patch(byte[] from){
 if(Hash(from)!="3F812F4B95BC2EFA85FD2CAD8C7D1EC725F1B535170E293162BAEF621AB72EAC" && Hash(from)!="2843122CC72A90656906ABF8976B285716ACC9EFD680DE4297912E580F874163")throw new Exception("Неизвестная версия EXE. Изменения не внесены.");
 byte[] b=(byte[])from.Clone(),url=Encoding.Unicode.GetBytes("http://127.0.0.1:48261/v1/info/2430930");
 int i=1420826;Array.Clear(b,i,104);b[i]=(byte)(url.Length+1);url.CopyTo(b,i+1);b[i+2+url.Length]=(byte)(101-url.Length);return b;
 }
 static void Change(byte[] before,byte[] after){for(int n=0;;n++){try{WriteOnce(before,after);return;}catch(IOException e){if(n>=60||((e.HResult & 65535)!=32 && (e.HResult & 65535)!=33))throw;Thread.Sleep(500);}}}
 static void WriteOnce(byte[] before,byte[] after){
 using(var f=File.Open(path,FileMode.Open,FileAccess.ReadWrite,FileShare.None)){
 using(var sha=SHA256.Create()){if(BitConverter.ToString(sha.ComputeHash(f)).Replace("-","")!=Hash(before))throw new Exception("EXE изменился.");}
 try{f.Position=1420826;f.Write(after,1420826,104);f.Flush(true);}
 catch{f.Position=1420826;f.Write(before,1420826,104);throw;}
 }}
 static string SteamDir(){
 string dir=Directory.CreateDirectory(Path.Combine(home,"SteamCMD")).FullName;
 string target=Path.Combine(dir,"steamcmd.exe");
 if(File.Exists(target))return dir;
 string tmp=target+"."+Guid.NewGuid().ToString("N");
 try{
 string local=Path.Combine(root,@"SteamCMDInstall\steamcmd.exe");
 if(File.Exists(local)) File.Copy(local,tmp);
 else{
 ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
 using(var wc=new WebClient())
 using(var stream=new MemoryStream(wc.DownloadData("https://steamcdn-a.akamaihd.net/client/installer/steamcmd.zip")))
 using(var zip=new System.IO.Compression.ZipArchive(stream)){
 var entry=zip.GetEntry("steamcmd.exe");
 if(entry==null||entry.Length>50000000)throw new Exception("Не найден SteamCMD в архиве Valve.");
 using(var input=entry.Open())using(var output=File.Create(tmp))input.CopyTo(output);
 }}
 File.Move(tmp,target);
 }finally{if(File.Exists(tmp))File.Delete(tmp);}
 return dir;
 }
 static string remembered=Path.Combine(home,"ManagerPath.txt");
 static string Find(){
 if(File.Exists(remembered)){var known=File.ReadAllText(remembered).Trim();if(Path.IsPathRooted(known)&&String.Equals(Path.GetFileName(known),file,StringComparison.OrdinalIgnoreCase)&&File.Exists(known))return known;}
 var list=new System.Collections.Generic.List<string>();
 Action<string> add=p=>{if(File.Exists(p)&&!list.Exists(x=>String.Equals(x,p,StringComparison.OrdinalIgnoreCase)))list.Add(p);};
 add(Path.Combine(home,file));add(Path.GetFullPath(Path.Combine(home,"..",file)));
 foreach(var d in DriveInfo.GetDrives())if(d.DriveType==DriveType.Fixed&&d.IsReady)
 add(Path.Combine(d.Name,"ASADedicatedManager",file));
 foreach(var p in new[]{Environment.SpecialFolder.ProgramFiles,Environment.SpecialFolder.ProgramFilesX86,Environment.SpecialFolder.LocalApplicationData})
 add(Path.Combine(Environment.GetFolderPath(p),"ASADedicatedManager",file));
 foreach(var key in new[]{"HKEY_LOCAL_MACHINE","HKEY_CURRENT_USER"})
 foreach(var sub in new[]{@"\SOFTWARE\",@"\SOFTWARE\WOW6432Node\"}){
 var p=Microsoft.Win32.Registry.GetValue(key+sub+@"Microsoft\Windows\CurrentVersion\App Paths\"+file,"",null) as string;
 if(p!=null)add(p.Trim('"'));}
 if(list.Count==1)return list[0];
 using(var dlg=new OpenFileDialog()){dlg.Title="Выберите ASADedicatedManager.exe версии 3.8.2.5";dlg.Filter="ASA Dedicated Manager|"+file;
 if(list.Count>0)dlg.InitialDirectory=Path.GetDirectoryName(list[0]);
 return dlg.ShowDialog()==DialogResult.OK?dlg.FileName:null;}
 }
 static void Idle(){if(Process.GetProcessesByName("ASADedicatedManager").Length!=0)throw new Exception("Полностью закройте менеджер, включая значок в трее.");}
 static string backup;
 static byte[] Prepare(){
 var original=File.ReadAllBytes(path);
 backup=path+".ark-portable.bak";
 if(Hash(original)=="622EBE869313E8DD7AC5D5DA43640440FBFC7BAF319ED421FC1037FE21460C00"){
 if(!File.Exists(backup)){
 var old=(byte[])original.Clone();
 byte[] url=Encoding.Unicode.GetBytes("https://api.asadedicatedmanager.com/v1/info/2430930");
 old[1420826]=(byte)(url.Length+1);url.CopyTo(old,1420827);old[1420827+url.Length]=0;
 if(Hash(old)!="3F812F4B95BC2EFA85FD2CAD8C7D1EC725F1B535170E293162BAEF621AB72EAC")throw new Exception("Recovery hash mismatch");
 Save(old);
 }
 var prev=File.ReadAllBytes(backup);
 if(Hash(Patch(prev))!=Hash(original))throw new Exception("Копия не подходит.");
 Change(original,prev); original=prev;
 }
 Patch(original);
 return original;
 }
 static void Save(byte[] b){
 if(!File.Exists(backup))File.WriteAllBytes(backup,b);
 if(Hash(File.ReadAllBytes(backup))!=Hash(b))throw new Exception("Найдена другая резервная копия. Сохраните её отдельно.");
 }
 [STAThread] static int Main(string[] args){
 if(args.Length==1 && args[0]=="--health")return Environment.OSVersion.Platform==PlatformID.Win32NT ? 0 : 1;
 try{
 using(var guard=new Mutex(false,"Local\\ARKPortable3825")){if(!guard.WaitOne(0))return 0;try{
 path=Find();if(path==null)return 0;
 root=Path.GetDirectoryName(path);Idle();
 var original=Prepare();
 File.WriteAllText(remembered,path);
 if((Control.ModifierKeys & Keys.Shift)!=0){MessageBox.Show("Восстановление завершено / Restore complete");return 0;}
 var patched=Patch(original);
 Save(original);
 try{data=Fetch();}catch(Exception e){Log(e.Message);Thread.Sleep(2500);data=Fetch();}
 last=DateTime.UtcNow;
 var server=new TcpListener(IPAddress.Loopback,48261);server.ExclusiveAddressUse=true;server.Start();
 try{
 Idle();Change(original,patched);
 try{
 var start=new ProcessStartInfo(path){WorkingDirectory=root,UseShellExecute=true};
 using(var manager=Process.Start(start)){
 while(!manager.HasExited){
 if(server.Pending()){var client=server.AcceptTcpClient();ThreadPool.QueueUserWorkItem(x=>Respond(client));}
 else Thread.Sleep(80);
 }
 }
 }finally{Change(patched,original);Log("Restored "+Hash(File.ReadAllBytes(path)));}
 }finally{server.Stop();}
 }finally{guard.ReleaseMutex();}}
 return 0;
 }catch(Exception e){Log(e.Message);MessageBox.Show(e.Message+"\n\nЖурнал — SteamCheck.log","ARK Portable");return 1;}
 }
}



