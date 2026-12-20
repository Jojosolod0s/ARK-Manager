// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.NetworkInformation;

internal readonly struct Ports612 {
 internal readonly int Udp,Rcon;
 internal Ports612(int udp,int tcp){
  if(udp<1024||udp>65534||tcp<1024||tcp>65535||tcp==udp||tcp==udp+1)
   throw new IOException("Usa UDP entre 1024 y 65534 y RCON entre 1024 y 65535. Reserva también el UDP siguiente.");
  Udp=udp;Rcon=tcp;
 }
 internal static Ports612 Parse(string game,string tcp){
  if(!int.TryParse(game,out var u)||!int.TryParse(tcp,out var t))throw new IOException("Escribe dos puertos numéricos.");
  return new Ports612(u,t);
 }
 static string PathOf(Server43 p)=>Path.Combine(p.Root,"Puertos612.ini");
 internal static int Game(Server43 p)=>p==null?7777:int.Parse(Core.Get(Core.Read(PathOf(p)),"Red","UDP","7777"));
 internal static int Tcp(Server43 p)=>int.Parse(Core.Get(Core.Read(Cluster61.Config(p)),Ini.S,"RCONPort",Core.Get(Core.Read(PathOf(p)),"Red","RCON","27020")));
 internal static Ports612 Read(Server43 p,Cluster61 c){
  var node=c.Find(p);return node==null?new Ports612(Game(p),Tcp(p)):new Ports612(node.Port,node.Rcon);
 }
 internal static Ports612 Suggest(IEnumerable<Ports612> existing){
  var used=new HashSet<int>();foreach(var x in existing)used.UnionWith(new[]{x.Udp,x.Udp+1,x.Rcon});
  int u=7777,t=27020;while(used.Contains(u)||used.Contains(u+1))u+=2;
  while(used.Contains(t)||t==u||t==u+1)t++;return new Ports612(u,t);
 }
 internal void Save(Server43 p){
  var file=PathOf(p);var cfg=Cluster61.Config(p);string old=Core.Read(cfg);
  bool changed=File.Exists(cfg);
  if(changed){
   if(Ini.Find(Ini.Rows(old),Ini.S,"RCONPort").Count>1)throw new IOException("Corrige RCONPort duplicado en GameUserSettings.ini.");
   Core.Write(cfg,Ini.Change(old,Ini.S,"RCONPort",Rcon.ToString()));
  }
  try{Core.Write(file,"[Red]\r\nUDP="+Udp+"\r\nRCON="+Rcon+"\r\n");}
  catch{if(changed)Core.Write(cfg,old);throw;}
 }
 internal void Compare(Ports612 other,string name){
  if(Math.Abs(Udp-other.Udp)<=1)throw new IOException("UDP "+Math.Max(Udp,other.Udp)+" reservado por "+name+". Cambia el puerto en Editar.");
  if(Rcon==other.Rcon)throw new IOException("RCON "+Rcon+" reservado por "+name+". Cambia el puerto en Editar.");
 }
 internal void Check(Server43 p,Cluster61 c){
  var all=Process.GetProcessesByName("ArkAscendedServer");
  try{
   if(Stop615.Pending(p))throw new IOException("Apagado en curso.");var catalog=Servers43.Catalog612();Rcon614.Unique(p,Rcon,catalog,c);int members=0;
   foreach(var proc in all){
    if(proc.HasExited)continue;
    var path=proc.MainModule.FileName;
    if(Server43.Same(path,p.Exe))throw new IOException(p.Name+" ya está en ejecución.");
    var other=catalog.FirstOrDefault(x=>Server43.Same(x.Exe,path));
    if(other==null)throw new IOException("Hay un ASA sin vincular. No se pueden verificar sus puertos.");
    Compare(Read(other,c),other.Name);
    if(c.Find(other)!=null)members++;
   }
   if(c.Find(p)!=null&&members>=2)throw new IOException("El clúster ya tiene dos mapas activos.");
  }finally{foreach(var proc in all)proc.Dispose();}
  var net=IPGlobalProperties.GetIPGlobalProperties();
  foreach(var ep in net.GetActiveUdpListeners())if(ep.Port==Udp||ep.Port==Udp+1)throw new IOException("UDP "+ep.Port+" ocupado en Windows.");
  foreach(var ep in net.GetActiveTcpListeners())if(ep.Port==Rcon)throw new IOException("TCP "+Rcon+" de RCON ocupado en Windows.");
 }
 internal string Apply(string args)=>args.Replace(" -Port=7777 "," -Port="+Udp+" ");
}
partial class Servers43{
 internal static List<Server43> Catalog612()=>Server43.Read(File.Exists(catalog)?catalog:Path.Combine(Path.GetDirectoryName(catalog),"Servidores.tsv"));
}
