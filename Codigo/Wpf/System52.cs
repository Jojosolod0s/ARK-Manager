using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using System.Windows.Controls;
using static Ui51;
namespace Model52;
static class Clipboard{public static void SetText(string t)=>System.Windows.Clipboard.SetText(t);}
class Screen{public static Screen PrimaryScreen=new();public static Screen FromRectangle(Rectangle r)=>PrimaryScreen;public Rectangle WorkingArea=>new(0,0,(int)System.Windows.SystemParameters.WorkArea.Width,(int)System.Windows.SystemParameters.WorkArea.Height);}
class FolderBrowserDialog:IDisposable{
 public string Description,SelectedPath;public bool ShowNewFolderButton;public Environment.SpecialFolder RootFolder;
 public DialogResult ShowDialog(){var d=new Microsoft.Win32.OpenFolderDialog{Title=Description};if(d.ShowDialog(Shell52.win)!=true)return DialogResult.Cancel;SelectedPath=d.FolderName;return DialogResult.OK;}public void Dispose(){}}
class OpenFileDialog:IDisposable{
 public string Filter,FileName;
 public DialogResult ShowDialog(){Microsoft.Win32.FileDialog d=this is SaveFileDialog?new Microsoft.Win32.SaveFileDialog():new Microsoft.Win32.OpenFileDialog();d.Filter=Filter;d.FileName=FileName??"";if(d.ShowDialog(Shell52.win)!=true)return DialogResult.Cancel;FileName=d.FileName;return DialogResult.OK;}public void Dispose(){}}
class SaveFileDialog:OpenFileDialog{}
static class MessageBox{
 public static DialogResult Show(Form owner,string s,string title,MessageBoxButtons b=0,MessageBoxIcon icon=0,MessageBoxDefaultButton def=0)=>Show(s,title,b,icon,def);
 public static DialogResult Show(string s,string title="ARK Manager",MessageBoxButtons b=0,MessageBoxIcon icon=0,MessageBoxDefaultButton def=0){
 if(Shell52.win==null){System.Windows.MessageBox.Show(s,title);return DialogResult.Cancel;}
 DialogResult r=0;var t=Txt51(s,14);t.TextWrapping=System.Windows.TextWrapping.Wrap;
 var badge=Txt51(b==0?"●    Información":"◆    Confirmación",12,b==0?cyan:"#FFD176",true);
 var row=Row();void button(string name,DialogResult answer)=>row.Children.Add(Act(name,()=>r=answer));
 if(b==0)button("Aceptar",DialogResult.OK);else{button("Sí",DialogResult.Yes);button("No",DialogResult.No);if(b==MessageBoxButtons.YesNoCancel)button("Cancelar",DialogResult.Cancel);}
 var scroll=Scroll(t);scroll.MaxHeight=325;var p=Col(badge,Txt51(title,18,cyan,true),scroll,row);p.MaxWidth=580;
 Shell52.Overlay(p,()=>r!=0,()=>r=b==MessageBoxButtons.YesNo?DialogResult.No:DialogResult.Cancel);return r;}}
class ContextMenuStrip:IDisposable{
 public Color BackColor,ForeColor;public Font Font;public bool ShowImageMargin;public ContextMenuStrip Items=>this;public event EventHandler Closed;
 readonly ContextMenu menu=new();
 public void ShowAt(System.Windows.FrameworkElement anchor){
  if(anchor==null||!anchor.IsVisible)return;
  menu.PlacementTarget=anchor;
  menu.Placement=System.Windows.Controls.Primitives.PlacementMode.Custom;
  menu.CustomPopupPlacementCallback=(size,target,offset)=>{
   const double left=0;
   var axis=System.Windows.Controls.Primitives.PopupPrimaryAxis.Horizontal;
   return new[]{
    new System.Windows.Controls.Primitives.CustomPopupPlacement(new System.Windows.Point(left,target.Height+4),axis),
    new System.Windows.Controls.Primitives.CustomPopupPlacement(new System.Windows.Point(left,-size.Height-4),axis)
   };
  };
  Show();
 }
 public void Add(string title,object icon,EventHandler run){var item=new MenuItem{Header=title};item.Click+=(s,e)=>run(s,e);menu.Items.Add(item);}
 public Action Refresh62;public ContextMenuStrip(){menu.Closed+=(s,e)=>Closed?.Invoke(this,e);}public void Show(){if(Refresh62!=null){menu.Items.Clear();Refresh62();}menu.IsOpen=true;}public void Dispose()=>menu.IsOpen=false;}
class NotifyIcon:IDisposable{
 [DllImport("user32.dll")]static extern bool DestroyIcon(IntPtr hIcon);
 string last58;IntPtr handle58;
 public void Update58(string caption,string state){
 if(!active||last58==caption)return;
 var color=state switch{"Listo para jugar"=>Color.SpringGreen,"Iniciando"=>Color.Gold,"Reiniciando"=>Color.Orange,"Actualizando"=>Color.DeepSkyBlue,_=>Color.Salmon};
 using var bmp=new Bitmap(32,32);
 using(var g=Graphics.FromImage(bmp)){g.DrawIcon(Icon,new Rectangle(0,0,32,32));g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;g.FillEllipse(Brushes.Black,14,14,18,18);using var brush=new SolidBrush(color);g.FillEllipse(brush,16,16,14,14);}
 var icon=bmp.GetHicon();data.flags=6;data.icon=icon;data.tip="ARK Manager · "+caption.Substring(0,Math.Min(100,caption.Length));
 if(Shell_NotifyIcon(1,ref data)){last58=caption;if(handle58!=IntPtr.Zero)DestroyIcon(handle58);handle58=icon;}else DestroyIcon(icon);
 }
 [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]struct Data{public int size;public IntPtr hwnd;public int id,flags,msg;public IntPtr icon;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)]public string tip;public int state,mask;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=256)]public string info;public int timeout;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=64)]public string title;public int kind;public Guid guid;public IntPtr balloon;}
 [DllImport("shell32.dll",CharSet=CharSet.Unicode)]static extern bool Shell_NotifyIcon(int action,ref Data d);
 public string Text;public Icon Icon;public ContextMenuStrip ContextMenuStrip;public event EventHandler DoubleClick;
 HwndSource src;Data data;bool active;
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern int RegisterWindowMessage(string text);readonly int taskbar58=RegisterWindowMessage("TaskbarCreated");
 IntPtr Hook(IntPtr h,int m,IntPtr w,IntPtr l,ref bool handled){if(taskbar58!=0&&m==taskbar58&&active){data.flags=7;data.icon=Icon.Handle;last58=null;if(!Shell_NotifyIcon(0,ref data))Shell52.Restore();}if(m==0x8052){if((int)l==515)DoubleClick?.Invoke(this,EventArgs.Empty);if((int)l==517)ContextMenuStrip.Show();}return IntPtr.Zero;}
 public bool Visible{get=>active;set{if(value==active)return;if(!value){Shell_NotifyIcon(2,ref data);src.RemoveHook(Hook);active=false;return;}
 var h=new WindowInteropHelper(Shell52.win).Handle;src=HwndSource.FromHwnd(h);data=new Data{size=Marshal.SizeOf<Data>(),id=52,hwnd=h,flags=7,msg=0x8052,icon=Icon.Handle,tip=Text};active=Shell_NotifyIcon(0,ref data);if(active)src.AddHook(Hook);}}
 public void ShowBalloonTip(int ms,string title,string text,ToolTipIcon icon){if(active){data.flags=16;data.title=title;data.info=text;data.kind=1;Shell_NotifyIcon(1,ref data);}}
 public void Dispose(){Visible=false;if(handle58!=IntPtr.Zero){DestroyIcon(handle58);handle58=IntPtr.Zero;}ContextMenuStrip?.Dispose();}}
