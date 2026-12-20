using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using F=Model52;
using static Ui51;

partial class Manager {
 internal string Tip51(F.Control c)=>hints.GetToolTip(c);
 internal bool Mods51(F.Control c)=>c==mods;
 internal bool Side51(F.Control c)=>c==nav;
 internal string Mod51(object id)=>ModLabel(id.ToString());
 internal void Alias51()=>Alias411();
 internal void Drag51(int from,int to){if(from>=0&&to>=0&&from<mods.Items.Count&&to<mods.Items.Count){mods.SelectedIndex=from;MoveMod(to-from);}}
}
partial class Editor {internal string Tip51(F.Control c)=>help.GetToolTip(c);}

// The original controllers own validation, persistence, async jobs and command dispatch.
// Keep editable WPF controls alive across refreshes to preserve caret and undo history.
sealed partial class Surface51 {
 readonly F.Form form;
 readonly Manager manager;
 readonly Canvas page=new Canvas();
 readonly Grid viewport;
 readonly ScrollViewer outer;
 readonly ScaleTransform fit632=new ScaleTransform();
 void Measure632(){
  if(!viewport.IsVisible||viewport.ActualWidth<10||viewport.ActualHeight<10)return;
  if(form is Manager||form is Editor||form.ClientSize.Width>=900)
   form.ClientSize=WorkArea631.Client(viewport.ActualWidth,viewport.ActualHeight,form is Manager);
 }
 void Scroll632(){
  double w=viewport.ActualWidth,h=viewport.ActualHeight;
  if(w<=0||h<=0)return;
  double ratio=WorkArea631.Scale(w,h,right,bottom);
  if(Math.Abs(fit632.ScaleX-ratio)>0.000001)fit632.ScaleX=fit632.ScaleY=ratio;
  bool fits=right*ratio<=w&&bottom*ratio<=h;
  var mode=fits?ScrollBarVisibility.Disabled:ScrollBarVisibility.Auto;
  if(outer.HorizontalScrollBarVisibility!=mode||outer.VerticalScrollBarVisibility!=mode){
   if(fits)outer.ScrollToHome();
   outer.HorizontalScrollBarVisibility=mode;outer.VerticalScrollBarVisibility=mode;
  }
 }
 readonly F.Timer timer=new F.Timer{Interval=180};
 readonly Dictionary<F.Control,Entry> views=new();
 readonly HashSet<F.Control> seen=new();
 readonly Dictionary<int,Brush> palette=new();
 bool reading;
 double right,bottom;
 sealed class Entry {internal FrameworkElement view;internal Action refresh;internal bool secret;}
 internal Surface51(F.Form window,Grid root){
 form=window;manager=form as Manager??form.Owner as Manager;
 viewport=root;page.LayoutTransform=fit632;
 outer=Scroll(page);outer.HorizontalScrollBarVisibility=ScrollBarVisibility.Auto;root.Children.Add(outer);
 root.IsVisibleChanged+=(o,e)=>{if(root.IsVisible)Refresh();};
 root.SizeChanged+=(o,e)=>{if(root.IsVisible)Refresh();};
 if(window is Manager model){model.Refresh551=()=>{if(!reading)Refresh();};}
 timer.Tick+=(o,e)=>Refresh();form.FormClosed+=(o,e)=>timer.Dispose();
 Refresh();timer.Start();}
 Brush Color51(System.Drawing.Color c){
 int key=c.ToArgb();if(!palette.TryGetValue(key,out var b)){b=Ink($"#{c.R:X2}{c.G:X2}{c.B:X2}");palette[key]=b;}return b;}
 void Refresh(){
 if(reading||form.IsDisposed||!form.Visible||!form.Enabled||form.WindowState==F.FormWindowState.Minimized)return;
 reading=true;
 try{
 Measure632();Prepare53();seen.Clear();right=bottom=0;Walk(form,form is Manager?-184:0,0,0);Layout51();
 foreach(var kv in views.ToArray())if(!seen.Contains(kv.Key)){
 kv.Value.view.Visibility=Visibility.Collapsed;
 if(kv.Key.IsDisposed){page.Children.Remove(kv.Value.view);views.Remove(kv.Key);}}
 page.Width=right;page.Height=bottom;Scroll632();
 }catch{timer.Stop();throw;}
 finally{reading=false;}}
 void Walk(F.Control parent,double left,double top,int depth){
 foreach(F.Control c in parent.Controls){
 if(manager?.Side51(c)==true||!c.Visible||c.IsDisposed||c.Width<1||c.Height<1)continue;
 double x=left+c.Left,y=top+c.Top;if(x+c.Width<=0||y+c.Height<=0)continue;
 seen.Add(c);
 double width=c.Width,height=c.Height;
 if(arranged.TryGetValue(c,out var cell)){x=left+cell.Left;y=top+cell.Top;width=cell.Width;height=cell.Height;}
 bool secret=c is F.TextBox text&&(text.UseSystemPasswordChar||text.PasswordChar!='\0');
 if(!views.TryGetValue(c,out var a)||a.secret!=secret){
 if(a!=null)page.Children.Remove(a.view);
 a=Make(c,secret);views[c]=a;page.Children.Add(a.view);
 Panel.SetZIndex(a.view,depth*2+(a.view is Border?0:1));}
 var v=a.view;v.IsEnabled=v is Terminal54||c.Enabled;
 if(parent!=previousPanel||parent.Width!=lastW||parent.Height!=lastH){
 v.Visibility=Visibility.Visible;
 Canvas.SetLeft(v,x);Canvas.SetTop(v,y);v.Width=width;v.Height=height;}
 Frame53(c,v);right=Math.Max(right,x+width);bottom=Math.Max(bottom,y+height);
 var tip=(form as Editor)?.Tip51(c)??manager?.Tip51(c);
 object hint=string.IsNullOrEmpty(tip)?c.AccessibleDescription:tip;
 if(hint==null&&c is F.Label)hint=c.Text;
 if(c is not Trend&&!Equals(v.ToolTip,hint))v.ToolTip=hint;
 a.refresh();
 if(v is not Terminal54&&c is F.Panel&&c is not Trend)Walk(c,x,y,depth+1);
 }}
 static void Fire(F.Control c,string name,EventArgs e){
 c.GetType().GetMethod(name,BindingFlags.NonPublic|BindingFlags.Instance)?.Invoke(c,new object[]{e});}
 void Run(Action action){if(reading||form.IsDisposed)return;
 try{action();Refresh();}catch(Exception ex){F.MessageBox.Show(ex.GetBaseException().Message,"ARK Manager");}}
 void BindKeys(F.Control c,Control v){
 v.PreviewKeyDown+=(o,e)=>{
 if(e.Key!=Key.Enter&&e.Key!=Key.Up&&e.Key!=Key.Down&&!(e.Key==Key.F&&Keyboard.Modifiers==ModifierKeys.Control))return;
 var k=new F.KeyEventArgs((F.Keys)KeyInterop.VirtualKeyFromKey(e.Key)|F.Control.ModifierKeys);
 Run(()=>Fire(c,"OnKeyDown",k));e.Handled=k.Handled||k.SuppressKeyPress;};
 c.Enter+=(o,e)=>{if(form.IsDisposed)return;v.Dispatcher.BeginInvoke(new Action(()=>{Refresh();if(v.IsVisible)v.Focus();c.Focused=false;}));};}
 Entry Make(F.Control c,bool secret){
 var a=new Entry{secret=secret,refresh=()=>{}};if(manager?.ConsolePage54(c)==true){a.view=new Terminal54(manager);return a;}
 double size=Math.Clamp(c.Font.SizeInPoints*1.30,11,30);
 if(c is F.Button b){
 var button=Act("",()=>Run(()=>{
 if(b.Text=="Guardar integraciones"||b.Text=="Probar Discord"){
 foreach(var pair in views.Where(x=>x.Key.Parent==b.Parent&&x.Key.Visible).ToArray()){
 var v=pair.Value.view;
 if(v is PasswordBox secretField)pair.Key.Text=secretField.Password;
 else if(v is TextBox field)pair.Key.Text=field.Text;
 else if(v is CheckBox tick&&pair.Key is F.CheckBox check)check.Checked=tick.IsChecked==true;
 }}
 b.PerformClick();}));a.view=button;
 button.Margin=new Thickness(1);button.Padding=new Thickness(2,0,2,0);button.MinHeight=0;
 button.FontSize=Math.Min(13,size);button.FontWeight=FontWeights.SemiBold;
 bool side=manager?.Side51(c.Parent)==true;
 if(side){button.HorizontalContentAlignment=HorizontalAlignment.Left;button.Padding=new Thickness(8,0,0,0);}
 button.IsDefault=form.AcceptButton==b;
 a.refresh=()=>{
 bool hot=b.BackColor.B>210&&b.BackColor.G>150&&b.BackColor.R<110;
 bool active=b.ForeColor.B>205&&b.ForeColor.G>145&&b.ForeColor.R<115;
 string label=b.Text.Trim();
 if(side){if((string)button.Tag==label+active)return;int n=Math.Clamp(Array.IndexOf(new[]{"Resumen","Servidor","Multiplicadores","Mods","Jugadores","Consola","Copias","Local y Playit","Dificultad","Diagnóstico","Editor INI","Herramientas","Crianza"},label),0,12);var icon=Txt51(((char)Convert.ToInt32(new[]{"E80F","E713","E9E9","E74C","E716","E756","E74E","E968","E9D9","E9D2","E70F","E90F","EB51"}[n],16)).ToString(),13,active?cyan:muted);icon.FontFamily=new FontFamily("Segoe MDL2 Assets");
 if((string)button.Tag!=label+active){button.Tag=label+active;button.Content=Row(icon,Txt51(label,12,active?cyan:pale));}}
 else if((string)button.Content!=label)button.Content=label;
 button.Background=hot?Ink("@action"):active?Ink("#253C4D"):Ink("#202126");
 button.BorderBrush=Ink(hot?cyan:active?"#36657B":side?"#202126":"#41424C");
 button.Foreground=hot?Ink("#102231"):Color51(b.ForeColor);
 if(label=="Detener"||label=="Reiniciar"||label=="Iniciar ARK"){
 button.Background=Ink(label=="Detener"?"#502833":label=="Reiniciar"?"#49391E":"#16483D");
 button.Foreground=Ink(label=="Detener"?"#FFAFB9":label=="Reiniciar"?"#FFD280":"#72EDC5");}
 if(!side)button.FontSize=Math.Min(Math.Min(size,13),Math.Max(10,(b.Width-6)/Math.Max(1,label.Length*.54)));};}
 else if(c is F.Label l){
 var t=Txt51("",size,pale,size>=16||c.Font.Bold);t.Margin=new Thickness(1,0,1,0);
 t.TextWrapping=TextWrapping.Wrap;t.VerticalAlignment=VerticalAlignment.Top;
 if(c.Font.Name=="Consolas"){t.FontFamily=new FontFamily("Consolas");t.TextAlignment=TextAlignment.Right;}
 var wrap=new Grid();wrap.Children.Add(t);a.view=wrap;
 a.refresh=()=>{t.Text=l.Text;t.Foreground=Color51(l.ForeColor);t.VerticalAlignment=l.TextAlign.ToString().StartsWith("Top")?VerticalAlignment.Top:VerticalAlignment.Center;
 if(form is Manager owner)owner.Caption55(l,t);
 if(wrap.ToolTip==null&&l.Text.Length>0)wrap.ToolTip=l.Text;};}
 else if(c is F.CheckBox chk){
 var toggle=new CheckBox{VerticalContentAlignment=VerticalAlignment.Center,FontSize=12};a.view=toggle;
 toggle.Click+=(s,e)=>Run(()=>chk.Checked=toggle.IsChecked==true);
 a.refresh=()=>{toggle.IsChecked=chk.Checked;toggle.Content=chk.Text;};}
 else if(c is F.TextBoxBase src){
 if(secret){
 var pwd=new PasswordBox{MaxLength=src.MaxLength,FontSize=13};a.view=pwd;BindKeys(src,pwd);
 pwd.PasswordChanged+=(s,e)=>{if(!reading)src.Text=pwd.Password;};
 a.refresh=()=>{if(pwd.Password!=src.Text)pwd.Password=src.Text;pwd.IsEnabled=src.Enabled&&!src.ReadOnly;};}
 else{
 var input=new TextBox{FontSize=Math.Min(14,size),AcceptsReturn=src.Multiline,AcceptsTab=src.AcceptsTab,MaxLength=src.MaxLength,VerticalContentAlignment=src.Multiline?VerticalAlignment.Top:VerticalAlignment.Center,TextWrapping=src.Multiline&&src.WordWrap?TextWrapping.Wrap:TextWrapping.NoWrap,VerticalScrollBarVisibility=src.Multiline?ScrollBarVisibility.Auto:ScrollBarVisibility.Hidden,HorizontalScrollBarVisibility=src.Multiline&&!src.WordWrap?ScrollBarVisibility.Auto:ScrollBarVisibility.Hidden};
 if(form is Editor rawEditor&&rawEditor.Raw51.Contains(src)){input.FontFamily=new FontFamily("Consolas");input.Foreground=Ink("#C2E2F5");input.SelectionChanged+=(s,e)=>{int row=input.GetLineIndexFromCharacterIndex(input.CaretIndex);if(row>=0&&row<input.LineCount){string current=input.GetLineText(row).Trim();input.CaretBrush=Ink(current.StartsWith("[")?cyan:current.StartsWith(";")?"#72D9AE":"#FFC36D");}};}
 if(src.Font.Name=="Consolas"||src is F.RichTextBox)input.FontFamily=new FontFamily("Consolas");
 if(form is Editor et55&&et55.Raw51.Contains(src))Details55.Syntax(input,false);else if(manager?.Report55(c)==true)Details55.Syntax(input,true);
 a.view=input;BindKeys(src,input);
 if(src is F.TextBox cmd&&cmd.AutoCompleteCustomSource.Count>0){
 input.ToolTip="Tab para completar el comando";
 input.PreviewKeyDown+=(o,e)=>{if(e.Key!=Key.Tab||string.IsNullOrWhiteSpace(input.Text))return;
 var choice=cmd.AutoCompleteCustomSource.FirstOrDefault(x=>x.StartsWith(input.Text,StringComparison.OrdinalIgnoreCase));
 if(choice!=null){input.Text=choice;input.CaretIndex=choice.Length;e.Handled=true;}};}
 bool typing=false;
 input.TextChanged+=(o,e)=>{if(!reading&&!typing){typing=true;try{src.Text=input.Text;}finally{typing=false;}}};
 input.SelectionChanged+=(o,e)=>{if(!reading&&!typing&&input.IsKeyboardFocusWithin&&!src.ReadOnly&&input.Text==src.Text)src.Select(input.SelectionStart,input.SelectionLength);};
 string last=null;
 a.refresh=()=>{input.IsReadOnly=src.ReadOnly;var s=src.Text;
 if(!typing&&last!=s){last=s;if(input.Text!=s){input.Text=s;if(src.ReadOnly&&src.Multiline)input.ScrollToEnd();}}
 if(!typing&&!src.ReadOnly&&src.Focused&&input.IsLoaded&&input.Text==s){input.Select(src.SelectionStart,src.SelectionLength);if(src.Multiline)input.ScrollToLine(Math.Max(0,input.GetLineIndexFromCharacterIndex(src.SelectionStart)));}};}}
 else if(c is F.ListBox||c is F.ComboBox){
 var list=c is F.ComboBox?null:c as F.ListBox;var combo=c as F.ComboBox;bool mod=manager?.Mods51(c)==true;
 bool edit=combo!=null&&combo.DropDownStyle!=F.ComboBoxStyle.DropDownList;
 Selector sel=list!=null?new ListBox():new ComboBox{IsEditable=edit,IsTextSearchEnabled=!edit};a.view=sel;sel.FontSize=12.5;
 sel.SelectionChanged+=(o,e)=>{if(reading||sel.SelectedIndex<0)return;int i=sel.SelectedIndex;Run(()=>{if(list!=null)list.SelectedIndex=i;else {combo.SelectedIndex=i;combo.Commit();}});};
 if(edit)sel.AddHandler(TextBox.TextChangedEvent,new TextChangedEventHandler((o,e)=>{if(!reading&&e.OriginalSource is TextBox tb)combo.Text=tb.Text;}));
 if(list!=null&&(mod||manager?.People55(c)==true))Details55.Items((ListBox)sel,mod);
 if(mod){BindMods((ListBox)sel);var template=new ItemsPanelTemplate(new FrameworkElementFactory(typeof(WrapPanel)));sel.SetValue(ItemsControl.ItemsPanelProperty,template);ScrollViewer.SetHorizontalScrollBarVisibility(sel,ScrollBarVisibility.Disabled);}
 if(list!=null&&(mod||manager?.People55(c)==true||manager?.IsCopies53(c)==true)){
 var style=new Style(typeof(ListBoxItem),Application.Current.TryFindResource(typeof(ListBoxItem)) as Style);
 style.Setters.Add(new Setter(FrameworkElement.MinHeightProperty,mod?58d:36d));
 if(mod)style.Setters.Add(new Setter(FrameworkElement.WidthProperty,210d));
 style.Setters.Add(new Setter(FrameworkElement.MarginProperty,new Thickness(2)));sel.ItemContainerStyle=style;}
 if(manager?.People55(c)==true){
 var context=new ContextMenu();var copyId=new MenuItem{Header="Copiar ID EOS"};copyId.Click+=(s,e)=>{if(sel.SelectedItem is string p)Run(()=>Clipboard.SetText(Core.Id(p)));};
 var copyName=new MenuItem{Header="Copiar nombre"};copyName.Click+=(s,e)=>{if(sel.SelectedItem is string p)Run(()=>Clipboard.SetText(Manager.PlayerD(p)));};
 sel.PreviewMouseRightButtonDown+=(s,e)=>{if(e.OriginalSource is DependencyObject d&&ItemsControl.ContainerFromElement(sel,d) is ListBoxItem row)row.IsSelected=true;};
 context.Items.Add(copyName);context.Items.Add(copyId);sel.ContextMenu=context;}
 if(manager?.IsCopies53(c)==true)sel.PreviewMouseMove+=(o,e)=>{if(e.OriginalSource is DependencyObject d&&ItemsControl.ContainerFromElement(sel,d) is ListBoxItem li){int idx=sel.ItemContainerGenerator.IndexFromContainer(li);if(idx>=0&&idx<list.Items.Count)li.ToolTip=list.Items[idx].ToString();}};
 string[] previous=null;var copies55=new Dictionary<string,string>();
 a.refresh=()=>{
 if(manager?.IsCopies53(c)==true&&list!=null&&list.Items.Count==0)copies55.Clear();
 string Backup55(string file){if(!copies55.TryGetValue(file,out var val))copies55[file]=val=Manager.Copy55(file);return val;}
 var values=(list!=null?list.Items.Cast<object>():combo.Items.Cast<object>()).Select(item=>mod?manager.Mod51(item):manager?.IsCopies53(c)==true?Backup55(item.ToString()):item.ToString()).ToArray();
 if(previous==null||!previous.SequenceEqual(values)){sel.ItemsSource=values;previous=values;}
 int i=list?.SelectedIndex??combo.SelectedIndex;
 if(sel.SelectedIndex!=i){sel.SelectedIndex=i;if(i>=0&&sel is ListBox lb)lb.ScrollIntoView(values[i]);}
 if(edit&&((ComboBox)sel).Text!=combo.Text)((ComboBox)sel).Text=combo.Text;};}
 else if(c is F.TrackBar track){
 var slider=new Slider{Minimum=track.Minimum,Maximum=track.Maximum,IsSnapToTickEnabled=true,TickFrequency=1};a.view=slider;
 slider.ValueChanged+=(o,e)=>Run(()=>{track.Value=(int)slider.Value;Fire(track,"OnScroll",EventArgs.Empty);});
 a.refresh=()=>slider.Value=track.Value;}
 else if(c is Trend chart){
 var graph=new Canvas{Background=Ink("#1F2027"),ClipToBounds=true};a.view=graph;graph.MouseMove+=(o,e)=>{var pts=chart.series;if(pts.Count==0)return;var j=Math.Clamp((int)Math.Round(e.GetPosition(graph).X/Math.Max(1,graph.ActualWidth)*(pts.Count-1)),0,pts.Count-1);graph.ToolTip="Muestra "+(j+1)+"    "+pts[j].ToString("0.00")+chart.suffix;};
 ToolTipService.SetInitialShowDelay(graph,80);string stamp="";
 a.refresh=()=>{var vals=chart.series;string hash=Look55.accent+chart.Width+"/"+chart.Height+"/"+string.Join(",",vals);if(stamp==hash)return;stamp=hash;graph.Children.Clear();
 var ink=Color51(chart.ink);var max=vals.Count==0?0:vals.Max();var h=Math.Max(1,graph.Height-31);
 for(int j=0;j<4;j++)graph.Children.Add(new System.Windows.Shapes.Line{X2=graph.Width,Y1=24+j*h/3,Y2=24+j*h/3,Stroke=Ink("#393C48")});
 graph.Children.Add(Txt51(vals.Count<2?"Esperando muestras":"Actual   "+vals.Last().ToString("0.0")+chart.suffix+"     ·     Media   "+vals.Average().ToString("0.0")+chart.suffix+"     ·     Pico   "+max.ToString("0.0")+chart.suffix,12,muted));
 var line=new System.Windows.Shapes.Polyline{Stroke=ink,StrokeThickness=2};for(int i=0;i<vals.Count;i++)line.Points.Add(new Point(i*(graph.Width-3.0)/Math.Max(1,vals.Count-1),24+h-h*vals[i]/Math.Max(1,max)));if(line.Points.Count>1){var fill=new System.Windows.Shapes.Polygon{Points=line.Points.Clone(),Fill=new LinearGradientBrush(((SolidColorBrush)ink).Color,Colors.Transparent,90),Opacity=.24};
 fill.Points.Add(new Point(graph.Width,graph.Height));fill.Points.Add(new Point(0,graph.Height));graph.Children.Add(fill);var dot58=new System.Windows.Shapes.Ellipse{Width=7,Height=7,Fill=ink};Canvas.SetLeft(dot58,line.Points.Last().X-4);Canvas.SetTop(dot58,line.Points.Last().Y-3);graph.Children.Add(dot58);}
 graph.Children.Add(line);};}
 else if(c is F.PictureBox photo){
 var img=new Image();a.view=img;System.Drawing.Image last=null;a.refresh=()=>{if(last==photo.Image)return;last=photo.Image;img.Source=null;if(last==null)return;
 using var mem=new MemoryStream();last.Save(mem,System.Drawing.Imaging.ImageFormat.Png);mem.Position=0;var bm=new BitmapImage();bm.BeginInit();bm.CacheOption=BitmapCacheOption.OnLoad;bm.StreamSource=mem;bm.EndInit();bm.Freeze();img.Source=bm;};}
 else{
 bool sidebar=manager?.Side51(c)==true;
 a.view=new Border{CornerRadius=new CornerRadius(sidebar?0:10),Background=sidebar?Ink("#202125"):Color51(c.BackColor),BorderBrush=Ink("#393B44"),BorderThickness=new Thickness(depthBorder(c))};}
 if(c.AccessibleDescription!=null&&form is Editor){
 a.view.MouseEnter+=(s,e)=>Fire(c,"OnMouseEnter",EventArgs.Empty);
 a.view.GotKeyboardFocus+=(s,e)=>Fire(c,"OnMouseEnter",EventArgs.Empty);}
 ToolTipService.SetShowDuration(a.view,22000);ToolTipService.SetInitialShowDelay(a.view,300);
 return a;}
 static int depthBorder(F.Control c)=>c.Parent is F.Form?0:1;
 void BindMods(ListBox list){
 int start=-1;Point pos=new Point();list.AllowDrop=true;
 int Hit(object target){if(target is DependencyObject d&&ItemsControl.ContainerFromElement(list,d) is ListBoxItem b)return list.ItemContainerGenerator.IndexFromContainer(b);return -1;}
 list.PreviewMouseLeftButtonDown+=(o,e)=>{start=Hit(e.OriginalSource);pos=e.GetPosition(list);};
 list.MouseDoubleClick+=(o,e)=>{if(Hit(e.OriginalSource)>=0)Run(manager.Alias51);};
 list.MouseMove+=(o,e)=>{if(start>=0&&e.LeftButton==MouseButtonState.Pressed&&(e.GetPosition(list)-pos).Length>7){int from=start;start=-1;DragDrop.DoDragDrop(list,new DataObject("ARK51.Mod",from),DragDropEffects.Move);}};
 list.Drop+=(o,e)=>{if(e.Data.GetDataPresent("ARK51.Mod")&&e.Data.GetData("ARK51.Mod") is int from)Run(()=>manager.Drag51(from,Hit(e.OriginalSource)));};}
}
