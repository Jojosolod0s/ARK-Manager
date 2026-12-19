// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Threading;
namespace Model52;
enum AnchorStyles{Left=1,Right=2,Top=4,Bottom=8}
enum BorderStyle{FixedSingle,None} enum ComboBoxStyle{DropDown,DropDownList}
enum DialogResult{None,Cancel,No,OK,Yes} enum DockStyle{None,Fill} enum FormBorderStyle{FixedDialog} enum FormStartPosition{CenterParent,CenterScreen}
enum Keys{Enter=13,Down=40,Up=38,F=70,Control=65536}
enum MessageBoxButtons{OK,YesNo,YesNoCancel} enum MessageBoxIcon{Question,Warning} enum MessageBoxDefaultButton{Button1,Button2,Button3}
enum ScrollBars{Both,None,Vertical} enum ToolTipIcon{Info} enum PictureBoxSizeMode{Zoom} enum AutoScaleMode{None} enum FlatStyle{Flat} enum Appearance{Button} enum FormWindowState{Normal,Minimized}
enum EnvironmentSpecial{Desktop} enum Cursors{Hand}
class KeyEventArgs(Keys keys):EventArgs{public Keys KeyCode=>keys&~Keys.Control;public bool Control=>keys.HasFlag(Keys.Control);public bool SuppressKeyPress,Handled=false;}
class ToolTip:IDisposable{public int InitialDelay,AutoPopDelay,ReshowDelay;public bool ShowAlways;public string GetToolTip(Control c)=>c.tip;public void SetToolTip(Control c,string t)=>c.tip=t;public void Dispose(){}}
class Timer:DispatcherTimer,IDisposable{public new int Interval{set=>base.Interval=TimeSpan.FromMilliseconds(value);}public void Dispose()=>Stop();}
class Children(Control parent):List<Control>{
 public new void Add(Control c){c.Parent?.Controls.Remove(c);base.Add(c);c.Parent=parent;if(c.Dock==DockStyle.Fill)c.Size=parent.Size;}
 public new void AddRange(IEnumerable<Control> a){foreach(var c in a)Add(c);}
 public new void Remove(Control c){if(base.Remove(c))c.Parent=null;}
 public new void Clear(){foreach(var c in this)c.Parent=null;base.Clear();}
}
class Control:IDisposable{
 public Control(){Controls=new(this);}
 public Children Controls;public Control Parent;public object Tag;public string tip,AccessibleName,AccessibleDescription;
 public int Left,Top;Size size=new(100,26);
 public Size Size{get=>size;set{var dx=value.Width-size.Width;var dy=value.Height-size.Height;if(dx==0&&dy==0)return;size=value;
 foreach(var c in Controls.ToArray()){if(c.Dock==DockStyle.Fill)c.Size=value;else{
 if(c.Anchor.HasFlag(AnchorStyles.Right)){if(c.Anchor.HasFlag(AnchorStyles.Left))c.Width+=dx;else c.Left+=dx;}
 if(c.Anchor.HasFlag(AnchorStyles.Bottom)){if(c.Anchor.HasFlag(AnchorStyles.Top))c.Height+=dy;else c.Top+=dy;}}}
 Resize?.Invoke(this,EventArgs.Empty);ClientSizeChanged?.Invoke(this,EventArgs.Empty);}}
 public Size ClientSize{get=>Size;set=>Size=value;}public int Width{get=>size.Width;set=>Size=new(value,Height);}public int Height{get=>size.Height;set=>Size=new(Width,value);}
 public int Right=>Left+Width;public int Bottom=>Top+Height;public Point Location{get=>new(Left,Top);set{Left=value.X;Top=value.Y;}}
 public Rectangle Bounds{get=>new(Location,Size);set{Location=value.Location;Size=value.Size;}}public void SetBounds(int x,int y,int w,int h)=>Bounds=new(x,y,w,h);
 public bool AutoScroll,DoubleBuffered,AutoSize,IsDisposed;public Size AutoScrollMinSize,MinimumSize;public Point AutoScrollPosition;
 public AnchorStyles Anchor=AnchorStyles.Left|AnchorStyles.Top;public DockStyle Dock;public BorderStyle BorderStyle;public Cursors Cursor;
 public Color BackColor=Color.FromArgb(43,44,50),ForeColor=Color.White;
 Font font;public Font Font{get=>font??Parent?.Font??SystemFonts.DefaultFont;set=>font=value;}
 public event EventHandler Resize,ClientSizeChanged,TextChanged,VisibleChanged,Disposed,Click,MouseEnter,Enter;public event EventHandler<KeyEventArgs> KeyDown;
 protected void OnMouseEnter(EventArgs e)=>MouseEnter?.Invoke(this,e);protected void OnKeyDown(KeyEventArgs e)=>KeyDown?.Invoke(this,e);
 string text="";public virtual string Text{get=>text;set{if(text==(value??""))return;text=value??"";TextChanged?.Invoke(this,EventArgs.Empty);}}
 bool visible=true,enabled=true;public bool Enabled{get=>enabled&&(Parent?.Enabled??true);set=>enabled=value;}
 public bool Visible{get=>visible&&(Parent?.Visible??true);set{if(visible==value)return;visible=value;VisibleChanged?.Invoke(this,EventArgs.Empty);}}
 public DialogResult DialogResult;public void PerformClick(){if(!Enabled)return;Click?.Invoke(this,EventArgs.Empty);if(DialogResult!=0&&this is Button){Control c=this;while(c.Parent!=null)c=c.Parent;c.DialogResult=DialogResult;}}
 public static Keys ModifierKeys=>System.Windows.Input.Keyboard.Modifiers.HasFlag(System.Windows.Input.ModifierKeys.Control)?Keys.Control:0;
 public bool Focused,IsHandleCreated=true;public void Focus(){Focused=true;Enter?.Invoke(this,EventArgs.Empty);}
 public void BeginInvoke(Delegate d)=>Dispatcher.CurrentDispatcher.BeginInvoke(d);
 public virtual void Dispose(){if(IsDisposed)return;IsDisposed=true;Parent?.Controls.Remove(this);foreach(var c in Controls.ToArray())c.Dispose();Disposed?.Invoke(this,EventArgs.Empty);}
 public void SuspendLayout(){}public void ResumeLayout(bool layout=true){}public void BringToFront(){}public void Invalidate(bool children=false){}
}
class Panel:Control{}
class Label:Control{public bool AutoEllipsis,UseMnemonic;public ContentAlignment TextAlign=ContentAlignment.MiddleLeft;}
class Button:Control{public FlatStyle FlatStyle;public class Edge{public int BorderSize;}public Edge FlatAppearance=new();}
class CheckBox:Control{public ContentAlignment TextAlign;public Appearance Appearance;public FlatStyle FlatStyle;bool check;public event EventHandler CheckedChanged;public bool Checked{get=>check;set{if(check==value)return;check=value;CheckedChanged?.Invoke(this,EventArgs.Empty);}}}
class TextBoxBase:Control{
 public override string Text{get=>base.Text;set{SelectionStart=SelectionLength=0;base.Text=value;}}
 public int MaxLength,SelectionStart,SelectionLength;public char PasswordChar=default;public ScrollBars ScrollBars;public bool Multiline,ReadOnly,AcceptsTab,UseSystemPasswordChar,HideSelection,WordWrap=true,DetectUrls;
 public int TextLength=>Text.Length;public string[] Lines{get=>Text.Replace("\r","").Split('\n');set=>Text=string.Join("\r\n",value);}
 public void Select(int i,int n){SelectionStart=i;SelectionLength=n;}public void SelectAll()=>Select(0,TextLength);
 public void Clear()=>Text="";public void AppendText(string s)=>Text+=s;public void ScrollToCaret(){}public int GetCharIndexFromPosition(Point p)=>0;
 public int GetLineFromCharIndex(int i)=>Text.Take(i).Count(x=>x=='\n');public int GetFirstCharIndexFromLine(int l){int i=0;while(l-->0)i=Text.IndexOf('\n',i)+1;return i;}
}
class TextBox:TextBoxBase{public List<string> AutoCompleteCustomSource=new();}class RichTextBox:TextBoxBase{public Color SelectionColor;}
class ListBox:Control{
 public class Choices(ListBox l):List<object>{public new int Add(object o){base.Add(o);return Count-1;}public new void Clear(){base.Clear();l.SelectedIndex=-1;}public new void RemoveAt(int i){base.RemoveAt(i);if(l.SelectedIndex>=i)l.SelectedIndex=-1;}}
 public Choices Items;public ListBox(){Items=new(this);}public bool HorizontalScrollbar,IntegralHeight;public int ItemHeight,TopIndex=0;
 public event EventHandler SelectedIndexChanged;int index=-1;
 public int SelectedIndex{get=>index<Items.Count?index:-1;set{if(value==index)return;index=value>=0&&value<Items.Count?value:-1;base.Text=SelectedItem?.ToString()??"";SelectedIndexChanged?.Invoke(this,EventArgs.Empty);}}
 public object SelectedItem{get=>SelectedIndex<0?null:Items[index];set=>SelectedIndex=Items.IndexOf(value);}
 public void BeginUpdate(){}public void EndUpdate(){}
}
class ComboBox:ListBox{public FlatStyle FlatStyle;public event EventHandler SelectionChangeCommitted;public void Commit()=>SelectionChangeCommitted?.Invoke(this,EventArgs.Empty);public ComboBoxStyle DropDownStyle;public override string Text{get=>base.Text;set{if(value==base.Text)return;SelectedIndex=Items.IndexOf(value);base.Text=value;}}}
class TrackBar:Control{public int Value,Minimum=0,Maximum,TickFrequency;public event EventHandler Scroll;protected void OnScroll(EventArgs e)=>Scroll?.Invoke(this,e);}
class PictureBox:Control{public Image Image;public PictureBoxSizeMode SizeMode;}
class Form:Panel{
 public Icon Icon;public Form Owner;public FormStartPosition StartPosition;public AutoScaleMode AutoScaleMode;public FormBorderStyle FormBorderStyle;public bool MaximizeBox,MinimizeBox;public Button AcceptButton,CancelButton;public FormWindowState WindowState=FormWindowState.Normal;public Rectangle RestoreBounds=>Bounds;
 public event EventHandler FormClosed,Shown;public event EventHandler<System.ComponentModel.CancelEventArgs> FormClosing;
 public void Close(){if(IsDisposed)return;var e=new System.ComponentModel.CancelEventArgs();FormClosing?.Invoke(this,e);if(e.Cancel)return;FormClosed?.Invoke(this,EventArgs.Empty);Dispose();Shell52.Pop(this);}
 public void Show(){Visible=true;Shell52.Push(this);}public void Hide()=>Visible=false;public void Activate()=>Shell52.Restore();
 public void Ready()=>Shown?.Invoke(this,EventArgs.Empty);
 public DialogResult ShowDialog(Form parent){Owner=parent;Show();Shell52.Wait(()=>{if(DialogResult!=0&&!IsDisposed)Close();return IsDisposed;},this);return DialogResult;}
}
