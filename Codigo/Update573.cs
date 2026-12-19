// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Threading.Tasks;
using System.Linq;
using System.Net.Http;
using System.IO.Compression;

internal static class Install573 {
 internal static async Task<int> Start(bool fresh,string game,Func<string,Task<int>> run,Func<Task> settle,bool validate=true){
   if(fresh){
     int init=await run("+quit");
     if(init!=0&&init!=7)throw new IOException("SteamCMD no completó su preparación. Código "+init+". Revisa Consola → SteamCMD.");
     await settle();
   }
   string args="+@ShutdownOnFailedCommand 1 +@NoPromptForPassword 1 +force_install_dir \""+game+"\" +login anonymous +app_update 2430930"+(validate?" validate":"")+" +quit";
   int result=await run(args);
   if(result!=7)return result;
   await settle();
   return await run(args);
 }
 internal static async Task Download(string exe,System.Threading.CancellationToken token){
   var temp=exe+"."+Guid.NewGuid().ToString("N");
   try{
     using var client=new HttpClient{Timeout=TimeSpan.FromMinutes(3)};
     using var data=await client.GetStreamAsync("https://steamcdn-a.akamaihd.net/client/installer/steamcmd.zip",token);
     using var archive=new ZipArchive(data,ZipArchiveMode.Read);
     var entry=archive.Entries.FirstOrDefault(x=>x.Name.Equals("steamcmd.exe",StringComparison.OrdinalIgnoreCase));
     if(entry==null||entry.Length==0)throw new IOException("El ZIP de SteamCMD no contiene el ejecutable.");
     using(var input=entry.Open())using(var file=File.Create(temp))await input.CopyToAsync(file,token);token.ThrowIfCancellationRequested();
     File.Move(temp,exe);
   }finally{if(File.Exists(temp))File.Delete(temp);}
 }
}
partial class Manager{
 async Task InstallASA573(string cmd,bool validate){
   void Line(string s){message58=s;speed58="";Feed54.Write(LogDir54,1,"[panel] "+s);Note(s);}
   bool fresh=!File.Exists(cmd);
   if(fresh){Line("Descargando SteamCMD…");await Install573.Download(cmd,cancel59.Token);}
   async Task Settle(){
     Line("Esperando a que SteamCMD termine de actualizarse. ASA continuará automáticamente.");
     int quiet=0;
     for(int i=0;i<240;i++){
       await Task.Delay(500,cancel59.Token);
       if(Active("steamcmd")||!File.Exists(cmd)){quiet=0;continue;}
       if(++quiet>=5)return;
     }
     throw new IOException("SteamCMD sigue ocupado o falta su ejecutable. No se inició otro proceso.");
   }
   async Task<int> RunStep(string args){
     cancel59.Token.ThrowIfCancellationRequested();Idle();bool init=args=="+quit";
     Line(init?"Preparando SteamCMD por primera vez…":validate?"Validando ASA":"Instalando o actualizando ASA");
     var observer=new Steam572(steam,game,LogDir54);
     using var proc=Run(cmd,args);
     await WaitSteam572(proc,observer);
     if(proc.ExitCode!=0)Feed54.Write(LogDir54,1,"[panel] Salida de SteamCMD · código "+proc.ExitCode);
     return proc.ExitCode;
   }
   var code=await Install573.Start(fresh,game,RunStep,Settle,validate);
   Require(code==0&&File.Exists(exe),"Instalación de ASA sin confirmar. Código "+code+". Revisa Consola → SteamCMD.");
   Line(validate?"Validación de ASA completada.":"Actualización de ASA completada.");
 }
}
