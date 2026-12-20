// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Collections.Generic;
using System.Threading.Tasks;
using static Ui51;

partial class Servers43 {
 internal bool batch62;
 readonly HashSet<string> marked62=new(StringComparer.OrdinalIgnoreCase);
 readonly Dictionary<string,string> results62=new(StringComparer.OrdinalIgnoreCase);
 static readonly string[] labels62={"Vista general","Jugadores","Consola global","Recursos","Sincronizar","Discord"};
 string filter62="",query62="",scope62="",lastReport62="";
 DateTime alert62=DateTime.MinValue;
 internal void PulseFleet62(){
  var free=Multi62.Available();var reserve=Multi62.Option("Reserva",20,512);
  if(free>0&&free<reserve&&DateTime.UtcNow>alert62&&pool62.Values.Any(m=>m.Live62)){
   alert62=DateTime.UtcNow.AddMinutes(10);Shell52.Notify55("RAM disponible "+free.ToString("0.0")+" GiB · reserva "+reserve+" GiB");
  }
  SendFleet62();
 }
 internal bool Memory62(Server43 p){
  var peak=Get62(p)?.Peak62??0;var free=Multi62.Available();int reserve=Multi62.Option("Reserva",20,512);
  return free<=0||free-peak>=reserve||Confirm(p.Name+" · RAM libre "+free.ToString("0.0")+" GiB. Pico registrado "+peak.ToString("0.0")+" GiB. Podría quedar menos de "+reserve+" GiB libres. ¿Iniciar igualmente?");
 }
 async Task Batch62(Server43[] targets,string action,string value){
  if(batch62||copying)throw new IOException("Ya hay una operación múltiple en curso.");
  if(targets.Length==0)throw new IOException("Marca al menos un servidor.");
  if(action=="Anunciar")Multi62.Clean(value);
  if(!Confirm(action+" · "+string.Join(", ",targets.Select(x=>x.Name))+"\n"+(action=="Mantenimiento"?"Reinicio diario solo con el mapa vacío, hora de Windows "+value:action=="Iniciar"?"Se usan los ajustes guardados, incluso si no hay contraseña de entrada.":value)))return;
  batch62=true;
  try{
   if(action=="Detener"){lastReport62=await StopMaps615(targets,true);return;}
   var delay=Multi62.Option("Intervalo",30,120);
   foreach(var p in targets)results62[p.Exe]="En cola";
   for(int i=0;i<targets.Length;i++){
    var p=targets[i];
    try{
     if(action=="Iniciar"&&i>0&&delay>0)await Task.Delay(delay*1000);
     if(!profiles.Contains(p))throw new IOException("El perfil cambió.");
     var m=Get62(p)??throw new IOException("Ruta no disponible");
     if(action=="Iniciar"&&!Memory62(p))throw new IOException("Cancelado");
     results62[p.Exe]=action+"…";
     await m.Action62(action,value);results62[p.Exe]=action+" · solicitado";
    }catch(Exception e){results62[p.Exe]=e.Message;}
   }
   lastReport62=string.Join("\n",targets.Select(p=>p.Name+" · "+results62[p.Exe]));
  }finally{batch62=false;Shell52.Notify55(action+" · revisa el resultado en Vista general");}
 }
 internal void Dashboard62(int tab=0){
  if(copying)return;
  var servers=All62.ToArray();var checks=new Dictionary<Server43,CheckBox>();
  var top=new WrapPanel();var body=Col();var header=Txt51("",15,cyan,true);
  var message=Txt51("",12,muted);message.TextWrapping=TextWrapping.Wrap;message.MaxHeight=62;
  var area=Scroll(body);area.Height=Math.Min(450,Math.Max(275,SystemParameters.WorkArea.Height-335));
  var buttons=new WrapPanel();var extra=Col();bool done=false;Action after=null,refresh=null;
  var shell=Col(CloseHeader621(top,"Vista general",()=>done=true),header,extra,area,buttons,message);shell.Width=925;
  Server43[] ChosenMaps()=>servers.Where(p=>marked62.Contains(p.Exe)).ToArray();
  void Open(Server43 p,int route,int terminal=0){after=()=>Shell52.OpenMap62(p,route,terminal);done=true;}
  TextBox Field(string s,int w)=>new TextBox{Text=s,Width=w,Height=32,Margin=new Thickness(4)};
  ComboBox Options(string[] a,int i,int w)=>new ComboBox{ItemsSource=a,SelectedIndex=i,Width=w,Height=32,Margin=new Thickness(4)};
  void Selection(){
   var list=new WrapPanel();
   foreach(var p in servers){
    var check=new CheckBox{Content=Title62(p),IsChecked=marked62.Contains(p.Exe),Margin=new Thickness(7)};
    check.Click+=(o,e)=>{if(check.IsChecked==true)marked62.Add(p.Exe);else marked62.Remove(p.Exe);};
    checks[p]=check;list.Children.Add(check);
   }
   var sc=Scroll(list);sc.MaxHeight=72;extra.Children.Add(sc);
  }
  void Add(string title,Action run,bool primary=false)=>buttons.Children.Add(Act(title,run,primary));
  void Error(Exception ex){message.Text=ex.Message;message.ToolTip=message.Text;}
  void Page(int n){
   tab=n;top.Children.Clear();body.Children.Clear();buttons.Children.Clear();extra.Children.Clear();checks.Clear();refresh=null;message.Text="";
   for(int i=0;i<labels62.Length;i++){int j=i;top.Children.Add(Act(labels62[i],()=>Page(j),j==tab));}

   header.Text=labels62[tab];
   if(servers.Length==0){body.Children.Add(Txt51("Crea o vincula una instalación independiente desde Servidores."));return;}
   if(tab==0){
    var updates=new List<Action>();
    foreach(var p in servers){
     var ck=new CheckBox{IsChecked=marked62.Contains(p.Exe),Margin=new Thickness(6)};checks[p]=ck;
     ck.Click+=(s,e)=>{if(ck.IsChecked==true)marked62.Add(p.Exe);else marked62.Remove(p.Exe);};
     var title=Txt51(Title62(p),14,Color62(p),true);title.Width=202;title.ToolTip=p.Root;
     var state=Txt51("",13,cyan,true);state.Width=169;var numbers=Txt51("",12);numbers.Width=206;
     var detail=Txt51("",12,muted);detail.TextWrapping=TextWrapping.Wrap;
     var row=Row(ck,title,state,numbers,Act("Resumen",()=>Open(p,0)),Act("Consola",()=>Open(p,5)),Act("Detener",()=>HomeStop615(p)));
     body.Children.Add(Box(Col(row,detail),7));
     updates.Add(()=>{var m=Get62(p,false);state.Text=(m?.State62??"Detenido")+"  ·  "+(m?.Count62??"—");
      numbers.Text=m?.Live62==true?m.Stats62:"—";
      detail.Text=Map58(p)+"   ·   UDP "+Cluster61.Udp(p)+"   ·   RCON "+Rcon614.Port(p)+"   "+(m?.Rcon62??"")+"   "+results62.GetValueOrDefault(p.Exe,"");
     });
    }
    var value=Field("",245);value.ToolTip="Texto para anunciar o hora HH:mm para un reinicio diario";
    extra.Children.Add(Row(Act("Marcar todos",()=>{foreach(var p in servers){checks[p].IsChecked=true;marked62.Add(p.Exe);}}),Act("Limpiar",()=>{marked62.Clear();foreach(var b in checks.Values)b.IsChecked=false;}),Txt51("Anuncio u hora de mantenimiento"),value,Act("Resultados",()=>Model52.MessageBox.Show(lastReport62==""?"Sin operaciones":lastReport62))));
    foreach(var action in new[]{"Iniciar","Guardar","Reiniciar","Detener","Copia","Anunciar","Mantenimiento"})
     Add(action,async ()=>{try{await Batch62(ChosenMaps(),action,value.Text);}catch(Exception ex){Model52.MessageBox.Show(ex.Message);}},action=="Iniciar");
    refresh=()=>{foreach(var u in updates)u();var active=pool62.Values.Where(m=>m.Live62).ToArray();
     header.Text=active.Length+" / "+servers.Length+" activos    ·    "+active.Sum(m=>m.Total62)+" jugadores confirmados    ·    CPU "+active.Sum(m=>m.Cpu62).ToString("0.0")+" %    ·    RAM ASA "+active.Sum(m=>m.GiB62).ToString("0.0")+" GiB";
     message.Text=batch62?"Operación en curso. Puedes cerrar esta vista.":"Marca los mapas para las acciones inferiores. Mantenimiento programa un reinicio diario solo si el mapa está vacío.";};
   }else if(tab==1){
    var search=Field(filter62,240);var text=Field("",285);var player=Field("",270);
    extra.Children.Add(Row(Txt51("Buscar"),search,Txt51("EOS"),player,Act("Copiar ID",()=>Clipboard.SetText(player.Text))));
    Selection();search.TextChanged+=(o,e)=>filter62=search.Text;
    var history=new CheckBox{Content="Historial",Margin=new Thickness(6)};buttons.Children.Add(history);
    foreach(var cmd in new[]{"Dar admin","Revocar"})Add(cmd,async ()=>{try{await Batch62(ChosenMaps(),cmd,player.Text.Trim());}catch(Exception ex){Error(ex);}});
    buttons.Children.Add(Txt51("Mensaje"));buttons.Children.Add(text);
    message.Text="Pulsa un nombre para seleccionar su EOS. Los permisos se aplican a los mapas marcados al reiniciar.";
    refresh=()=>{body.Children.Clear();foreach(var p in servers){
     var m=Get62(p,false);
     if(history.IsChecked==true){
      var file=Path.Combine(Storage532.PanelSource(p),"Conexiones.tsv");
      foreach(var line in Ini.Rows(Core.Read(file)).Where(x=>x.Length>0&&x.Contains(filter62,StringComparison.OrdinalIgnoreCase)).TakeLast(80))body.Children.Add(Txt51(p.Name+"   ·   "+line.Replace("\t","   "),12));
      continue;
     }
     if(m==null)continue;
     foreach(var user in m.List62().Where(x=>(x.name+x.id+p.Name).Contains(filter62,StringComparison.OrdinalIgnoreCase))){
      void Send(string cmd){if(!Confirm(cmd+" · "+user.name+" en "+p.Name+"?"))return;Do();}
      async void Do(){try{await m.Action62("Expulsar",user.id);}catch(Exception ex){Error(ex);}}
      body.Children.Add(Box(Row(Act(user.name,()=>player.Text=user.id),Txt51(p.Name,13,Color62(p)),Txt51(user.elapsed),Act("Copiar EOS",()=>Clipboard.SetText(user.id)),Act("Mensaje",async ()=>{try{if(Confirm("¿Enviar el mensaje a "+user.name+" en "+p.Name+"?"))await m.Action62("Mensaje",user.id+"\t"+text.Text);}catch(Exception ex){Error(ex);}}),Act("Expulsar",()=>Send("Expulsar"))),5));
     }}
     if(body.Children.Count==0)body.Children.Add(Txt51("Sin coincidencias. Revisa la conexión RCON de los mapas activos."));};
   }else if(tab==2){
    var scope=Options(new[]{"Todos"}.Concat(servers.Select(p=>p.Name)).ToArray(),Math.Max(0,Array.FindIndex(servers,p=>p.Exe==scope62)+1),205);
    var search=Field(query62,210);var follow=new CheckBox{Content="Seguir",IsChecked=true,Margin=new Thickness(6)};var count=Txt51("",12,cyan);
    var channel=Options(new[]{"ASA","SteamCMD","Playit.gg"},0,130);
    extra.Children.Add(Row(scope,channel,search,follow,count));
    var command=Field("",420);var history=new List<string>();int pos=0;buttons.Children.Add(command);
    Add("Enviar RCON",()=>{if(scope.SelectedIndex<1)throw new IOException("Selecciona un mapa para enviar comandos.");var m=Get62(servers[scope.SelectedIndex-1]);m.Submit54(command.Text);history.Add(command.Text);pos=history.Count;command.Clear();},true);
    Add("Anunciar a todos",async ()=>{try{await Batch62(servers.Where(Live50).ToArray(),"Anunciar",command.Text);}catch(Exception ex){Error(ex);}});
    Add("Ver consola",()=>Open(servers[Math.Max(0,scope.SelectedIndex-1)],5,channel.SelectedIndex));
    string last=null,seen=null,criteria=null;int unread=0;
    command.PreviewKeyDown+=(s,e)=>{if(e.Key==System.Windows.Input.Key.Up||e.Key==System.Windows.Input.Key.Down){pos=Math.Clamp(pos+(e.Key==System.Windows.Input.Key.Up?-1:1),0,history.Count);command.Text=pos==history.Count?"":history[pos];e.Handled=true;}};
    refresh=()=>{
     var chosen=scope.SelectedIndex>0?servers[scope.SelectedIndex-1]:null;scope62=chosen?.Exe??"";query62=search.Text;
     var logs=servers.Where(x=>chosen==null||x==chosen).SelectMany(p=>{
      var path=Feed54.FileName(Path.Combine(Storage532.PanelSource(p),"Consolas"),channel.SelectedIndex);
      var raw=Feed54.Tail(path);
      if(channel.SelectedIndex==0&&raw.Length==0)raw=Feed54.Tail(Path.Combine(p.Saved,"Logs","ShooterGame.log"));
      return raw.Split('\n').Where(x=>x!=""&&x.Contains(query62,StringComparison.OrdinalIgnoreCase)).TakeLast(120).Select(x=>(p,line:Core.Safe(x)));
     }).OrderBy(x=>x.line.Length>=8?x.line.Substring(0,8):x.line).TakeLast(280).ToArray();
     var key=string.Join("\n",logs.Select(x=>x.p.Name+x.line));
     var view=scope62+"|"+channel.SelectedIndex+"|"+query62;
     if(view!=criteria){criteria=view;seen=last=null;unread=0;history.Clear();pos=0;}
     if(key!=last){
      if(follow.IsChecked!=true&&last!=null){if(key!=seen){seen=key;unread++;}count.Text=unread+" actualizaciones";return;}
      seen=key;
      last=key;unread=0;count.Text=logs.Length+" líneas";body.Children.Clear();
      foreach(var log in logs)body.Children.Add(Txt51("["+log.p.Name+"]  "+log.line,12,Color62(log.p)));
      if(follow.IsChecked==true)area.ScrollToEnd();
     }
    };
   }else if(tab==3){
    var reserve=Field(Multi62.Option("Reserva",20,512).ToString(),80);
    var intervals=new[]{0,15,30,60,120};var delay=Options(intervals.Select(x=>x+" s").ToArray(),Math.Max(0,Array.IndexOf(intervals,Multi62.Option("Intervalo",30,120))),110);
    extra.Children.Add(Row(Txt51("Reserva de RAM (GiB)"),reserve,Txt51("Tiempo entre inicios"),delay,Act("Guardar",()=>{
     if(!int.TryParse(reserve.Text,out int v)||v<0||v>512)throw new IOException("Indica de 0 a 512 GiB.");
     Session602.Set("Reserva",v.ToString());Session602.Set("Intervalo",intervals[delay.SelectedIndex].ToString());message.Text="Preferencias guardadas.";
    },true)));
    refresh=()=>{body.Children.Clear();header.Text="Memoria libre en Windows   ·   "+Multi62.Available().ToString("0.0")+" GiB";
     foreach(var p in servers){var m=Get62(p,false);double peak=m?.Peak62??0;
      body.Children.Add(Box(Col(Txt51(Title62(p),16,Color62(p),true),Txt51((m?.Stats62??"Detenido")+"     ·     "+(peak>0?"Pico observado "+peak.ToString("0.0")+" GiB":"Sin historial de RAM"))),9));}
     body.Children.Add(Txt51("El pico registrado desde la 6.2 sirve de estimación. La reserva genera avisos y no limita a Windows.",12,muted));};
   }else if(tab==4){
    Selection();var source=Options(servers.Select(p=>p.Name).ToArray(),Math.Max(0,Array.IndexOf(servers,Chosen)),240);
    var groups=Multi62.Groups.Select(x=>new CheckBox{Content=x,Margin=new Thickness(9)}).ToArray();
    var choices=new WrapPanel();foreach(var b in groups)choices.Children.Add(b);
    extra.Children.Add(Row(Txt51("Origen"),source,Txt51("Marca los destinos arriba. El origen se excluye.")));extra.Children.Add(choices);
    body.Children.Add(Txt51("Los destinos deben estar detenidos. Se conserva un historial anterior en HistorialINI/Multi62."));
    Add("Comparar y aplicar",()=>{
     var src=servers[source.SelectedIndex];var flags=groups.Select(x=>x.IsChecked==true).ToArray();
     if(!flags.Any(x=>x))throw new IOException("Marca al menos una categoría.");
     var dest=ChosenMaps().Where(x=>x!=src).ToArray();if(dest.Length==0)throw new IOException("Marca los destinos.");
     var data=Get62(src).Source624();
     var plans=dest.Select(x=>(p:x,plan:Get62(x).Preview62(data,flags))).ToArray();
     var report=string.Join("\n",plans.Select(v=>v.p.Name+" · "+Multi62.Report(v.plan.old,v.plan.next)));
     body.Children.Clear();var preview=Txt51(report);preview.TextWrapping=TextWrapping.Wrap;body.Children.Add(preview);
     if(!Confirm((flags[3]?"Los nombres conocidos del origen reemplazarán los nombres y alias del destino.\n":"")+"Origen "+src.Name+" · Se reemplazarán las categorías seleccionadas con sus valores guardados.\n"+report+"\n¿Aplicar?"))return;
     foreach(var item in plans){Get62(item.p).Apply62(item.plan.old,item.plan.next);body.Children.Add(Txt51("Aplicado · "+item.p.Name,13,cyan));}
    },true);
    message.Text="Se excluyen mapa, rutas, puertos, claves, webhook y mundos. Se copian nombres y alias por ID. Las reglas cubren criaturas, engramas, objetos y daños.";
   }else{
    DiscordSettings62(body,servers);
   }
   area.ScrollToTop();refresh?.Invoke();
  }
  Page(tab);
  var timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(2)};
  timer.Tick+=(o,e)=>{try{if(Shell52.FleetTop62)refresh?.Invoke();}catch(Exception ex){Error(ex);}};
  timer.Start();try{Shell52.Overlay(FitDialog621(shell),()=>done,()=>done=true);}finally{timer.Stop();}
  after?.Invoke();
 }
}
static partial class Shell52{
 internal static bool FleetTop62=>exits.Count==1;
 internal static void Fleet62(int tab=0){if(Home58!=null&&exits.Count==0)Home58.Dashboard62(tab);}
}
