// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Linq;
using Model52;
using System.Collections.Generic;
using System.Drawing;
partial class Manager {
 string history41{get{return Path.Combine(local41,"Conexiones.tsv");}} string allow41{get{return Path.Combine(game,"ShooterGame","Binaries","Win64","PlayersExclusiveJoinList.txt");}}
 readonly Dictionary<string,DateTime> seenNow=new Dictionary<string,DateTime>();
 readonly Dictionary<string,DateTime> started41=new Dictionary<string,DateTime>();
 internal static bool IsEos(string x){return Regex.IsMatch(x,@"\A[a-zA-Z0-9]{32}\z");}
 ListBox visitor;TextBox find41,id41,broadcast41,authorized;CheckBox locked41;
 DateTime flushed;
 void TrackPlayers(string[] players){
 DateTime now=DateTime.UtcNow;var fresh=new HashSet<string>();bool continuous=(now-lastPlayersD).TotalSeconds<40;lastPlayersD=now;
 foreach(string line in players){var id=Core.Id(line);if(id!=""&&fresh.Add(id)){
 namesD[id]=PlayerD(line);if(!seenNow.ContainsKey(id)||now-seenNow[id]>TimeSpan.FromSeconds(40)){started41[id]=now;if(continuous)PlayerEventD(5,id);Pop41("Jugador detectado por RCON.");}
 seenNow[id]=now;}}
 foreach(string id in seenNow.Keys.Where(x=>!fresh.Contains(x)).ToArray()){seenNow.Remove(id);started41.Remove(id);if(continuous)PlayerEventD(6,id);namesD.Remove(id);Pop41("Un jugador se ha desconectado.");}
 if(players.Length>0&&(now-flushed).TotalSeconds>4){
 try{
 var data=Ini.Rows(Core.Read(history41)).Select(x=>x.Split('\t')).Where(a=>a.Length==4&&IsEos(a[0])).ToDictionary(r=>r[0]);
 foreach(string line in players){string id=Core.Id(line);if(!fresh.Contains(id))continue;
 string title=Regex.Replace(line.Substring(0,line.Length-32).Trim(' ',',','\t'),@"^\d+\.\s*","").Replace("\t"," ").Replace("\r"," ");
 long secs=0,lastSeen=0;if(data.ContainsKey(id)){long.TryParse(data[id][2],out lastSeen);long.TryParse(data[id][3],out secs);}
 if(lastSeen>=started41[id].Ticks&&now.Ticks>lastSeen)secs+=(now.Ticks-lastSeen)/TimeSpan.TicksPerSecond;
 data[id]=new[]{id,title,now.Ticks.ToString(),secs.ToString()};}
 Core.Write(history41,string.Join("\r\n",data.Values.Select(v=>string.Join("\t",v))));flushed=now;
 }catch{Note("No se pudo actualizar el historial de conexiones.");}}
 if(hub!=null&&!hub.IsDisposed&&hub.Visible&&areas[5].Visible)RefreshHistory();}
 void RefreshHistory(){
 var previous=id41.Text;visitor.BeginUpdate();visitor.Items.Clear();
 foreach(var row in Ini.Rows(Core.Read(history41)).Select(x=>x.Split('\t')).Where(a=>a.Length==4&&IsEos(a[0])).OrderByDescending(a=>a[2])){
 long ticks,sec;if(!long.TryParse(row[2],out ticks)||ticks<0||ticks>DateTime.MaxValue.Ticks||!long.TryParse(row[3],out sec))continue;
 bool connected=seenNow.ContainsKey(row[0])&&(DateTime.UtcNow-seenNow[row[0]]).TotalSeconds<40;
 string line=(connected?"En línea   ":"Visto   ")+row[1]+"    /    "+new DateTime(ticks,DateTimeKind.Utc).ToLocalTime().ToString("dd/MM HH:mm")+"   /   "+sec/3600+" h "+sec/60%60+" min   /   "+row[0];
 if(line.IndexOf(find41.Text,StringComparison.OrdinalIgnoreCase)<0)continue;
 int i=visitor.Items.Add(line);if(previous==row[0])visitor.SelectedIndex=i;}
 visitor.EndUpdate();}
 string ExclusiveFlag(){
 if(Config41("Exclusive")!="True")return "";
 Require(Ini.Rows(Core.Read(allow41)).Any(x=>IsEos(x.Trim())),"La lista exclusiva está vacía. Revisa Herramientas > Jugadores.");
 return " -exclusivejoin";}
 void MemberCommand(string op){
 string id=id41.Text.Trim();Require(IsEos(id),"Selecciona o escribe el ID EOS de 32 caracteres.");
 if(!Ask("¿Enviar "+op+" para el ID "+id+"?"))return;
 Job(async()=>{var reply=await Rpc(op+" "+id);Status41(reply==""?"Solicitud enviada sin respuesta de texto. Verifica el resultado en ASA.":Core.Safe(reply));});}
 void MembersArea(){
 L("Conexiones observadas por RCON",20,14,550,15,39);
 L("Buscar nombre o ID",21,62,178,10,25);find41=T(201,59,347);
 visitor=List(20,98,532,137);visitor.SelectedIndexChanged+=(o,e)=>{if(visitor.SelectedIndex>=0)id41.Text=Core.Id(visitor.Text);};
 L("ID EOS",20,253,73,10,28);id41=T(98,249,450);id41.Text=identity.Text;
 B("Expulsar",20,289,140,()=>MemberCommand("KickPlayer"));B("Banear",172,289,138,()=>MemberCommand("BanPlayer"));B("Quitar veto",322,289,135,()=>MemberCommand("UnbanPlayer"));
 broadcast41=T(20,350,363);Tip(broadcast41,"Mensaje global para todos los jugadores en línea.");
 B("Anunciar",397,344,150,()=>{var text=broadcast41.Text.Trim();Require(text.Length>0&&text.Length<=250&&!Regex.IsMatch(text,@"[|;\r\n]"),"Escribe un mensaje sencillo de hasta 250 caracteres.");if(Ask("¿Anunciar a todos?\r\n"+text))Job(async()=>{await Rpc("Broadcast "+text);Status41("Anuncio enviado a RCON.");});},true);
 L("Última vez y tiempo acumulado observado por este panel.",20,406,543,9,34);
 L("Acceso al servidor",580,15,326,14,37);
 locked41=Check("Solo ID autorizados",580,55,311);locked41.Checked=Config41("Exclusive")=="True";
 authorized=Grow(T(580,98,325,137),true);authorized.Text=Ini.NL(Core.Read(allow41));Tip(authorized,"Un ID EOS por línea. Incluye tu ID antes de restringir el acceso.");
 End(B("Añadir ID",580,249,145,()=>{string id=id41.Text.Trim();Require(IsEos(id),"Selecciona un ID EOS.");if(!Ini.Rows(authorized.Text).Contains(id))authorized.Text=(authorized.Text.Trim()+"\r\n"+id).Trim();}));
 End(B("Quitar ID",734,249,160,()=>authorized.Text=string.Join("\r\n",Ini.Rows(authorized.Text).Where(x=>x.Trim()!=id41.Text.Trim()))));
 End(L("Con ASA detenido. La restricción se activa en el siguiente inicio desde el panel. Incluye tu propio ID.",580,300,320,10,72));
 End(B("Guardar lista y acceso",580,385,311,()=>{Idle();var all=Ini.Rows(authorized.Text).Select(x=>x.Trim()).Where(x=>x!="").Distinct().ToArray();
 Require(all.All(IsEos)&&(!locked41.Checked||all.Length>0),"Revisa la lista de ID. La lista exclusiva necesita al menos un ID.");
 Require(File.Exists(exe),"Primero instala el servidor.");
 if(!Ask("¿Guardar la lista de acceso? "+(locked41.Checked?"Quien no esté en ella podría quedar fuera, incluido tú.":"No se exigirá la lista exclusiva.")))return;
 Core.Write(allow41,string.Join("\r\n",all));Keep("Exclusive",locked41.Checked.ToString());Status41("Lista guardada para el siguiente inicio.");},true));
 find41.TextChanged+=(o,e)=>RefreshHistory();Tip(find41,"Busca en el historial local. No se importan sesiones anteriores a la instalación.");}
}
