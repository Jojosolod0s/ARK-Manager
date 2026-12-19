// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using static Ui51;
partial class Servers43{
 internal void Restore602(){
 if(!Session602.Resume)return;
 var index=profiles.FindIndex(s=>Server43.Same(s.Root,Session602.Read("Ultimo")));
 if(index<0)return;
 Select50(index);var p=profiles[index];
 if(p.Legacy||!Directory.Exists(p.Home)||!File.Exists(p.Exe)||copying||Running("steamcmd"))return;
 try{Open(false,Session602.Section(Session602.Read("Vista")));}catch(Exception ex){feedback.Text=ex.Message;}
 }
}
partial class Manager{
 internal string Tip602=>online.Text+" jugadores · CPU "+cpu.Text+" · RAM "+ram.Text+" · "+uptime.Text;
 string extra602="",disk602="";
 DateTime scan602;
 async void Size602(){
 scan602=DateTime.UtcNow.AddMinutes(15);
 try{
 var path=game;
 var size=await Task.Run(()=>Directory.EnumerateFiles(path,"*",new EnumerationOptions{RecurseSubdirectories=true,IgnoreInaccessible=true,AttributesToSkip=FileAttributes.ReparsePoint}).Sum(f=>new FileInfo(f).Length));
 disk602="   ·   ASA "+(size/1073741824d).ToString("0.0")+" GiB";
 }catch{disk602="";}
 }
 DateTime update602;
 string Info602(){
 if(Current52==0&&DateTime.UtcNow>=scan602&&File.Exists(exe))Size602();
 try{if(DateTime.UtcNow>=update602){
 update602=DateTime.UtcNow.AddSeconds(30);
 var count=Meta("Mods").Split(',',StringSplitOptions.RemoveEmptyEntries).Distinct().Count();
 var last=string.IsNullOrEmpty(times56)?"":Core.Read(times56).Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries).LastOrDefault();
 extra602="Mods activos  "+count+(int.TryParse(last,out var seconds)?"    ·    Último arranque medido  "+seconds+" s":"");
 }
 }catch(IOException){}catch(UnauthorizedAccessException){}return extra602+disk602;}
}
static partial class Shell52{
 static void Persist602(){Session602.Set("Avisos",string.Join("\n",notes55.Take(80)));}
 internal static async void Boot602(Servers43 home){
 try{
 var history=Session602.Events();
 if(Data595.Installed60&&history.Length>0&&!history[0].Contains("Reparación")&&Session602.Read("Saludo")!=history[0]&&history[0].EndsWith(" → 6.0.3",StringComparison.Ordinal)){
 bool done=false;
 var box=Col(Txt51("Bienvenido a ARK Manager 6.0.3",22,pale,true),Txt51(history[0],14,cyan,true),Txt51("El historial de versiones y los ajustes de inicio están en Servidores."),Txt51("La campana conserva los últimos 80 avisos. Desde la bandeja puedes"),Txt51("guardar el mundo y crear una copia."),Act("Continuar",()=>done=true,true));
 box.Width=555;Overlay(box,()=>done,()=>done=true);
 Session602.Set("Saludo",history[0]);Notify55("ARK Manager actualizado a 6.0.3");
 }
 if(ending)return;
 home.Restore602();
 if(Environment.GetCommandLineArgs().Contains("--inicio-windows")&&Session602.Read("Bandeja")=="1"&&tray58.Visible&&exits.Count==0)win.Hide();
 if(Session602.Read("Limpiar")!="0"){
 int n=await Task.Run(()=>Session602.Clean(Path.Combine(Data595.Local,"Actualizaciones"),DateTime.UtcNow));
 if(n>0&&!ending)Notify55("Instaladores antiguos retirados · "+n);}
 }catch(Exception ex){Data595.Log(ex);}
 }
 internal static void Preferences602(){
 bool done=false;
 CheckBox Toggle(string title,bool value)=>new CheckBox{Content=title,IsChecked=value,Margin=new Thickness(6)};
 var run=Toggle("Abrir ARK Manager al iniciar sesión en Windows",Session602.Registered());
 var tray=Toggle("Iniciar en la bandeja al entrar en Windows",Session602.Read("Bandeja")=="1");
 var remember=Toggle("Retomar el último servidor y su sección principal sin iniciar ASA",Session602.Resume);
 var clean=Toggle("Limpiar instaladores de la caché con más de 7 días y conservar el último",Session602.Read("Limpiar")!="0");
 var events=Col();foreach(var item in Session602.Events().DefaultIfEmpty("Sin instalaciones registradas desde la versión 6.0.3."))events.Children.Add(Txt51(item));
 var scroll=Scroll(events);scroll.MaxHeight=170;
 var save=Act("Guardar",()=>{
 Session602.Register(run.IsChecked==true);
 Session602.Set("Bandeja",tray.IsChecked==true?"1":"0");Session602.Set("Retomar",remember.IsChecked==true?"1":"0");Session602.Set("Limpiar",clean.IsChecked==true?"1":"0");
 done=true;Notify55("Preferencias de inicio guardadas");},true);
 var panel=Col(Txt51("Inicio y versiones",22,pale,true),run,tray,remember,clean,Txt51("Historial de instalaciones",16,cyan,true),Box(scroll,8),Txt51("Última consulta correcta   ·   "+(Session602.Read("Consulta")==""?"Pendiente":Session602.Read("Consulta")),13,muted),Row(save,Act("Cerrar",()=>done=true)));
 panel.Width=610;Overlay(panel,()=>done,()=>done=true);}
}
