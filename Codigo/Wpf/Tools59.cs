// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.IO.Compression;
using System.Threading.Tasks;
using static Ui51;
internal static class Policy59{
 internal static string[] Prune(string directory,int limit,long budget){
 var files=new DirectoryInfo(directory).GetFiles("Auto-*.zip").Where(x=>System.Text.RegularExpressions.Regex.IsMatch(x.Name,@"^Auto-\d{8}-\d{6}-\d{3}\.zip$")&&!File.Exists(x.FullName+".keep")&&(x.Attributes&FileAttributes.ReparsePoint)==0).OrderByDescending(x=>x.Name).ToArray();
 long used=0;int n=0;
 foreach(var f in files){if(n>0&&(n>=limit||budget>0&&used+f.Length>budget))break;used+=f.Length;n++;}
 return files.Skip(n).Select(x=>x.FullName).ToArray();
 }
 internal static string Disk(long free)=>free<0?"Sin lectura":free<10737418240L?"Poco espacio · "+Transfer58.Space(free):Transfer58.Space(free);
}
partial class Manager{
 internal void Options59(){
 bool done=false;var selected=copies.SelectedItem as string;
 var before=new CheckBox{Content="Copia verificada antes de actualizar o validar ASA manualmente",IsChecked=Config41("BeforePatch59")!="False",Margin=new Thickness(6)};
 var compression=new ComboBox{ItemsSource=new[]{"Rápida","Óptima","Sin compresión"},SelectedIndex=Math.Clamp(Num42(Config41("Compression59"),0,2,0),0,2),Height=33,Margin=new Thickness(5)};
 var budget=new TextBox{Text=Config41("Budget59","0"),Width=94,Height=32};
 var protect=new CheckBox{Content="Proteger la selección de la limpieza automática",IsEnabled=selected!=null,IsChecked=selected!=null&&File.Exists(selected+".keep"),Margin=new Thickness(5)};
 var destination=Txt51(Config41("Mirror59","Sin segunda ubicación"),12,cyan);destination.TextWrapping=TextWrapping.Wrap;
 var mirror=Config41("Mirror59");
 var pick=Act("Elegir carpeta…",()=>{var d=new Microsoft.Win32.OpenFolderDialog{Title="Segunda ubicación para copias manuales y automáticas"};if(d.ShowDialog(Shell52.win)==true){Require(!Server43.Inside(d.FolderName,profile.Home)&&!Server43.Inside(d.FolderName,dir),"Elige una ubicación externa al servidor y sus copias.");mirror=d.FolderName;destination.Text=mirror;}});
 var save=Act("Guardar",()=>{
 Require(int.TryParse(budget.Text,out var gb)&&gb>=0&&gb<=100000,"Indica un límite entre 0 y 100000 GiB.");
 Require(!busy,"Espera a que termine la tarea.");
 if(gb>0&&gb.ToString()!=Config41("Budget59")&&!Ask("La próxima copia automática eliminará archivos Auto antiguos sin protección para respetar el límite. ¿Continuar?"))return;
 if(selected!=null&&File.Exists(selected)){
 if(protect.IsChecked==true){if(!File.Exists(selected+".keep"))File.WriteAllText(selected+".keep","ARK Manager");}else if(File.Exists(selected+".keep")&&File.ReadAllText(selected+".keep")=="ARK Manager")File.Delete(selected+".keep");}
 Keep("Mirror59",mirror);Keep("BeforePatch59",before.IsChecked.ToString());Keep("Budget59",gb.ToString());Keep("Compression59",compression.SelectedIndex.ToString());done=true;Note("Política de copias guardada.");
 },true);
 var p=Col(Txt51("Protección de partidas",21,pale,true),before,Txt51("Compresión de copias manuales y automáticas"),compression,Row(Txt51("Límite para Auto sin proteger en GiB · 0 sin límite"),budget),Txt51("Se conserva al menos la última copia automática sin proteger.",12,muted),Box(Col(Txt51(selected==null?"Selecciona una copia antes de abrir estas opciones":Path.GetFileName(selected)),protect)),Txt51("Segunda ubicación · copias manuales y automáticas"),destination,Row(pick,Act("Desactivar",()=>{mirror="";destination.Text="Sin segunda ubicación";})),Row(save,Act("Cerrar",()=>done=true)));
 p.Width=590;Shell52.Overlay(p,()=>done,()=>done=true);
 }
 internal void Copy59(string target){
 var level=Config41("Compression59") switch{"1"=>CompressionLevel.Optimal,"2"=>CompressionLevel.NoCompression,_=>CompressionLevel.Fastest};
 Core.Backup(saved,target,level);Verify42(target);
 var mirror=Config41("Mirror59");if(mirror=="")return;
 try{
 Require(Directory.Exists(mirror)&&!Server43.Inside(mirror,profile.Home)&&!Server43.Inside(mirror,dir),"Revisa la segunda ubicación.");
 var folder=Path.Combine(mirror,Path.GetFileName(dir));Directory.CreateDirectory(folder);
 var dest=Path.Combine(folder,Path.GetFileName(target));
 File.Copy(target,dest);File.Copy(target+".sha256",dest+".sha256");Verify42(dest);
 }catch(Exception e){throw new IOException("Copia local verificada. Falló la segunda copia. "+e.Message);}
 }
 string Scan59(){
 var text="Revisión previa al inicio\r\n";
 text+="ASA   /   "+(!File.Exists(exe)?"Falta el ejecutable · instala desde Resumen":new FileInfo(exe).Length==0?"Ejecutable vacío · valida en Consola":"Ejecutable presente")+"\r\n";
 text+="SteamCMD   /   "+(File.Exists(Path.Combine(steam,"steamcmd.exe"))?"Instalado":"Se descargará al actualizar")+"\r\n";
 text+="Unidad de ASA   /   "+Policy59.Disk(Transfer58.Free(game))+"\r\nCopias   /   "+Policy59.Disk(Transfer58.Free(dir))+"\r\n";
 if(!Storage532.Files(profile,dir).Any())text+="Sin copia local · crea una desde Copias antes de modificar el servidor.\r\n";
 if(File.Exists(Path.Combine(local41,"Pendiente59")))text+="Actualización interrumpida · valida ASA en Consola → SteamCMD.\r\n";
 return text;
 }
}
partial class Servers43{
 static string StylePath59(Server43 p)=>Path.Combine(Storage532.Base,"Panel41","Tarjetas59",Storage532.Id(p)+".txt");
 static (bool star,string color) Style59(Server43 p){
 try{var s=Core.Read(StylePath59(p)).Split('|');return(s[0]=="1",s.Length==2&&System.Text.RegularExpressions.Regex.IsMatch(s[1],@"^#[A-Fa-f0-9]{6}$")?s[1]:"");}catch{return(false,"");}
 }
 void Card59(Server43 p){
 if(copying||!profiles.Contains(p))return;
 var style=Style59(p);var colors=new[]{"","#50D9AC","#76B9FF","#BF99FF","#F7B752","#F08495"};
 var star=new CheckBox{Content="Favorito · mostrar primero",IsChecked=style.star,Margin=new Thickness(8)};
 var color=new ComboBox{ItemsSource=new[]{"Tema","Menta","Azul","Violeta","Ámbar","Coral"},SelectedIndex=Math.Max(0,Array.IndexOf(colors,style.color)),Height=34};
 bool done=false;
 var form=Col(Txt51(p.Name,19,cyan,true),star,Txt51("Color de la tarjeta"),color,Txt51(File.Exists(p.Exe)?"Ejecutable de ASA presente":"Instalación pendiente o incompleta",13,muted),Row(Act("Guardar",()=>{Core.Write(StylePath59(p),(star.IsChecked==true?"1":"0")+"|"+colors[color.SelectedIndex]);done=true;},true),Act("Cerrar",()=>done=true)));
 form.Width=420;Shell52.Overlay(form,()=>done,()=>done=true);Display();
 }
}
