// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Markup;
using System.IO;
using System.Collections.Generic;
using System.Text.RegularExpressions;
static class Theme552 {
 static string[] keys;
 internal static void Apply(){
 var app=Application.Current.Resources;
 foreach(var k in keys)app["Palette"+k]=new SolidColorBrush((Color)ColorConverter.ConvertFromString(Look55.Map("#"+k)));
 }
 internal static void Install(){
 var app=Application.Current.Resources;
 using var source=typeof(Theme552).Assembly.GetManifestResourceStream("ControlTheme552.xaml");
 using var reader=new StreamReader(source);
 var data=reader.ReadToEnd();
 keys=Regex.Matches(data,@"Palette([0-9A-F]{6})").Cast<Match>().Select(x=>x.Groups[1].Value).Distinct().ToArray();
 Apply();
 try{app.MergedDictionaries.Add((ResourceDictionary)XamlReader.Parse(data));}
 catch(Exception ex){
 app.MergedDictionaries.Add(new ResourceDictionary{Source=new Uri("pack://application:,,,/ARKManager;component/Theme51.xaml")});
 System.Diagnostics.Trace.WriteLine(ex.Message);}
 Look55.Register(Apply);
 }
}
