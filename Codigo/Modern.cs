using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Drawing;
using System.Diagnostics;
using Model52;
using System.Text.RegularExpressions;

partial class Manager {internal void Section50(int n){if(n==-1)BeginInvoke(new Action(()=>Job(()=>Stop(false))));else if(n>=10)BeginInvoke(new Action(()=>{if(n>=20){try{if(!IsDisposed)Route57(n);}catch(Exception ex){Fail(ex);}}else if(n==10)Open42();else if(n==11)OpenEditor();else if(n==12)OpenHub(0);else OpenEditorTab(4);}));else ShowPage(n);}}
internal static class Net50 {
 internal static bool Local(IPAddress ip){
 byte[] a=ip.GetAddressBytes();return a.Length==4&&(a[0]==10||a[0]==172&&a[1]>=16&&a[1]<=31||a[0]==192&&a[1]==168);}
 internal static string Endpoint(string host,int port)=>host+":"+port;
 internal static string[] Lan(int port=7777){
 try{return NetworkInterface.GetAllNetworkInterfaces().Where(x=>x.OperationalStatus==OperationalStatus.Up&&x.NetworkInterfaceType!=NetworkInterfaceType.Loopback)
 .SelectMany(x=>x.GetIPProperties().UnicastAddresses).Where(x=>Local(x.Address)).Select(x=>Endpoint(x.Address.ToString(),port)).Distinct().ToArray();}
 catch{return new string[0];}}
 internal static string Public(string s){
 var m=Regex.Match(s,@"\A[a-zA-Z0-9][a-zA-Z0-9.-]*:([0-9]{1,5})\z");
 if(!m.Success||int.Parse(m.Groups[1].Value)<1||int.Parse(m.Groups[1].Value)>65535)throw new IOException("Escribe el dominio o IP de Playit con su puerto.");
 return s;}
 internal static string Address(Server43 p){return p==null?"":Core.Get(Core.Read(Path.Combine(p.Root,"Manager2.ini")),"Panel","Address",Core.Read(Path.Combine(p.Root,"direccion.txt")).Trim());}
 internal static string CopyLan(Form parent,int port){
 var ips=Lan(port);if(ips.Length==0)throw new IOException("No se detectó una IPv4 privada. Comprueba Wi-Fi o Ethernet.");
 string a=ips[0];if(ips.Length>1)using(var f=new Form{Text="Selecciona la IP de la red de tus jugadores",StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(440,145),BackColor=parent.BackColor,Font=parent.Font}){
 var c=new ComboBox{Left=20,Top=22,Width=400,DropDownStyle=ComboBoxStyle.DropDownList};c.Items.AddRange(ips);c.SelectedIndex=0;f.Controls.Add(c);
 var ok=new Button{Text="Copiar LAN",Left=240,Top=77,Width=180,Height=38,DialogResult=DialogResult.OK,BackColor=Color.DeepSkyBlue,FlatStyle=FlatStyle.Flat};f.Controls.Add(ok);f.AcceptButton=ok;
 if(f.ShowDialog(parent)!=DialogResult.OK)return "Selección cancelada.";a=c.Text;}
 Clipboard.SetText("open "+a);return "Comando LAN copiado   /   "+a;}
}
partial class Servers43 {
 static readonly string[] Titles={"The Island","The Center","Scorched Earth","Aberration","Extinction","Ragnarok","Astraeos","Valguero"};
 static int Index50(string map){return Array.FindIndex(Server43.Maps,s=>Server43.Same(s,map));}
 static string Nice(string map){int i=Index50(map);return i<0?map:Titles[i];}
 Panel shelf,network,side,top;
 ComboBox combo;Button gridButton,rowButton;Label state,health,head;
 bool rows,building;string fingerprint="";
 static void EmptyControls(Control p){while(p.Controls.Count>0)p.Controls[0].Dispose();}
 Panel Area(Control parent,int x,int y,int w,int h,Color color){
 var p=new Panel{Bounds=new Rectangle(x,y,w,h),BackColor=color};parent.Controls.Add(p);return p;}
 Button Btn(Control p,string t,int x,int y,int w,Action a,bool primary=false){
 var b=ActionButton(p,t,x,y,w,a,primary);b.Height=35;b.Font=new Font("Segoe UI",9);return b;}
 Label Txt(Control p,string t,int x,int y,int w,int h,int size,Color c){
 var l=Caption(p,t,x,y,w,h,size,c);l.TextAlign=ContentAlignment.MiddleLeft;l.UseMnemonic=false;return l;}
 void Setup50(){
 AutoScaleMode=AutoScaleMode.None;StartPosition=FormStartPosition.CenterScreen;MinimumSize=new Size(940,650);
 ClientSize=new Size(Math.Min(1240,Screen.PrimaryScreen.WorkingArea.Width-34),Math.Min(786,Screen.PrimaryScreen.WorkingArea.Height-65));
 BackColor=Color.FromArgb(36,37,42);DoubleBuffered=true;
 list=new ListBox{Visible=false};Controls.Add(list);list.SelectedIndexChanged+=(a,e)=>{if(!building)Display();};
 side=Area(this,0,0,188,Height,navy);Txt(side,"ARK Manager",16,12,168,36,15,Color.White);
 Txt(side,"Centro de control   /   6.4.2",17,48,164,25,9,mint);
 Txt(side,"ADMINISTRACIÓN",16,88,160,23,8,dim);
 Btn(side,"Gestión de servidores",10,118,168,()=>{rows=false;Display();}).ForeColor=mint;
 enter=Btn(side,"Resumen del servidor",10,159,168,()=>Open(false));
 Btn(side,"Local y Playit.gg",10,200,168,()=>Open(false,7));
 Btn(side,"Crear servidor",10,241,168,CreateMenu,true);
 Txt(side,"PERFIL SELECCIONADO",16,297,161,22,8,dim);
 Btn(side,"Opciones del perfil",10,328,168,()=>More(null));
 Btn(side,"Abrir carpeta",10,369,168,()=>Server43.Explore(Pick().Root));
 health=Txt(side,"",16,430,160,124,9,dim);
 top=Area(this,208,14,980,144,panel);
 combo=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Bounds=new Rectangle(15,14,194,28)};top.Controls.Add(combo);
 combo.SelectedIndexChanged+=(a,e)=>{if(!building&&combo.SelectedIndex>=0)list.SelectedIndex=combo.SelectedIndex;};
 state=Txt(top,"",224,10,520,32,9,mint);
 head=Txt(top,"Gestión de servidores",15,47,630,41,17,Color.White);
 gridButton=Btn(top,"Tarjetas",15,96,92,()=>{rows=false;Display();});
 rowButton=Btn(top,"Lista",112,96,74,()=>{rows=true;Display();});
 Btn(top,"Vincular existente",197,96,149,()=>Add(true));
 Btn(top,"Duplicar servidor",357,96,164,DuplicateServer);
 var newButton=Btn(top,"+ Crear servidor",810,96,153,CreateMenu,true);newButton.Anchor=AnchorStyles.Top|AnchorStyles.Right;
 shelf=Area(this,208,174,980,260,BackColor);shelf.AutoScroll=true;
 network=Area(this,208,450,980,180,panel);
 feedback=Txt(this,"Cada servidor tiene su propio ASA. En Clúster puedes iniciar otro mapa para viajar.",206,642,900,42,9,dim);
 Resize+=(a,e)=>{if(WindowState!=FormWindowState.Minimized)Display();};
 FormClosing+=(o,e)=>{if(copying)e.Cancel=true;};
 var timer=new Timer{Interval=4500};timer.Tick+=(o,e)=>{if(Visible&&!copying&&Enabled&&fingerprint!=Stamp())Display();};timer.Start();FormClosed+=(a,e)=>timer.Dispose();}
 string Stamp(){var all=Process.GetProcessesByName("ArkAscendedServer");try{return (all.Length>0)+"|"+Running("steamcmd")+"|"+(Running("playitd")||Running("playit")||Running("playit-gg"))+"|"+string.Join(",",all.Select(a=>a.Id).OrderBy(i=>i));}finally{foreach(var a in all)a.Dispose();}}
 void PopupAt622(System.Windows.FrameworkElement anchor,params object[] args){
 var m=new ContextMenuStrip{BackColor=panel,ForeColor=Color.White,Font=Font,ShowImageMargin=false};
 for(int i=0;i<args.Length;i+=2){Action fn=(Action)args[i+1];m.Items.Add((string)args[i],null,(o,e)=>{try{fn();}catch(Exception ex){Warn(ex.Message);}});}
 m.Closed+=(o,e)=>BeginInvoke(new Action(()=>m.Dispose()));if(anchor==null)m.Show();else m.ShowAt(anchor);}
 void CreateMenu()=>CreateMenu(null);
 void CreateMenu(System.Windows.FrameworkElement anchor){PopupAt622(anchor,"Duplicar instalación",(Action)(()=>DuplicateServer()),"Nuevo con SteamCMD",(Action)(()=>Add(false)),"Vincular existente",(Action)(()=>Add(true)));}
 void More(System.Windows.FrameworkElement anchor){Pick();PopupAt622(anchor,"Renombrar",(Action)RenameProfile,"Cambiar ruta",(Action)(()=>Change(false)),"Copiar a…",(Action)(()=>Change(true)),"Duplicar servidor",(Action)(()=>DuplicateServer()),"Desvincular",(Action)Unlink,"Eliminar servidor",(Action)(()=>Remove571(Pick())));}
 bool Live50(Server43 s){
 try{if(s.ActiveKey!=s.Key)return false;
 foreach(var p in Process.GetProcessesByName("ArkAscendedServer"))using(p)if(Server43.Same(p.MainModule.FileName,s.Exe))return true;}catch{}return false;}
 void Display(){
 if(building||shelf==null||IsDisposed)return;building=true;SuspendLayout();shelf.SuspendLayout();
 try{
 int w=ClientSize.Width-228,h=ClientSize.Height;
 side.Height=h;top.Width=w;state.Width=w-238;head.Width=w-30;
 shelf.SetBounds(208,174,w,h-424);network.SetBounds(208,h-236,w,182);feedback.SetBounds(208,h-51,w,48);
 combo.Items.Clear();foreach(var v in profiles)combo.Items.Add(v.Name);combo.SelectedIndex=list.SelectedIndex;
 var p=Chosen;enter.Enabled=p!=null&&Directory.Exists(p.Root);
 fingerprint=Stamp();var flags=fingerprint.Split('|');bool live=flags[0]=="True",busy=flags[1]=="True",agent=flags[2]=="True";
 state.Text=(live?"ASA activo":busy?"SteamCMD activo":"ASA detenido")+"     /     UDP "+Cluster61.Udp(p)+"     /     "+(agent?"Agente Playit detectado":"Playit sin detectar");
 health.Top=h-145;health.Text="ESTADO DEL EQUIPO\r\n\r\n"+(live?"ASA en ejecución":"ASA detenido")+"\r\n"+(agent?"Proceso Playit activo":"Playit sin detectar")+"\r\nRCON local";
 head.Text="Gestión de servidores    /    "+profiles.Count;
 gridButton.ForeColor=rows?dim:mint;rowButton.ForeColor=rows?mint:dim;
 int scroll=-shelf.AutoScrollPosition.Y;shelf.AutoScrollPosition=Point.Empty;EmptyControls(shelf);EmptyControls(network);
 int cols=rows?1:Math.Max(2,Math.Min(5,(w+4)/305)),height=rows?98:234;
 int cw=(w-22-(cols-1)*12)/cols;
 if(profiles.Count==0){Txt(shelf,"Ningún servidor registrado",24,14,w-50,46,17,Color.White);Btn(shelf,"Vincular instalación",24,74,192,()=>Add(true));Btn(shelf,"Instalar servidor",230,74,190,()=>Add(false),true);}
 for(int i=0;i<profiles.Count;i++){
 int n=i;var s=profiles[i];bool isLive=live&&Live50(s);
 var card=Area(shelf,i%cols*(cw+12),i/cols*(height+12),cw,height,s==p?mint:box);
 var body=Area(card,1,1,cw-2,height-2,panel);
 string map=MapName(s);int idx=Index50(map);int aw=rows?188:cw-2;
 var picture=Area(body,0,0,aw,rows?96:99,navy);picture.Cursor=Cursors.Hand;
 picture.Click+=(o,e)=>Select50(n);
 int x=rows?203:12,y=rows?6:102,width=cw-x-15;
 var title=Txt(body,s.Name,x,y,width,27,11,Color.White);title.Click+=(o,e)=>Select50(n);
 string mods="";try{mods="    /    "+Core.Get(Core.Read(Path.Combine(s.Saved,"Manager2.ini")),"ASA","Mods").Split(new[]{','},StringSplitOptions.RemoveEmptyEntries).Length+" mods";}catch{}
 var desc=Txt(body,Status44(s)+mods,x,y+27,width,24,9,dim);desc.Click+=(o,e)=>Select50(n);
 int by=rows?56:183,bw=(width-8)/2;
 Btn(body,s.Legacy?"Separar ASA":"Administrar",x,by,bw,()=>{Select50(n);Open(false);});
 if(s.Legacy)Btn(body,"Ver origen",x+bw+8,by,bw,()=>Server43.Explore(s.Root));else if(isLive)Btn(body,"Detener",x+bw+8,by,bw,()=>{Select50(n);HomeStop615(s);}).ForeColor=Color.LightSalmon;
 else Btn(body,File.Exists(s.Exe)?"Iniciar":"Configurar",x+bw+8,by,bw,()=>{Select50(n);Open(File.Exists(s.Exe));},true).Enabled=!busy;
 if(!rows){
 string mode="";try{string config=Core.Read(Path.Combine(s.Saved,"Config","WindowsServer","GameUserSettings.ini"));string meta=Core.Read(Path.Combine(s.Saved,"Manager2.ini"));
 if(config!="")mode=(Core.Get(config,"ServerSettings","ServerPVE","True").Equals("True",StringComparison.OrdinalIgnoreCase)?"PvE":"PvP")+"    /    "+Core.Get(meta,"ASA","Slots","4")+" plazas    /    ";
 if(Manager.SteamOnly42(meta))mode+="Steam    /    ";}catch{}
 Txt(body,mode+"UDP "+Cluster61.Udp(s),x,155,width,21,9,mint);}}
 DrawConnections(p,w);
 shelf.ResumeLayout();shelf.AutoScrollPosition=new Point(0,scroll);
 }finally{shelf.ResumeLayout();ResumeLayout();building=false;}}
 void Select50(int n){if(list.SelectedIndex!=n)list.SelectedIndex=n;}
 void DrawConnections(Server43 p,int w){
 string a="";try{a=Net50.Address(p);}catch{}
 bool other=Running("ArkAscendedServer")&&p!=null&&!Live50(p);int port=Cluster61.Udp(p);var lan=Net50.Lan(port);int span=(w-48)/3;
 Txt(network,"Cómo entrar al servidor   /   "+(p==null?"Sin selección":p.Name+(other?"   ·   Otro servidor está activo":"")),15,7,w-30,36,13,Color.White);
 for(int i=0;i<3;i++){int n=i;var block=Area(network,13+i*(span+10),48,span,120,navy);
 Txt(block,new[]{"Este PC","Otro equipo en tu red","Amigos por Playit.gg"}[n],10,4,span-20,27,10,n==2?mint:Color.White);
 Txt(block,n==0?Net50.Endpoint("127.0.0.1",port):n==1?(lan.Length==0?"Sin IPv4 privada":lan.Length==1?lan[0]:"Seleccionar interfaz"):a==""?"Dirección pendiente":a,10,33,span-20,39,9,dim);
 Btn(block,new[]{"Copiar local","Copiar LAN",a==""?"Configurar Playit":"Copiar para amigos"}[i],9,75,span-18,()=>{
 if(n==1){feedback.Text=Net50.CopyLan(this,port);return;}
 if(n==2&&a==""){Open(false,7);return;}
 Clipboard.SetText("open "+(n==0?Net50.Endpoint("127.0.0.1",port):Net50.Public(a)));feedback.Text="Comando copiado sin contraseña. El acceso externo depende del túnel y del servidor activo.";},n==2).Enabled=p!=null;}}
 sealed class CloneSpec{public Ports612 ports;public Server43 destination;public string map,address;public bool mods,settings;}
 static void SaveNetwork(CloneSpec spec){
 var file=Path.Combine(spec.destination.Root,"Manager2.ini");
 if(File.Exists(file))throw new IOException("Ya existe una configuración local en el destino.");
 spec.ports.Save(spec.destination);Core.Write(file,"[Panel]\r\nAddress="+spec.address+"\r\nPlay="+(spec.address!="")+"\r\nAuto=False\r\nMinutes=60\r\n");}
 void Fresh50(string path){
 Server43.Empty(path);var s=CloneForm(null,path);if(s==null)return;Server43.Empty(path);
 Core.Write(Path.Combine(s.destination.Saved,"Manager2.ini"),Manager.Metadata42(s.map,4,"","",false));
 SaveNetwork(s);Commit(null,s.destination);feedback.Text="Perfil preparado. Abre Administrar y pulsa Instalar / actualizar ASA."; }
 CloneSpec CloneForm(Server43 source,string target){
 return Wizard51(source,target);}
}
