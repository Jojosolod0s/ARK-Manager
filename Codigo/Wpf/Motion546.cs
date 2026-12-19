// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
static partial class Shell52{
 static FrameworkElement scene546;
 static bool leaving546;
 static void Motion546(bool exit,int ms,Action then=null){
   ms=(int)(ms*Look55.speed);if(ms==0||!SystemParameters.ClientAreaAnimation||scene546==null||!win.IsVisible){then?.Invoke();return;}
   var scene=scene546;
   var scale=new ScaleTransform();
   scene.RenderTransformOrigin=new Point(.5,.5);scene.RenderTransform=scale;
   DoubleAnimation Curve(double a,double b)=>new DoubleAnimation(a,b,TimeSpan.FromMilliseconds(ms)){
     EasingFunction=new QuadraticEase{EasingMode=exit?EasingMode.EaseIn:EasingMode.EaseOut},FillBehavior=FillBehavior.HoldEnd};
   var size=Curve(exit?1:.982,exit?.974:1);
   var fade=Curve(exit?scene.Opacity:.55,exit?.22:1);
   if(then!=null)fade.Completed+=(o,e)=>then();
   scale.BeginAnimation(ScaleTransform.ScaleXProperty,size);
   scale.BeginAnimation(ScaleTransform.ScaleYProperty,size);
   scene.BeginAnimation(UIElement.OpacityProperty,fade);
 }
 static void Init546(FrameworkElement scene){
   scene546=scene;
   win.Loaded+=(o,e)=>Motion546(false,190);
   win.StateChanged+=(o,e)=>{if(!ending && win.WindowState!=WindowState.Minimized){leaving546=false;Motion546(false,165);}};
 }
 static void Min546(){
   if(leaving546||ending)return;
   leaving546=true;
   Motion546(true,110,()=>{leaving546=false;if(!ending)SystemCommands.MinimizeWindow(win);});
 }
 static void Close546(){
   if(win.WindowState==WindowState.Minimized||!win.IsVisible){win.Close();return;}
   Motion546(true,130,win.Close);
 }
}
