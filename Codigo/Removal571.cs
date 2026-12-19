// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
internal static class Removal571 {
 internal static string[] Targets(Server43 item,IEnumerable<Server43> catalog,string app){
   if(item.Legacy||item.Child)throw new IOException("Se requiere una instalación independiente. Puedes desvincular el perfil.");
   if(catalog.Any(p=>p!=item&&(Server43.Inside(p.Home,item.Home)||Server43.Inside(item.Home,p.Home))))throw new IOException("La carpeta se comparte con otro perfil.");
   Server43.CheckPath(item.Game);
   string world=Path.Combine(item.Game,"ShooterGame"),engine=Path.Combine(item.Game,"Engine");
   Server43.CheckPath(world);
   if(!File.Exists(item.Exe)&&!File.Exists(Path.Combine(item.Live,"Manager2.ini")))throw new IOException("No se reconoce la instalación. Usa Desvincular para quitar solo el registro.");
   var dirs=Directory.Exists(engine)&&File.Exists(item.Exe)?new[]{world,engine}:new[]{world};
   foreach(var dir in dirs){
     Server43.CheckPath(dir);
     if(Server43.Inside(Path.GetFullPath(app),dir))throw new IOException("El administrador se encuentra dentro de la carpeta seleccionada.");
   }
   return dirs;
 }
 internal static void Inspect(string dir){
   var scan=new Stack<string>();scan.Push(dir);
   while(scan.Count>0){
     var current=scan.Pop();
     if((File.GetAttributes(current)&FileAttributes.ReparsePoint)!=0)throw new IOException("Hay enlaces dentro de la instalación. No se ha autorizado su borrado.");
     foreach(var child in new DirectoryInfo(current).EnumerateFileSystemInfos()){
       if((child.Attributes&FileAttributes.ReparsePoint)!=0)throw new IOException("Se detectó un enlace en "+child.FullName);
       if(child is DirectoryInfo){
         if(child.Name.Equals("Copias",StringComparison.OrdinalIgnoreCase)||child.Name.Equals("Panel41",StringComparison.OrdinalIgnoreCase))throw new IOException("Mueve primero los datos de "+child.FullName+" fuera de la instalación.");
         scan.Push(child.FullName);
       }
     }
   }
 }
 internal static string Stage(Server43 p,string[] dirs,Action commit){
   var bin=Path.Combine(p.Home,"Eliminados");
   Directory.CreateDirectory(bin);Server43.CheckPath(bin);
   var target=Path.Combine(bin,DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N").Substring(0,10));
   Directory.CreateDirectory(target);Server43.CheckPath(target);
   var moved=new List<string>();
   try{
     foreach(var dir in dirs){
       Server43.CheckPath(dir);
       Directory.Move(dir,Path.Combine(target,Path.GetFileName(dir)));moved.Add(dir);
     }
     commit();return target;
   }catch(Exception ex){
     try{foreach(var dir in moved.AsEnumerable().Reverse())Directory.Move(Path.Combine(target,Path.GetFileName(dir)),dir);
       Directory.Delete(target,false);}
     catch{throw new IOException("No se completó la operación. Revisa el origen y "+target,ex);}
     throw;
   }
 }
 internal static void Purge(string target,string[] dirs){
   Server43.CheckPath(target);
   foreach(var dir in dirs){
     var folder=Path.Combine(target,Path.GetFileName(dir));
     Inspect(folder);Directory.Delete(folder,true);
   }
   Directory.Delete(target,false);
 }
}
