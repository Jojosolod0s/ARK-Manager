using System;
using System.Linq;
using System.Text;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Collections.Generic;
using Model52;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Threading.Tasks;
using System.Drawing;

partial class Manager{
 Form op42; Label line42;
 void Open42(){Open42Tab(0);}
 void Open42Tab(int first){
 Require(!busy,"Espera a que termine la tarea.");
 var prior=current;
 using(var f=new Form{Icon=AppIcon42.MainIcon,Text="ARK Manager 6.4.2   /   Operaciones",Font=Font,BackColor=bg,ForeColor=Color.White,ClientSize=new Size(942,610),MinimumSize=new Size(960,649),AutoScaleMode=AutoScaleMode.None,StartPosition=FormStartPosition.CenterParent}){
 op42=f;f.AutoScroll=true;
 try{
 var views=new List<Panel>();var tabs=new List<Button>();
 Action<int> show=n=>{ops62=n;for(int j=0;j<views.Count;j++){var page=views[j];if(j==n){if(page.Parent==null){page.Bounds=new Rectangle(14,64,f.ClientSize.Width-28,f.ClientSize.Height-120);f.Controls.Add(page);}page.Visible=true;}else{page.Visible=false;f.Controls.Remove(page);}tabs[j].ForeColor=j==n?bg:dim;tabs[j].BackColor=j==n?accent:box;}};
 string[] labels={"Programador","Rendimiento","Copias","Integraciones","Mods","Versiones"};
 line42=L("Los horarios usan la hora de Windows. Mantén el administrador abierto.",18,569,905,10,35,f);
 line42.Anchor=AnchorStyles.Left|AnchorStyles.Bottom|AnchorStyles.Right;line42.ForeColor=accent;
 for(int i=0;i<labels.Length;i++){
 int j=i;tabs.Add(B(labels[j],14+i*153,12,146,()=>show(j),false,f));
 var p=Put(new Panel{AutoScroll=true,BackColor=panel,Visible=false},14,64,914,490,f);
 p.Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Top|AnchorStyles.Bottom;
 views.Add(p);current=p;Build42(i);}
 current=prior;
 f.Resize+=(o,e)=>{foreach(var v in views){if(v.Parent==null)continue;foreach(Control c in v.Controls){if(c is Trend){int k=(int)c.Tag;int w=(v.ClientSize.Width-42)/3;c.Left=24+k*w;c.Width=w-15;}else if(c.Tag is int)c.Left=24+(int)c.Tag*((v.ClientSize.Width-42)/3);}}for(int i=0;i<tabs.Count;i++){int width=(f.ClientSize.Width-21)/6;tabs[i].SetBounds(14+width*i,12,width-6,39);}};
 f.Disposed+=(o,e)=>{foreach(var page in views)if(!page.IsDisposed)page.Dispose();};f.Shown+=(o,e)=>ReadBounds(f,"Ops");f.FormClosed+=(o,e)=>SaveBounds(f,"Ops");show(first);f.ShowDialog(this);
 }finally{current=prior;op42=null;}}}
 async void Work42(Func<Task<string>> action){
 if(busy)return;var label=line42;busy=true;label.Text="Procesando…";try{while(polling)await Task.Delay(100);var result=await action();if(!label.IsDisposed)label.Text=result;Note(result);}
 catch(Exception ex){string s=ex is WebException?"No se pudo consultar el servicio.":ex.Message;if(!label.IsDisposed)label.Text=s;Note(s);}
 finally{busy=false;}}
 void Build42(int i){
 if(i==0){
 L("Mantenimiento del servidor",22,14,865,17,42);
 var daily=Check("Reinicio diario",24,73,190);daily.Checked=plan42!="";
 var clock=Field("Hora local · HH:mm",240,58,180);clock.Text=daily.Checked?plan42:"05:00";
 var update=Check("Actualizar ASA con SteamCMD antes de iniciar",453,72,435);update.Checked=patch42;
 var protect=Check("Omitir si hay jugadores o RCON no confirma que está vacío",24,119,850);protect.Checked=protect42;
 var recover=Check("Recuperar tras un cierre con error · máximo dos intentos cada 30 minutos",24,158,850);recover.Checked=recover42;
 var every=Field("Guardar mundo cada (min) · 0 desactiva",24,211,310);every.Text=saveEvery42.ToString();
 var count=Field("Copias Auto a conservar · 1 a 200",357,211,267);count.Text=limit42.ToString();
 var zip=Field("Copia cada (min) · 0 desactiva",642,211,250);zip.Text=minutes.ToString();
 L("Los avisos se envían por RCON a los 15, 5 y 1 minutos y a los 10 segundos. El reinicio usa los ajustes guardados en disco. Si SteamCMD falla, el servidor queda detenido para revisión.",24,291,852,10,65);
 var nextLabel=L("Próximo reinicio    /    "+(plan42==""?"Desactivado":launch42.ToString("dd/MM HH:mm")),24,367,844,11,32);nextLabel.ForeColor=accent;
 B("Aplicar horario",24,416,262,()=>{
 Require(!busy,"Hay una operación en curso.");
 var time=daily.Checked?clock.Text.Trim():"";var due=Due42(DateTime.Now,time);
 Require(!daily.Checked||due!=DateTime.MaxValue,"Usa una hora como 05:00.");
 int save=Num42(every.Text,2,1440,0),keep=Num42(count.Text,1,200,0),m=Num42(zip.Text,15,1440,0);
 Require(keep!=0&&(save!=0||every.Text=="0")&&(m!=0||zip.Text=="0"),"Guardado 2–1440 min, copia 15–1440 min o 0. Conserva de 1 a 200 copias.");
 Require(!update.Checked||daily.Checked,"Activa el reinicio diario para actualizar ASA.");
 Require(!(save>0||daily.Checked)||RconOn(),"Guarda los ajustes en Servidor para preparar RCON.");
 if(!protect.Checked&&daily.Checked&&!Ask("¿Reiniciar incluso con jugadores conectados?"))return;
 if(keep<limit42&&!Ask("La próxima copia automática eliminará las copias Auto que superen "+keep+". ¿Continuar?"))return;
 string d=Core.Read(store42);foreach(var pair in new Dictionary<string,string>{{"Time",time},{"Save",save.ToString()},{"Keep",keep.ToString()},{"Empty",protect.Checked.ToString()},{"Update",update.Checked.ToString()},{"Recover",recover.Checked.ToString()}})d=Core.Set(d,"Ops",pair.Key,pair.Value);
 Core.Write(store42,d);Plan42(d);if(!recover42)back42=DateTime.MinValue;
 auto.Checked=m>0;interval.Text=(m>0?m:60).ToString();SaveSchedule42();
 nextLabel.Text="Próximo reinicio    /    "+(plan42==""?"Desactivado":due.ToString("dd/MM HH:mm"));line42.Text="Horario guardado. Los cambios ya están activos.";},true);
 B("Omitir próximo reinicio",303,416,255,()=>{Require(!busy&&plan42!="","No hay un reinicio pendiente.");launch42=launch42.AddDays(1);notice42=0;nextLabel.Text="En esta sesión    /    "+launch42.ToString("dd/MM HH:mm");});
 B("Cancelar recuperación",577,416,273,()=>{back42=DateTime.MinValue;line42.Text="Se canceló el reintento pendiente.";});}
 if(i==1){
 L("Últimas 24 horas",22,13,525,17,39);L("Solo ArkAscendedServer.exe   /   una muestra por minuto",24,56,835,10,35);
 var graphs=new List<Trend>();
 for(int k=0;k<3;k++){L(new[]{"CPU · %","RAM · GiB","FPS · registro ASA"}[k],24+291*k,95,268,10,27).Tag=k;
 var t=Put(new Trend(new[]{accent,Color.LightSkyBlue,Color.Orange}[k],""){BackColor=bg,Capacity=1440},24+291*k,126,276,113);t.Tag=k;graphs.Add(t);}
 var report=Log(24,258,856,207);report.Anchor|=AnchorStyles.Bottom|AnchorStyles.Right;
 Action draw=()=>{foreach(var t in graphs)t.Clear();var b=new StringBuilder("FECHA Y HORA      CPU %        RAM GiB      FPS\r\n");
 foreach(string row in points42.Where(Recent42)){var a=row.Split('\t');for(int j=0;j<3;j++){double v;if(double.TryParse(a[j+1],out v))graphs[j].Add(v);}
 b.Append(new DateTime(long.Parse(a[0]),DateTimeKind.Utc).ToLocalTime().ToString("dd/MM HH:mm")+"       "+a[1].PadRight(13)+a[2].PadRight(13)+a[3]+"\r\n");}
 report.Text=points42.Count==0?"Esperando muestras del servidor.":b.ToString();};
 B("Actualizar",711,14,170,draw);draw();}
 if(i==2){
 L("Archivo de copias",22,15,486,17,40);var table=List(22,80,858,257);table.Anchor|=AnchorStyles.Bottom|AnchorStyles.Right;
 var files=new List<string>();Action refresh=()=>{files.Clear();table.Items.Clear();
 foreach(string path42 in Storage532.Files(profile,dir).Concat(Storage532.Files(profile,dir,true)).OrderByDescending(x=>File.GetLastWriteTime(x))){
 var info=new FileInfo(path42);files.Add(path42);table.Items.Add(info.LastWriteTime.ToString("dd/MM/yyyy HH:mm")+"     /     "+(info.Length/1048576d).ToString("0.00")+" MiB     /     "+Map42(path42)+"     /     "+info.Name);}};
 B("Actualizar",701,15,177,refresh);refresh();
 var verify=B("Verificar selección",22,365,212,()=>{Require(table.SelectedIndex>=0,"Selecciona una copia.");string f=files[table.SelectedIndex];Work42(()=>Task.Run(()=>Verify42(f)));},true);
 var backup=B("Copiar solo INI",244,365,193,()=>Work42(async()=>{var f=await Task.Run(()=>ConfigBackup42());if(!table.IsDisposed)refresh();return "INI guardados en "+Path.GetFileName(f);}));
 var folder=B("Abrir carpeta",448,365,193,()=>Server43.Explore(dir));foreach(var c in new[]{verify,backup,folder})c.Anchor=AnchorStyles.Left|AnchorStyles.Bottom;
 L("Restaura el mundo desde Copias en el menú principal. Las copias de ajustes se guardan en la subcarpeta INI.",22,418,865,10,60).Anchor=AnchorStyles.Left|AnchorStyles.Bottom;}
 if(i==3)IntegrationD();
 if(i==4){
 L("Inventario de mods",22,13,605,17,41);L("Se compara el ID de archivo local con los archivos Windows Server publicados. Verifica las diferencias antes de actualizar.",22,63,862,10,56);
 var inventory=Log(22,128,862,330);inventory.Anchor|=AnchorStyles.Bottom|AnchorStyles.Right;
 B("Analizar mods",668,13,214,()=>{var ids=mods.Items.Cast<string>().ToArray();var names42=ids.ToDictionary(id=>id,id=>Title411(id));var active=ActiveIds().Split(',');string key=sessionKey;
 Work42(async()=>{string s=await Task.Run(()=>Inventory42(ids,active,key,names42));if(!inventory.IsDisposed)inventory.Text=s;if(s.Contains("Revisar versión"))EventD(9,"Posibles actualizaciones de mods. Consulta el inventario.");return "Análisis completado.";});},true);
 inventory.Text="Pulsa Analizar mods para medir el tamaño. Con clave API también se consultan versiones y dependencias.\r\n\r\n"+string.Join("\r\n",mods.Items.Cast<string>().Select(ModLabel));}
 if(i==5)Versions42();}
}
partial class Manager{
 void SaveSchedule42(){Core.Write(prefs,Core.Set(Core.Set(Core.Read(prefs),"Panel","Auto",auto.Checked.ToString()),"Panel","Minutes",interval.Text));Plan();}
 string ConfigBackup42(){
 Require(File.Exists(cfg),"Falta GameUserSettings.ini.");Directory.CreateDirectory(Path.Combine(dir,"INI"));string f=Path.Combine(dir,"INI","INI-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+".zip");
 try{using(var s=File.Open(f+".part",FileMode.CreateNew))using(var z=new ZipArchive(s,ZipArchiveMode.Create))
 foreach(var source in new[]{cfg,gi}.Where(File.Exists))using(var input=File.OpenRead(source))using(var output=z.CreateEntry(Path.GetFileName(source)).Open())input.CopyTo(output);
 Seal42(f+".part",f);return f;}finally{if(File.Exists(f+".part"))File.Delete(f+".part");}}
 internal static string Map42(string path){
 if(Path.GetFileName(path).StartsWith("INI-"))return "Solo INI";
 try{using(var s=File.OpenRead(path))using(var z=new ZipArchive(s,ZipArchiveMode.Read)){
 var found=z.Entries.FirstOrDefault(e=>e.Name.EndsWith(".ark",StringComparison.OrdinalIgnoreCase));return found==null?"Sin mapa identificado":Path.GetFileNameWithoutExtension(found.Name);}}catch{return "Revisar ZIP";}}
 static long Bytes42(string path){
 if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)return 0;
 return Directory.GetFiles(path).Sum(f=>new FileInfo(f).Length)+Directory.GetDirectories(path).Sum(Bytes42);}
 internal static string FileReport42(CfMod m,string local,string[] active){
 var target=(m.latestFiles??new File42[0]).Where(x=>x!=null&&Regex.IsMatch(x.fileName??"","(?i)windows[ _-]*server")).OrderByDescending(x=>x.fileDate).FirstOrDefault();
 if(target==null)return "Sin archivo Windows Server identificable";
 var deps=(target.dependencies??new Rel42[0]).Where(r=>r!=null&&r.relationType==3).Select(r=>r.modId.ToString()+(active.Contains(r.modId.ToString())?" activo":" falta en activos")).ToArray();
 return "Publicado "+target.id+"   /   "+(local==""?"Sin versión local confirmada":target.id.ToString()==local?"Coincide":"Revisar versión")+"\r\nRequisitos publicados   "+(deps.Length==0?"sin datos":string.Join(", ",deps));}
 string Inventory42(string[] ids,string[] active,string key,Dictionary<string,string> names42){
 var b=new StringBuilder();var remote=new Dictionary<string,CfMod>();
 if(key!="")for(int i=0;i<ids.Length;i+=25){
 try{foreach(var m in Decode41(Download41("https://api.curseforge.com/v1/mods",key,Payload411(ids.Skip(i).Take(25)))))remote[m.id.ToString()]=m;}
 catch(Exception ex){b.AppendLine(Explain411(ex));break;}}
 else b.AppendLine("Sin clave API · inventario local.");
 var paths=new[]{game+@"\ShooterGame\Binaries\Win64\ShooterGame\Mods\83374",game+@"\ShooterGame\Mods\83374",game+@"\ShooterGame\Saved\Mods\83374"}.Where(Directory.Exists).SelectMany(d=>Directory.GetDirectories(d)).ToArray();
 foreach(var id in ids){
 var list=paths.Where(d=>Regex.IsMatch(Path.GetFileName(d),"^"+id+@"(?:[_-]\d+)?$")).ToArray();
 string local=list.Length==1?Regex.Match(Path.GetFileName(list[0]),@"[_-](\d+)$").Groups[1].Value:"";
 b.AppendLine("\r\n"+id+"   "+(remote.ContainsKey(id)?CleanName(remote[id].name):names42[id])+"   /   "+(active.Contains(id)?"Activo":"Pausado"));
 b.AppendLine(list.Length==0?"Carpeta no identificada":(list.Sum(Bytes42)/1048576d).ToString("0.00")+" MiB   /   Archivo local "+(local==""?"sin confirmar":local));
 if(remote.ContainsKey(id))b.AppendLine(FileReport42(remote[id],local,active));}
 return ids.Length==0?"No hay mods en la lista.":b.ToString();}
 string BuildId42(){
 foreach(var folder in new[]{game,steam}){var m=Regex.Match(Core.Read(Path.Combine(folder,"steamapps","appmanifest_2430930.acf")),"\"buildid\"\\s+\"([0-9]+)\"",RegexOptions.IgnoreCase);if(m.Success)return m.Groups[1].Value;}
 return "";}
 void Versions42(){
 L("Centro de actualizaciones",22,16,836,17,44);
 var repo=Field("Repositorio oficial de GitHub · solo lectura",22,80,516);repo.Text=Update60.Default;repo.ReadOnly=true;
 var history=Log(22,174,856,273);history.Anchor|=AnchorStyles.Bottom|AnchorStyles.Right;
 var build=BuildId42();history.Text="ARK Manager 6.4.2   /   ASA · compilación local "+(build==""?"desconocida":build)+"\r\n\r\n6.4.2   CurseForge integrado y nombres compartidos.\r\n6.2   Gestión simultánea de mapas.\r\n6.1.5   Apagado simultáneo y clave administrativa opcionalmente compartida.\r\n6.1.4   Verificación del proceso y puertos únicos.\r\n6.1.3   RCON automático y comprobación previa.\r\n6.1.2   Puertos independientes e inicio simultáneo.\r\n6.1   Clúster bajo demanda y permisos de viaje.\r\n6.0.3   Repositorio fijo y opciones de cierre.\r\n6.0.2   Historial, inicio y notificaciones.\r\n6.0.1   Actualizaciones desde GitHub.\r\n6.0   Instalación por usuario y actualizaciones.\r\n5.9.5   Datos de usuario y recuperación del catálogo.\r\n5.9   Cancelación, diagnóstico, protección de copias y favoritos.\r\n5.8   Centro de descargas, bandeja y resumen renovado.\r\n5.3   Paneles, barra de título y menús personalizados.\r\n5.2   Ventana única WPF y menú de secciones.\r\n5.1   Duplicar servidor con mapa nuevo.\r\n4.3     Selector de servidores y rutas independientes.\r\n4.2     Horarios, recuperación, historial, Discord y verificación de copias.\r\n4.1.1   Detección de nombres y alias de mods.\r\n4.1     Catálogo, colecciones, herramientas e historial de jugadores.\r\n\r\nPara actualizar ASA usa Instalar / actualizar en Resumen con ASA detenido.";
 B("Consultar GitHub",553,98,162,()=>{
 var id=Update60.Default;
 Work42(async()=>{var data=await Task.Run(()=>Encoding.UTF8.GetString(Download41("https://api.github.com/repos/"+id+"/releases/latest","")));
 var tag=Regex.Match(data,"\"tag_name\"\\s*:\\s*\"([A-Za-z0-9_.-]+)\"").Groups[1].Value;Require(tag!="","Etiqueta no identificada.");if(!history.IsDisposed)history.AppendText("\r\nGitHub · última publicación "+tag);return "Versión publicada "+tag;});});
 B("Consultar ASA",728,98,151,()=>Work42(async()=>{
 Require(!Active("steamcmd"),"Espera a que termine SteamCMD.");
 var v=await Task.Run(()=>Steam42());string local=BuildId42();
 var text="Steam · rama pública "+v+"   /   "+(local==""?"Sin compilación local":local==v?"Al día":"Diferencia con la instalación local "+local);
 if(!history.IsDisposed)history.AppendText("\r\n"+text);return text;}));}
 internal static string Public42(string input){
 return Regex.Match(input,@"""branches""\s*\{(?:(?!""public"")[\s\S])*?""public""\s*\{[^}]*?""buildid""\s*""(\d+)""",RegexOptions.IgnoreCase,TimeSpan.FromSeconds(2)).Groups[1].Value;}
 string Steam42(){
 string cmd=steam+@"\steamcmd.exe";Require(File.Exists(cmd),"Falta SteamCMD.");
 using(var p=Process.Start(new ProcessStartInfo(cmd,"+login anonymous +app_info_update 1 +app_info_print 2430930 +quit"){WorkingDirectory=steam,UseShellExecute=false,RedirectStandardOutput=true,CreateNoWindow=true})){
 var output=p.StandardOutput.ReadToEndAsync();Require(p.WaitForExit(90000),"Consulta demorada. Comprueba si SteamCMD sigue activo.");
 Require(p.ExitCode==0&&output.Wait(5000),"SteamCMD no confirmó la consulta.");var v=Public42(output.Result);Feed54.Write(LogDir54,1,"[panel] Consulta de versión pública de ASA · "+(v==""?"sin datos":v));Require(v!="","SteamCMD no devolvió la compilación pública.");return v;}}
}
partial class Editor{
 void Compare42(){
 var v=Values4();
 using(var f=new Form{Icon=AppIcon42.MainIcon,Text="Crianza   /   Comparación",ClientSize=new Size(855,464),Font=Font,BackColor=bg,ForeColor=Color.White,StartPosition=FormStartPosition.CenterParent,MinimumSize=new Size(740,475)}){
 var table=new TextBox{Location=new Point(20,24),Size=new Size(812,242),Multiline=true,ReadOnly=true,Font=new Font("Consolas",10),ForeColor=mint,BackColor=panel,Anchor=AnchorStyles.Top|AnchorStyles.Right|AnchorStyles.Left|AnchorStyles.Bottom,ScrollBars=ScrollBars.Both,WordWrap=false};f.Controls.Add(table);
 var b=new StringBuilder("Especie          Adulto          Incubación      Impronta       Cuidados     Margen\r\n\r\n");
 for(int i=0;i<age.Length;i++){double grow=age[i]/v[0],first=v[2]*480,total=Math.Floor(grow/first+1e-9),per=total<1?0:Math.Min(100,100*v[3]/total),n=per==0?0:Math.Ceiling(100/per-1e-9);
 b.AppendLine(species[i].PadRight(17)+Duration(grow).PadRight(16)+Duration(egg[i]/v[1]).PadRight(16)+(per.ToString("0.##")+" %").PadRight(15)+(n==0?"—":n.ToString()).PadRight(13)+(first>=grow||n*first>=grow?"Sin margen":Duration(grow-n*first)));}
 table.Text=b.ToString()+"\r\nPrimer cuidado estimado en "+Duration(v[2]*480)+". Los multiplicadores se aplican a todas las especies.";
 var combo=new ComboBox{Left=20,Top=321,Width=310,Anchor=AnchorStyles.Left|AnchorStyles.Bottom};
 string folder=Path.Combine(profiles,"Crianza42");Directory.CreateDirectory(folder);combo.Items.AddRange(Directory.GetFiles(folder,"*.txt").Select(x=>Path.GetFileNameWithoutExtension(x)).ToArray());
 f.Controls.Add(combo);f.Controls.Add(new Label{Text="Perfil de crianza · escribe un nombre o selecciona uno guardado",Location=new Point(20,286),Width=671,Anchor=combo.Anchor});
 for(int i=0;i<2;i++){bool save=i==0;var btn=new Button{Text=save?"Guardar perfil":"Cargar y volver",BackColor=save?mint:box,ForeColor=save?bg:Color.White,FlatStyle=FlatStyle.Flat,Left=352+172*i,Top=313,Width=162,Height=42,Anchor=combo.Anchor};f.Controls.Add(btn);
 btn.Click+=(o,e)=>{try{string id=combo.Text.Trim();Need(Regex.IsMatch(id,@"^[\p{L}0-9 _-]{1,42}$"),"Revisa el nombre del perfil.");var path=Path.Combine(folder,id+".txt");
 if(save){if(File.Exists(path)&&MessageBox.Show("¿Reemplazar perfil?","Crianza",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;Core.Write(path,string.Join("|",v.Select(x=>Ini.N(x))));if(!combo.Items.Contains(id))combo.Items.Add(id);btn.Text="Guardado";}
 else{var a=Core.Read(path).Split('|');Need(a.Length==5,"Selecciona un perfil válido.");for(int j=0;j<5;j++)Ini.Number(a[j],j==4);for(int j=0;j<5;j++)inputs[j].Text=a[j];f.Close();}}catch(Exception ex){Alert(ex);}};}
 f.Controls.Add(new Label{Text="Al cargar un perfil, revisa los cinco valores y pulsa Aplicar al borrador.",Location=new Point(20,389),Size=new Size(680,50),Anchor=combo.Anchor});f.ShowDialog(this);}}
}
partial class Editor{
 internal static string ModSetting42(string source,string section,string key,string value){
 Need(Regex.IsMatch(section,@"\A[\p{L}\d_. /:-]{1,120}\z")&&Regex.IsMatch(key,@"\A[\p{L}\d_.-]{1,120}\z"),"Usa el nombre exacto de la sección sin corchetes y una clave sencilla.");
 Need(value!=""&&!Regex.IsMatch(value,@"[\r\n\x00]")&&Ini.Balanced(value),"Revisa el valor de una sola línea.");
 var rows=Ini.Rows(source);var hits=Ini.Find(rows,section,key);
 Need(hits.Count<2&&rows.Count(l=>Ini.Eq(l.Trim(),"["+section+"]"))<2,"Sección o clave repetida. Usa el editor completo.");
 Need(hits.Count==0||Ini.Balanced(Ini.Val(rows[hits[0]])),"Valor multilínea. Usa el editor completo.");
 return Ini.Change(source,section,key,value);}
 void Section42(int i){
 using(var f=new Form{Icon=AppIcon42.MainIcon,Text="Ajuste de mod   /   "+names[i],Font=Font,BackColor=panel,ForeColor=Color.White,ClientSize=new Size(625,312),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false}){
 var section=new ComboBox{Location=new Point(20,57),Width=580};section.Items.AddRange(Ini.Rows(Data(i)).Select(s=>s.Trim()).Where(s=>s.StartsWith("[")&&s.EndsWith("]")).Select(s=>s.Trim('[',']')).Distinct().ToArray());
 var key=new TextBox{Location=new Point(20,132),Width=270};var val=new TextBox{Location=new Point(313,132),Width=287};
 var btn=new Button{Text="Aplicar al borrador",BackColor=mint,ForeColor=bg,FlatStyle=FlatStyle.Flat,Location=new Point(364,249),Size=new Size(236,40)};
 var read=new Button{Text="Leer valor actual",BackColor=box,ForeColor=Color.White,FlatStyle=FlatStyle.Flat,Location=new Point(20,249),Size=new Size(228,40)};
 f.Controls.AddRange(new Control[]{section,key,val,btn,read,new Label{Text="Elige o escribe la sección que indica el autor del mod, sin corchetes.",Left=20,Top=20,Width=580},new Label{Text="Clave",Left=20,Top=101},new Label{Text="Valor",Left=313,Top=101},new Label{Text="Se creará la sección si falta. Leer valor actual puede mostrar claves privadas. Revisa los cambios con Comparar antes de guardar.",Left=20,Top=179,Width=575,Height=62}});
 read.Click+=(o,e)=>val.Text=Ini.Read(Data(i),section.Text.Trim(),key.Text.Trim());
 btn.Click+=(o,e)=>{try{raw[i].Text=ModSetting42(Data(i),section.Text.Trim(),key.Text.Trim(),val.Text.Trim());f.Close();Note("Ajuste de mod aplicado al borrador");}catch(Exception ex){Alert(ex);}};
 f.ShowDialog(this);}}
}
