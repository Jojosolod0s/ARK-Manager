// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Net.Http;
using static Ui51;

internal sealed class Expiry645 {
 public bool Enabled{get;set;}
 public int[] Seconds{get;set;}=new[]{120,60,300,120,0,30,30,300,60,600};
 internal static string PathFor(string folder)=>Path.Combine(folder,"Expiry645.json");
 internal static Expiry645 Read(string folder){
  var s=Core.Read(PathFor(folder));
  var x=s==""?new Expiry645():JsonSerializer.Deserialize<Expiry645>(s);
  if(x?.Seconds?.Length!=10||x.Seconds.Any(t=>t<0||t>604800))throw new IOException("Revisa Expiry645.json.");
  return x;
 }
 internal static int Delay(string folder,int kind,bool card,bool test){
  if(card||test||kind<0||kind>=10)return 0;
  try{var x=Read(folder);return x.Enabled?x.Seconds[kind]:0;}catch{return 0;}
 }
 internal static readonly int[] Times={0,15,30,60,120,300,600,1800,3600};
 internal static readonly string[] Labels={"Nunca","15 segundos","30 segundos","1 minuto","2 minutos","5 minutos","10 minutos","30 minutos","1 hora","Personalizado"};
 internal static int Parse(int i,string raw){
  if(i>=0&&i<Times.Length)return Times[i];
  if(int.TryParse(raw,out var n)&&n>=1&&n<=604800)return n;
  throw new IOException("Introduce entre 1 y 604800 segundos.");
 }
}
partial class Manager {
 void EditExpiry645(){
  var options=Expiry645.Read(local41);bool done=false;
  var enabled=new CheckBox{Content="Eliminar automáticamente los nuevos avisos individuales",IsChecked=options.Enabled,Margin=new Thickness(7)};
  var panel=Col(CloseHeader621(Txt51("Borrado automático   /   "+Name52,19,pale,true),"Borrado automático",()=>done=true),
   enabled,Txt51("Los mensajes de estado, el resumen y las pruebas se conservan. Personalizado usa segundos.",12,muted));
  var picks=new ComboBox[11];var boxes=new TextBox[11];
  void Set(int i,int seconds){
   var index=Array.IndexOf(Expiry645.Times,seconds);
   boxes[i].Text=seconds.ToString();picks[i].SelectedIndex=index<0?9:index;
  }
  int GetTime(int i)=>Expiry645.Parse(picks[i].SelectedIndex,boxes[i].Text);
  void AddRow(int i){
   var label=Txt51(i==10?"Tiempo común":choicesD[i],13,i==10?cyan:pale);label.Width=176;
   var pick=picks[i]=new ComboBox{ItemsSource=Expiry645.Labels,Width=163,Height=30,Margin=new Thickness(3)};
   var box=boxes[i]=new TextBox{Width=80,Height=30,Margin=new Thickness(3),ToolTip="Segundos, de 1 a 604800"};
   pick.SelectionChanged+=(o,e)=>box.Visibility=pick.SelectedIndex==9?Visibility.Visible:Visibility.Hidden;
   Set(i,i==10?60:options.Seconds[i]);
   var line=Row(label,pick,box);
   if(i==10)line.Children.Add(Act("Aplicar a todos",()=>{int t=GetTime(10);for(int j=0;j<10;j++)Set(j,t);}));
   panel.Children.Add(line);
  }
  AddRow(10);for(int i=0;i<10;i++)AddRow(i);
  panel.Children.Add(Txt51("Los avisos ya programados mantienen su plazo. Al reabrir el panel se procesan los vencidos.",12,muted));
  panel.Children.Add(Row(Act("Cancelar",()=>done=true),Act("Guardar tiempos",()=>{
   options.Seconds=Enumerable.Range(0,10).Select(GetTime).ToArray();options.Enabled=enabled.IsChecked==true;
   Core.Write(Expiry645.PathFor(local41),JsonSerializer.Serialize(options));done=true;LogD("Tiempos guardados.");
  },true)));
  panel.Width=680;Shell52.Overlay(FitDialog621(panel),()=>done,()=>done=true);
 }
 static readonly HttpClient delete645=new HttpClient(new HttpClientHandler{AllowAutoRedirect=false}){Timeout=TimeSpan.FromSeconds(12)};
 static string QueueDir645(string folder)=>Path.Combine(folder,"Avisos645");
 static void Queue645(string folder,string hook,string id,int seconds){
  if(!SnowD(id)||!ValidHook42(hook)||seconds<1)return;
  var due=DateTime.UtcNow.AddSeconds(seconds).Ticks;
  Core.Write(Path.Combine(QueueDir645(folder),due+"-"+id+".job"),Secret42(hook.Split('/')[5]+"|"+id+"|"+due,true));
 }
 internal static string Target645(string url,string payload,long due,long now){
  var job=payload.Split('|');
  if(now<due||job.Length!=3||!SnowD(job[1])||job[2]!=due.ToString()||!ValidHook42(url)||url.Split('/')[5]!=job[0])return "";
  return EndpointD(url,job[1]);
 }
 internal static async Task Sweep645(string[] folders){
  foreach(var folder in folders){
   try{
    var dir=QueueDir645(folder);if(!Directory.Exists(dir))continue;
    foreach(var file in Directory.EnumerateFiles(dir,"*.job").OrderBy(x=>x).Take(20)){
     if(!long.TryParse(Path.GetFileName(file).Split('-')[0],out long due)||DateTime.UtcNow.Ticks<due)continue;
     string payload;try{payload=Secret42(Core.Read(file),false);}catch(System.Security.Cryptography.CryptographicException){continue;}

     var url=Reveal42(Core.Get(Core.Read(Path.Combine(folder,"Operaciones.ini")),"Ops","Hook"));
     var endpoint=Target645(url,payload,due,DateTime.UtcNow.Ticks);if(endpoint==""){File.Delete(file);continue;}
     using var res=await delete645.DeleteAsync(endpoint);
     int status=(int)res.StatusCode;
     if(status==204||status==404)File.Delete(file);
     else if(status==429){await Task.Delay(res.Headers.RetryAfter?.Delta??TimeSpan.FromSeconds(30));return;}
     else{await Task.Delay(30000);break;}
     await Task.Delay(650);
    }
   }catch(Exception e){System.Diagnostics.Debug.WriteLine("Discord 645 "+e.GetType().Name);}
  }
 }
}
