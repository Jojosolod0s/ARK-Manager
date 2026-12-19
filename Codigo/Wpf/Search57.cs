// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Linq;
using static Ui51;
using F=Model52;

partial class Editor{
 internal void Jump57(int code,bool existing=true){
   int tab=code>=Search57.Setting?0:code-30;
   if(existing&&Pending()&&!Ask("Hay valores sin aplicar. ¿Continuar sin aplicarlos?"))return;
   ShowTab(tab);
   if(code<Search57.Setting)return;
   var hit=Search57.All.First(x=>x.route==code);
   groups.SelectedIndex=0;filter.Text=hit.key;RefreshValues();
   var at=shown.FindIndex(v=>v[2]==hit.key);
   if(at>=0){options.SelectedIndex=at;Details();}
 }
}
partial class Manager{
 internal void Route57(int n){
   if(n>=Search57.Setting)OpenEditorTab(0,n);
   else if(n>=30&&n<=38)OpenEditorTab(n-30);
   else if(n>=20&&n<=25)Open42Tab(n-20);
   else if(n==Search57.Quick)Simple56();
   else if(n==Search57.Guide){
     SelectServer();
     Shell52.OpenGuide57();
   }else Go52(n);
 }
}
static partial class Shell52{
 static Button magnify57;
 static bool searching57;
 internal static void OpenGuide57(){
   win.Dispatcher.BeginInvoke(new Action(()=>{
     if(stack.Count==0||exits.Count>0||ending)return;
     var home=InOverview?overview:stack.Last().model as Servers43;
     if(home!=null)try{home.Guide57();}catch(Exception e){F.MessageBox.Show(e.GetBaseException().Message);}
   }));
 }
 static void InstallSearch57(){
   win.PreviewKeyDown+=(o,e)=>{
     if(e.Key==Key.K&&Keyboard.Modifiers==ModifierKeys.Control){
       e.Handled=true;if(!e.IsRepeat)SearchPanel57();
     }
   };
 }
 static void SearchPanel57(){
   if(stack.Count==0||ending||closing56||searching57||exits.Count>0||switchFrom551!=null)return;
   var model=InOverview?(F.Form)overview:stack.Last().model;
   var home=model as Servers43;
   var m=model as Manager??model.Owner as Manager;
   if(home==null&&m==null)return;
   searching57=true;
   Hit57 hit=null;bool done=false;
   try{
     var field=new TextBox{Height=38,Margin=new Thickness(5),FontSize=15};
     var list=new ListBox{Height=322,Margin=new Thickness(5),FontSize=13};
     var summary=Txt51("",12,muted);
     var heading=Txt51("Buscar en ARK Manager",20,pale,true);
     var context=Txt51("Servidor   ·   "+(home?.ActiveName57??m?.Name52??"Sin seleccionar"),12,cyan);
     void Draw(){
       var items=Search57.Find(field.Text).ToArray();
       list.ItemsSource=items;if(items.Length>0){list.SelectedIndex=0;list.ScrollIntoView(items[0]);}
       summary.Text=items.Length==0?"Sin resultados. Prueba con «crecimiento», «Discord» o «mapa».":items.Length+" resultados     ·     ↑ ↓  Elegir      Enter  Abrir      Esc  Cancelar";
     }
     void Choose(){if(list.SelectedItem is Hit57 item){hit=item;done=true;}}
     field.TextChanged+=(s,e)=>Draw();
     list.MouseDoubleClick+=(s,e)=>{if(e.OriginalSource is DependencyObject d&&ItemsControl.ContainerFromElement(list,d) is ListBoxItem)Choose();};
     var panel=Col(heading,context,field,list,summary,Row(Act("Cancelar",()=>done=true),Act("Abrir",Choose,true)));
     panel.Width=730;
     panel.PreviewKeyDown+=(s,e)=>{
       if(e.Key==Key.Escape)done=true;
       else if(e.Key==Key.Enter)Choose();
       else if((e.Key==Key.Down||e.Key==Key.Up)&&list.Items.Count>0){
         list.SelectedIndex=Math.Clamp(list.SelectedIndex+(e.Key==Key.Down?1:-1),0,list.Items.Count-1);
         list.ScrollIntoView(list.SelectedItem);
       }else return;e.Handled=true;
     };
     panel.Loaded+=(s,e)=>Keyboard.Focus(field);
     Draw();Overlay(panel,()=>done,()=>done=true);
   }finally{searching57=false;}
   if(hit==null||model.IsDisposed||ending)return;
   try{
     var n=hit.route;
     if(n==Search57.Appearance){Toolbar551(Look55.Settings);return;}
     if(n==Search57.Notices){Toolbar551(History55);return;}
     if(home!=null){if(n==Search57.Guide||home.Catalog545().Length==0&&n!=-1)home.Guide57();else home.Route531(n);return;}
     if(model is Editor ed&&(n>=Search57.Setting||n>=30&&n<=38||n==13||n==11)){ed.Jump57(n==13?34:n==11?30:n);return;}
     if(m==null||m.IsDisposed)return;
     if(model==m)m.Route57(n);else Switch551(model,m,n);
   }catch(Exception ex){F.MessageBox.Show(ex.GetBaseException().Message);}
 }
}
