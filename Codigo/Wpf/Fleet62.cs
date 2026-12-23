// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using System.Collections.Generic;
using System.Threading.Tasks;
using F=Model52;
using static Ui51;

partial class Editor {internal int Tab62=>current;}
partial class Manager {
 internal int tools62,ops62,term62;
 internal Action<int> ChangeTerm62;
 internal bool Dirty62=>editGoal||signature!=Signature();
 internal bool Working62=>busy||polling||Stop615.Pending(profile);
 internal int Route62(F.Form f)=>f is Editor e?30+e.Tab62:f==op42?20+ops62:f==hub?40+tools62:Current52;
 internal string State62=>Stop615.Pending(profile)?"Deteniendo":downloading58?"SteamCMD":busy?"Procesando":Label545(pid!=0,mapReady);
 internal bool Live62=>pid!=0;
 internal string Count62=>online.Text;
 internal string Stats62=>cpu.Text+" CPU     "+ram.Text+"     "+fps.Text+" FPS";
 internal string Rcon62=>rcState.Text;
 internal double Cpu62=>double.TryParse(cpu.Text.Split(' ')[0],out var value)?value:0;
 internal double GiB62=>ram.Text=="—"?0:double.TryParse(ram.Text.Split(' ')[0],out var value)?value:0;
 internal int Total62=>Live62&&online.Text!="—"?seenNow.Count:0;
 internal IEnumerable<(string id,string name,string elapsed)> List62(){
  if(!Live62||online.Text=="—")yield break;
  foreach(var key in seenNow.Keys)yield return(key,namesD.GetValueOrDefault(key,"Jugador"),(DateTime.UtcNow-started41.GetValueOrDefault(key,DateTime.UtcNow)).ToString(@"hh\:mm\:ss"));
 }
 internal void Refresh62(){if(!Dirty62&&!busy&&!Asa54()){LoadSettings();LoadPrefs();}}
 internal void RouteTo62(int route,int terminal){
  if(route>=40&&route<=46)OpenHub(route-40);
  else if(route>=10)Route57(route);
  else{ShowPage(Math.Max(0,route));if(route==5){term62=terminal;ChangeTerm62?.Invoke(terminal);}}
 }
 internal void Retire62(){SwitchRequested=true;Close();}
}
partial class Servers43 {
 internal static Servers43 Main62;
 internal readonly Dictionary<string,Manager> pool62=new(StringComparer.OrdinalIgnoreCase);
 internal IEnumerable<Server43> All62=>profiles.Where(p=>!p.Legacy).OrderByDescending(p=>Style59(p).star);
 internal string Color62(Server43 p)=>Style59(p).color is string c&&c!=""?c:new[]{"#64D8FF","#FFBC79","#8BE5BB","#D3A7FF"}[Math.Max(0,profiles.IndexOf(p))%4];
 internal Border Thumb62(Server43 p)=>new Border{Background=Photo(Index50(MapName(p)),"","",()=>{}).Background,Width=28,Height=18,CornerRadius=new CornerRadius(3),Margin=new Thickness(1,0,5,0)};
 internal string Title62(Server43 p)=>(Style59(p).star?"★ ":"")+p.Name;
 internal Manager Get62(Server43 p,bool create=true){
  if(pool62.TryGetValue(p.Exe,out var m)&&!m.IsDisposed)return m;
  if(!create||p.Legacy||!Directory.Exists(p.Root))return null;
  m=new Manager(p,0);m.Visible=false;pool62[p.Exe]=m;
  m.FormClosed+=(o,e)=>{
   pool62.Remove(p.Exe);Shell52.Forget62(m);
   if(parked==m)parked=null;
   if(!m.SwitchRequested)Close();
  };return m;
 }
 internal void Forget62(Server43 p){
  var m=Get62(p,false);if(m==null)return;
  if(m.Working62||m.Dirty62||Live50(p))throw new IOException("Guarda los cambios y espera a que termine "+p.Name+".");
  m.Retire62();
 }
 internal bool BusyExit62(){
  if(batch62||pool62.Values.Any(m=>m.Working61||m.Dirty62&&!Shell52.IsPrimary62(m))){
   Warn("Espera a que terminen las operaciones y guarda los cambios pendientes en los otros mapas.");return true;
  }
  return false;
 }
 internal void Init62(){
  Main62=this;
  Start645();
  var timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(3)};
  void Scan(){
   if(copying||IsDisposed)return;
   foreach(var p in profiles.Where(x=>!x.Legacy&&Live50(x)).ToArray())try{Get62(p);}catch(Exception ex){feedback.Text=p.Name+" · "+ex.Message;}
   foreach(var m in pool62.Values.ToArray())if(!profiles.Contains(m.Selected532)&&!m.Working62&&!m.Dirty62)m.Retire62();
   PulseFleet62();
  }
  timer.Tick+=(s,e)=>Scan();timer.Start();FormClosed+=(s,e)=>timer.Stop();
  FormClosing+=(s,e)=>{
   if(batch62||pool62.Values.Any(m=>m.Working61&&!m.IsDisposed)){e.Cancel=true;Warn("Espera a que terminen las operaciones.");return;}
   if(pool62.Values.Any(m=>m.Dirty62&&!m.IsDisposed&&!m.SwitchRequested)){e.Cancel=true;Warn("Hay cambios pendientes en otros mapas. Guárdalos antes de salir.");}
  };
  Shell52.win.Dispatcher.BeginInvoke(new Action(Scan));
 }
 internal void View62(Server43 p,int route=0,int terminal=0,bool start=false){
  if(copying||!profiles.Contains(p))return;
  Server43.CheckPath(p.Root);
  var m=Get62(p);if(m==null)throw new IOException("Instalación no disponible.");
  Select50(profiles.IndexOf(p));parked=null;
  Shell52.Attach62(this,m);Hide();m.RouteTo62(start?5:route,terminal);
  if(start)m.BeginInvoke(new Action(m.StartSelected));
 }
 internal void Select62(Server43 p)=>Select50(profiles.IndexOf(p));
 internal bool LiveMap62(Server43 p)=>Live50(p);
 internal bool Ask62(string s)=>Confirm(s);
}
static partial class Shell52 {
 internal static bool IsPrimary62(Manager m)=>Panel58==m&&!InOverview;
 static readonly Dictionary<Manager,Grid> frames62=new();
 internal static void Forget62(Manager m){if(frames62.Remove(m,out var frame))host.Children.Remove(frame);}
 internal static void Attach62(Servers43 h,Manager m){
  if(stack.Count>1&&stack.Last().model is Manager old){
   if(old==m){if(InOverview)Return532(m);return;}
   var item=stack.Last();item.view.Visibility=Visibility.Collapsed;old.Visible=false;
   frames62[old]=item.view;stack.RemoveAt(stack.Count-1);
  }
  overview=null;stack.First().view.Visibility=Visibility.Collapsed;
  m.Visible=true;
  if(frames62.Remove(m,out var frame)){stack.Add((m,frame));frame.Visibility=Visibility.Visible;Fit();m.Refresh551?.Invoke();}
  else m.Show();
 }
 static Server43 Selected62=>InOverview||Panel58==null?Home58?.Chosen612:Panel58.Selected532;
 internal static void OpenMap62(Server43 p,int route,int terminal=0){
  if(Home58==null||ending||exits.Count>0)return;
  void Go(){try{Home58.View62(p,route,terminal);}catch(Exception err){F.MessageBox.Show(err.Message);}}
  var current=stack.Last().model;
  if(current==Home58||current==Panel58){Go();return;}
  if(Panel58==null||current.Owner!=Panel58||!Home58.Ask62("Se cerrará la pestaña actual. ¿Continuar?"))return;
  current.Close();if(current.IsDisposed)win.Dispatcher.BeginInvoke(DispatcherPriority.Background,new Action(Go));
 }
 static void Move62(Server43 p){
  if(p==null||Home58==null||exits.Count!=0||switchFrom551!=null)return;
  if(InOverview||Panel58==null){Home58.Select62(p);return;}
  var m=Panel58;var current=stack.Last().model;
  if(Server43.Same(p.Exe,m.Selected532.Exe))return;
  if(m.Dirty62&&!Home58.Ask62("Hay cambios sin guardar en "+m.Name52+". Se conservarán en memoria. ¿Cambiar de mapa?"))return;
  int route=m.Route62(current),term=m.term62;
  void Go(){try{Home58.View62(p,route,term);}catch(Exception ex){F.MessageBox.Show(ex.Message);}}
  if(current==m){Go();return;}
  if(current.Owner!=m)return;
  if(current is not Editor&&!Home58.Ask62("Los campos sin guardar de esta pestaña se cerrarán. ¿Cambiar a "+p.Name+"?"))return;
  current.Close();if(current.IsDisposed)win.Dispatcher.BeginInvoke(DispatcherPriority.Background,new Action(Go));
 }
 static void Selector62(StackPanel bar){
  var pick=new ComboBox{Width=205,Height=31,Margin=new Thickness(6,0,2,0),ToolTip="Cambiar servidor · Ctrl + Tab"};
  System.Windows.Shell.WindowChrome.SetIsHitTestVisibleInChrome(pick,true);
  System.Windows.Automation.AutomationProperties.SetName(pick,"Cambiar servidor");
  bar.Children.Insert(bar.Children.Count-1,pick);
  bool refreshing=false;string last=null;
  void Refresh(){
   if(Home58==null||pick.IsDropDownOpen)return;
   pick.IsEnabled=exits.Count==0&&!ending;
   var selected=Selected62;
   var items=Home58.All62.ToArray();
   Cluster61 cluster64=null;try{cluster64=Cluster61.Load();}catch(System.IO.IOException){return;}catch(System.Text.Json.JsonException){return;}var labels=items.Select(p=>(cluster64.Find(p)!=null?"⛓ ":"")+Home58.Title62(p)+" · "+(Home58.Get62(p,false) is Manager x?x.State62+"  "+x.Count62:"Detenido")).ToArray();
   string stamp=cluster64.Caption64+"|"+selected?.Root+"|"+string.Join("|",labels);if(stamp==last)return;last=stamp;refreshing=true;
   try{pick.Items.Clear();for(int j=0;j<items.Length;j++){
    var p=items[j];pick.Items.Add(new ComboBoxItem{Tag=p,Content=Row(Home58.Thumb62(p),Txt51(labels[j],12,Home58.Color62(p))),ToolTip=(cluster64.Find(p)!=null?cluster64.Caption64+" · ":"")+Servers43.Map58(p)+" · UDP "+Cluster61.Udp(p)});
    if(selected==p)pick.SelectedIndex=j;
   }}finally{refreshing=false;}
  }
  pick.SelectionChanged+=(o,e)=>{if(refreshing||pick.SelectedItem is not ComboBoxItem item)return;last=null;win.Dispatcher.BeginInvoke(new Action(()=>Move62((Server43)item.Tag)));};
  var timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};timer.Tick+=(s,e)=>Refresh();timer.Start();
  win.PreviewKeyDown+=(s,e)=>{if(e.Key!=Key.Tab||!Keyboard.Modifiers.HasFlag(ModifierKeys.Control)||Home58==null)return;
   e.Handled=true;if(e.IsRepeat)return;var items=Home58.All62.ToArray();if(items.Length>0)Move62(items[(Array.IndexOf(items,Selected62)+items.Length+(Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)?-1:1))%items.Length]);};
 }
}
