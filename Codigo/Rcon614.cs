// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Diagnostics;
using System.Runtime.InteropServices;

internal static class Rcon614 {
 // MIB_TCPTABLE_OWNER_PID, AF_INET. Each row contains six DWORDs.
 [DllImport("iphlpapi.dll")]
 static extern uint GetExtendedTcpTable(IntPtr table, ref int bytes, bool sort, int family,int kind,uint reserved);
 internal static int Owner(byte[] data,int server,int client){
  if(data.Length<4)return -1;
  int count=BitConverter.ToInt32(data,0),owner=-1;
  if(count<0||count>(data.Length-4)/24)return -1;
  for(int i=0;i<count;i++){
   int at=4+i*24;
   if(BitConverter.ToInt32(data,at)!=5||BitConverter.ToUInt32(data,at+4)!=0x0100007f||
      BitConverter.ToUInt32(data,at+12)!=0x0100007f||
      data[at+8]*256+data[at+9]!=server||data[at+16]*256+data[at+17]!=client)continue;
   if(owner!=-1)return -1;
   owner=BitConverter.ToInt32(data,at+20);
  }
  return owner;
 }
 internal static int Owner(int server,int client){
  int bytes=0;
  if(GetExtendedTcpTable(IntPtr.Zero,ref bytes,false,2,5,0)!=122)return -1;
  for(int retry=0;retry<4&&bytes>=4&&bytes<=67108864;retry++){
   var ptr=Marshal.AllocHGlobal(bytes);
   try{
    var result=GetExtendedTcpTable(ptr,ref bytes,false,2,5,0);
    if(result==122)continue;
    if(result!=0)return -1;
    var data=new byte[bytes];Marshal.Copy(ptr,data,0,bytes);return Owner(data,server,client);
   }finally{Marshal.FreeHGlobal(ptr);}
  }
  return -1;
 }
 internal static string Send(Server43 p,Process proc,int port,string key,string command){
  if(proc==null||proc.HasExited||!Server43.Same(proc.MainModule.FileName,p.Exe)||port!=Port(p))
   throw new IOException("RCON bloqueado. Cambió la instalación o el puerto de "+p.Name+".");
  int pid=proc.Id;
  return Core.Command(port,key,command,c=>{
   int client=((IPEndPoint)c.Client.LocalEndPoint).Port;
   if(Owner(port,client)!=pid||proc.HasExited)
    throw new IOException("RCON bloqueado. No se confirmó que TCP "+port+" pertenezca a "+p.Name+" (PID "+pid+").");
  });
 }
 internal static int Port(Server43 p)=>Cluster61.Load().Find(p)?.Rcon??Ports612.Tcp(p);
 internal static string Probe(Server43 p){
  try{
   int port=Port(p);string label="RCON "+port+" · ";
   var all=Process.GetProcessesByName("ArkAscendedServer");
   try{
    foreach(var proc in all){
     if(proc.HasExited||!Server43.Same(proc.MainModule.FileName,p.Exe))continue;
     var ini=Core.Read(Cluster61.Config(p));
     try{
      var result=Send(p,proc,port,Ini.Read(ini,Ini.S,"ServerAdminPassword"),"ListPlayers");
      return label+(Manager.Parse546(result)!=null?"Conectado":"Sin confirmar");
     }catch(IOException){return label+"Sin verificar";}catch{return label+"Sin respuesta";}
    }
    return label+"Detenido";
   }finally{foreach(var proc in all)proc.Dispose();}
  }catch{return "RCON · Revisar configuración";}
 }
 internal static void Unique(Server43 p,int port,IEnumerable<Server43> profiles,Cluster61 c){
  foreach(var x in profiles.Where(x=>!x.Legacy&&!Server43.Same(x.Exe,p.Exe)))
   if((c.Find(x)?.Rcon??Ports612.Tcp(x))==port)throw new IOException("TCP "+port+" ya está asignado a "+x.Name+". Elige otro puerto RCON.");
 }
 internal static string Separate(Server43 p,string ini,IEnumerable<Server43> profiles){
  var key=Ini.Read(ini,Ini.S,"ServerAdminPassword");
  foreach(var x in profiles.Where(x=>!x.Legacy&&!Server43.Same(x.Exe,p.Exe)))
   if(Ini.Read(Core.Read(Cluster61.Config(x)),Ini.S,"ServerAdminPassword")==key)
    return Ini.Change(ini,Ini.S,"ServerAdminPassword",Core.Secret());
  return ini;
 }
 internal static List<string> Assign(IEnumerable<Server43> profiles,Cluster61 c,IEnumerable<int> occupied){
  var list=profiles.Where(x=>!x.Legacy&&Directory.Exists(x.Root)).ToList();
  var reserved=new HashSet<int>(occupied);var assigned=new HashSet<int>(c.Nodes.Values.Select(x=>x.Rcon));
  var notes=new List<string>();
  foreach(var p in list){
   var v=Ports612.Read(p,c);reserved.UnionWith(new[]{v.Udp,v.Udp+1,v.Rcon});
  }
  foreach(var p in list.Where(x=>c.Find(x)==null)){
   int tcp=Ports612.Tcp(p);
   if(assigned.Add(tcp))continue;
   int next=27020;while(next<=65535&&reserved.Contains(next))next++;
   if(next>65535)throw new IOException("No queda un puerto libre para RCON.");
   new Ports612(Ports612.Game(p),next).Save(p);
   reserved.Add(next);assigned.Add(next);notes.Add(p.Name+" · RCON "+tcp+" → "+next);
  }
  return notes;
 }
}
