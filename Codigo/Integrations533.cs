// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
partial class Manager{
 internal static string Role533(string raw){
 string id=(raw??"").Trim();
 if(id.StartsWith("<@&")&&id.EndsWith(">"))id=id.Substring(3,id.Length-4);
 Require(id==""||SnowD(id),"ID de rol inválido. Pega los 15 a 20 dígitos del ID de rol de Discord o su mención.");
 return id;}
 internal static string Hook533(string raw){
 string s=(raw??"").Trim().TrimEnd('/');
 s=Regex.Replace(s,@"\Ahttps://(?:(?:canary|ptb)\.)?discord(?:app)?\.com/api/(?:v[0-9]+/)?webhooks/","https://discord.com/api/webhooks/",RegexOptions.IgnoreCase);
 Require(s==""||ValidHook42(s),"Webhook inválido. Copia la URL completa desde Discord, sin parámetros. No uses la URL del canal.");
 return s;}
 internal static string Save533(string file,string url,string key,string role,string flags,bool board,bool invite,bool roster,bool names,Func<string,bool,string> protect){
 Require(Regex.IsMatch(flags,@"\A[01]{10}\z"),"Revisa los avisos individuales.");
 var values=new Dictionary<string,string>{{"Events",flags},{"Board",board.ToString()},{"Join",invite.ToString()},{"Roster",roster.ToString()},{"Names",names.ToString()},{"Role",role}};
 string prior=Core.Read(file);
 string d=Core.Set(prior,"Ops","Hook",url==""?"":protect(url,true));
 d=Core.Set(d,"Ops","Key",key==""?"":protect(key,true));
 foreach(var kv in values)d=Core.Set(d,"Discord",kv.Key,kv.Value);
 void Check(string data){
 string read(string k){var v=Core.Get(data,"Ops",k);return v==""?"":protect(v,false);}
 if(read("Hook")!=url||read("Key")!=key||values.Any(pair=>Core.Get(data,"Discord",pair.Key)!=pair.Value))throw new IOException("No se pudieron verificar los datos de Integraciones.");}
 Check(d);Core.Write(file,d);
 var saved=Core.Read(file);Check(saved);return saved;}
}
