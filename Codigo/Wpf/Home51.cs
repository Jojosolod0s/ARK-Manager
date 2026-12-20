using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using System.Text.RegularExpressions;
using F=Model52;
using static Ui51;

partial class Servers43 {
 static void Track614(Server43 p,TextBlock line){
  var pulse=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromSeconds(12)};
  bool working=false;
  async void Probe(object sender,EventArgs e){
   if(working||!line.IsVisible)return;
   working=true;
   try{if(Stop615.Pending(p)){line.Text="Guardando y deteniendo…";return;}line.Text=await System.Threading.Tasks.Task.Run(()=>Rcon614.Probe(p));}finally{working=false;}
  }
  pulse.Tick+=Probe;line.Loaded+=(s,e)=>{pulse.Start();Probe(s,e);};line.Unloaded+=(s,e)=>pulse.Stop();
 }
 internal void Home51(Grid root){
 var dock=new DockPanel();root.Children.Add(dock);
 var menu=Shell52.Navigation(dock,this,null);
 var main=new DockPanel{Margin=new Thickness(13,6,13,6)};dock.Children.Add(main);
 var status51=Txt51(state.Text,13,cyan);
 var pick=new ComboBox{Width=188,Height=32,Margin=new Thickness(6)};
 var header=Row(Act("☰",()=>menu.Visibility=menu.IsVisible?Visibility.Collapsed:Visibility.Visible),pick,status51);DockPanel.SetDock(header,System.Windows.Controls.Dock.Top);main.Children.Add(header);
 var footer=Txt51(feedback.Text,12,muted);footer.TextWrapping=TextWrapping.Wrap;DockPanel.SetDock(footer,System.Windows.Controls.Dock.Bottom);main.Children.Add(footer);
 feedback.TextChanged+=(s,e)=>footer.Text=feedback.Text;
 var body=Col();var sc=Ui51.Scroll(body);main.Children.Add(sc);
 bool loading=false;
 pick.SelectionChanged+=(s,e)=>{if(!loading&&pick.SelectedIndex>=0&&!copying)Select50(pick.SelectedIndex);};
 Button mirror(F.Button b){var a=Act(b.Text,()=>{if(!copying&&!b.IsDisposed)b.PerformClick();},b.BackColor==mint);a.IsEnabled=b.Enabled;if(b.Text=="Detener")a.Foreground=Ink("#FF9D91");return a;}
 int filter64=0;bool grouped64=false;
 Action pulse64=null;DateTime next64=DateTime.MinValue;
 void draw(){
 loading=true;body.Children.Clear();pick.ItemsSource=profiles.Select(s=>s.Name).ToArray();pick.SelectedIndex=list.SelectedIndex;loading=false;status51.Text=state.Text;
 Button dropdown(string title,Action<Button> open,bool primary=false){
  Button target=null;
  target=Act(title,()=>{if(!copying)open(target);},primary);
  return target;
 }
 var create=dropdown("+ Crear servidor  ▾",CreateMenu,true);
 create.ToolTip="Nuevo con SteamCMD, vincular existente o duplicar instalación";
 create.IsEnabled=!copying;
 var heading=Heading621(Txt51("Gestión de servidores",23,pale,true),create);
 var actions=new WrapPanel();
 var views=Row(mirror(gridButton),mirror(rowButton));
 ((Button)views.Children[rows?1:0]).Foreground=Ink(cyan);
 actions.Children.Add(views);
 actions.Children.Add(Row(Act("Vista general",()=>Dashboard62()),Act("Clúster",ClusterPanel61)));
 var tools=Row(dropdown("Panel  ▾",anchor=>PopupAt622(anchor,"Asistente",(Action)Guide57,"Inicio y versiones",(Action)Shell52.Preferences602,
   Data595.Installed60?"Abrir datos":"Datos y migración",(Action)DataPanel595,"Actualizar panel",(Action)Update60.Show)));
 if(Chosen!=null){
  var selected=dropdown("Servidor  ▾",More);
  selected.ToolTip="Opciones de "+Chosen.Name;tools.Children.Add(selected);
 }
 actions.Children.Add(tools);
 var stop=Act("Detener todos",()=>HomeStop615());
 stop.ToolTip="Todos los servidores, incluidos los ocultos por el filtro";stop.Foreground=Ink("#FF9D91");
 actions.Children.Add(stop);
 Cluster61 c64;try{c64=Cluster61.Load();}catch(Exception err){c64=new Cluster61();feedback.Text="Revisa la configuración del clúster · "+err.Message;}
 var members=profiles.Where(p=>c64.Find(p)!=null).ToArray();
 var badges=new System.Collections.Generic.List<Button>();
 var filters=new ComboBox{ItemsSource=new[]{"Todos","En clúster","Independientes"},SelectedIndex=filter64,Width=142,Height=32,Margin=new Thickness(4)};
 filters.SelectionChanged+=(o,e)=>{if(filters.SelectedIndex>=0){filter64=filters.SelectedIndex;draw();}};
 var group=new CheckBox{Content="Agrupar",IsChecked=grouped64,Margin=new Thickness(8),VerticalAlignment=VerticalAlignment.Center};
 group.Click+=(o,e)=>{grouped64=group.IsChecked==true;draw();};
 var strip=new WrapPanel();strip.Children.Add(filters);strip.Children.Add(group);
 var summary=Act("",ClusterPanel61);summary.MaxWidth=300;
 async void Run64(string action){
  try{
   var targets=members.Where(p=>Live50(p)==(action=="Detener")).ToArray();
   if(targets.Length==0){feedback.Text="No hay mapas pendientes para esta acción.";return;}
   await Batch62(targets,action,"");
  }catch(Exception ex){Warn(ex.Message);}
 }
 var launch=Act("Iniciar clúster",()=>Run64("Iniciar"));
 var halt=Act("Detener clúster",()=>Run64("Detener"));
 if(c64.Nodes.Count>0){strip.Children.Add(summary);strip.Children.Add(launch);strip.Children.Add(halt);}
 pulse64=()=>{
  if(c64.Nodes.Count==0)return;
  var active=members.Where(Live50).ToArray();
  bool missing=members.Length!=c64.Nodes.Count||members.Any(p=>!System.IO.File.Exists(p.Exe));
  var state64=c64.Status64(active.Length,missing);
  var color=missing?"#FFBA67":active.Length==0?"#BEC3CC":active.Length==members.Length?"#58DEAB":cyan;
  string count=active.Length+"/"+c64.Nodes.Count+" activos";
  string tip=c64.Caption64+" · "+state64+" · "+count+"\n"+
   string.Join("\n",members.Select(p=>p.Name+" · "+Map58(p)+" · "+(!System.IO.File.Exists(p.Exe)?"Falta ASA":active.Contains(p)?Get62(p,false)?.State62??"En ejecución":"Detenido")))+
   (members.Length!=c64.Nodes.Count?"\nFaltan perfiles vinculados":"")+"\n\nPersonajes ✓   Dinosaurios "+(c64.Dinos?"✓":"×")+"   Objetos "+(c64.Items?"✓":"×")+"\nClic para configurar";
  summary.Content="⛓  "+state64+" · "+count;summary.Foreground=Ink(color);summary.ToolTip=tip;
  launch.IsEnabled=!missing&&!batch62&&active.Length<members.Length&&!Stop615.Any;
  halt.IsEnabled=!batch62&&active.Length>0&&!Stop615.Any;
  foreach(var b in badges){b.Foreground=Ink(color);b.ToolTip=tip;}
 };
 body.Children.Add(Box(Col(heading,actions,strip)));
 var cards=new UniformGrid{Columns=rows?1:Math.Clamp((int)((sc.ActualWidth>0?sc.ActualWidth:ClientSize.Width-245)/302),1,5)};
 var solo64=new UniformGrid{Columns=cards.Columns};int stars64=0;
 bool split=grouped64&&filter64==0&&members.Length>0;
 if(split)body.Children.Add(Txt51("⛓  "+c64.Caption64,15,cyan,true));
 body.Children.Add(cards);
 if(profiles.Count==0){cards.Columns=1;cards.Children.Add(Box(Col(Txt51("Aún no hay servidores",19),Txt51("Vincula tu instalación de ASA o crea una nueva con SteamCMD.",13,muted),Row(Act("Vincular instalación",()=>Add(true)),Act("Crear servidor",()=>Add(false),true))),27));return;}
 int index=0,favorites59=0;
 foreach(var card in shelf.Controls.OfType<F.Panel>()){
 int k=index++;var profile=profiles[k];bool linked=members.Contains(profile);if(filter64==1&&!linked||filter64==2&&linked)continue;var src=card.Controls[0];var info=Col();var layout=new DockPanel();
 var style59=Style59(profile);var map=MapName(profile);var photo=Photo(Index50(map),(style59.star?"★  ":"")+Nice(map),Live50(profile)?"En línea":!System.IO.File.Exists(profile.Exe)?"Por instalar":"Detenido",()=>Select50(k),rows?103:110);
 var cover64=new Grid();cover64.Children.Add(photo);
 if(rows)cover64.Width=176;else DockPanel.SetDock(cover64,System.Windows.Controls.Dock.Top);layout.Children.Add(cover64);
 if(linked){
  var badge=Act("",ClusterPanel61);badge.Content=new TextBlock{Text="⛓  "+c64.Caption64,TextTrimming=TextTrimming.CharacterEllipsis};
  badge.Padding=new Thickness(7,3,7,3);badge.FontSize=12;badge.MaxWidth=rows?155:145;badge.Background=Ink("#24252A");
  badge.HorizontalAlignment=rows?HorizontalAlignment.Left:HorizontalAlignment.Right;badge.VerticalAlignment=rows?VerticalAlignment.Center:VerticalAlignment.Top;
  badges.Add(badge);if(rows)layout.Children.Add(badge);else cover64.Children.Add(badge);
 }else if(rows)layout.Children.Add(Txt51("Independiente",12,muted));
 int ix=0;foreach(var l in src.Controls.OfType<F.Label>().OrderBy(l=>l.Top)){var t=Txt51(l.Text,ix==0?16:12,ix==0?pale:ix==1?muted:cyan,ix==0);t.ToolTip=profile.Root;t.MouseLeftButtonUp+=(s,e)=>Select50(k);info.Children.Add(t);ix++;}
 var btns=new Grid();foreach(double weight in new[]{1.4,1.0,1.1})btns.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(weight,GridUnitType.Star)});
 var commands=src.Controls.OfType<F.Button>().OrderBy(b=>b.Left).Select(mirror).ToArray();
 var edit=Act("Editar",()=>Edit531(profile));edit.ToolTip="Editar puertos o ubicación · "+profile.Game;
 foreach(var button in new[]{commands[0],edit,commands[1]}){button.FontSize=12;button.Padding=new Thickness(2,5,2,5);Grid.SetColumn(button,btns.Children.Count);btns.Children.Add(button);}
 var rcon614=Txt51("RCON · Consultando…",12,cyan);
 info.Children.Add(rcon614);Track614(profile,rcon614);
 info.Children.Add(btns);info.Margin=new Thickness(6);layout.Children.Add(info);
 var activity=Txt51("Consultando actividad…",11,muted);if(!rows){info.Children.Insert(info.Children.Count-1,activity);Detail55(profile,activity);}
 var tile=Box(layout,2);if(profile==Chosen)tile.BorderBrush=Ink(cyan);if(style59.color!=""){tile.BorderBrush=Ink(style59.color);tile.BorderThickness=new Thickness(4,1,1,1);}
 if(split&&!linked){if(style59.star)solo64.Children.Insert(stars64++,tile);else solo64.Children.Add(tile);}else if(style59.star)cards.Children.Insert(favorites59++,tile);else cards.Children.Add(tile);
 var normal=tile.BorderBrush;tile.MouseEnter+=(s,e)=>tile.BorderBrush=Ink(cyan);tile.MouseLeave+=(s,e)=>tile.BorderBrush=normal;var ctx=new ContextMenu();void Option(string text,Action go){var item=new MenuItem{Header=text};item.Click+=(o,e)=>go();ctx.Items.Add(item);}Option("Personalizar tarjeta y favorito",()=>Card59(profile));Option("Administrar",()=>commands[0].RaiseEvent(new RoutedEventArgs(Button.ClickEvent)));Option("Editar ubicación",()=>Edit531(profile));Option("Calcular espacio de ASA",()=>Disk55(profile));Option("Desvincular",()=>{if(!copying&&profiles.Contains(profile)){Select50(profiles.IndexOf(profile));try{Unlink();}catch(Exception ex){Warn(ex.Message);}}});Option("Eliminar servidor",()=>Remove571(profile));tile.ContextMenu=ctx;}
 pulse64();
 if(solo64.Children.Count>0){body.Children.Add(Txt51("Independientes",15,pale,true));body.Children.Add(solo64);}
 if(cards.Children.Count==0&&!split)body.Children.Add(Txt51("Sin servidores para este filtro.",14,muted));
 if(!profiles.Any(p=>p==Chosen&&(filter64==0||members.Contains(p)==(filter64==1))))return;
 var links=new UniformGrid{Columns=3};foreach(var block in network.Controls.OfType<F.Panel>().OrderBy(x=>x.Left)){
 var lines=block.Controls.OfType<F.Label>().OrderBy(x=>x.Top).ToArray();var addr=Txt51(lines[1].Text,12,muted);addr.ToolTip=addr.Text;
 links.Children.Add(Box(Col(Txt51(lines[0].Text,14,pale,true),addr,mirror(block.Controls.OfType<F.Button>().First())),8,"#202126"));}
 body.Children.Add(Box(Col(Txt51(network.Controls.OfType<F.Label>().First().Text,16,pale,true),links),8));}
 object last=null;int width=-1;
 var timer=new F.Timer{Interval=160};
 timer.Tick+=(s,e)=>{if(!Visible||building||IsDisposed)return;root.IsEnabled=!copying;
 if(DateTime.UtcNow>=next64){next64=DateTime.UtcNow.AddSeconds(3);pulse64?.Invoke();}
 var key=shelf.Controls.Count>0?shelf.Controls[0]:null;
 if(last!=key||width!=(int)sc.ActualWidth){last=key;width=(int)sc.ActualWidth;draw();}};
 FormClosed+=(s,e)=>timer.Dispose();draw();timer.Start();
 if(profiles.Count==0)Shell52.OpenGuide57();
 }
 CloneSpec Wizard51(Server43 source,string target){
 bool fresh=source==null;CloneSpec result=null;int step=0;
 var win=new Step52{Title=fresh?"Crear servidor":"Duplicar servidor",Width=940,Height=625,MinWidth=680,MinHeight=470,Background=Ink("#24252A")};
 Theme(win);
 var shell=new DockPanel{Margin=new Thickness(16)};win.Content=shell;
 var steps=new UniformGrid{Columns=4};var title=Col(Txt51(win.Title+"   /   ARK Survival Ascended",21,pale,true),steps);DockPanel.SetDock(title,System.Windows.Controls.Dock.Top);shell.Children.Add(title);
 var map=new TextBox{Text=fresh||MapName(source)=="Ragnarok_WP"?"TheIsland_WP":"Ragnarok_WP",Height=34,Margin=new Thickness(5)};
 var gallery=new UniformGrid{Columns=4};for(int i=0;i<Server43.Maps.Length;i++){int k=i;var b=Box(Photo(i,Titles[i],"",()=>map.Text=Server43.Maps[k]),2);gallery.Children.Add(b);
 void highlight()=>b.BorderBrush=Ink(Server43.Same(map.Text,Server43.Maps[k])?cyan:"#41434A");highlight();map.TextChanged+=(o,e)=>highlight();}
 var name=new TextBox{Text="Servidor "+(profiles.Count+1),Height=36,MaxLength=44,Margin=new Thickness(5)};
 var mods=new CheckBox{Content="Copiar mods, orden y pausas",IsChecked=!fresh,Margin=new Thickness(6,12,6,12)};
 var config=new CheckBox{Content="Copiar ambos INI y restricciones de acceso",IsChecked=!fresh,Margin=mods.Margin};
 var group612=Cluster61.Load();
 var suggested=Ports612.Suggest(profiles.Where(x=>!x.Legacy).Select(x=>Ports612.Read(x,group612)));
 var udp=new TextBox{Text=suggested.Udp.ToString(),Width=100,Margin=name.Margin};
 var tcp=new TextBox{Text=suggested.Rcon.ToString(),Width=100,Margin=name.Margin};
 var local612=Txt51("");
 void preview612(){local612.Text="Este PC    127.0.0.1:"+udp.Text+"     ·     LAN    "+(int.TryParse(udp.Text,out int u)?Net50.Lan(u).FirstOrDefault()??"Sin IPv4 privada":"—");}
 udp.TextChanged+=(s,e)=>preview612();preview612();
 var addr=new TextBox{Text=fresh?"":Net50.Address(source),Height=36,Margin=name.Margin};
 var use=new CheckBox{Content="Iniciar Playit con ASA",IsChecked=addr.Text!="",Margin=mods.Margin};
 addr.IsEnabled=use.IsChecked==true;use.Click+=(o,e)=>addr.IsEnabled=use.IsChecked==true;
 var summary=Txt51("",15);summary.TextWrapping=TextWrapping.Wrap;
 var panes=new[]{Col(Txt51("Selecciona el mapa",17,pale,true),gallery,Txt51("Identificador del mapa o mapa personalizado",13,muted),map),
 Col(Txt51("Nombre del servidor",17,pale,true),name,Txt51("Carpeta independiente",13,muted),Txt51(target,14,cyan),fresh?Txt51("Instala ASA desde Resumen cuando termines."):Col(mods,config,Txt51("Se crea una nueva clave de administrador. Los mundos y copias se quedan en el origen."))),
 Col(Txt51("Local y Playit.gg",18,pale,true),Row(Txt51("Juego UDP"),udp,Txt51("RCON local TCP"),tcp),local612,use,Txt51("Dominio o IP de Playit con puerto",13,muted),addr,Txt51("Dirige el túnel al UDP elegido. RCON se activa automáticamente. No publiques su puerto.")),Col(Txt51("Revisar instalación",18,pale,true),summary)};
 var bottom=new DockPanel();DockPanel.SetDock(bottom,System.Windows.Controls.Dock.Bottom);shell.Children.Add(bottom);
 var tip57=Txt51("",12,cyan);tip57.TextWrapping=TextWrapping.Wrap;
 DockPanel.SetDock(tip57,System.Windows.Controls.Dock.Top);shell.Children.Add(tip57);
 var view=Ui51.Scroll(null);shell.Children.Add(view);
 var boxes=panes.Select(x=>Box(x)).ToArray(); Button back=null,next=null; back=Act("",()=>{if(step==0)win.Close();else{step--;show();}});
 next=Act("",()=>{
 if(!Regex.IsMatch(map.Text.Trim(),@"\A[A-Za-z0-9_]{1,80}\z"))throw new Exception("Revisa el identificador de mapa.");
 if(step==0){step++;show();return;}
 var dst=new Server43(name.Text,target);Server43.Unique(dst,profiles);
 if(step>=2)Rcon614.Unique(dst,Ports612.Parse(udp.Text,tcp.Text).Rcon,profiles,group612);string a=step>=2&&use.IsChecked==true?Net50.Public(addr.Text.Trim()):"";
 if(step<3){step++;show();return;}
 if(!fresh&&config.IsChecked!=true&&!Confirm("Sin ajustes se creará sin contraseña ni lista exclusiva. ¿Continuar?"))return;
 result=new CloneSpec{ports=Ports612.Parse(udp.Text,tcp.Text),destination=dst,map=map.Text.Trim(),mods=mods.IsChecked==true,settings=config.IsChecked==true,address=a};win.DialogResult=true;},true);
 bottom.Children.Add(back);next.HorizontalAlignment=HorizontalAlignment.Right;bottom.Children.Add(next);
 void show(){tip57.Text=new[]{"Elige una imagen o escribe un identificador de mapa. Podrás revisar la elección antes de crear el perfil.",
 "El nombre identifica el perfil en el panel. El nombre que verán los jugadores se configura después en Servidor.",
 "Para jugar en casa puedes dejar Playit desactivado. Si ya tienes un túnel de juego, introduce su dirección pública y puerto.",
 "Confirma la ruta y el mapa. La creación no inicia el servidor ni borra una partida existente."}[step];steps.Children.Clear();int j=0;foreach(string label in new[]{"Mapa","Perfil y ajustes","Local y Playit","Confirmación"}){steps.Children.Add(Box(Txt51("0"+(j+1)+"    "+label,13,j==step?cyan:muted,true),9,j==step?"#253D4D":"#2B2C32"));j++;}
 back.Content=step==0?"Cancelar":"Atrás";next.Content=step==3?win.Title:"Siguiente   →";view.Content=boxes[step];view.ScrollToTop();
 summary.Text=name.Text+"    /    "+Nice(map.Text.Trim())+"\n\n"+target+"\n\nCopiar mods    "+(mods.IsChecked==true?"Sí":"No")+"    ·    Copiar ajustes    "+(config.IsChecked==true?"Sí":"No")+"\n\n127.0.0.1:"+udp.Text+"   ·   RCON "+tcp.Text+"    /    "+(use.IsChecked==true?addr.Text:"Sin inicio automático de Playit")+"\n\nEl servidor quedará detenido. Revisa la contraseña y los permisos antes de iniciar.";}
 show();win.ShowDialog();return result;}
}
