// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
internal static class Palette552 {
 internal static string Digits(string input)=>(input??"").Trim().Replace("#","").Trim().ToUpperInvariant();
 internal static string Hex(string input){
 var d=Digits(input);
 if(!Regex.IsMatch(d,@"\A[0-9A-F]{6}\z"))throw new ArgumentException("Escribe seis dígitos hexadecimales, por ejemplo 42C6FF.");
 return "#"+d;}
 static int Channel(string hex,int i)=>Convert.ToInt32(hex.Substring(1+i*2,2),16);
 internal static string Blend(string a,string b,double t)=>"#"+string.Concat(Enumerable.Range(0,3).Select(i=>((int)Math.Round(Channel(a,i)*(1-t)+Channel(b,i)*t)).ToString("X2")));
 static double Light(string color){
 double L(int i){double x=Channel(color,i)/255d;return x<=.04045?x/12.92:Math.Pow((x+.055)/1.055,2.4);}
 return .2126*L(0)+.7152*L(1)+.0722*L(2);}
 internal static string Map(string key,int theme,string accent){
 string Base(string graphite,string navy,string black)=>theme==1?navy:theme==2?black:theme==3?Blend(navy,"#136452",.24):theme==4?Blend(navy,"#743F89",.24):graphite;
 var bg=Base("#24252A","#10141D","#000000");
 var card=Base("#2B2D35","#191F2A","#101010");
 var field=Base("#202126","#111822","#080808");
 var readable=Light(accent)<.30?Blend(accent,"#FFFFFF",.57):accent;
 return key switch{
 "#26B7FC" or "#179FE0" or "#32BAF7" or "#32BDFC" or "#32BDF9" or "@action"=>accent,
 "#071E2E" or "#102231" or "@contrast"=>Light(accent)>.179?"#000000":"#FFFFFF",
 "#42C6FF" or "#41C2FF" or "#43C6FF" or "#50CDFF" or "#59C5FA" or "#62D4FF" or "#7BCDF2" or "#76D6FF" or "#B9C6D4" or "#7CB7FF"=>readable,
 "#22485D" or "#243D50" or "#253C4D" or "#253D4D" or "#253E4E" or "#213748" or "#223B49"=>Blend(field,readable,.26),
 "#334555" or "#353942"=>Blend(card,readable,.17),
 "#576372"=>Blend(field,readable,.75),
 "#545966"=>Blend(field,"#CBD4E3",.32),
 "#202125" or "#191B20" or "#24252A" or "#1D2027"=>bg,
 "#1D1F25" or "#1E2026" or "#202126" or "#212227" or "#212329" or "#171A20" or "#151923" or "#1F2026" or "#1F2027"=>field,
 "#25262D" or "#18222F" or "#24262E" or "#2B2C32" or "#2B2D35" or "#23252C" or "#20242C"=>card,
 "#363840" or "#33353E"=>Blend(card,readable,.085),
 "#36657B" or "#456171"=>Blend(bg,readable,.52),
 "#3C4048" or "#3D3E46" or "#404149" or "#42444E" or "#42444F" or "#444955" or "#464B58" or "#41424C" or "#393B44" or "#393C48" or "#3A3E49" or "#3B3C45" or "#41434A" or "#445363"=>Blend(card,readable,.22),
 _=>key};}
 internal static int First(bool start,int section)=>start?5:section>=0&&section<10?section:0;
}
