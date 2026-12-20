using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using static Ui51;
using F=Model52;
partial class Servers43{
 internal void Open58(bool start){if(!copying&&Chosen!=null)Open(start);else Warn("Selecciona un servidor disponible.");}
 internal string Chosen58=>Chosen?.Name;
 internal static string Map58(Server43 p)=>Nice(MapName(p));
}
partial class Manager{
 internal void Normal581()=>Job(UpdateServer);
 internal bool downloading58,failed58;
 internal volatile string speed58="",message58="Sin descargas en esta sesión";
 internal string Space58=>Transfer58.Space(Transfer58.Free(game));
 internal string State58(string state)=>downloading58?"Actualizando":restartD?"Reiniciando":state;
 internal string Summary58(){
 string build="Sin instalar";
 try{if(File.Exists(exe)){build=BuildId42();if(string.IsNullOrEmpty(build))build="Instalado";}}catch{build="Sin datos";}
 return "ASA  "+build+"     /     SteamCMD  "+(File.Exists(Path.Combine(steam,"steamcmd.exe"))?"Instalado":"Pendiente");
 }
 internal void FromTray58(int n){
 if(n==4){Copy(true);Shell52.Notify55("Comando de Playit.gg copiado");return;}
 if(n==5){F.MessageBox.Show(online.Text=="—"?"Sin lectura de jugadores por RCON":online.Text+" jugadores\n"+string.Join("\n",namesD.Values),"Jugadores · "+profile.Name);return;}
 if(busy){Shell52.Notify55("Espera a que termine la operación");return;}
 if(n==6){Job(SaveWorld);return;}
 if(n==7){Job(Backup);return;}
 if(n==1){if(Ask("¿Iniciar "+profile.Name+"?"))Job(StartArk);}
 else Job(()=>Stop(n==2));
 }
}
static partial class Shell52{
 internal static F.NotifyIcon tray58=new();
 static Manager Panel58=>stack.Select(p=>p.model).OfType<Manager>().FirstOrDefault();
 static Servers43 Home58=>stack.Select(p=>p.model).OfType<Servers43>().FirstOrDefault();
 static void Init58(){
 notes55.AddRange(Session602.Read("Avisos").Split('\n',StringSplitOptions.RemoveEmptyEntries).Take(80));
 tray58.Icon=AppIcon42.TrayIcon;tray58.Text="ARK Manager 6.3.2";
 tray58.DoubleClick+=(s,e)=>Restore();
 var cm=new F.ContextMenuStrip();tray58.ContextMenuStrip=cm;
 void Add(string name,Action action)=>cm.Items.Add(name,null,(s,e)=>win.Dispatcher.BeginInvoke(new Action(()=>{
 Restore();try{action();}catch(Exception err){F.MessageBox.Show(err.Message,"ARK Manager");}
 })));
 void Do(int n){
 if(exits.Count>0||switchFrom551!=null||ending)return;
 var m=InOverview?null:Panel58;
 if(m==null){if(n==1){Home58?.Open58(true);return;}Home58?.Open58(false);m=Panel58;}
 if(m!=null&&stack.Last().model==m)m.FromTray58(n);else Notify55("Vuelve al panel del servidor para continuar");
 }
 cm.Refresh62=()=>{
 if(Home58!=null)foreach(var p in Home58.All62)Add("Administrar · "+p.Name,()=>OpenMap62(p,0));
 Add("Abrir ARK Manager",()=>{});Add("Servidores y acciones",()=>Fleet62());
 Add("Iniciar servidor",()=>Do(1));Add("Reiniciar servidor",()=>Do(2));Add("Detener servidor",()=>Do(3));
 Add("Guardar mundo",()=>Do(6));Add("Crear copia",()=>Do(7));Add("Copiar conexión Playit.gg",()=>Do(4));Add("Ver jugadores",()=>Do(5));
 Add("Centro de descargas",()=>Toolbar551(Center58));
 Add("Salir de ARK Manager",Exit56);};
 tray58.Visible=true;win.Closed+=(s,e)=>tray58.Dispose();
 }
 static void Center58(){
 var m=Panel58;bool done=false;Action after=null;
 var title=Txt51(m?.Selected545.Name??Home58?.Chosen58??"Sin servidor seleccionado",18,pale,true);
 var status=Txt51("",14,cyan,true);status.TextWrapping=TextWrapping.Wrap;
 var info=Txt51("",13);info.TextWrapping=TextWrapping.Wrap;
 var bar=new ProgressBar{Height=8,Maximum=1000,Margin=new Thickness(5,10,5,10),Foreground=Ink(cyan),Background=Ink("#393C48")};
 var speed=Txt51("",13,muted);var space=Txt51(m?.Space58??"Abre el servidor para consultar su unidad",13,muted);
 var start=Act("",()=>{after=()=>{if(m==null)Home58?.Open58(false);else m.Normal581();};done=true;},true);
 bool confirm59=false;
 Button cancel=null;cancel=Act("Cancelar descarga",()=>{if(m==null)return;
 if(m.cancel59==null)return;if(!m.cancel59.Requested){m.CancelTask59(false);cancel.IsEnabled=false;}
 else if(m.Offer59){if(confirm59)m.CancelTask59(true);else confirm59=true;}
 });
 cancel.Foreground=Ink("#FF999B");
 var warning=Txt51("",12,"#FFD176");warning.TextWrapping=TextWrapping.Wrap;
 var body=Col(Txt51("Centro de descargas",23,pale,true),Txt51("STEAMCMD    /    ARK SURVIVAL ASCENDED",11,cyan,true),Box(Col(title,status,bar,info,speed,space),14,"#202125"),warning,Row(start,cancel,Act("Cerrar",()=>done=true)));
 body.Width=620;
 void Draw(){
 bool active=m?.downloading58==true;
 bool stopping=active&&m.cancel59.Requested;if(!stopping)confirm59=false;
 cancel.Visibility=active?Visibility.Visible:Visibility.Collapsed;
 cancel.IsEnabled=active&&(!stopping||m.Offer59);
 cancel.Content=!stopping?"Cancelar descarga":!m.Offer59?"Cancelando…":confirm59?"Confirmar cierre":"Forzar cierre";
 warning.Text=confirm59&&stopping?"Cerrar SteamCMD a la fuerza puede dejar archivos incompletos. Después, valida ASA.":"";
 status.Text=m?.message58??"Administra un servidor para instalar o actualizar ASA";
 status.Foreground=Ink(m?.failed58==true?"#FF999B":cyan);
 info.Text=m?.SteamStatus572??"";speed.Text=m?.speed58??"";
 bar.IsIndeterminate=active&&m.SteamRatio572<0;bar.Value=active?Math.Max(0,m.SteamRatio572):0;bar.Visibility=active?Visibility.Visible:Visibility.Collapsed;
 start.IsEnabled=m!=null?!m.Busy54&&!m.Asa54()&&!InOverview:Home58?.Chosen58!=null;
 start.Content=m==null?"Abrir servidor":InOverview?"Vuelve al panel del servidor":active?"En curso…":m.failed58?"Reintentar":"Instalar / actualizar ASA";
 }
 var timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};timer.Tick+=(s,e)=>Draw();
 Draw();timer.Start();try{Overlay(body,()=>done,()=>done=true);}finally{timer.Stop();}
 if(after!=null)win.Dispatcher.BeginInvoke(after);
 }
}
