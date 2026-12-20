// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Threading.Tasks;
using static Ui51;
partial class Manager {
 internal bool Hook62=>ValidHook42(hook42);
 internal static Map642 Public642(Server43 p,Manager m,bool names,bool links,bool member){
  bool live=m?.Live62==true;
  bool ready=live&&m.mapReady&&!Stop615.Pending(p)&&!m.downloading58;
  int? players=!live?0:string.IsNullOrWhiteSpace(m.Count62)||m.Count62=="—"?null:m.Total62;
  int? slots=null;
  try{if(int.TryParse(Core.Get(Core.Read(Path.Combine(p.Saved,"Manager2.ini")),"ASA","Slots"),out var n)&&n>0)slots=n;}catch(IOException){}
  return new Map642(Servers43.Map58(p),p.Name,ready?"Listo para jugar":m?.State62??"Detenido",live,ready,players,slots,
   names&&live&&m.rosterD&&players>0?string.Join(", ",m.List62().Select(x=>x.name)):"",
   ready&&links&&m.joinD?Link641(Net50.Address(p),true,true,true):"",member);
 }
 internal async Task Publish62(string body){
  var url=hook42;Require(ValidHook42(url),"Configura el webhook del mapa elegido en Operaciones.");
  string file=IdPathD(url)+".global62";var id=Core.Read(file).Trim();
  var reply=await Task.Run(()=>RequestD(url,id,body));
  if(LostD(reply.status,reply.result.code,id)){Core.Write(file,"");return;}
  Require(AcceptedD(reply.status,id=="",reply.result.id),"Discord · HTTP "+reply.status);
  if(id=="")Core.Write(file,reply.result.id);
 }
}
partial class Servers43{
 DateTime nextFleet62;bool sending62;string discord62="En espera";
 internal static int Mode62=>Multi62.Option("DiscordModo",0,2);
 void DiscordSettings62(StackPanel body,Server43[] maps){
  var mode=new ComboBox{ItemsSource=new[]{"Individual por mapa","Solo resumen global","Resumen global y avisos individuales"},SelectedIndex=Mode62,Height=36,Margin=new Thickness(6)};
  var source=new ComboBox{ItemsSource=maps.Select(p=>p.Name).ToArray(),SelectedIndex=Math.Max(0,Array.FindIndex(maps,p=>Storage532.Id(p)==Session602.Read("DiscordOrigen"))),Height=36,Margin=new Thickness(6)};
  var names=new CheckBox{Content="Mostrar nombres si el mapa también permite mostrarlos",IsChecked=Session602.Read("DiscordNombres")=="1",Margin=new Thickness(8)};
  var links=new CheckBox{Content="Mostrar Playit de cada mapa listo que permita compartir su conexión",IsChecked=Session602.Read("DiscordPlayit641")=="1",Margin=new Thickness(8)};
  var status=Txt51(discord62,13,cyan);
  body.Children.Add(Box(Col(Txt51("Publicación de estado",17,pale,true),mode,Txt51("El resumen usa el webhook guardado de este servidor"),source,names,links,
   Txt51("Incluye todos los mapas del catálogo. Los avisos individuales conservan su canal y sus permisos.",12,muted),
   Act("Guardar modo",()=>{
    var p=maps[source.SelectedIndex];if(mode.SelectedIndex>0){
     if(Get62(p)?.Hook62!=true)throw new IOException("Guarda primero el webhook de "+p.Name+" en Operaciones → Integraciones.");
     if(!Confirm("¿Publicar el estado de todos los mapas cada 30 segundos en el canal de "+p.Name+"?"+(links.IsChecked==true?"\nSe compartirán las direcciones de Playit autorizadas en ese canal.":"")))return;
    }
    Session602.Set("DiscordPlayit641",links.IsChecked==true?"1":"0");Session602.Set("DiscordOrigen",Storage532.Id(p));Session602.Set("DiscordNombres",names.IsChecked==true?"1":"0");Session602.Set("DiscordModo",mode.SelectedIndex.ToString());
    nextFleet62=DateTime.MinValue;status.Text="Modo guardado.";SendFleet62();
   },true),status)));
  var timer=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromSeconds(3)};
  timer.Tick+=(o,e)=>status.Text=discord62;status.Loaded+=(o,e)=>timer.Start();status.Unloaded+=(o,e)=>timer.Stop();
 }
 async void SendFleet62(){
  if(sending62||Mode62==0||DateTime.UtcNow<nextFleet62)return;
  sending62=true;nextFleet62=DateTime.UtcNow.AddSeconds(30);
  try{
   var id=Session602.Read("DiscordOrigen");
   var owner=All62.FirstOrDefault(p=>Storage532.Id(p)==id);
   if(owner==null)throw new IOException("Vuelve a seleccionar el canal global.");
   var names=Session602.Read("DiscordNombres")=="1";
   bool links=Session602.Read("DiscordPlayit641")=="1";
   var cluster=Cluster61.Load();
   var entries=All62.Select(p=>Manager.Public642(p,Get62(p,false),names,links,cluster.Find(p)!=null)).ToArray();
   await Get62(owner).Publish62(Map642.Body(entries,cluster.Caption64));
   discord62="Actualizado · "+DateTime.Now.ToString("HH:mm:ss");
  }catch{discord62="No se confirmó la actualización. Revisa el canal y la conexión.";}
  finally{sending62=false;}
 }
}
