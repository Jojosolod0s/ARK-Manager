// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Threading;

partial class Manager {
 internal event Action FocusAsa541;
 DispatcherTimer watch541;
 delegate bool Visitor541(IntPtr h, IntPtr arg);
 [DllImport("user32.dll")] static extern bool EnumWindows(Visitor541 visitor, IntPtr arg);
 [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out uint pid);
 [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
 [DllImport("user32.dll",ExactSpelling=true,CharSet=CharSet.Unicode)] static extern int GetWindowTextW(IntPtr h,StringBuilder text,int count);
 [DllImport("user32.dll",ExactSpelling=true,CharSet=CharSet.Unicode)] static extern int GetClassNameW(IntPtr h,StringBuilder text,int count);
 [DllImport("user32.dll")] static extern bool ShowWindowAsync(IntPtr h,int state);
 [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h,IntPtr after,int x,int y,int w,int height,uint flags);
 static readonly Regex Caption543=new Regex(@"^\s*ASA\s+[\d.]+\s*\|\s*Process\s*:?\s*(\d+)\s*\|\s*Mem\s*:",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
 internal static bool IsAsa541(string title,string cls,int pid){
   var m=Caption543.Match(title);
   return m.Success && m.Groups[1].Value==pid.ToString() &&
     !Regex.IsMatch(title,@"crash|error|fatal|exception|warning|assertion|failed",RegexOptions.IgnoreCase);
 }
 string diagnosis543="";
 void Report543(string message){
   if(message==diagnosis543)return;
   diagnosis543=message;
   try{Feed54.Write(LogDir54,0,"[ventana ASA] "+message);}catch{}
 }
 [StructLayout(LayoutKind.Sequential)] struct Bounds544 {public int left,top,right,bottom;}
 [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h,out Bounds544 r);
 [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr h,uint cmd);
 [DllImport("user32.dll",EntryPoint="GetWindowLongW")] static extern int Style544(IntPtr h,int index);
 IntPtr console544;
 int pid544;
 string info544;
 internal static bool Main544(string cls,string title,int w,int h,bool owned,int style){
   if(owned || cls.Length==0 || cls=="#32770" || (style & 0x40000000)!=0 ||
      Regex.IsMatch(cls+" "+title,@"crash|error|fatal|exception|warning|assertion|failed|splash|tooltips|messagebox|dialog|aviso|advertencia|confirmar",RegexOptions.IgnoreCase))return false;
   if(Regex.IsMatch(title,@"Process\s*:?\s*\d+",RegexOptions.IgnoreCase))return false;
   return w>=400 && h>=240 && ((style&0x40000)!=0 ||
     Regex.IsMatch(cls,@"Unreal|Slate|LogWindow|WindowsForms|HwndWrapper",RegexOptions.IgnoreCase) ||
     (w>=700 && h>=450 && (style&0xC00000)!=0));
 }
 bool Window541(int id,bool toggle){
   bool found=false;
   EnumWindows((h,arg)=>{
     if(!toggle&&!IsWindowVisible(h))return true;
     GetWindowThreadProcessId(h,out var pid);
     var title=new StringBuilder(512);var cls=new StringBuilder(128);
     GetWindowTextW(h,title,title.Capacity);
     bool exact=IsAsa541(title.ToString(),"",id);
     if(pid!=id&&!exact)return true;
     GetClassNameW(h,cls,cls.Capacity);
     if(pid==id){
       GetWindowRect(h,out var r);
       int w=r.right-r.left,height=r.bottom-r.top;
       bool owned=GetWindow(h,4)!=IntPtr.Zero;
       int style=Style544(h,-16);
       if(IsWindowVisible(h))info544="clase "+cls+" · "+w+"x"+height+" · estilo "+style.ToString("X")+" · dependiente "+owned;
       bool known=pid544==id && console544==h;
       if(!exact && !known && (!IsWindowVisible(h) || !Main544(cls.ToString(),title.ToString(),w,height,owned,style)))return true;
     }
     if(pid!=id){
       try{
         using var helper=Process.GetProcessById((int)pid);
         var name=helper.ProcessName;
         if(!name.Equals("conhost",StringComparison.OrdinalIgnoreCase) &&
            !name.Equals("OpenConsole",StringComparison.OrdinalIgnoreCase) &&
            !System.IO.Path.GetFullPath(helper.MainModule.FileName).StartsWith(
              System.IO.Path.GetDirectoryName(exe)+System.IO.Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)){
           Report543("Propietario distinto · PID "+pid+" · clase "+cls);return true;
         }
       }catch{return true;}
     }
     GetWindowThreadProcessId(h,out var current);
     if(current!=pid)return true;
     bool hide=IsWindowVisible(h);
     console544=h;pid544=id;
     if(!hide&&!toggle)return true;
     found=ShowWindowAsync(h,hide?0:9);
     if(hide)found=SetWindowPos(h,IntPtr.Zero,0,0,0,0,0x4000|0x80|0x10|0x04|0x02|0x01)||found;
     Report543((found?(hide?"Ocultación solicitada":"Restauración solicitada"):"Windows rechazó el cambio")+" · PID "+pid+" · clase "+cls);
     return !found;
   },IntPtr.Zero);
   return found;
 }
 internal void Toggle541(){
   using var p=Ark();
   Require(p!=null && Window541(p.Id,true),"No se encontró la ventana de ASA. Revisa las líneas [ventana ASA] en la consola.");
   watch541?.Stop();
 }
 void Watch541(int id){
   watch541?.Stop();
   var timer=watch541=new DispatcherTimer(DispatcherPriority.Normal);
   timer.Interval=TimeSpan.FromMilliseconds(50);
   var clock=Stopwatch.StartNew();
   bool seen=false,reported=false;
   console544=IntPtr.Zero;pid544=0;info544="sin ventana visible del proceso";Report543("Modo integrado · PID "+id);
   void End(object sender,EventArgs e){timer.Stop();FormClosed-=End;}
   FormClosed+=End;
   timer.Tick+=(s,e)=>{
     try{
       using var p=Process.GetProcessById(id);
       if(p.HasExited || !string.Equals(p.MainModule.FileName,exe,StringComparison.OrdinalIgnoreCase)){
         End(s,e);return;
       }
       seen|=Window541(id,false);
       if(!seen&&!reported&&clock.Elapsed.TotalSeconds>15){
         reported=true;Report543("Sin ventana visible reconocida · PID "+id+" · "+info544);
       }
       if(clock.Elapsed.TotalSeconds>20)timer.Interval=TimeSpan.FromMilliseconds(clock.Elapsed.TotalMinutes>4?2000:400);
     }catch(ArgumentException){End(s,e);}
     catch(Exception ex){Report543("Reintentando · "+ex.GetType().Name);timer.Interval=TimeSpan.FromSeconds(1);}
   };
   timer.Start();
 }
}
