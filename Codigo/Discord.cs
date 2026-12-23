using System.Diagnostics;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Net;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Runtime.Serialization.Json;
using Model52;
using System.Drawing;

public class DiscordResult {public string id{get;set;} public int code{get;set;} public double retry_after{get;set;} }
partial class Manager {
 static readonly string[] choicesD={"Apagado","Iniciando","Listo para jugar","Reiniciando","Caída detectada","Jugador conectado","Jugador desconectado","Mantenimiento","Copia completada","Mods por revisar","Prueba de Discord"};
 static readonly int[] colorsD={14830415,16763972,3791246,16747054,14237245,3791246,15637886,16747054,5740799,11439592,6048450};
 const string defaultsD="0010000000";
 string enabledD=defaultsD,roleD="",messageD="",cardFileD="";
 bool rosterD,boardD,joinD,namedD,restartD,sendingD,stopD;
 Dictionary<string,string> namesD=new Dictionary<string,string>();
 DateTime startedD,lastPlayersD,nextD;
 int stateD=-1,epochD;
 class PendingD{internal int kind;internal string body;internal bool card,test;}
 readonly List<PendingD> sendD=new List<PendingD>();
 void ReadDiscord(string data){
 enabledD=Core.Get(data,"Discord","Events",Core.Get(data,"Ops","Hook")==""?defaultsD:"1100111111");
 if(!Regex.IsMatch(enabledD,@"^[01]{10}$"))enabledD=defaultsD;
 boardD=Core.Get(data,"Discord","Board")=="True";
 joinD=Core.Get(data,"Discord","Join")=="True";
 rosterD=Core.Get(data,"Discord","Roster")=="True";
 namedD=Core.Get(data,"Discord","Names")=="True";
 roleD=Core.Get(data,"Discord","Role");
 }
 static bool SnowD(string id){return Regex.IsMatch(id??"",@"\A[1-9][0-9]{14,19}\z");}
 internal static string PlayerD(string line){
 var s=Regex.Replace(line,@"(?i),?\s*[a-z0-9]{32}\s*$","");
 s=Regex.Replace(s,@"^\s*\d+\.\s*","").Trim();
 s=Regex.Replace(s,@"[^\p{L}\p{N} .-]","").Trim();
 return s==""?"Superviviente":s.Substring(0,Math.Min(48,s.Length));}
 void PlayerEventD(int i,string id){EventD(i,namedD&&namesD.ContainsKey(id)?namesD[id]:"");}
 static string QuoteD(string s){
 var b=new StringBuilder("\"");
 foreach(char c in s){if(c=='"'||c=='\\')b.Append('\\').Append(c);else if(c<32||c>126)b.Append("\\u").Append(((int)c).ToString("x4"));else b.Append(c);}
 return b.Append('"').ToString();}
 internal static string EmbedD(int index,string desc,string role,bool board){
 bool ping=!board&&index==2&&SnowD(role);
 string marker=new[]{"🔴","🟡","🟢","🟠","🔴","🟢","🔵","🟠","💾","📦","✅"}[index];
 return "{\"content\":"+QuoteD(ping?"<@&"+role+">":"")+",\"allowed_mentions\":{\"parse\":[],\"roles\":["+(ping?QuoteD(role):"")+"]},\"embeds\":[{\"title\":"+QuoteD(marker+"  ARK Survival Ascended  ·  "+choicesD[index])+",\"description\":"+QuoteD(desc)+",\"color\":"+colorsD[index]+",\"footer\":{\"text\":"+QuoteD(board?"ARK Manager 6.4.5 • Última lectura • Si pasan 2 min, comprueba el panel":"ARK Manager 6.4.5")+"},\"timestamp\":\""+DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ",System.Globalization.CultureInfo.InvariantCulture)+"\"}]}";}
 internal static string Link641(string endpoint,bool global,bool local,bool ready){
 if(!global||!local||!ready||JoinTextD(endpoint,true)=="")return "";
 string host=endpoint.Split(':')[0].ToLowerInvariant().TrimEnd('.');
 if(!host.Contains(".")||host.EndsWith(".local")||host.EndsWith(".localhost")||host.EndsWith(".lan")||host.Contains(".."))return "";
 if(System.Net.IPAddress.TryParse(host,out var ip)){
 var b=ip.GetAddressBytes();
 if(b[0]==0||b[0]==127||b[0]==10||b[0]>=224||b[0]==192&&b[1]==168||b[0]==172&&b[1]>=16&&b[1]<=31||b[0]==169&&b[1]==254||b[0]==100&&b[1]>=64&&b[1]<=127)return "";
 }
 return "\n🔗 **Conexión Playit.gg**\n```\nopen "+endpoint+"\n```";
 }
 internal static string JoinTextD(string addr,bool publish){
 if(!publish||!Regex.IsMatch(addr??"",@"\A[a-zA-Z0-9.-]{1,200}:[0-9]{1,5}\z"))return "";
 int port=int.Parse(addr.Split(':')[1]);return port>0&&port<65536?"\n\n**Conexión**\n```\nopen "+addr+"\n```":"";}
 internal static string RosterD(bool enabled,bool fresh,IEnumerable<string> names){
 if(!enabled||!fresh)return "";
 var list=names.OrderBy(x=>x,StringComparer.OrdinalIgnoreCase).ToArray();
 if(list.Length==0)return "\n\n**En línea** · Nadie conectado";
 var shown=list.Take(32).Select(n=>"• "+n);
 return "\n\n**En línea**\n"+string.Join("\n",shown)+(list.Length>32?"\n… y "+(list.Length-32)+" más":"");}
 string InfoD(int state,bool card=false){
 if(state==0)return "El servidor está apagado.";
 if(state==4)return "El proceso se cerró con un error.";
 if(state==3)return "Reinicio en curso. Espera la confirmación de inicio.";
 string mapId=Meta("Map","TheIsland_WP");
 string mapTitle=mapId=="TheIsland_WP"?"The Island":Regex.Replace(mapId,@"[^a-zA-Z0-9_ -]","");
 string info=(state==2?"ASA confirmó que acepta conexiones.":"Esperando la confirmación de ASA.")+"\n\n**Mapa**  "+mapTitle+"     •     **Modo**  "+(Get("ServerPVE","True").Equals("True",StringComparison.OrdinalIgnoreCase)?"PvE":"PvP");
 bool fresh=state==2&&RconOn()&&online.Text!="—"&&DateTime.UtcNow-lastPlayersD<TimeSpan.FromSeconds(40);
 info+="\n**Jugadores**  "+(fresh?online.Text:"Sin datos")+"     •     **Mods activos**  "+Meta("Mods").Split(',').Count(IsId41);
 if(startedD!=DateTime.MinValue)info+="\n**Inicio**  <t:"+new DateTimeOffset(startedD).ToUnixTimeSeconds()+":f>";
 info+=RosterD(card&&rosterD,fresh,namesD.Values);
 if(state==2)info+=JoinTextD(Pref("Address",Core.Read(root+@"\direccion.txt").Trim()),joinD);
 return info;}
 void RestartD(){restartD=true;StateD(3,true);}
 void StateD(int state,bool announce){
 if(state==stateD)return;stateD=state;
 if(announce&&state==2&&startedD!=DateTime.MinValue&&ValidHook42(hook42)){
 try{var file=IdPathD(hook42)+".ready";var stamp=startedD.ToUniversalTime().Ticks.ToString();
 if(Core.Read(file)==stamp)announce=false;else Core.Write(file,stamp);}catch{announce=false;LogD("No se pudo guardar el inicio para evitar avisos duplicados.");}}
 if(announce)EventD(state,"");BoardD(true);}
 void BoardD(bool force){if(Servers43.Mode62!=0)return;
 if(!boardD||stateD<0||!ValidHook42(hook42)||stopD||(!force&&DateTime.UtcNow<nextD))return;
 nextD=DateTime.UtcNow.AddSeconds(30);
 try{EnqueueD(EmbedD(stateD,InfoD(stateD,true),"",true),true,false);}catch{LogD("No se pudo preparar el estado.");}}
 void EventD(int i,string detail){if(Servers43.Mode62==1&&i!=10)return;
 if(!ValidHook42(hook42)||stopD||(i<10&&enabledD[i]!='1'))return;
 try{EnqueueD(EmbedD(i,Name52+" · "+(i<5?InfoD(i):detail==""?choicesD[i]:detail),roleD,false),false,i==10,i);}catch{LogD("No se pudo preparar el aviso.");}}
 void LogD(string text){
 if(IsDisposed)return;Note("Discord · "+text);if(op42!=null&&!op42.IsDisposed)line42.Text="Discord · "+text;}
 void EnqueueD(string body,bool card,bool test,int kind=-1){
 if(card)sendD.RemoveAll(x=>x.card);
 if(sendD.Count>=24){LogD("Cola llena. Se omitió un aviso.");return;}
 sendD.Add(new PendingD{kind=kind,body=body,card=card,test=test});DrainD();}
 string IdPathD(string url){
 using(var h=SHA256.Create())return Path.Combine(local41,"Estado-"+BitConverter.ToString(h.ComputeHash(Encoding.UTF8.GetBytes(url.Split('/')[5]))).Replace("-","").Substring(0,24)+".txt");}
 internal static string EndpointD(string hook,string id){
 Require(ValidHook42(hook)&&(id==""||SnowD(id)),"Webhook o ID no válido.");
 return hook+(id==""?"?wait=true":"/messages/"+id);}
 internal static DiscordResult DecodeD(Stream s){
 return (DiscordResult)new DataContractJsonSerializer(typeof(DiscordResult)).ReadObject(s);}
 class ReplyD{internal int status;internal DiscordResult result=new DiscordResult();}
 internal static string ReasonD(WebExceptionStatus status){
 switch(status){
 case WebExceptionStatus.NameResolutionFailure:return "Windows no resolvió discord.com. Revisa DNS y conexión.";
 case WebExceptionStatus.ProxyNameResolutionFailure:return "No se pudo resolver el proxy de Windows.";
 case WebExceptionStatus.Timeout:return "Tiempo agotado. Comprueba el canal antes de reintentar.";
 case WebExceptionStatus.TrustFailure:return "Certificado HTTPS no válido. Revisa fecha y hora de Windows.";
 case WebExceptionStatus.SecureChannelFailure:return "No se pudo negociar TLS. Comprueba Windows y .NET Framework 4.8.";
 case WebExceptionStatus.ConnectFailure:return "No se pudo conectar a discord.com por HTTPS.";
 default:return "Error de red ("+status+"). Revisa la conexión con Discord.";}}
 internal static string HttpD(int status,int code){
 string tag="HTTP "+status+(code!=0?" · "+code:"")+" · ";
 if(code==10015||status==401||status==404)return tag+"Webhook no válido o eliminado. Vuelve a copiar la URL.";
 if(status==403)return tag+"Acceso denegado. Revisa el canal y los permisos del webhook.";
 if(status==400)return tag+"Discord rechazó el mensaje. Comprueba que el canal sea de texto.";
 if(status>=500)return tag+"Servicio no disponible. Vuelve a probar más tarde.";
 return tag+"Respuesta inesperada del servicio.";}
 internal static bool AcceptedD(int status,bool creating,string id){
 return (status==200||status==204)&&(!creating||status==200&&SnowD(id));}
 static ReplyD ResponseD(HttpWebResponse res){
 var r=new ReplyD{status=(int)res.StatusCode};
 if(r.status!=204&&res.ContentLength!=0){
 try{using(var stream=res.GetResponseStream())r.result=DecodeD(stream)??new DiscordResult();}catch{ /* No exponer el cuerpo ni la URL. */ }}
 return r;}
 static ReplyD RequestD(string url,string id,string body){
 if(ServicePointManager.SecurityProtocol!=SecurityProtocolType.SystemDefault&&(ServicePointManager.SecurityProtocol&SecurityProtocolType.Tls12)==0)
 ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
 var req=(HttpWebRequest)WebRequest.Create(EndpointD(url,id));req.Method=id==""?"POST":"PATCH";
 req.ContentType="application/json; charset=utf-8";req.AllowAutoRedirect=false;req.Timeout=req.ReadWriteTimeout=15000;req.UserAgent="ARKManager/6.4.5";
 req.AutomaticDecompression=DecompressionMethods.GZip|DecompressionMethods.Deflate;
 req.ServicePoint.Expect100Continue=false;
 byte[] bytes=Encoding.UTF8.GetBytes(body);req.ContentLength=bytes.Length;
 try{using(var s=req.GetRequestStream())s.Write(bytes,0,bytes.Length);
 using(var res=(HttpWebResponse)req.GetResponse())return ResponseD(res);}
 catch(WebException ex){using(var res=ex.Response as HttpWebResponse){if(res==null)throw;return ResponseD(res);}}}
 internal static bool LostD(int status,int code,string id){return status==404&&code==10008&&SnowD(id);}
 async void DrainD(){
 if(sendingD||IsDisposed)return;sendingD=true;
 try{while(sendD.Count>0&&!IsDisposed&&!stopD){
 var item=sendD[0];sendD.RemoveAt(0);string url=hook42;int epoch=epochD;
 try{
 if(item.card&&cardFileD==""){var file=IdPathD(url);string previous=Core.Read(file).Trim();Require(previous==""||SnowD(previous),"ID guardado inválido.");cardFileD=file;messageD=previous;}
 for(int tries=0;tries<3;tries++){
 string id=item.card?messageD:"";
 var ttl=Expiry645.Delay(local41,item.kind,item.card,item.test);
 var reply=await Task.Run(()=>RequestD(url,id,item.body));
 if(ttl>0&&reply.status==200&&SnowD(reply.result.id)){
  try{Queue645(local41,url,reply.result.id,ttl);}catch{LogD("No se pudo programar el borrado del aviso.");}
 }
 if(IsDisposed||epoch!=epochD)break;
 if(reply.status==429){if(tries==2){LogD("HTTP 429 · Espera antes de probar de nuevo.");break;}int ms=(int)(Math.Min(300,Math.Max(1,reply.result.retry_after))*1000)+300;
 LogD("Límite de frecuencia. Esperando para reintentar.");await Task.Delay(ms);if(IsDisposed||epoch!=epochD)break;continue;}
 if(LostD(reply.status,reply.result.code,id)){messageD="";continue;}
 if(!AcceptedD(reply.status,item.card&&id=="",reply.result.id)){
 if(reply.status==204||reply.status==200){stopD=true;LogD("Respuesta sin ID. Estado pausado para evitar duplicados. Comprueba el canal.");break;}
 stopD=reply.status==401||reply.status==403||reply.status==404;
 LogD(HttpD(reply.status,reply.result.code));break;}
 if(item.card&&id==""){messageD=reply.result.id;Core.Write(cardFileD,messageD);LogD("Mensaje de estado creado.");}
 if(item.test)LogD("Prueba aceptada por Discord (HTTP "+reply.status+"). Revisa el canal del webhook.");else if(item.card&&id!=""&&op42!=null&&!op42.IsDisposed)line42.Text="Discord · Estado actualizado a las "+DateTime.Now.ToString("HH:mm:ss");break;}
 }catch(WebException ex){if(epoch==epochD)LogD(ReasonD(ex.Status));}
 catch(Exception ex){if(epoch==epochD)LogD(item.card&&(ex is IOException||ex is UnauthorizedAccessException)?"Error de acceso al ID del estado en Panel41. Verifica permisos de carpeta.":"Fallo de "+(item.test?"prueba":item.card?"estado":"aviso")+" ("+ex.GetType().Name+").");}
 await Task.Delay(650);}
 }finally{sendingD=false;}}
 internal static string AddressPrefsD(string data,string address){
 Require(JoinTextD(address,true)!="","Revisa la dirección y el puerto de Playit.");
 return Core.Set(data,"Panel","Address",address);}
 void IntegrationD(){
 L("Discord",20,12,310,16,34).ForeColor=accent;
 L("Avisos individuales",479,13,194,14,34);B("Borrado automático",684,7,193,EditExpiry645);
 var hook=Field("URL del webhook · vacía para desconectar",20,55,424);hook.UseSystemPasswordChar=true;hook.Text=hook42;
 var board=Check("Un mensaje de estado · actualizar cada 30 s",20,116,440);board.Checked=boardD||Core.Get(Core.Read(store42),"Discord","Board","")==""&&hook42=="";
 var roster=Check("Mostrar jugadores conectados en el estado",20,147,445);
 roster.Checked=rosterD;roster.Enabled=board.Checked;
 board.CheckedChanged+=(o,e)=>roster.Enabled=board.Checked;
 Tip(roster,"Muestra los nombres de la última consulta RCON en el mensaje de estado. No genera avisos individuales.");
 var invite=Check("Mostrar conexión pública de Playit al estar listo",20,178,448);invite.Checked=joinD;
 L("Playit.gg",479,308,98,10,26);
 var publicAddr=T(583,304,292);publicAddr.Text=addr.Text.Trim();publicAddr.Enabled=invite.Checked;
 invite.CheckedChanged+=(o,e)=>publicAddr.Enabled=invite.Checked;
 Tip(publicAddr,"Dirección pública de tu túnel con puerto. Compruébala antes de compartirla en Discord.");
 var names=Check("Incluir nombres en los avisos de jugadores",20,209,445);names.Checked=namedD;
 var role=Field("ID de rol opcional · solo en el aviso Listo para jugar",20,244,438);role.Text=roleD;
 var checks=new CheckBox[10];
 for(int i=0;i<10;i++){
 var c=checks[i]=Check(choicesD[i],478+(i/5)*209,54+36*(i%5),208);
 c.Checked=enabledD[i]=='1';}
 B("Solo estado",479,248,185,()=>{board.Checked=true;foreach(var c in checks)c.Checked=false;role.Clear();});
 B("Probar Discord",684,248,193,()=>{
 Require(ValidHook42(hook42)&&Hook533(hook.Text)==hook42,"Guarda primero el webhook.");
 if(stopD)sendD.Clear();stopD=false;line42.Text="Enviando prueba sin menciones…";EventD(10,"Conexión de prueba desde ARK Manager.");});
 L("CurseForge · clave API",20,308,398,14,32).ForeColor=accent;
 var token=T(20,351,424);token.Text=sessionKey;token.UseSystemPasswordChar=true;
 Tip(token,"Clave API de CurseForge");
 var remember=Check("Recordar clave de CurseForge con Windows",20,393,440);
 remember.Checked=Core.Get(Core.Read(store42),"Ops","Key")!="";
 B("Solicitar clave",479,347,185,()=>Bridge.Link(formUrl));
 B("Guardar integraciones",684,347,193,()=>{
 Require(!busy,"Espera a que termine la tarea.");var url=Hook533(hook.Text);
 string key=token.Text.Trim(),rid=Role533(role.Text);Require(!Regex.IsMatch(key,@"[\s\p{Cc}]"),"La clave de CurseForge contiene espacios. Corrígela o déjala vacía.");
 var prior=Core.Read(store42);
 if(url==""&&Core.Get(prior,"Ops","Hook")!=""&&!Ask("El webhook está vacío. ¿Quieres desconectar Discord y quitar el webhook guardado?"))return;
 if(remember.Checked&&key==""&&Core.Get(prior,"Ops","Key")!=""&&!Ask("La clave de CurseForge está vacía. ¿Quitar la clave guardada?"))return;
 string address=publicAddr.Text.Trim();
 if(url!=""&&invite.Checked){
 if(JoinTextD(address,true)==""){
 if(!Ask("Falta una dirección válida con puerto. ¿Guardar las demás opciones sin publicar Playit?"))return;
 invite.Checked=false;}
 else{
 var pick=MessageBox.Show(op42,"Comprueba que sea tu túnel actual. ¿Guardar y publicar "+address+" en Discord?\r\nElige No para guardar sin compartir la conexión.","Playit.gg",MessageBoxButtons.YesNoCancel,MessageBoxIcon.Question,MessageBoxDefaultButton.Button3);
 if(pick==DialogResult.Cancel)return;if(pick==DialogResult.No)invite.Checked=false;}}
 if(url!=""&&(names.Checked||board.Checked&&roster.Checked)&&!Ask("¿Compartir los nombres de los jugadores en el canal?"))return;
 if(!board.Checked)roster.Checked=false; if(url==""){invite.Checked=false;names.Checked=false;roster.Checked=false;}
 string events533=string.Concat(checks.Select(c=>c.Checked?"1":"0"));
 if(url!=""&&invite.Checked&&Pref("Address")!=address){Core.Write(prefs,AddressPrefsD(Core.Read(prefs),address));addr.Text=address;}
 string d;
 try{d=Save533(store42,url,remember.Checked?key:"",rid,events533,board.Checked,invite.Checked,roster.Checked,names.Checked,Secret42);}
 catch(CryptographicException){throw new IOException("Windows no pudo proteger o recuperar las claves. Usa la misma cuenta de Windows y revisa los permisos de Panel41.");}
 catch(Exception ex)when(ex is IOException||ex is UnauthorizedAccessException){throw new IOException("No se confirmó el guardado. Revisa permisos, espacio libre y acceso a "+store42+"\r\n"+ex.Message);}
 epochD++;sendD.Clear();stopD=false;hook42=Reveal42(Core.Get(d,"Ops","Hook"));hook.Text=hook42;role.Text=rid;
 cardFileD=messageD="";ReadDiscord(d);UseKey411(key,true);
 string status="Integraciones guardadas y verificadas para "+profile.Name+".";
 line42.Text=status;
 try{File.Delete(store42+".prev");}catch(IOException){}catch(UnauthorizedAccessException){}
 string summary=hook42==""?"Discord desconectado.":"Webhook guardado. Usa Probar Discord para comprobar el envío.";
 if(rid!="")summary+=enabledD[2]=='1'?"\r\nRol guardado para Listo para jugar.":"\r\nRol guardado. Activa Listo para jugar para que se mencione.";
 MessageBox.Show(op42,status+"\r\n"+summary+"\r\n\r\n"+store42,"Integraciones",MessageBoxButtons.OK);
 BoardD(true);},true);
 L("El estado se edita en el mismo mensaje. Los avisos marcados se publican aparte. La prueba usa el webhook guardado.",480,401,406,9,78);
 }
}
