// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using F=Model52;
using static Ui51;

partial class Manager{
 internal F.Panel CurrentPage53=>pages[Current52];
 internal bool IsCopies53(F.Control c)=>c==copies;
}
partial class Editor{internal F.Panel CurrentPage53=>pages[current];}
sealed partial class Surface51{
 readonly Dictionary<F.Control,Rect> arranged=new();
 F.Panel active53;string fingerprint53;
 void Prepare53(){
 var m=form as Manager;var ed=form as Editor;
 var area=m!=null&&m.Current52>=0?m.CurrentPage53:ed!=null?ed.CurrentPage53:
 form.Controls.OfType<F.Panel>().FirstOrDefault(x=>x.Visible&&x.Width>=750&&x.Height>300);
 if(area==null||m?.ConsolePage54(area)==true||area==m?.Rates51||area==ed?.Breed51){active53=null;arranged.Clear();return;}
 var children=area.Controls.Where(c=>c.Visible).OrderBy(c=>c.Top).ToArray();
 if(children.Length==0){active53=null;arranged.Clear();return;}
 var stamp=area.Width+"x"+area.Height+string.Join("/",children.Select(c=>c.GetHashCode()+"."+c.Left+"."+c.Top+"."+c.Width+"."+c.Height));
 if(active53==area&&stamp==fingerprint53)return;
 active53=area;fingerprint53=stamp;arranged.Clear();
 double w=area.Width,h=area.Height;
 var back=new Canvas{ClipToBounds=true,IsHitTestVisible=false};
 frames53[area]=back;
 void card(double y,double end,string label=""){
 var box=new Border{Background=Ink("#2B2D35"),BorderBrush=Ink("#3A3E49"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(11),Width=w-18,Height=Math.Max(1,end-y)};
 if(m?.Current52==0&&y<12){
 box.Background=Servers43.Banner55(m.Selected545);
 box.Child=new Border{CornerRadius=new CornerRadius(10),Background=new System.Windows.Media.LinearGradientBrush(System.Windows.Media.Color.FromArgb(200,9,16,22),System.Windows.Media.Color.FromArgb(112,10,16,23),0)};
 }
 Canvas.SetLeft(box,9);Canvas.SetTop(box,y);back.Children.Add(box);
 if(label!=""){var caption=Txt51(label,13,cyan,true);Canvas.SetLeft(caption,23);Canvas.SetTop(caption,y+8);back.Children.Add(caption);}}
 void place(F.Control c,double x,double y,double width,double height)=>arranged[c]=new Rect(x,y,Math.Max(1,width),Math.Max(1,height));
 if(m!=null&&m.Current52==0&&h>=490&&children.All(c=>m.layout58.ContainsKey(c))){
 double extra=Math.Max(0,h-540),chartExtra=extra*.52;
 double header= h<540?54:80;
 card(6,header+78);
 void banner58(string text,double xx,double yy,double width,int size,string ink){
 var t=Txt51(text,size,ink,true);t.Width=Math.Max(1,width);Canvas.SetLeft(t,xx);Canvas.SetTop(t,yy);back.Children.Add(t);}
 banner58(Servers43.Map58(m.Selected545),22,10,w*.32,header>60?21:15,pale);
 if(header>60)banner58(m.Summary58(),22,41,w*.32,11,cyan);
 double graphTop=header+86,graphEnd=graphTop+117+chartExtra;
 card(graphTop,graphEnd);
 double ops=graphEnd+7;
 card(ops,h-66);card(h-59,h-5);
 double Scale58(int x)=>22+(x-22)*(w-44)/708;
 foreach(var c in children){
 var (xx,yy,cw,ch)=m.layout58[c];
 double x=Scale58(xx),wid=Scale58(xx+cw)-x;
 if(yy==10)place(c,w-178,header/2-14,152,35);
 else if(yy==9)place(c,w-366,header/2-20,180,47);
 else if(yy==20)place(c,w*.35,header/2-11,w*.65-375,27);
 else if(yy==59)place(c,x,header,wid,72);
 else if(yy==147)place(c,x,graphTop+3,wid,23);
 else if(yy==173)place(c,x,graphTop+28,wid,81+chartExtra);
 else if(yy==280)place(c,x,ops+7,wid,38);
 else if(yy==331)place(c,x,ops+47,wid,22);
 else if(yy==360)place(c,x,ops+70,wid,22);
 else if(yy==389)place(c,x,ops+93,wid,22);
 else if(yy==415)place(c,x,ops+118,wid,h-ops-192);
 else place(c,x,h-52,wid,39);
 }
 return;}
 if(m!=null&&m.Current52==6){
 card(6,84);card(94,202,"Programación automática");card(212,h-8,"Historial de copias");
 var labels=children.OfType<F.Label>().OrderBy(x=>x.Top).ToArray();
 place(labels[0],27,10,w-54,35);place(labels[1],27,43,w-54,37);
 place(labels[2],w*.45,131,w*.27,32);place(labels[3],30,165,w-60,30);
 place(labels[4],30,h-68,w-60,53);
 place(children.OfType<F.CheckBox>().First(),30,131,w*.30,32);
 place(children.OfType<F.TextBox>().First(),w*.33,131,w*.1,32);
 place(children.OfType<F.ListBox>().First(),26,250,w-52,h-379);
 var buttons=children.OfType<F.Button>().OrderBy(c=>c.Top).ThenBy(c=>c.Left).ToArray();
 place(buttons[0],w*.73,127,w*.27-28,39);
 for(int k=0;k<3;k++)place(buttons[k+1],26+k*(w-42)/3,h-116,(w-42)/3-10,39);
 return;}
 // Group controls along empty horizontal bands. Never split a spanning field or a table.
 var gaps=new List<(double at,double gap)>();double edge=0;
 foreach(var c in children){if(edge>0&&c.Top-edge>=7)gaps.Add(((edge+c.Top)/2,c.Top-edge));edge=Math.Max(edge,c.Bottom);}
 double first=children[0].Top;
 var cuts=new List<double>();
 foreach(var gap in gaps.OrderByDescending(g=>g.gap)){
 if(gap.at-first<44||edge-gap.at<38||cuts.Any(v=>Math.Abs(v-gap.at)<76))continue;
 cuts.Add(gap.at);if(cuts.Count==2)break;}
 cuts.Sort();double start=0;
 var rows=new List<F.Control[]>();
 foreach(var end in cuts.Append(double.MaxValue)){var row=children.Where(c=>c.Top>=start&&c.Top<end).ToArray();if(row.Length>0)rows.Add(row);start=end;}
 double extent=rows.Sum(row=>row.Max(c=>c.Bottom)-row.Min(c=>c.Top));
 double ratio=Math.Min(1,(h-12-8*(rows.Count-1)-rows.Count*16)/Math.Max(1,extent));
 ratio=Math.Max(.82,ratio);
 double surplus=Math.Max(0,h-12-8*(rows.Count-1)-16*rows.Count-extent*ratio);
 double y=6;
 foreach(var row in rows){
 double min=row.Min(c=>c.Top),max=row.Max(c=>c.Bottom);
 double pad=8+surplus/rows.Count/2;
 double end=y+pad*2+(max-min)*ratio;card(y,end);
 double left=Math.Min(18,row.Min(c=>c.Left)),right=Math.Max(w-18,row.Max(c=>c.Right));
 double sx=(w-52)/Math.Max(1,right-left);
 foreach(var c in row)place(c,26+(c.Left-left)*sx,y+pad+(c.Top-min)*ratio,c.Width*sx,c.Height*ratio);
 y=end+8;}
 }
 readonly Dictionary<F.Panel,Canvas> frames53=new();
 void Frame53(F.Control c,FrameworkElement view){
 if(c==active53&&view is Border b&&b.Child!=frames53[active53]){b.Background=Ink("#24252A");b.BorderThickness=new Thickness(0);b.Child=frames53[active53];}
 }
}
