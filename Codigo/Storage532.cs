// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

// Keep storage identity independent of the display name and installation folder.
internal static class Storage532 {
 internal static string Base=AppContext.BaseDirectory;
 static string Index=>Path.Combine(Base,"Panel41","Ubicaciones.tsv");
 static readonly object gate=new object();
 static Dictionary<string,string> Read(){
 var map=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
 foreach(string line in Ini.Rows(Core.Read(Index)).Where(x=>x.Length>0)){
 var parts=line.Split('\t');
 if(parts.Length!=2||!Guid.TryParseExact(parts[1],"N",out _)||map.ContainsValue(parts[1]))throw new IOException("Revisa "+Index);
 map.Add(parts[0],parts[1]);}
 return map;}
 static void Save(Dictionary<string,string> map)=>Core.Write(Index,string.Join("\r\n",map.Select(x=>x.Key+"\t"+x.Value)));
 internal static void Init(){
 foreach(var folder in new[]{"Panel41","Copias"})Directory.CreateDirectory(Path.Combine(Base,folder));}
 internal static string Id(Server43 p){
 lock(gate){
 var map=Read();if(map.TryGetValue(p.Root,out var id))return id;
 id=Guid.NewGuid().ToString("N");map.Add(p.Root,id);Save(map);return id;}}
 internal static void Move(Server43 p,Server43 next,Action commit){
 lock(gate){
 if(Server43.Same(p.Root,next.Root)){commit();return;}
 var map=Read();
 if(!map.TryGetValue(p.Root,out var id)){commit();return;}
 if(map.ContainsKey(next.Root))throw new IOException("El destino ya tiene datos de otro servidor en Panel41. Usa Vincular existente.");
 map.Remove(p.Root);map.Add(next.Root,id);Save(map);
 try{commit();}catch{map.Remove(next.Root);map.Add(p.Root,id);Save(map);throw;}}}
 internal static string Last55(Server43 p){
 string path;lock(gate){path=Read().TryGetValue(p.Root,out var key)?Path.Combine(Base,"Copias",key):Path.Combine(p.Root,"Copias");}
 var date=Files(p,path).Select(File.GetLastWriteTime).DefaultIfEmpty(DateTime.MinValue).Max();
 return date==DateTime.MinValue?"Sin copias":"Copia "+date.ToString("dd/MM HH:mm");}
 internal static string Folder(Server43 p,string kind)=>Path.Combine(Base,kind,Id(p));
 internal static string PanelSource(Server43 p){
 var path=Folder(p,"Panel41");return Directory.Exists(path)?path:Path.Combine(p.Root,"Panel41");}
 internal static void Prepare(Server43 p,out string panel,out string copies){
 if(Server43.Inside(Path.GetFullPath(Base).TrimEnd(Path.DirectorySeparatorChar),p.Saved))throw new IOException("Extrae ARK Manager fuera de ShooterGame/Saved.");
 panel=Folder(p,"Panel41");copies=Folder(p,"Copias");Directory.CreateDirectory(copies);
 if(Directory.Exists(panel))return;
 string old=Path.Combine(p.Root,"Panel41");
 var stage=panel+".tmp-"+Guid.NewGuid().ToString("N");
 Directory.CreateDirectory(stage);
 try{
 if(Directory.Exists(old)){
 Server43.CheckPath(old);
 foreach(var f in Directory.GetFiles(old)){
 var name=Path.GetFileName(f);
 if(name.StartsWith("Ubicaciones.tsv",StringComparison.OrdinalIgnoreCase))continue;
 if((File.GetAttributes(f)&FileAttributes.ReparsePoint)!=0)throw new IOException("Revisa los enlaces de Panel41.");
 File.Copy(f,Path.Combine(stage,name));}
 foreach(var sub in Directory.GetDirectories(old)){
 var name=Path.GetFileName(sub);
 if(Guid.TryParseExact(name,"N",out _)||name.Contains(".tmp-")||Server43.Inside(stage,sub))continue;
 var target=Path.Combine(stage,name);Directory.CreateDirectory(target);Server43.CopyTree(sub,target,null);}}
 Directory.Move(stage,panel);
 }finally{if(Directory.Exists(stage))Directory.Delete(stage,true);}}
 internal static IEnumerable<string> Files(Server43 p,string current,bool ini=false){
 foreach(string path in new[]{current,Path.Combine(p.Root,"Copias")}.Distinct(StringComparer.OrdinalIgnoreCase)){
 var folder=ini?Path.Combine(path,"INI"):path;
 if(Directory.Exists(folder))foreach(var f in Directory.GetFiles(folder,ini?"INI-*.zip":"*.zip"))yield return f;}
 if(!ini&&Directory.Exists(p.Root))foreach(var f in Directory.GetFiles(p.Root,"Saved-*.zip"))yield return f;}
}
partial class Manager{
 readonly string panel532,backups532;
 string local41=>panel532;
 string dir=>backups532;
}
