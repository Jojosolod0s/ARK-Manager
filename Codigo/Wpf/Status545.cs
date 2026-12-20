using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using static Ui51;
partial class Servers43{
 internal Server43 Chosen612=>Chosen;
 internal Server43[] Catalog545()=>profiles.ToArray();
}
partial class Manager{
 internal Server43 Selected545=>profile;
 internal static string Label545(bool live,bool ready)=>!live?"Detenido":ready?"Listo para jugar":"Iniciando";
 internal static bool Confirm545(string path,DateTime start,bool scan){
   if(ReadyD(Recent(path),start))return true;
   if(!scan)return false;
   using var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete);
   using var input=new StreamReader(stream);
   while(input.ReadLine() is string line)
     if(line.Contains("advertising for join",StringComparison.OrdinalIgnoreCase)&&ReadyD(line,start))return true;
   return false;
 }
}
static partial class Shell52{
 static TextBlock session55=Txt51("",11,muted);
 static void Status545(DockPanel head){
   var roster=Roster546(head);
   Server43 active=null; int cachePid=0;DateTime next=DateTime.MinValue;string[] cached=null;
   var label=Txt51("●   Comprobando ASA",12,muted,true);label.MaxWidth=245;
   var badge=new Border{CornerRadius=new CornerRadius(13),Padding=new Thickness(8,0,8,0),Margin=new Thickness(6,0,16,0),VerticalAlignment=VerticalAlignment.Center,Child=label};
   DockPanel.SetDock(badge,Dock.Right);head.Children.Add(badge);
   var timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};
   string lastState="";bool checking=false,ready=false;
   int pid=0;DateTime launch=DateTime.MinValue;
   (string state,string name) Read(Server43[] servers){
     var all=Process.GetProcessesByName("ArkAscendedServer");
     try{
       foreach(var p in all){
         if(p.HasExited)continue;
         var file=p.MainModule.FileName;
         var server=servers.FirstOrDefault(x=>Server43.Same(x.Exe,file));
         if(server==null)continue;
         var start=p.StartTime.ToUniversalTime();
         bool changed=pid!=p.Id||launch!=start;
         if(changed){ready=false;pid=p.Id;launch=start;}
         if(!ready){
           var log=Path.Combine(server.Game,"ShooterGame","Saved","Logs","ShooterGame.log");
           try{ready=Manager.Confirm545(log,start,changed);}
           catch(IOException){pid=0;}
         }
         active=server;if(!p.HasExited)return (Manager.Label545(true,ready),server.Name);
       }
       pid=0;ready=false;
       return (Manager.Label545(false,false),"ASA");
     }finally{foreach(var p in all)p.Dispose();}
   }
   async void Update(object sender,EventArgs e){
     if(checking||stack.Count==0)return;
     checking=true;
     try{
       var home=stack.Select(x=>x.model).OfType<Servers43>().FirstOrDefault();
       var servers=home?.Catalog545()??stack.Select(x=>x.model).OfType<Manager>().Select(m=>m.Selected545).ToArray();
       if((InOverview||Panel58==null)&&home?.Chosen612!=null)servers=new[]{home.Chosen612};
       else if(!InOverview&&stack.Select(x=>x.model).OfType<Manager>().FirstOrDefault() is Manager selected612)servers=new[]{selected612.Selected545};
       var (state,name)=await Task.Run(()=>Read(servers));
       if(lastState!=state){
 if(lastState!="")Notify55(name+" · "+state);
 lastState=state;label.BeginAnimation(UIElement.OpacityProperty,null);
 if(state=="Iniciando"&&Look55.speed>0)label.BeginAnimation(UIElement.OpacityProperty,new System.Windows.Media.Animation.DoubleAnimation(.56,1,TimeSpan.FromMilliseconds(850)){AutoReverse=true,RepeatBehavior=System.Windows.Media.Animation.RepeatBehavior.Forever});}
 var panel=InOverview?null:stack.Select(x=>x.model).OfType<Manager>().FirstOrDefault();
 var elapsed=DateTime.UtcNow-launch;
 var state58=panel?.State58(state)??state;tray58.Update58((panel?.Selected545.Name??name)+" · "+state58+(panel==null?"":"\n"+panel.Tip602),state58);if(panel?.downloading58==true){name="SteamCMD";if(panel.SteamRatio572>=0)name+=" "+(panel.SteamRatio572/10d).ToString("0.0")+"%";}
 session55.Text=state=="Detenido"?"Survival Ascended":((int)elapsed.TotalHours).ToString("00")+elapsed.ToString(@"\:mm\:ss")+"   "+panel?.Links55;
 var color=state=="Listo para jugar"?("#65E8AE","#193B34"):state=="Iniciando"?("#FFCF68","#453723"):("#FF999B","#472B34");
       label.Text="●   "+(name.Length>15?name.Substring(0,14)+"…":name)+"   ·   "+state58;
       label.Foreground=Ink(state58=="Actualizando"?cyan:state58=="Reiniciando"?"#FFAD63":color.Item1);badge.Background=Ink(state58==state?color.Item2:"#293848");
       if(state!="Listo para jugar"){cached=null;cachePid=0;roster(null,state);}
       else{
         var manager=stack.Select(x=>x.model).OfType<Manager>().FirstOrDefault(x=>Server43.Same(x.Selected545.Exe,active.Exe));
         if(manager!=null){cached=null;roster(manager.Players546(pid),state);cachePid=0;}
         else{
           if(cachePid!=pid||DateTime.UtcNow>=next){
             cachePid=pid;next=DateTime.UtcNow.AddSeconds(8);
             var queryServer=active;var queryPid=pid;
             _=Task.Run(()=>Manager.Query546(queryServer,queryPid)).ContinueWith(t=>{if(cachePid==queryPid)cached=t.Result;},TaskScheduler.FromCurrentSynchronizationContext());
           }
           roster(cached,state);
         }
       }
     }catch{roster(null,"Sin datos");label.Text="●   ASA   ·   Sin datos";label.Foreground=Ink(muted);badge.Background=Ink("#33353E");}
     finally{checking=false;}
   }
   timer.Tick+=Update;win.Loaded+=Update;win.Closed+=(o,e)=>timer.Stop();timer.Start();
 }
}
