// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
internal static class WorkArea631 {
 [StructLayout(LayoutKind.Sequential)]struct Rect{public int x,y,r,b;}
 [StructLayout(LayoutKind.Sequential)]struct Info{public int size;public Rect screen,work;public int flags;}
 [StructLayout(LayoutKind.Sequential)]struct Limits{public int reservedX,reservedY,w,h,x,y,minX,minY,maxX,maxY;}
 [DllImport("user32.dll")]static extern IntPtr MonitorFromWindow(IntPtr hwnd,uint flags);
 [DllImport("user32.dll",EntryPoint="GetMonitorInfoW")]static extern bool GetMonitorInfo(IntPtr monitor,ref Info data);
 internal static (int x,int y,int w,int h) Bounds(int x,int y,int l,int t,int r,int b)=>(l-x,t-y,r-l,b-t);
 internal static System.Drawing.Size Client(double w,double h,bool manager)=>new(
  Math.Max(manager?954:970,(int)Math.Floor(w)-3+(manager?184:0)),
  Math.Max(manager?672:680,(int)Math.Floor(h)-3));
 internal static double Scale(double w,double h,double right,double bottom){
  if(w<10||h<10||right<=0||bottom<=0)return 1;
  var ratio=Math.Min((w-2)/right,(h-2)/bottom);
  return ratio>=.95&&ratio<1?ratio:1;
 }
 internal static double Zoom(double width)=>Math.Clamp(Math.Floor(width/1440*100)/100,0.5,1.0);
 internal static void Attach(Window w){
  w.SourceInitialized+=(o,e)=>((HwndSource)PresentationSource.FromVisual(w))?.AddHook(Hook);
 }
 static IntPtr Hook(IntPtr h,int msg,IntPtr wp,IntPtr lp,ref bool handled){
  if(msg!=0x24||lp==IntPtr.Zero)return IntPtr.Zero;
  var info=new Info{size=Marshal.SizeOf<Info>()};
  if(!GetMonitorInfo(MonitorFromWindow(h,2),ref info))return IntPtr.Zero;
  var a=info.work;var rect=Bounds(info.screen.x,info.screen.y,a.x,a.y,a.r,a.b);
  if(rect.w<=0||rect.h<=0)return IntPtr.Zero;
  var m=Marshal.PtrToStructure<Limits>(lp);
  m.x=rect.x;m.y=rect.y;m.w=rect.w;m.h=rect.h;
  Marshal.StructureToPtr(m,lp,false);
  // WPF still applies the tracking limits for normal resize.
  return IntPtr.Zero;
 }
}
