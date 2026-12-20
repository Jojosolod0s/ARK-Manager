// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Threading.Tasks;
using static Ui51;

partial class Manager { internal bool Working61=>busy; }
partial class Servers43 {
 void ClusterPanel61(){
  bool editable=true;
  if(copying||guiding57||batch62)return;
  if(!Running("ArkAscendedServer")&&!Running("steamcmd"))Release532();
  var c=Cluster61.Load();bool done=false,dirty=false;
  var title64=new TextBox{Text=c.Caption64,MaxLength=32,Width=310,Margin=new Thickness(6),Height=32};
  title64.TextChanged+=(s,e)=>dirty=true;
  var rows=Col();var readers=new List<Action<Cluster61>>();var ticks=new List<Action>();
  var note=Txt51(c.Nodes.Count==0?"Sin clúster activo. Marca los mapas y guarda para aplicar los puertos sugeridos.":"Clúster guardado · "+c.Nodes.Count+" mapas. Inicia el origen desde Servidores y vuelve aquí para iniciar el destino.",13,cyan);
  note.TextWrapping=TextWrapping.Wrap;
  CheckBox Toggle(string label,bool initial){
   var b=new CheckBox{Content=label,IsChecked=initial,Margin=new Thickness(8)};
   b.Click+=(s,e)=>{dirty=true;note.Text="Cambios pendientes de guardar.";};return b;
  }
  TextBox Number(int value){
   var b=new TextBox{Text=value.ToString(),Width=76,Margin=new Thickness(4)};
   b.TextChanged+=(s,e)=>{dirty=true;note.Text="Cambios pendientes de guardar.";};return b;
  }
  var dinos=Toggle("Permitir dinos",c.Dinos);var items=Toggle("Permitir objetos",c.Items);
  var controls=Row(Txt51("Personajes siempre permitidos",13,pale,true),dinos,items);
  var reserved=c.Nodes.Values.SelectMany(n=>new[]{n.Port,n.Port+1,n.Rcon}).ToHashSet();
  foreach(var p in profiles.Where(x=>!x.Legacy)){
   var n=c.Find(p);int a=Ports612.Game(p),b=Ports612.Tcp(p);
   if(n==null){while(reserved.Contains(a)||reserved.Contains(a+1))a+=2;while(reserved.Contains(b))b++;reserved.UnionWith(new[]{a,a+1,b});}
   var use=Toggle(p.Name,n!=null);var port=Number(n?.Port??a);var tcp=Number(n?.Rcon??b);
   readers.Add(next=>{
    if(use.IsChecked!=true)return;
    if(!int.TryParse(port.Text,out int u)||!int.TryParse(tcp.Text,out int r))throw new IOException("Revisa los puertos de "+p.Name);
    next.Nodes.Add(Storage532.Id(p),new Cluster61.Node{Port=u,Rcon=r});
   });
   string address=Net50.Address(p);
   var status=Txt51("",13,cyan,true);
   var start=Act("Iniciar destino",()=>{
    if(parked?.Working61==true||dirty||Stop615.Any||Running("steamcmd")||copying)throw new IOException("Guarda los cambios y espera a que acaben las operaciones.");
    if(!Confirm("¿Iniciar "+p.Name+" como segundo mapa? Revisa la RAM libre y evita reinicios programados durante el viaje."))return;
    c.Travel(p,profiles);note.Text="Cargando "+p.Name+". Espera a que ambos mapas estén listos.";
   },true);
   var stop=Act("Guardar y detener",async ()=>{
    try{note.Text=await StopMaps615(new[]{p},true);}catch(Exception ex){note.Text=ex.Message;}
   });
   var copy=Act("Copiar Playit",()=>{Clipboard.SetText("open "+Net50.Public(address));note.Text="Acceso copiado para "+p.Name;});
   copy.IsEnabled=address!="";
   var local=Act("Copiar local",()=>{Clipboard.SetText("open "+Net50.Endpoint("127.0.0.1",Cluster61.Udp(p)));note.Text="Acceso local copiado.";});
   rows.Children.Add(Box(Col(Row(use,Txt51(Nice(MapName(p))),status),
    Row(Txt51("UDP"),port,Txt51("RCON local"),tcp,Txt51(address==""?"Configura Playit en Local y Playit.gg":address,12,muted)),
    Row(start,stop,copy,local,Act("Copiar LAN",()=>note.Text=Net50.CopyLan(this,Cluster61.Udp(p))))),9));
   int readyPid=-1,seenPid=-1;
   ticks.Add(()=>{
    bool live=false,ready=false;
    foreach(var proc in Process.GetProcessesByName("ArkAscendedServer"))using(proc)try{
     if(!Server43.Same(proc.MainModule.FileName,p.Exe))continue;live=true;
     ready=readyPid==proc.Id||Cluster61.Ready(p,proc,seenPid!=proc.Id);seenPid=proc.Id;if(ready)readyPid=proc.Id;
    }catch{}
    if(!live)seenPid=readyPid=-1;
    use.IsEnabled=port.IsEnabled=tcp.IsEnabled=editable;
    status.Text=Manager.Label545(live,ready)+(n==null?" · Sin agrupar · UDP "+Ports612.Game(p):" · Guardado · UDP "+n.Port);
    start.IsEnabled=n!=null&&!Stop615.Any&&!live&&!dirty&&Running("ArkAscendedServer");
    stop.IsEnabled=n!=null&&live&&!Stop615.Pending(p);if(Stop615.Pending(p))status.Text="Guardando y deteniendo…";
   });
  }
  var save=Act("Guardar clúster",()=>{
   try{if(Stop615.Any)return;Stopped();
   if(string.IsNullOrWhiteSpace(title64.Text))throw new IOException("Escribe un nombre para el clúster.");
   var next=new Cluster61{Name=title64.Text.Trim(),Id=c.Id,Dinos=dinos.IsChecked==true,Items=items.IsChecked==true};
   foreach(var read in readers)read(next);next.Validate();foreach(var p in profiles.Where(x=>next.Find(x)!=null))Rcon614.Unique(p,next.Find(p).Rcon,profiles,next);
   if(!Confirm("Se actualizarán los permisos de transferencia y puertos RCON de los mapas seleccionados. Al quitar un mapa se restauran sus valores anteriores. ¿Guardar?"))return;
   Stopped();foreach(var profile62 in profiles)Forget62(profile62);next.Save(profiles.ToArray());
   var saved=Cluster61.Load();
   feedback.Text=saved.Nodes.Count==0?"Clúster desactivado. Se restauraron los puertos individuales.":"Guardado y verificado · "+string.Join("   /   ",profiles.Where(p=>saved.Find(p)!=null).Select(p=>p.Name+" UDP "+saved.Find(p).Port));
   Model52.MessageBox.Show(feedback.Text,"Clúster");done=true;
   }catch(Exception ex){note.Text="No se guardó · "+ex.Message;Model52.MessageBox.Show(note.Text,"Clúster");}
  },true);
  var scroll=Scroll(rows);scroll.MaxHeight=Math.Min(360,Math.Max(170,SystemParameters.WorkArea.Height-445));
  void Dismiss621(){
   if(Stop615.Any){note.Text="Espera a que termine el apagado.";return;}
   if(!dirty||Confirm("¿Descartar los cambios sin guardar?"))done=true;
  }
  var body=Col(CloseHeader621(Txt51("Clúster bajo demanda",22,pale,true),"Clúster",Dismiss621),Txt51("Selecciona al menos dos instalaciones. RCON se activará automáticamente. Desmarca todas para desactivar el clúster."),
   Row(Txt51("Nombre del clúster",13,pale,true),title64),controls,Txt51("Playit.gg   /   Un túnel UDP por mapa hacia 127.0.0.1 y su puerto de juego. Mantén RCON privado.",12,muted),
   scroll,note,Row(save,Act("Detener clúster",async ()=>{
    try{note.Text=await StopMaps615(profiles.Where(x=>c.Find(x)!=null).ToArray(),true);}catch(Exception ex){note.Text=ex.Message;}
   }),Act("Abrir transferencias",()=>{Directory.CreateDirectory(Cluster61.Data);Server43.Explore(Cluster61.Data);})));
  body.Width=760;
  var timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(2)};
  void Tick(){var locked=Running("ArkAscendedServer")||Running("steamcmd")||Stop615.Any;title64.IsEnabled=editable=save.IsEnabled=controls.IsEnabled=!locked;foreach(var tick in ticks)tick();}
  timer.Tick+=(s,e)=>Tick();Tick();timer.Start();
  try{Shell52.Overlay(FitDialog621(body),()=>done,Dismiss621);}finally{timer.Stop();Display();}
 }
}
