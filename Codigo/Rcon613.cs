// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;

internal static class Rcon613 {
 internal static bool AllowShared=>Session602.Read("AdminCompartida")=="1";
 internal static void Sharing(bool enabled)=>Core.Write(Session602.FileFor("AdminCompartida"),enabled?"1":"0");
 internal const string Help="Esta sesión no tiene RCON disponible. Entra al mapa como administrador, ejecuta cheat SaveWorld y espera a que termine de guardar. Luego ejecuta cheat DoExit. El panel activará RCON en el próximo inicio.";
 internal static string Configure(string ini,int port){
  if(port<1||port>65535)throw new IOException("Puerto RCON inválido. Revisa Editar → Puertos.");
  var rows=Ini.Rows(ini);
  foreach(var key in new[]{"ServerAdminPassword","ServerPassword","RCONPort"})
   if(Ini.Find(rows,Ini.S,key).Count>1)throw new IOException("Revisa la clave duplicada "+key+" en GameUserSettings.ini.");
  string password=Ini.Read(ini,Ini.S,"ServerAdminPassword");
  if(string.IsNullOrWhiteSpace(password))ini=Ini.Change(ini,Ini.S,"ServerAdminPassword",Core.Secret());
  else if(password==Ini.Read(ini,Ini.S,"ServerPassword"))throw new IOException("Usa una clave de administrador distinta de la contraseña de entrada.");
  while(Ini.Find(Ini.Rows(ini),Ini.S,"RCONEnabled").Count>1)ini=Ini.Change(ini,Ini.S,"RCONEnabled",null);
  if(Ini.Read(ini,Ini.S,"RCONEnabled")!="True")ini=Ini.Change(ini,Ini.S,"RCONEnabled","True");
  if(Ini.Read(ini,Ini.S,"RCONPort")!=port.ToString())ini=Ini.Change(ini,Ini.S,"RCONPort",port.ToString());
  return ini;
 }
 internal static string Ensure(Server43 p,int port,System.Collections.Generic.IEnumerable<Server43> catalog=null){
  var path=Cluster61.Config(p);var old=Core.Read(path);var next=Configure(old,port);if(catalog!=null&&!AllowShared)next=Rcon614.Separate(p,next,catalog);
  if(old!=next)Core.Write(path,next);
  var actual=Core.Read(path);
  if(actual!=next||Ini.Read(actual,Ini.S,"RCONEnabled")!="True"||Ini.Read(actual,Ini.S,"RCONPort")!=port.ToString()||string.IsNullOrWhiteSpace(Ini.Read(actual,Ini.S,"ServerAdminPassword")))throw new IOException("No se pudo verificar RCON. Inicio cancelado.");
  return actual;
 }
}
