using System;
using System.Linq;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
class Tests{
 static void Assert(bool ok,string msg){if(!ok)throw new Exception(msg);Console.WriteLine("OK "+msg);}
 static void Respond(BinaryWriter w,int id,int t,string s){
 var b=Encoding.UTF8.GetBytes(s);w.Write(10+b.Length);w.Write(id);w.Write(t);w.Write(b);w.Write((short)0);w.Flush();}
 static string Request(BinaryReader r,int t){
 int len=r.ReadInt32();r.ReadInt32();if(r.ReadInt32()!=t)throw new Exception("type");
 var s=Encoding.UTF8.GetString(r.ReadBytes(len-10));r.ReadInt16();return s;}
 static void Mock(bool valid){
 var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();int port=((IPEndPoint)listener.LocalEndpoint).Port;
 var id=Core.Secret();var key=Core.Secret();
 var job=Task.Run(()=>{using(var c=listener.AcceptTcpClient()){
 var r=new BinaryReader(c.GetStream());var w=new BinaryWriter(c.GetStream());
 Assert(Request(r,3)==key,"auth");Respond(w,11,0,"");Respond(w,valid?11:-1,2,"");
 if(valid){Assert(Request(r,2)=="ListPlayers","command");Respond(w,12,0,"0. André, "+id+"\n");}}});
 bool failed=false;try{var s=Core.Command(port,key,"ListPlayers",c=>{});Assert(Core.Id(Core.Players(s).Single())==id,"EOS");}catch(Exception){if(valid)throw;failed=true;}
 job.Wait();listener.Stop();Assert(failed!=valid,"auth result");}
 public static void Main(){
 var temp645=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));Directory.CreateDirectory(temp645);
 try{
 Assert(Expiry645.Delay(temp645,0,false,false)==0,"Sin borrado por defecto");
 var opt645=new Expiry645{Enabled=true};opt645.Seconds[5]=17;
 Core.Write(Expiry645.PathFor(temp645),System.Text.Json.JsonSerializer.Serialize(opt645));
 Assert(Expiry645.Delay(temp645,5,false,false)==17,"Tiempo personalizado guardado");
 Assert(Expiry645.Delay(temp645,4,false,false)==0,"Caída permanente");
 Assert(Expiry645.Delay(temp645,0,true,false)==0&&Expiry645.Delay(temp645,0,false,true)==0&&Expiry645.Delay(temp645,10,false,false)==0,"Excluir estados y pruebas");
 Assert(Expiry645.Delay(Path.Combine(temp645,"otro"),5,false,false)==0,"Tiempos independientes");
 Assert(Expiry645.Parse(3,"")==60&&Expiry645.Parse(9,"65")==65,"Minuto y personalizado");
 var u645="https://discord.com/api/webhooks/123456789012345678/"+new string('x',40);
 var record645="123456789012345678|987654321012345678|900";
 Assert(Manager.Target645(u645,record645,900,899)=="","Aviso pendiente");
 Assert(Manager.Target645(u645,record645,900,901)==u645+"/messages/987654321012345678","Reanudar aviso vencido");
 Assert(Manager.Target645(u645,record645,100,901)==""&&Manager.Target645(u645.Replace("123","456"),record645,900,901)=="","No usar otro webhook o plazo");
 }finally{Directory.Delete(temp645,true);}
 Assert(Presence645.Decode("")[0]=='0'&&Presence645.Decode("1")[0]=='0',"Presencia opcional");
 Assert(Presence645.Pause("111111111",false,false)==""&&Presence645.Pause("111111101",false,false)!="","Presencia en bandeja");
 Assert(Presence645.Pause("111111111",true,true)!=""&&Presence645.Pause("111111110",true,true)=="","Prioridad de ASA");
 Assert(Presence645.Format("111111111","Isla","Grupo",2,2,4,null,"").details.Contains("Grupo"),"Clúster visible");
 Assert(Presence645.Format("111111111","Isla","Grupo",2,1,4,null,"Listo").details.Contains("Isla"),"Mapa visible");
 Assert(Presence645.Format("111111111","","",2,1,4,650,"").state.Contains("65 %"),"Progreso SteamCMD");
 var private645=Presence645.Format("100000000","Isla","Grupo",2,1,4,650,"Listo");
 Assert(!private645.details.Contains("Isla")&&!private645.state.Contains("jugadores")&&!private645.state.Contains("%"),"Privacidad de la actividad");

 foreach(var size632 in new[]{(1717,942),(1117,739),(1717,942),(1117,739),(1250,739),(997,690)}){
  var fitted632=WorkArea631.Client(size632.Item1,size632.Item2,true);
  Assert(fitted632.Width-184<=size632.Item1-3&&fitted632.Height<=size632.Item2-3,"Área de servidor "+size632);
 }
 Assert(WorkArea631.Scale(1117,739,1114,736)==1,"Sin reducción si cabe");
 Assert(WorkArea631.Scale(1117,739,1118,740)<1,"Compensar redondeo");
 Assert(WorkArea631.Scale(1117,739,1114,1100)==1,"Conservar desplazamiento necesario");
 Assert(WorkArea631.Bounds(0,0,0,0,1920,1032)==(0,0,1920,1032),"Barra inferior");
 Assert(WorkArea631.Bounds(-1920,0,-1872,0,0,1080)==(48,0,1872,1080),"Monitor izquierdo con barra lateral");
 Assert(WorkArea631.Bounds(1920,-120,1920,-80,4480,1320)==(0,40,2560,1400),"Segundo monitor con barra superior");
 Assert(WorkArea631.Zoom(1260)<WorkArea631.Zoom(1850),"Zoom adaptable al maximizar");
 Assert(WorkArea631.Zoom(3840)==1&&WorkArea631.Zoom(420)==0.5,"Límites del zoom automático");
 {
 var web63=Manager.Search63("  Dino & Spy+ñ ");
 Assert(Manager.Allowed63(web63)&&web63.EndsWith("Dino%20%26%20Spy%2B%C3%B1"),"Consulta ASA con caracteres especiales");
 foreach(var url63 in new[]{"http://curseforge.com/ark-survival-ascended/","https://www.curseforge.com.fake.org/ark-survival-ascended/","file:///C:/Windows","https://curseforge.com/minecraft/mods","https://abc@www.curseforge.com/ark-survival-ascended/mods/a"})Assert(!Manager.Allowed63(url63),"Limitar navegación al catálogo ASA");
 Assert(Manager.Title63("https://www.curseforge.com/ark-survival-ascended/mods/der-dino-finder","Der Dino Finder - ARK Survival Ascended Mods - CurseForge")=="Der Dino Finder","Título de la ficha");
 Assert(Manager.Title63(web63,"Search")=="","Evitar guardar el título del buscador");
 var shared63=new System.Collections.Generic.Dictionary<string,string>{{"1","Local"}};
 Manager.Merge63(shared63,"1\tOtro\n2\tNombre ñ\n3\tNombre pendiente\nbad\tNo");
 Assert(shared63.Count==2&&shared63["1"]=="Local"&&shared63["2"]=="Nombre ñ","Compartir nombres sin reemplazar los existentes");
 }

 {
  var ids624="947033,950914,1166819,1019389,935408,1121846,1143315,929713";
  string[] a624={"","","[ASA]\r\nMods="+ids624+"\r\nOrder41="+ids624+",-555","","",
   string.Join("\r\n",ids624.Split(',').Select(id=>id+"\tMod "+id))+"\r\n555\tEn pausa\r\n777\tFuera","950914\tTeletransportador ñ"};
  var b624=a624.ToArray();b624[5]="947033\tA\r\n935408\tB";b624[6]="947033\tAnterior\r\n888\tOtro";
  var prior624=b624.ToArray();
  Manager.SyncNames624(a624,b624);
  Assert(ids624.Split(',').All(id=>b624[5].Contains(id+"\tMod "+id)),"8 nombres con los mismos 8 ID");
  Assert(b624[6].Contains("Teletransportador ñ")&&!b624[6].Contains("Anterior"),"Alias del origen y caracteres especiales");
  Assert(b624[5].Contains("En pausa")&&!b624[5].Contains("Fuera")&&b624[6].Contains("Otro"),"Mods pausados y datos ajenos");
  Assert(Multi62.Report(prior624,b624).Contains("Nombres")&&prior624.Take(5).SequenceEqual(b624.Take(5)),"Solo cambian nombres");
  var snapshot624=b624.ToArray();Manager.SyncNames624(a624,b624);
  Assert(snapshot624.SequenceEqual(b624),"Sincronización de nombres repetible");
  a624[5]="950914\tNombre pendiente";a624[6]="";Manager.SyncNames624(a624,b624);
  Assert(snapshot624.SequenceEqual(b624),"Conservar nombres si faltan en el origen");
 }
 {
 string src="[ASA]\r\nMods=42\r\nOrder41=42\r\nMap=X\r\nServerAdminPassword=secret";
 string dst="[ASA]\r\nMods=10\r\nMap=Y\r\nPort=7779\r\nServerAdminPassword=old";
 var copy=Multi62.CopyKeys(src,dst,"ASA","Mods","Order41");
 foreach(string val in new[]{"Mods=42","Order41=42","Map=Y","Port=7779","ServerAdminPassword=old"})Assert(copy.Contains(val),"Sincronizar "+val.Split('=')[0]);
 Assert(!copy.Contains("secret"),"Sin claves de origen");
 Assert(Multi62.CopyKeys(src,copy,"ASA","Mods","Order41")==copy,"Sincronización idempotente");
 bool bad=false;try{Multi62.CopyKeys(src+"\r\nMods=49",dst,"ASA","Mods");}catch(IOException){bad=true;}Assert(bad,"Mods duplicados rechazados");
 Assert(Multi62.Clean("  Hola  ")=="Hola","Mensaje de grupo");
 foreach(var v in new[]{"","A\nB","A|B","A;B",new string('a',181)}){bad=false;try{Multi62.Clean(v);}catch(IOException){bad=true;}Assert(bad,"Rechazar mensaje inválido");}
 var rule=Multi62.Rules("["+Ini.G+"]\r\nNPCReplacements=(X)\r\nNPCReplacements=(Y)\r\nSecret=Z","["+Ini.G+"]\r\nOther=1");
 Assert(rule.Contains("(X)")&&rule.Contains("(Y)")&&rule.Contains("Other=1")&&!rule.Contains("Secret"),"Reglas repetidas y aislamiento");
 }
 string old61=Storage532.Base;var dir61=Path.Combine(Path.GetTempPath(),"Test 61 "+Guid.NewGuid());
 try{
 Storage532.Base=dir61;Storage532.Init();
 var pair=new[]{new Server43("Isla",Path.Combine(dir61,"A")),new Server43("Arena",Path.Combine(dir61,"B"))};
 Assert(Launch644.FileFor(pair[0])!=Launch644.FileFor(pair[1]),"Parámetros separados por servidor");
 var group=new Cluster61();var original="[ServerSettings]\r\nRCONEnabled=True\r\nRCONPort=28000\r\nServerAdminPassword=prueba\r\nPreventDownloadItems=False\r\n";
 foreach(var server in pair){
 Core.Write(server.Exe,"");Core.Write(Path.Combine(server.Saved,"Manager2.ini"),"[ASA]");Core.Write(Cluster61.Config(server),original);
 int i=group.Nodes.Count;group.Nodes.Add(Storage532.Id(server),new Cluster61.Node{Port=7777+2*i,Rcon=27020+i});
 }
 Assert(group.Caption64=="Clúster principal"&&group.Status64(0,false)=="Detenido"&&group.Status64(1,false)=="Parcial"&&group.Status64(2,false)=="Activo"&&group.Status64(2,true)=="Revisar","Indicadores de clúster");
 group.Name="Ascensiones";
 Assert(!group.Items&&!group.Dinos,"Clúster solo personajes por defecto");
 foreach(bool d in new[]{false,true})foreach(bool it in new[]{false,true}){
 group.Dinos=d;group.Items=it;group.Save(pair);
 var read=Cluster61.Load();Assert(read.Caption64=="Ascensiones"&&read.Id==group.Id,"Nombre e identidad de clúster");
 foreach(var s in pair){
 var ini61=Core.Read(Cluster61.Config(s));
 foreach(string op in new[]{"Upload","Download"}){
 string Flag(string k)=>Ini.Read(ini61,"ServerSettings","Prevent"+op+k);
 Assert(Flag("Dinos")==(!d).ToString()&&Flag("Items")==(!it).ToString()&&Flag("Survivors")=="False","Permisos "+s.Name+" "+op+" dinos="+d+" objetos="+it);}
 var launch=read.Decorate(Manager.StartArgs42("TheIsland_WP","Mi mapa","5","123"," -exclusivejoin",true),read.Find(s));
 Assert(launch.Contains("-clusterid="+group.Id)&&launch.Contains("-Port="+(s==pair[0]?7777:7779)+" ")&&launch.Contains("-mods=123")&&launch.Contains("-ClusterDirOverride=\""+Cluster61.Data+"\""),"Arranque independiente "+s.Name);
 }}
 var reload61=new Server43("Segundo",pair[1].Root);
 Assert(Cluster61.Load().Find(reload61)?.Rcon==27021&&Cluster61.Udp(reload61)==7779,"Recargar selección con instancia nueva");
 Assert(Net50.Endpoint("127.0.0.1",Cluster61.Udp(reload61))=="127.0.0.1:7779","Este PC con puerto del mapa");
 Assert(Net50.Endpoint("192.168.18.6",Cluster61.Udp(reload61))=="192.168.18.6:7779","LAN con puerto del mapa");
 Assert(Cluster61.Load().Dinos&&Cluster61.Load().Items,"Permisos persistentes");
 group.Find(pair[1]).Port=7778;bool rejected61=false;try{group.Save(pair);}catch(IOException){rejected61=true;}
 Assert(rejected61&&Cluster61.Udp(pair[1])==7779,"Rechazar puertos superpuestos sin alterar datos");
 group.Nodes.Clear();group.Save(pair);
 Assert(pair.All(s=>Core.Read(Cluster61.Config(s))==original),"Restaurar permisos y RCON al desactivar");
 new Ports612(7777,27020).Save(pair[0]);new Ports612(7779,27020).Save(pair[1]);
 var notes614=Rcon614.Assign(pair,group,new[]{27021});
 Assert(notes614.Count==1&&Rcon614.Port(pair[0])==27020&&Rcon614.Port(pair[1])==27022,"Migrar TCP repetido evitando TCP en uso");
 Assert(Cluster61.Udp(pair[1])==7779&&Rcon614.Assign(pair,group,Array.Empty<int>()).Count==0,"Conservar UDP y asignación estable");
 bool duplicate614=false;
 try{Rcon614.Unique(pair[1],27020,pair,group);}catch(IOException){duplicate614=true;}
 Assert(duplicate614,"Rechazar nuevo conflicto RCON");
 Assert(!Rcon613.AllowShared,"Claves independientes por defecto");
 Rcon613.Sharing(true);
 var shared615=Rcon613.Ensure(pair[1],27022,pair);
 Assert(Rcon613.AllowShared&&Ini.Read(shared615,Ini.S,"ServerAdminPassword")=="prueba","Conservar contraseña de administrador compartida al activar la opción");
 Rcon613.Sharing(false);
 Assert(!Rcon613.AllowShared,"Volver a exigir contraseñas independientes");
 using(var release615=new System.Threading.ManualResetEventSlim(false)){
  using var both615=new System.Threading.CountdownEvent(2);
  Action park615=()=>{both615.Signal();release615.Wait(5000);};
  var first615=Stop615.Run(pair[0],park615);
  var second615=Stop615.Run(pair[1],park615);
  bool concurrent615=both615.Wait(3000)&&Stop615.Pending(pair[0])&&Stop615.Pending(pair[1]);
  bool repeated615=false;Stop615.Run(pair[0],()=>repeated615=true).GetAwaiter().GetResult();
  release615.Set();Task.WaitAll(first615,second615);
  Assert(concurrent615&&!Stop615.Any,"Dos apagados simultáneos independientes");
  Assert(!repeated615,"Evitar doble apagado del mismo ejecutable");
 }
 var order615=new System.Collections.Generic.List<string>();
 Stop615.Sequence(cmd=>{order615.Add(cmd);return cmd=="ListPlayers"?"No Players Connected":"World Saved";},()=>order615.Add("wait"),true);
 Assert(string.Join("/",order615)=="ListPlayers/SaveWorld/wait/ListPlayers/DoExit","Comprobar el mapa antes y después de guardar");
 foreach(var case615 in new[]{"connected","joined","failed"}){
  int queries615=0;bool exit615=false,fail615=false;
  try{Stop615.Sequence(cmd=>{
   if(cmd=="ListPlayers")return ++queries615==1&&case615=="connected"||queries615==2&&case615=="joined"?"0. jugador":"No Players Connected";
   if(cmd=="DoExit")exit615=true;
   return case615=="failed"?"failed":"World Saved";
  },()=>{},true);}catch(IOException){fail615=true;}
  Assert(fail615&&!exit615,"Conservar servidor activo · "+case615);
 }
 var sep614=Rcon613.Ensure(pair[1],27022,pair);
 Assert(Ini.Read(sep614,Ini.S,"ServerAdminPassword")!="prueba"&&Ini.Read(Core.Read(Cluster61.Config(pair[0])),Ini.S,"ServerAdminPassword")=="prueba","Separar clave repetida sin cambiar otro mapa");
 Assert(sep614==Rcon613.Ensure(pair[1],27022,pair),"Conservar clave independiente");
 var table614=new byte[28];table614[0]=1;table614[4]=5;
 table614[8]=127;table614[11]=1;table614[16]=127;table614[19]=1;
 table614[12]=0x69;table614[13]=0x8c;table614[20]=0xc0;table614[21]=1;table614[24]=42;
 Assert(Rcon614.Owner(table614,27020,49153)==42,"PID de conexión establecida con ambos extremos correctos");
 Assert(Rcon614.Owner(table614,27021,49153)<0&&Rcon614.Owner(table614,27020,49154)<0,"Descartar otro TCP o cliente");
 table614[4]=2;Assert(Rcon614.Owner(table614,27020,49153)<0,"Una escucha sin conexión no verifica el PID");
 table614[0]=2;Assert(Rcon614.Owner(table614,27020,49153)<0,"Rechazar tabla incompleta");
 var probe614=new TcpListener(IPAddress.Loopback,0);probe614.Start();
 try{
 int tcp614=((IPEndPoint)probe614.LocalEndpoint).Port;
 var seen614=Task.Run(()=>{using var conn=probe614.AcceptTcpClient();conn.ReceiveTimeout=3000;return conn.GetStream().ReadByte();});
 bool denied614=false,owner614=false;
 try{Core.Command(tcp614,"test-only","DoExit",client=>{
 if(OperatingSystem.IsWindows())owner614=Rcon614.Owner(tcp614,((IPEndPoint)client.Client.LocalEndPoint).Port)==Environment.ProcessId;
 throw new IOException("PID rechazado");});}catch(IOException){denied614=true;}
 Assert(denied614&&seen614.Result==-1,"Bloqueo antes de enviar contraseña o DoExit");
 if(OperatingSystem.IsWindows())Assert(owner614,"Identificar PID real en Windows");
 }finally{probe614.Stop();}
 Assert(!Update60.Newer("v6.4.5")&&!Update60.Newer("v6.4.2")&&!Update60.Newer("v6.3.2")&&!Update60.Newer("v6.3.1")&&!Update60.Newer("v6.3")&&!Update60.Newer("v6.2.4")&&!Update60.Newer("v6.2.3")&&!Update60.Newer("v6.2.2")&&!Update60.Newer("v6.2.1")&&!Update60.Newer("v6.2")&&!Update60.Newer("v6.1.5")&&!Update60.Newer("v6.1.4")&&!Update60.Newer("v6.1.3")&&!Update60.Newer("v6.1.2")&&!Update60.Newer("v6.1.1")&&!Update60.Newer("v6.1")&&!Update60.Newer("v6.1.0")&&Update60.Newer("v6.4.6"),"Actualizador 6.1");
 var base612=new Ports612(7777,27020);
 var free612=Ports612.Suggest(new[]{base612});
 Assert(free612.Udp==7779&&free612.Rcon==27021,"Sugerir segundo mapa independiente");
 free612.Compare(base612,"A");
 foreach(var conflict in new[]{new Ports612(7777,27023),new Ports612(7778,27023),new Ports612(7781,27020)}){
  bool blocked612=false;try{conflict.Compare(base612,"Isla");}catch(IOException ex){blocked612=ex.Message.Contains("Isla");}
  Assert(blocked612,"Conflicto detectado antes de abrir sockets "+conflict.Udp+" "+conflict.Rcon);
 }
 free612.Save(pair[1]);
 Assert(Cluster61.Udp(reload61)==7779&&Ports612.Tcp(reload61)==27021,"Persistir UDP y RCON sin clúster");
 var line612=free612.Apply(Manager.StartArgs42("Test","ASA","5","123","",true));
 Assert(line612.Contains(" -Port=7779 ")&&!line612.Contains("-clusterid")&&line612.Contains("-mods=123"),"Inicio independiente sin parámetros de clúster");
 var third612=new Server43("Nuevo",Path.Combine(dir61,"C"));
 new Ports612(7781,27022).Save(third612);
 Assert(!File.Exists(Cluster61.Config(third612))&&Ports612.Tcp(third612)==27022&&Cluster61.Udp(third612)==7781,"Puertos antes de instalar ASA");
 foreach(var invalid612 in new[]{"0","abc","65535","1023"}){
 bool bad612=false;try{Ports612.Parse(invalid612,"27020");}catch(IOException){bad612=true;}Assert(bad612,"Descartar UDP inválido "+invalid612);}
 var auto613=Rcon613.Ensure(third612,27022);
 Assert(Ini.Read(auto613,Ini.S,"RCONEnabled")=="True"&&Ini.Read(auto613,Ini.S,"RCONPort")=="27022","RCON automático en servidor nuevo");
 Assert(Ini.Read(auto613,Ini.S,"ServerAdminPassword").Length==32&&auto613==Rcon613.Ensure(third612,27022),"Clave generada una vez");
 var fixed613=Rcon613.Configure("[ServerSettings]\r\nRCONEnabled=False\r\nRCONEnabled=False\r\nServerAdminPassword=original\r\nServerPassword=entrada",27021);
 Assert(Ini.Find(Ini.Rows(fixed613),Ini.S,"RCONEnabled").Count==1&&Ini.Read(fixed613,Ini.S,"RCONEnabled")=="True","Corregir RCON duplicado y desactivado");
 Assert(Ini.Read(fixed613,Ini.S,"ServerAdminPassword")=="original"&&Ini.Read(fixed613,Ini.S,"ServerPassword")=="entrada","Conservar claves existentes");
 bool refused613=false;try{Rcon613.Configure(fixed613.Replace("entrada","original"),27021);}catch(IOException){refused613=true;}Assert(refused613,"Bloquear claves idénticas");
 }finally{Storage532.Base=old61;Directory.Delete(dir61,true);}
 Assert(Manager.Main544("UnrealWindow","",1024,680,false,0),"ASA sin título nativo");
 Assert(Manager.Main544("Custom","ARK",900,500,false,0x40000),"Marco nativo redimensionable");
 Assert(!Manager.Main544("#32770","",1024,680,false,0x40000),"Proteger diálogo");
 Assert(!Manager.Main544("UnrealWindow","Fatal error",1024,680,false,0),"Proteger error");
 Assert(!Manager.Main544("UnrealWindow","",1024,680,true,0),"Proteger ventana dependiente");
 Assert(!Manager.Main544("UnrealWindow","",100,100,false,0),"Ignorar controles pequeños");
 Assert(Manager.Label545(false,true)=="Detenido","Detenido prevalece sobre registro anterior");
 Assert(Manager.Label545(true,false)=="Iniciando","Proceso sin confirmación");
 Assert(Manager.Label545(true,true)=="Listo para jugar","Partida disponible");
 Assert(Manager.Parse546("No Players Connected").Length==0,"Lista vacía confirmada");
 Assert(Manager.Parse546("")==null,"Sin respuesta RCON");
 Assert(Manager.Parse546("0. Andre, 0123456789abcdef0123456789abcdef").Single()=="Andre","Nombre sin ID");
 Assert(Manager.Hint55("ListP").StartsWith("ListPlayers"),"Sugerencia de consola RCON");
 Assert(Manager.Hint55("")=="","Consola sin entrada");
 Assert(Manager.Hint55("NotACommand123")=="","Sin sugerencia incorrecta");
 Assert(Manager.Copy55("missing.zip")=="missing.zip","Copia movida o ausente");
 Assert(Manager.Phase55("LoadGameMods")=="Cargando mods","Estado de mods");
 Assert(Manager.Phase55("Full Startup: 56")=="Esperando anuncio de ASA","Esperar disponibilidad");
 Assert(Manager.Phase55("Loading Map")=="Cargando el mundo","Carga de mapa");
 var folder551=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));var file551=Path.Combine(folder551,"Visual55.txt");try{VisualStore551.Save(file551,"#42C6FF",new int[7]);Assert(File.ReadAllLines(file551).Length==8,"Apariencia inicial");VisualStore551.Save(file551,"#80A5FF",new[]{2,1,3,1,1,2,1});Assert(File.ReadAllLines(file551).SequenceEqual(new[]{"#80A5FF","2","1","3","1","1","2","1"}),"Reabrir tema y siete opciones");Assert(Directory.GetFiles(folder551).Length==1,"Sin temporales de apariencia");}finally{Directory.Delete(folder551,true);}
 var gate551=new PanelGate551();int entered551=0;gate551.TryOpen(0,()=>{entered551++;for(int j=0;j<20;j++)gate551.TryOpen(0,()=>entered551++);});Assert(entered551==1,"Bloquear aperturas repetidas del mismo panel y del otro botón");Assert(!gate551.TryOpen(1,()=>entered551++),"Respetar otros diálogos activos");Assert(gate551.TryOpen(0,()=>entered551++)&&entered551==2,"Reabrir al cerrar");try{gate551.TryOpen(0,()=>throw new IOException());}catch(IOException){}Assert(gate551.TryOpen(0,()=>{}),"Recuperar accesos tras error");
 Assert(Palette552.Hex("fe12AB")=="#FE12AB","Campo sin prefijo");
 Assert(Palette552.Hex(" #fe12ab ")=="#FE12AB","Pegar con prefijo");
 Assert(Palette552.Hex("###FE12AB")=="#FE12AB","Normalizar almohadillas");
 bool invalid552=false;try{Palette552.Hex("GG00FF");}catch(ArgumentException){invalid552=true;}Assert(invalid552,"Validación hexadecimal");
 Assert(Palette552.Map("#071E2E",1,"#FFFFFF")=="#000000"&&Palette552.Map("#071E2E",2,"#000000")=="#FFFFFF","Contraste de botones");
 foreach(string key552 in new[]{"#26B7FC","#179FE0","#576372","#243D50","#59C5FA","#32BAF7"})Assert(Palette552.Map(key552,0,"#F38910")!=Palette552.Map(key552,0,"#35A3F3"),"Acento dinámico "+key552);
 foreach(string key552 in new[]{"#202126","#1D1F25","#2B2C32","#1E2026"})Assert(Enumerable.Range(0,3).Select(i=>Palette552.Map(key552,i,"#CC88EE")).Distinct().Count()==3,"Tema "+key552);
 Assert(Enumerable.Range(0,10).All(x=>Palette552.First(false,x)==x),"Destino directo de todas las secciones");
 Assert(Palette552.First(true,0)==5,"Inicio directo en consola");
 Assert(Rules56.More(true,2)&&Rules56.More(true,1),"Cierre desde editor hasta propietario");
 Assert(!Rules56.More(false,2)&&!Rules56.More(true,0),"Interrumpir si se cancela o no quedan vistas");
 Assert(Rules56.Pins("8,8,6,14,-1,3,1").SequenceEqual(new[]{8,6,3}),"Validar accesos del resumen");
 Assert(Rules56.Pins("").SequenceEqual(new[]{5,6,7}),"Accesos iniciales");
 Assert(Rules56.Estimate(new[]{"99","52","60","59","800","58"})==59,"Mediana de cinco inicios");
 Assert(Rules56.Estimate(new[]{"0","abc","7201"})==0,"Sin tiempos válidos");
 Assert(Rules56.Estimate(new[]{"50","51"})==50.5,"Mediana par");
 Assert(Rules56.Rate("0,002")&&Rules56.Rate("500")&&!Rules56.Rate("0")&&!Rules56.Rate("1.2.3"),"Validar ajustes rápidos");
 Assert(Rules56.Stage("Cargando el mundo",true,false)==2&&Rules56.Stage("",true,true)==4&&Rules56.Stage("",false,true)==0,"Etapas de arranque");
 Assert(Palette552.Map("#24252A",3,"#FFFFFF")!=Palette552.Map("#24252A",4,"#FFFFFF"),"Temas Bosque y Ciruela");
 Assert(Search57.Find("crecimiento").First().key=="BabyMatureSpeedMultiplier","Buscar crecimiento de crías");
 Assert(Search57.Find("BABYMATURESPEEDMULTIPLIER").First().key=="BabyMatureSpeedMultiplier","Nombre INI sin distinguir mayúsculas");
 Assert(Search57.Find("incubacion").First().key=="EggHatchSpeedMultiplier","Búsqueda sin tildes");
 Assert(Search57.Find("discord").First().route==23,"Discord en Integraciones");
 Assert(Search57.Find("playit").First().route==7,"Playit en conexiones");
 Assert(Search57.Find("crear servidor").First().route==Search57.Guide,"Reabrir asistente con un perfil");
 Assert(Search57.Find("cultivos crecimiento").First().key=="CropGrowthSpeedMultiplier","Coincidencia de varias palabras");
 Assert(Search57.Find("###").Any()&&!Search57.Find("zzzzzzzzzzzzzzz").Any(),"Resultados vacíos y texto sin coincidencia");
 Assert(Search57.All.Select(x=>x.route).Distinct().Count()==Search57.All.Length,"Rutas únicas del buscador");
 Assert(Search57.All.Count(x=>x.route>=100)==new StreamReader(typeof(Tests).Assembly.GetManifestResourceStream("Ajustes.txt")).ReadToEnd().Split((char)10).Count(x=>x.Split('|').Length>=6),"Catálogo completo de ajustes");
 var work571=Path.Combine(Path.GetTempPath(),"test571-"+Guid.NewGuid().ToString("N"));
 try{
 var a571=new Server43("Island",Path.Combine(work571,"island"));
 var b571=new Server43("Center",Path.Combine(work571,"center"));
 var cat571=Path.Combine(work571,"profiles.tsv");
 var both571=new[]{a571,b571};
 foreach(var p571 in both571){Core.Write(p571.Exe,"test");Core.Write(Path.Combine(p571.Live,"world.ark"),"world");Core.Write(Path.Combine(p571.Game,"Engine","data"),"demo");Core.Write(Path.Combine(p571.Home,"Copias","backup.zip"),"copy");}
 Server43.Store(cat571,both571.ToList());
 var dirs571=Removal571.Targets(a571,both571,AppContext.BaseDirectory);
 Assert(dirs571.Length==2,"Carpetas ASA identificadas");
 bool blocked571=false;try{Removal571.Targets(a571,both571,a571.Live);}catch(IOException){blocked571=true;}
 Assert(blocked571,"No eliminar el administrador");
 bool rollback571=false;try{Removal571.Stage(a571,dirs571,()=>throw new IOException("test"));}catch(IOException){rollback571=true;}
 Assert(rollback571&&File.Exists(a571.Exe)&&File.Exists(Path.Combine(a571.Live,"world.ark")),"Volver al origen si falla el catálogo");
 var trash571=Removal571.Stage(a571,dirs571,()=>Server43.Store(cat571,new[]{b571}.ToList()));
 Assert(File.Exists(Path.Combine(trash571,"ShooterGame","Saved","world.ark"))&&!File.Exists(a571.Exe),"Partida recuperable");
 Assert(Server43.Read(cat571).Single().Name=="Center"&&File.Exists(b571.Exe),"Mantener el segundo servidor");
 Removal571.Purge(trash571,dirs571);
 Assert(!Directory.Exists(trash571)&&File.Exists(Path.Combine(a571.Home,"Copias","backup.zip")),"Borrado permanente de prueba conserva copias");
 Directory.CreateDirectory(Path.Combine(b571.Live,"Panel41"));bool protect571=false;try{Removal571.Inspect(b571.Live);}catch(IOException){protect571=true;}
 Assert(protect571,"Proteger datos del panel");
 }finally{if(Directory.Exists(work571))Directory.Delete(work571,true);}
 string acf572="\"appid\" \"2430930\"\n\"BytesToDownload\" \"1000\"\n\"BytesDownloaded\" \"375\"";
 Assert(Steam572.Manifest(acf572).percent==37.5,"Porcentaje del manifiesto de ASA");
 Assert(Steam572.Manifest(acf572.Replace("2430930","100")).percent==null,"Ignorar manifiestos ajenos");
 Assert(Steam572.Manifest(acf572.Replace("1000","0")).percent==null,"Sin porcentaje ficticio");
 Assert(Steam572.FromLine("Update state (0x61) downloading, progress: 22.00 (220 / 1000)").percent==22,"Progreso de salida de Steam");
 Assert(Steam572.FromLine("[ 100%] Downloading update (43,472 of 43,472 KB)...").percent==null,"Separar actualización de SteamCMD y descarga ASA");
 Assert(Steam572.Event("AppID 2430930 update state token=demo")=="","Excluir líneas privadas de Steam");
 var root572=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));try{
 var content572=Path.Combine(root572,"logs","content_log.txt");
 var panel572=Path.Combine(root572,"panel");
 Core.Write(content572,"AppID 2430930 old event\n");
 var observer572=new Steam572(root572,Path.Combine(root572,"ASA"),panel572);
 File.AppendAllText(content572,"AppID 2430930 update state : Downloading\n");
 var now572=DateTime.UtcNow;
 observer572.Sample(now572,"lectura simulada");
 var first572=Feed54.Tail(Feed54.FileName(panel572,1));
 Assert(first572.Contains("Downloading")&&!first572.Contains("old event"),"Registros nuevos sin stdout");
 observer572.Sample(now572.AddSeconds(1),"lectura simulada");
 Assert(Feed54.Tail(Feed54.FileName(panel572,1))==first572,"Evitar duplicados de Steam");
 Core.Write(Path.Combine(root572,"steamapps","appmanifest_2430930.acf"),acf572);
 observer572.Sample(now572.AddSeconds(11),"segunda lectura");
 Assert(observer572.Percent==37.5&&Feed54.Tail(Feed54.FileName(panel572,1)).Contains("segunda lectura"),"Actividad periódica con salida en silencio");
 File.AppendAllText(content572,"AppID 2430930 scheduler finished : removed from schedule (result Suspended, state 0xc)\n");
 Core.Write(Path.Combine(root572,"steamapps","appmanifest_2430930.acf"),acf572.Replace("375","1000"));
 observer572.Sample(now572.AddSeconds(12),"test");
 Assert(observer572.Suspended581&&observer572.Percent==null&&observer572.Status("").Contains("Suspendido"),"Suspensión prevalece sobre manifiesto completo");
 Assert(!observer572.Due581(now572.AddSeconds(71))&&observer572.Due581(now572.AddSeconds(72)),"Espera antes de pedir salida");
 File.AppendAllText(content572,"AppID 2430930 update state : Verifying\n");
 observer572.Sample(now572.AddSeconds(73),"test");
 Assert(!observer572.Suspended581&&observer572.Status("").Contains("Verificando")&&observer572.Percent==null,"Verificación sin porcentaje anterior");
 observer572.Observe581("AppID 2430930 result Suspended",now572);
 observer572.Observe581("Success! App '2430930' fully installed.",now572);
 Assert(!observer572.Suspended581,"Confirmación posterior de Steam");
 string args581="";
 Install573.Start(false,"ASA",a=>{args581=a;return Task.FromResult(0);},()=>Task.CompletedTask,false).GetAwaiter().GetResult();
 Assert(args581.Contains("+app_update 2430930 +quit")&&!args581.Contains("validate"),"Actualizar sin validar forzosamente");
 }finally{Directory.Delete(root572,true);}
 var seq573=new System.Collections.Generic.List<string>();int waits573=0;
 int Sim573(bool fresh,params int[] codes){
  seq573.Clear();waits573=0;
  return Install573.Start(fresh,"My Server",arg=>{seq573.Add(arg);return Task.FromResult(codes[seq573.Count-1]);},()=>{waits573++;return Task.CompletedTask;}).GetAwaiter().GetResult();
 }
 Assert(Sim573(true,7,0)==0&&seq573.Count==2&&seq573[0]=="+quit"&&seq573[1].Contains("app_update 2430930 validate")&&waits573==1,"SteamCMD nuevo continúa tras actualizarse");
 Assert(Sim573(true,0,0)==0&&seq573.Count==2,"Preparación normal y descarga");
 Assert(Sim573(false,7,0)==0&&seq573.Count==2&&waits573==1,"Reintento automático de SteamCMD");
 Assert(Sim573(false,7,7)==7&&seq573.Count==2,"Reintento limitado");
 bool blocked573=false;try{Sim573(true,2);}catch(IOException){blocked573=true;}
 Assert(blocked573&&seq573.Count==1,"Detener tras fallo de preparación");
 var base573=Path.Combine(Path.GetTempPath(),"test573-"+Guid.NewGuid().ToString("N"));try{
 var s573=new Server43("Demo",Path.Combine(base573,"demo"));var list573=new[]{s573};var cat573=Path.Combine(base573,"index.tsv");Core.Write(s573.Exe,"demo");Core.Write(Path.Combine(s573.Home,"SteamCMD","steamcmd.exe"),"test");Core.Write(Path.Combine(base573,"Copias","keep.zip"),"ok");
 void Guard573()=>Delete573.Guard(s573,list573,AppContext.BaseDirectory,cat573);
 Guard573();
 var note573=Path.Combine(s573.Home,"notes.txt");Core.Write(note573,"ok");blocked573=false;try{Guard573();}catch(IOException){blocked573=true;}
 Assert(!blocked573&&File.Exists(note573),"Admitir archivos adicionales sin borrarlos durante revisión");
 Core.Write(Path.Combine(s573.Game,"NOTICES.txt"),"notice");Core.Write(Path.Combine(s573.Home,"Puertos612.ini"),"test");
 new FileInfo(Path.Combine(s573.Game,"NOTICES.txt")).IsReadOnly=true;Guard573();Assert(File.Exists(Path.Combine(s573.Game,"NOTICES.txt")),"Admitir NOTICES.txt dentro de ASA");
 blocked573=false;try{Delete573.Guard(s573,list573,s573.Home,cat573);}catch(IOException){blocked573=true;}
 Assert(blocked573,"Proteger la carpeta del gestor");
 try{Delete573.Stage(s573,()=>throw new IOException("test"));}catch(IOException){}
 Assert(File.Exists(s573.Exe),"Recuperar raíz ante fallo del catálogo");
 var archived573=Delete573.Stage(s573,()=>{});Delete573.Purge(archived573);
 Assert(!Directory.Exists(s573.Home)&&!Directory.Exists(archived573)&&File.Exists(Path.Combine(base573,"Copias","keep.zip")),"Borrar la raíz y conservar copia externa");
 }finally{if(Directory.Exists(base573))Directory.Delete(base573,true);}
 const string title="ASA 103.5 | Process 25204 | Mem: 0.4 GB | Booting...";
 var root603=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));
 var previous603=Storage532.Base;
 try{
 Storage532.Base=root603;Storage532.Init();
 Core.Write(Path.Combine(root603,"Panel41","Bandeja58.ini"),"1");
 Assert(ClosePolicy603.Current==0,"Preguntar por defecto incluso con ajuste anterior");
 foreach(int mode603 in new[]{1,2,0}){
 ClosePolicy603.Save(mode603);Assert(ClosePolicy603.Current==mode603,"Persistencia del modo de cierre "+mode603);}
 Core.Write(Session602.FileFor("CerrarX"),"bad");Assert(ClosePolicy603.Current==0,"Ajuste inválido vuelve a preguntar");
 Assert(Update60.Source()=="Jojosolod0s/ARK-Manager","Origen de actualización fijo");
 }finally{Storage532.Base=previous603;if(Directory.Exists(root603))Directory.Delete(root603,true);}
 Assert(Session602.Section("9")==9&&Session602.Section("-1")==0&&Session602.Section("12")==0&&Session602.Section("texto")==0,"Retomar solo secciones del servidor");
 Assert(!Session602.Safe("https://discord.com/api/webhooks/123/secret").Contains("secret"),"Omitir credenciales en avisos");
 Assert(Session602.Safe("Actualización completada")=="Actualización completada","Conservar avisos ordinarios");
 var dir602=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));
 try{
 var today602=DateTime.UtcNow;
 string Put602(string id,string filename,int age){
 var f=Path.Combine(dir602,id,filename);Core.Write(f,"test");File.SetLastWriteTimeUtc(f,today602.AddDays(-age));return f;}
 string Guid602()=>Guid.NewGuid().ToString("N");
 var first602=Put602(Guid602(),"ARKManager_Setup_6.0.1.exe",18);
 var keep602=Put602(Guid602(),"ARKManager_Setup_6.0.2.exe",10);
 var other602=Put602("Descargas","ARKManager_Setup_6.0.0.exe",20);
 var notes602=Put602(Guid602(),"Notas.txt",20);
 var folder602=Guid602();Put602(folder602,"datos.txt",40);var mixed602=Put602(folder602,"ARKManager_Setup_5.0.exe",40);
 Assert(Session602.Clean(dir602,today602)==1&&!File.Exists(first602),"Retirar el instalador de caché antiguo");
 Assert(File.Exists(keep602)&&File.Exists(notes602)&&File.Exists(mixed602)&&File.Exists(other602),"Conservar el último instalador y archivos ajenos");
 Put602(Guid602(),"ARKManager_Setup_6.0.3.exe",2);var recent602=Put602(Guid602(),"ARKManager_Setup_6.0.4.exe",1);
 Assert(Session602.Clean(dir602,today602)==1&&File.Exists(recent602)&&Session602.Clean(dir602,today602)==0,"Respetar plazo de siete días y limpieza repetida");
 }finally{if(Directory.Exists(dir602))Directory.Delete(dir602,true);}
 Assert(Update60.Default=="Jojosolod0s/ARK-Manager"&&Update60.Valid(Update60.Default),"Repositorio predeterminado 6.0.1");
 Assert(!Update60.Newer("v6.0.1")&&!Update60.Newer("v6.0.1.0")&&!Update60.Newer("v6.0.2")&&!Update60.Newer("v6.0.3")&&Update60.Newer("v6.4.6"),"Comparación de versión inicial y siguiente");
 Assert(Update60.Snoozed("u/repo|v6.1|200","u/repo","v6.1",199)&&!Update60.Snoozed("u/repo|v6.1|200","u/repo","v6.1",200),"Vencimiento del aplazamiento");
 Assert(!Update60.Snoozed("u/repo|v6.1|200","u/repo","v6.2",199)&&!Update60.Snoozed("u/repo|v6.1|200","x/repo","v6.1",199),"Avisos independientes por versión y repositorio");
 Assert(Update60.Notes("{\"body\":\"Mejoras de estabilidad\"}")=="Mejoras de estabilidad"&&Update60.Notes("{}").Length>0,"Notas de versión opcionales");
 var f601=Path.GetTempFileName();try{
 File.WriteAllText(f601,"abc");var digest601="ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad";
 Assert(Update60.ValidFile(f601,digest601),"Instalador con suma correcta");
 File.AppendAllText(f601,"x");Assert(!Update60.ValidFile(f601,digest601),"Rechazar instalador modificado");
 }finally{File.Delete(f601);}
 Assert(Update60.Valid("equipo/ark-panel")&&!Update60.Valid("repo/../mal")&&!Update60.Valid("https://github.com/a/b"),"Validación del repositorio");
 Assert(!Update60.Newer("v6.0")&&!Update60.Newer("6.0.0")&&!Update60.Newer("5.9.5"),"No ofrecer regresión ni actualización idéntica");
 Assert(Update60.Newer("6.4.6")&&Update60.Newer("v6.10"),"Detectar una versión posterior");
 var json60="{\"tag_name\":\"v6.4.6\",\"assets\":[{\"name\":\"ARKManager_Setup_6.4.6.exe\",\"digest\":\"sha256:"+new string('b',64)+"\"}]}";
 Assert(Update60.Read(json60).name=="ARKManager_Setup_6.4.6.exe","Seleccionar el instalador de la versión indicada");
 Assert(Update60.Read(json60.Replace("sha256:","")).name==""&&Update60.Read(json60.Replace("_6.4.6","_6.4")).name=="","No descargar un instalador sin digest o de otra versión");
 bool bad60=false;try{Update60.Newer("6.1/extra");}catch(IOException){bad60=true;}Assert(bad60,"Rechazar etiquetas inválidas");
 var work595=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));
 try{
 var source595=Path.Combine(work595,"portátil");
 var dest595=Path.Combine(work595,"usuario");
 var cat595=Path.Combine(work595,"servers.tsv");
 var cfg595=Path.Combine(source595,"Panel41","Visual55.txt");
 var save595=Path.Combine(source595,"Copias","uno","test.zip");
 Directory.CreateDirectory(Path.Combine(source595,"Panel41","vacio"));
 Core.Write(cfg595,"tema original");Core.Write(save595,"abc");Core.Write(save595+".keep","1");
 Core.Write(Path.Combine(source595,"ASA","archivo"),"externo");
 var srv595=new Server43("Prueba",Path.Combine(source595,"ASA"));
 Core.Write(cat595,srv595.Line);
 long Copy595(string dest,Action<int,int,long> progress,System.Threading.CancellationToken token=default)=>Data595.Migrate(source595,dest,cat595,token,progress);
 Assert(Copy595(dest595,(a,b,c)=>{})==4&&Data595.Ready(dest595),"Migración verificada de cuatro archivos");
 Assert(Core.Read(Path.Combine(dest595,"Panel41","Visual55.txt"))=="tema original"&&File.Exists(cfg595),"Conservar preferencias originales");
 Assert(Directory.Exists(Path.Combine(dest595,"Panel41","vacio")),"Mantener subcarpetas vacías");
 Assert(File.Exists(Path.Combine(dest595,"Copias","uno","test.zip.keep"))&&!Directory.Exists(Path.Combine(dest595,"ASA")),"Protección de copia sin duplicar ASA");
 bool refused595=false;try{Copy595(dest595,(a,b,c)=>{});}catch(IOException){refused595=true;}
 Assert(refused595,"Nunca reemplazar datos existentes");
 var interrupted595=dest595+"2";using var cancel595=new System.Threading.CancellationTokenSource();
 try{Copy595(interrupted595,(a,b,c)=>cancel595.Cancel(),cancel595.Token);}catch(OperationCanceledException){}
 Assert(!Directory.Exists(interrupted595)&&!Directory.GetDirectories(work595,"*.tmp-*").Any(),"Cancelar y limpiar copia incompleta");
 refused595=false;try{Copy595(interrupted595,(a,b,c)=>{if(a==1)Core.Write(cfg595,"modificado durante la copia");});}catch(IOException){refused595=true;}
 Assert(refused595&&!Directory.Exists(interrupted595),"Detener migración ante cambios concurrentes");
 Core.Write(cat595,"dañado");Data595.Recover(cat595,Path.Combine(dest595,"Catalogo595.tsv"));
 Assert(Server43.Read(cat595).Single().Name=="Prueba"&&Directory.GetFiles(work595,"*.danado-*").Length==1,"Restaurar el catálogo y conservar el dañado");
 Core.Write(cfg595,"otro");Assert(Core.Read(cfg595+".prev")=="modificado durante la copia","Conservar la versión previa al guardar");
 }finally{if(Directory.Exists(work595))Directory.Delete(work595,true);}
 using(var cancel59=new Cancel59()){
 int forced59=0;cancel59.Force(99999,()=>forced59++);
 Assert(forced59==0&&!cancel59.Requested,"Sin cierre antes de cancelar");
 cancel59.Request(200);cancel59.Request(300);
 Assert(cancel59.Token.IsCancellationRequested&&!cancel59.Offer(12199),"Cancelación normal antes de forzar");
 cancel59.Force(12200,()=>forced59++);cancel59.Force(13000,()=>forced59++);
 Assert(forced59==1&&!cancel59.Offer(15000),"Un único cierre autorizado tras doce segundos");
 bool resume59=false;
 try{cancel59.Token.ThrowIfCancellationRequested();resume59=true;}catch(OperationCanceledException){}
 Assert(!resume59,"Interrumpir continuación tras cancelar");
 }
 var test59=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));Directory.CreateDirectory(test59);
 try{
 string zip59(int n)=>Path.Combine(test59,"Auto-20261219-000000-00"+n+".zip");
 for(int n=1;n<=4;n++)Core.Write(zip59(n),"abc");
 Core.Write(zip59(1)+".keep","1");Core.Write(Path.Combine(test59,"Manual-1.zip"),"abc");
 Assert(Policy59.Prune(test59,2,0).SequenceEqual(new[]{zip59(2)}),"Conservar las protegidas y las manuales");
 Assert(Policy59.Prune(test59,10,1).Length==2,"Cuota conserva la última aunque la exceda");
 Assert(!Policy59.Prune(test59,10,0).Any(),"Cuota desactivada");
 Assert(Policy59.Disk(1024).Contains("Poco espacio"),"Advertencia de espacio reducido");
 var saved59=Path.Combine(test59,"Saved");Core.Write(Path.Combine(saved59,"SavedArks","TheIsland.ark"),"world");
 foreach(var mode59 in new[]{CompressionLevel.Fastest,CompressionLevel.Optimal,CompressionLevel.NoCompression}){
 var archive59=Path.Combine(test59,mode59+".zip");Core.Backup(saved59,archive59,mode59);
 Assert(Manager.Verify42(archive59).Length>0,"Verificación de copia "+mode59);
 }
 }finally{Directory.Delete(test59,true);}
 var sample58=new Transfer58();var d58=DateTime.UtcNow;
 sample58.Add("Update state (0x61) downloading (0 / 5000000)",d58);
 sample58.Add("Update state (0x61) downloading (2000000 / 5000000)",d58.AddSeconds(2));
 Assert(sample58.Speed(d58.AddSeconds(2)).Contains("00:00:03"),"Tiempo restante a partir de bytes observados");
 Assert(!sample58.Speed(d58.AddSeconds(20)).Contains("MB/s"),"Descartar velocidad caducada");
 Assert(Transfer58.Read("Update state downloading (10 / 5)").total==0,"Excluir cifras incoherentes");
 Assert(Transfer58.Read(acf572).total>0,"Bytes de manifiesto de ASA");
 sample58.Add("Update state downloading (5000000 / 5000000)",d58.AddSeconds(10));
 Assert(!sample58.Speed(d58.AddSeconds(10)).Contains("MB/s"),"Final de transferencia sin velocidad ficticia");
 Assert(Transfer58.Space(-1).Contains("sin verificar"),"Disco sin datos");
 Assert(Manager.IsAsa541(title,"Log",25204),"Ventana de ASA en arranque");
 Assert(!Manager.IsAsa541(title,"Log",2520),"Otro PID");
 Assert(Manager.IsAsa541("ASA 103.5 | Process 2732 | Mem: 0.4 GB | Booting...","#32770",2732),"Consola gráfica de ASA");
 Assert(Manager.IsAsa541("ASA 103.5|Process 2732|Mem: 1 GB","Log",2732),"Separadores compactos");
 Assert(!Manager.IsAsa541("ASA 103.5 | Process 2732 | Warning","#32770",2732),"Diálogo de aviso");
 Assert(!Manager.IsAsa541(title+" Fatal error","Log",25204),"Aviso de error");
 Assert(!Manager.IsAsa541("Playit.gg","Log",25204),"Otra ventana");
 foreach(string a in new[]{"192.168.1.19","10.1.2.3","172.16.0.1","172.31.255.1"})Assert(Net50.Local(IPAddress.Parse(a)),"LAN "+a);
 foreach(string a in new[]{"127.0.0.1","172.15.1.1","172.32.1.1","192.169.1.1","169.254.1.1","::1"})Assert(!Net50.Local(IPAddress.Parse(a)),"excluir "+a);
 foreach(string a in new[]{"amigos.example:13137","203.0.113.12:65535"})Assert(Net50.Public(a)==a,"destino "+a);
 foreach(string a in new[]{"test:0","test:65536","http://host:7777","host","host:7777\nextra"}){bool err=false;try{Net50.Public(a);}catch(IOException){err=true;}Assert(err,"rechazar destino inválido");}
 var work54=Path.Combine(Path.GetTempPath(),"ARK-"+Guid.NewGuid().ToString("N"));
 try{
 Assert(Feed54.Args("a -log -mods=12",true)=="a -stdout -FullStdOutLogOutput -mods=12","ASA integrado conserva parámetros");
 Assert(Feed54.Args("a -log",false)=="a -log","consola externa original");
 Assert(Feed54.Delta("inicio","inicio fin")==" fin","anexar sin repetir");
 Assert(Feed54.Delta("anterior","nuevo")=="nuevo","cambio de registro");
 var span54=new string('b',60);Assert(Feed54.Delta("a"+span54,span54+"c")=="c","ventana móvil");
 Assert(Feed54.Kind("Fatal error")==1&&Feed54.Kind("Warning")==2&&Feed54.Kind("Mods")==3&&Feed54.Kind("Verified")==4&&Feed54.Kind("[RCON] Warning")==5,"filtros de consola");
 Assert(!Feed54.Clean("https://playit.gg/claim/abc").Contains("abc"),"ocultar enlace de emparejamiento");
 Assert(Feed54.Clean("\u001b[31mHola\u001b[0m")=="Hola","limpiar códigos de color");
 for(int k=0;k<3;k++)Feed54.Write(work54,k,"canal"+k);
 for(int k=0;k<3;k++){string v54=Feed54.Tail(Feed54.FileName(work54,k));Assert(v54.Contains("canal"+k)&&!v54.Contains("canal"+((k+1)%3)),"separar "+Feed54.Names[k]);}
 string file54=Feed54.FileName(work54,0);File.WriteAllText(file54,new string('z',2097152));Feed54.Write(work54,0,"reinicio");
 Assert(File.Exists(file54+".1")&&Feed54.Tail(file54).Contains("reinicio"),"rotación de registros");
 }finally{if(Directory.Exists(work54))Directory.Delete(work54,true);}
 var temp431=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());
 try{
 Storage532.Base=Path.Combine(temp431,"app");Storage532.Init();var a431=new Server43("Isla",Path.Combine(temp431,"isla"));var b431=new Server43("Nuevo mundo",Path.Combine(temp431,"segundo"));Directory.CreateDirectory(b431.Root);
 Core.Write(a431.Exe,"mock");Core.Write(Path.Combine(a431.Saved,"SavedArks","Isla.ark"),"original");
 Core.Write(Path.Combine(a431.Saved,"SavedArks","actor.arkprofile"),"character");
 Core.Write(Path.Combine(a431.Game,"ShooterGame","Saved-anterior-123","test.ark"),"old");
 Core.Write(Path.Combine(a431.Saved,"Manager2.ini"),Manager.Metadata42("TheIsland_WP",4,"1143315","1143315,-935408",true));
 var conf431=Path.Combine(a431.Saved,"Config","WindowsServer");
 Core.Write(Path.Combine(conf431,"Game.ini"),"["+Ini.G+"]\r\nBabyMatureSpeedMultiplier=500");
 Core.Write(Path.Combine(conf431,"GameUserSettings.ini"),"[ServerSettings]\r\nServerAdminPassword=oldKey\r\nServerPassword=oldPass\r\nRCONEnabled=True\r\n[SessionSettings]\r\nSessionName=oldName");
 Core.Write(Path.Combine(a431.Root,"Panel41","Operaciones.ini"),"secret");Core.Write(Path.Combine(a431.Root,"Panel41","Panel.ini"),"[UI]\r\nExclusive=True");
 Core.Write(Path.Combine(a431.Game,"ShooterGame","Binaries","Win64","PlayersExclusiveJoinList.txt"),new string('a',32));
 var mod431=Path.Combine("ShooterGame","Binaries","Win64","ShooterGame","Mods","83374","1143315","mod.pak");
 Core.Write(Path.Combine(a431.Game,mod431),"local");Core.Write(Path.Combine(a431.Saved,"Mods","example.pak"),"savedmod");
 Server43.Duplicate(a431,b431,"Ragnarok_WP",true,true,null);
 var dest431=Core.Read(Path.Combine(b431.Saved,"Manager2.ini"));var gus431=Core.Read(Path.Combine(b431.Saved,"Config","WindowsServer","GameUserSettings.ini"));
 Assert(File.Exists(b431.Exe)&&File.Exists(a431.Exe),"dos instalaciones independientes");
 Assert(Core.Get(dest431,"ASA","Map")=="Ragnarok_WP"&&Manager.SteamOnly42(dest431),"otro mapa y Solo PC");
 Assert(Core.Get(dest431,"ASA","Order41")=="1143315,-935408","orden y pausas clonados");
 Assert(Core.Read(Path.Combine(b431.Game,mod431))=="local"&&File.Exists(Path.Combine(b431.Saved,"Mods","example.pak")),"copiar archivos de mods locales");
 Assert(!Directory.Exists(Path.Combine(b431.Saved,"SavedArks"))&&!Directory.Exists(Path.Combine(b431.Game,"ShooterGame","Saved-anterior-123")),"sin mundo ni jugadores anteriores");
 Assert(Core.Read(Path.Combine(a431.Saved,"SavedArks","Isla.ark"))=="original","partida original intacta");
 Assert(gus431.Contains("SessionName=Nuevo mundo")&&gus431.Contains("oldPass")&&!gus431.Contains("oldKey"),"nombre nuevo y rotación de clave de admin");
 Assert(Core.Read(Path.Combine(b431.Saved,"Config","WindowsServer","Game.ini")).Contains("=500"),"crianza heredada");
 Assert(!File.Exists(Path.Combine(Storage532.Folder(b431,"Panel41"),"Operaciones.ini")),"webhook aislado");
 Assert(Core.Read(Path.Combine(Storage532.Folder(b431,"Panel41"),"Panel.ini")).Contains("Exclusive=True"),"restricción privada conservada");
 var c431=new Server43("Tercero",Path.Combine(temp431,"tercero"));Directory.CreateDirectory(c431.Root);
 Server43.Duplicate(a431,c431,"TheCenter_WP",false,false,null);
 Assert(Ini.Read(Core.Read(Cluster61.Config(c431)),Ini.S,"RCONEnabled")=="True","Duplicado sin ajustes con RCON");
 Assert(!File.Exists(Path.Combine(c431.Game,mod431))&&Core.Get(Core.Read(Path.Combine(c431.Saved,"Manager2.ini")),"ASA","Mods")=="","copia sin mods");
 Assert(!File.Exists(Path.Combine(c431.Saved,"Mods","example.pak"))&&Core.Read(Path.Combine(c431.Saved,"Config","WindowsServer","Game.ini"))=="","ajustes limpios");
 bool reject431=false;try{Server43.Duplicate(a431,c431,"TheCenter_WP",true,true,null);}catch(IOException){reject431=true;}Assert(reject431,"proteger instalación existente");
 Storage532.Prepare(a431,out var panel532,out var backups532);
 Assert(Directory.Exists(backups532)&&panel532.StartsWith(Storage532.Base)&&backups532.StartsWith(Storage532.Base),"datos junto al administrador");
 Assert(Core.Read(Path.Combine(panel532,"Operaciones.ini"))=="secret","importar panel anterior");
 Core.Write(Path.Combine(panel532,"Operaciones.ini"),"new");
 Storage532.Prepare(a431,out _,out _);
 Assert(Core.Read(Path.Combine(panel532,"Operaciones.ini"))=="new"&&Core.Read(Path.Combine(a431.Root,"Panel41","Operaciones.ini"))=="secret","no sobrescribir datos ni origen");
 Assert(Storage532.Id(a431)!=Storage532.Id(b431),"aislar servidores");
 Assert(Storage532.Id(a431.With("Nuevo nombre",a431.Home))==Storage532.Id(a431),"conservar datos al renombrar");
 Core.Write(Path.Combine(backups532,"una.zip"),"a");
 Core.Write(Path.Combine(a431.Root,"Copias","dos.zip"),"b");
 Assert(Storage532.Files(a431,backups532).Count()==2,"mostrar ambas ubicaciones de copias");
 var moved532=new Server43(c431.Name,Path.Combine(temp431,"traslado"));var id532=Storage532.Id(c431);
 try{Storage532.Move(c431,moved532,()=>{throw new IOException();});}catch(IOException){}
 Assert(Storage532.Id(c431)==id532,"deshacer cambio de ruta fallido");
 Storage532.Move(c431,moved532,()=>{});
 Assert(Storage532.Id(moved532)==id532,"conservar datos tras traslado");
 var main=a431;var ra=new Server43("Ragnarok",main.Home,false,Guid.NewGuid().ToString("N"));
 Directory.CreateDirectory(main.Slot("base"));Core.Write(main.State,"base");
 Core.Write(Path.Combine(ra.Park(ra.Key),"SavedArks","Ragnarok.ark"),"Ragnarok");
 Core.Write(Path.Combine(ra.Park(ra.Key),"Manager2.ini"),Manager.Metadata42("Ragnarok_WP",4,"111","111",true));
 Core.Write(Path.Combine(ra.Root,"Acceso.txt"),new string('b',32));Core.Write(Path.Combine(ra.Root,"Copias","demo.zip"),"zip");
 Core.Write(Path.Combine(ra.Root,"Manager2.ini"),"[Panel]\r\nAddress=play.example:9999");
 var cat44=Path.Combine(temp431,"catalogo.tsv");Server43.Store(cat44,new System.Collections.Generic.List<Server43>{main,ra});
 var orig=Server43.Read(cat44);Assert(orig.Count==2&&orig.All(x=>x.Legacy),"reconocer catálogo antiguo");
 bool denied=false;try{Server43.Duplicate(main,ra,"TheIsland_WP",false,false,null);}catch(IOException){denied=true;}Assert(denied,"rechazar nuevo perfil compartido");
 var dest50=new Server43(ra.Name,Path.Combine(temp431,"independiente"));Directory.CreateDirectory(dest50.Root);
 Server43.Separate(ra,dest50,null);
 Assert(!dest50.Legacy&&File.Exists(dest50.Exe)&&dest50.Exe!=main.Exe,"ejecutable independiente");
 Assert(Core.Read(Path.Combine(dest50.Saved,"SavedArks","Ragnarok.ark"))=="Ragnarok","migrar el mundo inactivo");
 Assert(!File.Exists(Path.Combine(dest50.Saved,"SavedArks","Isla.ark")),"excluir mundo activo de otro servidor");
 Assert(Core.Read(dest50.Access)==new string('b',32),"aislar lista privada");
 Assert(Net50.Address(dest50)=="play.example:9999","migrar dirección Playit");
 Assert(File.Exists(Path.Combine(dest50.Root,"Copias","demo.zip")),"conservar respaldos");
 Assert(Core.Read(Path.Combine(dest50.Game,mod431))=="local"&&File.Exists(Path.Combine(dest50.Saved,"Mods","example.pak")),"mods independientes");
 Assert(main.ActiveKey=="base"&&File.Exists(Path.Combine(ra.Saved,"SavedArks","Ragnarok.ark")),"no modificar origen");
 var dest51=new Server43(main.Name,Path.Combine(temp431,"segunda isla"));Directory.CreateDirectory(dest51.Root);Server43.Separate(main,dest51,null);
 Assert(Core.Read(Path.Combine(dest51.Saved,"SavedArks","Isla.ark"))=="original","migrar mundo activo");
 Assert(File.Exists(Path.Combine(dest51.Saved,"SavedArks","actor.arkprofile")),"conservar personajes al migrar");
 Assert(!Directory.Exists(dest51.Hub)&&!Directory.Exists(dest50.Hub),"sin estructura compartida");
 Core.Write(Path.Combine(dest51.Game,mod431),"cambio");
 Assert(Core.Read(Path.Combine(dest50.Game,mod431))=="local"&&Core.Read(Path.Combine(main.Game,mod431))=="local","actualizar mods sin propagar cambios");
 bool full=false;try{Server43.Separate(main,dest51,null);}catch(IOException){full=true;}Assert(full,"bloquear destino ocupado");
 Core.Write(main.Journal,"pendiente");bool pending=false;try{main.CheckGroup();}catch(IOException){pending=true;}Assert(pending,"bloquear migración interrumpida en 4.4");
 }finally{if(Directory.Exists(temp431))Directory.Delete(temp431,true);}
 var temp43=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());
 try{
 var p1=new Server43("Principal",Path.Combine(temp43,"Mundo 1"));var p2=new Server43("Desierto",Path.Combine(temp43,"Mundo 2"));
 var catalog=Path.Combine(temp43,"catalog","Servers.tsv");Directory.CreateDirectory(p2.Root);
 Core.Write(p1.Exe,"mock");Core.Write(Path.Combine(p1.Saved,"partida.ark"),"world");
 Assert(Server43.Existing("Isla",p1.Game).Root==p1.Root,"detectar subcarpeta ASA");
 Assert(Server43.Existing("Isla",p1.Root).Game==p1.Game,"detectar carpeta principal");
 Assert(Server43.Existing("Isla",Path.Combine(p1.Game,"ShooterGame")).Root==p1.Root,"detectar ShooterGame");
 var direct=new Server43("Otro",Path.Combine(temp43,"Servidor propio"),true);Core.Write(direct.Exe,"mock");
 Assert(Server43.Existing("Otro",direct.Root).Direct,"instalación directa");
 Server43.Store(catalog,new System.Collections.Generic.List<Server43>{p1,p2,direct});
 var loaded=Server43.Read(catalog);Assert(loaded.Count==3&&loaded[1].Root==p2.Root&&loaded[2].Direct,"catálogo y espacios");
 bool reject=false;try{Server43.Unique(new Server43("Tercero",p1.Saved),loaded);}catch(IOException){reject=true;}
 Assert(reject,"rechazar perfiles anidados");reject=false;
 try{Server43.Unique(new Server43("Tercero",p1.Root),loaded);}catch(IOException){reject=true;}
 Assert(reject,"rechazar ruta duplicada");reject=false;
 try{Server43.Empty(p1.Root);}catch(IOException){reject=true;}Assert(reject,"rechazar carpeta ocupada");
 Server43.CopyTree(p1.Root,p2.Root,null);Assert(File.Exists(p1.Exe)&&File.Exists(p2.Exe),"copia a otra carpeta sin borrar origen");
 Core.Write(Path.Combine(p2.Saved,"partida.ark"),"different");
 Assert(Core.Read(Path.Combine(p1.Saved,"partida.ark"))=="world","independencia de mundos");
 Server43.Store(catalog,new System.Collections.Generic.List<Server43>{p1});
 Assert(File.Exists(p2.Exe)&&Server43.Read(catalog).Count==1,"desvincular sin borrar");
 }finally{if(Directory.Exists(temp43))Directory.Delete(temp43,true);}

 Assert(!Manager.SteamOnly42("[ASA]\nMap=TheIsland_WP"),"mantener compatibilidad con 4.2");
 var dataPC=Manager.Metadata42("TheIsland_WP",4,"935408,1143315","935408,-123,1143315",true);
 Assert(Manager.Battle643("[ASA]\nSlots=4")&&Manager.Battle643("[ASA]\nBattlEye=bad"),"BattlEye activo por defecto y ante valores inválidos");
 Assert(Launch644.Append("base","  ")=="base","Sin opciones adicionales");
 Assert(Launch644.Append("base","-Uno\r\n-Dos=1.5")=="base -Uno -Dos=1.5","Argumentos en varias líneas");
 foreach(var bad644 in new[]{"-PORT=123","-NoBattlEye","-clusterid=x","-mods=1","-Log","-test -TEST=2","-password=test","-x=1?Port=123","-a & echo","-rconport=2"}){
 bool denied=false;try{Launch644.Normalize(bad644);}catch(IOException){denied=true;}Assert(denied,"Rechazar argumentos "+bad644);}
 var off643=Manager.Metadata42("TheIsland_WP",4,"12","12",true,false);
 Assert(!Manager.Battle643(off643)&&Manager.Battle643(dataPC),"BattlEye independiente entre mapas");
 var cmd643=Manager.StartArgs42("TheIsland_WP","Prueba","4","12"," -exclusivejoin",true,Manager.Battle643(off643));
 Assert(cmd643.Split(" -NoBattlEye").Length==2&&cmd643.Contains(" -ServerPlatform=PC -exclusivejoin -mods=12"),"BattlEye desactivado conserva mods y plataforma");
 Assert(!Manager.StartArgs42("TheIsland_WP","Prueba","4","","",false,true).Contains("-NoBattlEye"),"Reactivar BattlEye retira parámetro");
 Assert(Manager.SteamOnly42(dataPC),"guardar Solo PC");
 Assert(Core.Get(dataPC,"ASA","Order41")=="935408,-123,1143315","orden y pausas intactos");
 string launchPC=Manager.StartArgs42("TheIsland_WP","Prueba", "4",Core.Get(dataPC,"ASA","Mods")," -exclusivejoin",Manager.SteamOnly42(dataPC));
 Assert(launchPC=="\"TheIsland_WP?listen?SessionName=Prueba\" -Port=7777 -WinLiveMaxPlayers=4 -log -ServerPlatform=PC -exclusivejoin -mods=935408,1143315","inicio Steam con pistola, lista privada y puerto");
 Assert(!Manager.StartArgs42("TheIsland_WP","Prueba","4","1143315","",false).Contains("ServerPlatform"),"reversión sin forzar plataforma");
 Assert(Manager.StartArgs42("TheIsland_WP","Prueba","4","","",true).EndsWith(" -ServerPlatform=PC"),"Steam sin mods");
 Assert(Manager.Missing42("Mods not installed: 1143315\r\n")=="1143315","mod sin instalar");
 Assert(Manager.Missing42("Mod valid: Example (12345)")=="","sin falsos positivos");

 var playPrefs=Manager.AddressPrefsD("[Panel]\r\nAuto=True\r\nMinutes=45","test.example:13137");
 Assert(Core.Get(playPrefs,"Panel","Address")=="test.example:13137","guardar Playit desde Discord");
 Assert(Core.Get(playPrefs,"Panel","Auto")=="True"&&Core.Get(playPrefs,"Panel","Minutes")=="45","respetar horario previo");
 bool badPort=false;try{Manager.AddressPrefsD("","test.example:77777");}catch{badPort=true;}Assert(badPort,"validar puerto público");

 var roster=new[]{"Lucas","André"};
 Assert(Manager.RosterD(true,true,roster).IndexOf("André")<Manager.RosterD(true,true,roster).IndexOf("Lucas"),"orden de conexión alfabético");
 Assert(Manager.RosterD(false,true,roster)=="","lista privada por defecto");
 Assert(Manager.RosterD(true,false,roster)=="","sin datos obsoletos");
 Assert(Manager.RosterD(true,true,new string[0]).Contains("Nadie conectado"),"lista vacía verificada");
 Assert(Manager.RosterD(true,true,Enumerable.Repeat("Ana",100)).Contains("68 más"),"límite lista");

 Assert(Manager.AcceptedD(204,false,""),"prueba sin cuerpo");
 Assert(Manager.AcceptedD(200,false,""),"aviso sin ID");
 Assert(!Manager.AcceptedD(204,true,""),"sin duplicar estado sin ID");
 Assert(!Manager.AcceptedD(403,false,""),"denegado");
 Assert(Manager.HttpD(404,10015).Contains("eliminado"),"webhook inválido");
 Assert(Manager.ReasonD(WebExceptionStatus.SecureChannelFailure).Contains("TLS"),"diagnóstico TLS");
 Assert(Manager.ReasonD(WebExceptionStatus.NameResolutionFailure).Contains("DNS"),"diagnóstico DNS");

 string testIdD="123456789012345678",testUrlD="https://discord.com/api/webhooks/"+testIdD+"/"+new string('x',60);
 var folder533=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));
 try{
 var file533=Path.Combine(folder533,"Operaciones.ini");
 Core.Write(file533,"[Ops]\r\nKeep=22\r\n[Discord]\r\nRole=old");
 Func<string,bool,string> mock533=(v,protect)=>protect?Convert.ToBase64String(Encoding.UTF8.GetBytes(v)):Encoding.UTF8.GetString(Convert.FromBase64String(v));
 Assert(Manager.Hook533(" "+testUrlD+"/ ")==testUrlD,"normalizar webhook");
 Assert(Manager.Role533("<@&"+testIdD+">")==testIdD,"normalizar mención de rol");
 bool invalid533=false;try{Manager.Role533("abcd");}catch{invalid533=true;}Assert(invalid533,"rechazar rol inválido");
 Manager.Save533(file533,testUrlD,"secret",testIdD,"0000011000",true,false,true,true,mock533);
 var disk533=File.ReadAllText(file533);
 Assert(mock533(Core.Get(disk533,"Ops","Hook"),false)==testUrlD,"reabrir webhook simulado");
 Assert(Core.Get(disk533,"Discord","Role")==testIdD&&Core.Get(disk533,"Discord","Events")=="0000011000","guardar rol sin aviso Listo");
 Assert(Core.Get(disk533,"Discord","Roster")=="True"&&Core.Get(disk533,"Discord","Board")=="True","guardar opciones");
 Assert(Core.Get(disk533,"Ops","Keep")=="22","conservar otros ajustes");
 bool bad533=false;try{Manager.Save533(file533,testUrlD,"","","0010000000",false,false,false,false,(v,k)=>"bad");}catch(IOException){bad533=true;}
 Assert(bad533&&File.ReadAllText(file533)==disk533,"rechazar fallo de lectura antes de reemplazar");
 Manager.Save533(file533,testUrlD,"",testIdD,"0010000000",false,false,false,false,mock533);
 Assert(Core.Get(Core.Read(file533),"Discord","Events")=="0010000000"&&Core.Get(Core.Read(file533),"Discord","Board")=="False","actualizar avisos y desactivar estado");
 }finally{if(Directory.Exists(folder533))Directory.Delete(folder533,true);}
 Assert(Manager.EndpointD(testUrlD,"").EndsWith("?wait=true"),"Discord espera confirmación de mensaje");
 Assert(Manager.EndpointD(testUrlD,testIdD).EndsWith("/messages/"+testIdD),"Discord identifica mensaje");
 Assert(Manager.LostD(404,10008,testIdD)&&!Manager.LostD(404,10015,testIdD)&&!Manager.LostD(403,10008,testIdD),"reponer solo mensaje eliminado");
 var fakeD=Manager.DecodeD(new MemoryStream(Encoding.UTF8.GetBytes("{\"id\":\"123456789012345678\",\"author\":{\"id\":\"22\"}}")));
 Assert(fakeD.id==testIdD,"leer el ID principal");
 Assert(Manager.EmbedD(2,"ready",testIdD,false).Contains("<@&"+testIdD+">"),"rol en aviso de inicio");
 Assert(!Manager.EmbedD(2,"ready",testIdD,true).Contains("<@&"),"sin mención en el estado");
 Assert(!Manager.EmbedD(5,"@everyone",testIdD,false).Contains("<@&")&&Manager.EmbedD(5,"@everyone",testIdD,false).Contains("\"parse\":[]"),"bloqueo de menciones en eventos");
 Assert(Manager.PlayerD("0. André, "+new string('a',32))=="André","nombre sin identificador EOS");
 Assert(!Manager.PlayerD("1. @everyone, "+new string('b',32)).Contains("@"),"nombre sin etiquetas");
 var island642=new Map642("The Island","Principal","Listo para jugar",true,true,2,4,"Ana, Luis",Manager.Link641("play.example:12345",true,true,true),true);
 var other642=island642 with{Map="Scorched Earth",Name="Scorched",Players=1,Names="Sol",Link=Manager.Link641("play.example:54321",true,true,true)};
 string Description642(params Map642[] entries){using var doc=System.Text.Json.JsonDocument.Parse(Map642.Body(entries,"Ascensiones"));return doc.RootElement.GetProperty("embeds")[0].GetProperty("description").GetString();}
 var both642=Description642(island642,other642);
 Assert(both642.Contains("2/2 servidores activos")&&both642.Contains("3/8 jugadores")&&both642.Contains("Ascensiones"),"Totales globales");
 Assert(both642.Contains("```\nopen play.example:12345\n```")&&both642.Contains("```\nopen play.example:54321\n```"),"Bloques independientes por mapa");
 Assert(!Description642(other642 with{Live=false,Ready=false,Players=0}).Contains("open "),"Detenido sin comando");
 Assert(!Description642(other642 with{Ready=false,Players=null}).Contains("open "),"Iniciando sin comando");
 Assert(!Description642(other642 with{Names=""}).Contains("Conectados"),"Nombres ocultos");
 var long642=Description642(Enumerable.Repeat(island642,100).ToArray());
 Assert(long642.Length<=4096&&long642.Split("```").Length%2==1,"Resumen extenso conserva bloques completos");
 foreach(bool global in new[]{true,false})foreach(bool local in new[]{true,false})foreach(bool ready in new[]{true,false})
 Assert(Manager.Link641("play.example:12345",global,local,ready).Contains("open play.example:12345")== (global&&local&&ready),"Playit global y permisos");
 foreach(var host in new[]{"127.0.0.1:7777","192.168.0.4:7777","10.0.0.1:7777","test.local:123","invalid","a.example:65536"})
 Assert(Manager.Link641(host,true,true,true)=="","Rechazar conexión privada o inválida");
 Assert(Manager.Link641("203.0.113.7:1234",true,true,true).Contains(":1234")&&Manager.Link641("203.0.113.7:4321",true,true,true).Contains(":4321"),"Puertos distintos por mapa");
 Assert(Manager.JoinTextD("play.example:12345",false)=="","conexión privada por defecto");
 Assert(Manager.JoinTextD("play.example:12345",true).Contains("open play.example:12345"),"comando autorizado");
 Assert(Manager.JoinTextD("example:123\nclave",true)=="","rechazar campo adicional");
 var dtD=DateTime.UtcNow.AddMinutes(-3);
 var logD="["+dtD.ToString("yyyy.MM.dd-HH.mm.ss",System.Globalization.CultureInfo.InvariantCulture)+":001]Server has completed startup and is now advertising for join.";
 Assert(Manager.ReadyD(logD,dtD.AddMinutes(-1)),"inicio confirmado por ASA");
 var probe545=Path.GetTempFileName();try{File.WriteAllText(probe545,logD+"\n"+new string('x',70000));Assert(Manager.Confirm545(probe545,dtD.AddMinutes(-1),true),"Registro largo al reabrir");Assert(!Manager.Confirm545(probe545,dtD.AddMinutes(1),true),"Reinicio descarta confirmación previa");}finally{File.Delete(probe545);}
 Assert(!Manager.ReadyD(logD,dtD.AddMinutes(1)),"descartar arranque anterior");
 Assert(!Manager.ReadyD("Server is starting",dtD),"no confundir carga con listo");

 var sample42=new DateTime(2026,12,15,23,55,0);
 Assert(Manager.Due42(sample42,"00:05")==sample42.AddMinutes(10),"reinicio cruza medianoche");
 Assert(Manager.Due42(sample42,"23:55")==sample42.AddDays(1),"no repetir horario");
 Assert(Manager.Due42(sample42,"25:10")==DateTime.MaxValue,"hora inválida");
 var run42=sample42;int notice42=10;
 Assert(Manager.ConsumeDue42(sample42.AddSeconds(1),"23:55",ref run42,ref notice42)&&notice42==0&&run42==sample42.AddDays(1),"consumir aviso antes de avanzar al día siguiente");
 Assert(!Manager.ConsumeDue42(run42,"23:55",ref run42,ref notice42),"sin aviso no se reinicia");
 notice42=-10;Assert(!Manager.ConsumeDue42(run42,"23:55",ref run42,ref notice42),"error en aviso cancela el reinicio");
 notice42=10;Assert(!Manager.ConsumeDue42(run42.AddHours(1),"23:55",ref run42,ref notice42),"no ejecutar tras suspensión larga");
 Assert(Manager.Empty42("No Players Connected\r\n"),"servidor vacío");
 foreach(string t in new[]{"","Error","0. Pablo, abc","No Players Connected\n0. Pablo","Timeout"})Assert(!Manager.Empty42(t),"bloquear reinicio ante respuesta no segura");
 var line42="["+Ini.G+"]\r\nBabyMatureSpeedMultiplier=500";
 Assert(Manager.Dedupe42(line42+"\r\nBabyMatureSpeedMultiplier=500")==line42,"quitar duplicado idéntico");
 Assert(Manager.Dedupe42(line42+"\r\nBabyMatureSpeedMultiplier=50").Contains("=500"),"conservar conflicto");
 Assert(Manager.Public42("\"branches\" { \"public\" { \"buildid\" \"55555\" } }")=="55555","compilación pública");
 Assert(Manager.Public42("\"branches\" { \"beta\" { \"buildid\" \"123\" } }")=="","ignorar beta");
 var mod42=new CfMod{latestFiles=new[]{new File42{id=55,fileName="Test-WindowsServer.zip",dependencies=new[]{new Rel42{modId=99,relationType=3}}}}};
 Assert(Manager.FileReport42(mod42,"55",new[]{"99"}).Contains("Coincide"),"versión coincide");
 Assert(Manager.FileReport42(mod42,"54",new string[0]).Contains("99 falta"),"dependencia ausente");
 Assert(Manager.FileReport42(mod42,"",new string[0]).Contains("Sin versión"),"archivo local desconocido");
 Assert(Ini.Read(Editor.ModSetting42("","ModExample","Range","2"),"ModExample","Range")=="2","crear sección de mod");
 bool block42=false;try{Editor.ModSetting42("","ModExample","Range","2\nOtro=3");}catch{block42=true;}Assert(block42,"rechazar segunda línea");

 Assert(Manager.Payload411(new[]{"123","456","123"})=="{\"modIds\":[123,456]}","lote sin duplicados");
 bool rejected=false;try{Manager.Payload411(new[]{"123,456"});}catch{rejected=true;}Assert(rejected,"rechazar ID inválido");
 var found=Manager.Filter411(new[]{"123","456","987"},new[]{new CfMod{id=123,name="Test\r\nMod",gameId=83374},new CfMod{id=456,name="Otra categoría",gameId=2},new CfMod{id=222,name="Inesperado",gameId=83374}});
 Assert(found.Count==1&&found["123"]=="Test Mod","ignorar resultados imprevistos, limpiar nombres y filtrar el juego");
 var temp=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));Directory.CreateDirectory(temp);
 try{foreach(string folder41 in new[]{"123_555/ModA","234-567","345","456","567"}){var here=Path.Combine(temp,folder41);Directory.CreateDirectory(here);File.WriteAllText(Path.Combine(here,"Test.uplugin"),folder41=="567"?"bad":"{\"FriendlyName\":\"Mod con ñ\"}");}
 var plugins=Manager.Local411(new[]{temp},new[]{"123","234","345","567"});Assert(plugins.Count==3&&plugins["123"]=="Mod con ñ"&&!plugins.ContainsKey("456"),"lectura local de nombres, Unicode y prueba con metadatos dañados");
 }finally{Directory.Delete(temp,true);}

 Assert(Manager.IsId41("935408")&&!Manager.IsId41("-2")&&!Manager.IsId41("1 2"),"mod ID");
 Assert(Manager.IsEos(new string('a',32))&&!Manager.IsEos("hola"),"ID de administración");
 Assert(Manager.Sanitize("password=privateME\nAuthorization: privateME\nServerAdminPassword=privateME\n0.0.0.0").IndexOf("privateME")<0,"ocultación de claves");
 Assert(Manager.Creature41("Rex/Rex",150,true)=="cheat GMSummon \"Rex_Character_BP_C\" 150","GMSummon");
 Assert(Manager.Creature41("Beaver/Beaver",50,false).Contains("Dinos/Beaver/Beaver_Character_BP.Beaver_Character_BP"),"ruta de Castoroides");
 for(int b=0;b<3;b++)for(int t=0;t<3;t++)Assert(Manager.Parts41(b,t).Count()==new[]{3,3,4}[b]+(t==0?0:new[]{4,5,6}[b]),"Tributos "+b+" / "+t);
 Assert(Manager.Parts41(2,2).Any(x=>x.EndsWith("Rex|15")),"Dragon Alpha");
 for(int tab=0;tab<4;tab++){var rows41=Manager.Rows41(tab);Assert(rows41.Length==rows41.Select(p=>p[1]).Distinct().Count(),"Catálogo "+tab+" / "+rows41.Length+" registros");}
 var bytes=Encoding.UTF8.GetBytes(@"{""data"":[{""id"":935408,""gameId"":83374,""name"":""Der Dino Finder"",""authors"":[{""name"":""autor""}]},{""id"":4,""gameId"":2}]}");
 var ret=Manager.Decode41(bytes);
 Assert(ret.Length==1&&ret[0].authors[0].name=="autor","Respuesta CurseForge simulada y filtro ASA");
 var now=new DateTime(2026,12,14,16,45,29);
 var record="[2026.12.14-16.45.10:256][356]ServerPerf: fps=22.1 gtMs=20.6";
 Assert(Manager.ReadFps(record,now.AddMinutes(-1),now)=="22.1","FPS de ASA");
 Assert(Manager.ReadFps(record,now,now)=="—","ignorar sesión anterior");
 Assert(Manager.ReadFps(record,now.AddMinutes(-1),now.AddMinutes(3))=="—","caducidad de FPS");
 Assert(Manager.ReadFps("sin dato",now,now)=="—","sin FPS inventados");
 var review=Manager.Inspect("[ServerSettings]\nServerAdminPassword=private1\nServerPassword=private2\nprivate3=2\nprivate3=4","["+Ini.G+"]\nBabyImprintAmountMultiplier=100000","","","Error: mod failed private4");
 Assert(!review.Contains("private")&&review.Contains("4")&&review.Contains("Cambio en BabyImprintAmountMultiplier")&&review.Contains("Revisar BabyImprintAmountMultiplier"),"diagnóstico sin secretos y con detección de cambios");
 Assert(Editor.Recommended(500,.002,14639)==31,"impronta x500 catálogo");
 Assert(Editor.Recommended(500,.002,5555)==12,"impronta x500 Rex");

 var root=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());var dir=root+"/Saved";var cfg=dir+"/Config/WindowsServer/GameUserSettings.ini";
 var ini=Core.Set("[ServerSettings]\nServerPassword=old\nFoo=3\n   [A]\nK=4","ServerSettings","ServerPassword","");
 Assert(Core.Get(ini,"ServerSettings","Foo")=="3"&&Core.Get(ini,"A","K")=="4"&&!ini.Contains("old"),"preserve");
 Core.Write(cfg,ini);Core.Write(dir+"/SavedArks/TheIsland.ark","world");Core.Backup(dir,root+"/ok.zip");Core.Write(cfg,"modified");
 Assert(Manager.Map42(root+"/ok.zip")=="TheIsland","mapa del ZIP");
 Assert(Manager.Verify42(root+"/ok.zip").Contains("SHA-256 correcto"),"huella correcta");
 File.Copy(root+"/ok.zip",root+"/altered.zip");File.Copy(root+"/ok.zip.sha256",root+"/altered.zip.sha256");File.AppendAllText(root+"/altered.zip","extra");
 bool altered=false;try{Manager.Verify42(root+"/altered.zip");}catch{altered=true;}Assert(altered,"detectar ZIP alterado");
 var old=Core.Restore(dir,root+"/ok.zip");Assert(Core.Read(cfg)==ini&&Core.Read(old+"/Config/WindowsServer/GameUserSettings.ini")=="modified"&&Core.Read(dir+"/SavedArks/TheIsland.ark")=="world","restore and rollback");
 using(var stream=File.Create(root+"/bad.zip"))using(var z=new ZipArchive(stream,ZipArchiveMode.Create)){z.CreateEntry("../outside");}
 try{Core.Restore(dir,root+"/bad.zip");throw new Exception("bad zip accepted");}catch(IOException){}
 Assert(Core.Read(cfg)==ini&&!File.Exists(root+"/outside"),"invalid zip rejected");
 foreach(var level in new[]{30,60,90,120,150,180,210,240,270,300,450,600,275}){
 string fixedValue=Ini.FixedFor(level);
 Assert(Math.Round(Ini.Estimate("TheIsland_WP",1,Ini.Number(fixedValue)))==level,"level "+level);}
 Assert(Ini.Large("1.2")&&Ini.Large("1,2")&&Ini.Large("2")&&!Ini.Large("1"),"warning");
 Assert(double.IsNaN(Ini.Estimate("TheIsland_WP",2,0))&&Ini.Estimate("TheIsland_WP",1,0)==120&&Ini.Estimate("TheIsland_WP",2,10)==300,"map and manual");
 Assert(Ini.Read(Ini.Change("",Ini.S,"DifficultyOffset","1.2"),Ini.S,"DifficultyOffset")=="1.2","manual offset");
 var text=Ini.NL("[ServerSettings]\n; línea de prueba\nXPMultiplier=1  ; nota\n[MiMod]\nTexto=prueba\nLoot=A\nLoot=B\n");
 var after=Ini.Change(text,Ini.S,"XPMultiplier","3");
 Assert(after==text.Replace("=1  ;","=3  ;"),"preserva comentarios y claves repetidas de mods");
 var repeat=Ini.Change("",Ini.G,"NPCReplacements","(A)",true);
 repeat=Ini.Change(repeat,Ini.G,"NPCReplacements","(B)",true);
 Assert(Ini.Check(repeat)==""&&Ini.Find(Ini.Rows(repeat),Ini.G,"NPCReplacements").Count==2,"listas válidas");
 Assert(Ini.Check("[A]\nx=2\nx=3").Contains("duplicado"),"duplicado simple");
 Assert(Ini.Curve("1,3,7").Contains("[2]=7"),"progresión");
 bool caught=false;try{Ini.Curve("1,3,2");}catch{caught=true;}Assert(caught,"rechazo de curva descendente");
 Assert(Ini.Calculate(48,20,0.05,1).Contains("teóricos: 6"),"impronta");
 Assert(!Ini.Diff("","ServerAdminPassword=hidden").Contains("hidden"),"comparación sin credencial");
 var f1=root+"/GameUserSettings.ini";var f2=root+"/Game.ini";string[] paths={f1,f2};
 Core.Write(f1,text);Core.Write(f2,repeat);Ini.Save(paths,new[]{text,repeat},new[]{after,repeat},root+"/hist",()=>{});
 Assert(File.ReadAllText(f1)==after&&File.ReadAllText(Directory.GetDirectories(root+"/hist")[0]+"/GameUserSettings.ini")==text,"versionado");
 caught=false;try{Ini.Save(paths,new[]{text,repeat},new[]{"other",repeat},root+"/hist",()=>{});}catch(IOException){caught=true;}Assert(caught&&File.ReadAllText(f1)==after,"conflicto externo");
 int count=0;caught=false;try{Ini.Save(paths,new[]{after,repeat},new[]{"new","new2"},root+"/hist",()=>{if(++count==3)throw new IOException();});}catch(IOException){caught=true;}
 Assert(caught&&File.ReadAllText(f1)==after&&File.ReadAllText(f2)==repeat,"reversión parcial");
 Directory.Delete(root,true);Mock(true);Mock(false);}
}
