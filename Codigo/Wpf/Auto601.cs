// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Text.Json;
using System.Security.Cryptography;
using static Ui51;
static partial class Shell52{
 internal static bool Close601(){
 if(exits.Count>0||switchFrom551!=null||ending||stack.Count==0||stack.Last().model.Owner!=null)return false;
 Exit56();return ending;
 }
}
static partial class Update60{
 internal const string Default="Jojosolod0s/ARK-Manager";
 internal static Button badge;
 static string delay=>Path.Combine(Data595.Local,"Posponer601.txt");
 static string preference=>Path.Combine(Data595.Local,"Inicio601.txt");
 internal static string Source()=>Default;
 static string pending,expected,latest="",savedRepo="",cached="";
 static int revision;
 static void Indicator(string tag){
 if(badge==null)return;
 latest=tag;badge.Visibility=tag==""?Visibility.Collapsed:Visibility.Visible;
 badge.ToolTip="Actualización disponible · "+tag;badge.Foreground=Ink(cyan);}
 internal static bool Snoozed(string record,string repo,string tag,long now){
 var parts=record.Split('|');return parts.Length==3&&parts[0]==repo&&parts[1]==tag&&long.TryParse(parts[2],out var until)&&until>now;}
 internal static string Notes(string json){
 using var doc=JsonDocument.Parse(json);if(doc.RootElement.TryGetProperty("body",out var body)&&body.ValueKind==JsonValueKind.String){
 string text=body.GetString().Trim();if(text!="")return text.Length<=12000?text:text.Substring(0,12000)+"…";}return "Sin notas de publicación.";}
 internal static async void Startup(){
 try{
 if(Core.Read(preference)=="off")return;
 var id=Source();int start=revision;
 using var c=new HttpClient{Timeout=TimeSpan.FromSeconds(15),MaxResponseContentBufferSize=4194304};
 c.DefaultRequestHeaders.UserAgent.ParseAdd("ARKManager/6.0.3");
 var json=await c.GetStringAsync("https://api.github.com/repos/"+id+"/releases/latest");
 var r=Read(json);Session602.Set("Consulta",DateTime.Now.ToString("dd/MM/yyyy HH:mm"));if(start!=revision||id!=Source()||!Newer(r.tag))return;
 savedRepo=id;cached=json;
 if(Snoozed(Core.Read(delay),id,r.tag,DateTime.UtcNow.Ticks))return;
 Indicator(r.tag);Shell52.Notify55("ARK Manager "+r.tag+" disponible · pulsa el icono de actualización");
 }catch(Exception ex){Data595.Log(ex);}
 }
 static bool Busy(){
 foreach(var name in new[]{"ArkAscendedServer","steamcmd"})foreach(var p in Process.GetProcessesByName(name))using(p){if(!p.HasExited)return true;}return false;}
 internal static bool ValidFile(string path,string hash){
 using var f=File.OpenRead(path);return Convert.ToHexString(SHA256.HashData(f)).Equals(hash,StringComparison.OrdinalIgnoreCase);}
 internal static void Launch(){
 if(pending==null)return;
 if(!ValidFile(pending,expected))throw new IOException("El instalador cambió. No se ejecutó.");
 var info=new ProcessStartInfo(pending){UseShellExecute=true,WorkingDirectory=Path.GetDirectoryName(pending)};
 info.Arguments="--actualizar "+Environment.ProcessId;Process.Start(info);}
}
