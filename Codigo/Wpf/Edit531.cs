// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Windows;
using System.Windows.Controls;
using static Ui51;
partial class Servers43{
 internal void Route531(int section){
 if(copying)return;
 if(section==-1){rows=false;Display();return;}
 if(section==-2){Server43.Explore(Pick().Root);return;}
 Pick();Open(false,section);}
 void Edit531(Server43 profile){
 if(copying)return;
 int idx=profiles.IndexOf(profile);if(idx<0)return;
 Select50(idx);
 if(profile.Legacy){Stopped();Migrate50(profile);return;}
 int choice=0;
 var path=Txt51(profile.Game,14,cyan,true);path.TextWrapping=TextWrapping.Wrap;
 var panel=Col(Txt51("Editar servidor   /   "+profile.Name,20,pale,true),
 Box(Col(Txt51("Ubicación actual de ASA",12,muted),path),10,"#1D2027"),
 Txt51("Si ya moviste la instalación, selecciona su nueva carpeta.",13),
 Act("Cambiar ubicación de ASA…",()=>choice=1,true),
 Txt51("Si quieres trasladarla ahora, elige una carpeta vacía. Se conservará el original.",13),
 Act("Copiar instalación y usar la nueva ubicación…",()=>choice=2),
 Act("Personalizar tarjeta y favorito",()=>choice=4),Row(Act("Renombrar servidor",()=>choice=3),Act("Cancelar",()=>choice=-1)));
 panel.Width=590;
 Shell52.Overlay(panel,()=>choice!=0,()=>choice=-1);
 if(choice<=0||copying||Chosen!=profile)return;
 if(choice==4)Card59(profile);else if(choice==3)RenameProfile();else Change(choice==2);
 }
}
