// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Model52;

// Keep immutable design coordinates. Only the inner canvas grows, so a small
// window can scroll without including scroll offsets in later layouts.
internal sealed class Diseno {
 readonly Dictionary<Control,Rectangle> original=new Dictionary<Control,Rectangle>();
 readonly Panel canvas=new Panel();
 readonly Form form;
 readonly Size basis;
 readonly List<Panel> pages;
 readonly Panel nav,body;
 bool working;
 static int Edge(int v,int size,int extra,int margin){
 return v+(int)Math.Round(extra*Math.Min(1,Math.Max(0,(v-margin)/(double)(size-2*margin))));}
 public Diseno(Form window,List<Panel> list,Panel sidebar=null,Panel main=null){
 form=window;pages=list;nav=sidebar;body=main;basis=form.AutoScrollMinSize;
 form.SuspendLayout();
 var roots=form.Controls.Cast<Control>().ToArray();
 canvas.Size=basis;
 foreach(var c in roots){original[c]=c.Bounds;canvas.Controls.Add(c);}
 if(nav!=null)foreach(Control c in nav.Controls)original[c]=c.Bounds;
 foreach(var p in pages)foreach(Control c in p.Controls){
 original[c]=c.Bounds;
 if(c is Panel)foreach(Control x in c.Controls)original[x]=x.Bounds;}
 form.Controls.Add(canvas);
 form.ResumeLayout(true);
 form.ClientSizeChanged+=(o,e)=>Fit();
 form.Shown+=(o,e)=>Fit();
 Fit();}
 static int Stretch(int pos,int a,int b,int extra){
 return (int)Math.Round(extra*Math.Max(0,Math.Min(1,(pos-a)/(double)(b-a))));}
 static int Shift(bool editor,int page,int y,int extra){
 if(editor){
 switch(page){
 case 3:return Stretch(y,244,386,extra);
 case 5:case 6:return Stretch(y,56,415,extra);
 case 8:return Stretch(y,62,445,extra);
 default:return Stretch(y,18,418,extra);}
 }
 switch(page){
 case 0:return Stretch(y,173,266,extra*3/5)+Stretch(y,415,477,extra-extra*3/5);
 case 3:return Stretch(y,200,415,extra);
 case 4:return Stretch(y,115,228,extra/2)+Stretch(y,413,523,extra-extra/2);
 case 5:return Stretch(y,113,373,extra*3/4)+Stretch(y,382,467,extra-extra*3/4);
 case 6:return Stretch(y,206,402,extra);
 case 9:return Stretch(y,113,466,extra);
 default:return Stretch(y,106,493,extra);}
 }
 void Fit(){
 if(working||form.IsDisposed||form.WindowState==FormWindowState.Minimized)return;
 working=true;canvas.SuspendLayout();
 try{
 int dx=Math.Max(0,form.ClientSize.Width-basis.Width);
 int dy=Math.Max(0,form.ClientSize.Height-basis.Height);
 canvas.Size=new Size(basis.Width+dx,basis.Height+dy);
 bool editor=body==null;
 foreach(Control c in canvas.Controls){
 var r=original[c];
 if(editor){
 int left=Edge(r.Left,968,dx,14);
 c.SetBounds(left,r.Top+(r.Top>=570?dy:0),Edge(r.Right,968,dx,14)-left,r.Height+(c is Panel?dy:0));
 }else if(c==nav){
 nav.Height=r.Height+dy;
 foreach(Control button in nav.Controls)if(button is Button){
 var nr=original[button];
 int pad=Math.Min(15,dy/18);
 int top=nr.Y>=544?nr.Y+dy-(nr.Y==586?pad/2:pad):nr.Y+(nr.Y-86)/41*pad;
 button.SetBounds(nr.X,top,nr.Width,nr.Height+pad/2);}
 }
 else if(c is Button)c.Left=r.X+dx;
 else c.SetBounds(r.Left,r.Top+(r.Top>610?dy:0),r.Width+dx,r.Height+(c==body?dy:0));
 }
 for(int i=0;i<pages.Count;i++){
 var page=pages[i];page.SuspendLayout();
 foreach(Control c in page.Controls){
 var r=original[c];int width=editor?940:754,margin=editor?18:22;
 int x=Edge(r.X,width,dx,margin),right=Edge(r.Right,width,dx,margin);
 int shift=Shift(editor,i,r.Y,dy);
 bool fill=c is RichTextBox||c is Trend||(c is ListBox&&!(c is ComboBox))||(c is TextBox&&((TextBox)c).Multiline)||editor&&(i==5||i==6)&&c is Label&&r.Height>300;
 int h=r.Height+(fill?Shift(editor,i,r.Bottom,dy)-shift:0);
 if(editor&&(i==5||i==6)&&r.X==10&&r.Height>300)right=Edge(74,width,dx,margin)-7;
 c.SetBounds(x,r.Y+shift,right-x,h);
 if(c is Panel)foreach(Control child in c.Controls)child.Width=original[child].Width+c.Width-r.Width;
 if(c is Trend)c.Invalidate();
 }
 page.ResumeLayout(true);}
 }finally{canvas.ResumeLayout(true);working=false;}}
}
