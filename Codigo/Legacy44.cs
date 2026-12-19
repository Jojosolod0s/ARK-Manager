// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Collections.Generic;

internal sealed partial class Server43 {
 internal readonly string Home,Key;
 internal bool Child {get{return Key!="base";}}
 internal string Hub {get{return Path.Combine(Home,"ARKProfiles44");}}
 internal string State {get{return Path.Combine(Hub,"Activo.txt");}}
 internal string Journal {get{return Path.Combine(Hub,"Cambio.txt");}}
 internal string Live {get{return Path.Combine(Game,"ShooterGame","Saved");}}
 internal string Access {get{return Path.Combine(Game,"ShooterGame","Binaries","Win64","PlayersExclusiveJoinList.txt");}}
 internal string Slot(string key){return Path.Combine(Hub,Valid(key));}
 internal string Park(string key){return Path.Combine(Slot(key),"Saved");}
 string ListFile(string key){return Path.Combine(Slot(key),"Acceso.txt");}
 static string Valid(string key){
 if(key==null||!Regex.IsMatch(key,@"\A(base|[a-f0-9]{32})\z"))throw new IOException("Identificador de perfil inválido. Revisa ARKProfiles44.");
 return key;}
 internal Server43(string name,string home,bool direct,string key){
 Name=Clean(name);Home=Full(home);Direct=direct;Key=Valid(key);Root=Child?Slot(key):Home;}
 internal Server43 With(string name,string home){return new Server43(name,home,Direct,Key);}
 internal string ActiveKey {get{
 if(!Directory.Exists(Hub))return "base";
 CheckPath(Hub);
 if(!File.Exists(State))throw new IOException("Falta Activo.txt. Revisa la instalación compartida antes de continuar.");
 return Valid(ReadSafe(State).Trim());}}
 internal string AccessSource {get{return ActiveKey==Key?Access:ListFile(Key);}}
 internal void CheckGroup(){
 CheckPath(Home);if(!Directory.Exists(Hub)){if(Child)throw new IOException("Falta la instalación compartida.");return;}
 string a=ActiveKey;CheckPath(Slot(a));CheckPath(Slot(Key));
 if(File.Exists(Journal))throw new IOException("Completa el cambio pendiente en la versión 4.4 con ASA detenido antes de migrar.");
 CheckPath(Live);
 if(Directory.Exists(Park(a))||!File.Exists(Exe))throw new IOException("Comprueba el servidor activo y su carpeta Saved.");
 if(a!=Key)CheckPath(Park(Key));}
 internal bool Legacy{get{return Child||Directory.Exists(Hub);}}
 internal static void Separate(Server43 source,Server43 dest,IProgress<string> progress){
 if(!source.Legacy||dest.Direct||dest.Child)throw new IOException("Revisa el origen y el destino.");
 if(Inside(dest.Home,source.Home)||Inside(source.Home,dest.Home))throw new IOException("Elige una carpeta independiente.");Empty(dest.Root);source.CheckGroup();CheckPath(source.Saved);CheckPath(source.Game);
 if(!File.Exists(source.Exe))throw new IOException("Falta el ejecutable de ASA de la instalación original.");
 // Read the correct active or parked save without changing the 4.4 state.
 var data=FilesForClone(source.Game,source.Game,true).ToList();
 string stage=Path.Combine(dest.Root,".migracion-"+Guid.NewGuid().ToString("N"));
 var output=new Server43(dest.Name,stage);Directory.CreateDirectory(stage);
 try{
 long size=data.Sum(f=>f.Length),done=0;int last=-1;
 if(Environment.OSVersion.Platform==PlatformID.Win32NT&&new DriveInfo(Path.GetPathRoot(stage)).AvailableFreeSpace<size)throw new IOException("No hay espacio para los archivos de ASA.");
 foreach(var f in data){
 CopyChecked(f,Path.Combine(output.Game,Relative(source.Game,f.FullName).Replace('/',Path.DirectorySeparatorChar)));
 done+=f.Length;int pc=(int)(100d*done/Math.Max(1L,size));if(progress!=null&&pc!=last){last=pc;progress.Report("Copiando instalación de ASA   /   "+pc+" %");}}
 if(progress!=null)progress.Report("Copiando la partida, los ajustes y las copias de seguridad…");
 Directory.CreateDirectory(output.Saved);CopyTree(source.Saved,output.Saved,progress);
 string cache=Path.Combine(source.Live,"Mods"),newCache=Path.Combine(output.Saved,"Mods");
 if(Directory.Exists(cache)&&!Directory.Exists(newCache)){Directory.CreateDirectory(newCache);CopyTree(cache,newCache,progress);}
 foreach(string folder in new[]{"Panel41","HistorialINI","Perfiles","Copias"}){
 string a=Path.Combine(source.Root,folder),b=Path.Combine(stage,folder);
 if(Directory.Exists(a)){Directory.CreateDirectory(b);CopyTree(a,b,progress);}}
 foreach(string name in new[]{"Manager2.ini","direccion.txt","nombre.txt"}){
 string a=Path.Combine(source.Root,name);if(File.Exists(a))CopyChecked(new FileInfo(a),Path.Combine(stage,name));}
 foreach(var z in Directory.GetFiles(source.Root,"Saved-*.zip"))CopyChecked(new FileInfo(z),Path.Combine(stage,Path.GetFileName(z)));
 if(File.Exists(source.AccessSource))CopyChecked(new FileInfo(source.AccessSource),output.Access);
 string manifest=Path.Combine(source.Game,"steamapps","appmanifest_2430930.acf");
 if(File.Exists(manifest)){CheckPath(Path.GetDirectoryName(manifest));CopyChecked(new FileInfo(manifest),Path.Combine(output.Game,"steamapps","appmanifest_2430930.acf"));}
 if(!File.Exists(output.Exe)||!Directory.Exists(output.Saved))throw new IOException("No se pudo verificar la nueva instalación.");
 foreach(string dir in Directory.GetDirectories(stage))Directory.Move(dir,Path.Combine(dest.Root,Path.GetFileName(dir)));
 foreach(string f in Directory.GetFiles(stage))File.Move(f,Path.Combine(dest.Root,Path.GetFileName(f)));
 }finally{if(Directory.Exists(stage))Directory.Delete(stage,true);}
 }
}
partial class Servers43 {
 async void Migrate50(Server43 p){
 try{
 Stopped();var path=Browse("Elige una carpeta vacía fuera de la instalación 4.4. Se copiarán ASA y la partida completa.");
 if(path==null)return;
 var item=new Server43(p.Name,path);Server43.Empty(path);Server43.Unique(item,profiles.Where(x=>x!=p));Server43.Unique(new Server43("Destino "+Guid.NewGuid().ToString("N"),path),new[]{p});
 if(!Confirm("¿Copiar "+p.Name+" a "+path+"? Incluye partida, mods, ajustes, credenciales, tareas, Discord y respaldos. El original de 4.4 se conservará."))return;
 copying=true;Enabled=false;feedback.Text="Preparando copia independiente…";
 var progress=new Progress<string>(msg=>{if(copying)feedback.Text=msg;});
 await System.Threading.Tasks.Task.Run(()=>Server43.Separate(p,item,progress));
 Stopped();Commit(p,item);feedback.Text="Servidor independiente creado. Revisa las integraciones y tareas antes de iniciar.";
 }catch(Exception e){Warn(e.Message);feedback.Text="Se conserva el origen. Revisa el espacio y la carpeta de destino.";}finally{copying=false;Enabled=true;}}
}
