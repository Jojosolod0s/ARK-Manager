// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using static Ui51;
partial class Servers43{
 void DataPanel595(){
 if(copying)return;if(Data595.Installed60){Server43.Explore(Data595.Target);return;}
 if(parked!=null){Warn("Vuelve al servidor y detén sus tareas antes de cambiar de modo.");return;}
 bool done=false,running=false,changed=false;
 var cancel=new CancellationTokenSource();
 var progress=new ProgressBar{Minimum=0,Maximum=100,Height=6,Margin=new Thickness(6),Foreground=Ink(cyan),Visibility=Visibility.Collapsed};
 var status=Txt51("",13,cyan,true);status.TextWrapping=TextWrapping.Wrap;
 var folder=Txt51(Storage532.Base,13);folder.TextWrapping=TextWrapping.Wrap;
 var next=Txt51(Data595.User?AppContext.BaseDirectory:Data595.Target,13);next.TextWrapping=TextWrapping.Wrap;
 bool existing=Data595.Ready(Data595.Target);
 var text=Txt51(Data595.User||existing?"Al cambiar de modo se usarán los datos que ya existen en el destino. Ambas carpetas son independientes y pueden tener preferencias y copias distintas.":"Se copiarán Panel41 y Copias a tu cuenta de Windows. Se conservarán las carpetas originales y se verificará cada archivo. El destino necesita espacio para una segunda copia.",13);
 text.TextWrapping=TextWrapping.Wrap;
 var close=Act("Cerrar",()=>{if(running)cancel.Cancel();else done=true;});
 var go=Act(Data595.User?"Volver al modo portátil":existing?"Usar copia de usuario":"Migrar a datos de usuario",()=>{},true);
 void Stop(){if(running)cancel.Cancel();else done=true;}
 var line=Txt51("El catálogo se comparte entre modos. Los servidores de ASA permanecen en sus ubicaciones. Después del cambio se cerrará el panel. Vuelve a abrirlo para usar el modo elegido.",13,muted);line.TextWrapping=TextWrapping.Wrap;
 var panel=Col(Txt51("Datos y migración",22,pale,true),Box(Col(Txt51(Data595.User?"Modo actual · Usuario de Windows":"Modo actual · Portátil",14,cyan,true),folder)),Txt51("Destino",13,muted),next,text,line,Row(Act("Abrir datos actuales",()=>Server43.Explore(Path.TrimEndingDirectorySeparator(Storage532.Base))),Act("Abrir catálogo y registros",()=>{Directory.CreateDirectory(Data595.Local);Server43.Explore(Data595.Local);})),progress,status,Row(go,close));
 panel.Width=630;
 go.Click+=async(s,e)=>{
 if(running||changed)return;
 try{
 Stopped();
 if(!Confirm("¿Cambiar el modo de datos y cerrar el administrador al terminar?"))return;
 running=copying=true;go.IsEnabled=false;close.Content="Cancelar";
 if(!Data595.User&&profiles.Any(p=>Server43.Inside(Data595.Target,p.Home)||Server43.Inside(p.Home,Data595.Target)))throw new IOException("La ruta de usuario se solapa con un servidor. Se mantiene el modo portátil.");
 if(!Data595.User&&!existing){
 progress.Visibility=Visibility.Visible;progress.IsIndeterminate=true;status.Text="Comprobando espacio y archivos…";
 var updates=new Progress<(int n,int total,long size)>(v=>{if(!running)return;progress.IsIndeterminate=false;progress.Value=100d*v.n/Math.Max(1,v.total);status.Text="Verificados "+v.n+" de "+v.total+" archivos · "+(v.size/1073741824d).ToString("0.00")+" GiB en total";});
 var count=await Task.Run(()=>Data595.Migrate(Storage532.Base,Data595.Target,catalog,cancel.Token,(a,b,c)=>((IProgress<(int,int,long)>)updates).Report((a,b,c))));
 progress.IsIndeterminate=false;progress.Value=100;status.Text=count+" archivos verificados.";
 }
 Stopped();Data595.Use(!Data595.User);changed=true;done=true;
 }catch(OperationCanceledException){status.Text="Migración cancelada. Se mantiene el modo actual.";}
 catch(Exception ex){Data595.Log(ex);status.Text=ex.Message;}
 finally{running=copying=false;close.Content="Cerrar";go.IsEnabled=!cancel.IsCancellationRequested&&!changed;}
 };
 try{Shell52.Overlay(panel,()=>done,Stop);}finally{cancel.Dispose();}
 if(changed)Close();
 }
}
