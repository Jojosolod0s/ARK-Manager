// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Collections.Generic;
using static Ui51;
partial class Servers43{
 bool guiding57;
 internal string ActiveName57=>Chosen?.Name??"Sin seleccionar";
 internal void Guide57(){
   if(guiding57||copying||IsDisposed)return;
   guiding57=true;
   try{
     int choice=0;
     var selected=Chosen;
     bool agent=Running("playit")||Running("playitd")||Running("playit-gg");
     var panel=Col(Txt51(profiles.Count==0?"Bienvenido a ARK Manager":"Asistente de servidores",23,pale,true),
       Txt51("Puedes volver a esta guía desde Servidores en cualquier momento.",13,muted));
     panel.Width=790;
     var cards=new UniformGrid{Columns=2};
     void Card(int id,string title,string message,string button,bool enabled=true){
       var help=Txt51(message,13,muted);help.TextWrapping=TextWrapping.Wrap;help.MinHeight=57;
       var action=Act(button,()=>choice=id,id==1);action.IsEnabled=enabled;
       cards.Children.Add(Box(Col(Txt51(title,16,pale,true),help,action),11));
     }
     Card(1,profiles.Count>0?"Crear otro servidor":"Crear mi primer servidor","Elige una carpeta vacía y un mapa. Cada servidor tiene su propia instalación de ASA. Los datos de otros servidores se conservan.","Crear paso a paso");
     Card(2,"Vincular instalación","Selecciona la carpeta que contiene ASA o ShooterGame. El panel usará los archivos existentes sin volver a descargar el juego.","Buscar carpeta");
     Card(3,"Duplicar servidor",selected==null?"Primero vincula o instala un servidor. Después podrás elegir qué ajustes y mods copiar.":"Origen · "+selected.Name+". Elige otro mapa y copia los mods o la configuración. Necesitas espacio para otra instalación completa.","Elegir destino",selected!=null&&File.Exists(selected.Exe));
     Card(4,"Recuperar un catálogo","Importa un archivo Servidores50.tsv o Servidores.tsv anterior. Se agregan rutas disponibles sin sustituir el catálogo actual.","Revisar catálogo");
     panel.Children.Add(cards);
     var details=Txt51("Conexión local   ·   127.0.0.1:7777      /      "+(agent?"Agente Playit detectado · verifica el túnel":"Playit opcional para amigos fuera de tu red"),12,cyan);
     details.TextWrapping=TextWrapping.Wrap;panel.Children.Add(details);
     if(selected!=null)panel.Children.Add(Txt51(selected.Name+"   ·   "+(File.Exists(selected.Exe)?"ASA instalado":"ASA pendiente")+"   ·   "+(File.Exists(Path.Combine(selected.Home,"SteamCMD","steamcmd.exe"))?"SteamCMD encontrado":"SteamCMD sin detectar en el perfil"),12,muted));
     panel.Children.Add(Act("Volver a Servidores",()=>choice=-1));
     panel.PreviewKeyDown+=(o,e)=>{if(e.Key==Key.Escape){choice=-1;e.Handled=true;}};
     Shell52.Overlay(panel,()=>choice!=0,()=>choice=-1);
     if(choice<0||IsDisposed)return;
     if(choice==3){DuplicateServer();return;}
     if(choice==4){Import57();return;}
     int count=profiles.Count;
     Add(choice==2);
     if(profiles.Count>count)Next57(Chosen);
   }finally{guiding57=false;}
 }
 void Next57(Server43 profile){
   if(profile==null)return;
   bool installed=File.Exists(profile.Exe);int next=0;
   var body=Col(Txt51(profile.Name+"   ·   "+(installed?"Vinculado":"Perfil preparado"),20,cyan,true));
   body.Width=630;
   void Line(string s){var label=Txt51(s,13,pale);label.TextWrapping=TextWrapping.Wrap;body.Children.Add(Box(label,8));}
   Line(installed?"1   Revisa el mapa y la partida antes de iniciar.":"1   Abre Resumen y pulsa Instalar / actualizar ASA. SteamCMD se prepara si falta. Espera a que termine la descarga.");
   Line("2   En Servidor revisa el nombre de partida, los jugadores, la contraseña y RCON. Guarda los cambios.");
   Line("3   Pulsa Iniciar ARK y espera el estado Listo para jugar. Usa Este PC para jugar localmente o Copiar LAN para tu red.");
   Line("4   Para jugar desde otra red, configura un túnel de juego UDP en Local y Playit.gg. Comparte solo la dirección pública del juego.");
   var open=Act("Abrir Resumen",()=>next=1,true);open.IsEnabled=parked==null||parked.Selected532==profile;
   if(!open.IsEnabled)Line("Vuelve a Servidores. Detén el servidor activo antes de administrar la nueva instalación.");
   body.Children.Add(Row(Act("Volver a Servidores",()=>next=-1),open));
   Shell52.Overlay(body,()=>next!=0,()=>next=-1);
   if(next==1)Open(false);
 }
 void Import57(){
   var file=new Microsoft.Win32.OpenFileDialog{Title="Selecciona el catálogo anterior",Filter="Catálogo de ARK Manager|*.tsv"};
   if(file.ShowDialog(Shell52.win)!=true)return;
   if(!File.Exists(file.FileName)||new FileInfo(file.FileName).Length>1048576)throw new IOException("El archivo no está disponible o excede 1 MiB.");
   var found=Server43.Read(file.FileName);var combined=new List<Server43>(profiles);
   var report=Col();int result=0;
   foreach(var item in found){
     string note;
     try{
       if(item.Child||item.Legacy||profiles.Any(x=>Server43.Same(x.Home,item.Home)))throw new IOException("Ruta registrada o instalación compartida.");
       Server43.Unique(item,combined);Server43.CheckPath(item.Home);
       if(!File.Exists(item.Exe))throw new IOException("No se encontró el ejecutable de ASA.");
       combined.Add(item);note="Agregar";
     }catch(IOException ex){note="Omitir · "+ex.Message;}
     var line=Txt51(item.Name+"   ·   "+item.Home+"   /   "+note,12,muted);line.TextWrapping=TextWrapping.Wrap;report.Children.Add(line);
   }
   var list57=Scroll(report);list57.Width=680;list57.MaxHeight=380;
   int added=combined.Count-profiles.Count;
   var apply=Act("Agregar "+added+" al catálogo",()=>result=1,true);apply.IsEnabled=added>0;
   Shell52.Overlay(Col(Txt51("Revisar rutas del catálogo",19,pale,true),Txt51("Los mundos, las copias y las credenciales permanecen en su ubicación.",12,muted),list57,Row(Act("Cancelar",()=>result=-1),apply)),()=>result!=0,()=>result=-1);
   if(result!=1)return;
   int first=profiles.Count;Server43.Store(catalog,combined);profiles=combined;RefreshList(first);feedback.Text="Perfiles agregados · "+added;
 }
}
