// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

internal static class Stop615 {
 static readonly ConcurrentDictionary<string,byte> active=new(StringComparer.OrdinalIgnoreCase);
 internal static bool Any=>!active.IsEmpty;
 internal static bool Pending(Server43 p)=>active.ContainsKey(p.Exe);
 internal static async Task<string> Run(Server43 p,Action action){
  if(!active.TryAdd(p.Exe,0))return p.Name+" · Apagado en curso";
  try{await Task.Run(action);return p.Name+" · Detenido";}
  catch(Exception ex){return p.Name+" · "+ex.Message;}
  finally{active.TryRemove(p.Exe,out _);}
 }
 internal static (int pid,long start) Identity(Server43 p){
  var all=Process.GetProcessesByName("ArkAscendedServer");
  try{
   foreach(var proc in all)if(!proc.HasExited&&Server43.Same(proc.MainModule.FileName,p.Exe))
    return (proc.Id,proc.StartTime.ToUniversalTime().Ticks);
   throw new IOException(p.Name+" ya no está activo.");
  }finally{foreach(var proc in all)proc.Dispose();}
 }
 internal static void Shutdown(Server43 p,(int pid,long start) id,bool empty){
  using var proc=Process.GetProcessById(id.pid);
  if(proc.HasExited||proc.StartTime.ToUniversalTime().Ticks!=id.start||!Server43.Same(proc.MainModule.FileName,p.Exe))throw new IOException("El proceso cambió. Apagado cancelado.");
  var ini=Core.Read(Cluster61.Config(p));Cluster61.Auth(ini);
  int port=Rcon614.Port(p);
  string Send(string command)=>Rcon614.Send(p,proc,port,Core.Get(ini,Ini.S,"ServerAdminPassword"),command);
  Sequence(Send,()=>System.Threading.Thread.Sleep(5000),empty);
  if(!proc.WaitForExit(120000))throw new IOException("Cierre sin confirmar. No se forzó la salida.");
 }
 internal static void Sequence(Func<string,string> send,Action wait,bool empty){
  void Check(){if(empty&&!Manager.Empty42(send("ListPlayers")))throw new IOException("No se confirmó que el mapa esté vacío. Sigue activo.");}
  Check();var reply=send("SaveWorld");
  if(System.Text.RegularExpressions.Regex.IsMatch(reply,"(?i)failed|unknown command|not authorized|error"))throw new IOException("Error al guardar. No se envió DoExit.");
  wait();Check();send("DoExit");
 }
}
partial class Servers43 {
 async Task<string> StopMaps615(Server43[] chosen,bool onlyEmpty){
  var targets=chosen.Where(x=>!Stop615.Pending(x)&&Live50(x)).ToArray();
  if(targets.Length==0)return "No hay otros mapas activos para detener.";
  var jobs=targets.Select(p=>(server:p,id:Stop615.Identity(p))).ToArray();
  var prompt=string.Join("\n",targets.Select(p=>p.Name+" · RCON "+Rcon614.Port(p)));
  if(!Confirm("¿Guardar y detener los siguientes servidores?\n"+prompt+(onlyEmpty?"\nLos mapas con jugadores o sin respuesta seguirán activos.":"\nLos jugadores conectados serán desconectados.")))return "Apagado cancelado.";
  var results=await Task.WhenAll(jobs.Select(job=>{
   var p=job.server;
   if(Get62(p,false)?.Working61==true)return Task.FromResult(p.Name+" · Operación en curso. Inténtalo de nuevo.");
   return Stop615.Run(p,()=>Stop615.Shutdown(p,job.id,onlyEmpty));
  }));
  return string.Join("   /   ",results);
 }
 async void HomeStop615(Server43 one=null){
  try{
   var selected=one==null?profiles.Where(x=>!x.Legacy).ToArray():new[]{one};
   feedback.Text="Preparando apagado…";var result=await StopMaps615(selected,one==null||Cluster61.Load().Find(one)!=null);
   Display();feedback.Text=result;Shell52.Notify55(result);
  }catch(Exception ex){Warn(ex.Message);}
 }
}
