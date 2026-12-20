// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Globalization;
internal static class Multi62 {
 [StructLayout(LayoutKind.Sequential)]struct Memory{public uint length,load;public ulong total,free,page,avail,virt,vfree,extended;}
 [DllImport("kernel32.dll")]static extern bool GlobalMemoryStatusEx(ref Memory m);
 internal static double Available(){var m=new Memory();m.length=(uint)Marshal.SizeOf<Memory>();return GlobalMemoryStatusEx(ref m)?m.free/1073741824d:0;}
 internal static int Option(string key,int def,int max)=>int.TryParse(Session602.Read(key),out int n)&&n>=0&&n<=max?n:def;
 internal static string Clean(string input){
  string s=(input??"").Trim();
  if(s.Length<1||s.Length>180||s.Any(char.IsControl)||s.IndexOfAny(new[]{'|',';','"','\u0060'})>=0)throw new IOException("Escribe un mensaje simple de 1 a 180 caracteres.");
  return s;
 }
 internal static string[] Groups={"Multiplicadores","Dificultad","Crianza","Mods, nombres y orden","Modo PvE/PvP","Permisos de administrador","Horario de copias","Reglas de Game.ini"};
 internal static string CopyKeys(string src,string dst,string section,params string[] keys){
  foreach(string k in keys){
   if(Ini.Find(Ini.Rows(src),section,k).Count>1||Ini.Find(Ini.Rows(dst),section,k).Count>1)throw new IOException("Clave duplicada · "+k);
   dst=Ini.Change(dst,section,k,Ini.Read(src,section,k,null));
  }return dst;
 }
 internal static string Rules(string src,string dst){
  string[] keys={"ConfigOverrideItemMaxQuantity","ConfigOverrideItemCraftingCosts","DinoSpawnWeightMultipliers","NPCReplacements","OverrideNamedEngramEntries","OverrideEngramEntries","DinoClassDamageMultipliers","DinoClassResistanceMultipliers"};
  foreach(var k in keys){
   var rows=Ini.Rows(src);var vals=Ini.Find(rows,Ini.G,k).Select(i=>Ini.Val(rows[i])).ToArray();
   if(vals.Any(v=>!Ini.Balanced(v)))throw new IOException("Revisa la regla multilínea "+k);
   dst=Ini.ReplaceList(dst,k,vals);
  }
  return dst;
 }
 internal static string Report(string[] before,string[] after){
  var old=before.Take(5).SelectMany(Ini.Rows).ToHashSet();var next=after.Take(5).SelectMany(Ini.Rows).ToHashSet();
  string names=before.Skip(5).SequenceEqual(after.Skip(5))?"":"Nombres y alias de mods";
  string Format(string s)=>s.Contains('=')?s.Split('=')[0].Trim():"Permiso";
  return string.Join(", ",old.Except(next).Concat(next.Except(old)).Where(x=>x.Length>0&&!x.StartsWith("[")).Select(Format).Prepend(names).Where(v=>v!="").Distinct().Take(32));
 }
}
partial class Manager {
 internal double Peak62=>double.TryParse(Core.Read(Path.Combine(local41,"Pico62.txt")),NumberStyles.Float,CultureInfo.InvariantCulture,out var n)?n:0;
 double max62=-1;
 internal void Record62(){
  if(max62<0)max62=Peak62;
  if(GiB62>max62){max62=GiB62;try{Core.Write(Path.Combine(local41,"Pico62.txt"),max62.ToString(CultureInfo.InvariantCulture));}catch{}}
 }
 internal string History62=>Core.Read(history41);
 internal string[] Files62=>new[]{cfg,gi,meta,admin,prefs,cacheFile,aliasFile};
 static Dictionary<string,string> Names624(string text){
  var dict=new Dictionary<string,string>();
  foreach(var line in Ini.Rows(text)){
   var fields=line.Split('\t');
   if(fields.Length!=2||!IsId41(fields[0]))continue;
   var name=CleanName(fields[1]);
   if(name.Length>0&&!Ini.Eq(name,"Nombre pendiente"))dict[fields[0]]=name;
  }
  return dict;
 }
 static string Pack624(Dictionary<string,string> dict)=>string.Join("\r\n",dict.OrderBy(x=>x.Key).Select(x=>x.Key+"\t"+CleanName(x.Value)));
 internal string[] Source624(){
  var data=Read62();
  var saved=Names624(data[5]);
  foreach(var item in modNames)if(IsId41(item.Key)&&CleanName(item.Value)!=""&&!Ini.Eq(CleanName(item.Value),"Nombre pendiente"))saved[item.Key]=item.Value;
  data[5]=Pack624(saved);
  return data;
 }
 internal static void SyncNames624(string[] src,string[] dst){
  var names=Names624(src[5]);var custom=Names624(src[6]);
  var cache=Names624(dst[5]);var local=Names624(dst[6]);
  var order=Ini.Read(src[2],"ASA","Order41","");
  var active=Ini.Read(src[2],"ASA","Mods","");
  foreach(var key in (active+","+order).Split(',')){
   var id=key.Trim().TrimStart('-');if(!IsId41(id))continue;
   bool known=names.TryGetValue(id,out var title);
   if(known)cache[id]=title;
   if(custom.TryGetValue(id,out var alias))local[id]=alias;
   else if(known)local.Remove(id);
  }
  if(Pack624(cache)!=Pack624(Names624(dst[5])))dst[5]=Pack624(cache);
  if(Pack624(local)!=Pack624(Names624(dst[6])))dst[6]=Pack624(local);
 }
 internal string[] Read62()=>Files62.Select(Core.Read).ToArray();
 internal (string[] old,string[] next) Preview62(string[] src,bool[] flags){
  Idle();Require(!Dirty62&&!busy&&!Stop615.Pending(profile),"Guarda antes los cambios pendientes de "+Name52+".");
  var old=Read62();var n=old.ToArray();
  Require(src[0]!=""&&old[0]!="","Guarda primero la configuración de ambos mapas.");
  if(flags[0])n[0]=Multi62.CopyKeys(src[0],n[0],ss,keys.Take(3).ToArray());
  if(flags[1])n[0]=Multi62.CopyKeys(src[0],n[0],ss,keys[3],keys[4]);
  if(flags[2])n[1]=Multi62.CopyKeys(src[1],n[1],gm,"EggHatchSpeedMultiplier","BabyMatureSpeedMultiplier","MatingIntervalMultiplier","BabyCuddleIntervalMultiplier","BabyImprintAmountMultiplier","BabyImprintingStatScaleMultiplier","BabyFoodConsumptionSpeedMultiplier","MatingSpeedMultiplier");
  if(flags[3]){
   Require(src[2]!=""&&old[2]!="","Falta la configuración de mods.");
   n[2]=Multi62.CopyKeys(src[2],n[2],"ASA","Mods","Order41");
   SyncNames624(src,n);
  }
  if(flags[4])n[0]=Multi62.CopyKeys(src[0],n[0],ss,"ServerPVE");
  if(flags[5])n[3]=src[3];
  if(flags[6])n[4]=Multi62.CopyKeys(src[4],n[4],"Panel","Auto","Minutes");
  if(flags[7])n[1]=Multi62.Rules(src[1],n[1]);
  return(old,n);
 }
 internal void Apply62(string[] old,string[] n){
  Idle();Require(!Dirty62&&!busy&&!Stop615.Pending(profile),"Destino ocupado.");
  var files=Files62;
  Require(Read62().Take(n[5]!=old[5]||n[6]!=old[6]?7:5).SequenceEqual(old.Take(n[5]!=old[5]||n[6]!=old[6]?7:5)),"Los datos cambiaron. Vuelve a comparar.");
  var history=Path.Combine(root,"HistorialINI","Multi62",Guid.NewGuid().ToString("N"));
  Directory.CreateDirectory(history);var completed=new Stack<int>();
  try{for(int i=0;i<n.Length;i++)if(n[i]!=old[i]){
   Idle();Core.Write(Path.Combine(history,i+".txt"),old[i]);Core.Write(files[i],n[i]);completed.Push(i);
  }}catch{foreach(int i in completed)Core.Write(files[i],old[i]);throw;}
  if(n[5]!=old[5]||n[6]!=old[6]){
   generation++;
   foreach(var pair in Names624(n[5]))modNames[pair.Key]=pair.Value;
   aliases.Clear();ReadNames(aliasFile,aliases);
   checked411.Clear();mods.Invalidate();
  }
  LoadSettings();LoadPrefs();Schedule();
 }
 internal async Task Action62(string action,string value=""){
  Require(!busy&&!Stop615.Pending(profile),"Hay otra operación en curso.");
  busy=true;
  try{
   while(polling)await Task.Delay(120);
   switch(action){
    case "Iniciar":case "Reiniciar":
     Require(!Dirty62,"Guarda primero los cambios.");
     Require(!File.Exists(Path.Combine(local41,"Pendiente59")),"Valida la instalación pendiente.");
     var group=Cluster61.Load();Ports612.Read(profile,group).Check(profile,group);Args42();
     if(action=="Reiniciar"){
      using var proc=Ark();Require(proc!=null,"Servidor detenido.");
      Require(Empty42(await Rpc("ListPlayers",proc)),"Hay jugadores o no se pudo confirmar el mapa vacío.");
      await SaveWorld(proc);Require(Empty42(await Rpc("ListPlayers",proc)),"Entró un jugador.");
      RestartD();await Rpc("DoExit",proc);expected42=proc.Id;
      Require(await Task.Run(()=>proc.WaitForExit(120000)),"No se confirmó el cierre.");
     }
     Idle();if(enablePlay)await Play();Idle();
     Require(!Udp(),"UDP ocupado.");
     Require(!System.Net.NetworkInformation.IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners().Any(a=>a.Port==Port()),"Puerto RCON ocupado.");
     Run(exe,Args42()).Dispose();next=DateTime.Now.AddMinutes(minutes);Schedule();break;
    case "Guardar":await SaveWorld();break;
    case "Copia":await Backup();break;
    case "Anunciar":await Rpc("Broadcast "+Multi62.Clean(value));break;
    case "Mantenimiento":
     Require(DateTime.TryParseExact(value,"HH:mm",CultureInfo.InvariantCulture,DateTimeStyles.None,out var parsed),"Usa HH:mm.");
     var data=Core.Set(Core.Set(Core.Read(store42),"Ops","Time",value),"Ops","Empty","True");
     Core.Write(store42,data);Plan42(data);break;
    case "Expulsar":Require(IsEos(value),"ID inválido.");await Rpc("KickPlayer "+value);break;
    case "Mensaje":var pair=value.Split('\t');Require(pair.Length==2&&IsEos(pair[0]),"ID inválido.");await Rpc("ServerChatTo \""+pair[0]+"\" "+Multi62.Clean(pair[1]));break;
    case "Dar admin":case "Revocar":
     Require(IsEos(value),"ID inválido.");var ids=Ini.Rows(Core.Read(admin)).Where(x=>x!=""&&!Ini.Eq(x.Trim(),value)).ToList();
     if(action=="Dar admin")ids.Add(value);Core.Write(admin,string.Join("\r\n",ids)+"\r\n");admins.Text=Core.Read(admin);break;
    default:throw new IOException("Acción desconocida.");
   }
   Note(action+" · solicitud completada");
  }finally{busy=false;}
 }
}
