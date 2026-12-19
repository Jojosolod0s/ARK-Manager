// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.IO;
using System.Windows;
using System.Collections.Generic;
using System.Windows.Threading;
using F=Model52;
static partial class Shell52{
 static readonly Dictionary<F.Form,DispatcherFrame> wait551=new();
 static F.Form switchFrom551;
 static void Switch551(F.Form current, Manager manager,int index){
   if(switchFrom551!=null||stack.LastOrDefault().model!=current)return;
   var previous=stack.Last().view;
   switchFrom551=current;
   try{current.Close();}
   finally{if(!current.IsDisposed)switchFrom551=null;}
   if(!current.IsDisposed)return;
   previous.IsHitTestVisible=false;
   // The modal dispatcher exits before this callback. Keep the outgoing page
   // in place while the editor commits changes, then replace it before render.
   win.Dispatcher.BeginInvoke(DispatcherPriority.Normal,new Action(()=>{
     switchFrom551=null;
     host.Children.Remove(previous);
     if(stack.Count==0||ending)return;
     var active=stack.Last();
     active.view.Visibility=Visibility.Visible;
     if(active.model!=manager||manager.IsDisposed)return;
     try{
       Fit();
       manager.Route57(index);
     }catch(Exception ex){F.MessageBox.Show(ex.GetBaseException().Message);}
   }));
 }
}
static class VisualStore551{
 internal static void Save(string path,string color,int[] options){
   var lines=new[]{color}.Concat(options.Select(i=>i.ToString())).ToArray();
   var temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
   Directory.CreateDirectory(Path.GetDirectoryName(path));
   try{
     File.WriteAllLines(temp,lines);
     if(!File.ReadAllLines(temp).SequenceEqual(lines))throw new IOException("No se pudo verificar la apariencia.");
     File.Move(temp,path,true);
   }finally{if(File.Exists(temp))File.Delete(temp);}
 }
}
internal sealed class PanelGate551 {
 bool busy;
 internal bool TryOpen(int depth,Action open){
   if(busy||depth!=0)return false;
   busy=true;
   try{open();return true;}finally{busy=false;}
 }
}
static partial class Shell52{
 static readonly PanelGate551 toolbar551=new();
 static System.Windows.Controls.Button settings551;
 static void Toolbar551(Action show){
   if(switchFrom551==null&&!ending)toolbar551.TryOpen(exits.Count,show);
 }
 static void LockToolbar551(){
   bool enabled=exits.Count==0;
   if(magnify57!=null)magnify57.IsEnabled=enabled;
   if(bell55!=null)bell55.IsEnabled=enabled;
   if(settings551!=null)settings551.IsEnabled=enabled;
 }
}
