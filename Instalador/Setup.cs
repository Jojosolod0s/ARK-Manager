// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Reflection;
using System.Diagnostics;
using System.Threading;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Threading.Tasks;
using Microsoft.Win32;
using System.Security.Cryptography;
[assembly:AssemblyTitle("ARK Manager ASA")]
[assembly:AssemblyVersion("6.0.3.0")]
[assembly:AssemblyFileVersion("6.0.3.0")]
[assembly:AssemblyProduct("ARK Manager")]
class Setup{
 const string VersionName="6.0.3";
 const string Entry=@"Software\Microsoft\Windows\CurrentVersion\Uninstall\ARKManagerASA";
 static string Folder(Environment.SpecialFolder id){return Environment.GetFolderPath(id);}
 static string Root=Path.Combine(Folder(Environment.SpecialFolder.LocalApplicationData),"Programs","ARK Manager ASA");
 static string Exe=Path.Combine(Root,"ARKManager.exe"),Remove=Path.Combine(Root,"Desinstalar.exe");
 static string Menu=Path.Combine(Folder(Environment.SpecialFolder.Programs),"ARK Manager ASA.lnk");
 static string Desktop=Path.Combine(Folder(Environment.SpecialFolder.DesktopDirectory),"ARK Manager ASA.lnk");
 static string Self=Assembly.GetExecutingAssembly().Location;
 static bool Same(string a,string b){return string.Equals(a,b,StringComparison.OrdinalIgnoreCase);}
 static void Check(){
 if(!Environment.Is64BitOperatingSystem)throw new IOException("Se requiere Windows x64.");
 foreach(var name in new[]{"ArkAscendedServer","steamcmd","ARKManager"})foreach(var p in Process.GetProcessesByName(name))using(p){if(p.Id!=Process.GetCurrentProcess().Id)throw new IOException("Cierra "+name+" antes de continuar. Revisa también la bandeja del sistema.");}
 for(var d=new DirectoryInfo(Root);d!=null;d=d.Parent)if(d.Exists&&(d.Attributes&FileAttributes.ReparsePoint)!=0)throw new IOException("La ruta de instalación contiene un enlace.");
 }
 static string Registered(string key){
 using(var r=Registry.CurrentUser.OpenSubKey(Entry))return r==null?"":Convert.ToString(r.GetValue(key));}
 static string Hash(string file){using(var sha=SHA256.Create())using(var f=File.OpenRead(file))return BitConverter.ToString(sha.ComputeHash(f));}
 static void Shortcut(string file,bool create){
 if(string.IsNullOrEmpty(Path.GetDirectoryName(file)))throw new IOException("No se encontró la carpeta de accesos directos.");
 if(!create&&!File.Exists(file))return;
 dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell",true));
 dynamic link=shell.CreateShortcut(file);
 if(File.Exists(file)&&!Same((string)link.TargetPath,Exe)){if(create)throw new IOException("Ya existe otro acceso directo en "+file);return;}
 if(!create){File.Delete(file);return;}
 link.TargetPath=Exe;link.Arguments="";link.WorkingDirectory=Root;link.IconLocation=Exe+",0";link.Description="Administración de servidores de ARK Survival Ascended";link.Save();
 }
 static void Write(string name,string dest){
 using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream(name)){
 if(stream==null)throw new IOException("Falta "+name);
 using(var f=File.Open(dest,FileMode.CreateNew,FileAccess.Write)){stream.CopyTo(f);f.Flush(true);}
 if(new FileInfo(dest).Length!=stream.Length)throw new IOException("Archivo incompleto.");}}
 static void Install(bool desktop){
 Check();Directory.CreateDirectory(Root);
 var old=Registered("DisplayVersion");
 if(old!=""&&new Version(old)>new Version(VersionName))throw new IOException("Ya hay una versión posterior instalada.");
 if((File.Exists(Exe)||File.Exists(Remove))&&!Same(Registered("InstallLocation"),Root))throw new IOException("Hay archivos sin identificar en "+Root+". Consérvalos en otra carpeta.");
 if(Same(Self,Exe)||Same(Self,Remove))throw new IOException("Ejecuta el instalador desde Descargas.");
 var stage=Path.Combine(Root,"temp-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(stage);
 var files=new[]{Exe,Remove};bool[] swapped=new bool[2];bool keep=false;
 var previous=new System.Collections.Generic.Dictionary<string,object>();
 using(var prior=Registry.CurrentUser.OpenSubKey(Entry)){
 if(prior!=null)foreach(var key in prior.GetValueNames())previous[key]=prior.GetValue(key);}
 bool oldDesk=File.Exists(Desktop),oldMenu=File.Exists(Menu);
 try{
 foreach(var file in files)Write(Path.GetFileName(file),Path.Combine(stage,Path.GetFileName(file)));
 var hash=Hash(Path.Combine(stage,"ARKManager.exe"));
 for(int i=0;i<2;i++){
 var dest=files[i];string from=Path.Combine(stage,Path.GetFileName(dest));
 if(File.Exists(dest))File.Replace(from,dest,from+".old");else File.Move(from,dest);
 swapped[i]=true;}
 if(Hash(Exe)!=hash)throw new IOException("Verificación fallida.");
 Shortcut(Menu,true);if(desktop)Shortcut(Desktop,true);
 using(var r=Registry.CurrentUser.CreateSubKey(Entry)){
 r.SetValue("DisplayName","ARK Manager ASA");r.SetValue("DisplayVersion",VersionName);
 r.SetValue("InstallLocation",Root);r.SetValue("DisplayIcon",Exe+",0");r.SetValue("UninstallString","\""+Remove+"\"");
 r.SetValue("NoModify",1);r.SetValue("NoRepair",1);r.SetValue("EstimatedSize",(int)(new FileInfo(Exe).Length/1024));r.SetValue("FileHash",hash);}
 try{
 var data=Path.Combine(Folder(Environment.SpecialFolder.LocalApplicationData),"ARKManager");
 Directory.CreateDirectory(data);
 var label=old==""?"Instalación inicial":old==VersionName?"Reparación":old;
 File.AppendAllText(Path.Combine(data,"Historial602.txt"),DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")+"   "+label+" → "+VersionName+Environment.NewLine);
 }catch(Exception){ }
 }catch{
 try{
 for(int i=1;i>=0;i--)if(swapped[i]){
 string backup=Path.Combine(stage,Path.GetFileName(files[i])+".old");
 if(File.Exists(backup))File.Replace(backup,files[i],null);else File.Delete(files[i]);}
 if(!oldDesk)Shortcut(Desktop,false);if(!oldMenu)Shortcut(Menu,false);
 if(old=="")Registry.CurrentUser.DeleteSubKeyTree(Entry,false);
 else using(var r=Registry.CurrentUser.CreateSubKey(Entry)){
 foreach(var k in previous)r.SetValue(k.Key,k.Value);
 }
 }catch{keep=true;throw new IOException("No se completó la recuperación. Revisa "+stage);}
 throw;
 }finally{if(!keep)try{Directory.Delete(stage,true);}catch{}}
 }
 static void Uninstall(){
 if(!Same(Registered("InstallLocation"),Root))throw new IOException("No se encontró la instalación registrada.");
 if(MessageBox.Show("¿Desinstalar ARK Manager 6.0.3?\n\nSe quitarán el programa y sus accesos directos. Se conservarán los servidores, mundos, mods, preferencias y copias.","ARK Manager ASA",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
 Check();
 if(File.Exists(Exe)&&Hash(Exe)!=Registered("FileHash"))throw new IOException("El ejecutable cambió. Repara la instalación antes de quitarla.");
 Shortcut(Desktop,false);Shortcut(Menu,false);
 using(var run=Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run",true)){
 if(run!=null&&Same(Convert.ToString(run.GetValue("ARK Manager ASA")),"\""+Exe+"\" --inicio-windows"))run.DeleteValue("ARK Manager ASA",false);}
 File.Delete(Exe);File.Delete(Remove);
 Registry.CurrentUser.DeleteSubKeyTree(Entry,false);
 try{Directory.Delete(Root,false);}catch(IOException){}
 MessageBox.Show("ARK Manager se desinstaló. Tus datos se conservan en %LOCALAPPDATA%\\ARKManager y tus servidores siguen en sus carpetas.","ARK Manager ASA");
 }
 static SolidColorBrush Ink(string hex){return new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));}
 static void Wizard(bool automatic){
 var app=new Application();var panel=new StackPanel{Margin=new Thickness(28,24,28,24)};
 var win=new Window{Title="ARK Manager   /   Instalación",Width=565,SizeToContent=SizeToContent.Height,WindowStartupLocation=WindowStartupLocation.CenterScreen,ResizeMode=ResizeMode.NoResize,Background=Ink("#22242C"),Content=panel};
 Func<string,int,string,TextBlock> label=(s,n,color)=>{var t=new TextBlock{Text=s,TextWrapping=TextWrapping.Wrap,FontSize=n,Foreground=Ink(color),Margin=new Thickness(0,4,0,9)};panel.Children.Add(t);return t;};
 var old=Registered("DisplayVersion");bool installed=old!="";
 label("ARK   /   SURVIVAL ASCENDED                                      v6.0.3",13,"#51D8FB");
 label(installed?"Actualizar o reparar ARK Manager":"Instalar ARK Manager",25,"#FFFFFF");
 label((installed?"Versión actual "+old+"   ·   ":"")+"Instalación para tu cuenta de Windows",14,"#CCD3E4");
 label(Root,13,"#83DBF8");
 label("Se incluirá un acceso en Inicio. Al abrir el panel podrás importar los datos portátiles si aún no tienes datos de usuario.",14,"#CCD3E4");
 var desk=new CheckBox{Content="Crear acceso directo en el escritorio",IsChecked=installed?File.Exists(Desktop):true,Foreground=Brushes.White,Margin=new Thickness(0,10,0,12)};panel.Children.Add(desk);
 var note=label("Cierra ARK Manager, ASA y SteamCMD antes de continuar.",13,"#F7D58E");
 var bar=new ProgressBar{Height=5,Visibility=Visibility.Collapsed,Foreground=Ink("#51D8FB")};panel.Children.Add(bar);
 var row=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right,Margin=new Thickness(0,16,0,0)};panel.Children.Add(row);
 var exit=new Button{Content="Cerrar",Width=105,Height=37,Background=Ink("#353944"),Foreground=Brushes.White,BorderThickness=new Thickness(0)};
 var go=new Button{Content=installed?"Actualizar o reparar":"Instalar",Width=175,Height=37,Background=Ink("#51D8FB"),BorderThickness=new Thickness(0),Margin=new Thickness(10,0,0,0)};
 row.Children.Add(exit);row.Children.Add(go);bool busy=false,done=false;
 win.Closing+=(o,e)=>{e.Cancel=busy;};exit.Click+=(o,e)=>win.Close();
 go.Click+=async(o,e)=>{
 try{
 if(done){Process.Start(new ProcessStartInfo(Exe){WorkingDirectory=Root,UseShellExecute=false});win.Close();return;}
 busy=true;go.IsEnabled=exit.IsEnabled=desk.IsEnabled=false;bar.Visibility=Visibility.Visible;bar.IsIndeterminate=true;
 note.Text="Instalando y verificando archivos…";
 bool create=desk.IsChecked==true;
 await Task.Run(()=>{bool owned;using(var mutex=new Mutex(true,@"Local\ARKManager2D",out owned)){if(!owned)throw new IOException("Cierra ARK Manager desde la bandeja.");try{Install(create);}finally{mutex.ReleaseMutex();}}});
 done=true;go.Content="Abrir ARK Manager";note.Foreground=Ink("#76EAC0");note.Text="Instalación completada. Puedes abrir el panel.";desk.Visibility=Visibility.Collapsed;
 if(automatic||installed&&new Version(old)<new Version(VersionName)){
 busy=false;Process.Start(new ProcessStartInfo(Exe){WorkingDirectory=Root,UseShellExecute=false});win.Close();return;}
 }catch(Exception ex){note.Text=ex.GetBaseException().Message;}
 finally{busy=false;bar.Visibility=Visibility.Collapsed;go.IsEnabled=exit.IsEnabled=desk.IsEnabled=true;}
 };
 if(automatic)win.ContentRendered+=(sender,eventArgs)=>{if(!busy&&!done)go.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));};
 app.Run(win);
 }
 [STAThread]static void Main(string[] args){
 try{
#if REMOVE
 if(Same(Self,Remove)){
 var copy=Path.Combine(Path.GetTempPath(),"ARK-Uninstall-"+Guid.NewGuid().ToString("N")+".exe");
 File.Copy(Self,copy);Process.Start(new ProcessStartInfo(copy,Process.GetCurrentProcess().Id.ToString()){UseShellExecute=false,WorkingDirectory=Path.GetTempPath()});return;}
 if(args.Length!=1)return;
 try{using(var p=Process.GetProcessById(int.Parse(args[0])))p.WaitForExit(5000);}catch(ArgumentException){}
 bool owned;using(var mutex=new Mutex(true,@"Local\ARKManager2D",out owned)){if(!owned)throw new IOException("Cierra ARK Manager.");Uninstall();}
#else
 int pid;
 bool automatic=false;
 if(args.Length==2&&args[0]=="--actualizar"&&int.TryParse(args[1],out pid)&&pid>0){
 try{using(var parent=Process.GetProcessById(pid)){
 if(!parent.WaitForExit(30000))throw new IOException("ARK Manager sigue activo. Cierra el panel antes de actualizar.");}}
 catch(ArgumentException){}
 automatic=true;}
 Wizard(automatic);
#endif
 }catch(Exception e){MessageBox.Show(e.GetBaseException().Message,"ARK Manager",MessageBoxButton.OK,MessageBoxImage.Warning);}
 }
}
