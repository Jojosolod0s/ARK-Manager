// SPDX-License-Identifier: GPL-3.0-only
using System.Text;
using System;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using DiscordRPC;
using static Ui51;

internal static class Presence645 {
 internal const string App="1585170895083798653",Logo="arkmanager";
 static readonly DateTime started=DateTime.UtcNow;
 static readonly string[] labels={"Activar presencia en Discord","Mostrar nombre del mapa","Mostrar nombre del clúster","Mostrar cantidad de jugadores","Mostrar tiempo con el panel abierto","Mostrar progreso de SteamCMD","Mostrar botón de GitHub","Mantener presencia en la bandeja","Ocultar mientras juego a ARK ASA"};
 static string config;
 static string Bits=>config??=Decode(Session602.Read("Presence645"));
 internal static string Decode(string s)=>s?.Length==9&&s.All(x=>x=='0'||x=='1')?s:"011111111";
 static DiscordRpcClient client;
 static volatile string status="Desactivada";
 static string last;
 static DateTime next;
 internal static void Settings(){
  bool done=false;
  var info=Txt51(status,13,cyan);
  var panel=Col(CloseHeader621(Txt51("Discord Rich Presence",19,pale,true),"Discord",()=>done=true),info,
   Txt51("Comparte tu actividad en el perfil de Discord desde este equipo.",13,muted));
  var checks=labels.Select((s,i)=>new CheckBox{Content=s,IsChecked=Bits[i]=='1',Margin=new Thickness(7)}).ToArray();
  foreach(var b in checks)panel.Children.Add(b);
  panel.Children.Add(Txt51("Requiere Discord de escritorio y compartir actividad habilitado.",12,muted));
  panel.Children.Add(Row(Act("Cancelar",()=>done=true),Act("Guardar presencia",()=>{
   string bits=string.Concat(checks.Select(x=>x.IsChecked==true?"1":"0"));
   Core.Write(Session602.FileFor("Presence645"),bits);config=bits;last=null;next=DateTime.MinValue;
   done=true;Servers43.Main62?.TickPresence645();
  },true)));panel.Width=500;
  var timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};
  timer.Tick+=(o,e)=>info.Text=status;timer.Start();
  try{Shell52.Overlay(FitDialog621(panel),()=>done,()=>done=true);}finally{timer.Stop();}
 }
 internal static void Stop(string reason){
  var c=client;client=null;last=null;status=reason;
  if(c!=null){try{c.ClearPresence();}catch{}try{c.Dispose();}catch{}}
 }
 static bool Playing(){
  foreach(string exe in new[]{"ArkAscended","ArkAscended_BE","ArkAscended-Win64-Shipping"}){
   var processes=Process.GetProcessesByName(exe);
   foreach(var p in processes)p.Dispose();
   if(processes.Length>0)return true;
  }
  return false;
 }
 internal static string Pause(string bits,bool visible,bool playing)=>bits[0]!='1'?"Desactivada":!visible&&bits[7]=='0'?"En pausa · bandeja":playing&&bits[8]=='1'?"En pausa · ARK abierto":"";
 internal static string Short(string s)=>string.Concat(s.EnumerateRunes().Take(24).Select(x=>x.ToString()));
 internal static (string details,string state) Format(string bits,string map,string group,int total,int active,int? players,int? progress,string phase){
  string title=active==0?"Configurando servidores":active==1?"Administrando servidor":"Administrando servidores";
  string line=active==0?total+" servidores registrados":active+" de "+total+" activos";
  if(progress.HasValue&&bits[5]=='1')return ("Actualizando ASA"+(bits[1]=='1'&&map!=""?" · "+Short(map):""),progress<0?"SteamCMD en curso":"SteamCMD · "+Math.Min(100,progress.Value/10)+" %");
  if(active>1&&bits[2]=='1'&&group!="")title="Clúster · "+Short(group);
  if(active==1){if(bits[1]=='1'&&map!="")title="Administrando "+Short(map);line=phase;}
  if(active>0&&bits[3]=='1'&&players.HasValue)line+=" · "+players+" jugadores";
  return (title,line);
 }
 internal static void Update(Servers43 home){
  if(DateTime.UtcNow<next)return;
  next=DateTime.UtcNow.AddSeconds(5);
  var b=Bits;
  string reason=Pause(b,Shell52.win?.IsVisible==true,b[0]=='1'&&b[8]=='1'&&Playing());
  if(reason!=""){Stop(reason);return;}
  var all=home.All62.ToArray();
  var active=all.Where(p=>home.Get62(p,false)?.Live62==true).ToArray();
  var dl=b[5]=='1'?all.FirstOrDefault(p=>home.Get62(p,false)?.downloading58==true):null;
  var target=dl??(active.Length==1?active[0]:null);
  var name=b[1]=='1'&&target!=null?Servers43.Map58(target):"";
  string group="";
  if(active.Length>1&&b[2]=='1'){var c=Cluster61.Load();if(active.All(p=>c.Find(p)!=null))group=c.Caption64;}
  int? players=active.All(p=>home.Get62(p,false).Count62.Contains("/"))?active.Sum(p=>home.Get62(p,false).Total62):null;
  var content=Format(b,name,group,all.Length,active.Length,players,dl==null?null:home.Get62(dl,false).SteamRatio572,active.Length==1?home.Get62(active[0],false).State62:"");
  if(client==null){
   var c=client=new DiscordRpcClient(App);status="Esperando Discord de escritorio";
   c.OnReady+=(s,e)=>{if(client==c)status="Conectado a Discord";};
   c.OnConnectionFailed+=(s,e)=>{if(client==c)status="Esperando Discord de escritorio";};
   c.OnClose+=(s,e)=>{if(client==c)status="Reconectando a Discord";};
   c.OnError+=(s,e)=>{if(client==c)status="Discord rechazó la actividad";};
   c.Initialize();
  }
  var key=b+content.ToString();if(key==last)return;
  client.SetPresence(new RichPresence{Details=content.details,State=content.state,
   Assets=new Assets{LargeImageKey=Logo,LargeImageText="ARK Manager ASA · 6.4.5"},
   Timestamps=b[4]=='1'?new Timestamps(started):null,
   Buttons=b[6]=='1'?new[]{new DiscordRPC.Button{Label="Ver en GitHub",Url="https://github.com/Jojosolod0s/ARK-Manager"}}:null});
  last=key;
 }
}
partial class Servers43{
 internal void TickPresence645(){try{Presence645.Update(this);}catch{Presence645.Stop("Error al conectar con Discord");}}
 void Start645(){
  var timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(2)};
  bool sweeping=false;
  timer.Tick+=async(o,e)=>{
   if(IsDisposed)return;
   TickPresence645();
   if(sweeping)return;
   sweeping=true;
   try{
    var list=profiles.Where(p=>!p.Legacy).ToArray();
    await Task.Run(()=>Manager.Sweep645(list.Select(p=>Storage532.Folder(p,"Panel41")).Distinct().ToArray()));
   }catch(Exception err){Debug.WriteLine(err.GetType().Name);}finally{sweeping=false;}
  };
  timer.Start();FormClosed+=(o,e)=>{timer.Stop();Presence645.Stop("Cerrado");};
 }
}
