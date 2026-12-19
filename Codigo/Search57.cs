// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.IO;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Text.RegularExpressions;

internal sealed class Hit57{
 internal readonly int route;
 internal readonly string title,path,key,normalized;
 internal Hit57(int code,string label,string breadcrumb,string keywords=""){
   route=code;title=label;path=breadcrumb;key=keywords;
   normalized=Search57.Fold(label+" "+breadcrumb+" "+keywords);
 }
 public override string ToString()=>title+"      ·      "+path;
}
static class Search57{
 internal const int Guide=70,Appearance=71,Notices=72,Quick=73,Setting=100;
 internal static readonly string[] Sections={"Resumen","Servidor","Multiplicadores","Mods","Jugadores","Consola","Copias","Local y Playit.gg","Dificultad","Diagnóstico","Operaciones","Editor INI","Herramientas","Crianza e impronta"};
 internal static string Fold(string s)=>Regex.Replace(new string((s??"").Normalize(NormalizationForm.FormD).Where(c=>CharUnicodeInfo.GetUnicodeCategory(c)!=UnicodeCategory.NonSpacingMark).ToArray()).ToLowerInvariant(),"[^a-z0-9]+"," ").Trim();
 internal static readonly Hit57[] All=Build();
 static Hit57[] Build(){
   var items=new List<Hit57>{
     new Hit57(Guide,"Asistente de servidores","Servidores","crear nuevo instalar vincular importar duplicar tutorial ayuda steamcmd guia"),
     new Hit57(-1,"Servidores","Gestión de servidores","inicio perfiles mapas"),
     new Hit57(Appearance,"Apariencia","Aplicación","tema color acento menu escala"),
     new Hit57(Notices,"Notificaciones","Aplicación","avisos historial"),
     new Hit57(Quick,"Ajustes rápidos","Multiplicadores","basico valores")};
   var words=new[]{"inicio iniciar detener reiniciar instalar actualizar ASA steamcmd guardar mundo","sesion contraseña rcon puerto mapa pve pvp solo pc","experiencia recursos tasas","orden curseforge","conectados permisos administradores","comandos rcon logs steamcmd","respaldo restaurar backup","direccion tunel amigos lan red ip","nivel maximo dinos","errores informe","tareas","configuracion","utilidades","calcular cria bebe maduracion"};
   for(int i=0;i<Sections.Length;i++)items.Add(new Hit57(i,Sections[i],"Panel del servidor",words[i]));
   string[] ops={"Programador","Rendimiento","Copias programadas","Integraciones","Gestión de mods","Versiones"};
   for(int i=0;i<ops.Length;i++)items.Add(new Hit57(20+i,ops[i],"Operaciones",new[]{"horarios reinicios","historial cpu ram fps","respaldo","Discord webhook rol CurseForge API","actualizacion mods","actualizaciones steam"}[i]));
   string[] tabs={"Ajustes","Atributos","Niveles","Reglas","Impronta","GameUserSettings.ini","Game.ini","Perfiles","Revisión"};
   for(int i=0;i<tabs.Length;i++)items.Add(new Hit57(30+i,tabs[i],"Editor INI"));
   using var r=new StreamReader(typeof(Search57).Assembly.GetManifestResourceStream("Ajustes.txt"));
   int k=Setting;
   while(!r.EndOfStream){
     var a=r.ReadLine().Split('|');
     if(a.Length>=6)items.Add(new Hit57(k++,a[5],"Editor INI  /  "+a[0]+"  /  "+a[2],a[2]));
   }
   return items.ToArray();
 }
 internal static IEnumerable<Hit57> Find(string text){
   var q=Fold(text);if(q=="")return All;
   var tokens=q.Split(' ');
   return All.Where(h=>tokens.All(t=>h.normalized.Contains(t))).OrderBy(h=>{
     var title=Fold(h.title);
     if(title==q||h.route>=Setting&&Fold(h.key)==q)return 0;
     if(title.StartsWith(q))return 1;
     if(title.Contains(q))return 2;
     return 3;
   });
 }
}
