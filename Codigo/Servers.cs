// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Model52;

internal sealed partial class Server43 {
 internal const string Original=@"D:\ARKServer";
 internal readonly string Name,Root;
 internal readonly bool Direct;
 internal string Game{get{return Direct?Home:Path.Combine(Home,"ASA");}}
 internal string Saved{get{return ActiveKey==Key?Live:Park(Key);}}
 internal string Exe{get{return Binary(Game);}}
 internal static string Binary(string game){return Path.Combine(game,"ShooterGame","Binaries","Win64","ArkAscendedServer.exe");}
 internal static string Full(string p){
 if(string.IsNullOrWhiteSpace(p)||!Path.IsPathRooted(p)||p.IndexOfAny(new[]{'\t','\r','\n','"'})>=0)throw new IOException("Selecciona una carpeta local con ruta completa.");
 var f=Path.GetFullPath(p);
 if(Environment.OSVersion.Platform==PlatformID.Win32NT&&(!Regex.IsMatch(p,@"^[a-zA-Z]:[\\/]")||p.Contains("+")))throw new IOException("Usa una unidad local y una ruta sin signos +.");
 if(f.Length<=Path.GetPathRoot(f).Length)throw new IOException("Selecciona una carpeta específica dentro de la unidad.");
 return f.TrimEnd(Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar);}
 internal static bool Same(string a,string b){return string.Equals(a,b,StringComparison.OrdinalIgnoreCase);}
 internal static bool Inside(string child,string parent){return Same(child,parent)||child.StartsWith(parent+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase);}
 internal static string Clean(string value){
 string n=(value??"").Trim();
 if(!Regex.IsMatch(n,@"\A[\p{L}0-9 _.-]{1,44}\z")||n=="."||n=="..")throw new IOException("Usa un nombre de 1 a 44 caracteres con letras, números, espacios, punto o guion.");
 return n;}
 internal Server43(string name,string root,bool direct=false):this(name,root,direct,"base"){}
 internal static Server43 Existing(string name,string selected){
 string path=Full(selected);
 if(Same(Path.GetFileName(path),"ShooterGame"))path=Full(Path.GetDirectoryName(path));
 if(Same(Path.GetFileName(path),"ASA")&&File.Exists(Binary(path))&&Path.GetDirectoryName(path)!=Path.GetPathRoot(path))path=Path.GetDirectoryName(path);
 bool standard=File.Exists(Binary(Path.Combine(path,"ASA")))||File.Exists(Path.Combine(path,"ASA","ShooterGame","Saved","Manager2.ini"));
 bool direct=File.Exists(Binary(path));
 if(!standard&&!direct)throw new IOException("No se encontró ASA. Elige la carpeta que contiene ASA o ShooterGame.");
 return new Server43(name,path,!standard&&direct);}
 internal static void CheckPath(string path){
 if(!Directory.Exists(path))throw new IOException("Carpeta no disponible. Comprueba la unidad o usa Cambiar ruta.");
 for(var part=new DirectoryInfo(path);part!=null;part=part.Parent)
 if((part.Attributes&FileAttributes.ReparsePoint)!=0)throw new IOException("Elige la ruta real, sin enlaces ni uniones de carpetas.");}
 internal static void Unique(Server43 p,IEnumerable<Server43> all){
 foreach(var existing in all){
 if(Same(p.Name,existing.Name))throw new IOException("Ese nombre ya está registrado.");
 if(Same(p.Home,existing.Home)&&p.Direct==existing.Direct&&p.Key!=existing.Key)continue;
 if(Inside(p.Home,existing.Home)||Inside(existing.Home,p.Home))throw new IOException("Esta carpeta coincide o se solapa con "+existing.Name+". Elige otra carpeta independiente.");}}
 internal static void Empty(string target){
 CheckPath(target);
 if(Directory.EnumerateFileSystemEntries(target).Any())throw new IOException("Elige una carpeta vacía para evitar sobrescribir archivos. Para un servidor ya instalado usa Vincular.");}
 internal static void Explore(string path){CheckPath(path);Process.Start("explorer.exe","\""+path+"\"");}
 internal string Line{get{return Name+"\t"+Home+"\t"+(Direct?"1":"0")+(Child?"\t"+Key:"");}}
 internal static List<Server43> Read(string file){
 var list=new List<Server43>();
 if(!File.Exists(file)){
 if(Directory.Exists(Original))list.Add(new Server43("Principal",Original));return list;}
 foreach(string line in Ini.Rows(Core.Read(file)).Where(x=>x!="")){
 var a=line.Split('\t');if((a.Length!=3&&a.Length!=4)||(a[2]!="0"&&a[2]!="1"))throw new IOException("Catálogo de servidores dañado. Revisa "+file);
 var item=new Server43(a[0],a[1],a[2]=="1",a.Length==4?a[3]:"base");Unique(item,list);list.Add(item);}
 return list;}
 internal static void Store(string file,List<Server43> rows){
 
 Core.Write(file,string.Join("\r\n",rows.Select(r=>r.Line)));}
 internal static void CopyTree(string source,string destination,IProgress<string> progress){
 CheckPath(source);Empty(destination);
 if(Inside(source,destination)||Inside(destination,source))throw new IOException("Las carpetas se solapan.");
 CopyPart(source,destination,progress);}
 static void CopyPart(string from,string to,IProgress<string> progress){
 foreach(var f in Directory.EnumerateFileSystemEntries(from)){
 var attr=File.GetAttributes(f);if((attr&FileAttributes.ReparsePoint)!=0)throw new IOException("Se encontró un enlace. No se cambiará el perfil.");
 var dest=Path.Combine(to,Path.GetFileName(f));
 if((attr&FileAttributes.Directory)!=0){Directory.CreateDirectory(dest);CopyPart(f,dest,progress);}
 else{var info=new FileInfo(f);long len=info.Length;var stamp=info.LastWriteTimeUtc;
 if(len>32*1024*1024&&progress!=null)progress.Report("Copiando "+info.Name+" …");
 File.Copy(f,dest,false);info.Refresh();
 if(new FileInfo(dest).Length!=len||stamp!=info.LastWriteTimeUtc||len!=info.Length)throw new IOException("Archivo cambiado durante la copia. Se mantiene la ruta original.");}}}
}

partial class Servers43:Form {
 static readonly string catalog=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ARKManager","Servidores50.tsv");
 readonly Color navy=Color.FromArgb(32,33,37),panel=Color.FromArgb(43,44,50),box=Color.FromArgb(54,56,64),mint=Color.FromArgb(50,189,249),dim=Color.FromArgb(181,187,201);
 List<Server43> profiles;
 ListBox list;
 Label feedback;
 Button enter;
 bool copying;
 Server43 Chosen {get{return list.SelectedIndex<0?null:profiles[list.SelectedIndex];}}
 internal Servers43():this(Server43.Read(File.Exists(catalog)?catalog:Path.Combine(Path.GetDirectoryName(catalog),"Servidores.tsv"))){
 if(!File.Exists(catalog)&&profiles.Count>0)Server43.Store(catalog,profiles);}
 internal Servers43(List<Server43> servers){
 profiles=servers;Text="ARK Manager 6.0.3   /   Servidores";Icon=AppIcon42.MainIcon;Font=new Font("Segoe UI",10);BackColor=navy;ForeColor=Color.White;
 Setup50();RefreshList(0);}
  Label Caption(Control owner,string text,int x,int y,int width,int height,int size,Color color){
 var label=new Label{Text=text,Location=new Point(x,y),Size=new Size(width,height),Font=new Font("Segoe UI",size),ForeColor=color,AutoEllipsis=true};owner.Controls.Add(label);return label;}
 Button ActionButton(Control owner,string title,int x,int y,int width,Action action,bool main=false){
 var b=new Button{Location=new Point(x,y),Size=new Size(width,41),Text=title,FlatStyle=FlatStyle.Flat,BackColor=main?mint:box,ForeColor=main?navy:Color.White,Cursor=Cursors.Hand};
 b.FlatAppearance.BorderSize=0;owner.Controls.Add(b);b.Click+=(a,e)=>{try{if(!copying)action();}catch(Exception err){Warn(err.Message);}};return b;}
 void Warn(string text){MessageBox.Show(this,text,"ARK Manager   /   Servidores",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
 void RefreshList(int pos){
 list.Items.Clear();foreach(var p in profiles)list.Items.Add(p.Name);
 if(profiles.Count>0)list.SelectedIndex=Math.Max(0,Math.Min(profiles.Count-1,pos));Display();}
  static string MapName(Server43 item){try{return Core.Get(Core.Read(Path.Combine(item.Saved,"Manager2.ini")),"ASA","Map","Mapa por configurar");}catch{return "Revisa los permisos";}}
 string Status44(Server43 p){return p.Legacy?"Pendiente de migración":File.Exists(p.Exe)?"ASA independiente":"Por instalar";}
  Server43 Pick(){if(Chosen==null)throw new IOException("Selecciona un perfil.");return Chosen;}
 static bool Running(string name){var all=Process.GetProcessesByName(name);foreach(var p in all)p.Dispose();return all.Length>0;}
 static void Stopped(){if(Running("ArkAscendedServer")||Running("steamcmd"))throw new IOException("Detén ASA y espera a que termine SteamCMD antes de continuar.");}
 static string Browse(string description){
 using(var f=new FolderBrowserDialog{Description=description,ShowNewFolderButton=true,RootFolder=Environment.SpecialFolder.Desktop})return f.ShowDialog()==DialogResult.OK?Server43.Full(f.SelectedPath):null;}
 string NamePrompt(string title,string suggestion,string path){
 using(var f=new Form{Icon=Icon,Text=title,StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,ClientSize=new Size(565,245),Font=Font,BackColor=navy,ForeColor=Color.White}){
 Caption(f,"Nombre del perfil",20,18,520,28,11,mint);
 var t=new TextBox{Text=suggestion,MaxLength=44,Location=new Point(21,54),Width=520,BackColor=box,ForeColor=Color.White};f.Controls.Add(t);
 Caption(f,path,21,100,518,65,10,dim);
 f.CancelButton=ActionButton(f,"Cancelar",21,182,144,()=>f.DialogResult=DialogResult.Cancel);
 f.AcceptButton=ActionButton(f,"Guardar perfil",293,182,248,()=>{Server43.Clean(t.Text);f.DialogResult=DialogResult.OK;},true);
 return f.ShowDialog(this)==DialogResult.OK?t.Text:null;}}
 void Commit(Server43 old,Server43 item){
 var copy=new List<Server43>(profiles);int pos=old==null?copy.Count:copy.IndexOf(old);
 if(old!=null)copy.Remove(old);if(item!=null){Server43.Unique(item,copy);copy.Insert(pos,item);}
 Server43.Store(catalog,copy);profiles=copy;RefreshList(pos);}
 void Add(bool link){
 string path=Browse(link?"Elige la carpeta del servidor que contiene ASA o ShooterGame.":"Selecciona o crea una carpeta vacía exclusiva para el nuevo servidor.");
 if(path==null)return;
 if(!link){Fresh50(path);return;}
 var title=NamePrompt(link?"Vincular instalación existente":"Nuevo servidor", "Servidor "+(profiles.Count+1),path);if(title==null)return;
 var item=link?Relink(title,path):new Server43(title,path);
 Server43.CheckPath(item.Root);Commit(null,item);
 feedback.Text=link?"Instalación vinculada. Comprueba los ajustes antes de iniciar.":"Perfil creado. Abre el administrador e instala ASA desde Resumen.";}
 Server43 Relink(string title,string path){
 foreach(var b in profiles.Where(x=>!x.Child&&Server43.Same(x.Hub,Path.GetDirectoryName(path)))){
 var child=new Server43(title,b.Home,b.Direct,Path.GetFileName(path));child.CheckGroup();return child;}
 return Server43.Existing(title,path);}
 void RenameProfile(){
 if(parked!=null&&parked.Selected532==Pick())Release532();
 var p=Pick();string name=NamePrompt("Renombrar perfil",p.Name,"Solo cambia el nombre en este selector. La carpeta y la partida se conservan.");
 if(name!=null)Commit(p,p.With(name,p.Home));}
 bool Confirm(string msg){return MessageBox.Show(this,msg,"ARK Manager 6.0.3",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes;}
 void Unlink(){var p=Pick();Stopped();Release532();
 
 if(Confirm("¿Quitar "+p.Name+" del selector? Todos sus archivos permanecerán en "+p.Root)){
 
 Commit(p,null);}}
 async void Change(bool copy){
 try{var p=Pick();Stopped();Release532();if(p.Legacy){Migrate50(p);return;}
 var group=profiles.Where(x=>Server43.Same(x.Home,p.Home)).ToList();
 if(group.Count>1)throw new IOException("Revisa la ruta de la instalación anterior.");
 if(copy)p.CheckGroup();var to=Browse(copy?"Selecciona una carpeta vacía para copiar toda la instalación.":"Selecciona la carpeta donde ya está el servidor. No se moverán archivos.");
 if(to==null)return;
 var item=copy?new Server43(p.Name,to,p.Direct):Server43.Existing(p.Name,to);

 Server43.Unique(item,profiles.Except(group));
 if(group.Count>1&&item.Direct!=p.Direct)throw new IOException("La estructura de instalación debe coincidir.");
 if(!copy){Server43.CheckPath(item.Root);if(Confirm("¿Cambiar la ubicación de ASA para "+p.Name+"?\r\n\r\nActual    "+p.Game+"\r\nNueva    "+item.Game+"\r\n\r\nSolo se actualizará la ruta registrada.")){Stopped();Relocate(p,item,group);feedback.Text="Ubicación actualizada para "+item.Name+"   ·   "+item.Game;}return;}
 if(Server43.Inside(to,p.Home)||Server43.Inside(p.Home,to))throw new IOException("Elige otra ubicación independiente.");Server43.Empty(to);if(!Confirm("¿Copiar todo "+p.Root+" a "+to+" y usar la nueva ubicación? Se incluyen las claves y copias. La carpeta original se conserva."))return;
 copying=true;Enabled=false;feedback.Text="Copiando el servidor…";
 var progress=new Progress<string>(text=>{if(copying)feedback.Text=text;});await Task.Run(()=>Server43.CopyTree(p.Root,to,progress));
 Stopped();Relocate(p,item,group);feedback.Text="Copia completada. El perfil apunta a la nueva ubicación. La carpeta original se conserva.";
 }catch(Exception e){feedback.Text="No se completó el cambio. Revisa la carpeta de destino.";Warn(e.Message);}finally{copying=false;Enabled=true;}}
 void Relocate(Server43 p,Server43 item,List<Server43> group){
 var updated=profiles.Select(x=>x==p?item:group.Contains(x)?x.With(x.Name,item.Home):x).ToList();
 foreach(var row in updated.Where(x=>Server43.Same(x.Home,item.Home)))row.CheckGroup();
 Storage532.Move(p,item,()=>Server43.Store(catalog,updated));int index=profiles.IndexOf(p);profiles=updated;RefreshList(index);}
 void Open(bool start,int section=0){
 var p=Pick();if(p.Legacy){Migrate50(p);return;}Server43.CheckPath(p.Root);if(start){Stopped();if(!Confirm("¿Iniciar "+p.Name+" desde "+p.Root+"?"))return;}
 foreach(var a in Process.GetProcessesByName("ArkAscendedServer"))using(a){
 try{if(!Server43.Same(a.MainModule.FileName,p.Exe))throw new IOException("Hay otro servidor activo. Abre su perfil para detenerlo antes de cambiar.");}
 catch(InvalidOperationException){}}
 if(!Directory.Exists(p.Hub)&&profiles.Any(x=>x.Child&&Server43.Same(x.Home,p.Home)))throw new IOException("Falta ARKProfiles44 en esta instalación. Revisa su ubicación.");
 if(profiles.Any(x=>x!=p&&Server43.Same(x.Exe,p.Exe)))throw new IOException("La ruta de ASA ya está en uso por otro servidor.");
 if(ResumePanel532(p,start,section))return;var manager=new Manager(p,Palette552.First(start,section));manager.FormClosed+=(o,e)=>{parked=null;if(manager.SwitchRequested){Show();list.Invalidate();Display();Activate();}else Close();};
 manager.Show();Hide();if(!start&&(section<0||section>=10))manager.Section50(section);if(start)manager.BeginInvoke(new Action(manager.StartSelected));}
}
