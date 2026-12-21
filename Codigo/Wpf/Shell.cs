using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using F=Model52;
using static Ui51;
class Step52:ContentControl{
 public string Title;bool done;public bool DialogResult{set=>Close();}
 public void Close()=>done=true;
 public void ShowDialog(){Width=double.NaN;Height=double.NaN;Shell52.Overlay(this,()=>done,Close);}
}
partial class Manager{internal bool Hide52=>hide41;}
static partial class Shell52{
 internal static Window win;static Grid host=new();
 static readonly List<(F.Form model,Grid view)> stack=new();
 static readonly Stack<Action> exits=new();
 static bool ending;
 internal static void Start(){
 if(!Data595.Prepare60())return;Data595.Init();Look55.Load();var app=new Application();app.DispatcherUnhandledException+=(o,e)=>Data595.Log(e.Exception);
 win=new Window{Title="ARK Manager 6.4.4    /    Survival Ascended",Width=Math.Min(1320,SystemParameters.WorkArea.Width),Height=Math.Min(840,SystemParameters.WorkArea.Height),MinWidth=820,MinHeight=540,WindowStartupLocation=WindowStartupLocation.CenterScreen,Background=Ink("#24252A"),Content=host};
 Chrome();
 win.Closing+=(s,e)=>{if(ending)return;e.Cancel=true;win.Dispatcher.BeginInvoke(new Action(Request603));};
 win.StateChanged+=(s,e)=>{if(win.WindowState==WindowState.Minimized&&tray58.Visible&&stack.Any(p=>p.model is Manager m&&m.Hide52))win.Hide();};
 
 win.Loaded+=(s,e)=>{Init58();Welcome56();};app.Run(win);Update60.Launch();}
 static bool InOverview=>overview!=null&&stack.Count==2&&stack.Last().model is Manager;
 internal static void Fit(){if(stack.Count==0)return;var f=InOverview?overview:stack.Last().model;
 if(f is not Servers43&&stack.Last().view.IsVisible&&stack.Last().view.Children[0] is DockPanel pane632&&pane632.Children[pane632.Children.Count-1] is Grid inner632&&inner632.ActualWidth>10&&inner632.ActualHeight>10){
  if(f is Manager||f is Editor||f.ClientSize.Width>=900)f.ClientSize=WorkArea631.Client(inner632.ActualWidth,inner632.ActualHeight,f is Manager);
  return;
 }
 int offset=f is Manager?(Look55.compact?-114:19):f.Owner is Manager?(Look55.compact?70:203):0;
 if(f is Servers43||f is Manager||f is Editor||f.ClientSize.Width>=900)
 f.ClientSize=new System.Drawing.Size(Math.Max(f is Manager?954:970,(int)host.ActualWidth-offset-3),Math.Max(f is Manager?640:680,(int)host.ActualHeight-(f is Manager?46:f.Owner==null?3:48)));}
 internal static void Restore(){if(!win.IsVisible)win.Show();if(win.WindowState==WindowState.Minimized)win.WindowState=WindowState.Normal;win.Activate();}
 internal static void Push(F.Form f){
 if(stack.Any(z=>z.model==f))return;
 var frame=new Grid{Background=Ink("#24252A")};var pane=new DockPanel();frame.Children.Add(pane);
 if(f is Manager manager){Navigation(pane,f,manager);Bar56(pane,manager);}
 else if(f.Owner is Manager owner)Navigation(pane,f,owner);
 if(f.Owner!=null){var bar=Row(Act("←   Volver",f.Close),Txt51(f.Text,15,cyan,true));DockPanel.SetDock(bar,Dock.Top);pane.Children.Add(bar);}
 var root=new Grid();pane.Children.Add(root);
 if(stack.Count>0)(InOverview?stack.First():stack.Last()).view.Visibility=Visibility.Collapsed;
 stack.Add((f,frame));host.Children.Add(frame);f.Ready();Fit();
 if(f is Servers43 home)home.Home51(root);else new Surface51(f,root);}
 internal static void Pop(F.Form f){
 if(stack.Any(v=>v.model==f)&&(f is Manager||f is Servers43))overview=null;
 var i=stack.FindIndex(z=>z.model==f);if(i<0)return;if(stack.Count>1&&switchFrom551!=f)host.Children.Remove(stack[i].view);stack.RemoveAt(i);
 if(stack.Count>0){if(switchFrom551==f){if(wait551.TryGetValue(f,out var loop))loop.Continue=false;return;}(InOverview?stack.First():stack.Last()).view.Visibility=Visibility.Visible;Fit();}
 else{ending=true;win.Dispatcher.BeginInvoke(new Action(Close546));}}
 internal static void Wait(Func<bool> done,F.Form owner=null){
 var frame=new DispatcherFrame();var t=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(30)};
 t.Tick+=(s,e)=>{if(done()||ending)frame.Continue=false;};if(owner!=null)wait551[owner]=frame;t.Start();try{Dispatcher.PushFrame(frame);}finally{t.Stop();if(owner!=null)wait551.Remove(owner);}}
 internal static void Overlay(FrameworkElement content,Func<bool> done,Action cancel,bool expandWeb=false){
 var dim=new Grid{Background=Ink("#CC101116")};var box=Box(content);if(expandWeb){box.Margin=new Thickness(12);box.VerticalAlignment=VerticalAlignment.Stretch;}
 else{box.MaxWidth=1010;box.MaxHeight=730;box.VerticalAlignment=VerticalAlignment.Center;}
 dim.Children.Add(box);
 var layer=expandWeb?(Grid)host.Parent:host;
 if(expandWeb)Panel.SetZIndex(dim,100);
 var previous=host.Children.Cast<UIElement>().Last(v=>v.Visibility==Visibility.Visible);previous.IsEnabled=false;layer.Children.Add(dim);if(!expandWeb)Look55.Enter(box);exits.Push(cancel);LockToolbar551();
 try{Wait(done);}finally{exits.Pop();layer.Children.Remove(dim);previous.IsEnabled=true;LockToolbar551();}}
}
