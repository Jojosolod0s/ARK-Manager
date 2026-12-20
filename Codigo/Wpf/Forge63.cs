// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Web.WebView2.Wpf;
using Microsoft.Web.WebView2.Core;
using static Ui51;

partial class Manager {
 internal static string Search63(string term)=>cfRoot+"search?class=mods&page=1&pageSize=20&sortBy=relevancy&search="+Uri.EscapeDataString(term.Trim());
 internal static bool Allowed63(string url)=>Uri.TryCreate(url,UriKind.Absolute,out var u)&&u.Scheme=="https"&&u.IsDefaultPort&&u.UserInfo==""&&
   (u.IdnHost=="www.curseforge.com"||u.IdnHost=="curseforge.com")&&u.AbsolutePath.StartsWith("/ark-survival-ascended/",StringComparison.Ordinal);
 internal static string Title63(string url,string title){
  if(!Allowed63(url)||!new Uri(url).AbsolutePath.StartsWith("/ark-survival-ascended/mods/"))return "";
  var s=CleanName(title);
  foreach(var sep in new[]{" - ARK Survival Ascended"," - Ark: Survival Ascended"," - CurseForge"}){
   int pos=s.IndexOf(sep,StringComparison.OrdinalIgnoreCase);if(pos>0)s=s.Substring(0,pos).Trim();
  }
  return s;
 }
 static string Shared63=>Path.Combine(Storage532.Base,"Panel41","NombresASA63.tsv");
 internal static void Merge63(System.Collections.Generic.Dictionary<string,string> target,string text){
  foreach(var pair in Names624(text))if(!target.ContainsKey(pair.Key))target[pair.Key]=pair.Value;
 }
 void ReadShared63(){
  try{Merge63(modNames,Core.Read(Shared63));}catch(IOException){}catch(UnauthorizedAccessException){}
 }
 void Share63(){
  try{
   var prior=Core.Read(Shared63);var all=Names624(prior);
   foreach(var pair in modNames)if(IsId41(pair.Key)&&CleanName(pair.Value)!=""&&!Ini.Eq(pair.Value,"Nombre pendiente"))all[pair.Key]=CleanName(pair.Value);
   string data=Pack624(all);if(data!=prior)Core.Write(Shared63,data);
  }catch(IOException){}catch(UnauthorizedAccessException){}
 }
 static bool loader63;
 static void Loader63(){
  if(loader63)return;
  var paths=AppContext.GetData("NATIVE_DLL_SEARCH_DIRECTORIES") as string??"";
  foreach(var dir in paths.Split(Path.PathSeparator,StringSplitOptions.RemoveEmptyEntries)){
   if(!Path.IsPathFullyQualified(dir)||!File.Exists(Path.Combine(dir,"WebView2Loader.dll")))continue;
   try{CoreWebView2Environment.SetLoaderDllFolderPath(dir);}catch(InvalidOperationException){}
   break;
  }
  loader63=true;
 }
 void Forge63(string initial=""){
  bool closed=false;string target=Search63(initial);
  var web=new WebView2{Margin=new Thickness(4),Visibility=Visibility.Hidden};
  var hint=Txt51("Preparando el navegador…",12,muted);hint.HorizontalAlignment=HorizontalAlignment.Left;
  var fallback=Txt51("Abriendo CurseForge…",15,cyan);fallback.TextWrapping=TextWrapping.Wrap;fallback.Margin=new Thickness(25);
  var stage=new Grid();stage.Children.Add(fallback);stage.Children.Add(web);
  TextBox Field63(string text,int width,int limit)=>new TextBox{Width=width,Height=33,Margin=new Thickness(4),Text=text,MaxLength=limit};
  var query=Field63(initial,315,120);var id=Field63(IsId41(mod.Text.Trim())?mod.Text.Trim():"",125,12);var name=Field63("",224,150);
  void Say(string s){hint.Text=s;hint.ToolTip=s;}
  void Go(string url){
   if(!Allowed63(url))return;
   target=url;
   if(web.CoreWebView2!=null){web.Visibility=Visibility.Visible;web.CoreWebView2.Navigate(url);}
   else Say("Puedes usar Abrir en navegador si WebView2 no está disponible.");
  }
  void Search()=>Go(Search63(query.Text));
  query.KeyDown+=(o,e)=>{if(e.Key==Key.Enter){e.Handled=true;Search();}};
  var nav=Row(Act("←",()=>{if(web.CoreWebView2?.CanGoBack==true)web.GoBack();}),
   Act("→",()=>{if(web.CoreWebView2?.CanGoForward==true)web.GoForward();}),
   query,Act("Buscar",Search,true),Act("Recargar",()=>Go(target)),Act("Abrir en navegador",()=>Bridge.Link(target)));
  var title=Act("Usar título",()=>{
   var t=Title63(web.CoreWebView2?.Source,web.CoreWebView2?.DocumentTitle);
   if(t==""){Say("Primero abre la ficha del mod o escribe su nombre.");return;}
   name.Text=t;Say("Verifica el nombre y el ID del proyecto antes de añadirlo.");
  });
  var add=Act("Añadir al borrador",()=>{
   var key=id.Text.Trim();var label=CleanName(name.Text);
   if(!IsId41(key)){Say("Introduce el Project ID numérico de la ficha. Evita el ID del archivo.");return;}
   if(mods.Items.Contains(key)){Say("Ese ID ya figura en la lista de este servidor.");return;}
   if(mod.Text.Trim()!=""&&mod.Text.Trim()!=key){Say("Hay otro ID pendiente en Mods. Añádelo o limpia el campo antes de continuar.");return;}
   if(label!=""&&!Ini.Eq(label,"Nombre pendiente")){
    var draft=new System.Collections.Generic.Dictionary<string,string>(modNames){[key]=label};
    WriteNames(cacheFile,draft);modNames[key]=label;Share63();
   }
   mod.Text=key;AddMod();id.Clear();name.Clear();
   Say("Añadido "+key+" a "+Name52+". Puedes buscar otro mod. Al terminar, pulsa Guardar ajustes en Mods.");
  },true);
  var footer=Row(Txt51("Project ID"),id,Txt51("Nombre opcional"),name,title,add);
  double? manual=null;
  var zoom=Txt51("Auto",12,cyan);zoom.Width=50;
  void FitWeb(){
   if(web.CoreWebView2==null||web.ActualWidth<=0||closed)return;
   double value=manual??WorkArea631.Zoom(web.ActualWidth);
   if(Math.Abs(web.ZoomFactor-value)>0.001)web.ZoomFactor=value;
   zoom.Text=value.ToString("P0");
  }
  void Change(double delta){
   manual=delta==0?null:Math.Clamp((manual??WorkArea631.Zoom(web.ActualWidth))+delta,.5,1.5);
   FitWeb();
  }
  var controls=Row(Act("−",()=>Change(-.1)),zoom,Act("+",()=>Change(.1)),Act("Ajustar",()=>Change(0)));
  var toolbar=new WrapPanel();toolbar.Children.Add(nav);toolbar.Children.Add(controls);
  var layout=new DockPanel();
  void Docked(UIElement item,Dock edge){DockPanel.SetDock(item,edge);layout.Children.Add(item);}
  Docked(CloseHeader621(Txt51("CurseForge   /   ARK Survival Ascended   ·   "+Name52,18,pale,true),"CurseForge",()=>closed=true),System.Windows.Controls.Dock.Top);
  Docked(toolbar,System.Windows.Controls.Dock.Top);
  Docked(hint,System.Windows.Controls.Dock.Bottom);
  var bottom=new WrapPanel();
  while(footer.Children.Count>0){var item=footer.Children[0];footer.Children.RemoveAt(0);bottom.Children.Add(item);}
  Docked(bottom,System.Windows.Controls.Dock.Bottom);layout.Children.Add(stage);
  web.SizeChanged+=(s,e)=>FitWeb();
  web.Loaded+=async (o,e)=>{
   try{
    Loader63();
    var env=await CoreWebView2Environment.CreateAsync(null,Path.Combine(Data595.Local,"CurseForgeWeb63"));
    if(closed)return;
    await web.EnsureCoreWebView2Async(env);
    if(closed)return;
    var c=web.CoreWebView2;
    c.Settings.AreHostObjectsAllowed=false;c.Settings.IsWebMessageEnabled=false;c.Settings.AreDevToolsEnabled=false;
    c.Settings.AreDefaultContextMenusEnabled=false;
    c.PermissionRequested+=(s,a)=>a.State=CoreWebView2PermissionState.Deny;
    c.DownloadStarting+=(s,a)=>{a.Cancel=true;Say("Añade el ID del proyecto. ASA gestiona la descarga del mod.");};
    c.NavigationStarting+=(s,a)=>{
     if(!Allowed63(a.Uri)){a.Cancel=true;Say("Enlace fuera del catálogo ASA. Usa Abrir en navegador para otras páginas.");return;}
     target=a.Uri;Say("Cargando CurseForge…");
    };
    c.SourceChanged+=(s,a)=>{if(Allowed63(c.Source))target=c.Source;};
    c.NewWindowRequested+=(s,a)=>{a.Handled=true;string next=a.Uri;if(Allowed63(next))web.Dispatcher.BeginInvoke(new Action(()=>{if(!closed)Go(next);}));};
    c.NavigationCompleted+=(s,a)=>{
     if(closed)return;
     if(a.IsSuccess)Say("Abre un mod y copia su Project ID. Puedes consultar sus imágenes y versiones en la ficha.");
     else Say("Carga interrumpida · "+a.WebErrorStatus+". Prueba Recargar o Abrir en navegador.");
    };
    Go(target);FitWeb();
   }catch(Exception){
    if(closed)return;
    web.Visibility=Visibility.Hidden;fallback.Text="No se pudo iniciar Microsoft Edge WebView2. Instala o repara WebView2 Runtime y vuelve a abrir el catálogo. También puedes buscar en el navegador y pegar el ID aquí.";
    Say("La búsqueda externa y la entrada manual siguen disponibles.");
   }
  };
  try{Shell52.Overlay(layout,()=>closed,()=>closed=true,true);}
  finally{closed=true;web.Dispose();}
 }
}
