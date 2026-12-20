using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shell;
using static Ui51;
static partial class Shell52{
 static void Chrome(){
 var work=SystemParameters.WorkArea;
 win.MinWidth=Math.Min(1220,work.Width);win.MinHeight=Math.Min(780,work.Height);
 win.WindowStyle=WindowStyle.None;win.UseLayoutRounding=true;win.SnapsToDevicePixels=true;
 WorkArea631.Attach(win);
 WindowChrome.SetWindowChrome(win,new WindowChrome{CaptionHeight=42,ResizeBorderThickness=new Thickness(6),GlassFrameThickness=new Thickness(0),CornerRadius=new CornerRadius(11),UseAeroCaptionButtons=false});
 Theme552.Install();
 var frame=new DockPanel{LastChildFill=true,Background=Ink("#24252A")};
 win.Content=frame;Init546(frame);var head=new DockPanel{Height=42,LastChildFill=true};
 DockPanel.SetDock(head,Dock.Top);frame.Children.Add(head);
 var actions=Row();DockPanel.SetDock(actions,Dock.Right);head.Children.Add(actions);
 WindowChrome.SetIsHitTestVisibleInChrome(actions,true);
 Button Btn(string glyph,string tip,Action act){
 var b=Act(glyph,act);b.ToolTip=tip;b.Width=43;b.Height=30;b.MinHeight=28;b.FontFamily=new FontFamily("Segoe MDL2 Assets");b.FontSize=11;b.Padding=new Thickness(0);b.BorderThickness=new Thickness(0);b.Background=Brushes.Transparent;actions.Children.Add(b);return b;}
 Update60.badge=Btn("\uE895","Actualizaciones de ARK Manager",()=>Toolbar551(Update60.Show));Update60.badge.Visibility=Visibility.Collapsed;
 var downloads=Btn("\uE896","Centro de descargas y bandeja · Ctrl + J",()=>Toolbar551(Center58));win.PreviewKeyDown+=(s,e)=>{if(e.Key==System.Windows.Input.Key.J&&System.Windows.Input.Keyboard.Modifiers==System.Windows.Input.ModifierKeys.Control){e.Handled=true;if(!e.IsRepeat)Toolbar551(Center58);}};
 magnify57=Btn("\uE721","Buscar en ARK Manager · Ctrl + K",SearchPanel57);InstallSearch57();
 bell55=Btn("\uEA8F","Notificaciones",()=>Toolbar551(History55));settings551=Btn("\uE713","Apariencia y cierre",()=>Toolbar551(Look55.Settings));
 Btn("\uE921","Minimizar",Min546);
 var max=Btn("\uE922","Maximizar",()=>{if(win.WindowState==WindowState.Maximized)SystemCommands.RestoreWindow(win);else SystemCommands.MaximizeWindow(win);});
 var close=Btn("\uE8BB","Cerrar ARK Manager",Request603);close.MouseEnter+=(o,e)=>close.Background=Ink("#BD354A");close.MouseLeave+=(o,e)=>close.Background=Brushes.Transparent;
 var brand=Row(new Image{Source=win.Icon??System.Windows.Media.Imaging.BitmapFrame.Create(new Uri("pack://application:,,,/ARKManager;component/Art/brand.ico")),Width=23,Height=23,Margin=new Thickness(16,0,6,0)},Txt51("ARK Manager",14,pale,true),Txt51("ASA",12,cyan,true),Txt51("v6.4.2",12,muted),session55);
 Selector62(brand);session55.MaxWidth=110;Status545(head);head.Children.Add(brand);
 var space=new Grid{Background=Ink("#24252A"),ClipToBounds=true};frame.Children.Add(space);space.Children.Add(host);
 toast55=new StackPanel{VerticalAlignment=VerticalAlignment.Bottom,HorizontalAlignment=HorizontalAlignment.Right,Margin=new Thickness(18),IsHitTestVisible=false};space.Children.Add(toast55);
 Look55.Bind(win);Details55.Extra(win);Look55.Backdrop(win,frame);
 host.SizeChanged+=(o,e)=>Fit();
 void size(){double scale=Math.Min(Look55.zoom,Math.Min(space.ActualWidth/1200,space.ActualHeight/735));if(scale<=0)return;
 if(Math.Abs(host.LayoutTransform.Value.M11-scale)>0.00001)host.LayoutTransform=scale==1?Transform.Identity:new ScaleTransform(scale,scale);}
 space.SizeChanged+=(o,e)=>size();Look55.Register(size);
 win.StateChanged+=(o,e)=>{bool full=win.WindowState==WindowState.Maximized;frame.Margin=new Thickness(0);max.Content=full?"\uE923":"\uE922";max.ToolTip=full?"Restaurar":"Maximizar";};
 }}
