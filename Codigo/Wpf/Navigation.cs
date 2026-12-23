using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using static Ui51;
using F=Model52;

partial class Manager{
 internal event Action PageChanged553;
 internal string Dir531=>profile.Root;
 internal string Name52=>profile.Name;
 internal int Current52=>pages.FindIndex(p=>p.Parent==content);
 internal void Go52(int n){
 if(n<0)SelectServer();
 else if(n<10)ShowPage(n);
 else if(n==10)Open42();
 else if(n==11)OpenEditor();
 else if(n==12)OpenHub(0);
 else OpenEditorTab(4);}
}
static partial class Shell52{
 static readonly string[] sections={"Resumen","Servidor","Multiplicadores","Mods","Jugadores","Consola","Copias","Local y Playit.gg","Dificultad","Diagnóstico","Operaciones","Editor INI","Herramientas","Crianza e impronta"};
 static readonly int[] symbols={0xe80f,0xe713,0xe9e9,0xe74c,0xe716,0xe756,0xe74e,0xe968,0xe9d9,0xe9d2,0xe823,0xe70f,0xe90f,0xeb51};
 static string filter531="";
 internal static ScrollViewer Navigation(DockPanel pane,F.Form model,Manager m){
 var filter=new TextBox{Height=28,Margin=new Thickness(4,0,4,8),ToolTip="Filtrar este menú · Ctrl + K para buscar en todo el panel"};
 var nav=Col(Txt51("ARK Manager",20,pale,true),Txt51("ASA    /    6.4.5",12,cyan,true),Txt51("Filtrar menú    /    Ctrl + K",11,muted),filter);
 var menu=Scroll(nav);menu.Width=203;menu.Background=Ink("#202125");menu.Padding=new Thickness(10,10,9,10);pane.Children.Add(menu);
 var home=model as Servers43;
 filter.TextChanged+=(s,e)=>{if(menu.IsVisible)filter531=filter.Text;};
 menu.IsVisibleChanged+=(s,e)=>{if(menu.IsVisible)filter.Text=filter531;};
 void route(int i){
 if(home!=null){home.Route531(i);return;}
 if(model==m){m.Go52(i);return;}
 Switch551(model,m,i);}
 var fleet=Act("Vista general",()=>Fleet62());nav.Children.Add(fleet);
 var start=Act("▦    Servidores",()=>route(-1));nav.Children.Add(start);
 if(home!=null){start.Foreground=Ink(cyan);start.Background=Ink("#253C4D");start.BorderBrush=Ink("#36657B");}
 nav.Children.Add(Txt51("SERVIDOR",11,muted,true));
 var buttons=new Button[sections.Length];var markers=new Border[sections.Length];
 for(int i=0;i<sections.Length;i++){
 int k=i;if(i==10)nav.Children.Add(Txt51("GESTIÓN",11,muted,true));
 var icon=Txt51(((char)symbols[i]).ToString(),14,cyan);icon.FontFamily=new FontFamily("Segoe MDL2 Assets");
 var b=buttons[i]=Act("",()=>route(k));var mark=markers[i]=new Border{Width=3,Height=17,Margin=new Thickness(0,0,2,0),CornerRadius=new CornerRadius(2),Background=Ink(cyan),Opacity=0};
 b.Content=Row(mark,icon,Txt51(sections[i],12));b.HorizontalContentAlignment=HorizontalAlignment.Left;b.MinHeight=27;b.Margin=new Thickness(2,1,2,1);b.Padding=new Thickness(2,0,2,0);
 nav.Children.Add(b);filter.TextChanged+=(o,e)=>b.Visibility=sections[k].Contains(filter.Text,StringComparison.OrdinalIgnoreCase)?Visibility.Visible:Visibility.Collapsed;}
 nav.Children.Add(Act("Abrir carpeta",()=>{if(home!=null)home.Route531(-2);else Server43.Explore(m.Dir531);}));
 var toggle=Act("☰",()=>{});toggle.MinHeight=26;toggle.Padding=new Thickness(2);toggle.ToolTip="Contraer o expandir menú";nav.Children.Insert(0,toggle);
 void Render(bool animate){
 bool mini=Look55.compact;double width=mini?70:203;double old=menu.ActualWidth;
 menu.Width=width;menu.Padding=new Thickness(mini?5:9,6,6,6);
 foreach(var v in nav.Children.OfType<TextBlock>())v.Visibility=mini?Visibility.Collapsed:Visibility.Visible;
 filter.Visibility=mini?Visibility.Collapsed:Visibility.Visible;
 fleet.Content=mini?"▥":"Vista general";fleet.ToolTip="Acciones, jugadores, consola, recursos, sincronización y Discord";if(mini)filter.Clear();
 var serverGlyph=Txt51("\uE968",14,cyan);serverGlyph.FontFamily=new FontFamily("Segoe MDL2 Assets");
 start.Content=mini?Row(serverGlyph):Row(serverGlyph,Txt51("Servidores",12,pale,true));start.ToolTip="Gestión de servidores";
 var folder=(Button)nav.Children[nav.Children.Count-1];var folderGlyph=Txt51("\uE8B7",14,cyan);folderGlyph.FontFamily=new FontFamily("Segoe MDL2 Assets");
 folder.Content=mini?Row(folderGlyph):Row(folderGlyph,Txt51("Abrir carpeta",12));folder.ToolTip="Abrir carpeta";
 for(int j=0;j<buttons.Length;j++){var b=buttons[j];b.ToolTip=sections[j];b.MinHeight=Look55.dense?25:29;
 ((StackPanel)b.Content).Children[2].Visibility=mini?Visibility.Collapsed:Visibility.Visible;}
 if(animate&&old>0&&Look55.speed>0)menu.BeginAnimation(FrameworkElement.WidthProperty,new System.Windows.Media.Animation.DoubleAnimation(old,width,TimeSpan.FromMilliseconds(150*Look55.speed)){FillBehavior=System.Windows.Media.Animation.FillBehavior.Stop});
 Fit();}
 Look55.Register(()=>Render(false),model);toggle.Click+=(o,e)=>{Look55.compact=!Look55.compact;Render(true);};
 menu.IsVisibleChanged+=(o,e)=>{if(menu.IsVisible)Render(false);};Render(false);
 filter.ToolTip="Filtra las secciones. Enter abre la primera coincidencia y Esc limpia la búsqueda.";
 filter.PreviewKeyDown+=(s,e)=>{
 if(e.Key==System.Windows.Input.Key.Escape){filter.Clear();e.Handled=true;}
 else if(e.Key==System.Windows.Input.Key.Enter&&!string.IsNullOrWhiteSpace(filter.Text)){
 e.Handled=true;var hit=buttons.FirstOrDefault(b=>b.Visibility==Visibility.Visible);
 if(hit==null||!hit.IsEnabled)return;
 filter.Clear();hit.Focus();hit.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}};
 filter.Text=filter531;
 var timer=new F.Timer{Interval=220};int last=-2;
 void update(){int index=home!=null?-1:model==m?m.Current52:model is Editor ed?(ed.Breed51==ed.CurrentPage53?13:11):model.Text.Contains("Operaciones")?10:12;
 if(last==index)return;
 int old=last;last=index;
 for(int i=0;i<buttons.Length;i++){
 var b=buttons[i];var marker=markers[i];bool selected=i==index;
 var target=(SolidColorBrush)Ink(selected?"#253C4D":"#202125");
 var prior=b.Background as SolidColorBrush;
 b.BorderBrush=Ink(selected?"#36657B":"#202125");b.IsEnabled=model==m||!selected;
 marker.BeginAnimation(UIElement.OpacityProperty,null);marker.Opacity=selected?1:0;
 if(old>=0&&menu.IsVisible&&Look55.speed>0&&(selected||i==old)&&prior!=null){
 var duration=TimeSpan.FromMilliseconds(150*Look55.speed);
 var transient=new SolidColorBrush(prior.Color);b.Background=transient;
 var fade=new System.Windows.Media.Animation.ColorAnimation(prior.Color,target.Color,duration);
 fade.Completed+=(s,e)=>{if(ReferenceEquals(b.Background,transient))b.Background=target;};
 transient.BeginAnimation(SolidColorBrush.ColorProperty,fade);
 marker.BeginAnimation(UIElement.OpacityProperty,new System.Windows.Media.Animation.DoubleAnimation(selected?0:1,selected?1:0,duration){FillBehavior=System.Windows.Media.Animation.FillBehavior.Stop});
 }else b.Background=target;
 }}
 if(model==m&&m!=null){m.PageChanged553+=update;model.FormClosed+=(o,e)=>m.PageChanged553-=update;}
 update();timer.Tick+=(o,e)=>update();timer.Start();model.FormClosed+=(o,e)=>timer.Dispose();return menu;}
}
