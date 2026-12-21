using System;
using System.Linq;
using System.Text;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Collections.Generic;
using Model52;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Threading.Tasks;
using System.Drawing;

partial class Manager {
 string store42{get{return Path.Combine(local41,"Operaciones.ini");}} string samples42{get{return Path.Combine(local41,"Rendimiento.tsv");}}
 Label last42; int limit42=10,expected42,tracked42,notice42;
 DateTime nextSave42,launch42,minute42,back42;
 string hook42="",plan42="",lastWarning42="";
 Process watcher42;
 bool recover42,protect42,patch42;
 int saveEvery42;
 readonly Queue<DateTime> crashes42=new Queue<DateTime>();
 readonly List<string> points42=new List<string>();
 static string Hash42(string path){using(var h=SHA256.Create())using(var s=File.OpenRead(path))return BitConverter.ToString(h.ComputeHash(s)).Replace("-","");}
 internal static void Seal42(string temp,string path){
 var sum=Hash42(temp);File.Move(temp,path);File.WriteAllText(path+".sha256",sum);}
 internal static string Verify42(string path){
 bool signed=File.Exists(path+".sha256");
 if(signed)Require(Hash42(path)==File.ReadAllText(path+".sha256").Trim(),"SHA-256 diferente. No uses este ZIP.");
 using(var f=File.OpenRead(path))using(var z=new ZipArchive(f,ZipArchiveMode.Read)){
 Require(z.Entries.Count>0,"ZIP vacío.");byte[] buf=new byte[81920];
 foreach(var entry in z.Entries){
 long size=0;using(var s=entry.Open()){int n;while((n=s.Read(buf,0,buf.Length))>0)size+=n;}
 Require(size==entry.Length,"Entrada incompleta.");}}
 return signed?"Lectura completa y SHA-256 correcto.":"Lectura completa. ZIP anterior sin huella SHA-256.";}
 static string Secret42(string value,bool protect){
 if(value=="")return "";
 return protect?Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(value),null,DataProtectionScope.CurrentUser)):
 Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String(value),null,DataProtectionScope.CurrentUser));}
 static string Reveal42(string raw){return raw==""?"":Secret42(raw,false);}
 static bool ValidHook42(string s){return Regex.IsMatch(s,@"\Ahttps://discord\.com/api/webhooks/[0-9]{10,25}/[A-Za-z0-9_.-]{20,240}\z");}
 static int Num42(string s,int min,int max,int fallback){int v;return int.TryParse(s,out v)&&v>=min&&v<=max?v:fallback;}
 internal static DateTime Due42(DateTime now,string clock){
 DateTime t;if(!DateTime.TryParseExact(clock,"HH:mm",CultureInfo.InvariantCulture,DateTimeStyles.None,out t))return DateTime.MaxValue;
 var next=now.Date+t.TimeOfDay;return next>now?next:next.AddDays(1);}
 void Plan42(string data){
 Func<string,string> get=k=>Core.Get(data,"Ops",k);
 limit42=Num42(get("Keep"),1,200,10);plan42=get("Time");protect42=get("Empty")!="False";recover42=get("Recover")=="True";patch42=get("Update")=="True";
 saveEvery42=Num42(get("Save"),2,1440,0);launch42=Due42(DateTime.Now,plan42);notice42=0;nextSave42=DateTime.Now.AddMinutes(saveEvery42);
 }
 void Init42(){
 string data;
 try{data=Core.Read(store42);ReadDiscord(data);Plan42(data);}
 catch{Note("No se pudo leer "+store42);return;}
 try{hook42=Reveal42(Core.Get(data,"Ops","Hook"));}catch{Note("Windows no pudo recuperar el webhook guardado.");}
 try{sessionKey=Reveal42(Core.Get(data,"Ops","Key"));}catch{Note("Windows no pudo recuperar la clave de CurseForge.");}
 try{points42.AddRange(Ini.Rows(Core.Read(samples42)).Where(Recent42).Take(1440));}
 catch{Note("No se pudo leer el historial de rendimiento.");}}
 static bool Recent42(string row){long stamp;return row.Split('\t').Length==4&&long.TryParse(row.Split('\t')[0],out stamp)&&stamp>DateTime.UtcNow.AddDays(-1).Ticks&&stamp<=DateTime.UtcNow.Ticks;}
 bool Low42(){double n;return mapReady&&double.TryParse(fps.Text.Split(' ')[0],NumberStyles.Float,CultureInfo.InvariantCulture,out n)&&n<15;}
 void Record42(DateTime now,bool live){
 if(now<minute42)return;minute42=now.AddMinutes(1);
 points42.RemoveAll(r=>!Recent42(r));
 if(live)points42.Add(DateTime.UtcNow.Ticks+"\t"+cpu.Text.Split(' ')[0]+"\t"+ram.Text.Split(' ')[0]+"\t"+fps.Text.Split(' ')[0]);
 Core.Write(samples42,string.Join("\r\n",points42));
 var saves=Directory.Exists(saved)?Directory.GetDirectories(saved,"SavedArks*").SelectMany(d=>Directory.GetFiles(d,"*.ark",SearchOption.AllDirectories)).ToArray():new string[0];
 last42.Text="Mundo   "+Latest42(saves)+"\r\nCopia      "+Latest42(Storage532.Files(profile,dir).ToArray());}
 static string Latest42(string[] files){return files.Length==0?"—":files.Max(f=>File.GetLastWriteTime(f)).ToString("dd/MM HH:mm");}
 internal static bool Empty42(string s){return Regex.IsMatch(s.Trim(),@"(?i)^(?:no players?(?: connected| online)?|0 players(?: connected)?)[.!]?$");}
 async Task Guard42(int id){
 Require(!Cluster61.Multiple(),"Mantenimiento omitido durante el viaje entre mapas.");
 using(var p=Ark())Require(p!=null&&p.Id==id,"Cambió el proceso.");
 if(protect42)Require(Empty42(await Rpc("ListPlayers")),"No se confirmó que el servidor esté vacío. Se omite el reinicio.");}
 internal static string StartArgs42(string m,string n,string slots,string ids,string exclusive,bool pc,bool battle=true){
 Require(Regex.IsMatch(m,@"\A[A-Za-z0-9_]{1,80}\z")&&Regex.IsMatch(n,@"\A[\p{L}0-9 _.-]{1,64}\z")&&Num42(slots,1,100,0)>0&&Regex.IsMatch(ids,@"\A(?:[0-9]+(?:,[0-9]+)*)?\z"),"Revisa el mapa, nombre, plazas y mods guardados.");
 return "\""+m+"?listen?SessionName="+n+"\" -Port=7777 -WinLiveMaxPlayers="+slots+" -log"+(battle?"":" -NoBattlEye")+(pc?" -ServerPlatform=PC":"")+exclusive+(ids==""?"":" -mods="+ids);}
 string Args42(){Require(File.Exists(cfg)&&File.Exists(meta)&&File.Exists(exe),"Faltan archivos del servidor.");return StartArgs42(Meta("Map"),Core.Get(Core.Read(cfg),"SessionSettings","SessionName"),Meta("Slots"),Meta("Mods"),ExclusiveFlag(),SteamOnly42(Core.Read(meta)),Battle643(Core.Read(meta)));}
 void Launch42(){
 Idle();string args=Args42();Require(!Udp(),"UDP "+GamePort61+" ocupado.");Run(exe,args).Dispose();Note("Inicio automático solicitado con los datos guardados.");}
 async Task Maintain42(){
 int id=tracked42;Args42();var cmd=steam+@"\steamcmd.exe";
 Require(!patch42||File.Exists(cmd),"Falta SteamCMD.");Require(!Active("steamcmd"),"SteamCMD está ocupado.");
 await Guard42(id);await SaveWorld();await Guard42(id);
 using(var proc=Ark()){
 Require(proc!=null&&proc.Id==id,"Cambió ASA.");expected42=id;RestartD();
 bool dropped=false;try{await Rpc("DoExit",proc);}catch{dropped=true;}if(dropped)Require(await Task.Run(()=>proc.WaitForExit(10000)),"RCON no confirmó el cierre.");
 Require(await Task.Run(()=>proc.WaitForExit(120000)),"ASA no se detuvo.");}
 if(patch42){
 Idle();await Task.Run(()=>{var zip59=ZipName("AntesActualizar");Core.Backup(saved,zip59);Verify42(zip59);});Idle();
 cancel59=new Cancel59();downloading58=true;failed58=false;speed58="";message58="Actualización programada";try{
 var observer572=new Steam572(steam,game,LogDir54);using(var p=Run(cmd,"+force_install_dir \""+game+"\" +login anonymous +app_update 2430930 +quit")){
 await WaitSteam572(p,observer572);Require(p.ExitCode==0,"SteamCMD falló. Revisa la instalación antes de iniciar.");}File.Delete(Path.Combine(local41,"Pendiente59"));message58="Actualización completada";Pop41(message58);}catch(OperationCanceledException)when(cancel59.Requested){Cancelled59();return;}catch(Exception error58){message58=error58.Message;failed58=true;throw;}finally{cancel59.Dispose();cancel59=null;downloading58=false;speed58="";}}
 Launch42();}
 internal static bool ConsumeDue42(DateTime now,string clock,ref DateTime nextRun,ref int sent){
 bool allowed=sent>0&&now>=nextRun&&(now-nextRun).TotalSeconds<30;
 nextRun=Due42(now,clock);sent=0;return allowed;}
 void Pulse42(Process p){
 var now=DateTime.Now;bool live=p!=null;
 if(tracked42!=0&&(!live||p.Id!=tracked42)){
 bool unexpected=expected42!=tracked42,crash=false;
 try{crash=unexpected&&watcher42!=null&&watcher42.HasExited&&watcher42.ExitCode!=0;}catch{}
 if(watcher42!=null)watcher42.Dispose();watcher42=null;tracked42=expected42=0;
 if(!restartD||!live)StateD(crash?4:0,true);restartD=false;
 if(crash&&recover42&&!live){
 while(crashes42.Count>0&&crashes42.Peek()<now.AddMinutes(-30))crashes42.Dequeue();
 if(crashes42.Count<2){back42=now.AddSeconds(60);Note("Caída detectada. Recuperación en 60 s. Desactívala en Operaciones para cancelar.");}
 else Note("Recuperación suspendida tras dos intentos en 30 min.");}}
 if(live&&tracked42==0){notice42=0;startedD=p.StartTime;
 watcher42=Process.GetProcessById(p.Id);var handle=watcher42.Handle;tracked42=p.Id;expected42=0;back42=DateTime.MinValue;
 nextSave42=now.AddMinutes(saveEvery42);if(!mapReady)StateD(1,(now-p.StartTime).TotalSeconds<100);}
 if(live){startedD=p.StartTime;StateD(mapReady?2:1,mapReady&&(stateD==1||(now-startedD).TotalSeconds<90));}
 else if(stateD!=4)StateD(0,false);
 BoardD(false);
 try{Record42(now,live);}catch{last42.Text="Historial incompleto";}
 string warning=Low42()?"FPS bajos":pressure>=5?"CPU alta":"";
 if(warning!=""&&lastWarning42!=warning)Pop41(warning);lastWarning42=warning;
 if(busy||(!Enabled&&op42==null))return;
 if(!live&&back42!=DateTime.MinValue&&now>=back42){back42=DateTime.MinValue;if(recover42){crashes42.Enqueue(now);Launch42();}return;}
 if(now>=launch42){var allowed=ConsumeDue42(now,plan42,ref launch42,ref notice42);
 if(live&&allowed&&mapReady&&RconOn()){Job(Maintain42,true);return;}Note("Mantenimiento omitido. Revisa el inicio, horario y RCON.");}
 if(!live||!mapReady||!RconOn())return;
 int left=(int)Math.Min(86400,Math.Ceiling((launch42-now).TotalSeconds));
 int mark=new[]{10,60,300,900}.FirstOrDefault(v=>left<=v);
 if(mark>0&&(notice42==0||mark<Math.Abs(notice42))){
 string msg="Mantenimiento previsto en "+left+" s"+(protect42?" solo si el servidor esta vacio.":".");Job(async()=>{try{await Rpc("Broadcast "+msg);notice42=mark;EventD(7,msg);}catch{notice42=-mark;throw;}},true);return;}
 if(saveEvery42>0&&now>=nextSave42){nextSave42=now.AddMinutes(saveEvery42);Job(SaveWorld,true);}}
 string Check42(){
 var issues=new List<string>();string[] ids=Meta("Mods").Split(',');
 if(ids.Distinct().Count()!=ids.Length)issues.Add("Mods duplicados. Abre Mods y guarda la lista revisada con ASA detenido.");
 if(!IsPlay())issues.Add("No se detectó Playit. Revisa el agente.");
 if(RconOn()&&pid==0&&System.Net.NetworkInformation.IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners().Any(x=>x.Port==Port()))issues.Add("Puerto TCP de RCON ocupado sin ASA.");
 if(otherDifficulty&&Get("OverrideOfficialDifficulty","0")!="0")issues.Add("Comprueba MaxDifficulty y la dificultad fija en Dificultad.");
 try{var b=Core.Read(gi);double rate=Ini.Number(Ini.Read(b,Ini.G,"BabyMatureSpeedMultiplier","1")),iv=Ini.Number(Ini.Read(b,Ini.G,"BabyCuddleIntervalMultiplier","1"));
 if(480*iv*rate>=2222)issues.Add("Raptor sin tiempo para el primer cuidado. Reduce el intervalo en Crianza.");}catch{issues.Add("Revisa la velocidad y el intervalo de crianza.");}
 if(Dedupe42(Core.Read(gi))!=Core.Read(gi))issues.Add("Crianza con claves repetidas idénticas. Usa Corregir duplicados.");
 return issues.Count==0?"Sin avisos adicionales.":string.Join("\r\n",issues);}

 internal static string Dedupe42(string text){
 var lines=Ini.Rows(text);var drop=new HashSet<int>();
 foreach(var k in new[]{"BabyCuddleIntervalMultiplier","BabyMatureSpeedMultiplier","EggHatchSpeedMultiplier","BabyImprintAmountMultiplier","BabyImprintingStatScaleMultiplier"}){
 var hits=Ini.Find(lines,Ini.G,k);if(hits.Count>1&&hits.Select(i=>lines[i].Trim()).Distinct().Count()==1&&Regex.IsMatch(Ini.Val(lines[hits[0]]),@"^[0-9.]+$"))foreach(int i in hits.Take(hits.Count-1))drop.Add(i);}
 return drop.Count==0?text:string.Join("\r\n",lines.Where((v,i)=>!drop.Contains(i)));}
 void Fix42(){
 Idle();Require(!busy&&signature==Signature()&&!editGoal,"Guarda primero el borrador.");
 string old=Core.Read(gi),clean=Dedupe42(old);Require(old!=clean,"No hay duplicados idénticos de crianza que se puedan quitar.");
 var removed59=Ini.Rows(old).Length-Ini.Rows(clean).Length;if(!Ask("Se retirarán "+removed59+" líneas repetidas idénticas de crianza en Game.ini.\n¿Crear copia de INI y eliminar únicamente las líneas duplicadas idénticas de crianza?"))return;
 Idle();ConfigBackup42();Require(Core.Read(gi)==old,"Game.ini cambió en disco.");Core.Write(gi,clean);LoadSettings();Diagnose();Note("Duplicados de crianza corregidos.");}
}
