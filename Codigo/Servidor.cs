using System;
using System.IO;
using System.Drawing;
using Model52;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Globalization;

class Trend:Panel {
 internal readonly List<double> series=new List<double>();
 internal readonly Color ink; internal readonly string suffix;
 public Trend(Color c,string unit){DoubleBuffered=true;ink=c;suffix=unit;}
 public void Clear()=>series.Clear();
 public int Capacity=120; public void Add(double n){if(series.Count>=Capacity)series.RemoveAt(0);series.Add(n);Invalidate();}
}
partial class Manager {
 Trend tc,tr;Label fps,storage,timing,alerts;bool mapReady;TextBox report4;
 string beforeA,beforeB;string log4{get{return Path.Combine(saved,"Logs","ShooterGame.log");}}
 internal readonly System.Collections.Generic.Dictionary<Model52.Control,(int x,int y,int width,int height)> layout58=new();
 void Dashboard(){
 B("Historial · 24 h",22,10,154,()=>Open42Tab(1));last42=L("Servidor dedicado",187,9,200,9,47);
 world=L("",395,20,335,10,28);world.TextAlign=ContentAlignment.TopRight;
 var m=new Label[5];string[] titles4={"CPU","RAM","FPS SERVIDOR","JUGADORES","ACTIVIDAD"};
 for(int j=0;j<5;j++){
 var card=Put(new Panel{BackColor=box},22+j*143,59,136,74);
 L(titles4[j],10,9,125,9,20,card);
 m[j]=L("—",8,31,127,15,36,card);m[j].ForeColor=accent;}
 cpu=m[0];ram=m[1];fps=m[2];online=m[3];uptime=m[4];
 hints.SetToolTip(fps,"Última muestra ServerPerf de la sesión. Caduca tras 90 segundos sin datos.");
 L("CPU   /   % del equipo",22,147,330,10,23);L("Memoria del servidor   /   GiB",382,147,346,10,23);
 tc=Put(new Trend(accent," %"){BackColor=bg},22,173,347,93);
 tr=Put(new Trend(Color.FromArgb(124,183,255)," GiB"){BackColor=bg},382,173,347,93);
 B("Iniciar ARK",22,280,167,()=>Job(StartArk),true);B("Guardar mundo",202,280,167,()=>Job(SaveWorld));
 B("Reiniciar",382,280,167,()=>Job(()=>Stop(true)));B("Detener",562,280,167,()=>Job(()=>Stop(false)));
 rcState=L("",22,331,707,9,26);storage=L("",22,360,235,10,24);timing=L("",264,360,465,10,24);
 alerts=L("",22,389,704,9,24);events=Log(22,415,707,62);
 B("Instalar / actualizar ASA",22,494,230,()=>Job(UpdateServer));B("Este PC",262,494,119,()=>Copy(false));B("Copiar LAN",391,494,133,()=>Note(Net50.CopyLan(this,GamePort61)));B("Copiar para amigos",534,494,195,()=>Copy(true));
 foreach(Model52.Control c in current.Controls)layout58[c]=(c.Left,c.Top,c.Width,c.Height);
 }
 static string Recent(string f){
 if(!File.Exists(f))return "";
 using(var st=new FileStream(f,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete)){
 st.Position=Math.Max(0,st.Length-65536);using(var r=new StreamReader(st))return r.ReadToEnd();}
 }
 internal static string ReadFps(string log,DateTime start,DateTime now){
 var matches=Regex.Matches(log,@"\[(\d{4}\.\d\d\.\d\d-\d\d\.\d\d\.\d\d):\d+\][^\r\n]*?ServerPerf:\s*fps=([0-9]+(?:\.[0-9]+)?)",RegexOptions.IgnoreCase);
 if(matches.Count==0)return "—";var m=matches[matches.Count-1];DateTime at;
 if(!DateTime.TryParseExact(m.Groups[1].Value,"yyyy.MM.dd-HH.mm.ss",CultureInfo.InvariantCulture,DateTimeStyles.None,out at)||at<start.AddSeconds(-1)||at>now.AddSeconds(3)||(now-at).TotalSeconds>90)return "—";
 return m.Groups[2].Value;}
 internal static bool ReadyD(string sample,DateTime launch){return Regex.Matches(sample,@"\[(\d{4}\.\d\d\.\d\d-\d\d\.\d\d\.\d\d):\d+\][^\r\n]*advertising for join",RegexOptions.IgnoreCase).Cast<Match>().Any(m=>{DateTime stamp;return DateTime.TryParseExact(m.Groups[1].Value,"yyyy.MM.dd-HH.mm.ss",CultureInfo.InvariantCulture,DateTimeStyles.None,out stamp)&&stamp>=launch.AddSeconds(-1)&&stamp<=DateTime.UtcNow.AddSeconds(3);});}
 int pressure;
 void ResetMonitor(){if(pid!=0){tc.Clear();tr.Clear();}mapReady=false;pressure=0;fps.Text="—";}
 void Sample(Process p,double percent){
 if(pid!=p.Id)ResetMonitor();
 if(percent>=0)tc.Add(percent);tr.Add(p.WorkingSet64/1073741824d);
 pressure=percent>85?pressure+1:0;
 try{var sample=Recent(log4);var launch=p.StartTime.ToUniversalTime();fps.Text=ReadFps(sample,launch,DateTime.UtcNow);
 if(!mapReady){mapReady=ReadyD(sample,launch);phase55=Phase55(sample);}
 if(pid!=p.Id&&!mapReady&&File.Exists(log4)){
 using(var stream=new FileStream(log4,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete))
 using(var reader=new StreamReader(stream)){for(int i=0;i<30000&&!mapReady;i++){string line=reader.ReadLine();if(line==null)break;if(line.IndexOf("advertising for join",StringComparison.OrdinalIgnoreCase)>=0)mapReady=ReadyD(line,launch);}}
 }}catch{fps.Text="—";}
 }
 void UpdateMonitor(bool live){
 var warnings=new List<string>();
 try{double free=new DriveInfo(Path.GetPathRoot(root)).AvailableFreeSpace/1073741824d;storage.Text=Path.GetPathRoot(root)+"   "+free.ToString("0.0")+" GiB libres";if(free<15)warnings.Add("Poco espacio en "+Path.GetPathRoot(root));}catch{storage.Text="Unidad sin lectura";}
 if(Low42())warnings.Add("FPS bajos");if(pressure>=5)warnings.Add("CPU alta");
 double gb;if(double.TryParse(ram.Text.Split(' ')[0],out gb)&&gb>32)warnings.Add("RAM superior a 32 GiB");
 timing.Text=minutes==0?"Copias programadas desactivadas":live?"Próxima copia   "+next.ToString("HH:mm")+" · en "+Math.Max(0,Math.Ceiling((next-DateTime.Now).TotalMinutes))+" min":"Copias en pausa con ASA detenido";
 alerts.ForeColor=warnings.Count==0?dim:Color.Orange;
 alerts.Text=warnings.Count>0?string.Join("    /    ",warnings):(live?(mapReady?"Inicio confirmado por ASA":"Sin confirmación de inicio en el registro"):"ArkAscendedServer.exe")+"    •    "+Info602();
 }
 void DiagnosticsPage(){
 Page("Diagnóstico","Lectura local. El informe omite claves, jugadores, direcciones y texto del registro. Puedes revisarlo antes de copiarlo.");
 report4=Log(25,113,700,353);
 B("Analizar",25,488,135,Diagnose,true);
 B("Copiar informe",170,488,155,()=>{Diagnose();Clipboard.SetText(report4.Text);Note("Informe copiado.");});
 B("Corregir duplicados",335,488,200,Fix42);B("Revisar INI",545,488,180,OpenEditor);
 }
 internal static string Inspect(string a,string b,string aa,string bb,string log){
 var t=new StringBuilder();
 foreach(var item in new[]{new{title="GameUserSettings.ini",data=a},new{title="Game.ini",data=b}}){
 string warn=Ini.Check(item.data);
 t.AppendLine(item.title+"   /   "+(item.data.Length==0?"vacío o ausente":warn==""?"sin avisos de sintaxis":"revisar líneas "+string.Join(", ",Regex.Matches(warn,@"(?m)^\d+").Cast<Match>().Select(m=>m.Value).ToArray())));}
 t.AppendLine("Cambios en disco desde la última carga del panel");
 int count=0;
 foreach(string k in new[]{"BabyMatureSpeedMultiplier","EggHatchSpeedMultiplier","BabyCuddleIntervalMultiplier","BabyImprintAmountMultiplier","BabyImprintingStatScaleMultiplier","MatingIntervalMultiplier","DifficultyOffset","OverrideOfficialDifficulty","RCONPort","RCONEnabled","ServerPVE","TamingSpeedMultiplier","HarvestAmountMultiplier"}){
 bool gameKey=count++<6;var section=gameKey?Ini.G:Ini.S;
 var v=Ini.Read(gameKey?b:a,section,k,"1");
 if(v!=Ini.Read(gameKey?bb:aa,section,k,"1"))t.AppendLine("  Cambio en "+k);
 if(k=="RCONEnabled"||k=="ServerPVE")continue;
 try{double n=Ini.Number(v,true);if(n==0&&(count<=4||k=="RCONPort")||k=="RCONPort"&&(n>65535||n%1!=0)||k=="DifficultyOffset"&&n>1||k=="BabyImprintAmountMultiplier"&&n>100)t.AppendLine("  Revisar "+k);}
 catch{t.AppendLine("  Valor inválido en "+k);}
 }
 if(!t.ToString().Contains("  Cambio en "))t.AppendLine("  Sin diferencias en los parámetros supervisados.");
 if(Ini.Eq(Ini.Read(a,Ini.S,"RCONEnabled"),"True")&&Ini.Read(a,Ini.S,"ServerAdminPassword")=="")t.AppendLine("Falta la clave de RCON.");
 if(Ini.Read(a,Ini.S,"ServerPassword")=="")t.AppendLine("Entrada sin contraseña.");
 t.AppendLine("Registro reciente (64 KiB)   /   coincidencias de texto");
 t.Append("Errores: "+Regex.Matches(log,@"(?i)\berror:|fatal error").Count+"    Posibles fallos de mods: "+Regex.Matches(log,@"(?im)^.*(mod.*(error|failed)|failed.*mod).*$").Count);return t.ToString();}
 internal static string Missing42(string text){
 var missing=Regex.Matches(text,@"(?im)\bMods not installed:[ \t]*([0-9]+(?:[ \t,]+[0-9]+)*)");
 return missing.Count==0?"":missing[missing.Count-1].Groups[1].Value;}
 void Diagnose(){
 report4.Clear();var summary=new StringBuilder("ARK Manager 6.4.4   /   "+DateTime.Now.ToString("dd/MM HH:mm:ss")+"\r\n");
 summary.AppendLine(Scan59());
 summary.AppendLine("Perfil   /   "+profile.Name);summary.AppendLine(status.Text.StartsWith("ASA ")?status.Text:"Estado sin confirmar");
 summary.AppendLine("CPU "+cpu.Text+"    RAM "+ram.Text+"    FPS "+fps.Text+"    "+storage.Text);
 summary.AppendLine(!File.Exists(exe)?"Falta instalar ASA.":pid==0&&Udp()?"UDP "+GamePort61+" ocupado sin ASA detectado.":"Ejecutable de ASA presente.");
 summary.AppendLine(!RconOn()?"RCON desactivado":rcState.Text.StartsWith("RCON conectado")?"RCON conectado":"RCON sin verificar");
 summary.AppendLine("BattlEye al iniciar   /   "+(Battle643(Core.Read(meta))?"Activado":"Desactivado (-NoBattlEye)"));
 summary.AppendLine("Plataforma guardada para el inicio   /   "+(SteamOnly42(Core.Read(meta))?"Solo PC (Steam)   ·   -ServerPlatform=PC":"Predeterminada de ASA"));
 string recent=Recent(log4),failed=Missing42(recent);
 if(failed!="")summary.AppendLine("Último registro · Mods sin instalar (ID)   /   "+failed);
 summary.AppendLine(Inspect(Core.Read(cfg),Core.Read(gi),beforeA,beforeB,recent));
 summary.AppendLine();summary.AppendLine(Check42());report4.Text=summary.ToString();}
}
