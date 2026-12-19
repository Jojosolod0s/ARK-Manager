// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;

internal sealed class Steam572{
 [StructLayout(LayoutKind.Sequential)]
 struct Counters{internal ulong reads,writes,other,readBytes,writeBytes,otherBytes;}
 [DllImport("kernel32.dll")]static extern bool GetProcessIoCounters(IntPtr process,out Counters data);
 readonly string[] logs,manifests;
 readonly Dictionary<string,string> tails=new(StringComparer.OrdinalIgnoreCase);
 readonly Dictionary<string,DateTime> original=new(StringComparer.OrdinalIgnoreCase);
 readonly string dir;
 DateTime lastMsg=DateTime.MinValue;
 string progress="",lastManifest="",lastOutput="";
 internal Transfer58 transfer=new(); double? ratio;
 internal string phase="Esperando información de SteamCMD";
 internal Steam572(string steam,string game,string folder){
   dir=folder;
   logs=new[]{steam,game}.SelectMany(x=>new[]{"content_log.txt","console_log.txt","bootstrap_log.txt"}.Select(n=>Path.Combine(x,"logs",n))).ToArray();
   manifests=new[]{game,steam}.Select(x=>Path.Combine(x,"steamapps","appmanifest_2430930.acf")).ToArray();
   foreach(var f in logs)tails[f]=Feed54.Tail(f);
   foreach(var f in manifests)original[f]=Stamp(f);
   lastOutput=Feed54.Tail(Feed54.FileName(dir,1));
 }
 static DateTime Stamp(string f){try{return File.GetLastWriteTimeUtc(f);}catch{return DateTime.MinValue;}}
 static string Size(ulong b)=>b>=1073741824?(b/1073741824d).ToString("0.00")+" GiB":(b/1048576d).ToString("0.0")+" MiB";
 internal static (double? percent,string label) Manifest(string data){
   ulong Field(string key){
     var m=Regex.Match(data,"\""+key+"\"\\s+\"(\\d+)\"",RegexOptions.IgnoreCase);
     return ulong.TryParse(m.Groups[1].Value,out var value)?value:0;
   }
   if(Field("appid")!=2430930)return (null,"");
   var total=Field("BytesToDownload");var got=Field("BytesDownloaded");
   if(total==0||got>total)return (null,"");
   return Format(got,total);
 }
 static (double? percent,string label) Format(ulong got,ulong total){
   if(total==0||got>total)return (null,"");
   var pct=100d*got/total;
   return (pct,"Descarga "+pct.ToString("0.0")+" % · "+Size(got)+" de "+Size(total));
 }
 internal static (double? percent,string label) FromLine(string line){
   var match=Regex.Match(line,@"(?i)update state[^\r\n]*downloading[^\r\n]*\(\s*(\d+)\s*/\s*(\d+)\s*\)");
   if(match.Success && ulong.TryParse(match.Groups[1].Value,out var got)&&ulong.TryParse(match.Groups[2].Value,out var total))return Format(got,total);
   return (null,"");
 }
 internal static string Event(string line){
   if(Regex.IsMatch(line,@"(?i)://|password|token|secret|auth|login|command line|user(name)?\s*[=:]"))return "";
   if(!Regex.IsMatch(line,@"(?i)AppID\s*[:=]?\s*2430930\b|\bupdate state\b|\bdownload rate\b|\bcurrent download rate\b|\bupdate complete, launching|\bdownloading update|\bapp ['""]?2430930\b"))return "";
   if(Regex.IsMatch(line,@"(?i)appid\s*[:=]?\s*(?!2430930\b)\d+"))return "";
   return Feed54.Clean(line.Trim());
 }
 internal DateTime? suspended;
 internal bool Suspended581=>suspended.HasValue;
 internal bool Due581(DateTime now)=>suspended.HasValue&&(now-suspended.Value).TotalSeconds>=60;
 internal void Observe581(string line,DateTime now){
 var l=line.ToLowerInvariant();
 if(l.Contains("[panel]")||l.Contains("[steam]")||l.Contains("[asa]"))return;
 if(l.Contains("result suspended")&&l.Contains("2430930")){
 suspended??=now;phase="Suspendido por Steam · esperando reanudación";ratio=null;progress="";return;}
 string next=l.Contains("success!")&&l.Contains("2430930")||l.Contains("result no error")?"Finalizando":
 l.Contains("verifying")||l.Contains("validating")?"Verificando archivos":
 l.Contains("preallocat")?"Reservando espacio":l.Contains("committing")?"Aplicando archivos":
 l.Contains("downloading")?"Descargando":"";
 if(next=="")return;
 suspended=null;phase=next;if(next!="Descargando"){ratio=null;progress="";}
 }
 internal void Sample(DateTime now,string activity,bool final=false){
   var output=Feed54.Tail(Feed54.FileName(dir,1));
   if(output!=""&&output!=lastOutput){
     foreach(var line in Feed54.Delta(lastOutput,output).Split('\n')){
       Observe581(line,now);transfer.Add(line,now);var pair=FromLine(line);if(pair.percent!=null){ratio=pair.percent;progress=pair.label;}
     }
     lastOutput=output;
   }
   foreach(var file in logs){
     var text=Feed54.Tail(file);
     if(text.Length==0||text==tails[file])continue;
     var extra=Feed54.Delta(tails[file],text);tails[file]=text;
     foreach(var line in extra.Split('\n').Select(Event).Where(x=>x!="").TakeLast(16)){
       Feed54.Write(dir,1,"[Steam] "+line);
       transfer.Add(line,now);var dl=FromLine(line);if(dl.percent!=null){ratio=dl.percent;progress=dl.label;}
       Observe581(line,now);var lower=line.ToLowerInvariant();
       if(lower.Contains("verifying")||lower.Contains("validating"))phase="Verificando archivos";
       else if(lower.Contains("preallocat"))phase="Reservando espacio";
       else if(lower.Contains("committing"))phase="Aplicando archivos";
       else if(lower.Contains("downloading"))phase="Descargando";
     }
   }
   foreach(var f in manifests.OrderByDescending(Stamp)){
     if(Stamp(f)==original[f])continue;
     var data58=Feed54.Tail(f);var pair=Manifest(data58);
     if(pair.percent==null||Suspended581||phase=="Finalizando")continue;
     if(pair.percent>=100){if(phase=="Descargando"||phase.StartsWith("Esperando"))phase="Transferencia completa · esperando confirmación";continue;}
     if(phase=="Verificando archivos"||phase=="Aplicando archivos")continue;
     if(lastManifest==pair.label)break;
     transfer.Add(data58,now);lastManifest=pair.label;ratio=pair.percent;
     if(progress!=pair.label){progress=pair.label;Feed54.Write(dir,1,"[ASA] "+progress);}
     break;
   }
   if(ratio>=100){ratio=null;progress="";phase="Transferencia completa · esperando confirmación";}
   if(!final&&(now-lastMsg).TotalSeconds>=10){
     lastMsg=now;Feed54.Write(dir,1,"[panel] SteamCMD activo · "+activity);
   }
 }
 internal string Status(string activity)=> (progress==""?phase:progress)+"   /   "+activity;
 internal double? Percent=>ratio;
 internal static string Activity(Process proc){
   string elapsed=(DateTime.Now-proc.StartTime).ToString(@"hh\:mm\:ss");
   try{if(OperatingSystem.IsWindows()&&GetProcessIoCounters(proc.Handle,out var data))
     return elapsed+" · E/S del proceso · lectura "+Size(data.readBytes)+" · escritura "+Size(data.writeBytes);}
   catch{}
   return elapsed+" · Proceso en ejecución";
 }
}
partial class Manager{
 internal volatile string SteamStatus572="";
 internal volatile int SteamRatio572=-1;
 internal async Task WaitSteam572(Process proc,Steam572 observer){
   proc59=proc;SteamStatus572="Iniciando SteamCMD";SteamRatio572=-1;
   try{
     await Task.Run(()=>{
       bool warning=false,asked=false;
       while(!proc.WaitForExit(1000)){
         try{
           var io=Steam572.Activity(proc);observer.Sample(DateTime.UtcNow,io);
           if(!cancel59.Requested&&!asked&&observer.Due581(DateTime.UtcNow)){
             asked=true;
             if(proc.StartInfo.RedirectStandardInput){
               Feed54.Write(LogDir54,1,"[panel] Suspensión prolongada. Solicitando salida normal de SteamCMD.");
               proc.StandardInput.WriteLine("quit");proc.StandardInput.Close();
             }
           }
           speed58=observer.Suspended581?(asked?"Sin confirmación de ASA · revisa SteamCMD":"Si continúa suspendido durante 60 s se solicitará la salida en modo integrado"):observer.Percent.HasValue?observer.transfer.Speed(DateTime.UtcNow):"";SteamStatus572=observer.Status(io);SteamRatio572=observer.Percent is double pct?(int)Math.Floor(pct*10):-1;
         }catch(Exception){if(!warning&&!proc.HasExited){warning=true;Feed54.Write(LogDir54,1,"[panel] Lectura parcial de SteamCMD. Se reintentará.");}}
       }
       proc.WaitForExit();
       try{observer.Sample(DateTime.UtcNow,"",true);}catch{}
       cancel59.Token.ThrowIfCancellationRequested();if(observer.Suspended581&&proc.ExitCode!=7)throw new IOException("Steam suspendió la operación de ASA. Reintenta desde el centro de descargas.");
     });
   cancel59.Token.ThrowIfCancellationRequested();}finally{proc59=null;SteamStatus572="";SteamRatio572=-1;}
 }
}
