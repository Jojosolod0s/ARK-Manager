// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Globalization;

public static class Ini {
 public const string G="/Script/ShooterGame.ShooterGameMode",S="ServerSettings";
 public static string NL(string x){return x.Replace("\r\n","\n").Replace("\r","\n").Replace("\n","\r\n");}
 public static bool Eq(string x,string y){return string.Equals(x,y,StringComparison.OrdinalIgnoreCase);}
 public static bool IsHeader(string s){return s.TrimStart().StartsWith("[");}
 public static string Key(string s){int p=s.IndexOf('=');return p<1?"":s.Substring(0,p).Trim();}
 public static string Val(string s){return Regex.Replace(s.Substring(s.IndexOf('=')+1).Trim(),@"\s+[;#].*$","");}
 public static List<int> Find(string[] lines,string sec,string key){
 bool inside=false;var hits=new List<int>();for(int i=0;i<lines.Length;i++){
 string l=lines[i];if(IsHeader(l))inside=Eq(l.Trim(),"["+sec+"]");else if(inside&&Eq(Key(l),key))hits.Add(i);}
 return hits;}
 public static string[] Rows(string s){return NL(s).Split(new[]{"\r\n"},StringSplitOptions.None);}
 public static string Read(string s,string sec,string k,string d=""){
 var lines=Rows(s);var hits=Find(lines,sec,k);return hits.Count==0?d:Val(lines[hits.Last()]);}
 public static string Change(string text,string sec,string key,string value,bool append=false){
 var rows=Rows(text);var hits=Find(rows,sec,key);var list=rows.ToList();
 if(!append&&hits.Count>0){
 int idx=hits.Last();string old=list[idx];var comment=Regex.Match(old,@"\s+[;#].*$").Value;
 if(value==null)list.RemoveAt(idx);else list[idx]=old.Substring(0,old.IndexOf('=')+1)+value+comment;
 }else if(value!=null){
 int start=Array.FindLastIndex(rows,s=>Eq(s.Trim(),"["+sec+"]"));
 if(start<0){if(list.Last()!="")list.Add("");list.Add("["+sec+"]");list.Add(key+"="+value);list.Add("");}
 else{int i=start+1;while(i<list.Count&&!IsHeader(list[i]))i++;while(i>start+1&&list[i-1].Trim()=="")i--;list.Insert(i,key+"="+value);}}
 return string.Join("\r\n",list);}
 public static string ReplaceList(string s,string k,params string[] vals){
 var rows=Rows(s);var hits=Find(rows,G,k);foreach(var i in hits)if(!Balanced(Val(rows[i])))throw new Exception("La regla ocupa varias líneas. Edítala en Game.ini.");
 var l=rows.ToList();for(int i=hits.Count-1;i>=0;i--)l.RemoveAt(hits[i]);
 if(hits.Count>0){l.InsertRange(hits[0],vals.Select(v=>k+"="+v));return string.Join("\r\n",l);}
 if(vals.Length==0)return s;
 var result=Change(s,G,k,string.Join("\r\n"+k+"=",vals),true);return result;}
 public static bool Balanced(string s){int n=0;bool quote=false;foreach(char c in s){if(c=='"')quote=!quote;else if(!quote){if(c=='(')n++;if(c==')')n--;if(n<0)return false;}}return !quote&&n==0;}
 public static string Check(string text){
 var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);var warnings=new List<string>();string section="";int i=0;
 foreach(string row in Rows(text)){
 i++;string s=row.Trim();if(s==""||s.StartsWith(";")||s.StartsWith("#")||s.StartsWith("//"))continue;
 if(IsHeader(s)){section=s;if(!s.EndsWith("]")||s.Length<3)warnings.Add(i+"   Revisa la cabecera.");continue;}
 var k=Key(s);if(k==""||section==""){warnings.Add(i+"   Línea sin sección o sin clave.");continue;}
 if(!Balanced(Val(s)))warnings.Add(i+"   Revisa paréntesis o comillas.");
 if(k.StartsWith("+")||k.StartsWith("-")||k.StartsWith("!")||k.StartsWith("."))continue;
 bool many=Regex.IsMatch(k,@"^(OverridePlayerLevelEngramPoints|OverrideNamedEngramEntries|NPCReplacements|ConfigOverride|ConfigAdd|ConfigSubtract|EngramEntryAutoUnlocks|DinoSpawnWeightMultipliers|HarvestResourceItemAmountClassMultipliers|LevelExperienceRampOverrides|PreventBreedingForClassNames|PreventTransferForClassNames|Paths)",RegexOptions.IgnoreCase);
 if(!many&&!seen.Add(section+"."+k))warnings.Add(i+"   Posible duplicado de "+k+".");
 }return string.Join("\r\n",warnings.Take(80));}
 public static string Diff(string a,string b){
 if(NL(a)==NL(b))return "";
 var aa=Rows(a);var bb=Rows(b);int i=0,j=0;var output=new StringBuilder();
 while(i<aa.Length||j<bb.Length){
 if(i<aa.Length&&j<bb.Length&&aa[i]==bb[j]){i++;j++;continue;}
 int f=i<aa.Length?Array.IndexOf(bb,aa[i],j,Math.Min(30,bb.Length-j)):-1;
 int g=j<bb.Length?Array.IndexOf(aa,bb[j],i,Math.Min(30,aa.Length-i)):-1;
 bool del=i<aa.Length&&(f<0||g>=0&&g-i<=f-j),add=j<bb.Length&&(g<0||f>=0&&f-j<=g-i);
 if(del){output.AppendLine("- "+(i+1)+"   "+Redact(aa[i]));i++;}
 if(add){output.AppendLine("+ "+(j+1)+"   "+Redact(bb[j]));j++;}
 if(output.Length>150000){output.AppendLine("Vista abreviada. Revisa el INI completo.");break;}
 }return output.ToString();}
 static string Redact(string line){return Regex.IsMatch(Key(line),"password|secret|token|apikey",RegexOptions.IgnoreCase)?Key(line)+"=••••••":line;}
 public static void Save(string[] files,string[] old,string[] values,string history,Action idle){
 idle();var indexes=Enumerable.Range(0,files.Length).Where(i=>NL(old[i])!=NL(values[i])).ToArray();if(indexes.Length==0)return;
 for(int i=0;i<files.Length;i++)if(NL(Core.Read(files[i]))!=NL(old[i]))throw new IOException("Otro proceso modificó "+Path.GetFileName(files[i])+". Recarga y compara antes de guardar.");
 var snap=Path.Combine(history,DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+"-"+Guid.NewGuid().ToString("N").Substring(0,5));
 Directory.CreateDirectory(snap);
 foreach(var f in files){string copy=Path.Combine(snap,Path.GetFileName(f));if(File.Exists(f))File.Copy(f,copy);else File.WriteAllText(copy,"");}
 File.WriteAllText(Path.Combine(snap,"ok"),"3");
 var done=new List<int>();try{
 foreach(int i in indexes){idle();if(Core.Read(files[i])!=old[i]&&NL(Core.Read(files[i]))!=NL(old[i]))throw new IOException("Cambios externos. Recarga.");
 Core.Write(files[i],NL(values[i]));done.Add(i);}
 }catch{foreach(int i in done)File.Copy(Path.Combine(snap,Path.GetFileName(files[i])),files[i],true);throw;}}
 public static double Number(string v,bool zero=false){
 double x;if(!double.TryParse(v.Trim().Replace(',','.'),NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out x)||x<0||(!zero&&x==0)||x>2147483647||double.IsNaN(x))throw new Exception(zero?"Usa un número igual o mayor que cero.":"Usa un número positivo.");return x;}
 public static string N(double x){return x.ToString("0.############",CultureInfo.InvariantCulture);}
 public static string Curve(string s){
 var v=s.Split(new[]{',',';',' ','\t','\r','\n'},StringSplitOptions.RemoveEmptyEntries);int last=-1;
 if(v.Length<2)throw new Exception("Introduce al menos dos valores de XP acumulada.");
 for(int i=0;i<v.Length;i++){int n;if(!int.TryParse(v[i],out n)||n<=last)throw new Exception("XP acumulada creciente. Revisa el índice "+i+".");last=n;v[i]="ExperiencePointsForLevel["+i+"]="+n;}
 return "("+string.Join(",",v)+")";}
 public static string Calculate(double baseHours,double mature,double interval,double amount){
 double h=baseHours/mature,period=8*interval;double possible=Math.Floor(h/period+1e-9);
 double required=Math.Ceiling(possible/amount);
 return "Maduración estimada   "+N(Math.Round(h,3))+" h      •      Cuidado cada "+N(Math.Round(period*60,2))+" min\r\n"+
 (possible<1?"No hay tiempo para un cuidado. Reduce el intervalo.":"Cuidados teóricos: "+possible+"     /     Para 100 %: ≈ "+required+"\r\n"+(required*period>=h-1e-9?"Sin margen para terminar. Reduce el intervalo o aumenta la cantidad.":"Margen estimado: "+N(Math.Round((h-required*period)*60,2))+" minutos."));}
 public const string OffsetWarning="DifficultyOffset supera 1. ASA podría limitarlo o ignorarlo. Para fijar el nivel usa la calculadora con factor 1. ¿Conservar el valor manual?";
 public static bool Large(string v){
 decimal x;return decimal.TryParse(v.Trim().Replace(',','.'),NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out x)&&x>1;}
 public static string FixedFor(int max){
 if(max<1||max>30000000)throw new ArgumentException("Elige un nivel entero positivo dentro del rango del panel.");
 return (max/30m).ToString("0.########",CultureInfo.InvariantCulture);}
 public static double Estimate(string map,double offset,double fixedValue){
 if(fixedValue>0)return fixedValue*30;
 if(offset>1)return double.NaN;
 double d;
 switch(map.Trim().ToLowerInvariant()){
 case "theisland_wp":case "scorchedearth_wp":case "aberration_wp":case "gen2_wp":d=4;break;
 case "thecenter_wp":case "extinction_wp":case "ragnarok_wp":case "valguero_wp":case "genesis_wp":d=5;break;
 default:return double.NaN;}
 return 30*(offset*(d-0.5)+0.5);}
}
