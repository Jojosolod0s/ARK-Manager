// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.Globalization;
using System.Collections.Generic;
static class Rules56{
 internal static bool More(bool disposed,int remaining)=>disposed&&remaining>0;
 internal static int[] Pins(string value){
 var items=value.Split(',').Select(x=>int.TryParse(x,out int n)?n:-1).Where(x=>x>=0&&x<14).Distinct().Take(3).ToArray();
 return items.Length==0?new[]{5,6,7}:items;}
 internal static double Estimate(IEnumerable<string> values){
 var times=values.Select(x=>int.TryParse(x,out int sec)?sec:0).Where(x=>x>=1&&x<=7200).TakeLast(5).OrderBy(x=>x).ToArray();
 return times.Length==0?0:(times[(times.Length-1)/2]+times[times.Length/2])/2.0;}
 internal static bool Rate(string value)=>decimal.TryParse(value.Trim().Replace(',','.'),NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out var n)&&n>0&&n<=1000000;
 internal static int Stage(string phase,bool live,bool ready)=>!live?0:ready?4:phase=="Esperando anuncio de ASA"?3:phase=="Cargando el mundo"?2:1;
}
