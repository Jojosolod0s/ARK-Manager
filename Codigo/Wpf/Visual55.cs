using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using System.Runtime.InteropServices;
using static Ui51;
using F=Model52;
static class Look55{
 static string Path55=>Path.Combine(Storage532.Base,"Panel41","Visual55.txt");
 static string[][] opts={new[]{"Grafito","Oscuro","AMOLED","Bosque","Ciruela"},new[]{"Suaves","Rápidas","Desactivadas"},new[]{"100 %","90 %","110 %","125 %"},new[]{"Completo","Compacto"},new[]{"Cómoda","Compacta"},new[]{"Opaco","Mica","Acrílico"},new[]{"Grafito","Negro","Azul noche"}};
 static int[] picks=new int[7];
 internal static string accent=cyan;
 internal static bool compact;
 internal static bool dense=>picks[4]==1;
 internal static double speed=>!SystemParameters.ClientAreaAnimation||picks[1]==2?0:picks[1]==1?.55:1;
 internal static double zoom=>new[]{1,.9,1.1,1.25}[picks[2]];
 internal static string terminal=>new[]{"#171A20","#000000","#091525"}[picks[6]];
 internal static string Map(string s){
 if(s=="@terminal")return picks[6]==0?Palette552.Map(terminal,picks[0],accent):terminal;
 return Palette552.Map(s,picks[0],accent);}
 internal static bool Valid(string s)=>System.Text.RegularExpressions.Regex.IsMatch(s??"","^#[a-fA-F0-9]{6}$");
 internal static void Load(){
 try{var data=File.ReadAllLines(Path55);if(Valid(data[0]))accent=data[0];
 for(int i=0;i<picks.Length;i++)if(int.TryParse(data[i+1],out int n)&&n>=0&&n<opts[i].Length)picks[i]=n;}catch{}
 compact=picks[3]==1;}
 [DllImport("dwmapi.dll")]static extern int DwmSetWindowAttribute(IntPtr h,int attr,ref int value,int size);
 internal static event Action Changed;
 internal static void Register(Action apply,Model52.Form form){Changed+=apply;form.FormClosed+=(s,e)=>Changed-=apply;}
 internal static void Register(Action apply){Changed+=apply;}
 internal static void Backdrop(Window w,Panel frame){
 if(!OperatingSystem.IsWindowsVersionAtLeast(10,0,22621))return;
 void Apply(){
 var h=new System.Windows.Interop.WindowInteropHelper(w).Handle;if(h==IntPtr.Zero)return;
 int mode=w.WindowState==WindowState.Maximized?1:picks[5]+1;
 if(DwmSetWindowAttribute(h,38,ref mode,4)!=0)return;
 bool glass=mode>1;
 w.Background=frame.Background=glass?Brushes.Transparent:Ink("#24252A");
 System.Windows.Interop.HwndSource.FromHwnd(h).CompositionTarget.BackgroundColor=glass?Colors.Transparent:((SolidColorBrush)Ink("#24252A")).Color;
 if(frame.Children[0] is Panel b)b.Background=glass?new SolidColorBrush(Color.FromArgb(165,24,27,33)):Ink("#202125");}
 w.SourceInitialized+=(o,e)=>Apply();w.StateChanged+=(o,e)=>{if(w.WindowState!=WindowState.Minimized)Apply();};Changed+=Apply;}
 internal static void Settings(){
 var names=new[]{"Tema","Animaciones","Escala solicitada","Menú lateral","Densidad del menú","Fondo de la barra · Windows 11","Fondo de consola"};
 var form=Col(Txt51("Apariencia y cierre",21,pale,true),Txt51("Los cambios se aplican al guardar.",12,muted));
 var selects=opts.Select((x,i)=>new ComboBox{ItemsSource=x,SelectedIndex=picks[i],Width=195,Height=33,Margin=new Thickness(4)}).ToArray();
 for(int i=0;i<opts.Length;i++){var t=Txt51(names[i]);t.Width=225;form.Children.Add(Row(t,selects[i]));}
 var closeMode=new ComboBox{ItemsSource=new[]{"Preguntar siempre","Cerrar completamente","Minimizar en la bandeja"},SelectedIndex=ClosePolicy603.Current,Width=232,Height=33,Margin=new Thickness(4)};var closeLabel=Txt51("Al pulsar la X");closeLabel.Width=188;form.Children.Add(Row(closeLabel,closeMode));
 var color=new TextBox{Text=accent.Substring(1),Width=91,Height=32,ToolTip="Pega el código con o sin #"};
 bool fixing=false;
 color.TextChanged+=(o,e)=>{
 if(fixing)return;
 var clean=Palette552.Digits(color.Text);
 if(clean==color.Text)return;
 int caret=Palette552.Digits(color.Text.Substring(0,Math.Min(color.CaretIndex,color.Text.Length))).Length;
 fixing=true;try{color.Text=clean;color.CaretIndex=Math.Min(clean.Length,caret);}finally{fixing=false;}};
 DataObject.AddPastingHandler(color,(o,e)=>{
 if(!e.DataObject.GetDataPresent(DataFormats.UnicodeText))return;
 var clean=Palette552.Digits(e.DataObject.GetData(DataFormats.UnicodeText) as string);
 if(clean.Length!=6)return;
 e.CancelCommand();color.Text=clean;color.CaretIndex=clean.Length;});
 color.GotKeyboardFocus+=(o,e)=>color.SelectAll();
 var sw=Row(Txt51("Acento"),Txt51("#",16,pale,true),color);
 foreach(var c in new[]{cyan,"#80A5FF","#51E5B6","#BC99FF"}){var b=Act("●",()=>color.Text=c.Substring(1));b.Foreground=new SolidColorBrush((Color)ColorConverter.ConvertFromString(c));b.ToolTip=c;sw.Children.Add(b);}
 form.Children.Add(sw);form.Children.Add(Txt51("La escala se adapta al espacio disponible.",12,muted));
 var previewLabel=Txt51("Vista previa   /   ASA",13,pale,true);
 var previewAction=Box(Txt51("Acción principal",12,pale,true),3);var mini=Box(Row(previewLabel,previewAction),5);
 void Preview(){
   if(selects[0].SelectedIndex<0)return;
   var tone=Valid("#"+color.Text)?"#"+color.Text:accent;
   Brush Sample(string key)=>new SolidColorBrush((Color)ColorConverter.ConvertFromString(Palette552.Map(key,selects[0].SelectedIndex,tone)));
   mini.Background=Sample("#24252A");mini.BorderBrush=Sample("#36657B");previewLabel.Foreground=Sample(cyan);
   previewAction.Background=Sample("@action");((TextBlock)previewAction.Child).Foreground=Sample("@contrast");
 }
 color.TextChanged+=(o,e)=>Preview();selects[0].SelectionChanged+=(o,e)=>Preview();
 var reset=Act("Restaurar tema",()=>{color.Text="42C6FF";selects[0].SelectedIndex=0;});
 form.Children.Add(Row(mini,reset));form.Children.Add(Act("Discord Rich Presence",Presence645.Settings));Preview();
 var share=new CheckBox{Content="Permitir la misma clave de administrador en varios mapas",IsChecked=Rcon613.AllowShared,Margin=new Thickness(6)};
 form.Children.Add(share);var help615=Txt51("Conserva claves repetidas al iniciar. Para cambiarlas usa ServerAdminPassword en el editor INI. RCON mantiene puertos distintos.",12,muted);help615.TextWrapping=TextWrapping.Wrap;form.Children.Add(help615);
 bool saved=false,end=false;form.Children.Add(Row(Act("Cancelar",()=>end=true),Act("Guardar ajustes",()=>{
 string normalized=Palette552.Hex(color.Text);
 var next=selects.Select(x=>x.SelectedIndex).ToArray();
 if(next.Any(n=>n<0))throw new Exception("Elige un valor para cada opción.");
 VisualStore551.Save(Path55,normalized,next);ClosePolicy603.Save(closeMode.SelectedIndex);Rcon613.Sharing(share.IsChecked==true);
 accent=normalized;picks=next;compact=picks[3]==1;saved=true;end=true;},true)));
 form.Width=470;var scroll615=Scroll(form);scroll615.MaxHeight=Math.Min(650,SystemParameters.WorkArea.Height-140);Shell52.Overlay(scroll615,()=>end,()=>end=true);
 if(saved){Ui51.Recolor551();Changed?.Invoke();Shell52.Notify55("Ajustes guardados y aplicados");}}
 internal static void Enter(UIElement v){
 if(speed==0)return;
 v.BeginAnimation(UIElement.OpacityProperty,new DoubleAnimation(.48,1,TimeSpan.FromMilliseconds(160*speed)){FillBehavior=FillBehavior.Stop});}
 internal static void Bind(Window w){
 EventManager.RegisterClassHandler(typeof(Button),UIElement.PreviewMouseLeftButtonDownEvent,new System.Windows.Input.MouseButtonEventHandler((s,e)=>{var button=(Button)s;if(button.Content is not StackPanel)Enter(button);}));

 }
}
static partial class Shell52{
 static readonly List<string> notes55=new();
 static StackPanel toast55;
 static Button bell55;
 internal static void Notify55(string text){
 if(win==null||toast55==null||string.IsNullOrWhiteSpace(text))return;
 if(!win.Dispatcher.CheckAccess()){win.Dispatcher.BeginInvoke(new Action(()=>Notify55(text)));return;}
 string msg=Manager.Sanitize(text).Split('\n')[0];if(msg.Length>165)msg=msg.Substring(0,162)+"…";
 notes55.Insert(0,DateTime.Now.ToString("dd/MM HH:mm:ss")+"    "+Session602.Safe(msg));if(notes55.Count>80)notes55.RemoveAt(80);Persist602();
 bell55.Content="\uEA8F";
 var color=msg.Contains("error",StringComparison.OrdinalIgnoreCase)?"#FF8798":msg.Contains("Listo")?"#56E6AE":cyan;
 var line=Txt51(msg,12,pale,true);line.TextWrapping=TextWrapping.Wrap;line.MaxHeight=58;
 var bar=new Border{Height=2,Background=Ink(color),HorizontalAlignment=HorizontalAlignment.Left,Width=300};
 var alert=Box(Col(line,bar),10,"#F4212630");alert.Width=324;alert.BorderBrush=Ink(color);
 if(toast55.Children.Count>=3)toast55.Children.RemoveAt(0);toast55.Children.Add(alert);Look55.Enter(alert);
 if(Look55.speed>0)bar.BeginAnimation(FrameworkElement.WidthProperty,new DoubleAnimation(300,0,TimeSpan.FromSeconds(4)));
 var timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(4)};timer.Tick+=(o,e)=>{timer.Stop();toast55.Children.Remove(alert);};timer.Start();}
 static void History55(){
 bell55.Content="\uEA8F";
 bool end=false;var list=Col();foreach(var s in notes55.DefaultIfEmpty("Sin avisos guardados")){var t=Txt51(s);t.TextWrapping=TextWrapping.Wrap;list.Children.Add(Box(t,6));}
 var sc=Scroll(list);sc.MaxHeight=415;sc.Width=560;
 Overlay(Col(Txt51("Notificaciones",20,pale,true),sc,Row(Act("Limpiar",()=>{notes55.Clear();Persist602();try{File.Delete(Session602.FileFor("Avisos")+".prev");}catch{}end=true;}),Act("Cerrar",()=>end=true,true))),()=>end,()=>end=true);}
}
partial class Manager{
 internal string Links55=>(online.Text=="—"?"RCON —":"RCON ✓")+(tunnel.Text.Contains("detectado.")?"   Playit ✓":"   Playit —");
 string phase55="Iniciando";
 internal static string Phase55(string log){
 if(log.Contains("Full Startup:",StringComparison.OrdinalIgnoreCase))return "Esperando anuncio de ASA";
 if(log.Contains("Loading Map",StringComparison.OrdinalIgnoreCase)||log.Contains("Primal Game Data",StringComparison.OrdinalIgnoreCase))return "Cargando el mundo";
 if(log.Contains("LoadGameMods",StringComparison.OrdinalIgnoreCase))return "Cargando mods";
 return "Iniciando";}
 internal bool Report55(F.Control c)=>c==report4;
 internal bool People55(F.Control c)=>c==people;
 internal static string Hint55(string input){
 if(string.IsNullOrWhiteSpace(input))return "";
 var row=library.Select(x=>x.Split('|')).FirstOrDefault(x=>x.Length>5&&x[5]=="R"&&x[2].StartsWith(input,StringComparison.OrdinalIgnoreCase));
 return row==null?"":row[2]+"   ·   "+row[3];}
 internal static string Copy55(string path){
 try{var f=new FileInfo(path);return "◷    "+f.LastWriteTime.ToString("dd/MM/yyyy   HH:mm")+"       "+(f.Length/1048576d).ToString("0.0")+" MB       "+f.Name;}catch{return Path.GetFileName(path);}}
 internal void Caption55(F.Label l,TextBlock t){
 if(Current52!=0)return;
 if(l==cpu||l==fps){if(double.TryParse(l.Text.Split(' ')[0],out var n)){
 bool low=l==fps;t.Foreground=Ink((low?n<15:n>=90)?"#FF8292":(low?n<25:n>=70)?"#FFD176":"#6CE8BD");}}
 else if(l==alerts&&pid!=0)t.Text=(mapReady?"●   Listo para jugar":"◌   "+phase55)+"      "+l.Text;
 else t.Text=l.Text switch{"CPU"=>"◈   CPU","RAM"=>"▤   RAM","JUGADORES"=>"♙   JUGADORES","ACTIVIDAD"=>"◷   ACTIVIDAD","FPS SERVIDOR"=>"↗   FPS SERVIDOR",_=>l.Text};}
}
partial class Servers43{
 internal static Brush Banner55(Server43 p){
 var b=Photo(Index50(MapName(p)),"","",()=>{}).Background.Clone();b.Opacity=.54;return b;}
 static async void Detail55(Server43 p,TextBlock line){
 try{var s=await System.Threading.Tasks.Task.Run(()=>{
 var f=new FileInfo(Path.Combine(p.Game,"ShooterGame","Saved","Logs","ShooterGame.log"));
 return (f.Exists?"Log "+f.LastWriteTime.ToString("dd/MM HH:mm"):"Sin registro")+"   ·   "+Storage532.Last55(p);});
 line.Text=s;}catch{}}
 static async void Disk55(Server43 p){
 try{long bytes=await System.Threading.Tasks.Task.Run(()=>Directory.EnumerateFiles(p.Game,"*",new EnumerationOptions{RecurseSubdirectories=true,AttributesToSkip=FileAttributes.ReparsePoint,IgnoreInaccessible=true}).Sum(x=>new FileInfo(x).Length));
 Shell52.Notify55(p.Name+"   ·   "+(bytes/1073741824d).ToString("0.00")+" GiB en ASA");}catch{Shell52.Notify55("No se pudo calcular el tamaño de ASA");}}
}
