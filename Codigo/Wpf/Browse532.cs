using System;
using System.Windows;
using System.Linq;
using System.IO;

static partial class Shell52{
 static Servers43 overview;
 internal static void Overview(Manager m){
 if(stack.Last().model!=m)return;
 var first=stack.First();
 overview=(Servers43)first.model;
 stack.Last().view.Visibility=Visibility.Collapsed;
 first.view.Visibility=Visibility.Visible;
 overview.Resume532(m);Fit();}
 internal static void Return532(Manager m){
 if(overview==null)return;
 overview.Hide();overview=null;
 stack.First().view.Visibility=Visibility.Collapsed;
 stack.Last().view.Visibility=Visibility.Visible;Fit();}
}
partial class Manager{
 internal Server43 Selected532=>profile;
 internal void Release532(){
 Require(!busy&&!polling,"Espera a que termine la operación del panel.");
 Require(!Active("steamcmd"),"Espera a SteamCMD.");SwitchRequested=true;
 try{Close();}finally{if(!IsDisposed)SwitchRequested=false;}
 if(!IsDisposed)throw new IOException("Se conservó el servidor seleccionado.");}
}
partial class Servers43{
 Manager parked;
 internal void Resume532(Manager m){
 parked=m;Visible=true;if(profiles.Contains(m.Selected532))Select50(profiles.IndexOf(m.Selected532));Display();
 feedback.Text="Supervisión activa   ·   "+m.Selected532.Name+"   ·   Administrar vuelve al panel activo.";}
 void Release532(){
 if(parked==null||parked.IsDisposed)return;
 parked.Release532();parked=null;}
 bool ResumePanel532(Server43 p,bool start,int section){
 if(parked==null||parked.IsDisposed)return false;
 var m=parked;
 if(!Server43.Same(m.Selected532.Exe,p.Exe)){Release532();return false;}
 parked=null;if(start||section>=0&&section<10)m.Section50(Palette552.First(start,section));Shell52.Return532(m);m.Refresh551?.Invoke();if(!start&&(section<0||section>=10))m.Section50(section);
 if(start)m.BeginInvoke(new Action(m.StartSelected));return true;}
}
