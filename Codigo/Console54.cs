using System;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Model52;

internal static class Feed54{
 internal static readonly string[] Names={"ASA","SteamCMD","Playit"};
 static readonly object gate=new();
 internal static string Delta(string before,string after){
 if(after.StartsWith(before,StringComparison.Ordinal))return after.Substring(before.Length);
 if(before.Length>=48){
 var marker=before.Substring(before.Length-48);
 int pos=after.LastIndexOf(marker,StringComparison.Ordinal);
 if(pos>=0&&pos+48<=before.Length&&before.EndsWith(after.Substring(0,pos+48),StringComparison.Ordinal))return after.Substring(pos+48);}
 return after;}
 internal static string Clean(string raw){
 var s=Regex.Replace(raw,@"\x1B\[[0-?]*[ -/]*[@-~]","");s=Regex.Replace(s,@"[\x00-\x08\x0B-\x1F]","");
 if(Regex.IsMatch(s,@"(?i)claim|authorization|password|passwd|token|clave|secret|webhook|api.?key|enablecheats|bearer|authkey|login code|session.?key"))return "[Línea privada omitida]";
 return Manager.Sanitize(s.Length>2400?s.Substring(0,2400):s);}
 internal static int Kind(string s){
 if(s.Contains("[RCON]"))return 5;
 if(Regex.IsMatch(s,"(?i)fatal|error|fail|exception|crash|falló"))return 1;
 if(Regex.IsMatch(s,"(?i)warning|warn|timeout|aviso"))return 2;
 if(Regex.IsMatch(s,@"(?i)\bmods?\b|modid|curseforge|LogMod"))return 3;
 if(Regex.IsMatch(s,"(?i)advertising for join|startup complete|verified|success|completado|listo para jugar"))return 4;

 if(s.Contains("[panel]"))return 6;return 0;}
 internal static string FileName(string dir,int i)=>Path.Combine(dir,Names[i]+".log");
 internal static void Write(string dir,int i,string line){
 if(string.IsNullOrWhiteSpace(line))return;
 try{lock(gate){
 Directory.CreateDirectory(dir);var file=FileName(dir,i);
 if(File.Exists(file)&&new FileInfo(file).Length>=2097152)File.Move(file,file+".1",true);
 using var fs=new FileStream(file,FileMode.Append,FileAccess.Write,FileShare.ReadWrite|FileShare.Delete);
 var data=Encoding.UTF8.GetBytes(DateTime.Now.ToString("HH:mm:ss")+"  "+Clean(line)+"\r\n");fs.Write(data);
 }}catch(IOException){}catch(UnauthorizedAccessException){}}
 internal static string Tail(string file){
 try{if(!File.Exists(file))return "";
 using var stream=new FileStream(file,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete);
 bool cut=stream.Length>48000;if(cut)stream.Seek(-48000,SeekOrigin.End);
 using var r=new StreamReader(stream);if(cut)r.ReadLine();
 return r.ReadToEnd().Replace("\r","");}catch(IOException){return "";}catch(UnauthorizedAccessException){return "Error de acceso al registro.";}}
 internal static string Args(string args,bool integrated)=>integrated?Regex.Replace(args,@" -log(?= |$)"," -stdout -FullStdOutLogOutput"):args;
 static Process Redirect(string file,string args,string dir,int i){
 var info=new ProcessStartInfo(file,args){WorkingDirectory=Path.GetDirectoryName(file),UseShellExecute=false,CreateNoWindow=true,WindowStyle=i==0?ProcessWindowStyle.Hidden:ProcessWindowStyle.Normal,RedirectStandardOutput=true,RedirectStandardError=true,RedirectStandardInput=true};
 var p=new Process{StartInfo=info};
 p.OutputDataReceived+=(o,e)=>{if(e.Data!=null)Write(dir,i,e.Data);};
 p.ErrorDataReceived+=(o,e)=>{if(e.Data!=null)Write(dir,i,"[stderr] "+e.Data);};
 p.Start();p.BeginOutputReadLine();p.BeginErrorReadLine();return p;}
 // Separate reader owns the pipes until the child exits, even after closing WPF.
 internal static void Reader(){
 try{
 using var input=new StreamReader(Console.OpenStandardInput(),Encoding.UTF8);
 using var output=new StreamWriter(Console.OpenStandardOutput(),new UTF8Encoding(false)){AutoFlush=true};
 var i=int.Parse(input.ReadLine());var file=input.ReadLine();var args=input.ReadLine();var dir=input.ReadLine();
 if(i!=0&&i!=2||!Path.IsPathFullyQualified(file)||!Path.IsPathFullyQualified(dir)||!file.EndsWith(".exe",StringComparison.OrdinalIgnoreCase))return;
 using var child=Redirect(file,args,dir,i);
 try{output.WriteLine(child.Id);}catch(IOException){}
 Write(dir,i,"[panel] Proceso iniciado · PID "+child.Id);
 child.WaitForExit();Write(dir,i,"[panel] Proceso finalizado · código "+child.ExitCode);
 }catch(Exception){Environment.ExitCode=1;}}
 internal static Process Launch(string file,string args,string dir,int i,bool integrated){
 Directory.CreateDirectory(dir);
 if(!integrated){var ext=Process.Start(new ProcessStartInfo(file,args){WorkingDirectory=Path.GetDirectoryName(file),UseShellExecute=false});
 Write(dir,i,"[panel] Inicio con consola externa · PID "+ext.Id);return ext;}
 if(i==1)return Redirect(file,args,dir,i);
 if(new[]{file,args,dir}.Any(s=>s.IndexOfAny(new[]{'\r','\n'})>=0))throw new IOException("Ruta o parámetros inválidos.");
 var info=new ProcessStartInfo(Environment.ProcessPath,"--lector54"){UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardOutput=true,StandardInputEncoding=new UTF8Encoding(false)};
 using var reader=Process.Start(info);
 reader.StandardInput.WriteLine(i);reader.StandardInput.WriteLine(file);reader.StandardInput.WriteLine(args);reader.StandardInput.WriteLine(dir);reader.StandardInput.Close();
 var reply=reader.StandardOutput.ReadLineAsync();
 if(!reply.Wait(15000)||!int.TryParse(reply.Result,out var pid))throw new IOException("Inicio sin confirmar. Revisa el proceso antes de reintentar o activa la consola externa.");
 return Process.GetProcessById(pid);}
}
partial class Manager{
 internal string LogDir54=>Path.Combine(local41,"Consolas");
 internal string LogFile54=>log4;
 internal bool external54,keep54=true;
 internal void Pref54(bool ext,bool keep){
 string data=Core.Set(Core.Set(Core.Read(prefs41),"Console","External",ext.ToString()),"Console","Keep",keep.ToString());
 Core.Write(prefs41,data);external54=ext;keep54=keep;}
 Process Run(string path,string args){
 int source=Server43.Same(path,exe)?0:Path.GetFileName(path).Equals("steamcmd.exe",StringComparison.OrdinalIgnoreCase)?1:2;
 var cluster=source==0?Cluster61.Load():null;if(source==0)args=Feed54.Args(cluster.Prepare(profile,args),!external54);
 var proc=Feed54.Launch(path,args,LogDir54,source,!external54);cluster?.Mark(profile,proc);if(source==0&&!external54)Watch541(proc.Id);return proc;}
 internal bool ConsolePage54(Model52.Control c)=>pages.Count>5&&c==pages[5];
 internal string Rcon54=>"TCP "+Port()+" · "+rcState.Text;
 internal bool Busy54=>busy;
 internal string Answers54=>responses.Text;
 internal void Submit54(string text){if(busy||string.IsNullOrWhiteSpace(text))return;command.Text=text;Job(Send);}
 internal string Prev54(int delta){browse=Math.Clamp(browse+delta,0,sent.Count);return browse==sent.Count?"":sent[browse];}
 internal string Complete54(string text)=>command.AutoCompleteCustomSource.FirstOrDefault(c=>c.StartsWith(text,StringComparison.OrdinalIgnoreCase))??text;
 bool? lastPlay54;
 internal void MonitorPlay54(){
 bool active=IsPlay();if(active==lastPlay54)return;lastPlay54=active;
 Feed54.Write(LogDir54,2,active?"[panel] Agente detectado en Windows · conexión externa sin verificar":"[panel] Sin agente detectado en Windows");}
 internal bool Play54()=>IsPlay();
 internal bool Steam54()=>Active("steamcmd");
 internal bool Asa54(){using var p=Ark();return p!=null;}
 internal void PlayStart54(){if(!busy)Job(Play);}
 internal void SteamStart54(){if(!busy)Job(()=>Update581(true));}
 async void Close54(){
 await Task.Yield();
 if(busy||IsDisposed)return;
 await Task.Yield();Job(()=>Stop(false));
 while(busy)await Task.Delay(200);
 try{if(!IsDisposed&&!Asa54())Close();}catch(Exception ex){Fail(ex);}}
}
