// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Security.Cryptography;
internal static partial class Data595{
 internal static readonly string Local=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ARKManager");
 internal static string Target=>Path.Combine(Local,"Datos595");
 internal static string Catalog=>Path.Combine(Local,"Servidores50.tsv");
 static string Key=>Path.Combine(Local,"Modo595",Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(AppContext.BaseDirectory.ToUpperInvariant())))+".txt");
 internal static bool User=>Server43.Same(Storage532.Base,Target);
 internal static bool Ready(string root)=>File.Exists(Path.Combine(root,"Listo595.txt"))&&Directory.Exists(Path.Combine(root,"Panel41"))&&Directory.Exists(Path.Combine(root,"Copias"));
 internal static void Use(bool user){
 if(user&&!Ready(Target))throw new IOException("La copia de usuario está incompleta.");
 Core.Write(Key,user?"usuario":"portatil");}
 internal static void Init(){
 var args=Environment.GetCommandLineArgs().Skip(1).ToArray();
 if(Installed60||!args.Contains("--portatil")&&(args.Contains("--datos-usuario")||Core.Read(Key)=="usuario")){
 if(!Ready(Target))throw new IOException("No están disponibles los datos de usuario. Comprueba "+Target+" o abre con --portatil para consultar la copia original.");
 Server43.CheckPath(Target);Server43.CheckPath(Path.Combine(Target,"Panel41"));Server43.CheckPath(Path.Combine(Target,"Copias"));Storage532.Base=Target;}
 CheckCatalog();Storage532.Init();
 }
 internal static void Log(Exception e){
 try{Directory.CreateDirectory(Local);string f=Path.Combine(Local,"Errores595.log");
 if(File.Exists(f)&&new FileInfo(f).Length>524288)File.Move(f,f+".prev",true);
 File.AppendAllText(f,DateTime.UtcNow.ToString("O")+"  6.0.3  "+e.GetType().Name+" "+e.HResult+" "+e.TargetSite?.DeclaringType?.Name+"."+e.TargetSite?.Name+Environment.NewLine);
 }catch{}}
 static IEnumerable<string> Walk(string path,List<string> empty=null){
 empty?.Add(path);
 foreach(var entry in new DirectoryInfo(path).EnumerateFileSystemInfos()){
 if((entry.Attributes&FileAttributes.ReparsePoint)!=0)throw new IOException("Se encontró un enlace en "+entry.FullName);
 if(entry is DirectoryInfo){foreach(var file in Walk(entry.FullName,empty))yield return file;}
 else yield return entry.FullName;
 }}
 static string Hash(string file,CancellationToken token){
 using var stream=File.OpenRead(file);using var hash=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
 byte[] block=new byte[131072];int n;while((n=stream.Read(block,0,block.Length))>0){token.ThrowIfCancellationRequested();hash.AppendData(block,0,n);}
 return Convert.ToHexString(hash.GetHashAndReset());}
 internal static long Migrate(string source,string target,string catalog,CancellationToken token,Action<int,int,long> report){
 if(Directory.Exists(target)||File.Exists(target))throw new IOException("El destino ya existe. No se sobrescribió ningún dato.");
 var parent=Directory.GetParent(target).FullName;Directory.CreateDirectory(parent);Server43.CheckPath(parent);
 var dirs=new[]{"Panel41","Copias"}.Select(x=>Path.Combine(source,x)).ToArray();
 foreach(var d in dirs){Server43.CheckPath(d);if(Server43.Inside(target,d))throw new IOException("El destino está dentro del origen.");}
 var folders=new List<string>();
 IEnumerable<string> Inputs()=>dirs.SelectMany(d=>Walk(d,folders)).Concat(File.Exists(catalog)?new[]{catalog}:Array.Empty<string>()).OrderBy(x=>x,StringComparer.Ordinal);
 var files=Inputs().Select(x=>new FileInfo(x)).ToArray();long bytes=files.Sum(f=>f.Length);
 var space=Transfer58.Free(parent);if(space>=0&&space<bytes+16777216)throw new IOException("Espacio insuficiente para conservar ambas copias.");
 var stage=target+".tmp-"+Guid.NewGuid().ToString("N");int count=0;
 try{
 token.ThrowIfCancellationRequested();
 Directory.CreateDirectory(Path.Combine(stage,"Panel41"));Directory.CreateDirectory(Path.Combine(stage,"Copias"));
 foreach(var folder in folders){token.ThrowIfCancellationRequested();Directory.CreateDirectory(Path.Combine(stage,Path.GetRelativePath(source,folder)));}
 var buffer=new byte[131072];
 foreach(var f in files){
 token.ThrowIfCancellationRequested();
 if((f.Attributes&FileAttributes.ReparsePoint)!=0)throw new IOException("Hay un enlace en la selección.");
 string name=Server43.Same(f.FullName,catalog)?"Catalogo595.tsv":Path.GetRelativePath(source,f.FullName);
 var dest=Path.Combine(stage,name);Directory.CreateDirectory(Path.GetDirectoryName(dest));
 report(count,files.Length,bytes);
 using var digest=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
 using(var input=File.OpenRead(f.FullName))using(var output=File.Open(dest,FileMode.CreateNew,FileAccess.Write)){
 int n;while((n=input.Read(buffer,0,buffer.Length))>0){token.ThrowIfCancellationRequested();digest.AppendData(buffer,0,n);output.Write(buffer,0,n);}output.Flush(true);}
 if(Convert.ToHexString(digest.GetHashAndReset())!=Hash(dest,token))throw new IOException("Falló la verificación de "+name);
 File.SetLastWriteTimeUtc(dest,f.LastWriteTimeUtc);count++;
 }
 folders.Clear();if(!Inputs().SequenceEqual(files.Select(f=>f.FullName))||files.Any(f=>new FileInfo(f.FullName).Length!=f.Length||File.GetLastWriteTimeUtc(f.FullName)!=f.LastWriteTimeUtc))throw new IOException("El origen cambió durante la copia. Vuelve a intentarlo.");
 token.ThrowIfCancellationRequested();File.WriteAllText(Path.Combine(stage,"Listo595.txt"),DateTime.UtcNow.ToString("O")+"\n"+count+" archivos");
 Directory.Move(stage,target);return count;
 }finally{if(Directory.Exists(stage))Directory.Delete(stage,true);}
 }
 internal static void Recover(string catalog,string backup){
 if(!File.Exists(backup))throw new IOException("Copia de catálogo ausente.");
 var rows=Server43.Read(backup);if(rows.Count==0)throw new IOException("La copia está vacía.");
 var quarantine=catalog+".danado-"+Guid.NewGuid().ToString("N");
 if(File.Exists(catalog))File.Copy(catalog,quarantine);
 var stage=catalog+".tmp-"+Guid.NewGuid().ToString("N");
 try{File.WriteAllText(stage,string.Join("\r\n",rows.Select(x=>x.Line)));File.Move(stage,catalog,true);}
 finally{if(File.Exists(stage))File.Delete(stage);}
 }
 internal static void CheckCatalog(){
 if(File.Exists(Catalog)){
 try{Server43.Read(Catalog);return;}catch(IOException ex){Log(ex);}
 }else if(!File.Exists(Catalog+".prev")&&!File.Exists(Path.Combine(Target,"Catalogo595.tsv")))return;
 foreach(var candidate in new[]{Catalog+".prev",Path.Combine(Target,"Catalogo595.tsv")}.Where(File.Exists).OrderByDescending(File.GetLastWriteTimeUtc)){
 List<Server43> rows;try{rows=Server43.Read(candidate);}catch(IOException){continue;}
 if(rows.Count==0)continue;
 string names=string.Join(", ",rows.Take(5).Select(x=>x.Name));
 if(System.Windows.MessageBox.Show("No se pudo leer el catálogo. ¿Restaurar la copia del "+File.GetLastWriteTime(candidate).ToString("dd/MM/yyyy HH:mm")+"?\n"+rows.Count+" perfiles · "+names+"\n"+candidate+"\nSe conservará el archivo dañado. Las carpetas de ASA permanecerán intactas.","Recuperar catálogo",System.Windows.MessageBoxButton.YesNo,System.Windows.MessageBoxImage.Warning,System.Windows.MessageBoxResult.No)==System.Windows.MessageBoxResult.Yes){
 Recover(Catalog,candidate);return;}
 }
 throw new IOException("No se restauró el catálogo. Revisa "+Local);
 }
}
