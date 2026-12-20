using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Drawing;
using Model52;
using System.Threading.Tasks;

partial class Editor:Form {
 Color bg=Color.FromArgb(32,33,37),box=Color.FromArgb(54,56,64),panel=Color.FromArgb(43,44,50),mint=Color.FromArgb(50,189,249),dim=Color.FromArgb(194,210,225);
 Panel active;List<Panel> pages=new List<Panel>();List<Button> tabs=new List<Button>();int current;
 Label info;TextBox[] raw=new TextBox[2];string[] files,orig;string history,profiles;
 Func<bool,Task<bool>> prepare;Action idle;public bool Restart,Written;bool saving;
 public string Data(int i){return Ini.NL(raw[i].Text);}
 static void Need(bool b,string why){if(!b)throw new Exception(why);}
 bool Ask(string s){return MessageBox.Show(this,s,"ARK   /   Editor",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes;}
 void Alert(Exception e){MessageBox.Show(this,e.Message,"Revisa el ajuste",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
 T Put<T>(T v,int x,int y,int w,int h,Control parent=null)where T:Control{v.SetBounds(x,y,w,h);(parent??active).Controls.Add(v);return v;}
 Label L(string s,int x,int y,int w,int h=28,int size=10,Control p=null){return Put(new Label{Text=s,Font=new Font("Segoe UI",size),AutoEllipsis=true,ForeColor=size>11?Color.White:dim},x,y,w,h,p);}
 Button B(string s,int x,int y,int w,Action f,bool main=false,Control p=null){
 var a=Put(new Button{Text=s,ForeColor=main?bg:Color.White,BackColor=main?mint:box,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand},x,y,w,36,p);
 a.FlatAppearance.BorderSize=0;a.Click+=(o,e)=>{try{f();}catch(Exception ex){Alert(ex);}};return a;}
 TextBox T(int x,int y,int w,int h=28){return Put(new TextBox{BackColor=box,ForeColor=Color.White,BorderStyle=BorderStyle.FixedSingle,MaxLength=0,Multiline=h>30,ScrollBars=h>30?ScrollBars.Vertical:ScrollBars.None},x,y,w,h);}
 ComboBox C(int x,int y,int w,params string[] opts){var c=Put(new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList},x,y,w,28);if(opts.Length>0){c.Items.AddRange(opts);c.SelectedIndex=0;}return c;}
 void Page(string s,int x,int w){int j=pages.Count;active=Put(new Panel{BackColor=panel,Visible=false},14,100,940,466,this);pages.Add(active);tabs.Add(B(s,x,51,w,()=>Navigate(j),false,this));}
 bool Pending(){
 if(current==4)return breedDirty;
 if(current==1)return attrs.Any(p=>p.Value.Text!=(string)p.Value.Tag);
 if(current==2)return xp.Any(p=>p.Text!=(string)p.Tag);
 if(current==3)return parts.Any(p=>p.Text!="");
 if(current!=0||options.SelectedIndex<0)return false;
 var v=shown[options.SelectedIndex];string text=Ini.Read(Data(v[1]=="G"?1:0),v[1]=="G"?Ini.G:Ini.S,v[2],v[4]);
 return v[3]=="bool"?toggle.Checked!=Ini.Eq(text,"True"):text!=value.Text;}
 void Navigate(int j){if(Pending()&&!Ask("Este formulario tiene valores sin aplicar al borrador. ¿Continuar sin aplicarlos?"))return; ShowTab(j);}
 public void ShowTab(int j){
 var host=tabs[0].Parent;foreach(var pg in pages)if(pg.Parent==host)host.Controls.Remove(pg);host.Controls.Add(pages[j]);pages[j].SetBounds(14,100,host.Width-28,host.Height-170);
 current=j;for(int i=0;i<tabs.Count;i++){pages[i].Visible=i==j;tabs[i].BackColor=i==j?mint:box;tabs[i].ForeColor=i==j?bg:dim;}
 if(j==0)RefreshValues();if(j==1)StatsRead();if(j==2)LoadLevels();if(j==3)ShowRule();if(j==4)ReadBreed();if(j==7)ListHistory();if(j==8)Review();}
 string GetG(string k,string d=""){return Ini.Read(Data(1),Ini.G,k,d);}
 void SetG(string k,string v,bool add=false){raw[1].Text=Ini.Change(Data(1),Ini.G,k,v,add);}
 void Flag(){if(orig!=null&&raw[1]!=null)info.Text=Changed()?"●  Cambios pendientes en el borrador":"Sin cambios en el borrador";}
 bool Changed(){return Data(0)!=orig[0]||Data(1)!=orig[1]||localName!=Ini.Read(oldState,"Profiles","Local");}
 void Note(string msg){Flag();info.Text+="   /   "+msg;}
 ToolTip help=new ToolTip{InitialDelay=300,AutoPopDelay=22000,ShowAlways=true,ReshowDelay=100};
 string[] names={"GameUserSettings.ini","Game.ini"};
 public Editor(string a,string b,string root,Func<bool,Task<bool>> ready,Action guard){
 Icon=AppIcon42.MainIcon;
 stateFile=Path.Combine(root,"SeleccionPerfiles.ini");files=new[]{a,b};history=Path.Combine(root,"HistorialINI");profiles=Path.Combine(root,"Perfiles");prepare=ready;idle=guard;
 Text="ARK Manager 6.3.2    /    Configuración";Font=new Font("Segoe UI",10);ForeColor=Color.White;BackColor=bg;ClientSize=new Size(968,636);AutoScaleMode=AutoScaleMode.None;AutoScroll=true;AutoScrollMinSize=ClientSize;StartPosition=FormStartPosition.CenterParent;
 L("CONFIGURACIÓN   /   ASA",19,13,302,32,13,this).ForeColor=mint;info=L("",326,16,627,31,10,this);
 Page("Ajustes",14,90);Page("Atributos",110,95);Page("Niveles",211,86);Page("Reglas",303,84);Page("Impronta",393,98);
 Page("GameUserSettings",497,150);Raw(0);Page("Game.ini",653,88);Raw(1);Page("Perfiles",747,89);Page("Revisión",842,112);
 active=pages[0];Visual();active=pages[1];Stats();active=pages[2];Levels();active=pages[3];Rules();active=pages[4];Imprint();active=pages[7];Profiles();active=pages[8];Changes();
 B("Recargar",14,583,114,()=>{if(!(Changed()||Pending())||Ask("¿Descartar el borrador y leer los archivos actuales?"))Reload();},false,this);
 B("Comparar",139,583,121,()=>Navigate(8),false,this);L("Aplica cada formulario al borrador antes de guardar.",277,582,310,50,10,this);
 B("Guardar",601,583,132,()=>Commit(false),false,this);B("Guardar y reiniciar",745,583,209,()=>Commit(true),true,this);
 new Diseno(this,pages);FormClosing+=(o,e)=>{if(saving||!Written&&(Changed()||Pending())&&!Ask("¿Cerrar sin guardar los cambios pendientes?"))e.Cancel=true;};Reload();groups.SelectedItem="Superviviente";FormClosed+=(o,e)=>{help.Dispose();foreach(var pg in pages)pg.Dispose();};}
 void Reload(){oldState=Core.Read(stateFile);localName=Ini.Read(oldState,"Profiles","Local");localRates=Ini.Read(oldState,"Profiles","Rates");orig=files.Select(f=>Ini.NL(Core.Read(f))).ToArray();for(int i=0;i<2;i++)raw[i].Text=orig[i];ShowTab(current);Flag();}
 void Raw(int i){
 L(names[i]+"   /   Puede mostrar claves.",17,14,313);B("Ajuste de mod",337,6,155,()=>Section42(i));
 var find=T(505,12,237);var position=L("",19,427,907);
 Action search=()=>{var t=raw[i];if(find.Text=="")return;
 if(find.Text.StartsWith("#")){int number;if(!int.TryParse(find.Text.Substring(1),out number)||number<1||number>t.Lines.Length){Note("Número de línea fuera del archivo");return;}
 t.Focus();t.Select(t.GetFirstCharIndexFromLine(number-1),t.Lines[number-1].Length);t.ScrollToCaret();return;}
 int k=t.Text.IndexOf(find.Text,t.SelectionStart+t.SelectionLength,StringComparison.OrdinalIgnoreCase);if(k<0)k=t.Text.IndexOf(find.Text,StringComparison.OrdinalIgnoreCase);if(k<0){Note("Sin coincidencias");return;}t.Focus();t.Select(k,find.Text.Length);t.ScrollToCaret();};
 B("Buscar siguiente",756,6,166,search);find.KeyDown+=(o,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;search();}};
 var gutter=L("",10,56,57,359);gutter.TextAlign=ContentAlignment.TopRight;gutter.Font=new Font("Consolas",10);gutter.AutoEllipsis=false;
 var r=raw[i]=T(74,54,848,362);r.Font=gutter.Font;r.WordWrap=false;r.ScrollBars=ScrollBars.Both;r.AcceptsTab=true;r.HideSelection=false;r.BackColor=bg;
 Action refresh=()=>{if(current!=5+i||!r.IsHandleCreated)return;int first=r.GetLineFromCharIndex(r.GetCharIndexFromPosition(new Point(2,2)));int count=r.GetLineFromCharIndex(r.TextLength)+1;
 gutter.Text=string.Join("\r\n",Enumerable.Range(first+1,Math.Min(3+gutter.Height/gutter.Font.Height,Math.Max(0,count-first))));
 position.Text="Línea "+(1+r.GetLineFromCharIndex(r.SelectionStart))+" de "+count+"     /     Ctrl + F para buscar   •   Escribe #23 para ir a la línea 23   •   Ctrl + Z para deshacer.";};
 r.VisibleChanged+=(o,e)=>refresh();r.KeyDown+=(o,e)=>{if(e.Control&&e.KeyCode==Keys.F){find.Focus();find.SelectAll();e.SuppressKeyPress=true;}};
 r.TextChanged+=(o,e)=>{Flag();refresh();};var tm=new Timer{Interval=180};tm.Tick+=(o,e)=>refresh();tm.Start();FormClosed+=(o,e)=>tm.Dispose();}
 List<string[]> catalog=new List<string[]>();ListBox options;List<string[]> shown;TextBox filter,value;ComboBox groups;Label desc,key,baseVal,up,down;CheckBox toggle;TrackBar slider;bool adjusting;
 void Visual(){
 using(var r=new StreamReader(typeof(Editor).Assembly.GetManifestResourceStream("Ajustes.txt"))){while(!r.EndOfStream)catalog.Add(r.ReadLine().Split('|'));}
 L("Categoría",19,14,175,25);groups=C(18,43,218,new[]{"Todas"}.Concat(catalog.Select(s=>s[0]).Distinct()).ToArray());
 L("Buscar en español o por nombre interno",254,10,415,25);filter=T(254,43,407);
 B("Limpiar filtros",680,36,240,()=>{filter.Clear();groups.SelectedIndex=0;});
 options=Put(new ListBox{BackColor=bg,ForeColor=Color.White,BorderStyle=BorderStyle.None,HorizontalScrollbar=true,IntegralHeight=false},18,88,424,350);
 desc=L("",462,84,465,48,11);desc.ForeColor=Color.White;key=L("",462,134,463,39,9);key.ForeColor=mint;baseVal=L("",462,178,463,24,9);
 up=L("",462,211,459,57,10);down=L("",462,271,459,57,10);
 value=T(464,336,137);toggle=Put(new CheckBox{Appearance=Appearance.Button,FlatStyle=FlatStyle.Flat,TextAlign=ContentAlignment.MiddleCenter},464,333,220,37);
 toggle.CheckedChanged+=(o,e)=>{toggle.Text=toggle.Checked?"Activado":"Desactivado";toggle.BackColor=toggle.Checked?mint:box;toggle.ForeColor=toggle.Checked?bg:Color.White;};
 slider=Put(new TrackBar{Maximum=100,TickFrequency=10,AutoSize=false},610,332,302,42);
 slider.Scroll+=(o,e)=>{if(!adjusting)value.Text=Ini.N(slider.Value*(double)slider.Tag);};
 B("Usar valor base",462,385,187,()=>ChangeVisual(true));B("Aplicar al borrador",662,385,248,()=>ChangeVisual(false),true);
 L("Usar valor base quita la entrada personalizada.",462,430,457,32,9);
 groups.SelectedIndexChanged+=(o,e)=>RefreshValues();filter.TextChanged+=(o,e)=>RefreshValues();options.SelectedIndexChanged+=(o,e)=>Details();}
 void RefreshValues(){int i=options.SelectedIndex;shown=catalog.Where(v=>(groups.SelectedIndex==0||groups.Text==v[0])&&string.Join(" ",v).IndexOf(filter.Text.Trim(),StringComparison.OrdinalIgnoreCase)>=0).ToList();
 options.BeginUpdate();options.Items.Clear();foreach(var v in shown)options.Items.Add("  "+v[5]);options.EndUpdate();if(shown.Count>0)options.SelectedIndex=Math.Min(Math.Max(0,i),shown.Count-1);else{desc.Text="Sin resultados";up.Text=down.Text=key.Text=baseVal.Text="";value.Visible=slider.Visible=toggle.Visible=false;}}
 void Details(){if(options.SelectedIndex<0)return;var v=shown[options.SelectedIndex];int i=v[1]=="G"?1:0;string sec=i==1?Ini.G:Ini.S;
 var val=Ini.Read(Data(i),sec,v[2],null);string s=val??v[4];desc.Text=v[5];key.Text=names[i]+"\r\n"+v[2];help.SetToolTip(desc,v[5]);help.SetToolTip(key,v[2]);
 baseVal.Text="Base: "+(v[4]==""?"según partida":v[4])+"    /    "+(val==null?"Heredado del juego":"Personalizado");
 help.SetToolTip(options,v[5]);value.UseSystemPasswordChar=v[3]=="secret";value.Text=s;toggle.Visible=v[3]=="bool";value.Visible=v[3]!="bool";toggle.Checked=Ini.Eq(s,"True");toggle.Text=toggle.Checked?"Activado":"Desactivado";
 up.Text=(v[3]=="bool"?"Al activar  ·  ":v[3]=="secret"?"Uso  ·  ":"Al subir  ·  ")+v[6];
 down.Text=(v[3]=="bool"?"Al desactivar  ·  ":v[3]=="secret"?"Al cambiar  ·  ":"Al bajar  ·  ")+v[7];
 help.SetToolTip(up,up.Text);help.SetToolTip(down,down.Text);slider.Visible=v[3]=="num";adjusting=true;double n;if(!double.TryParse(s,NumberStyles.Float,CultureInfo.InvariantCulture,out n)||double.IsNaN(n)||double.IsInfinity(n))n=1;
 double step=v[2]==ik&&n<=0.1?0.001:v[2]=="DifficultyOffset"&&n<=1?0.01:Math.Max(0.1,Math.Ceiling(n/10)/10);slider.Tag=step;slider.Value=(int)Math.Max(0,Math.Min(100,Math.Round(n/step)));adjusting=false;}
 void ChangeVisual(bool reset){Need(options.SelectedIndex>=0,"Elige un parámetro.");var v=shown[options.SelectedIndex];int i=v[1]=="G"?1:0;string sec=i==1?Ini.G:Ini.S;
 string s=null;if(!reset){if(v[3]=="secret"){s=value.Text;Need(Regex.IsMatch(s,@"^[A-Za-z0-9]{12,64}$"),"Usa de 12 a 64 letras o números para la clave administrativa.");}
 else if(v[3]=="bool")s=toggle.Checked?"True":"False";else{double n=Ini.Number(value.Text,true);
 if(v[3]=="int")Need(n==Math.Floor(n),"Usa un entero.");
 if(v[2].Contains("LootQuality"))Need(n>=1&&n<=5,"Usa de 1 a 5.");
 if(new[]{"AutoSavePeriodMinutes","BabyMatureSpeedMultiplier","BabyCuddleIntervalMultiplier","BabyImprintAmountMultiplier"}.Contains(v[2]))Need(n>0,"Usa un valor mayor que cero.");s=Ini.N(n);}}
 raw[i].Text=Ini.Change(Data(i),sec,v[2],s);Details();Note("Ajuste aplicado al borrador");}
 Dictionary<string,TextBox> attrs=new Dictionary<string,TextBox>();Dictionary<string,string> attrDefault=new Dictionary<string,string>();
 void Stats(){
 L("Multiplicadores por nivel    /    Borra una celda para heredar la base. El gris indica un valor heredado.",18,9,902);
 string[] titles={"Superviviente","Salvaje","Domesticado","Bono al domar","Afinidad"};
 string[] labels={"Salud","Resistencia","Inconsciencia","Oxígeno","Comida","Agua","","Peso","Daño","Velocidad","Fortaleza","Fabricación"};
 string[] ks={"Player","DinoWild","DinoTamed","DinoTamed_Add","DinoTamed_Affinity"};
 for(int j=0;j<5;j++){int x=180+j*148;L(titles[j],x,40,147);
 int y=70;for(int i=0;i<12;i++){if(i==6)continue;if(j==0)L(labels[i],18,y,157);if(j==0||i!=5&&i<10){
 var k="PerLevelStatsMultiplier_"+ks[j]+"["+i+"]";var t=T(x,y,138);
 attrs[k]=t;help.SetToolTip(t,labels[i]+" · "+titles[j]+"\r\n"+new[]{"Aumenta o reduce lo que gana el superviviente por punto.","Aumenta o reduce el aporte de cada nivel salvaje.","Aumenta o reduce lo que se gana al gastar puntos tras la doma.","Aumenta o reduce la bonificación aditiva al completar la doma.","Aumenta o reduce el efecto de la eficacia de domesticación."}[j]+"\r\n"+(i==11?"Fabricación afecta la habilidad del superviviente. ":"")+"Al subir se amplía el efecto y al bajar se reduce. Borra la celda para heredar el valor.");attrDefault[k]=j<2||i!=0&&i!=8?"1":j==2?(i==0?"0.2":"0.17"):j==3?"0.14":"0.44";
 t.TextChanged+=(o,e)=>t.ForeColor=Color.White;}y+=30;}}
 L("Velocidad y fabricación dependen de las opciones y especies de ASA.",18,411,631,51);
 B("Aplicar tabla al borrador",658,409,264,()=>{var s=Data(1);foreach(var p in attrs){if(p.Value.Text==(string)p.Value.Tag)continue;
 string v=p.Value.Text.Trim();s=Ini.Change(s,Ini.G,p.Key,v==""?null:Ini.N(Ini.Number(v,true)));}raw[1].Text=s;StatsRead();Note("Tabla aplicada");},true);}
 void StatsRead(){string s=Data(1);foreach(var p in attrs){var v=Ini.Read(s,Ini.G,p.Key,null);p.Value.Tag=p.Value.Text=v??attrDefault[p.Key];p.Value.ForeColor=v==null?Color.FromArgb(149,174,198):mint;}}
 TextBox[] xp=new TextBox[3];const string curve="LevelExperienceRampOverrides",points="OverridePlayerLevelEngramPoints";
 void Levels(){
 L("Cada posición corresponde a un índice desde 0. Separa los valores con comas. Las curvas de XP deben ser crecientes.",19,14,900,47);
 for(int i=0;i<3;i++){L(new[]{"Experiencia acumulada del superviviente","Experiencia acumulada de domesticadas (requiere la curva del superviviente)","Puntos de engrama por nivel"}[i],19,64+103*i,897,24);xp[i]=T(19,91+103*i,897,65);help.SetToolTip(xp[i],i==2?"Más puntos permiten aprender más engramas en ese nivel. Menos puntos limitan la elección.":"Más XP acumulada retrasa ese nivel. Menos XP lo adelanta. Conserva la serie en orden creciente.");}
 L("La longitud de cada curva define los niveles configurados. Revisa también los topes de XP en Progresión y los niveles reservados de ascensión.",19,380,614,79);
 B("Aplicar series al borrador",663,395,253,()=>{
 var s=Data(1);if(xp[0].Text!=(string)xp[0].Tag||xp[1].Text!=(string)xp[1].Tag){
 Need(xp[0].Text.Trim()!=""||xp[1].Text.Trim()=="","Primero define la curva del superviviente.");
 var vals=xp.Take(2).Where(t=>t.Text.Trim()!="").Select(t=>Ini.Curve(t.Text)).ToArray();
 s=Ini.ReplaceList(s,curve,vals);}
 if(xp[2].Text!=(string)xp[2].Tag){var vals=Regex.Split(xp[2].Text.Trim(),@"[,;\s]+").Where(x=>x!="").ToArray();int n;Need(vals.All(v=>int.TryParse(v,out n)&&n>=0),"Los puntos deben ser enteros positivos o cero.");s=Ini.ReplaceList(s,points,vals);}
 if(s!=Data(1)&&Ask("Se reemplazarán las series modificadas. Una serie vacía quita su configuración. ¿Aplicar al borrador?")){raw[1].Text=s;LoadLevels();Note("Series aplicadas");}},true);}
 void LoadLevels(){var r=Ini.Rows(Data(1));var ids=Ini.Find(r,Ini.G,curve);
 for(int i=0;i<2;i++)xp[i].Tag=xp[i].Text=ids.Count>i?string.Join(", ",Regex.Matches(r[ids[i]],@"\[\d+\]\s*=\s*(\d+)").Cast<Match>().Select(m=>m.Groups[1].Value)):"";
 xp[2].Tag=xp[2].Text=string.Join(", ",Ini.Find(r,Ini.G,points).Select(i=>Ini.Val(r[i])));}
 TextBox[] parts=new TextBox[3];Label[] captions=new Label[3];ComboBox kind;ListBox rules;List<int> indices;
 string[] ruleKeys={"NPCReplacements","DinoSpawnWeightMultipliers","OverrideNamedEngramEntries","EngramEntryAutoUnlocks","ConfigOverrideItemMaxQuantity","ConfigOverrideItemCraftingCosts","HarvestResourceItemAmountClassMultipliers"};
 string[] prompts={"Clase a desactivar o sustituir|Reemplazo (vacío para desactivar)","DinoNameTag de la especie|Peso de aparición|Proporción máxima (0 a 1)","Clase del engrama|Ocultar (True o False)|Coste en puntos (opcional)","Clase del engrama|Nivel de desbloqueo","Clase del objeto|Cantidad máxima por pila","Clase del producto|Ingredientes Clase:Cantidad, separados por comas","Clase del recurso|Cantidad multiplicada por"};
 void Rules(){kind=C(18,20,391,"Sustituir o desactivar especie","Frecuencia por especie","Visibilidad y coste de engrama","Desbloqueo por nivel","Pila de un objeto","Ingredientes de fabricación","Recolección por recurso");
 L("Usa clases internas de ASA. Ejemplo: Dodo_Character_BP_C",428,20,489,44);
 for(int i=0;i<3;i++){captions[i]=L("",18,67+i*41,411,40);parts[i]=T(436,67+i*41,479);}
 rules=Put(new ListBox{HorizontalScrollbar=true,IntegralHeight=false,BackColor=bg,ForeColor=Color.White},18,244,897,142);
 B("Añadir al borrador",18,197,224,()=>{var line=Rule();var k=ruleKeys[kind.SelectedIndex];Need(!Ini.Rows(Data(1)).Contains(k+"="+line),"Esa regla ya existe.");SetG(k,line,true);ShowRule();Note("Regla añadida");},true);
 B("Quitar seleccionada",258,197,218,()=>{Need(rules.SelectedIndex>=0,"Selecciona una regla.");var rows=Ini.Rows(Data(1)).ToList();int n=indices[rules.SelectedIndex];Need(Ini.Balanced(Ini.Val(rows[n])),"Edita reglas multilínea en Game.ini.");rows.RemoveAt(n);raw[1].Text=string.Join("\r\n",rows);ShowRule();});
 B("Editar en Game.ini",493,197,215,()=>{Need(rules.SelectedIndex>=0,"Elige una regla.");int n=indices[rules.SelectedIndex];ShowTab(6);raw[1].Focus();raw[1].Select(raw[1].GetFirstCharIndexFromLine(n),raw[1].Lines[n].Length);raw[1].ScrollToCaret();});
 L("Las reglas se añaden como líneas repetibles. Comprueba si ya existe otra para la misma clase. Desactivar una especie afecta a futuras apariciones.",18,399,895,60);kind.SelectedIndexChanged+=(o,e)=>ShowRule();}
 void ShowRule(){var pp=prompts[kind.SelectedIndex].Split('|');for(int i=0;i<3;i++){captions[i].Text=i<pp.Length?pp[i]:"";parts[i].Visible=i<pp.Length;parts[i].Clear();help.SetToolTip(parts[i],new[]{"Escribe la clase de origen. Un reemplazo vacío evita nuevas apariciones de esa clase.","Más peso aumenta la frecuencia relativa. Un tope menor restringe la población de la especie.","True oculta el engrama. Un coste mayor consume más puntos al aprenderlo.","Un nivel mayor retrasa el desbloqueo. Uno menor lo adelanta.","Cuanto mayor sea la cantidad, más unidades caben por espacio.","Más unidades de cada ingrediente encarecen la receta. La lista sustituye los ingredientes anteriores.","Subir el multiplicador aporta más unidades del recurso. Bajarlo reduce la cosecha."}[kind.SelectedIndex]);}
 var rows=Ini.Rows(Data(1));indices=Ini.Find(rows,Ini.G,ruleKeys[kind.SelectedIndex]);rules.Items.Clear();foreach(int n in indices)rules.Items.Add((n+1)+"    "+Ini.Val(rows[n]));}
 static string ClassId(string s){Need(Regex.IsMatch(s,@"^[A-Za-z0-9_]+$"),"Introduce un identificador de ASA sin comillas.");return s;}
 static string Int(string s,int min=0){int n;Need(int.TryParse(s,out n)&&n>=min,"Introduce un entero desde "+min+".");return n.ToString();}
 string Rule(){string a=ClassId(parts[0].Text.Trim()),b=parts[1].Text.Trim(),c=parts[2].Text.Trim();
 switch(kind.SelectedIndex){
 case 0:return "(FromClassName=\""+a+"\",ToClassName=\""+(b==""?"":ClassId(b))+"\")";
 case 1:double n=Ini.Number(c,true);Need(n<=1,"Proporción máxima de 0 a 1.");return "(DinoNameTag="+a+",SpawnWeightMultiplier="+Ini.N(Ini.Number(b,true))+",OverrideSpawnLimitPercentage=True,SpawnLimitPercentage="+Ini.N(n)+")";
 case 2:bool hidden;Need(bool.TryParse(b,out hidden),"Usa True o False.");return "(EngramClassName=\""+a+"\",EngramHidden="+hidden+(c==""?"":",EngramPointsCost="+Int(c))+")";
 case 3:return "(EngramClassName=\""+a+"\",LevelToAutoUnlock="+Int(b)+")";
 case 4:return "(ItemClassString=\""+a+"\",Quantity=(MaxItemQuantity="+Int(b,1)+",bIgnoreMultiplier=True))";
 case 5:var list=new List<string>();foreach(string v in b.Split(',')){var x=v.Trim().Split(':');Need(x.Length==2,"Usa Clase:Cantidad por ingrediente.");list.Add("(ResourceItemTypeString=\""+ClassId(x[0])+"\",BaseResourceRequirement="+Int(x[1],1)+",bCraftingRequireExactResourceType=False)");}
 return "(ItemClassString=\""+a+"\",BaseCraftingResourceRequirements=("+string.Join(",",list)+"))";
 default:return "(ClassName=\""+a+"\",Multiplier="+Ini.N(Ini.Number(b))+")";}}
 const string ik="BabyCuddleIntervalMultiplier",ak="BabyImprintAmountMultiplier";
 readonly string[] gameKeys={"XPMultiplier","HarvestAmountMultiplier","TamingSpeedMultiplier","BabyMatureSpeedMultiplier"};
 readonly double[][] gameValues={new[]{1d,1,1,1},new[]{2d,3,5,10},new[]{3d,5,10,20},new[]{5d,10,20,50}};
 string stateFile,oldState,localName="",localRates="";
 string GameRates(){return string.Join("/",gameKeys.Select((k,i)=>Canonical(i==3?GetG(k,"1"):Ini.Read(Data(0),Ini.S,k,"1"))));}
 static string Canonical(string s){double n;return double.TryParse(s.Replace(',','.'),NumberStyles.Float,CultureInfo.InvariantCulture,out n)?Ini.N(n):s;}
 static string Rates(double[] v){return string.Join("/",v.Select(Ini.N));}
 int GameIndex(){var r=GameRates();if(localName!=""&&localRates==r&&profile.Items.Contains(localName))return profile.Items.IndexOf(localName);
 int idx=Array.FindIndex(gameValues,x=>Rates(x)==r);return idx<0?profile.Items.Count-1:idx;}
 string State(){return "[Profiles]\r\nLocal="+(GameRates()==localRates?localName:"")+"\r\nRates="+GameRates()+"\r\nImprint="+BreedPreset(Data(1))+"\r\n";}
 void LoadGame(){
 int j=profile.SelectedIndex;if(j<0||j==profile.Items.Count-1){profile.SelectedIndex=GameIndex();return;}
 if(j<4){for(int i=0;i<4;i++){int f=i==3?1:0;raw[f].Text=Ini.Change(Data(f),f==1?Ini.G:Ini.S,gameKeys[i],Ini.N(gameValues[j][i]));}localName=localRates="";Note("Perfil de juego en el borrador");}
 else{string pick=profile.Items[j].ToString();if(LoadPair(Path.Combine(profiles,pick))){localName=pick;localRates=GameRates();Flag();}else profile.SelectedIndex=GameIndex();}}
 ComboBox profile;ListBox snapshots;TextBox profileName;
 void Profiles(){
 L("Perfiles de juego",18,12,424,37,14);L("Historial de ambos INI",472,12,439,37,14);
 profile=C(18,58,408);profile.SelectionChangeCommitted+=(o,e)=>{try{LoadGame();}catch(Exception err){Alert(err);}};B("Cargar en borrador",18,103,223,LoadGame,true);
 L("Orden: experiencia, recolección, domesticación y crecimiento. Los cuatro perfiles incluidos cambian solo estos valores.",18,155,414,82);
 L("Nuevo perfil completo de ambos INI",18,248,410);profileName=T(18,280,408);
 B("Guardar perfil local",18,321,220,()=>{string s=profileName.Text.Trim();Need(Regex.IsMatch(s,@"^[\p{L}0-9 _-]{1,45}$"),"Usa letras, números, espacios o guiones.");
 var folder=Path.Combine(profiles,s);Need(!Directory.Exists(folder),"Ese nombre ya existe.");Directory.CreateDirectory(folder);
 for(int i=0;i<2;i++)Core.Write(Path.Combine(folder,names[i]),Data(i));File.WriteAllText(Path.Combine(folder,"ok"),"3");localName=s;localRates=GameRates();ListHistory();profile.SelectedItem=s;Note("Perfil guardado en este equipo");});
 snapshots=Put(new ListBox{BackColor=bg,ForeColor=Color.White,IntegralHeight=false},470,58,449,238);
 B("Recuperar en borrador",470,321,250,()=>{Need(snapshots.SelectedItem!=null,"Elige una copia.");LoadPair(Path.Combine(history,snapshots.Text));});
 B("Ver archivos",735,321,184,()=>{Directory.CreateDirectory(history);Server43.Explore(history);});
 L("El historial y los perfiles personalizados incluyen contraseñas y ajustes de mods. Mantenlos privados. No incluyen mundos, listas de mods de arranque ni el mapa.",18,390,894,67);}
 bool LoadPair(string folder){if(!Ask("¿Reemplazar el borrador completo, incluidas las claves, por esta versión?"))return false;
 var pair=names.Select(n=>File.ReadAllText(Path.Combine(folder,n))).ToArray();for(int i=0;i<2;i++)raw[i].Text=Ini.NL(pair[i]);localName=localRates="";ShowTab(8);return true;}
 void ListHistory(){profile.Items.Clear();profile.Items.AddRange(new object[]{"Base     1 / 1 / 1 / 1","Casual     2 / 3 / 5 / 10","Amigos     3 / 5 / 10 / 20","Acelerado     5 / 10 / 20 / 50"});snapshots.Items.Clear();
 foreach(string f in new[]{profiles,history})if(Directory.Exists(f))foreach(string p in Directory.GetDirectories(f).OrderByDescending(x=>x))if(File.Exists(Path.Combine(p,"ok"))){if(f==profiles)profile.Items.Add(Path.GetFileName(p));else snapshots.Items.Add(Path.GetFileName(p));}
 profile.Items.Add("Personalizado   ·   Tasas actuales");profile.SelectedIndex=GameIndex();}
 TextBox report;
 void Changes(){L("−  Original      +  Borrador     /     Los avisos son orientativos. Las secciones de mods pueden tener reglas propias.",18,14,904,44);
 report=T(18,62,902,383);report.Font=new Font("Consolas",10);report.ReadOnly=true;report.BackColor=bg;report.WordWrap=false;report.ScrollBars=ScrollBars.Both;}
 void Review(){var output=new StringBuilder();for(int i=0;i<2;i++){
 var s=Data(i);string w=Ini.Check(s),d=Ini.Diff(orig[i],s);
 output.AppendLine(names[i]+"    /    "+(w==""?"Sin avisos de sintaxis":"Revisar líneas")).AppendLine(w).AppendLine(d==""?"Sin cambios":d).AppendLine();}
 var advisories=new StringBuilder();
 foreach(string k in breedKeys){
 var data=Data(1);string n=Ini.Read(data,Ini.G,k,"1");
 if(Ini.Find(Ini.Rows(data),Ini.G,k).Count>1)advisories.AppendLine("Duplicado en Game.ini: "+k);
 try{double v=Ini.Number(n,k==breedKeys[4]);if(k==ak&&v>100)advisories.AppendLine("Cantidad por cuidado superior a 100. Revisa la calculadora de impronta.");
 if(k==breedKeys[4]&&v==0)advisories.AppendLine("Bono de atributos por impronta en cero.");}
 catch{advisories.AppendLine("Valor de crianza inválido: "+k);}
 }
 if(advisories.Length>0)output.Insert(0,"CRIANZA   /   Avisos del borrador\r\n"+advisories+"\r\n");
 report.Text=output.ToString();}
 async void Commit(bool restart){
 if(saving)return;
 try{
 if(Pending()){Alert(new Exception("Aplica los cambios al borrador antes de guardar."));return;}
 ShowTab(8);var candidate=new[]{Data(0),Data(1)};
 string offset=Ini.Read(candidate[0],Ini.S,"DifficultyOffset","1");
 if(offset!=Ini.Read(orig[0],Ini.S,"DifficultyOffset","1")&&Ini.Large(offset)&&!Ask(Ini.OffsetWarning))return;
 if(!Changed()&&!restart){Note("No hay cambios");return;}
 if(!Ini.Eq(Ini.Read(candidate[0],Ini.S,"RCONEnabled"),"True")&&Ini.Eq(Ini.Read(orig[0],Ini.S,"RCONEnabled"),"True"))throw new IOException("RCON es necesario para detener ASA. Mantén RCONEnabled=True.");
 if(Ini.Eq(Ini.Read(candidate[0],Ini.S,"RCONEnabled"),"True")){
 string pw=Ini.Read(candidate[0],Ini.S,"ServerAdminPassword");
 int port;Need(int.TryParse(Ini.Read(candidate[0],Ini.S,"RCONPort","27020"),out port)&&port>0&&port<=65535,"Puerto RCON inválido.");
 Need(pw.Length>0&&pw!=Ini.Read(candidate[0],Ini.S,"ServerPassword"),"RCON requiere una clave administrativa distinta de la clave de entrada.");}
 if(Ini.Read(orig[0],Ini.S,"ServerPassword")!=""&&Ini.Read(candidate[0],Ini.S,"ServerPassword")==""&&!Ask("El borrador elimina la clave de entrada. Con Playit activo, cualquiera con la dirección puede entrar. ¿Continuar?"))return;
 if(!Ask(restart?"¿Guardar el borrador e iniciar ASA? Si está activo, se solicitará el guardado y cierre por RCON.":"¿Guardar los cambios que aparecen en Revisión? Se conservará una copia anterior."))return;
 saving=true;Enabled=false;
 if(!await prepare(restart))return;
 Ini.Save(new[]{files[0],files[1],stateFile},new[]{orig[0],orig[1],oldState},new[]{candidate[0],candidate[1],State()},history,idle);oldState=State();
 orig=candidate;Written=true;Restart=restart;Flag();
 }catch(Exception e){Alert(e);return;}finally{Enabled=true;saving=false;}
 Close();}
}
