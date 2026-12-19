// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Controls.Primitives;
using System.Windows.Media.Imaging;
using System.IO;
using System.Collections.Generic;
using static Ui51;
static class Details55{
 internal static readonly Dictionary<string,BitmapImage> logos=new();
 internal static void Store(string id,byte[] data){
 using var s=new MemoryStream(data);var image=new BitmapImage();image.BeginInit();image.CacheOption=BitmapCacheOption.OnLoad;image.StreamSource=s;image.DecodePixelWidth=44;image.EndInit();image.Freeze();logos[id]=image;}
 internal static void Items(ListBox list,bool mods){
 var template=new DataTemplate();var content=new FrameworkElementFactory(typeof(ContentControl));
 content.AddHandler(FrameworkElement.LoadedEvent,new RoutedEventHandler((o,e)=>{
 var v=(ContentControl)o;
 void Render(){
 var s=v.DataContext as string;if(s==null)return;
 if(mods){var bits=s.Split('·');var id=bits.Last().Trim();var title=string.Join("·",bits.SkipLast(1)).Trim();
 bool off=title.StartsWith("[Pausa]");var text=Txt51(title.Substring(Math.Max(0,title.IndexOf(']')+1)).Trim(),12,pale,true);text.Width=132;
 FrameworkElement image=logos.TryGetValue(id,out var logo)?new Image{Source=logo,Width=34,Height=34}:Txt51("◈",21,off?muted:cyan);
 v.Content=Row(image,Col(text,Txt51((off?"Pausa":"Activo")+"  ·  "+id,10,off?muted:cyan)));v.ToolTip=s;
 }else{var name=Txt51(Manager.PlayerD(s),13,pale,true);name.Width=176;v.Content=Row(Txt51("●",11,"#62E7AE"),name,Txt51(Core.Id(s),11,muted));v.ToolTip=s;}}
 if(v.Tag==null){v.DataContextChanged+=(a,b)=>Render();v.Tag=true;}Render();}));
 template.VisualTree=content;list.ItemTemplate=template;}
 internal static void Syntax(TextBox input,bool report){
 var menu=new ContextMenu();
 var preview=new MenuItem{Header=report?"Ver estado por línea":"Vista con colores y números de línea"};
 preview.Click+=(s,e)=>{
 var lines=Col();int n=0;
 foreach(var line in input.Text.Split('\n').Take(4000)){
 n++;var text=line.TrimEnd();string t=text.TrimStart();int i=text.IndexOf('=');
 var block=Txt51("",13,pale);block.Margin=new Thickness(3,1,3,1);block.FontFamily=new FontFamily("Consolas");
 void Add(string part,string color){block.Inlines.Add(new Run(part){Foreground=Ink(color)});}
 Add(n.ToString().PadLeft(4)+"   ",muted);
 if(report){var area=t.ToLowerInvariant();Add("●  "+text,area.Contains("revisar")||area.Contains("sin verificar")?"#FFD27B":area.Contains("sin avisos")||area.Contains("presente")?"#67E7B2":area.Contains("error")?"#FF9B9B":pale);}
 else if(t.StartsWith("[")||t.StartsWith(";")||t.StartsWith("#")||i<0)Add(text,t.StartsWith("[")?cyan:muted);
 else{Add(text.Substring(0,i),pale);Add(" = ",muted);Add(text.Substring(i+1),"#78E1B8");}
 lines.Children.Add(block);}
 var sc=Scroll(lines);sc.HorizontalScrollBarVisibility=ScrollBarVisibility.Auto;sc.Width=865;sc.Height=460;
 bool close=false;Shell52.Overlay(Col(Txt51(report?"Diagnóstico":"Vista INI · primeras 4000 líneas",18,cyan,true),sc,Act("Volver",()=>close=true)),()=>close,()=>close=true);};
 menu.Items.Add(preview);foreach(var pair in new[]{("Copiar",System.Windows.Input.ApplicationCommands.Copy),("Cortar",System.Windows.Input.ApplicationCommands.Cut),("Pegar",System.Windows.Input.ApplicationCommands.Paste),("Seleccionar todo",System.Windows.Input.ApplicationCommands.SelectAll),("Deshacer",System.Windows.Input.ApplicationCommands.Undo)})menu.Items.Add(new MenuItem{Header=pair.Item1,Command=pair.Item2,CommandTarget=input});
 input.ContextMenu=menu;}
 internal static void Extra(FrameworkElement root){
 EventManager.RegisterClassHandler(typeof(ComboBox),FrameworkElement.LoadedEvent,new RoutedEventHandler((o,e)=>{
 var c=(ComboBox)o;c.DropDownOpened-=Opened;c.DropDownOpened+=Opened;}));
 EventManager.RegisterClassHandler(typeof(ScrollBar),FrameworkElement.LoadedEvent,new RoutedEventHandler((o,e)=>{
 var bar=(ScrollBar)o;if(bar.Tag!=null)return;bar.Tag="scroll55";bar.Opacity=.56;
 bar.MouseEnter+=(s,a)=>bar.Opacity=1;bar.MouseLeave+=(s,a)=>bar.Opacity=.56;}));
 EventManager.RegisterClassHandler(typeof(CheckBox),ToggleButton.CheckedEvent,new RoutedEventHandler((o,e)=>Look55.Enter((UIElement)o)));
 EventManager.RegisterClassHandler(typeof(CheckBox),ToggleButton.UncheckedEvent,new RoutedEventHandler((o,e)=>Look55.Enter((UIElement)o)));}
 static void Opened(object sender,EventArgs e){var c=(ComboBox)sender;if(c.Template?.FindName("PART_Popup",c) is Popup p&&p.Child!=null)Look55.Enter(p.Child);}
}
