// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Text.Json;

internal sealed class Cluster61 {
 public string Id {get;set;}=Guid.NewGuid().ToString("N");
 public string Name {get;set;}="Clúster principal";
 internal string Caption64=>string.IsNullOrWhiteSpace(Name)?"Clúster principal":Name.Trim();
 internal string Status64(int active,bool warning)=>warning?"Revisar":active==0?"Detenido":active==Nodes.Count?"Activo":"Parcial";
 public bool Dinos {get;set;}
 public bool Items {get;set;}
 public Dictionary<string,Node> Nodes {get;set;}=new();
 public sealed class Node {
  public int Port {get;set;}
  public int Rcon {get;set;}
  public Dictionary<string,string> Previous {get;set;}=new();
 }
 const string S="ServerSettings";
 static string FileName=>Path.Combine(Storage532.Base,"Panel41","Cluster61.json");
 internal static string Data=>Path.Combine(Storage532.Base,"Panel41","Transferencias61");
 internal static string Config(Server43 p)=>Path.Combine(p.Saved,"Config","WindowsServer","GameUserSettings.ini");
 internal static Cluster61 Load(){
  if(!File.Exists(FileName))return new();
  var c=JsonSerializer.Deserialize<Cluster61>(File.ReadAllText(FileName));
  c.Validate();return c;
 }
 internal void Validate(){
  if(!Guid.TryParseExact(Id,"N",out _)||Nodes.Count==1)throw new IOException("El clúster necesita al menos dos servidores o ninguno.");
  var used=new HashSet<int>();
  foreach(var n in Nodes.Values)
   foreach(int port in new[]{n.Port,n.Port+1,n.Rcon})
    if(port<1024||port>65535||!used.Add(port))throw new IOException("Puertos repetidos o fuera de rango. Reserva también el UDP siguiente a cada mapa.");
 }
 internal Node Find(Server43 p)=>p!=null&&Nodes.Count>0&&Nodes.TryGetValue(Storage532.Id(p),out var n)?n:null;
 internal static int Udp(Server43 p){try{return Load().Find(p)?.Port??Ports612.Game(p);}catch{return 7777;}}
 internal Dictionary<string,string> Rules(Node n)=>new(){
  ["RCONPort"]=n.Rcon.ToString(),["noTributeDownloads"]="False",
  ["PreventUploadSurvivors"]="False",["PreventDownloadSurvivors"]="False",
  ["PreventUploadItems"]=(!Items).ToString(),["PreventDownloadItems"]=(!Items).ToString(),
  ["PreventUploadDinos"]=(!Dinos).ToString(),["PreventDownloadDinos"]=(!Dinos).ToString()
 };
 static void Check(bool ok,string msg){if(!ok)throw new IOException(msg);}
 internal static void Auth(string ini){
  Check(Core.Get(ini,S,"RCONEnabled").Equals("true",StringComparison.OrdinalIgnoreCase)&&Core.Get(ini,S,"ServerAdminPassword").Trim()!="","RCON no está disponible. Reinicia el mapa desde el panel.");
 }
 internal void Save(IEnumerable<Server43> profiles){
  Validate();var old=Load();var changes=new Dictionary<string,string>();var originals=new Dictionary<string,string>();
  var publicAddresses=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  foreach(var p in profiles){
   var n=Find(p);var prior=old.Find(p);if(n==null&&prior==null)continue;
   var f=Config(p);var ini=Core.Read(f);originals.Add(f,ini);
   if(n!=null){
    Check(!p.Legacy&&File.Exists(p.Exe)&&File.Exists(f)&&File.Exists(Path.Combine(p.Saved,"Manager2.ini")),p.Name+" · Instala ASA y guarda la configuración primero.");
    try{ini=Rcon613.Configure(ini,n.Rcon);Auth(ini);}catch(IOException ex){throw new IOException(p.Name+" · "+ex.Message);}var a=Net50.Address(p);
    if(a!="")Check(publicAddresses.Add(Net50.Public(a)),"Hay dos mapas con el mismo destino Playit. Cambia la dirección en Local y Playit.gg.");
    n.Previous=prior?.Previous??Rules(n).Keys.ToDictionary(k=>k,k=>Ini.Read(originals[f],S,k,null));
   }
   foreach(var kv in n==null?prior.Previous:Rules(n)){
    Check(Ini.Find(Ini.Rows(ini),S,kv.Key).Count<=1,"Clave duplicada en "+p.Name+" · "+kv.Key);
    ini=Ini.Change(ini,S,kv.Key,kv.Value);
   }
   changes.Add(f,ini);
  }
  Directory.CreateDirectory(Data);var applied=new Stack<string>();
  try{
   foreach(var kv in changes)if(kv.Value!=originals[kv.Key]){Core.Write(kv.Key,kv.Value);applied.Push(kv.Key);}
   var json=JsonSerializer.Serialize(this);
   var before=Core.Read(FileName);Core.Write(FileName,json);
   try{
    var saved=Load();
    Check(JsonSerializer.Serialize(saved)==json,"No se pudo verificar el archivo del clúster.");
    foreach(var p in profiles){
     var expected=Find(p);var actual=saved.Find(p);
     Check(expected?.Port==actual?.Port&&expected?.Rcon==actual?.Rcon,"No se pudo verificar "+p.Name);
    }
   }catch{if(before.Length==0)File.Delete(FileName);else Core.Write(FileName,before);throw;}
  }catch{foreach(var f in applied)Core.Write(f,originals[f]);throw;}
 }
 internal string Decorate(string args,Node n){
  return args.Replace(" -Port=7777 "," -Port="+n.Port+" ")+" -clusterid="+Id+" -ClusterDirOverride=\""+Data+"\" -NoTransferFromFiltering";
 }
 internal string Prepare(Server43 p,string args){
  args=Launch644.Append(args,Launch644.Read(p));
  var ports=Ports612.Read(p,this);ports.Check(p,this);var n=Find(p);var ini=Rcon613.Ensure(p,ports.Rcon,Servers43.Catalog612());Auth(ini);if(n==null)return ports.Apply(args);
  foreach(var kv in Rules(n))Check(string.Equals(Ini.Read(ini,S,kv.Key),kv.Value,StringComparison.OrdinalIgnoreCase),"Cambió "+kv.Key+". Guarda el clúster de nuevo.");
  var net=IPGlobalProperties.GetIPGlobalProperties();
  Check(!net.GetActiveUdpListeners().Any(a=>a.Port==n.Port||a.Port==n.Port+1)&&!net.GetActiveTcpListeners().Any(a=>a.Port==n.Rcon),"Hay un puerto del mapa ocupado.");
  Directory.CreateDirectory(Data);return Decorate(args,n);
 }
 static string Stamp(Server43 p)=>Path.Combine(Storage532.Folder(p,"Panel41"),"Proceso61.txt");
 string Token(Process proc)=>Id+"|"+proc.Id+"|"+proc.StartTime.ToUniversalTime().Ticks;
 internal void Mark(Server43 p,Process proc){if(Find(p)!=null)Core.Write(Stamp(p),Token(proc));}
 internal void Verify(Server43 p,Process proc){
  Check(Find(p)!=null&&Server43.Same(p.Exe,proc.MainModule.FileName)&&Core.Read(Stamp(p))==Token(proc),"Inicia el origen con este clúster desde ARK Manager.");
 }
 internal static bool Multiple(){
  var all=Process.GetProcessesByName("ArkAscendedServer");
  foreach(var proc in all)proc.Dispose();return all.Length>1;
 }
 internal static bool Ready(Server43 p,Process proc,bool scan=true)=>Manager.Confirm545(Path.Combine(p.Saved,"Logs","ShooterGame.log"),proc.StartTime.ToUniversalTime(),scan);
 internal void Travel(Server43 p,IEnumerable<Server43> profiles){
  var all=Process.GetProcessesByName("ArkAscendedServer");
  try{
   Check(all.Length==1,"Inicia primero el origen normalmente. Máximo dos mapas en ejecución.");
   var src=profiles.SingleOrDefault(x=>Server43.Same(x.Exe,all[0].MainModule.FileName));
   Check(src!=null&&src!=p&&Find(p)!=null,"Selecciona otro mapa del clúster.");Verify(src,all[0]);
   Check(Ready(src,all[0]),"Espera a que el origen esté listo para jugar.");
   Check(!p.Legacy&&File.Exists(p.Exe)&&profiles.Count(x=>Server43.Same(x.Exe,p.Exe))==1,"Revisa la instalación independiente del destino.");
   Server43.CheckPath(p.Game);Storage532.Prepare(p,out var folder,out var copies);
   Check(!File.Exists(Path.Combine(folder,"Pendiente59")),"Valida la instalación pendiente primero.");
   var meta=Core.Read(Path.Combine(p.Saved,"Manager2.ini"));
   string Get(string k)=>Core.Get(meta,"ASA",k);
   var name=Core.Get(Core.Read(Config(p)),"SessionSettings","SessionName");
   Check(!name.Equals(Core.Get(Core.Read(Config(src)),"SessionSettings","SessionName"),StringComparison.OrdinalIgnoreCase),"Asigna nombres de sesión distintos a los mapas para poder distinguirlos.");
   Check(Net50.Address(p)==""||!Net50.Address(p).Equals(Net50.Address(src),StringComparison.OrdinalIgnoreCase),"Revisa las dos direcciones Playit. Deben ser diferentes.");
   var exclusive=Core.Get(Core.Read(Path.Combine(folder,"Panel.ini")),"UI","Exclusive")=="True";
   if(exclusive)Check(Ini.Rows(Core.Read(Path.Combine(Path.GetDirectoryName(p.Exe),"PlayersExclusiveJoinList.txt"))).Any(s=>Manager.IsEos(s.Trim())),"Lista exclusiva vacía.");
   var args=Manager.StartArgs42(Get("Map"),name,Get("Slots"),Get("Mods"),exclusive?" -exclusivejoin":"",Manager.SteamOnly42(meta),Manager.Battle643(meta));
   args=Prepare(p,args);
   using var proc=Feed54.Launch(p.Exe,Feed54.Args(args,true),Path.Combine(folder,"Consolas"),0,true);
   Mark(p,proc);
  }finally{foreach(var proc in all)proc.Dispose();}
 }
}
