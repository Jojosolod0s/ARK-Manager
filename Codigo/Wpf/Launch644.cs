// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using static Ui51;

internal static class Launch644 {
 internal static string FileFor(Server43 profile)=>Path.Combine(Storage532.Folder(profile,"Panel41"),"Launch644.txt");
 internal static string Read(Server43 profile)=>Core.Read(FileFor(profile));
 static readonly HashSet<string> managed=new HashSet<string>(("port queryport peerport rconport rconenabled sessionname serverpassword serveradminpassword map mods activemods winlivemaxplayers maxplayers serverplatform exclusivejoin clusterid clusterdirectory clusterdir clusterdirOverride notransferfromfiltering nobattleye battleye stdout log fullstdoutlogoutput serverpve listen").Split(' '),StringComparer.OrdinalIgnoreCase);
 internal static string Normalize(string input){
  if(input.Length>2048)throw new IOException("Máximo 2048 caracteres adicionales.");
  var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  var parts=new List<string>();
  foreach(var token in input.Split(new[]{' ','\t','\r','\n'},StringSplitOptions.RemoveEmptyEntries)){
   var hit=Regex.Match(token,@"\A-([A-Za-z][A-Za-z0-9_]*)(?:=[a-zA-Z0-9_.,:+%-]+)?\z");
   if(!hit.Success)throw new IOException("Usa -Opción o -Opción=valor, sin comillas ni espacios en el valor.");
   var key=hit.Groups[1].Value;
   if(managed.Contains(key))throw new IOException("-"+key+" ya se controla desde el panel. Cambia su ajuste allí.");
   if(Regex.IsMatch(key,"password|token|secret|apikey|^ini|^exec|^abslog|^auth",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant))throw new IOException("No incluyas secretos, comandos ni archivos de configuración.");
   if(!seen.Add(key))throw new IOException("Parámetro repetido · -"+key);
   parts.Add(token);
  }
  return string.Join(" ",parts);
 }
 internal static string Append(string args,string input){
  string value=Normalize(input);return value==""?args:args+" "+value;
 }
}
partial class Manager {
 void Edit644(){
  var owner=profile;var original=Launch644.Read(owner);bool done=false;
  var edit=new System.Windows.Controls.TextBox{Text=original,AcceptsReturn=true,TextWrapping=TextWrapping.Wrap,Height=92,Padding=new Thickness(9),Margin=new Thickness(5),VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
  var preview=new System.Windows.Controls.TextBox{IsReadOnly=true,TextWrapping=TextWrapping.Wrap,Height=135,Padding=new Thickness(9),Margin=new Thickness(5),VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
  edit.FontFamily=preview.FontFamily=new System.Windows.Media.FontFamily("Consolas");
  var msg=Txt51("",13,cyan);msg.TextWrapping=TextWrapping.Wrap;
  var save=Act("Guardar parámetros",()=>{
   if(busy||profile!=owner||Stop615.Pending(owner))throw new IOException("Espera a que termine la operación.");
   Idle();var value=Launch644.Normalize(edit.Text);
   if(original!=Launch644.Read(owner))throw new IOException("Los parámetros cambiaron. Cierra y vuelve a abrir el editor.");
   Core.Write(Launch644.FileFor(owner),value);done=true;Note("Parámetros guardados para "+owner.Name+". Se aplican en el próximo inicio.");
  },true);
  var copy=Act("Copiar comando",()=>{Clipboard.SetText(preview.Text);msg.Text="Comando copiado. Incluye las rutas locales del servidor.";});
  void Refresh(){
   save.IsEnabled=copy.IsEnabled=false;preview.Text="";
   try{
    var args=StartArgs42(map.Text.Trim(),name.Text.Trim(),max.Text.Trim(),ActiveIds(),Config41("Exclusive")=="True"?" -exclusivejoin":"",pcOnly.Checked,battle643.Checked);
    args=Launch644.Append(args,edit.Text);
    var group=Cluster61.Load();var node=group.Find(owner);
    args=node==null?Ports612.Read(owner,group).Apply(args):group.Decorate(args,node);
    preview.Text="\""+owner.Exe+"\" "+Feed54.Args(args,!external54);
    copy.IsEnabled=true;save.IsEnabled=original!=edit.Text;
    msg.Text="Vista previa con los ajustes actuales. Guarda los demás cambios en Servidor por separado.";
    msg.Foreground=Ink(cyan);
   }catch(Exception ex){msg.Text=ex.Message;msg.Foreground=Ink("#FF9D91");}
  }
  void Close(){if(edit.Text==original||Ask("¿Descartar los cambios en los parámetros?"))done=true;}
  edit.TextChanged+=(s,e)=>Refresh();Refresh();
  var panel=Col(CloseHeader621(Txt51("Parámetros de lanzamiento   /   "+owner.Name,19,pale,true),"Parámetros",Close),
   Txt51("Opciones adicionales",15,cyan,true),
   Txt51("Separa las opciones con espacios o saltos de línea. Ejemplo de formato  -Opcion  -Clave=valor",12,muted),edit,
   Txt51("Se guardan en texto plano. No introduzcas contraseñas. El panel valida el formato, ASA decide qué admite.",12,muted),
   Txt51("Próximo inicio desde el panel",15,cyan,true),preview,
   Txt51("Edita mapa y BattlEye en Servidor, puertos en Editar y mods en Mods. El clúster se añade automáticamente.",12,muted),
   msg,Row(save,copy,Act("Restablecer",()=>edit.Clear()),Act("Cancelar",Close)));
  panel.Width=825;Shell52.Overlay(FitDialog621(panel),()=>done,Close);
 }
}
