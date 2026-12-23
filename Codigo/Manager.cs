using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.RegularExpressions;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.ServiceProcess;
using System.Threading.Tasks;
using Model52;
using System.Drawing;

partial class Manager:Form{
 readonly Server43 profile;
 string root{get{return profile.Root;}}
 string game{get{return profile.Game;}}
 string steam{get{return Path.Combine(profile.Home,"SteamCMD");}}
 string exe{get{return profile.Exe;}}
 string saved{get{return profile.Saved;}}
 string cfg{get{return Path.Combine(saved,"Config","WindowsServer","GameUserSettings.ini");}}
 string gi{get{return Path.Combine(saved,"Config","WindowsServer","Game.ini");}}
 string meta{get{return Path.Combine(saved,"Manager2.ini");}}
 string admin{get{return Path.Combine(saved,"AllowedCheaterAccountIDs.txt");}}
 string prefs{get{return Path.Combine(root,"Manager2.ini");}}

 const string ss="ServerSettings",gm="/script/shootergame.shootergamemode";
 Color bg=Color.FromArgb(32,33,37),panel=Color.FromArgb(43,44,50),box=Color.FromArgb(54,56,64),accent=Color.FromArgb(50,189,249),dim=Color.FromArgb(181,187,201);
 Panel content,current,nav;List<Panel> pages=new List<Panel>();List<Button> menu=new List<Button>();
 Label status,foot,cpu,ram,online,uptime,tunnel,world,rcState,schedule;
 RichTextBox console;TextBox name,pass,max,map,mod,addr,path,interval,command,identity,admins,events;
 CheckBox battle643,pcOnly,pve,auto,withPlay,rc;
 ListBox mods,people,copies;
 Dictionary<string,TextBox> rates=new Dictionary<string,TextBox>();
 string[] keys={"XPMultiplier","HarvestAmountMultiplier","TamingSpeedMultiplier","DifficultyOffset","OverrideOfficialDifficulty","AutoSavePeriodMinutes","EggHatchSpeedMultiplier","BabyMatureSpeedMultiplier","MatingIntervalMultiplier","BabyCuddleIntervalMultiplier"};
 string[] titles={"Experiencia","Cantidad recolectada","Domesticación","Factor de dificultad (habitual 0–1)","Dificultad fija (0 o vacío = mapa)","Autoguardado (min)","Incubación","Crecimiento de crías","Intervalo de apareamiento","Intervalo de impronta"};
 string[] defaults={"1","1","1","1","","15","1","1","1","1"};
 bool busy,polling;int pid,cycles,minutes;DateTime last,next;double used;string playPath;bool enablePlay;
 static void Require(bool ok,string msg){if(!ok)throw new Exception(msg);}
 static bool Ask(string s){return MessageBox.Show(s,"ARK Manager 6.4.5",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes;}
 void Note(string s){if(!s.StartsWith("Ajustes leídos"))Shell52.Notify55(profile.Name+" · "+s);foot.Text=s;events.Text=DateTime.Now.ToString("HH:mm:ss")+"   "+s+Environment.NewLine+events.Text.Substring(0,Math.Min(events.Text.Length,4200));}
 void Fail(Exception e){Note(e.Message);MessageBox.Show(e.Message,"ARK Manager",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
 T Put<T>(T c,int x,int y,int w,int h,Control parent=null)where T:Control{
 c.SetBounds(x,y,w,h);(parent??current).Controls.Add(c);return c;}
 Label L(string s,int x,int y,int w,int size=10,int h=32,Control parent=null){
 return Put(new Label{Text=s,ForeColor=size>12?Color.White:dim,Font=new Font("Segoe UI",size),AutoEllipsis=true},x,y,w,h,parent);}
 TextBox T(int x,int y,int w,int height=32){
 var t=new TextBox{BorderStyle=BorderStyle.FixedSingle,BackColor=box,ForeColor=Color.White,Multiline=height>32,Font=new Font("Segoe UI",11),ScrollBars=height>32?ScrollBars.Vertical:ScrollBars.None};
 return Put(t,x,y,w,height);}
 TextBox Field(string text,int x,int y,int width){L(text,x,y,width,10,25);return T(x,y+28,width);}
 TextBox Log(int x,int y,int w,int h){var t=T(x,y,w,h);t.ReadOnly=true;t.Font=new Font("Consolas",10);t.BackColor=bg;return t;}
 CheckBox Check(string title,int x,int y,int w){return Put(new CheckBox{Text=title,ForeColor=dim},x,y,w,30);}
 ListBox List(int x,int y,int w,int h){return Put(new ListBox{BackColor=box,BorderStyle=BorderStyle.None,ForeColor=Color.White,HorizontalScrollbar=true,IntegralHeight=false,ItemHeight=24},x,y,w,h);}
 Button B(string title,int x,int y,int w,Action action,bool primary=false,Control parent=null){
 var b=new Button{Text=title,FlatStyle=FlatStyle.Flat,BackColor=primary?accent:box,ForeColor=primary?bg:Color.White,Cursor=Cursors.Hand};b.FlatAppearance.BorderSize=0;
 b.Click+=(o,e)=>{try{action();}catch(Exception err){Fail(err);}};return Put(b,x,y,w,39,parent);}
 void Page(string title,string subtitle){
 int i=pages.Count;var p=new Panel{Dock=DockStyle.Fill,BackColor=panel,Visible=false};pages.Add(p);content.Controls.Add(p);current=p;
 menu.Add(B(title,12,86+i*41,155,()=>ShowPage(i),false,nav));
 L(title,24,15,710,20,43);if(subtitle!="")L(subtitle,26,63,700,10,47);}
 internal Action Refresh551;
 void ShowPage(int n){if(Visible&&Shell52.IsPrimary62(this))Session602.Remember(profile,n);content.Controls.Clear();content.Controls.Add(pages[n]);for(int i=0;i<pages.Count;i++){pages[i].Visible=i==n;menu[i].BackColor=i==n?Color.FromArgb(34,59,73):bg;menu[i].ForeColor=i==n?accent:dim;}if(n==3)Resolve411();if(n==9)Diagnose();if(n==6)RefreshCopies();if(n==8&&!editGoal)RefreshLevel();Refresh551?.Invoke();PageChanged553?.Invoke();}
 Label Metric(string title,int x){
 L(title,x,124,162);var a=L("—",x,151,170,18,48);a.ForeColor=accent;return a;}
 ToolTip hints=new ToolTip{InitialDelay=300,AutoPopDelay=15000};
 void Ui(){
 Text="ARK Manager 6.4.5   /   "+profile.Name+"   /   "+root;BackColor=bg;ForeColor=Color.White;Font=new Font("Segoe UI",10);AutoScaleMode=AutoScaleMode.None;
 ClientSize=new Size(954,672);AutoScroll=true;AutoScrollMinSize=ClientSize;StartPosition=FormStartPosition.CenterScreen;
 nav=Put(new Panel(),0,0,180,630,this);L("ARK",23,14,150,22,44,nav).ForeColor=accent;L("SERVER    /    6.4.5",25,60,150,9,22,nav);
 status=L("",187,15,355,9,32,this);status.ForeColor=accent;content=Put(new Panel(),184,52,754,556,this);
 foot=L("",194,617,736,10,48,this);B("Editor INI",12,544,155,OpenEditor,true,nav);B("Herramientas",12,586,155,()=>OpenHub(0),false,nav);B("Servidores",546,7,121,SelectServer,false,this);B("Operaciones",675,7,140,Open42,true,this);B("Carpeta",825,7,110,()=>Server43.Explore(root),false,this);
 Page("Resumen","");
 current.Controls.Clear();Dashboard();
 Page("Servidor","Detén ASA antes de guardar. Iniciar y Reiniciar aplican los ajustes de servidor, mapas, mods y multiplicadores.");
 name=Field("Nombre de la partida",26,115,435);max=Field("Jugadores (1–100)",484,115,232);
 map=Field("Mapa de inicio",26,195,330);
 var maps=Put(new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList},378,223,338,32);
 maps.Items.AddRange(Server43.Maps);
 maps.Items.Insert(0,"Seleccionar otro mapa…");maps.SelectedIndex=0;maps.SelectedIndexChanged+=(o,e)=>{if(maps.SelectedIndex>0){map.Text=maps.Text;maps.SelectedIndex=0;}};
 pass=Field("Clave de entrada opcional (10–40 letras o números)",26,277,435);pass.UseSystemPasswordChar=true;
 var show=Check("Mostrar clave",484,301,200);show.CheckedChanged+=(o,e)=>pass.UseSystemPasswordChar=!show.Checked;
 pve=Check("Modo PvE",26,354,178);rc=Check("RCON automático al iniciar (TCP "+Port()+")",218,354,495);
 pcOnly=Check("Solo PC (Steam)",26,390,184);
 Tip(pcOnly,"Excluye consolas y Microsoft Store. Activa -ServerPlatform=PC al iniciar ASA. Desmarca para volver al comportamiento predeterminado.");
 battle643=Check("Activar BattlEye",218,390,208);
 battle643.Checked=true;
 Tip(battle643,"Protección antitrampas de ASA. Desactivar añade -NoBattlEye solo al inicio de este servidor.");
 B("Parámetros de lanzamiento",434,384,282,Edit644);
 L("RCON usa 127.0.0.1. Mantén el puerto TCP "+Port()+" fuera de Playit y bloqueado para conexiones externas. La clave de administrador se genera si falta.",26,430,695,10,59);
 B("Guardar ajustes",26,493,215,SaveSettings,true);B("Recargar desde disco",258,493,224,LoadSettings);
 Page("Multiplicadores","Usa punto o coma decimal. Valores mayores aceleran el progreso, salvo en intervalos, donde reducen la frecuencia.");
 for(int i=0;i<keys.Length;i++)rates[keys[i]]=Field(titles[i],26+(i%2)*354,116+72*(i/2),329);
 B("Guardar ajustes",26,493,210,SaveSettings,true);B("Calcular nivel",476,493,230,()=>ShowPage(8));B("Valores iniciales",255,493,209,()=>{for(int i=0;i<keys.Length;i++)rates[keys[i]].Text=defaults[i];});
 Page("Mods","Busca en CurseForge sin clave o añade un ID. Arrastra para reordenar. Solo los mods activos se cargan al iniciar ASA.");
 mod=Field("ID del proyecto",26,119,245);B("Añadir",282,137,113,AddMod,true);B("CurseForge",408,137,132,()=>Forge63());
 mods=List(26,199,470,216);B("Subir",516,200,200,()=>MoveMod(-1));B("Bajar",516,252,200,()=>MoveMod(1));B("Quitar de la lista",516,304,200,()=>{if(mods.SelectedIndex>=0)RemoveMod();});
 B("Actualizar nombres",551,137,166,()=>Resolve411(true));SetupMods();
 nameStatus=L("Los nombres se detectan al agregar un ID.",26,425,693,9,27);nameStatus.ForeColor=accent;L("Doble clic para editar el nombre. Haz una copia antes de retirar mods.",26,455,691,9,29);B("Guardar ajustes",26,493,210,SaveSettings,true);
 Page("Jugadores","La lista se actualiza por RCON. Selecciona un jugador para expulsarlo o copiar su ID EOS. Los permisos se aplican al próximo inicio.");
 people=List(26,115,690,113);people.SelectedIndexChanged+=(o,e)=>{if(people.SelectedItem!=null)identity.Text=Core.Id(people.SelectedItem.ToString());};
 B("Actualizar",26,239,161,()=>Job(Players));B("Expulsar",203,239,166,()=>Job(Kick));B("Copiar ID EOS",385,239,182,()=>Clipboard.SetText(identity.Text));
 identity=Field("ID EOS de 32 caracteres",26,293,412);B("Dar admin",454,316,123,()=>Permission(true));B("Revocar",588,316,128,()=>Permission(false));
 L("Administradores guardados  /  Acceso completo al servidor",26,383,680,10,26);admins=Log(26,413,690,110);
 B("Historial",581,239,135,()=>OpenHub(5));
 Page("Consola","");
 console=Put(new RichTextBox{Font=new Font("Consolas",10),BackColor=bg,ForeColor=dim,ReadOnly=true,DetectUrls=false,BorderStyle=BorderStyle.None},26,113,690,260);responses=Log(26,382,690,85);command=T(26,490,527);B("Enviar",569,484,147,()=>Job(Send),true);
 ConsoleSetup();
 Page("Copias","Se guardan mundos, configuración y permisos. La programación funciona con el panel abierto y ASA activo. Para copiar en vivo se necesita RCON.");
 auto=Check("Copia automática cada",26,119,200);interval=T(234,120,77);L("minutos (15–1440)",323,123,180);B("Aplicar horario",530,115,186,SavePrefs);
 schedule=L("",26,168,680);copies=List(26,206,690,196);B("Crear ahora",26,417,200,()=>Job(Backup),true);B("Restaurar",243,417,205,()=>Job(Restore));B("Abrir copias",466,417,250,()=>Server43.Explore(dir));
 L("Restaura con ASA detenido. Ajusta la retención y verifica los ZIP en Operaciones. La carpeta anterior se conserva junto a Saved.",26,478,695,10,65);
 Page("Local y Playit","Tu túnel UDP debe apuntar a 127.0.0.1:"+GamePort61+". El estado del proceso no confirma que el túnel acepte conexiones.");
 addr=Field("Dirección pública con puerto",26,115,458);B("Copiar para amigos",500,138,216,()=>Copy(true));
 withPlay=Check("Iniciar Playit al arrancar ARK",26,197,650);
 path=Field("Ejecutable opcional si no usas el servicio de Windows",26,245,458);B("Elegir archivo",500,267,216,Choose);
 tunnel=L("",26,328,684,12,54);B("Guardar conexión",26,399,207,SavePrefs,true);B("Iniciar Playit",250,399,205,()=>Job(Play));B("Panel de Playit",473,399,243,()=>Bridge.Link("https://playit.gg/account/tunnels"));
 B("Copiar este PC",26,463,207,()=>Copy(false)); B("Copiar LAN",250,463,205,()=>Note(Net50.CopyLan(this,GamePort61))); L("Playit sigue activo al detener ASA.",473,461,243,10,54);
 DifficultyPage();
 DiagnosticsPage();
 B("Crianza",12,498,155,()=>OpenEditorTab(4),false,nav);
 }
 TextBox factor,fixedRate,goal;
 Label levelRead,estimateMsg;
 bool syncLevel,otherDifficulty,editGoal;
 void DifficultyPage(){
 Page("Dificultad","Nivel máximo orientativo de nuevas criaturas salvajes comunes. Las cuevas, especies especiales y mods pueden usar otros límites.");
 goal=Field("Nivel deseado",26,116,152);
 var choices=Put(new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList},196,144,153,28);
 choices.Items.AddRange(new object[]{"Elegir nivel…","30","60","90","120","150","180","210","240","270","300","450","600"});choices.SelectedIndex=0;
 choices.SelectedIndexChanged+=(o,e)=>{if(choices.SelectedIndex>0){goal.Text=choices.SelectedItem.ToString();Target();choices.SelectedIndex=0;}};
 goal.TextChanged+=(o,e)=>{if(!syncLevel){editGoal=true;levelRead.Text="Objetivo pendiente de calcular";estimateMsg.Text="Pulsa Calcular y aplicar para actualizar los dos parámetros.";}};
 goal.KeyDown+=(o,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;try{Target();}catch(Exception ex){Fail(ex);}}};
 B("Calcular y aplicar",366,137,178,Target,true);
 B("Usar mapa",558,137,156,()=>SetLevel("1","0"));
 factor=Field("Factor   /   DifficultyOffset",26,193,323);fixedRate=Field("Fijo   /   OverrideOfficialDifficulty",366,193,348);
 levelRead=L("",26,264,691,15,38);levelRead.ForeColor=accent;
 estimateMsg=L("",26,304,691,10,80);
 B("Guardar ajustes",26,386,202,SaveSettings,true);
 B("Guardar y reiniciar",241,386,221,()=>{if(editGoal)Target();Job(()=>Ark()==null?StartArk():Stop(true));});
 B("Ver multiplicadores",475,386,239,()=>ShowPage(2));
 L("Tras iniciar ASA con los cambios, puedes renovar la fauna. Se hará una copia previa. Evita hacerlo durante una domesticación.",26,449,407,10,102);
 B("Regenerar fauna salvaje",449,470,265,()=>Job(Respawn));
 hints.SetToolTip(factor,"El intervalo habitual es de 0 a 1. Se admite escribir 1,2 o 2. Con dificultad fija el factor puede no tener efecto.");
 hints.SetToolTip(fixedRate,"Multiplica por 30 para estimar el nivel máximo común. El 0 usa la dificultad del mapa.");
 factor.TextChanged+=(o,e)=>ManualLevel();fixedRate.TextChanged+=(o,e)=>ManualLevel();
 rates[keys[3]].TextChanged+=(o,e)=>RefreshLevel();rates[keys[4]].TextChanged+=(o,e)=>RefreshLevel();map.TextChanged+=(o,e)=>RefreshLevel();
 }
 void Target(){int n;Require(int.TryParse(goal.Text.Trim(),out n)&&n>0,"Escribe un nivel entero positivo.");SetLevel("1",Ini.FixedFor(n));}
 void ManualLevel(){if(syncLevel)return;SetLevel(factor.Text,fixedRate.Text);}
 void SetLevel(string a,string b){
 syncLevel=true;try{rates[keys[3]].Text=a;rates[keys[4]].Text=b;}finally{syncLevel=false;}RefreshLevel();}
 void RefreshLevel(){
 if(syncLevel||factor==null)return;syncLevel=true;editGoal=false;
 try{
 factor.Text=rates[keys[3]].Text;fixedRate.Text=rates[keys[4]].Text;
 double a=Ini.Number(factor.Text,true),b=fixedRate.Text.Trim()==""?0:Ini.Number(fixedRate.Text,true);
 double est=Ini.Estimate(map.Text,a,b);
 goal.Text=double.IsNaN(est)?"":Math.Round(est,MidpointRounding.AwayFromZero).ToString(CultureInfo.InvariantCulture);
 levelRead.Text=double.IsNaN(est)?"Nivel sin estimación fiable":"Nivel máximo estimado    ≈ "+goal.Text+"     /     "+(b>0?"Dificultad fija":"Según el mapa");
 string tip=b>0?"Dificultad fija × 30. El valor fijo tiene prioridad sobre el factor.":"El valor fijo 0 o vacío usa el mapa. Para un nivel concreto escribe el objetivo y pulsa Calcular y aplicar.";
 if(b>0&&Math.Abs(b-Math.Round(b))>0.0000001)tip="Dificultad decimal. ASA puede redondear los niveles. Para mayor previsibilidad elige un múltiplo de 30.";
 if(a>1)tip="Factor experimental mayor que 1. ASA podría limitarlo o ignorarlo. "+(b>0?"El cálculo usa solo la dificultad fija.":"Prueba un objetivo con factor 1.");
 if(otherDifficulty)tip+=" MaxDifficulty está activo en Game.ini y puede alterar el resultado.";
 estimateMsg.Text=tip;estimateMsg.ForeColor=a>1||otherDifficulty?Color.Gold:dim;
 }catch{goal.Clear();levelRead.Text="Revisa los valores";estimateMsg.Text="Introduce números no negativos. Para usar el mapa deja la dificultad fija en 0.";}
 finally{syncLevel=false;}}
 async Task Respawn(){
 var process=Ark();Require(process!=null&&RconOn(),"Inicia ASA con RCON activado y espera la carga del mapa.");
 Require(!editGoal&&signature==Signature(),"Hay cambios pendientes. Guarda y reinicia antes de regenerar la fauna.");
 if(!Ask("Se eliminarán las criaturas salvajes de todo el mapa y reaparecerán poco a poco. Las domesticaciones en curso pueden perderse. Se intentará hacer una copia antes de ejecutar el comando. ¿Continuar?"))return;
 await BackupNow(false);
 Require(!process.HasExited,"El proceso de ASA cambió. No se envió el comando.");
 Note("Enviando la solicitud de regeneración por RCON…");
 string result;
 try{result=await Rpc("DestroyWildDinos");}catch(Exception ex){throw new Exception("Sin confirmación de ASA. Comprueba el mundo antes de repetir. "+ex.Message);}
 Require(!Regex.IsMatch(result,@"(?i)failed|unknown command|not authorized|denied"),"ASA respondió: "+Core.Safe(result));
 responses.Text="> DestroyWildDinos\r\n"+Core.Safe(result)+"\r\n"+responses.Text.Substring(0,Math.Min(3000,responses.Text.Length));
 Note("Orden enviada por RCON. La repoblación es gradual. Comprueba el mundo antes de repetir.");}
 TextBox responses;
 string Get(string k,string d=""){return Core.Get(Core.Read(cfg),ss,k,d);}
 string Meta(string key,string d=""){return Core.Get(Core.Read(meta),"ASA",key,d);}
 string Pref(string key,string d=""){return Core.Get(Core.Read(prefs),"Panel",key,d);}
 void LoadSettings(){
 name.Text=Core.Get(Core.Read(cfg),"SessionSettings","SessionName",Core.Read(root+@"\nombre.txt").Trim());if(name.Text=="")name.Text=Server43.Same(root,Server43.Original)?"Isla de amigos":profile.Name;
 pass.Text=Get("ServerPassword");map.Text=Meta("Map","TheIsland_WP");max.Text=Core.Get(Core.Read(cfg),"/Script/Engine.GameSession","MaxPlayers",Meta("Slots","4"));
 pve.Checked=Get("ServerPVE","true").Equals("true",StringComparison.OrdinalIgnoreCase);
 rc.Checked=true;rc.Enabled=false;
 var launchData=Core.Read(meta);pcOnly.Checked=SteamOnly42(launchData);battle643.Checked=Battle643(launchData);LoadModState();
 for(int i=0;i<keys.Length;i++)rates[keys[i]].Text=i<6?Get(keys[i],defaults[i]):Core.Get(Core.Read(gi),gm,keys[i],defaults[i]);
 otherDifficulty=Regex.IsMatch(Core.Read(gi),@"(?im)^\s*MaxDifficulty\s*=\s*(True|1)\b");RefreshLevel();admins.Text=Core.Read(admin);beforeA=Core.Read(cfg);beforeB=Core.Read(gi);Mark();Note("Ajustes leídos desde Saved. Los cambios se aplican al iniciar.");}
 void LoadPrefs(){
 string a=Core.Read(root+@"\direccion.txt").Trim();addr.Text=Pref("Address",a);
 enablePlay=withPlay.Checked=Pref("Play","True")=="True";playPath=path.Text=Pref("Path");
 interval.Text=Pref("Minutes","60");auto.Checked=Pref("Auto")=="True";Plan();}
 void Plan(){int m;minutes=auto.Checked&&int.TryParse(interval.Text,out m)&&m>=15&&m<=1440?m:0;next=DateTime.Now.AddMinutes(minutes);Schedule();}
 void Schedule(){schedule.Text=minutes==0?"Horario desactivado":("Próxima comprobación   /   "+next.ToString("dd/MM HH:mm")+"   •   cada "+minutes+" min");}
 string Address(){var v=addr.Text.Trim();var m=Regex.Match(v,@"^[a-zA-Z0-9.-]+:([0-9]{1,5})$");Require(m.Success&&int.Parse(m.Groups[1].Value)>0&&int.Parse(m.Groups[1].Value)<=65535,"Revisa la dirección pública y el puerto.");return v;}
 void SavePrefs(){
 int n;Require(int.TryParse(interval.Text,out n)&&n>=15&&n<=1440,"Intervalo de 15 a 1440 minutos.");
 string v=addr.Text.Trim()==""?"":Address();string f=path.Text.Trim();Require(f==""||File.Exists(f)&&f.EndsWith(".exe",StringComparison.OrdinalIgnoreCase),"Selecciona el agente de Playit.");
 Core.Write(prefs,"[Panel]\r\nAddress="+v+"\r\nPlay="+withPlay.Checked+"\r\nPath="+f+"\r\nAuto="+auto.Checked+"\r\nMinutes="+n);
 LoadPrefs();Note("Conexión y horario guardados.");}
 void Copy(bool remote){Clipboard.SetText("open "+(remote?Address():Net50.Endpoint("127.0.0.1",GamePort61)));Note("Comando copiado sin contraseña.");}
 void AddMod(){var id=mod.Text.Trim();Require(Regex.IsMatch(id,@"^[1-9][0-9]{0,11}$")&&!mods.Items.Contains(id),"Introduce un ID numérico que no esté en la lista.");disabled.Remove(id);mods.Items.Add(id);mod.Clear();Resolve411();}
 void MoveMod(int d){int i=mods.SelectedIndex;if(i<0||i+d<0||i+d>=mods.Items.Count)return;var a=mods.SelectedItem;mods.Items.RemoveAt(i);mods.Items.Insert(i+d,a);mods.SelectedIndex=i+d;}
 void Choose(){using(var f=new OpenFileDialog{Filter="Playit (*.exe)|*.exe"})if(f.ShowDialog()==DialogResult.OK)path.Text=f.FileName;}
 Process Ark(){
 Process chosen=null;
 foreach(var proc in Process.GetProcessesByName("ArkAscendedServer")){
 try{if(chosen==null&&String.Equals(proc.MainModule.FileName,exe,StringComparison.OrdinalIgnoreCase)){chosen=proc;continue;}}
 catch(InvalidOperationException){}catch(System.ComponentModel.Win32Exception){proc.Dispose();if(chosen!=null)chosen.Dispose();throw new Exception("No se pudo verificar la ruta de ASA. Usa los mismos permisos que el servidor.");}
 proc.Dispose();}
 return chosen;}
 static bool Active(string n){return AnyProcess43(n);}
 static bool AnyProcess43(string n){var all=Process.GetProcessesByName(n);foreach(var child in all)child.Dispose();return all.Length!=0;}
 void Idle(){using var current=Ark();Require(current==null&&!Active("steamcmd"),"Detén este servidor y espera a que SteamCMD termine.");}

 int GamePort61=>Cluster61.Udp(profile); bool Udp(){int port=GamePort61;return IPGlobalProperties.GetIPGlobalProperties().GetActiveUdpListeners().Any(x=>x.Port==port);}
 string signature;string[] baseline;string[] rateBase;
 string Signature(){return string.Join("\t",new[]{name.Text,pass.Text,max.Text,pve.Checked.ToString(),rc.Checked.ToString(),map.Text,ModOrder(),mod.Text,pcOnly.Checked.ToString(),battle643.Checked.ToString()}.Concat(keys.Select(x=>rates[x].Text)));}
 void Mark(){signature=Signature();baseline=new[]{name.Text,pass.Text,max.Text,pve.Checked.ToString(),rc.Checked.ToString()};rateBase=keys.Select(x=>rates[x].Text).ToArray();}
 void OpenEditor(){OpenEditorTab(0);}
 void OpenEditorTab(int tab,int setting57=-1){
 Require(!busy,"Espera a que termine la operación.");
 Require(!editGoal&&signature==Signature(),"Guarda los cambios del panel antes de abrir el editor o usa Servidor → Recargar desde disco.");
 using(var ed=new Editor(cfg,gi,root,async restart=>{
 Require(!busy,"Espera a que termine la operación.");busy=true;try{
 while(polling)await Task.Delay(100);
 if(restart&&Ark()!=null){await Stop(false);if(Ark()!=null)return false;}
 Idle();return true;}finally{busy=false;}},Idle)){
 ed.Shown+=(o,e)=>ReadBounds(ed,"Editor");ed.FormClosed+=(o,e)=>SaveBounds(ed,"Editor");if(setting57>=Search57.Setting)ed.Jump57(setting57,false);else ed.ShowTab(tab);ed.ShowDialog(this);if(ed.Written){LoadSettings();Note("Configuración guardada. Historial en "+Path.Combine(root,"HistorialINI"));if(ed.Restart)Job(StartArk);}}}
 internal static bool SteamOnly42(string data){return Ini.Eq(Core.Get(data,"ASA","SteamOnly","False"),"True");}
 internal static bool Battle643(string data)=>!Ini.Eq(Core.Get(data,"ASA","BattlEye","True"),"False");
 internal static string Metadata42(string m,int slots,string ids,string order,bool pc,bool battle=true){
 return "[ASA]\r\nMap="+m+"\r\nSlots="+slots+"\r\nMods="+ids+"\r\nOrder41="+order+"\r\nSteamOnly="+pc+"\r\nBattlEye="+battle+"\r\n";}
 void SaveSettings(){Idle();if(Apply())Note("Ajustes guardados. Inicia el servidor para aplicarlos.");}
 bool Apply(){
 if(editGoal)Target();
 Require(String.IsNullOrWhiteSpace(mod.Text),"Pulsa Añadir para incluir el ID pendiente o borra el campo.");string n=name.Text.Trim(),m=map.Text.Trim(),k=pass.Text;int slots;
 Require(Regex.IsMatch(n,@"^[\p{L}0-9 _.-]{1,64}$"),"Nombre de 1 a 64 caracteres con letras, números, espacios, puntos o guiones.");
 Require(Regex.IsMatch(m,@"^[a-zA-Z0-9_]{1,80}$"),"Revisa el identificador del mapa.");
 Require(int.TryParse(max.Text,out slots)&&slots>0&&slots<=100,"Revisa los jugadores máximos.");
 Require(k==Get("ServerPassword")||k==""||Regex.IsMatch(k,@"^[A-Za-z0-9]{10,40}$"),"Clave nueva de 10 a 40 letras o números, o deja vacío.");
 string ids=ActiveIds();Require(ids==""||Regex.IsMatch(ids,@"^[0-9]+(,[0-9]+)*$"),"Revisa los mods.");
 string a=Core.Read(cfg),b=Core.Read(gi);var old=new[]{a,b,Core.Read(meta)};
 for(int i=0;i<keys.Length;i++){
 if(rateBase[i]==rates[keys[i]].Text)continue;
 string v=rates[keys[i]].Text.Trim().Replace(',','.');decimal d;
 if(i==4&&(v==""||Regex.IsMatch(v,@"^0(\.0+)?$"))){if(Core.Get(a,ss,keys[i])!="")a=Ini.Change(a,ss,keys[i],"0");continue;}
 Require(decimal.TryParse(v,NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out d)&&(d>0||i==3&&d==0)&&d<=1000000,"Revisa "+titles[i]);
 if(i==3&&d>1&&!Ask(Ini.OffsetWarning))return false;
 if(i<6)a=Ini.Change(a,ss,keys[i],v);else b=Ini.Change(b,gm,keys[i],v);}
 if(k==""&&!Ask("Sin clave de entrada, cualquier persona con la dirección podría entrar. ¿Continuar?"))return false;
 if((m!=Meta("Map","TheIsland_WP")||ids!=Meta("Mods"))&&!Ask("Cambiar mapa o mods puede afectar tu partida. Se hará una copia previa. ¿Continuar?"))return false;
 if(rc.Checked&&Get("ServerAdminPassword")!=""&&Get("ServerAdminPassword")==k)throw new Exception("Usa una clave de entrada diferente a la de administración.");
 if((m!=Meta("Map","TheIsland_WP")||ids!=Meta("Mods"))&&File.Exists(cfg)){Note("Copia antes del cambio de mapa o mods…");Core.Backup(saved,ZipName("Cambio"));}
 bool fresh=!File.Exists(cfg);
 if(fresh||baseline[1]!=k)a=Ini.Change(a,ss,"ServerPassword",k);
 if(fresh||baseline[3]!=pve.Checked.ToString())a=Ini.Change(a,ss,"ServerPVE",pve.Checked.ToString());
 a=Rcon613.Configure(a,Port());
 if(fresh||baseline[0]!=n)a=Ini.Change(a,"SessionSettings","SessionName",n);
 if(fresh||baseline[2]!=max.Text)a=Ini.Change(a,"/Script/Engine.GameSession","MaxPlayers",slots.ToString());
 string newMeta=Metadata42(m,slots,ids,ModOrder(),pcOnly.Checked,battle643.Checked);
 Ini.Save(new[]{cfg,gi,meta},old,new[]{a,b,newMeta},root+@"\HistorialINI",Idle);beforeA=a;beforeB=b;Mark();return true;}
 void Permission(bool add){
 string id=identity.Text.Trim();Require(id.Length==32&&Core.Id(id)!="","Usa el ID EOS de 32 caracteres.");
 if(!Ask((add?"¿Dar permisos completos a ":"¿Revocar permisos de ")+id+" en el próximo inicio?"))return;
 var list=Core.Read(admin).Split('\n').Select(x=>x.Trim()).Where(x=>x!=""&&!x.Equals(id,StringComparison.OrdinalIgnoreCase)).ToList();
 if(add)list.Add(id);Core.Write(admin,string.Join("\r\n",list)+"\r\n");otherDifficulty=Regex.IsMatch(Core.Read(gi),@"(?im)^\s*MaxDifficulty\s*=\s*(True|1)\b");RefreshLevel();admins.Text=Core.Read(admin);Note("Permisos guardados. Reinicia ASA para aplicarlos.");}
 bool IsPlay(){return Active("playitd")||Active("playit")||Active("playit-gg")||playPath!=""&&Active(Path.GetFileNameWithoutExtension(playPath));}
 async Task Play(){
 if(Active("playitd")){Feed54.Write(LogDir54,2,"[panel] Servicio playitd ya activo. Sin salida de terminal.");Note("El proceso playitd está activo.");return;}
 var svc=ServiceController.GetServices().FirstOrDefault(s=>s.ServiceName.Equals("playitd",StringComparison.OrdinalIgnoreCase)||s.DisplayName.Equals("playit.gg",StringComparison.OrdinalIgnoreCase));
 if(svc!=null){Feed54.Write(LogDir54,2,"[panel] Servicio de Windows · "+svc.Status);
 if(svc.Status==ServiceControllerStatus.Stopped){
 try{svc.Start();}catch{throw new Exception("Inicia el servicio desde el icono de Playit y vuelve a intentar.");}}
 await Task.Run(()=>svc.WaitForStatus(ServiceControllerStatus.Running,TimeSpan.FromSeconds(12)));}
 else if(!IsPlay()){Require(playPath!=""&&File.Exists(playPath),"En Playit.gg selecciona el .exe del agente y guarda la conexión, o inicia Playit manualmente.");Run(playPath,"").Dispose();await Task.Delay(1600);}
 Feed54.Write(LogDir54,2,"[panel] "+(IsPlay()?"Agente detectado":"Proceso sin confirmar"));Note("Comprueba Verified en Playit y prueba con un amigo.");}
 async Task StartArk(){
 if(Servers43.Main62!=null&&!Servers43.Main62.Memory62(profile))return;
 if(File.Exists(Path.Combine(local41,"Pendiente59"))&&!Ask("Se canceló la última operación. Conviene validar ASA en Consola → SteamCMD. ¿Iniciar de todos modos?"))return;
 Idle();var group612=Cluster61.Load();Ports612.Read(profile,group612).Check(profile,group612);Require(File.Exists(exe),"Falta el servidor. Usa Instalar / actualizar.");Require(!Udp(),"UDP "+GamePort61+" está ocupado.");
 int actual=Port();if(rc.Checked)Require(!IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners().Any(a=>a.Port==actual),"TCP "+actual+" está ocupado. Revisa el otro proceso.");
 var exclusive=ExclusiveFlag();if(!Apply())return;
 if(enablePlay){try{await Play();}catch(Exception e){if(!Ask(e.Message+" ¿Iniciar solo ASA?"))return;}}
 Idle();Run(exe,StartArgs42(Meta("Map"),name.Text.Trim(),Meta("Slots"),Meta("Mods"),exclusive,SteamOnly42(Core.Read(meta)),Battle643(Core.Read(meta)))).Dispose();
 next=DateTime.Now.AddMinutes(minutes);Schedule();Note("Inicio solicitado. Espera a que ASA termine de cargar el mapa.");ShowPage(5);FocusAsa541?.Invoke();}
 Task UpdateServer()=>Update581(false);
 async Task Update581(bool validate){
 Require(!Active("ArkAscendedServer"),"Detén todos los mapas antes de usar SteamCMD.");Idle();var free58=Transfer58.Free(game);
 Require(free58!=0,"No queda espacio disponible en la unidad de ASA.");
 if(!Ask((validate?"¿Validar todos los archivos de ASA?":"¿Instalar o actualizar ASA?")+"\n"+game+"\n"+Transfer58.Space(free58)+(free58>=0&&free58<10737418240L?" · Espacio reducido. La instalación podría fallar.":"")))return;
 cancel59=new Cancel59();downloading58=true;failed58=false;speed58="";message58="Preparando la instalación";
 try{
 if(File.Exists(exe)&&File.Exists(cfg)&&Config41("BeforePatch59")!="False"){
 message58="Creando copia previa · se completará aunque canceles la actualización";
 var copy59=ZipName("AntesActualizar");await Task.Run(()=>{Core.Backup(saved,copy59);Verify42(copy59);});RefreshCopies();
 }
 cancel59.Token.ThrowIfCancellationRequested();
 Directory.CreateDirectory(steam);Directory.CreateDirectory(game);string cmd=steam+@"\steamcmd.exe";
 await InstallASA573(cmd,validate);File.Delete(Path.Combine(local41,"Pendiente59"));Pop41("ASA · Instalación o validación completada");}
 catch(OperationCanceledException)when(cancel59.Requested){Cancelled59();}
 catch(Exception err){failed58=true;message58=err.Message;Pop41("SteamCMD · Revisa el centro de descargas");throw;}
 finally{cancel59.Dispose();cancel59=null;downloading58=false;speed58="";}}
 int Port()=>Rcon614.Port(profile);
 bool RconOn(){return Get("RCONEnabled").Equals("True",StringComparison.OrdinalIgnoreCase);}
 async Task<string> Rpc(string cmd,Process expected=null){
 using var current613=Ark();Require(current613!=null,"Servidor detenido.");Require(RconOn(),Rcon613.Help);
 if(expected!=null&&(expected.HasExited||expected.Id!=current613.Id))throw new IOException("El proceso de ASA cambió. Orden cancelada.");
 int port=Port();string key=Get("ServerAdminPassword");
 try{var result=await Task.Run(()=>Rcon614.Send(profile,current613,port,key,cmd));rcState.Text="RCON conectado · "+DateTime.Now.ToString("HH:mm:ss");return result;}
 catch{rcState.Text="RCON sin respuesta";throw;}}
 Task SaveWorld()=>SaveWorld(null);
 async Task SaveWorld(Process expected){Note("Solicitando guardado a ASA…");var v=await Rpc("SaveWorld",expected);Require(!Regex.IsMatch(v,@"(?i)(failed|unknown command|not authorized)"),v);await Task.Delay(5000);Note("Solicitud de guardado enviada. "+Core.Safe(v));}
 async Task Stop(bool restart){
 if(Cluster61.Multiple()&&Cluster61.Load().Find(profile)!=null)Require(Empty42(await Rpc("ListPlayers")),"El mapa debe estar vacío antes de detenerlo durante el viaje.");
 using var p=Ark();Require(p!=null,"ASA ya está detenido.");
 if(!Ask(restart?"¿Guardar y reiniciar "+profile.Name+" (RCON "+Port()+")?":"¿Guardar y detener "+profile.Name+" (RCON "+Port()+")?"))return;
 await SaveWorld(p);if(restart)RestartD();await Rpc("DoExit",p);expected42=p.Id;Note("Esperando el cierre de ASA…");
 Require(await Task.Run(()=>p.WaitForExit(120000)),"ASA aún está activo. Revisa la consola nativa. No se forzó el cierre.");
 Note("Servidor detenido.");if(restart){await Task.Delay(1500);await StartArk();}}
 async Task Players(){try{var text=await Rpc("ListPlayers");var list=Core.Players(text);
 Require(list.Length>0||text==""||Regex.IsMatch(text,"(?i)no players|no player|0 players"),"Respuesta sin ID EOS. Revisa ListPlayers en Consola.");
 if(text.Trim()!="")TrackPlayers(list);else lastPlayersD=DateTime.MinValue;string prev=people.SelectedItem as string;people.BeginUpdate();people.Items.Clear();people.Items.AddRange(list);if(prev!=null&&people.Items.Contains(prev))people.SelectedItem=prev;people.EndUpdate();
 online.Text=text.Trim()==""?"—":list.Length+" / "+Meta("Slots","4");rcState.Text="RCON conectado    /    Última consulta a las "+DateTime.Now.ToString("HH:mm:ss");}catch{lastPlayersD=DateTime.MinValue;online.Text="—";throw;}}
 async Task Kick(){string player=people.SelectedItem as string;Require(player!=null,"Selecciona un jugador conectado.");if(Ask("¿Expulsar a "+player+"?")){await Rpc("KickPlayer "+Core.Id(player));Note("Expulsión solicitada.");}}
 async Task Send(){
 var s=command.Text.Trim();Remember(s);Require(s.Length>0&&s.Length<=512,"Usa entre 1 y 512 caracteres.");
 if(s.Equals("DestroyWildDinos",StringComparison.OrdinalIgnoreCase)){await Respawn();return;}
 if(s.Equals("DoExit",StringComparison.OrdinalIgnoreCase)){await Stop(false);return;}
 if(!Regex.IsMatch(s,@"(?i)^(ListPlayers|GetGameLog|SaveWorld)$")&&!Ask("¿Ejecutar este comando en el servidor?\r\n"+Core.Safe(s)))return;
 var v=await Rpc(s);responses.Text=Core.Safe("> "+s+"\r\n"+v+"\r\n")+responses.Text.Substring(0,Math.Min(3000,responses.Text.Length));command.Clear();}
 void Tail(){if(frozen)return;
 try{string f=saved+@"\Logs\ShooterGame.log";if(!File.Exists(f)){console.Text="Esperando ShooterGame.log…";return;}
 using(var stream=new FileStream(f,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete)){
 stream.Seek(Math.Max(0,stream.Length-24000),SeekOrigin.Begin);
 using(var r=new StreamReader(stream)){var s=Core.Safe(r.ReadToEnd());RenderLog(s);}}
 }catch(IOException){}}
 string ZipName(string type){return Path.Combine(dir,type+"-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+".zip");}
 void RefreshCopies(){copies.Items.Clear();foreach(var f in Storage532.Files(profile,dir).OrderByDescending(p=>File.GetLastWriteTime(p)))copies.Items.Add(f);}
 Task Backup(){return BackupNow(false);}
 async Task BackupNow(bool scheduled){
 if(Ark()!=null)await SaveWorld();Require(File.Exists(cfg),"Aún no existe la configuración de ASA.");
 string target=ZipName(scheduled?"Auto":"Manual");Note("Comprimiendo partida…");
 await Task.Run(()=>Copy59(target));
 if(scheduled)foreach(var f in Policy59.Prune(dir,limit42,Num42(Config41("Budget59"),0,100000,0)*1073741824L)){File.Delete(f);if(File.Exists(f+".sha256"))File.Delete(f+".sha256");}
 EventD(8,"Copia del servidor completada.");RefreshCopies();Note("Copia completada   /   "+Path.GetFileName(target));}
 async Task Restore(){
 Idle();var f=copies.SelectedItem as string;Require(f!=null,"Selecciona una copia.");
 if(!Ask("Mapa · "+Map42(f)+"  /  "+File.GetLastWriteTime(f).ToString("dd/MM/yyyy HH:mm")+"  /  "+(new FileInfo(f).Length/1048576d).ToString("0.0")+" MiB\n¿Restaurar "+Path.GetFileName(f)+" con sus configuraciones y claves? Se conservará la carpeta actual."))return;
 Note("Preparando restauración…");await Task.Run(()=>{Verify42(f);if(File.Exists(cfg))Core.Backup(saved,ZipName("AntesRestaurar"));});Idle();var old=await Task.Run(()=>Core.Restore(saved,f));mod.Clear();LoadSettings();Note("Restaurada. Carpeta anterior en "+old);}
 async void Job(Func<Task> task,bool silent=false){
 if(Stop615.Pending(profile)){Note("Apagado en curso.");return;}if(busy)return;busy=true;content.Enabled=false;
 try{while(polling)await Task.Delay(100);await task();}catch(Exception e){if(restartD){restartD=false;stateD=-1;}if(silent)Note("Tarea cancelada. "+e.Message);else Fail(e);}
 finally{busy=false;content.Enabled=true;}}
 async void Tick(){
 Pending41();if(polling||busy||Stop615.Pending(profile))return;
 try{
 using(var p=Ark()){bool live=p!=null;cycles++;MonitorPlay54();
 status.Text=(live?"ASA ACTIVO":Active("steamcmd")?"STEAMCMD ACTIVO":"ASA DETENIDO")+"  /  UDP "+(Udp()?GamePort61.ToString():"libre")+"   /   Playit "+(IsPlay()?"activo":"—");
 tunnel.Text=IsPlay()?"Proceso detectado. Comprueba Verified en el agente.":"Agente sin detectar. Revisa la ruta o el servicio.";
 world.Text=Core.Get(Core.Read(cfg),"SessionSettings","SessionName","ASA")+"    /    "+Meta("Map","TheIsland_WP")+"    /    "+(Get("ServerPVE","True").Equals("True",StringComparison.OrdinalIgnoreCase)?"PvE":"PvP");
 
 if(live){
 var now=DateTime.Now;double ms=p.TotalProcessorTime.TotalMilliseconds;
 double percent=pid==p.Id&&now>last?Math.Min(100,Math.Max(0,(ms-used)*100/(now-last).TotalMilliseconds/Environment.ProcessorCount)):-1;
 cpu.Text=percent<0?"—":percent.ToString("0.0")+" %";
 Sample(p,percent);Measure56(p);Record62();
 last=now;used=ms;pid=p.Id;ram.Text=(p.WorkingSet64/1073741824.0).ToString("0.0")+" GiB";var span=now-p.StartTime;uptime.Text=(int)span.TotalHours+":"+span.ToString(@"mm\:ss");
 if(tracked42!=p.Id){online.Text="—";seenNow.Clear();namesD.Clear();lastPlayersD=DateTime.MinValue;}if(!RconOn()){online.Text="—";rcState.Text="Sesión sin RCON. Se activará al volver a iniciar desde el panel.";}
 else if(cycles%3==1){polling=true;try{await Players();}catch{online.Text="—";rcState.Text="RCON sin respuesta. Espera la carga del mapa o revisa la configuración.";}finally{polling=false;}}
 }else{seenNow.Clear();namesD.Clear();lastPlayersD=DateTime.MinValue;ResetMonitor();pid=0;cpu.Text=ram.Text=uptime.Text=online.Text="—";people.Items.Clear();rcState.Text="RCON automático. Los datos se muestran cuando ASA termine de iniciar.";}
 UpdateMonitor(live);Pulse42(p);
 if(minutes>0&&DateTime.Now>=next&&!busy){next=DateTime.Now.AddMinutes(minutes);Schedule();if(live)Job(()=>BackupNow(true),true);}}
 }catch(Exception e){status.Text="Actualizando estado… "+e.Message;}}
 internal void StartSelected(){Job(StartArk);}
 internal bool SwitchRequested;
 void SelectServer(){
 Shell52.Overview(this);}
 internal Manager(Server43 selected,int firstPage=0){
 profile=selected;
 Icon=AppIcon42.MainIcon;
 Require(Directory.Exists(root),"La carpeta seleccionada no está disponible.");Storage532.Prepare(profile,out panel532,out backups532);
 external54=Core.Get(Core.Read(prefs41),"Console","External")=="True";keep54=Core.Get(Core.Read(prefs41),"Console","Keep")!="False";Ui();Shown+=(o,e)=>Resolve411();SetupWindow();new Diseno(this,pages,nav,content);
 using(var reader=new StreamReader(typeof(Manager).Assembly.GetManifestResourceStream("Ajustes.txt"))){
 while(!reader.EndOfStream){var v=reader.ReadLine().Split('|');if(rates.ContainsKey(v[2]))hints.SetToolTip(rates[v[2]],v[5]+"\r\nAl subir: "+v[6]+"\r\nAl bajar: "+v[7]);}}
 hints.SetToolTip(max,"Subir permite más conexiones simultáneas. Bajar limita las plazas disponibles.");
 hints.SetToolTip(pve,"Activado limita el combate entre jugadores. Desactivado permite PvP.");
 hints.SetToolTip(interval,"Más minutos dejan más tiempo entre copias y menos actividad de disco. Menos minutos protegen más a menudo.");
 hints.SetToolTip(pass,"Una clave restringe la entrada. Vacía permite entrar a cualquiera con la dirección.");
 hints.SetToolTip(rc,"Activado permite usar los controles de RCON. Desactivado impide enviar comandos desde el panel.");
 FormClosed+=(o,e)=>hints.Dispose();LoadPrefs();LoadSettings();Init42();ShowPage(firstPage);Shown+=(o,e)=>Tick();
 var timer=new Timer{Interval=2500};timer.Tick+=(o,e)=>Tick();timer.Start();
 FormClosing+=(o,e)=>{if(!busy&&(editGoal||signature!=Signature())&&!Ask("¿Cerrar con cambios del panel sin guardar?")){e.Cancel=true;return;}if(busy){e.Cancel=true;Note("Espera a que termine la operación.");}else if(!SwitchRequested&&!keep54&&Asa54()){e.Cancel=true;Close54();}else if(!SwitchRequested&&Asa54()&&!Ask("ASA y Playit seguirán activos. Las automatizaciones se pausarán. ¿Cerrar el panel?"))e.Cancel=true;else {timer.Stop();timer.Dispose();epochD++;sendD.Clear();Close41();}};}
 [STAThread]static void Main(){if(Environment.GetCommandLineArgs().Skip(1).SequenceEqual(new[]{"--lector54"})){Feed54.Reader();return;}try{bool created;using(var mutex=new System.Threading.Mutex(true,@"Local\ARKManager2D",out created)){if(!created){MessageBox.Show("ARK Manager 6.4.5 ya está abierto.");return;}Shell52.Start();}}catch(Exception e){Data595.Log(e);MessageBox.Show(e.Message);}}
}
