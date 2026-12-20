using System;
using System.Linq;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Windows.Media;
using static Ui51;
using F=Model52;
static partial class Shell52{
 static bool closing56;
 static void Exit56(){
   if(Home58?.BusyExit62()==true)return;
   if(Stop615.Any){Notify55("Espera a que termine el apagado de los mapas.");return;}
   if(exits.Count>0){exits.Peek()();return;}
   if(ending||closing56||switchFrom551!=null)return;
   if(stack.Count==0)return;
   var current=stack.Last();
   if(current.model.Owner==null){current.model.Close();return;}
   closing56=true;
   switchFrom551=current.model;
   try{current.model.Close();}
   finally{if(!current.model.IsDisposed){switchFrom551=null;closing56=false;}}
   if(!Rules56.More(current.model.IsDisposed,stack.Count))return;
   current.view.IsHitTestVisible=false;
   win.Dispatcher.BeginInvoke(DispatcherPriority.Normal,new Action(()=>{
     host.Children.Remove(current.view);
     switchFrom551=null;closing56=false;
     if(stack.Count==0||ending)return;
     stack.Last().view.Visibility=Visibility.Visible;
     Exit56();
   }));
 }
 static void Welcome56(){
   var content=Col(Txt51("ARK Manager",24,pale,true),Txt51("Preparando servidores locales y Playit.gg",13,muted),
     new ProgressBar{Height=4,IsIndeterminate=true,Margin=new Thickness(6,16,6,6)});
   var splash=Box(content,22);splash.Width=375;splash.VerticalAlignment=VerticalAlignment.Center;
   host.Children.Add(splash);
   win.Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle,new Action(()=>{
     host.Children.Remove(splash);var home602=new Servers43();home602.Show();Update60.Startup();Boot602(home602);
   }));
 }
 static void Shortcuts56(Manager m,StackPanel dest){
   var path=Path.Combine(m.Folder56,"Accesos56.txt");
   int[] pins;try{pins=Rules56.Pins(Core.Read(path));}catch{pins=Rules56.Pins("");}
   void Draw(){
     dest.Children.Clear();
     foreach(var j in pins){
       var b=Act(sections[j],()=>m.Go52(j));b.Padding=new Thickness(8,2,8,2);b.MinHeight=28;b.FontSize=12;b.ToolTip="Abrir "+sections[j];dest.Children.Add(b);
     }
     var edit=Act("\uE734",()=>{
       bool end=false;var panel=Col(Txt51("Accesos del resumen",18,pale,true),Txt51("Elige hasta tres secciones para este servidor.",12,muted));
       var boxes=pins.Concat(Enumerable.Repeat(-1,3)).Take(3).Select(i=>new ComboBox{ItemsSource=new[]{"Sin acceso"}.Concat(sections).ToArray(),SelectedIndex=i+1,Height=34,Margin=new Thickness(5)}).ToArray();
       foreach(var box in boxes)panel.Children.Add(box);
       panel.Children.Add(Row(Act("Cancelar",()=>end=true),Act("Guardar",()=>{
         var next=boxes.Select(x=>x.SelectedIndex-1).Where(x=>x>=0).Distinct().ToArray();
         if(next.Length==0)throw new Exception("Elige al menos un acceso.");
         Core.Write(path,string.Join(",",next));pins=next;end=true;
       },true)));
       panel.Width=380;Overlay(panel,()=>end,()=>end=true);Draw();
     });
     edit.FontFamily=new FontFamily("Segoe MDL2 Assets");edit.ToolTip="Personalizar accesos";edit.MinHeight=28;edit.Padding=new Thickness(6,2,6,2);dest.Children.Add(edit);
   }
   Draw();
 }
 static void Bar56(DockPanel pane,Manager m){
   var header=new DockPanel{Height=41,Background=Ink("#202125"),Margin=new Thickness(6,1,8,1)};
   DockPanel.SetDock(header,Dock.Top);pane.Children.Add(header);
   var shortcuts=Row();Shortcuts56(m,shortcuts);
   var opts59=Act("Protección de copias",m.Options59);
   var basics=Act("Ajustes rápidos",m.Simple56);basics.ToolTip="Modo básico y avanzado de multiplicadores";
   var save=Act("Guardar cambios",m.Save56,true);
   var name=Txt51("",13,pale,true);
   foreach(var v in new FrameworkElement[]{opts59,basics,save,shortcuts}){DockPanel.SetDock(v,Dock.Right);header.Children.Add(v);}
   var meter=new ProgressBar{Minimum=0,Maximum=4,Height=4,Margin=new Thickness(6,0,10,3),Foreground=Ink(cyan),Background=Ink("#303745"),ToolTip="Inicio · Carga del mapa · Anuncio · Listo"};
   var caption=new DockPanel();DockPanel.SetDock(meter,Dock.Bottom);caption.Children.Add(meter);caption.Children.Add(name);header.Children.Add(caption);
   void Update(){
     var page=m.Current52;opts59.Visibility=page==6?Visibility.Visible:Visibility.Collapsed;opts59.IsEnabled=!m.Busy54;
     shortcuts.Visibility=page==0?Visibility.Visible:Visibility.Collapsed;
     save.Visibility=m.Dirty56?Visibility.Visible:Visibility.Collapsed;
     save.IsEnabled=basics.IsEnabled=shortcuts.IsEnabled=!m.Busy54;
     name.Text=m.Name52+"    /    "+(page>=0&&page<sections.Length?sections[page]:"Servidor")+(m.Dirty56?"   •   Sin guardar":"");
     bool starting=m.Step56>0&&m.Step56<4;
     meter.IsIndeterminate=m.Busy54&&!starting;
     meter.Visibility=starting||m.Busy54?Visibility.Visible:Visibility.Collapsed;
     meter.Value=m.Step56;if(meter.IsVisible){name.Text=(starting?m.Loading56:"Operación en curso")+(m.Dirty56?"   •   Sin guardar":"");name.ToolTip=name.Text;}else name.ToolTip=null;
     if(m.downloading58){meter.Maximum=1000;meter.IsIndeterminate=m.SteamRatio572<0;meter.Value=Math.Max(0,m.SteamRatio572);name.Text=m.SteamStatus572.Length>0?m.SteamStatus572:m.message58;name.ToolTip=name.Text+"   "+m.speed58;}else meter.Maximum=4;
     name.Foreground=Ink(m.Dirty56?"#FFD176":muted);
   }
   var t=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(350)};
   t.Tick+=(s,e)=>{if(header.IsVisible)Update();};m.FormClosed+=(s,e)=>t.Stop();m.PageChanged553+=Update;Update();t.Start();
 }
}
partial class Manager{
 internal string Folder56=>local41;
 internal bool Dirty56=>signature!=null&&(editGoal||signature!=Signature());
 internal void Save56(){if(!busy)SaveSettings();}
 internal void Simple56(){
   if(busy)return;
   bool done=false,advanced=false,apply=false;
   var ids=new[]{0,1,2,5,6,7,8,9};
   var descriptions=new[]{"Experiencia obtenida","Recursos por golpe","Velocidad de domesticación","Minutos entre guardados","Velocidad de eclosión o gestación","Velocidad hasta la edad adulta","Menor valor permite criar antes","Menor valor adelanta el cuidado"};
   var table=Col(Txt51("Multiplicadores   /   Básico",20,pale,true),Txt51("Aplica los valores al panel. Guarda los cambios cuando termines.",12,muted));
   var fields=ids.Select(i=>new TextBox{Text=rates[keys[i]].Text,Width=105,Height=32,Margin=new Thickness(5),ToolTip=keys[i]}).ToArray();
   for(int j=0;j<ids.Length;j++){
     int k=j;var i=ids[j];var title=Col(Txt51(titles[i],13,pale,true),Txt51(descriptions[j],11,muted));title.Width=302;
     var reset=Act("↺",()=>fields[k].Text=defaults[i]);reset.ToolTip="Restaurar valor base · "+defaults[i];
     table.Children.Add(Row(title,fields[j],reset));
   }
   var error=Txt51("",12,"#FF999B");table.Children.Add(error);
   void Confirm(bool more){
     for(int j=0;j<ids.Length;j++)if(!Rules56.Rate(fields[j].Text)){error.Text="Revisa "+titles[ids[j]]+". Usa un valor positivo.";fields[j].Focus();return;}
     apply=true;advanced=more;done=true;
   }
   table.Children.Add(Row(Act("Cancelar",()=>done=true),Act("Aplicar y ver avanzados",()=>Confirm(true)),Act("Aplicar al panel",()=>Confirm(false),true)));
   table.Width=520;Shell52.Overlay(table,()=>done,()=>done=true);
   if(!apply)return;
   for(int j=0;j<ids.Length;j++)rates[keys[ids[j]]].Text=fields[j].Text.Trim();
   if(advanced)ShowPage(2);else Refresh551?.Invoke();
 }
}
partial class Manager{
 int measured56;
 DateTime first56;
 double usual56;
 string times56;
 internal int Step56=>Rules56.Stage(phase55,pid!=0,mapReady);
 internal string Loading56{
   get{
     if(pid==0||mapReady)return "";
     var elapsed=(int)Math.Max(0,(DateTime.UtcNow-first56).TotalSeconds);
     int left=(int)usual56-elapsed;
     return phase55+"  ·  "+elapsed+" s"+(left>0?"  ·  ≈ "+left+" s restantes":"");
   }}
 internal void Measure56(System.Diagnostics.Process proc){
   try{
     var started=proc.StartTime.ToUniversalTime();
     if(pid!=proc.Id||first56!=started){
       first56=started;usual56=0;measured56=0;
       var key=System.Text.RegularExpressions.Regex.Replace(Meta("Map"),@"[^A-Za-z0-9_-]","_");
       times56=Path.Combine(local41,"Arranque-"+key+".txt");
       if((DateTime.UtcNow-started).TotalSeconds>12||mapReady)measured56=proc.Id;
       usual56=Rules56.Estimate(Ini.Rows(Core.Read(times56)));
     }
     if(!mapReady||measured56==proc.Id)return;
     measured56=proc.Id;
     var seconds=(int)Math.Round((DateTime.UtcNow-started).TotalSeconds);
     if(seconds<1||seconds>7200)return;
     var values=Ini.Rows(Core.Read(times56)).Where(x=>int.TryParse(x,out _)).TakeLast(4).Append(seconds.ToString());
     Core.Write(times56,string.Join(Environment.NewLine,values));
   }catch(IOException){}catch(UnauthorizedAccessException){}
 }
}
