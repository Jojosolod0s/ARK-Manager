using System;
using System.IO;
using System.Net;
using System.Linq;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Runtime.Serialization.Json;
using System.Collections.Generic;
using System.Drawing;
using Model52;

public sealed class CfData{public CfMod[] data{get;set;}}
public sealed class CfAuthor{public string name{get;set;}}
public sealed class CfLogo{public string thumbnailUrl{get;set;}}
public sealed class CfLinks{public string websiteUrl{get;set;}}
public class Rel42{public int modId{get;set;} public int relationType{get;set;}}
public class File42{public int id{get;set;}public string fileName{get;set;} public string fileDate{get;set;}public Rel42[] dependencies{get;set;}}
public sealed class CfMod{public File42[] latestFiles{get;set;}
 public int id{get;set;}public int gameId{get;set;}public string name{get;set;}public string summary{get;set;}
 public string dateModified{get;set;}public CfAuthor[] authors{get;set;}public CfLogo logo{get;set;}public CfLinks links{get;set;}
 public override string ToString(){return name+"   /   "+id;}}
partial class Manager {
 HashSet<string> disabled=new HashSet<string>();Dictionary<string,string> modNames=new Dictionary<string,string>{{"935408","Der Dino Finder"},{"947033","Awesome SpyGlass!"}};
 string ModOrder(){return string.Join(",",mods.Items.Cast<string>().Select(x=>(disabled.Contains(x)?"-":"")+x));}
 string ActiveIds(){return string.Join(",",mods.Items.Cast<string>().Where(x=>!disabled.Contains(x)));}
 internal static bool IsId41(string value){return Regex.IsMatch(value,@"\A[1-9][0-9]{0,11}\z");}
 void SetOrder(string input){
 var records=input.Split(new[]{','},StringSplitOptions.RemoveEmptyEntries);
 var ids=records.Select(x=>x.StartsWith("-")?x.Substring(1):x).ToArray();
 Require(ids.All(IsId41)&&ids.Distinct().Count()==ids.Length,"Hay ID de mods repetidos o inválidos.");
 disabled.Clear();mods.Items.Clear();
 foreach(var v in records){var id=v.TrimStart('-');if(v.StartsWith("-"))disabled.Add(id);mods.Items.Add(id);}mods.Invalidate();Resolve411();}
 void LoadModState(){string old=Meta("Mods");string savedOrder=Meta("Order41",old);
 if(string.Join(",",savedOrder.Split(',').Where(s=>!s.StartsWith("-")))!=old)savedOrder=old;
 var entries=savedOrder.Split(new[]{','},StringSplitOptions.RemoveEmptyEntries);
 var unique=new HashSet<string>();SetOrder(string.Join(",",entries.Where(x=>unique.Add(x.TrimStart('-')))));}
 void RemoveMod(){string id=(string)mods.SelectedItem;if(!Ask("¿Retirar "+id+" del borrador? Sus objetos pueden perderse al iniciar sin el mod."))return;disabled.Remove(id);mods.Items.Remove(id);Resolve411();}
 string ModLabel(string id){return (disabled.Contains(id)?"[Pausa]   ":"[Activo]   ")+Title411(id)+"    ·    "+id;}
 void SetupMods(){
 ReadNames(cacheFile,modNames);ReadNames(aliasFile,aliases);Share63();ReadShared63();
 B("Activar / pausar",516,356,200,()=>{Require(mods.SelectedIndex>=0,"Selecciona un mod.");string id=(string)mods.SelectedItem;if(!disabled.Add(id))disabled.Remove(id);mods.Invalidate();Pending41();});
 B("Catálogo y colecciones",247,493,210,()=>OpenHub(4));B("Ajustes de mods",470,493,246,Finder);
 Tip(mods,"Arrastra un mod para cambiar su orden. Solo los activos se envían a ASA. Guarda los ajustes con el servidor detenido.");
 }
 ListBox results;PictureBox photo;TextBox term,token41,about;ComboBox packages;string sessionKey="";
 string coll{get{return Path.Combine(local41,"Colecciones");}} const string cfRoot="https://www.curseforge.com/ark-survival-ascended/";
 static CfMod LocalMod(int id,string name,string slug,string summary){return new CfMod{id=id,name=name,gameId=83374,summary=summary,links=new CfLinks{websiteUrl=cfRoot+"mods/"+slug}};}
 static readonly CfMod[] builtin={LocalMod(935408,"Der Dino Finder","der-dino-finder","Busca criaturas desde el mapa. Ajustes disponibles en el panel."),LocalMod(947033,"Awesome SpyGlass!","awesomespyglass","Equipa el catalejo y mantén R para configurar el HUD o los permisos.")};
 void RefreshMods(){packages.Items.Clear();if(Directory.Exists(coll))foreach(var f in Directory.GetFiles(coll,"*.txt"))packages.Items.Add(Path.GetFileNameWithoutExtension(f));if(packages.Items.Count>0)packages.SelectedIndex=0;}
 void Collection(bool save){
 string name41=packages.Text.Trim();Require(Regex.IsMatch(name41,@"^[\p{L}0-9 _-]{1,45}$"),"Escribe un nombre para la colección.");string file=Path.Combine(coll,name41+".txt");
 if(save){if(File.Exists(file)&&!Ask("¿Reemplazar esta colección?"))return;Core.Write(file,ModOrder());RefreshMods();packages.Text=name41;Status41("Colección guardada con el orden y las pausas.");}
 else{Require(File.Exists(file),"Colección inexistente.");if(Ask("¿Sustituir la lista del borrador por esta colección?")){SetOrder(Core.Read(file));Status41("Colección aplicada al borrador. Guarda en Mods con ASA detenido.");}}}
 static byte[] Download41(string url,string key,string payload=null){
 var req=(HttpWebRequest)WebRequest.Create(url);req.Timeout=12000;req.ReadWriteTimeout=10000;req.AllowAutoRedirect=false;req.UserAgent="ARKManagerServer/5.1";
 if(key!="")req.Headers["x-api-key"]=key;
 if(payload!=null){byte[] body=Encoding.UTF8.GetBytes(payload);req.Method="POST";req.ContentType="application/json";req.ContentLength=body.Length;using(var post=req.GetRequestStream())post.Write(body,0,body.Length);}
 using(var res=(HttpWebResponse)req.GetResponse())using(var input=res.GetResponseStream())using(var mem=new MemoryStream()){
 if(res.StatusCode!=HttpStatusCode.OK)throw new IOException();byte[] buf=new byte[8192];int n;
 while((n=input.Read(buf,0,buf.Length))>0){if(mem.Length+n>4194304)throw new IOException();mem.Write(buf,0,n);}return mem.ToArray();}}
 internal static CfMod[] Decode41(byte[] bytes){using(var ms=new MemoryStream(bytes)){
 var d=(CfData)new DataContractJsonSerializer(typeof(CfData)).ReadObject(ms);return d.data.Where(m=>m.gameId==83374&&m.id>0).ToArray();}}
 async void SearchMods(bool selected){
 var target=results;var owner=hub;
 try{string query=term.Text.Trim(),key=token41.Text.Trim();UseKey411(key,false);
 if(selected){Require(mods.SelectedItem!=null,"Primero selecciona un mod en la lista principal.");query=(string)mods.SelectedItem;term.Text=query;}
 CfMod[] list;
 if(key==""){
  ReadShared63();
  list=builtin.Concat(modNames.Where(x=>!builtin.Any(b=>b.id.ToString()==x.Key)&&int.TryParse(x.Key,out _)).Select(x=>new CfMod{id=int.Parse(x.Key),gameId=83374,name=x.Value,summary="Nombre guardado. Abre CurseForge para ver la ficha."}))
  .Where(x=>x.name.IndexOf(query,StringComparison.OrdinalIgnoreCase)>=0||x.id.ToString()==query).Take(100).ToArray();
  if(list.Length==0&&!selected){Forge63(query);return;}
 }
 else{
 Status41("Consultando CurseForge…");
 string url="https://api.curseforge.com/v1/mods/search?gameId=83374&pageSize=30&"+(IsId41(query)?"modIds="+Uri.EscapeDataString("["+query+"]"):"searchFilter="+Uri.EscapeDataString(query));
 list=await Task.Run(()=>{if(!IsId41(query))return Decode41(Download41(url,key));
 byte[] body=Download41("https://api.curseforge.com/v1/mods/"+query,key);
 using(var ms=new MemoryStream(body)){var item=((CfSingle)new DataContractJsonSerializer(typeof(CfSingle)).ReadObject(ms)).data;return item!=null&&item.gameId==83374?new[]{item}:new CfMod[0];}});
 }
 if(owner!=hub||target.IsDisposed||sessionKey!=key)return;
 target.Items.Clear();target.Items.AddRange(list);about.Text="";if(photo.Image!=null){photo.Image.Dispose();photo.Image=null;}
 foreach(var item in list)modNames[item.id.ToString()]=Regex.Replace(item.name,@"[\t\r\n]"," ");
 if(key!=""){WriteNames(cacheFile,modNames);Share63();}
 mods.Invalidate();if(list.Length>0)target.SelectedIndex=0;else about.Text="Sin coincidencias. Revisa el ID o usa la web.";
 Status41(key==""?"Resultados locales. Pulsa CurseForge para buscar en la web sin clave.":"Resultados de CurseForge: "+list.Length+". La fecha corresponde al proyecto.");}
 catch(Exception ex){if(hub==owner&&!owner.IsDisposed)Status41(ex is WebException?"Consulta fallida. Revisa Internet, permisos y clave API.":ex.Message);}}
 async void ModInfo(){
 var m=results.SelectedItem as CfMod;if(m==null)return;
 var pic=photo;var box41=results;if(pic.Image!=null){pic.Image.Dispose();pic.Image=null;}
 string when=m.dateModified??"",prev=Config41("Fecha"+m.id);
 about.Text=m.name+"   /   "+m.id+"\r\n"+(m.authors==null?"Catálogo local":string.Join(", ",m.authors.Select(a=>a.name)))+"\r\n"+(when==""?"":("Última modificación "+when.Split('T')[0]+(prev!=""&&prev!=when?" · Cambió desde tu consulta":"")+"\r\n"))+m.summary;
 try{if(when!="")Keep("Fecha"+m.id,when);
 if(m.logo==null)return;Uri u=new Uri(m.logo.thumbnailUrl);if(u.Scheme!="https"||!u.Host.EndsWith(".forgecdn.net",StringComparison.OrdinalIgnoreCase))return;
 var bytes=await Task.Run(()=>Download41(u.AbsoluteUri,""));if(box41.IsDisposed||box41.SelectedItem!=m)return;
 using(var s=new MemoryStream(bytes))using(var img=Image.FromStream(s))pic.Image=new Bitmap(img,120,120);Details55.Store(m.id.ToString(),bytes);}catch{}}
 void ModsArea(){
 L("Catálogo y colecciones",20,14,263,14,35);
 B("Solicitar clave",315,9,132,()=>Bridge.Link(formUrl));
 L("Clave API opcional   /   guardar en Operaciones",467,18,445,10,30);
 term=T(20,65,284);Tip(term,"Busca por nombre o por ID. Con clave se consulta CurseForge.");B("Buscar",315,58,132,()=>SearchMods(false),true);
 token41=T(467,65,191);token41.UseSystemPasswordChar=true;token41.Text=sessionKey;Tip(token41,"Pega tu clave de CurseForge y pulsa Sincronizar. Para borrar una clave guardada usa Operaciones.");
 B("Sincronizar",667,58,112,()=>{UseKey411(token41.Text,true);if(mods.Items.Count==0)Status41(sessionKey==""?"Sin clave activa.":"Clave en memoria. Añade un mod o pulsa Buscar para probarla.");},true);
 B("CurseForge",785,58,125,()=>Forge63(term.Text.Trim()));
 results=List(20,118,427,151);results.Anchor|=AnchorStyles.Bottom;results.SelectedIndexChanged+=(o,e)=>ModInfo();
 photo=Put(new PictureBox{BackColor=bg,SizeMode=PictureBoxSizeMode.Zoom},467,118,106,106);about=Grow(Log(584,118,326,151),true);
 End(B("Añadir al borrador",20,285,197,()=>{var item=results.SelectedItem as CfMod;Require(item!=null,"Selecciona un mod.");Require(!mods.Items.Contains(item.id.ToString()),"El mod ya está en la lista.");mod.Text=item.id.ToString();AddMod();Status41("Añadido al borrador. Guarda los ajustes en Mods.");},true));
 End(B("Consultar ID activo",227,285,219,()=>SearchMods(true)));
 End(B("Página del mod",467,285,207,()=>{var m=results.SelectedItem as CfMod;Require(m!=null&&m.links!=null&&m.links.websiteUrl!=null&&m.links.websiteUrl.StartsWith(cfRoot,StringComparison.Ordinal),"Página no disponible.");Bridge.Link(m.links.websiteUrl);}));
 End(B("Ajustes de mods",687,285,223,Finder));
 End(L("Colección local   /   escribe un nombre o selecciona uno existente",20,340,878,10,26));
 packages=End(Pick(20,376,427));packages.DropDownStyle=ComboBoxStyle.DropDown;
 End(B("Guardar lista actual",467,369,207,()=>Collection(true)));End(B("Cargar en borrador",687,369,223,()=>Collection(false)));
 results.Items.AddRange(builtin);results.SelectedIndex=0;}
 void Finder(){
 Require(!busy,"Espera a que finalice la operación.");
 var prior=current;using(var f=new Form{Icon=AppIcon42.MainIcon,Text="Configuración de mods   /   6.3.2",BackColor=bg,ForeColor=Color.White,Font=Font,StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(760,554),FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false}){
 current=new Panel{Dock=DockStyle.Fill,BackColor=panel};f.Controls.Add(current);try{
 L("Der Dino Finder   /   935408",19,15,700,15,37);L("GameUserSettings.ini    •    [DerDinoFinder]    •    Cambios con ASA detenido",19,60,710);
 string s=Core.Read(cfg);string[] ks={"MarkerLimit","ScanCooldown","ScanRange","UnlockLevel","IsAdminOnly","RestrictAdmins","DisableLevelFilter","DisableGenderFilter","DisableAgeFilter","DisableLevelOnMap","DisableDinoStats","DisableTracking"};
 string[] titles={"Marcadores por búsqueda","Espera entre búsquedas (s)","Alcance (m) · −1 sin límite","Nivel mínimo de acceso","Solo administradores","Aplicar límites a admins","Desactivar filtro de nivel","Desactivar filtro de sexo","Desactivar filtro de edad","Ocultar nivel en el mapa","Ocultar estadísticas","Desactivar seguimiento"};
 string[] defaults={"20","0","-1","0","False","True","False","False","False","False","False","False"};
 Control[] fields=new Control[ks.Length];Action<bool> populate=reset=>{for(int i=0;i<ks.Length;i++){var val=reset?defaults[i]:Ini.Read(s,"DerDinoFinder",ks[i],defaults[i]);if(i<4)fields[i].Text=val;else ((CheckBox)fields[i]).Checked=Ini.Eq(val,"True");}};
 for(int i=0;i<ks.Length;i++){int x=20+i%2*367,y=100+i/2*44;if(i<4){L(titles[i],x,y,229,10,27);fields[i]=T(x+236,y,104);}else fields[i]=Check(titles[i],x,y,339);Tip(fields[i],new[]{"Aumenta la cantidad de marcadores por búsqueda. Se reparte entre especies.","Más segundos obligan a esperar más para volver a buscar.","Introduce metros o −1 para eliminar el límite de distancia.","Los jugadores de nivel inferior no podrán usar el buscador.","Limita el acceso al personal administrador.","Si se desmarca, los administradores ignoran los límites del buscador.","Impide elegir un intervalo de niveles.","Impide filtrar por sexo.","Impide filtrar por edad.","Los marcadores dejan de mostrar el nivel.","Oculta los atributos de la criatura en los resultados.","El marcador queda fijo aunque la criatura se mueva."}[i]+"\r\n"+ks[i]+"  ·  Valor original "+defaults[i]);}
 populate(false);B("Valores originales",20,370,205,()=>populate(true));
 B("Guardar Der Dino Finder",239,370,271,()=>{Idle();string candidate=s;
 for(int i=0;i<ks.Length;i++){string value=i<4?ValidInt(fields[i].Text,i==0?1:i==2?-1:0,int.MaxValue).ToString():((CheckBox)fields[i]).Checked.ToString();candidate=Ini.Change(candidate,"DerDinoFinder",ks[i],value);}
 Require(!busy,"Espera al cierre de la operación.");if(!Ask("¿Guardar la sección DerDinoFinder en GameUserSettings.ini con una copia previa?"))return;
 string existingGame=Core.Read(gi);Ini.Save(new[]{cfg,gi},new[]{s,existingGame},new[]{candidate,existingGame},root+@"\HistorialINI",Idle);Note("Der Dino Finder guardado. Se aplicará en el próximo inicio.");f.Close();},true);
 L("Awesome SpyGlass!   /   947033",20,430,700,13,34).ForeColor=accent;
 L("Equipa el catalejo y mantén R para abrir los ajustes del HUD y los permisos de administrador dentro de ASA.",20,474,713,10,69);
 }finally{current=prior;}f.ShowDialog(hub!=null&&!hub.IsDisposed?hub:this);}}
}
public sealed class CfSingle{public CfMod data{get;set;}}
