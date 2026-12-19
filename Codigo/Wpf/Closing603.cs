// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Windows;
using System.Windows.Controls;
using static Ui51;
internal static class ClosePolicy603{
 internal static int Parse(string setting)=>setting switch{"exit"=>1,"tray"=>2,_=>0};
 internal static int Current=>Parse(Session602.Read("CerrarX"));
 internal static void Save(int mode)=>Core.Write(Session602.FileFor("CerrarX"),mode switch{1=>"exit",2=>"tray",_=>"ask"});
}
static partial class Shell52{
 static bool asking603;
 internal static void Request603(){
 if(ending||closing56||switchFrom551!=null)return;
 if(exits.Count!=0){exits.Peek()();return;}
 if(asking603||stack.Count==0)return;
 asking603=true;
 try{
 int choice=ClosePolicy603.Current;
 if(choice==0||choice==2&&!tray58.Visible){
 choice=0;
 var hide=Act("Minimizar en la bandeja",()=>choice=2,true);hide.IsEnabled=tray58.Visible;
 var desc=Txt51(tray58.Visible?"En la bandeja seguirán funcionando las tareas del administrador. Haz doble clic en su icono para volver.":"El icono de bandeja no está disponible. Puedes cerrar el programa o volver al panel.",13,muted);
 desc.TextWrapping=TextWrapping.Wrap;
 var panel=Col(Txt51("¿Qué quieres hacer?",21,pale,true),desc,hide,Act("Cerrar completamente",()=>choice=1),Act("Cancelar",()=>choice=-1));
 panel.Width=420;
 Overlay(panel,()=>choice!=0,()=>choice=-1);
 }
 if(choice==2&&tray58.Visible)win.Hide();
 else if(choice==1)Exit56();
 }finally{asking603=false;}
 }
}
