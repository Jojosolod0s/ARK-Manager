// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.IO;
using System.Drawing;
using Model52;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

#if !DESKTOP51
[assembly:System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.8")]
#endif
[assembly:System.Reflection.AssemblyVersion("6.0.3")]
[assembly:System.Reflection.AssemblyFileVersion("6.0.3")]
[assembly:System.Reflection.AssemblyProduct("ARK Manager Server Edition")]
partial class Manager {

 Form hub;List<Panel> areas; List<Button> links;
 Label banner;
 void Status41(string text){if(hub!=null&&!hub.IsDisposed)banner.Text=text;}
 void Tip(Control c,string t){hints.SetToolTip(c,t);c.AccessibleDescription=t;}
 T Grow<T>(T c,bool vertical=false)where T:Control{c.Anchor|=AnchorStyles.Right;if(vertical)c.Anchor|=AnchorStyles.Bottom;return c;}
 T End<T>(T c)where T:Control{c.Anchor=AnchorStyles.Bottom|AnchorStyles.Left;return c;}
 ComboBox Pick(int x,int y,int w,params string[] choices){
 var c=Put(new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat,BackColor=box,ForeColor=Color.White},x,y,w,30);
 c.Items.AddRange(choices);if(c.Items.Count>0)c.SelectedIndex=0;return c;}
 void Area(){
 current=new Panel{Bounds=new Rectangle(14,100,930,451),BackColor=panel,Visible=false,Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right};areas.Add(current);hub.Controls.Add(current);}
 void Switch41(int j){
 for(int i=0;i<areas.Count;i++){areas[i].Visible=i==j;links[i].BackColor=i==j?accent:box;links[i].ForeColor=i==j?bg:dim;}
 foreach(var p in areas)if(p.Parent==hub&&p!=areas[j])hub.Controls.Remove(p);
 var area=areas[j];area.Size=new Size(hub.ClientSize.Width-28,hub.ClientSize.Height-149);
 if(area.Parent==null)hub.Controls.Add(area);
 area.BringToFront();Status41(new[]{"Los comandos de juego se copian para pegarlos en la consola de ASA.","Nivel previo a las bonificaciones de domesticación. Selecciona un mapa para filtrar.","El código se copia para tu consola de administrador dentro de ASA.","Copia los tributos y colócalos en la terminal. El portal se activa desde el juego.","Sin clave se usa el catálogo local. La fecha de CurseForge indica cambios del proyecto.","Se muestran únicamente las sesiones detectadas por este panel.","Preferencias locales de Windows."}[j]);
 if(j==5)RefreshHistory();if(j==4&&packages.Items.Count==0)RefreshMods();}
 void BuildHub(int j){
 var prior=current;
 hub=new Form{Icon=AppIcon42.MainIcon,Text="ARK Manager 6.0.3   /   Herramientas del servidor",Font=Font,BackColor=bg,ForeColor=Color.White,StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(958,600),AutoScaleMode=AutoScaleMode.None,AutoScroll=true,MinimumSize=new Size(948,591)};
 areas=new List<Panel>();links=new List<Button>();
 L("HERRAMIENTAS    /    ASA",18,12,400,13,34,hub).ForeColor=accent;
 var label=L("SERVER EDITION    •    6.0.3",698,16,245,10,27,hub);label.TextAlign=ContentAlignment.TopRight;label.Anchor=AnchorStyles.Top|AnchorStyles.Right;
 var names41=new[]{"Comandos","Dinosaurios","Objetos","Bosses","Mods","Jugadores","Preferencias"};
 for(int k=0;k<7;k++){int n=k;links.Add(B(names41[n],14+134*n,50,126,()=>Switch41(n),false,hub));}
 banner=L("",17,561,924,9,37,hub);banner.Anchor=AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right;
 try{for(int k=0;k<4;k++){Area();Generators(k);}Area();ModsArea();Area();MembersArea();Area();PrefsArea();Switch41(j);}
 finally{current=prior;}
 hub.Resize+=(o,e)=>{if(hub.WindowState!=FormWindowState.Minimized)banner.Top=hub.ClientSize.Height-39;};hub.Shown+=(o,e)=>banner.Top=hub.ClientSize.Height-39;
 hub.FormClosing+=(o,e)=>{if(busy){e.Cancel=true;Status41("Espera a que termine la operación del servidor.");}};
 hub.FormClosed+=(o,e)=>{if(photo.Image!=null)photo.Image.Dispose();foreach(var panel41 in areas)if(panel41.Parent==null)panel41.Dispose();};
 }
 void OpenHub(int j){
 Require(!busy,"Espera a que termine la tarea.");
 BuildHub(j);hub.Shown+=(o,e)=>ReadBounds(hub,"Tools");hub.FormClosing+=(o,e)=>{if(busy){e.Cancel=true;Status41("Espera a que termine la operación del servidor.");}};
 hub.FormClosed+=(o,e)=>SaveBounds(hub,"Tools");using(var win=hub){win.ShowDialog(this);}
 
 }
 string prefs41{get{return Path.Combine(local41,"Panel.ini");}}
 bool notify41,hide41;NotifyIcon tray;
 string Config41(string k,string d=""){return Core.Get(Core.Read(prefs41),"UI",k,d);}
 void Keep(string k,string v){Core.Write(prefs41,Core.Set(Core.Read(prefs41),"UI",k,v));}
 void Restore41(){Shell52.Restore();}
 void SetupWindow(){
 notify41=Config41("Notify")=="True";hide41=Config41("Tray")=="True";
 tray=Shell52.tray58;
 
 Shown+=(o,e)=>ReadBounds(this,"Panel");
 }
 void ReadBounds(Form w,string key){
 int[] t=Config41(key).Split(',').Select(x=>{int n;return int.TryParse(x,out n)?n:0;}).ToArray();
 if(t.Length!=4||t[2]<750||t[3]<500||t[2]>12000||t[3]>8000)return;
 var r=new Rectangle(t[0],t[1],t[2],t[3]);var area=Screen.FromRectangle(r).WorkingArea;
 if(area.IntersectsWith(new Rectangle(r.X,r.Y,100,24)))w.Bounds=new Rectangle(Math.Max(area.X,r.X),Math.Max(area.Y,r.Y),Math.Min(r.Width,area.Width),Math.Min(r.Height,area.Height));}
 void SaveBounds(Form w,string key){try{var r=w.WindowState==FormWindowState.Normal?w.Bounds:w.RestoreBounds;Keep(key,string.Join(",",new[]{r.X,r.Y,r.Width,r.Height}));}catch{}}
 void Close41(){SaveBounds(this,"Panel");}
 void Pending41(){Text="ARK Manager 6.0.3   /   "+profile.Name+"   /   "+root+(signature!=null&&(editGoal||Signature()!=signature)?"     •    Cambios pendientes":"");}
 void Pop41(string s){Shell52.Notify55(s);if(notify41&&tray!=null)tray.ShowBalloonTip(3500,"ARK Manager",s,ToolTipIcon.Info);}
 void PrefsArea(){
 L("Preferencias del administrador",22,15,820,16,40);
 var a=Check("Minimizar a la bandeja de Windows",22,72,780);a.Checked=hide41;
 var b=Check("Notificar entradas y salidas detectadas por RCON",22,112,800);b.Checked=notify41;
 L("Doble clic en el icono para restaurar. El panel recuerda las dimensiones y posición al cerrarse.",22,162,862,10,52);
 B("Aplicar preferencias",22,221,217,()=>{Keep("Tray",a.Checked.ToString());Keep("Notify",b.Checked.ToString());hide41=a.Checked;notify41=b.Checked;Status41("Preferencias guardadas en este equipo.");},true);
 B("Abrir carpeta de datos",254,221,235,()=>{Directory.CreateDirectory(local41);Server43.Explore(local41);});
 L("Privacidad",22,292,700,14,34).ForeColor=accent;
 L("El historial de conexión contiene nombres e ID EOS. Se guarda en Panel41 junto a ARKManager.exe. El historial de comandos dura solo esta sesión. Los favoritos contienen nombres de plantillas, sin parámetros ni claves.",22,339,860,10,95);
 }
 bool frozen;TextBox needle;ComboBox logFilter;List<string> sent=new List<string>();int browse;string oldLog;
 void Remember(string line){if(line==""||line.Length>512||SecretLine(line))return;if(sent.LastOrDefault()!=line)sent.Add(line);if(sent.Count>80)sent.RemoveAt(0);browse=sent.Count;}
 static bool SecretLine(string line){return Regex.IsMatch(line,@"(?i)pass(word)?|clave|token|secret|apikey|api.key|enablecheats|authorization|bearer|authkey|webhook");}
 internal static string Sanitize(string s){return string.Join("\r\n",Ini.Rows(s).Select(l=>SecretLine(l)?"[Línea privada omitida]":Regex.Replace(l,@"(?i)\b[a-z0-9]{32}\b|\b(?:\d{1,3}\.){3}\d{1,3}\b","[dato]")));}
 void ConsoleSetup(){
 needle=T(26,69,190);Tip(needle,"Filtra el registro por texto. La búsqueda ignora mayúsculas.");
 logFilter=Pick(226,69,147,"Todo","Errores","Avisos");
 needle.TextChanged+=(o,e)=>RenderLog(oldLog??"");logFilter.SelectedIndexChanged+=(o,e)=>RenderLog(oldLog??"");
 Button freeze=null;freeze=B("Pausar",384,60,103,()=>{frozen=!frozen;freeze.Text=frozen?"Reanudar":"Pausar";if(!frozen)Tail();});
 B("Limpiar",496,60,100,()=>{frozen=true;freeze.Text="Reanudar";oldLog="";console.Clear();responses.Clear();});
 B("Exportar",604,60,112,()=>{using(var save=new SaveFileDialog{Filter="Texto|*.txt",FileName="Registro-ASA.txt"})if(save.ShowDialog()==DialogResult.OK)File.WriteAllText(save.FileName,Sanitize(console.Text+"\r\n"+responses.Text));});
 command.AutoCompleteCustomSource.AddRange(new[]{"Broadcast ","SaveWorld","ListPlayers","KickPlayer ","BanPlayer ","UnbanPlayer ","DestroyWildDinos","DoExit","GetGameLog","ServerChat "});
 Tip(command,"Comando RCON sin cheat. Usa las flechas para recuperar los envíos de esta sesión.");
 command.KeyDown+=(o,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;Job(Send);}else if(e.KeyCode==Keys.Up||e.KeyCode==Keys.Down){e.SuppressKeyPress=true;browse=Math.Min(sent.Count,Math.Max(0,browse+(e.KeyCode==Keys.Up?-1:1)));command.Text=browse==sent.Count?"":sent[browse];command.SelectionStart=command.TextLength;}};
 }
 void RenderLog(string text){
 oldLog=text;var lines=Ini.Rows(text).Where(x=>x.IndexOf(needle.Text,StringComparison.OrdinalIgnoreCase)>=0&&(logFilter.SelectedIndex==0||Regex.IsMatch(x,logFilter.SelectedIndex==1?"(?i)error|fatal|failed":"(?i)warn"))).ToArray();
 string display=string.Join("\n",lines);if(console.Text.Replace("\r","")==display)return;
 console.Text=display;int pos=0;
 foreach(var l in lines){if(Regex.IsMatch(l,"(?i)error|fatal|failed|warn")){console.Select(pos,l.Length);console.SelectionColor=Regex.IsMatch(l,"(?i)warn")?Color.Orange:Color.Salmon;}pos+=l.Length+1;}
 console.Select(console.TextLength,0);console.ScrollToCaret();}
}

internal static class AppIcon42 {
 internal static readonly Icon MainIcon=Read(new Size(32,32));
 internal static readonly Icon TrayIcon=Read(new Size(16,16));
 static Icon Read(Size size){
   var Source=typeof(AppIcon42).Assembly.GetManifestResourceStream("ARKManager.ico");
   if(Source==null)return SystemIcons.Application;
   return new Icon(Source,size);
 }
}
