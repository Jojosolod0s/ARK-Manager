// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.Win32;
internal static class Session602{
 internal static string FileFor(string key)=>Path.Combine(Storage532.Base,"Panel41",key+"602.txt");
 internal static string Read(string key){try{return Core.Read(FileFor(key));}catch{return "";}}
 internal static void Set(string key,string value){try{if(Read(key)!=value)Core.Write(FileFor(key),value);}catch(Exception e){Data595.Log(e);}}
 internal static string History=>Path.Combine(Data595.Local,"Historial602.txt");
 internal static string[] Events(){try{return File.ReadAllLines(History).Where(s=>s.Length>0).TakeLast(60).Reverse().ToArray();}catch{return Array.Empty<string>();}}
 internal static bool Resume=>Read("Retomar")=="1";
 internal static int Section(string text)=>int.TryParse(text,out int page)&&page>=0&&page<10?page:0;
 internal static void Remember(Server43 p,int page){
 if(page<0||page>=10)return;
 Set("Ultimo",p.Root);Set("Vista",page.ToString());}
 internal static string Safe(string text){
 var s=Manager.Sanitize(text).Split('\n')[0].Trim();
 if(Regex.IsMatch(s,@"(?i)https?://|webhook|contraseña|api.key|password|token|[a-z0-9_-]{45,}"))return "Aviso privado omitido";
 return s.Length>165?s.Substring(0,162)+"…":s;}
 internal static int Clean(string path,DateTime utc){
 if(!Directory.Exists(path))return 0;
 Server43.CheckPath(path);
 var candidates=new List<FileInfo>();
 foreach(var dir in new DirectoryInfo(path).GetDirectories()){
 if(!Guid.TryParseExact(dir.Name,"N",out _)||(dir.Attributes&FileAttributes.ReparsePoint)!=0)continue;
 var items=dir.GetFileSystemInfos();
 if(items.Length==1&&items[0] is FileInfo f&&(f.Attributes&FileAttributes.ReparsePoint)==0&&Regex.IsMatch(f.Name,@"^ARKManager_Setup_\d+\.\d+(\.\d+){0,2}\.exe$"))candidates.Add(f);
 }
 int n=0;foreach(var f in candidates.OrderByDescending(x=>x.LastWriteTimeUtc).Skip(1)){
 if(f.LastWriteTimeUtc>=utc.AddDays(-7))continue;
 try{Server43.CheckPath(f.DirectoryName);f.Delete();n++;Directory.Delete(f.DirectoryName,false);}catch(IOException){}catch(UnauthorizedAccessException){}
 }return n;}
 internal const string RunKey=@"Software\Microsoft\Windows\CurrentVersion\Run";
 internal const string RunName="ARK Manager ASA";
 static string Cmd=>"\""+Environment.ProcessPath+"\" --inicio-windows";
 internal static bool Registered(){using var k=Registry.CurrentUser.OpenSubKey(RunKey);return string.Equals(k?.GetValue(RunName) as string,Cmd,StringComparison.OrdinalIgnoreCase);}
 internal static void Register(bool on){
 using var k=Registry.CurrentUser.CreateSubKey(RunKey);
 if(on)k.SetValue(RunName,Cmd);else if(Registered())k.DeleteValue(RunName,false);}
}
