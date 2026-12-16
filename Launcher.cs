using System;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Diagnostics;
using System.Windows.Forms;
using System.Threading;
using System.Text;
class Launcher {
 static string dir=AppDomain.CurrentDomain.BaseDirectory;
 static string current=Path.Combine(dir,"ARK-Core.pkg"), backup=current+".bak";
 const string url="https://github.com/Hotab4ik/ARK-Portable/releases/latest/download/ARK-Core.pkg";
 static void Log(string msg){try{File.AppendAllText(Path.Combine(dir,"SteamCheck.log"),DateTime.Now.ToString("s")+" "+msg+Environment.NewLine);}catch{}}
 static Version Verify(byte[] package,out byte[] exe){
 if(package.Length<405 || package.Length>4194304)throw new InvalidDataException();
 byte[] signature=new byte[384];Array.Copy(package,signature,384);
 byte[] body=new byte[package.Length-384];Array.Copy(package,384,body,0,body.Length);
 using(var rsa=new RSACryptoServiceProvider()){
 rsa.PersistKeyInCsp=false;
 using(var reader=new StreamReader(typeof(Launcher).Assembly.GetManifestResourceStream("pub")))
 rsa.FromXmlString(reader.ReadToEnd());
 if(!rsa.VerifyData(body,"SHA256",signature))throw new InvalidDataException("Invalid update signature");}
 var v=Version.Parse(Encoding.ASCII.GetString(body,0,20).Trim());
 exe=new byte[body.Length-20];Array.Copy(body,20,exe,0,exe.Length);
 return v;
 }
 static byte[] Download(){
 ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
 var r=(HttpWebRequest)WebRequest.Create(url);r.Timeout=6500;r.ReadWriteTimeout=6500;r.UserAgent="ARK-Portable";
 using(var response=r.GetResponse())using(var stream=response.GetResponseStream())using(var m=new MemoryStream()){
 byte[] b=new byte[16384];int n;while((n=stream.Read(b,0,b.Length))>0){m.Write(b,0,n);if(m.Length>4194304)throw new InvalidDataException();}
 return m.ToArray();}
 }
 static int Run(byte[] exe,Version v,bool check){
 var path=Path.Combine(dir,"ARK-Core-"+v+".exe");
 if(!File.Exists(path)||!Equal(File.ReadAllBytes(path),exe))File.WriteAllBytes(path,exe);
 using(var f=File.Open(path,FileMode.Open,FileAccess.Read,FileShare.Read)){
 using(var sha=SHA256.Create())if(!Equal(sha.ComputeHash(f),sha.ComputeHash(exe)))throw new InvalidDataException();
 using(var p=Process.Start(new ProcessStartInfo(path,check?"--health":""){UseShellExecute=false,WorkingDirectory=dir})){
 if(check&&!p.WaitForExit(8000)){p.Kill();return 1;}p.WaitForExit();return p.ExitCode;}}
 }
 static bool Equal(byte[] a,byte[] b){if(a.Length!=b.Length)return false;for(int i=0;i<a.Length;i++)if(a[i]!=b[i])return false;return true;}
 static void Install(byte[] package,Version v){
 byte[] next;var version=Verify(package,out next);if(version<=v)return;
 if(Run(next,version,true)!=0)throw new InvalidDataException("Startup test failed");
 string temp=current+".new";File.WriteAllBytes(temp,package);
 File.Replace(temp,current,backup);Log("Updated to "+version);
 }
 [STAThread] static int Main(string[] args){
 try{using(var guard=new Mutex(true,"Local\\ARKPortableUpdater",out created)){
 if(!created)return 0;
 bool test=args.Length==1&&args[0]=="--test";byte[] exe;Version version;
 try{version=Verify(File.ReadAllBytes(current),out exe);}
 catch{if(test||!File.Exists(backup))throw;byte[] recovery=File.ReadAllBytes(backup);version=Verify(recovery,out exe);File.WriteAllBytes(current,recovery);Log("Recovered "+version);}
 if(test)return Run(exe,version,true);
 if(!File.Exists(Path.Combine(dir,"offline.txt"))&&(Control.ModifierKeys&Keys.Shift)==0){
 try{Install(Download(),version);version=Verify(File.ReadAllBytes(current),out exe);}
 catch(Exception e){Log("Skipped update: "+e.Message);}}
 return Run(exe,version,false);
 }}catch(Exception e){Log(e.Message);if(args.Length==0)MessageBox.Show(e.Message,"ARK Portable");return 1;}
 }
 static bool created;
}
