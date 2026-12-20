using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
internal static class Delete573{
 static readonly HashSet<string> Known=new(StringComparer.OrdinalIgnoreCase){
 "SteamCMD","HistorialINI","Perfiles","Manager2.ini","Manager2.ini.prev","direccion.txt","nombre.txt","SeleccionPerfiles.ini","SeleccionPerfiles.ini.prev"};
 static readonly HashSet<string> Game=new(StringComparer.OrdinalIgnoreCase){
 "ShooterGame","Engine","steamapps","Manifest_NonUFSFiles_Win64.txt","Manifest_UFSFiles_Win64.txt","Manifest_DebugFiles_Win64.txt","steam_appid.txt","steamclient.dll","steamclient64.dll","tier0_s.dll","tier0_s64.dll","vstdlib_s.dll","vstdlib_s64.dll","installscript.vdf"};
 static void CheckLevel(string folder,bool direct,bool root){
   foreach(var entry in new DirectoryInfo(folder).EnumerateFileSystemInfos()){
     string n=entry.Name;
     if((entry.Attributes&FileAttributes.ReparsePoint)!=0)throw new IOException("Se detectó un enlace. Revisa "+entry.FullName);
     if(entry is FileInfo)continue;
     if(root&&Known.Contains(n))continue;
     if(root&&!direct&&n.Equals("ASA",StringComparison.OrdinalIgnoreCase)&&entry is DirectoryInfo){CheckLevel(entry.FullName,true,false);continue;}
     if(root&&entry is DirectoryInfo d&&(n.Equals("Eliminados",StringComparison.OrdinalIgnoreCase)||n.Equals("Copias",StringComparison.OrdinalIgnoreCase))&&!d.EnumerateFileSystemInfos().Any())continue;
     if(direct&&Game.Contains(n))continue;
     throw new IOException("Carpeta adicional no identificada. Mueve esta carpeta o utiliza Desvincular.\n"+entry.FullName);
   }
 }
 internal static void Guard(Server43 p,IEnumerable<Server43> all,string app,string catalog){
   Removal571.Targets(p,all,app);
   Server43.CheckPath(p.Home);
   if(Directory.GetParent(p.Home)==null||Server43.Inside(Path.GetFullPath(app),p.Home)||Server43.Inside(Path.GetFullPath(catalog),p.Home))
     throw new IOException("La carpeta contiene el administrador o su catálogo. Elige Desvincular.");
   CheckLevel(p.Home,p.Direct,true);
   foreach(var folder in new[]{p.Game,Path.Combine(p.Home,"SteamCMD")}){
     var apps=Path.Combine(folder,"steamapps");
     if(Directory.Exists(apps)&&((Directory.Exists(Path.Combine(apps,"common"))&&Directory.EnumerateFileSystemEntries(Path.Combine(apps,"common")).Any())||Directory.EnumerateFiles(apps,"appmanifest_*.acf").Any(x=>!Path.GetFileName(x).Equals("appmanifest_2430930.acf",StringComparison.OrdinalIgnoreCase))))
       throw new IOException("Se encontró una biblioteca de Steam compartida. Elige Desvincular.");
   }
 }
 internal static string Stage(Server43 p,Action commit){
   var dest=Path.Combine(Directory.GetParent(p.Home).FullName,".ASA-retirado-"+Guid.NewGuid().ToString("N"));
   Directory.Move(p.Home,dest);
   try{CheckLevel(dest,p.Direct,true);commit();return dest;}
   catch(Exception ex){
     try{Directory.Move(dest,p.Home);}catch{throw new IOException("No se pudo restaurar la carpeta. Revisa "+dest,ex);}
     throw;
   }
 }
 internal static void Purge(string staged){
   if(!Path.GetFileName(staged).StartsWith(".ASA-retirado-",StringComparison.Ordinal))throw new IOException("Carpeta de eliminación inesperada.");
   Server43.CheckPath(staged);Removal571.Inspect(staged);
   foreach(var file in new DirectoryInfo(staged).EnumerateFiles("*",new EnumerationOptions{RecurseSubdirectories=true,AttributesToSkip=FileAttributes.ReparsePoint,IgnoreInaccessible=false}))if(file.IsReadOnly)file.IsReadOnly=false;
   Directory.Delete(staged,true);
 }
}
