// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Input;
using F=Model52;

static class Ui51 {
 internal static Viewbox FitDialog621(FrameworkElement panel)=>new Viewbox{Child=panel,MaxWidth=panel.Width,Stretch=Stretch.Uniform,StretchDirection=StretchDirection.DownOnly};
 internal static DockPanel Heading621(UIElement content,UIElement right){
  var line=new DockPanel();
  DockPanel.SetDock(right,Dock.Right);line.Children.Add(right);line.Children.Add(content);return line;
 }
 internal static DockPanel CloseHeader621(UIElement content,string name,Action dismiss){
  var x=Act("×",dismiss);x.Width=36;x.Height=34;x.MinWidth=0;x.Padding=new Thickness(0);
  x.FontSize=21;x.VerticalAlignment=VerticalAlignment.Top;x.ToolTip="Cerrar "+name;
  System.Windows.Automation.AutomationProperties.SetName(x,"Cerrar "+name);
  return Heading621(content,x);
 }
 internal const string cyan="#42C6FF", muted="#B5BBCB", pale="#F2F5FC";
 static readonly System.Collections.Generic.Dictionary<string,Brush> colors=new();
 internal static Brush Ink(string s){
 if(!colors.TryGetValue(s,out var brush)){brush=new SolidColorBrush((Color)ColorConverter.ConvertFromString(Look55.Map(s)));colors[s]=brush;}
 return brush;}
 internal static void Recolor551(){
 foreach(var pair in colors.ToArray())if(pair.Value is SolidColorBrush b&&!b.IsFrozen)b.Color=(Color)ColorConverter.ConvertFromString(Look55.Map(pair.Key));
 }
 internal static TextBlock Txt51(string s,double size=13,string color=pale,bool bold=false)=>new TextBlock{Text=s,FontSize=size,Foreground=Ink(color),FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,TextTrimming=TextTrimming.CharacterEllipsis,Margin=new Thickness(5,4,5,4),VerticalAlignment=VerticalAlignment.Center};
 internal static Button Act(string title,Action run,bool main=false){
 var b=new Button{Content=title,MinHeight=34};
 if(main)b.SetResourceReference(FrameworkElement.StyleProperty,"Hot");
 b.Click+=(s,e)=>{try{run();}catch(Exception x){Model52.MessageBox.Show(x.GetBaseException().Message,"ARK Manager");}};return b;}
 internal static StackPanel Col(params UIElement[] items){var p=new StackPanel();foreach(var c in items)p.Children.Add(c);return p;}
 internal static StackPanel Row(params UIElement[] items){var p=Col(items);p.Orientation=Orientation.Horizontal;return p;}
 internal static Border Box(UIElement item,int pad=13,string color="#2B2C32")=>new Border{Child=item,CornerRadius=new CornerRadius(10),Background=Ink(color),Padding=new Thickness(pad),BorderThickness=new Thickness(1),BorderBrush=Ink("#3B3C45"),Margin=new Thickness(5)};
 internal static ScrollViewer Scroll(UIElement x)=>new ScrollViewer{Content=x,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};
 internal static void Theme(FrameworkElement x){

 TextOptions.SetTextFormattingMode(x,TextFormattingMode.Display);
 KeyboardNavigation.SetTabNavigation(x,KeyboardNavigationMode.Cycle);}
 static readonly string[] colorsByMap={"#137566","#B76A39","#186898","#634CB3","#864957","#425FA3","#396C53","#407F91"};
 internal static Border Photo(int i,string title,string badge,Action select,int height=108){
 var p=new Grid{Background=new LinearGradientBrush(Color.FromArgb(15,0,0,0),Color.FromArgb(235,12,15,23),90)};
 var name=Txt51(title,16,pale,true);name.VerticalAlignment=VerticalAlignment.Bottom;name.Margin=new Thickness(13);p.Children.Add(name);
 if(badge!=""){var b=Box(Txt51(badge,11,badge=="En línea"?"#68F5C0":pale,true),2,"#DC171920");b.HorizontalAlignment=HorizontalAlignment.Left;b.VerticalAlignment=VerticalAlignment.Top;p.Children.Add(b);}
 var photo=new Border{Child=p,Height=height,Cursor=Cursors.Hand,Background=Ink("#21374A"),ClipToBounds=true};
 if(i>=0&&i<colorsByMap.Length)photo.Background=new LinearGradientBrush((Color)ColorConverter.ConvertFromString(colorsByMap[i]),Color.FromRgb(18,28,43),20);
 photo.MouseLeftButtonUp+=(s,e)=>select();return photo;}
}
