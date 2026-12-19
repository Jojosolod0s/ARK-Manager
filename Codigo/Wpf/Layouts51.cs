// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using F=Model52;
using static Ui51;

partial class Manager {
 internal F.Panel Rates51=>pages[2];
 internal F.TextBox[] Fields51=>keys.Select(k=>rates[k]).ToArray();
 internal string[] Keys51=>keys;
 internal string[] Names51=>titles;
 internal void OpenBreed51()=>OpenEditorTab(4);
}
partial class Editor {
 internal F.Panel Breed51=>pages[4];
 internal F.TextBox[] Inputs51=>inputs;
 internal string[] Keys51=>breedKeys;
 internal F.Label[] Output51=>new[]{estimate,warning,guide};
 internal F.TextBox[] Raw51=>raw;
}
sealed partial class Surface51 {
 readonly Canvas decor=new Canvas();
 F.Control previousPanel;
 int lastW,lastH;
 void Layout51(){
 var m=form as Manager;var ed=form as Editor;
 var p=m?.Rates51??ed?.Breed51;
 if(p==null)return;
 if(ed!=null)foreach(var r in ed.Raw51)if(seen.Contains(r))Gutter(r);
 if(!seen.Contains(p)){decor.Visibility=Visibility.Collapsed;previousPanel=null;return;}
 if(previousPanel==p&&lastW==p.Width&&lastH==p.Height)return;
 previousPanel=p;lastW=p.Width;lastH=p.Height;
 if(decor.Parent==null){page.Children.Add(decor);Panel.SetZIndex(decor,30);}
 decor.Children.Clear();decor.Visibility=Visibility.Visible;
 var panel=views[p].view;
 double x=Canvas.GetLeft(panel),y=Canvas.GetTop(panel),w=p.Width,h=p.Height;
 Canvas.SetLeft(decor,x);Canvas.SetTop(decor,y);decor.Width=w;decor.Height=h;
 void Place(F.Control c,double left,double top,double width,double height){
 var v=views[c].view;Canvas.SetLeft(v,x+left);Canvas.SetTop(v,y+top);v.Width=width;v.Height=height;Panel.SetZIndex(v,32);}
 void Add(FrameworkElement v,double left,double top,double width,double height){
 Canvas.SetLeft(v,left);Canvas.SetTop(v,top);v.Width=width;v.Height=height;decor.Children.Add(v);}
 void Card(string label,double left,double top,double width,double height){
 var title=Txt51(label,14,cyan,true);title.VerticalAlignment=VerticalAlignment.Top;
 var b=Box(title,9,"#23252C");b.Margin=new Thickness(0);Add(b,left,top,width,height);}
 void Field(F.TextBox field,string title,string key,double left,double top,double width){
 double inputWidth=Math.Clamp(width*.27,90,160);
 var caption=Col(Txt51(title,13,pale,true),Txt51(key,11,muted));caption.ToolTip=views[field].view.ToolTip;
 Add(caption,left+8,top,width-inputWidth-26,48);Place(field,left+width-inputWidth-13,top+6,inputWidth,31);}
 double half=(w-46)/2;
 var items=p.Controls.Cast<F.Control>().Where(seen.Contains).ToArray();
 if(m!=null){
 var fields=m.Fields51;
 foreach(var l in items.OfType<F.Label>().Where(l=>m.Names51.Contains(l.Text)))views[l].view.Visibility=Visibility.Collapsed;
 Card("Progreso y mundo",16,108,half,h-183);Card("Crianza y reproducción",30+half,108,half,h-183);
 double gap=(h-227)/6;
 for(int i=0;i<10;i++)Field(fields[i],m.Names51[i],m.Keys51[i],i<6?16:30+half,150+(i%6)*gap,half);
 var link=Act("Calcular impronta   →",()=>Run(m.OpenBreed51));Add(link,44+half,h-139,half-28,43);
 }else{
 var fields=ed.Inputs51;
 foreach(var c in items.Where(c=>c.Top<150+(h-466)*.34))
 if(c.Top>=10)Place(c,c.Left,18+(c.Top-18)*400.0/(400+Math.Max(0,h-466)),c.Width,c.Height);
 foreach(var l in items.OfType<F.Label>().Where(l=>l.Text.EndsWith("×")))views[l].view.Visibility=Visibility.Collapsed;
 Card("Crianza e impronta",16,150,half,h-214);
 Card("Estimación para la especie elegida",30+half,150,half,h-214);
 var labels=new[]{"Crecimiento ×","Incubación ×","Intervalo ×","Impronta ×","Bono de atributos ×"};
 double dy=(h-251)/5;
 for(int i=0;i<5;i++)Field(fields[i],labels[i],ed.Keys51[i],16,186+dy*i,half);
 var output=ed.Output51;
 var meter=new ProgressBar{Minimum=0,Maximum=100,Foreground=Ink(cyan),Background=Ink("#151923"),BorderThickness=new Thickness(0),ToolTip="Impronta estimada por cuidado"};string lastOutput55=null;void Measure55(){if(lastOutput55==output[0].Text)return;lastOutput55=output[0].Text;var found=System.Text.RegularExpressions.Regex.Match(lastOutput55,@"([0-9]+(?:[.,][0-9]+)?) *%");meter.Value=found.Success?Math.Min(100,double.Parse(found.Groups[1].Value.Replace(',','.'),System.Globalization.CultureInfo.InvariantCulture)):0;}Measure55();Add(meter,half+48,181,half-52,4);meter.LayoutUpdated+=(s,e)=>{if(meter.IsVisible)Measure55();};
 Place(output[0],half+46,188,half-32,dy*2.2);
 Place(output[1],half+46,188+dy*2.2,half-32,dy*1.25);
 Place(output[2],half+46,188+dy*3.45,half-32,dy*1.5);
 foreach(var c in items.Where(c=>c.Top>=h*.70&&c is F.Button))Place(c,c.Left,h-54,c.Width,39);
 foreach(var c in items.OfType<F.Label>().Where(l=>l.Text.StartsWith("Estimaciones globales")))Place(c,c.Left,h-59,c.Width,50);
 }}
 void Gutter(F.TextBox raw){
 if(views[raw].view is not TextBox t||!t.IsLoaded||t.LineCount<=0)return;
 var label=raw.Parent.Controls.OfType<F.Label>().FirstOrDefault(l=>l.Left<25&&l.Height>260);
 if(label==null||!views.ContainsKey(label))return;
 var g=(TextBlock)((Grid)views[label].view).Children[0];
 var start=t.GetFirstVisibleLineIndex();var end=t.GetLastVisibleLineIndex();if(start<0||end<start)return;
 g.Text=string.Join("\n",Enumerable.Range(start+1,end-start+1));g.FontSize=t.FontSize;g.VerticalAlignment=VerticalAlignment.Top;
 }
}
