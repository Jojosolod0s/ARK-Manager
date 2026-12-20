using System;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.IO.Compression;
using System.Security.Cryptography;

public static class Core {
 public static string Read(string f){return File.Exists(f)?File.ReadAllText(f):"";}
 public static void Write(string f,string s){
 Directory.CreateDirectory(Path.GetDirectoryName(f));string t=f+"."+Guid.NewGuid()+".tmp";
 try{using(var stream=File.Open(t,FileMode.CreateNew,FileAccess.Write)){var bytes=new UTF8Encoding(false).GetBytes(s??"");stream.Write(bytes,0,bytes.Length);stream.Flush(true);}
 if(File.Exists(f))File.Replace(t,f,f+".prev");else File.Move(t,f);}
 finally{if(File.Exists(t))File.Delete(t);}}
 static bool Eq(string a,string b){return string.Equals(a,b,StringComparison.OrdinalIgnoreCase);}
 public static string Get(string text,string section,string key,string def=""){
 bool active=false;string val=def;
 foreach(string str in text.Split('\n')){
 var line=str.Trim();if(line.StartsWith("["))active=Eq(line,"["+section+"]");
 int i=line.IndexOf('=');if(active&&i>0&&Eq(line.Substring(0,i).Trim(),key))val=line.Substring(i+1).Trim();}
 return val;}
 public static string Set(string text,string section,string key,string value){
 var list=new List<string>();bool active=false,found=false;
 foreach(var str in Regex.Split(text.TrimEnd('\r','\n'),"\\r?\\n")){
 string line=str.Trim();
 if(line.StartsWith("[")){active=Eq(line,"["+section+"]");list.Add(str);if(active&&!found){list.Add(key+"="+value);found=true;}continue;}
 if(active&&Eq(line.Split('=')[0].Trim(),key))continue;
 list.Add(str);}
 if(!found){list.Add("["+section+"]");list.Add(key+"="+value);}
 return string.Join("\r\n",list)+"\r\n";}
 public static string Secret(){byte[] bytes=new byte[16];using(var r=RandomNumberGenerator.Create())r.GetBytes(bytes);return BitConverter.ToString(bytes).Replace("-","");}
 public static string Safe(string text){return Regex.Replace(text,@"(?i)((?:ServerAdminPassword|ServerPassword|password|enablecheats)\s*[= ]\s*)[^?\r\n]*","$1••••");}
 public static string[] Players(string text){return text.Split('\n').Select(s=>s.Trim()).Where(s=>Id(s)!="").ToArray();}
 public static string Id(string text){return Regex.Match(text.Trim(),@"(?i)\b[a-z0-9]{32}$").Value;}
 static void Send(BinaryWriter w,int id,int type,string s){
 var b=Encoding.UTF8.GetBytes(s);w.Write(b.Length+10);w.Write(id);w.Write(type);w.Write(b);w.Write((short)0);w.Flush();}
 static string Packet(BinaryReader r,out int id,out int type){
 int len=r.ReadInt32();if(len<10||len>1048576)throw new IOException("Respuesta RCON inválida.");
 id=r.ReadInt32();type=r.ReadInt32();byte[] data=r.ReadBytes(len-8);
 if(data.Length!=len-8)throw new EndOfStreamException();return Encoding.UTF8.GetString(data,0,len-10).TrimEnd('\0');}
 public static string Command(int port,string key,string command,Action<TcpClient> verify){
 if(key=="")throw new Exception("Activa RCON al iniciar desde 2.0.");
 using(var c=new TcpClient()){
 var async=c.BeginConnect("127.0.0.1",port,null,null);if(!async.AsyncWaitHandle.WaitOne(3000))throw new TimeoutException("RCON sin conexión.");c.EndConnect(async);verify(c);
 c.ReceiveTimeout=command.Equals("SaveWorld",StringComparison.OrdinalIgnoreCase)?45000:6000;c.SendTimeout=4000;
 var stream=c.GetStream();var w=new BinaryWriter(stream);var r=new BinaryReader(stream);int id,t;
 Send(w,11,3,key);Packet(r,out id,out t);if(t==0)Packet(r,out id,out t);
 if(id!=11||t!=2)throw new Exception("ASA rechazó la clave administrativa.");
 Send(w,12,2,command);if(command.Equals("DoExit",StringComparison.OrdinalIgnoreCase))return "Cierre solicitado";
 var result=Packet(r,out id,out t);if(id!=12)throw new IOException("Respuesta inesperada de ASA.");return result.Trim();}
 }
 static string[] Files(string dir){
 var files=new List<string>();
 foreach(string p in Directory.GetFileSystemEntries(dir)){
 var a=File.GetAttributes(p);if((a&FileAttributes.ReparsePoint)!=0)throw new Exception("Se encontró un enlace en Saved. Revisa "+p);
 if((a&FileAttributes.Directory)!=0)files.AddRange(Files(p));else files.Add(p);}
 return files.ToArray();}
 static bool Excluded(string path){return Regex.IsMatch(path,@"(?i)^(Logs|Crashes|Temp|Demos)[\\/]")||path.EndsWith(".prev");}
 static string Stamp(string p){var f=new FileInfo(p);return p+"|"+f.Length+"|"+f.LastWriteTimeUtc.Ticks;}
 public static void Backup(string dir,string file,CompressionLevel compression=CompressionLevel.Fastest){
 var temp=file+".part";int n=dir.Length+1;Func<string[]> paths=()=>Files(dir).Where(p=>!Excluded(p.Substring(n))).OrderBy(p=>p).ToArray();
 var fs=paths();var before=fs.Select(Stamp).ToArray();
 try{
 using(var stream=File.Open(temp,FileMode.CreateNew,FileAccess.Write))using(var z=new ZipArchive(stream,ZipArchiveMode.Create)){
 foreach(var p in fs){var entry=z.CreateEntry(p.Substring(n).Replace('\\','/'),compression);entry.LastWriteTime=File.GetLastWriteTime(p);using(var input=File.OpenRead(p))using(var output=entry.Open())input.CopyTo(output);}}
 if(!before.SequenceEqual(paths().Select(Stamp)))throw new IOException("Saved cambió durante la copia. Reintenta con ARK detenido.");
 Manager.Seal42(temp,file);
 }finally{if(File.Exists(temp))File.Delete(temp);}
 }
 public static string Restore(string dir,string file){
 dir=Path.TrimEndingDirectorySeparator(Path.GetFullPath(dir));
 string old=dir+"-anterior-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"),stage=dir+"-tmp-"+Guid.NewGuid();
 Directory.CreateDirectory(stage);
 try{
 using(var stream=File.OpenRead(file))using(var z=new ZipArchive(stream,ZipArchiveMode.Read)){
 bool valid=false;
 foreach(var entry in z.Entries){
 string name=entry.FullName.Replace('\\','/');
 if(name.Contains(":")||name.Split('/').Any(p=>p==".."||p=="."||p.EndsWith(" ")))throw new IOException("Ruta no válida en el ZIP.");
 string dest=Path.GetFullPath(Path.Combine(stage,name));
 if(!dest.StartsWith(stage+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new IOException("Ruta fuera de Saved.");
 if(name.EndsWith("/"))continue;
 if(name.Equals("Config/WindowsServer/GameUserSettings.ini",StringComparison.OrdinalIgnoreCase))valid=true;
 Directory.CreateDirectory(Path.GetDirectoryName(dest));using(var input=entry.Open())using(var output=File.Open(dest,FileMode.CreateNew,FileAccess.Write)){input.CopyTo(output);if(output.Length!=entry.Length)throw new IOException("Archivo incompleto en el ZIP.");}File.SetLastWriteTime(dest,entry.LastWriteTime.LocalDateTime);}
 if(!valid)throw new IOException("La copia no contiene GameUserSettings.ini.");}
 bool exists=Directory.Exists(dir);if(exists)Directory.Move(dir,old);
 try{Directory.Move(stage,dir);}catch{if(exists)Directory.Move(old,dir);throw;}
 return exists?old:"";
 }finally{if(Directory.Exists(stage))Directory.Delete(stage,true);}
 }
}
