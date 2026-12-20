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
 var group=Cluster61.Load();var node=group.Find(profile);
 var ports=Ports612.Read(profile,group);
 var udp=new TextBox{Width=96,Text=ports.Udp.ToString(),Margin=new Thickness(5)};
 var tcp=new TextBox{Width=96,Text=ports.Rcon.ToString(),Margin=new Thickness(5)};
 var save=Act("Guardar puertos",()=>{
  if(Live50(profile)||Running("steamcmd"))throw new System.IO.IOException("Detén este mapa y espera a SteamCMD.");
  var parsed=Ports612.Parse(udp.Text,tcp.Text);
  Rcon614.Unique(profile,parsed.Rcon,profiles,group);Forget62(profile);
  if(node==null)parsed.Save(profile);
  else{
   Stopped();node.Port=parsed.Udp;node.Rcon=parsed.Rcon;group.Save(profiles);
  }
  choice=5;
 },true);
 var locked=Live50(profile)||Running("steamcmd")||(node!=null&&Running("ArkAscendedServer"));
 udp.IsEnabled=tcp.IsEnabled=save.IsEnabled=!locked;
 var path=Txt51(profile.Game,14,cyan,true);path.TextWrapping=TextWrapping.Wrap;
 var panel=Col(Txt51("Editar servidor   /   "+profile.Name,20,pale,true),
 Box(Col(Txt51(node==null?"Puertos del servidor":"Puertos del clúster",15,cyan,true),
 Row(Txt51("Juego UDP"),udp,Txt51("RCON TCP"),tcp,save),
 Txt51(locked?(node==null?"Detén el servidor y SteamCMD para editar.":"Detén ASA y SteamCMD para editar el clúster."):"Si usas Playit, actualiza el destino UDP. Mantén RCON privado.",12,muted)),8),
 Box(Col(Txt51("Ubicación actual de ASA",12,muted),path),10,"#1D2027"),
 Txt51("Si ya moviste la instalación, selecciona su nueva carpeta.",13),
 Act("Cambiar ubicación de ASA…",()=>choice=1,true),
 Txt51("Si quieres trasladarla ahora, elige una carpeta vacía. Se conservará el original.",13),
 Act("Copiar instalación y usar la nueva ubicación…",()=>choice=2),
 Act("Personalizar tarjeta y favorito",()=>choice=4),Row(Act("Renombrar servidor",()=>choice=3),Act("Cancelar",()=>choice=-1)));
 panel.Width=590;
 Shell52.Overlay(panel,()=>choice!=0,()=>choice=-1);
 if(choice<=0||copying||Chosen!=profile)return;
 if(choice==5){Display();feedback.Text=profile.Name+" · UDP "+udp.Text+" · RCON "+tcp.Text+" · Puertos guardados.";return;}
 if(choice==4)Card59(profile);else if(choice==3)RenameProfile();else Change(choice==2);
 }
}
