// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Model52;
using System.Drawing;

internal sealed partial class Server43 {
 internal static readonly string[] Maps={"TheIsland_WP","TheCenter_WP","ScorchedEarth_WP","Aberration_WP","Extinction_WP","Ragnarok_WP","Astraeos_WP","Valguero_WP"};
 static string Relative(string root,string full){return full.Substring(root.Length+1).Replace('\\','/');}
 static IEnumerable<FileInfo> FilesForClone(string game,string folder,bool mods){
 CheckPath(folder);
 foreach(var path in Directory.EnumerateFileSystemEntries(folder)){
 string r=Relative(game,path).ToLowerInvariant();
 if(Regex.IsMatch(r,@"^(arkprofiles44|copias|panel41|perfiles|historialini|steamcmd|steamapps|config|logs|saved|clusters?|backups?)(/|$)")||
 Regex.IsMatch(r,@"^shootergame/(saved[^/]*|clusters?|backups?)(/|$)")||
 Regex.IsMatch(r,@"(^|/)(manager2\.ini|direccion\.txt|nombre\.txt|allowedcheateraccountids\.txt|playersexclusivejoinlist\.txt|operaciones\.ini|arkmanager\.exe)(\..*)?$")||
 Regex.IsMatch(r,@"\.(ark|arkprofile|arktribe|arktributetribe|arkprofilebak|profilebak|tribebak|bak|log|prev|tmp)$"))continue;
 if(!mods&&Regex.IsMatch(r,@"^(shootergame/)?(binaries/win64/shootergame/)?mods(/|$)"))continue;
 if(!Same(Path.GetFileName(game),"Mods")&&r.IndexOf('/')<0&&!Directory.Exists(path)&&!Regex.IsMatch(r,@"\.(dll|exe|so|txt|dat|bin|vdf)$"))continue;
 var attr=File.GetAttributes(path);
 if((attr&FileAttributes.ReparsePoint)!=0)throw new IOException("Usa archivos locales sin enlaces. Revisa "+r);
 if((attr&FileAttributes.Directory)!=0){foreach(var f in FilesForClone(game,path,mods))yield return f;}else yield return new FileInfo(path);
 }}
 static void CopyChecked(FileInfo f,string dest){
 if((f.Attributes&FileAttributes.ReparsePoint)!=0)throw new IOException("No se copian enlaces.");
 long bytes=f.Length;DateTime stamp=f.LastWriteTimeUtc;
 Directory.CreateDirectory(Path.GetDirectoryName(dest));File.Copy(f.FullName,dest,false);f.Refresh();
 if(new FileInfo(dest).Length!=bytes||stamp!=f.LastWriteTimeUtc||bytes!=f.Length)throw new IOException("El archivo cambió al copiar. Detén ASA y SteamCMD.");}
 static string ReadSafe(string path){
 if(!File.Exists(path))return "";CheckPath(Path.GetDirectoryName(path));
 if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new IOException("No se admiten enlaces en los ajustes.");
 return Core.Read(path);}
 static string ReplaceSetting(string data,string section,string key,string value){
 var rows=Ini.Rows(data);var hits=new HashSet<int>(Ini.Find(rows,section,key));
 string clean=string.Join("\r\n",rows.Where((line,i)=>!hits.Contains(i)));
 return value==""?clean:Ini.Change(clean,section,key,value);}
 internal static void Duplicate(Server43 src,Server43 dst,string map,bool mods,bool settings,IProgress<string> progress){
 Unique(dst,new[]{src});if(dst.Child||dst.Direct)throw new IOException("Se requiere una instalación independiente.");Empty(dst.Root);src.CheckGroup();
 CheckPath(src.Game);
 if(!File.Exists(src.Exe))throw new IOException("Se necesita ASA instalado en origen y una carpeta vacía de destino.");
 if(!Regex.IsMatch(map,@"\A[A-Za-z0-9_]{1,80}\z"))throw new IOException("Revisa el identificador del mapa.");
 string old=ReadSafe(Path.Combine(src.Saved,"Manager2.ini"));
 string ids=mods?Core.Get(old,"ASA","Mods"):"",order=mods?Core.Get(old,"ASA","Order41",ids):"";
 if(!Regex.IsMatch(ids,@"\A(?:[1-9]\d{0,11}(?:,[1-9]\d{0,11})*)?\z")||!Regex.IsMatch(order,@"\A(?:-?[1-9]\d{0,11}(?:,-?[1-9]\d{0,11})*)?\z"))throw new IOException("Revisa la lista de mods de origen.");
 int slots;if(!settings||!int.TryParse(Core.Get(old,"ASA","Slots"),out slots)||slots<1||slots>100)slots=4;
 string from=Path.Combine(src.Saved,"Config","WindowsServer");
 string gus=settings?ReadSafe(Path.Combine(from,"GameUserSettings.ini")):"";
 string gi=settings?ReadSafe(Path.Combine(from,"Game.ini")):"";
 gus=ReplaceSetting(gus,"SessionSettings","SessionName",dst.Name);
 gus=ReplaceSetting(gus,Ini.S,"ServerAdminPassword",Core.Secret());
 gus=ReplaceSetting(gus,Ini.S,"ActiveMods","");
 gus=ReplaceSetting(gus,"/Script/Engine.GameSession","MaxPlayers",slots.ToString());
 if(!settings){gus=Ini.Change(gus,Ini.S,"ServerPVE","True");gus=Ini.Change(gus,Ini.S,"RCONEnabled","False");}
 bool locked=settings&&Core.Get(ReadSafe(Path.Combine(Storage532.PanelSource(src),"Panel.ini")),"UI","Exclusive")=="True";
 string allow=locked?ReadSafe(src.AccessSource):"";
 if(locked&&!Ini.Rows(allow).Any(v=>Manager.IsEos(v.Trim())))throw new IOException("No se pudo confirmar la lista privada del servidor original.");
 var plan=FilesForClone(src.Game,src.Game,mods).ToList();
 string extra=Path.Combine(src.Live,"Mods");
 if(mods&&Directory.Exists(extra))plan.AddRange(FilesForClone(extra,extra,true));
 var manifest=Path.Combine(src.Game,"steamapps","appmanifest_2430930.acf");
 if(File.Exists(manifest)){CheckPath(Path.GetDirectoryName(manifest));plan.Add(new FileInfo(manifest));}
 long total=plan.Sum(v=>v.Length),done=0;int last=-1;
 if(Environment.OSVersion.Platform==PlatformID.Win32NT&&new DriveInfo(Path.GetPathRoot(dst.Root)).AvailableFreeSpace<total+104857600L)
 throw new IOException("Espacio insuficiente. La copia requiere unos "+(total/1073741824d).ToString("0.0")+" GiB más espacio para la partida.");
 string stage=Path.Combine(dst.Root,".copia-"+Guid.NewGuid().ToString("N"));
 Directory.CreateDirectory(stage);
 try{
 foreach(var f in plan){
 CopyChecked(f,Path.Combine(stage,Relative(src.Game,f.FullName).Replace('/',Path.DirectorySeparatorChar)));
 done+=f.Length;int pc=(int)(done*100d/Math.Max(1L,total));
 if(progress!=null&&pc!=last){last=pc;progress.Report("Copiando ASA   /   "+pc+" %   ·   "+(total/1073741824d).ToString("0.00")+" GiB");}}
 if(!File.Exists(Binary(stage)))throw new IOException("No se pudo comprobar el ejecutable copiado.");
 string saved=Path.Combine(stage,"ShooterGame","Saved"),config=Path.Combine(saved,"Config","WindowsServer");
 Core.Write(Path.Combine(config,"GameUserSettings.ini"),gus);Core.Write(Path.Combine(config,"Game.ini"),gi);
 Core.Write(Path.Combine(saved,"Manager2.ini"),Manager.Metadata42(map,slots,ids,order,Manager.SteamOnly42(old)));
 if(locked){Core.Write(Path.Combine(stage,"ShooterGame","Binaries","Win64","PlayersExclusiveJoinList.txt"),allow);Core.Write(Path.Combine(Storage532.Folder(dst,"Panel41"),"Panel.ini"),"[UI]\r\nExclusive=True\r\n");}
 if(mods)foreach(var name in new[]{"Mods.tsv","Alias.tsv"}){
 string names=ReadSafe(Path.Combine(Storage532.PanelSource(src),name));if(names!="")Core.Write(Path.Combine(Storage532.Folder(dst,"Panel41"),name),names);}
 Directory.Move(stage,dst.Game);
 }finally{if(Directory.Exists(stage))Directory.Delete(stage,true);}
 }
}
partial class Servers43 {
 async void DuplicateServer(){
 try{
 var src=Pick();Stopped();if(!File.Exists(src.Exe))throw new IOException("Instala ASA primero.");var target=Browse("Crea o selecciona una carpeta vacía para el nuevo perfil. No uses la carpeta del original.");
 if(target==null)return;Server43.Empty(target);var spec=CloneForm(src,target);if(spec==null)return;
 Stopped();copying=true;Enabled=false;feedback.Text="Calculando espacio necesario…";
 var progress=new Progress<string>(text=>{if(copying)feedback.Text=text;});
 await Task.Run(()=>Server43.Duplicate(src,spec.destination,spec.map,spec.mods,spec.settings,progress));
 SaveNetwork(spec);Commit(null,spec.destination);feedback.Text="Servidor duplicado. Revisa el mapa y los mods en Abrir administrador antes de iniciar.";
 }catch(Exception ex){feedback.Text="No se registró la copia. El perfil de origen se mantiene.";Warn(ex.Message);}
 finally{copying=false;Enabled=true;}}
}
