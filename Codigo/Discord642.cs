// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;

internal sealed record Map642(string Map,string Name,string State,bool Live,bool Ready,int? Players,int? Slots,string Names,string Link,bool Member){
 internal static string Clean(string value,int length=90){
  var s=Regex.Replace(value??"", @"[\p{Cc}\p{Cf}]+"," ").Replace("`","ʼ").Replace("*","∗").Replace("@","＠").Replace("<","‹").Replace(">","›").Replace("|","¦").Trim();
  if(s.Length<=length)return s;
  return s.Substring(0,char.IsHighSurrogate(s[length-1])?length-1:length)+"…";
 }
 internal string Section(bool mixed,bool compact){
  var icon=Ready?"🟢":Live?"🟠":"🔴";
  var line=icon+" **"+Clean(Map)+"**"+(mixed?(Member?" · 🔗 Clúster":" · Independiente"):"");
  line+="\n**Servidor:** "+Clean(Name)+"\n**Estado:** "+State+"\n**Jugadores:** "+(Players?.ToString()??"—")+"/"+(Slots?.ToString()??"—");
  if(!compact&&Live&&Players>0&&!string.IsNullOrWhiteSpace(Names))line+="\n**Conectados:** "+Clean(Names,300);
  return line+(Ready&&Live?Link:"");
 }
 internal static string Body(Map642[] maps,string cluster){
  var live=maps.Count(m=>m.Live);var ready=maps.Count(m=>m.Ready);
  var color=live==0?0xE36570:ready==maps.Length?0x34C989:0xEBA83F;
  var count=maps.Any(m=>m.Players==null)?"—":maps.Sum(m=>m.Players??0).ToString();
  var slots=maps.Any(m=>m.Slots==null)?"—":maps.Sum(m=>m.Slots??0).ToString();
  bool grouped=maps.Any(m=>m.Member),mixed=grouped&&maps.Any(m=>!m.Member);
  var title=(grouped?"🔗 **"+Clean(cluster)+"**\n":"")+$"**{live}/{maps.Length} servidores activos**   ·   👥 **{count}/{slots} jugadores**";
  var sorted=maps.OrderByDescending(m=>m.Ready).ThenByDescending(m=>m.Live).ToArray();
  var text=title;
  foreach(var compact in new[]{false,true}){
   text=title;int shown=0;
   foreach(var map in sorted){
    var section="\n\n━━━━━━━━━━━━━━━━━━\n"+map.Section(mixed,compact);
    if(text.Length+section.Length>4030)break;
    text+=section;shown++;
   }
   if(shown==maps.Length)break;
   text+="\n… "+(maps.Length-shown)+" mapas adicionales";
  }
  return JsonSerializer.Serialize(new{allowed_mentions=new{parse=Array.Empty<string>()},embeds=new[]{new{
   title="🌐 ARK Survival Ascended",description=text,color,
   footer=new{text="ARK Manager 6.4.5 · Cada 30 s · Última actualización"},
   timestamp=DateTime.UtcNow.ToString("O")
  }}});
 }
}
