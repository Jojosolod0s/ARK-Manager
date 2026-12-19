// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Text.RegularExpressions;
internal sealed class Transfer58{
 ulong previous,total; DateTime at,last; double rate;
 internal static (ulong got,ulong total) Read(string data){
 var m=Regex.Match(data,@"(?i)update state[^\r\n]*downloading[^\r\n]*\(\s*(\d+)\s*/\s*(\d+)\s*\)");
 string Field(string k)=>Regex.Match(data,"\""+k+"\"\\s+\"(\\d+)\"").Groups[1].Value;
 if(!m.Success&&Field("appid")!="2430930")return default;
 if(ulong.TryParse(m.Success?m.Groups[1].Value:Field("BytesDownloaded"),out var g)&&ulong.TryParse(m.Success?m.Groups[2].Value:Field("BytesToDownload"),out var t)&&t>0&&g<=t)return(g,t);
 return default;
 }
 internal void Add(string data,DateTime now){
 var (g,t)=Read(data);if(t==0)return;
 if(t!=total||g<previous){rate=0;previous=g;total=t;at=now;return;}
 if(g<=previous||now<=at)return;
 var current=(g-previous)/(now-at).TotalSeconds;
 rate=rate==0?current:.65*rate+.35*current;last=at=now;previous=g;
 }
 internal string Speed(DateTime now){
 if(rate<=0||previous>=total||(now-last).TotalSeconds>15)return "Esperando muestras de descarga";
 var seconds=Math.Ceiling((total-previous)/rate);
 return (rate/1e6).ToString("0.00")+" MB/s   ·   "+(seconds>86400?"Más de un día":TimeSpan.FromSeconds(seconds).ToString(@"hh\:mm\:ss")+" restantes (estimado)");
 }
 internal static long Free(string folder){try{return new DriveInfo(Path.GetPathRoot(Path.GetFullPath(folder))).AvailableFreeSpace;}catch{return -1;}}
 internal static string Space(long bytes)=>bytes<0?"Espacio sin verificar":(bytes/1073741824d).ToString("0.0")+" GiB libres";
}
