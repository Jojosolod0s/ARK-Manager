// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Linq;
using System.IO;
using System.Drawing;
using Model52;
using System.Collections.Generic;
using System.Text.RegularExpressions;

partial class Manager {
 // grupo | título | comando o identificador | descripción | ejemplo | canal
 static readonly string[] library={
 "Servidor|Jugadores en línea|ListPlayers|Consulta nombres e identificadores de los conectados.||R",
 "Servidor|Guardar mundo|SaveWorld|Solicita un guardado del mundo.||R",
 "Servidor|Anuncio|Broadcast|Muestra un mensaje global. Escribe el texto en el parámetro.|Reinicio en 5 minutos|R",
 "Servidor|Chat global|ServerChat|Escribe como servidor en el chat de todos.|Bienvenidos|R",
 "Servidor|Últimos eventos|GetGameLog|Requiere el registro del juego activado.||R",
 "Mundo|Hora del día|SetTimeOfDay|Afecta al mapa completo. Usa HH:MM:SS.|08:00:00",
 "Mundo|Velocidad global|Slomo|Afecta a todos. Usa 1 para volver a velocidad normal.|1",
 "Mundo|Iniciar lluvia|CE start_rain|Clima de The Island. Depende del mapa.",
 "Mundo|Detener lluvia|CE stop_rain|Termina la lluvia en mapas compatibles.",
 "Mundo|Renovar fauna|DestroyWildDinos|Elimina todas las criaturas salvajes, incluidas las que estás domesticando. Desde Dificultad puedes crear una copia previa.",
 "Jugador|Experiencia personal|AddExperience|Experiencia en puntos, origen y reparto. Desmonta antes de usar.|1000 0 1",
 "Jugador|Volar|Fly|Activa vuelo para tu personaje. Para volver usa Walk.",
 "Jugador|Caminar|Walk|Recupera el movimiento normal. Úsalo cerca del suelo.",
 "Jugador|Desplazarte al objetivo|Teleport|Te mueve al punto al que apuntas.",
 "Jugador|Coordenadas|SetPlayerPos|Introduce X Y Z en unidades del mundo. Comprueba la altura.|0 0 30000",
 "Crianza|Calidad de impronta|SetImprintQuality|Apunta a una cría o adulto de crianza. 0 quita la impronta y 1 da el 100 %.|1",
 "Crianza|Edad de la cría|SetBabyAge|Apunta a la cría. 0 es recién nacida y 1 es adulta.|0.5",
 "Crianza|Asignar impronta|SetImprintedPlayer|Apunta al dinosaurio. Sustituye el nombre y el ID de superviviente.|Nombre 123456789",
 "Criaturas|Domar objetivo|DoTame|Apunta a un animal domesticable.",
 "Criaturas|Dar experiencia|GiveExpToTarget|Apunta al objetivo que debe recibir la experiencia.|1000 0 1",
 "Tribus|Unirse a tribu|ForceJoinTribe|Apunta a un miembro o estructura. Puede cambiar tu acceso a tu tribu anterior.",
 "Tribus|Ser administrador de tribu|MakeTribeAdmin|Modifica tus permisos en la tribu actual.",
 "Tribus|Asumir propiedad|MakeTribeFounder|Cambia al propietario de tu tribu actual.",
 "Construcción|Tomar estructuras|TakeAllStructure|Transfiere las estructuras de la tribu señalada. Revisa el objetivo y crea una copia antes.",
 "Construcción|Tomar propiedad|GiveToMe|Transfiere el objeto o criatura a la que apuntas."};
 static readonly string[] beasts={
 "The Island|Rex|Rex/Rex","The Island|Raptor|Raptor/Raptor","The Island|Argentavis|Argentavis/Argent","The Island|Castoroides|Beaver/Beaver","The Island|Ankylosaurus|Ankylo/Ankylo","The Island|Dodo|Dodo/Dodo","The Island|Doedicurus|Doedicurus/Doed","The Island|Giganotosaurus|Giganotosaurus/Gigant","The Island|Therizinosaurus|Therizinosaurus/Therizino","The Island|Pteranodon|Ptero/Ptero","The Island|Spinosaurus|Spino/Spino","The Island|Triceratops|Trike/Trike","The Island|Stegosaurus|Stego/Stego","The Island|Brontosaurus|Sauropod/Sauropod","The Island|Megalodon|Megalodon/Megalodon","The Island|Carnotaurus|Carno/Carno","The Island|Parasaur|Para/Para","The Island|Baryonyx|Baryonyx/Baryonyx","The Island|Thylacoleo|Thylacoleo/Thylacoleo","The Island|Yutyrannus|Yutyrannus/Yutyrannus","The Island|Direwolf|Direwolf/Direwolf","The Island|Mammoth|Mammoth/Mammoth","The Island|Otter|Otter/Otter","The Island|Sabertooth|Saber/Saber","The Island|Moschops|Moschops/Moschops",
 "Scorched Earth|Morellatops|@ScorchedEarth/Dinos/Camelsaurus/Camelsaurus","Scorched Earth|Lymantria|@ScorchedEarth/Dinos/Moth/Moth","Scorched Earth|Thorny Dragon|@ScorchedEarth/Dinos/SpineyLizard/SpineyLizard","Aberration|Ravager|@Aberration/Dinos/CaveWolf/CaveWolf","Aberration|Bulbdog|@Aberration/Dinos/LanternPug/LanternPug","Aberration|Rock Drake|@Aberration/Dinos/RockDrake/RockDrake"};
 static readonly string[] items={
 "Recursos|Pasta de cemento|Resource_ChitinPaste","Recursos|Metal|Resource_Metal","Recursos|Lingote de metal|Resource_MetalIngot","Recursos|Madera|Resource_Wood","Recursos|Piedra|Resource_Stone","Recursos|Fibra|Resource_Fibers","Recursos|Sílex|Resource_Flint","Recursos|Cristal|Resource_Crystal","Recursos|Piel|Resource_Hide","Recursos|Quitina|Resource_Chitin","Recursos|Polímero|Resource_Polymer","Recursos|Obsidiana|Resource_Obsidian","Recursos|Gasolina|Resource_Gasoline","Recursos|Petróleo|Resource_Oil","Recursos|Perlas de sílice|Resource_Silicon","Recursos|Perlas negras|Resource_BlackPearl","Recursos|Electrónica|Resource_Electronics",
 "Comida|Carne cocida|Consumable_CookedMeat","Comida|Carne cruda|Consumable_RawMeat","Comida|Mejoberry|Consumable_Berry_Mejoberry","Comida|Miel|Consumable_Honey",
 "Estructuras|Hoguera|Structure_Campfire","Estructuras|Forja|Structure_Forge","Estructuras|Herrería|Structure_AnvilBench","Estructuras|Nevera|Structure_Refrigerator","Estructuras|Comedero|Structure_FeedingTrough","Estructuras|Aire acondicionado|Structure_AirConditioner","Estructuras|Cama simple|Structure_Bed_Simple",
 "Armaduras|Casco de metal|Armor_MetalHelmet","Armaduras|Peto de metal|Armor_MetalShirt","Armaduras|Botas de metal|Armor_MetalBoots","Armaduras|Guantes de metal|Armor_MetalGloves","Armaduras|Pantalón de metal|Armor_MetalPants",
 "Monturas|Rex|Armor_RexSaddle","Monturas|Argentavis|Armor_ArgentavisSaddle","Monturas|Raptor|Armor_RaptorSaddle","Monturas|Pteranodon|Armor_PteroSaddle","Monturas|Ankylo|Armor_AnkyloSaddle","Monturas|Spino|Armor_SpinoSaddle",
 "Huevos|Rex sin fecundar|Consumable_Egg_Rex","Huevos|Dodo sin fecundar|Consumable_Egg_Dodo","Huevos|Raptor sin fecundar|Consumable_Egg_Raptor",
 "Tek|Elemento|Resource_Element","Tek|Fragmento de elemento|Resource_ElementShard","Tek|Replicador|Structure_TekReplicator","Tek|Transmisor|Structure_TekTransmitter","Tek|Generador|Structure_TekGenerator"};
 static readonly string[] bosses={"Broodmother","Megapithecus","Dragon"};
 static readonly string[] difficulty41={"Gamma","Beta","Alpha"};
 static readonly int[,] loot={{24,68,178},{48,132,264},{96,264,528}};
 static readonly string[] tribute={
 "01:Cazador,03:Masivo,05:Astuto;Argentavis:Garra de Argentavis,Sarco:Piel de Sarco,Sauro:Vértebra de saurópodo,Boa:Veneno de Titanoboa",
 "12:Bruto,07:Devorador,02:Manada;Megalania:Toxina de Megalania,Megalodon:Diente de Megalodon,Spino:Vela de Spino,Theriz:Garras de Therizino,Thylaco:Garra de Thylacoleo",
 "11:Ingenioso,08:Inmune,06:Señor del cielo,09:Fuerte;Allo:Cerebro de Allosaurus,Basilo:Grasa de Basilosaurus,Giga:Corazón de Giga,Tuso:Tentáculo de Tusoteuthis,Rex:Brazo de Rex,Yuty:Pulmones de Yuty"};
 internal static IEnumerable<string> Parts41(int boss,int tier){
 string[] entries=tribute[boss].Split(';');
 for(int i=0;i<(tier==0?1:2);i++)foreach(string entry in entries[i].Split(',')){
 var a=entry.Split(':');int n=i==0?1:a[0]=="Giga"?tier:a[0]=="Rex"&&tier==2?15:tier*5;
 yield return (i==0?"Artifact_":"Resource_ApexDrop_")+a[0]+"|"+(i==0?"Artefacto · ":"")+a[1]+"|"+n;}}
 internal static string Creature41(string token,int level,bool tame){
 string path=token.StartsWith("@")?token.Substring(1):"PrimalEarth/Dinos/"+token;
 var code=path.Split('/').Last()+"_Character_BP";
 return tame?"cheat GMSummon \""+code+"_C\" "+level:"cheat SpawnDino \"Blueprint'/Game/"+path+"_Character_BP."+code+"'\" 500 0 0 "+level;}
 static string Gfi(string code,int n,int quality,bool plan){return "cheat GFI PrimalItem"+code+" "+n+" "+quality+(plan?" 1":" 0");}
 internal static string[][] Rows41(int k){
 var src=(k==0?library:k==1?beasts:k==2?items:bosses.Select((b,i)=>"The Island|"+b+"|"+i).ToArray()).ToList();
 if(k==2)for(int i=0;i<3;i++){
 foreach(var line in Parts41(i,2)){var p=line.Split('|');src.Add((p[0].StartsWith("Artifact")?"Artefactos":"Tributos")+"|"+p[1]+"|"+p[0]);}
 foreach(var t in difficulty41)src.Add("Trofeos|"+bosses[i]+" "+t+"|Trophy_"+new[]{"Broodmother","Gorilla","Dragon"}[i]+"_"+t);}
 return src.Select(s=>s.Split('|')).ToArray();}
 static int ValidInt(string x,int min,int max){int n;Require(int.TryParse(x,out n)&&n>=min&&n<=max,"Usa un entero de "+min+" a "+max+".");return n;}
 void Generators(int k){
 var rows=Rows41(k);var favFile=local41+@"\Favoritos"+k+".txt";var fav=new HashSet<string>(Ini.Rows(Core.Read(favFile)));
 L(new[]{"Biblioteca administrativa","Criaturas   /   mapa de referencia","Catálogo GFI","Tributos   /   The Island"}[k],19,7,740,14,30);
 var group=Pick(20,57,165,new[]{"Todo","Favoritos"}.Concat(rows.Select(r=>r[0]).Distinct()).ToArray());
 var search=T(196,57,155);L("Buscar",197,39,132,8,17);Tip(search,"Busca por nombre, grupo o código interno.");
 var list=List(20,99,331,274);list.Anchor|=AnchorStyles.Bottom;
 var title=Grow(L("",376,56,529,12,40));title.ForeColor=accent;
 var details=Grow(L("",376,99,528,10,82));
 var caption=L("",376,182,192,9,24);
 var param=T(376,206,k==0?516:181);var choice=Pick(576,206,198,k==1?new[]{"Domesticado","Salvaje"}:k==3?difficulty41:new[]{"Objeto","Plano"});
 choice.Visible=k!=0;
 var qual=T(789,206,105);qual.Visible=k==2;qual.Text="0";
 if(k==2)L("Calidad",789,182,110,9,24);
 if(k>0)L(k==3?"Dificultad":"Tipo",576,182,190,9,24);
 var output=Grow(Log(376,248,528,125),true);output.WordWrap=true;output.ForeColor=Color.FromArgb(215,235,244);
 if(k==3){param.Visible=false;choice.Left=376;caption.Visible=false;current.Controls.OfType<Label>().First(c=>c.Text=="Dificultad").Left=376;}
 string[] selected=null;Button star=null,send=null;bool safe=false;
 Action calc=()=>{
 safe=false;output.Text="";send.Enabled=false;
 if(selected==null){title.Text="Sin coincidencias";details.Text="";star.Enabled=false;return;}star.Enabled=true;
 var r=selected;title.Text=r[1];star.Text=fav.Contains(r[1])?"Quitar de favoritos":"Añadir a favoritos";
 try{
 if(k==0){
 bool remote=r.Length==6;string v=param.Text.Trim();bool arg=r.Length>=5&&r[4]!="";
 if(arg&&param.Parent==null)caption.Parent.Controls.Add(param);
 if(!arg&&param.Parent!=null)param.Parent.Controls.Remove(param);param.Visible=arg;caption.Text=arg?"Parámetro":"";
 details.Text=(remote?"RCON   /   ":"Solo juego   /   ")+(r[0]=="Tribus"||r[0]=="Construcción"||r[2]=="DestroyWildDinos"?"RIESGO ALTO   /   ":"")+r[3];
 Require(!arg||v.Length>0,"Completa el parámetro.");Require(v.IndexOfAny(new[]{'|','\r','\n',';'})<0,"Introduce un único comando.");
 if(r[2]=="SetImprintQuality"||r[2]=="SetBabyAge"){double n=Ini.Number(v,true);Require(n<=1,"Usa un valor entre 0 y 1.");v=Ini.N(n);}
 if(r[2]=="SetTimeOfDay")Require(Regex.IsMatch(v,@"^([01]\d|2[0-3]):[0-5]\d:[0-5]\d$"),"Usa HH:MM:SS.");
 if(r[2]=="Slomo"){double n=Ini.Number(v);Require(n<=16,"Velocidad máxima de esta plantilla: 16.");v=Ini.N(n);}
 output.Text=(remote?"":"cheat ")+r[2]+(arg?" "+v:"");send.Enabled=remote;
 }else if(k==1){
 caption.Text="Nivel base";details.Text=r[2]+"_Character_BP_C\r\nLa doma puede sumar niveles. Apunta hacia un espacio libre y usa el comando dentro del juego.";
 output.Text=Creature41(r[2],ValidInt(param.Text,1,10000),choice.SelectedIndex==0);}
 else if(k==2){
 caption.Text="Cantidad";details.Text="PrimalItem"+r[2]+"\r\nLa calidad y los planos dependen del objeto. Para recursos usa calidad 0.";
 output.Text=Gfi(r[2],ValidInt(param.Text,1,10000),ValidInt(qual.Text,0,100),choice.SelectedIndex==1);}
 else{
 int b=int.Parse(r[2]),t=choice.SelectedIndex;var parts=Parts41(b,t).Select(x=>x.Split('|')).ToArray();
 details.Text="Nivel "+(new[]{30,45,55}[b]+new[]{0,20,b==2?45:40}[t])+"   •   "+loot[b,t]+" de elemento estimado\r\n"+string.Join("  ·  ",parts.Select(x=>x[2]+" "+x[1]));
 output.Text=string.Join("\r\n",parts.Select(x=>Gfi(x[0],int.Parse(x[2]),0,false)));}
 safe=true;
 }catch(Exception ex){output.Text=ex.Message;}
 };
 var visible=new List<string[]>();Action filter=()=>{
 var name=selected==null?"":selected[1];visible=rows.Where(x=>(group.SelectedIndex==0||(group.SelectedIndex==1?fav.Contains(x[1]):group.Text==x[0]))&&string.Join(" ",x).IndexOf(search.Text,StringComparison.OrdinalIgnoreCase)>=0).ToList();
 list.BeginUpdate();list.Items.Clear();foreach(var r in visible)list.Items.Add(r[1]);list.EndUpdate();if(visible.Count>0)list.SelectedIndex=Math.Max(0,visible.FindIndex(v=>v[1]==name));else{selected=null;calc();}};
 star=End(B("Añadir a favoritos",20,389,209,()=>{if(selected==null)return;string key=selected[1];if(!fav.Add(key))fav.Remove(key);Core.Write(favFile,string.Join("\r\n",fav));if(group.SelectedIndex==1)filter();else calc();}));
 End(B("Copiar",376,389,150,()=>{Require(safe,"Revisa los valores.");Clipboard.SetText(output.Text);Status41(k==3?"Tributos copiados. Ejecuta cada línea por separado en el juego y usa la terminal.":"Comando copiado.");},true));
 send=End(B("Enviar RCON",540,389,163,()=>{if(!safe||!send.Enabled)return;Require(!busy,"Hay otra operación en curso.");string line=output.Text;if(!Ask("¿Enviar al servidor?\r\n"+line))return;Job(async()=>{Remember(line);string a=await Rpc(line);var msg=Core.Safe(line+"  /  "+(a==""?"Sin respuesta de texto":a));responses.Text=msg+"\r\n"+responses.Text;Status41(msg);});}));
 send.Visible=k==0;
 if(k!=0)current.Controls.Remove(send);
 if(k!=2)current.Controls.Remove(qual);
 if(k==0)current.Controls.Remove(choice);
 if(k==3){current.Controls.Remove(param);current.Controls.Remove(caption);}
 current.Disposed+=(o,e)=>{foreach(Control control in new Control[]{param,qual,send,choice,caption})if(control.Parent==null&&!control.IsDisposed)control.Dispose();};
 if(k==3)End(B("Copiar en cadena",540,389,206,()=>{Require(safe,"Selecciona una arena.");Clipboard.SetText(output.Text.Replace("\r\n"," | "));Status41("Si el juego limita la longitud, usa las líneas individuales.");}));
 if(k==1)End(B("Impronta 100 %",540,389,184,()=>{Clipboard.SetText("cheat SetImprintQuality 1");Status41("Apunta a una cría y pega el comando en ASA.");}));
 list.SelectedIndexChanged+=(o,e)=>{if(list.SelectedIndex<0){selected=null;calc();return;}selected=visible[list.SelectedIndex];if(k==0)param.Text=selected.Length>4?selected[4]:"";else if(param.Text=="")param.Text=k==1?"150":"1";calc();};
 search.TextChanged+=(o,e)=>filter();group.SelectedIndexChanged+=(o,e)=>filter();param.TextChanged+=(o,e)=>calc();qual.TextChanged+=(o,e)=>calc();choice.SelectedIndexChanged+=(o,e)=>calc();
 Tip(group,"Filtra la lista o consulta tus favoritos.");Tip(choice,"Elige una modalidad y revisa la vista previa.");Tip(qual,"0 para objetos estándar. Algunos objetos ignoran la calidad.");Tip(param,"Revisa la vista previa antes de copiar. Los cambios en esta pantalla no se ejecutan automáticamente.");Tip(output,"Los comandos con cheat se usan en la consola del jugador administrador.");filter();
 }
}
