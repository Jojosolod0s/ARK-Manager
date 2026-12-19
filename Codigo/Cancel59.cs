// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.IO;
internal sealed class Cancel59:IDisposable{
 readonly CancellationTokenSource source=new();
 public CancellationToken Token=>source.Token;
 public bool Requested=>source.IsCancellationRequested;
 public bool Forced{get;private set;}
 long since;
 public bool Offer(long now)=>Requested&&!Forced&&now-since>=12000;
 public void Request(long now){if(Requested)return;since=now;source.Cancel();}
 public void Force(long now,Action stop){if(!Offer(now))return;stop();Forced=true;}
 public void Dispose()=>source.Dispose();
}
partial class Manager{
 internal Cancel59 cancel59;
 Process proc59;
 internal bool Offer59=>cancel59?.Offer(Environment.TickCount64)==true&&proc59!=null&&!proc59.HasExited;
 internal void CancelTask59(bool force){
 var c=cancel59;if(c==null||!downloading58)return;
 if(force){
 var p=proc59;if(!Offer59)return;
 c.Force(Environment.TickCount64,()=>{if(!p.HasExited)p.Kill(false);});
 message58="Esperando la salida de SteamCMD…";return;
 }
 c.Request(Environment.TickCount64);message58="Cancelando · esperando el cierre de la tarea…";
 var proc=proc59;
 if(proc!=null)_=Task.Run(()=>{try{
 if(proc.StartInfo.RedirectStandardInput){proc.StandardInput.WriteLine("quit");proc.StandardInput.Close();}
 else proc.CloseMainWindow();
 }catch{}});
 }
 void Cancelled59(){
 failed58=true;restartD=false;stateD=-1;
 try{Core.Write(Path.Combine(local41,"Pendiente59"),"1");}catch{}
 message58="Tarea cancelada. Vuelve a actualizar antes de iniciar ASA.";
 Feed54.Write(LogDir54,1,"[panel] "+message58);Note(message58);
 }
}
