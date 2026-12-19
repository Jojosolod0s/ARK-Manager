// SPDX-License-Identifier: GPL-3.0-only
using System;
using Model52;
using System.Drawing;
using System.Linq;

partial class Editor {
 bool breedDirty,reading;
 ComboBox animal,mode,quick;
 Label estimate,warning;
 TextBox target4,baseAge,baseEgg;
 TextBox[] inputs=new TextBox[5];
 static readonly string[] breedKeys={"BabyMatureSpeedMultiplier","EggHatchSpeedMultiplier",ik,ak,"BabyImprintingStatScaleMultiplier"};
 static readonly int[] speeds={1,10,50,100,250,500,1000};
 static readonly double[] intervals={1,0.1,0.02,0.01,0.004,0.002,0.001};
 static readonly string[] species={"Rex","Raptor","Giganotosaurus","Ankylosaurus","Argentavis","Personalizada"};
 // Minutes at standard rates; rounded. ARK Wiki, Table of Incubation Breeding.
 static readonly int[] age={5555,2222,14639,2923,3267};
 static readonly int[] egg={299,119,2999,157,176};
 static int BreedPreset(string s){
 for(int j=0;j<speeds.Length;j++){
 var vals=new[]{(double)speeds[j],speeds[j],intervals[j],j==0?1:Recommended(speeds[j],intervals[j],age.Max())};
 if(Enumerable.Range(0,4).All(k=>Canonical(Ini.Read(s,Ini.G,breedKeys[k],"1"))==Ini.N(vals[k])))return j;}
 return speeds.Length;}
 internal static double Recommended(double speed,double iv,double ageMinutes){
 return Math.Max(1,Math.Ceiling(ageMinutes/speed/(480*iv)));}
 static string Duration(double minutes){
 if(minutes>525600)return "> 1 año";
 if(minutes*60<1)return "< 1 s";
 long n=(long)Math.Round(minutes*60);
 return (n>=86400?n/86400+" d ":"")+(n>=3600?n/3600%24+" h ":"")+(n>=60?n/60%60+" min ":"")+n%60+" s";}
 void Imprint(){
 L("Especie de referencia",18,10,230,23);animal=C(18,39,220,species);
 L("Crecimiento base (min)",252,10,198,23);baseAge=T(252,39,190);
 L("Incubación o gestación (min)",455,10,233,23);baseEgg=T(455,39,225);
 L("Objetivo adulto (min)",694,10,215,22);target4=T(694,39,80);target4.Text="10";
 B("Calcular ×",785,36,134,()=>{var v=Math.Round(Ini.Number(baseAge.Text)/Ini.Number(target4.Text),8);Need(v>0&&v<=1000000,"Elige otro tiempo objetivo.");inputs[0].Text=Ini.N(v);});
 L("Perfil global de crianza",18,83,295,24);
 mode=C(18,112,284,"Original ×1","Casual ×10","Amigos ×50","Rápido ×100","Muy rápido ×250","Exprés ×500","Acelerado ×1000","Personalizado");
 L("Ajustar solo la impronta",320,83,325,24);
 quick=C(320,112,322,"Seleccionar ajuste…","Original · 8 horas","Un cuidado · 4 min 48 s","Exprés · 29 segundos","Tranquila · 24 minutos","Frecuente · 12 minutos");
 B("Un cuidado para esta cría",659,105,260,OneCare);
 string[] names4={"Crecimiento ×","Incubación ×","Intervalo ×","Impronta ×","Bono atributos ×"};
 for(int i=0;i<5;i++){
 int x=18+182*i;var caption=L(names4[i],x,159,171,23);inputs[i]=T(x,187,166);
 AttachHelp(i,caption);inputs[i].TextChanged+=(o,e)=>{if(!reading){if(o!=inputs[4]){mode.SelectedIndex=speeds.Length;quick.SelectedIndex=0;}Edited();}};}
 estimate=L("",18,230,904,57,11);estimate.ForeColor=mint;
 warning=L("",18,288,899,48);warning.ForeColor=Color.FromArgb(255,205,130);
 guide=L("Pasa el mouse sobre un multiplicador o selecciónalo con Tab para consultar su función.",18,339,902,47);
 guide.ForeColor=Color.FromArgb(155,201,246);
 B("Comparar especies y perfiles",18,400,285,Compare42);L("Estimaciones globales para crías nuevas sin eventos.",316,390,305,67);
 B("Aplicar al borrador",634,400,282,ApplyBreed,true);
 animal.SelectedIndexChanged+=(o,e)=>{int j=animal.SelectedIndex;if(j<0)return;bool manual=j==age.Length;baseAge.ReadOnly=baseEgg.ReadOnly=!manual;
 if(!manual){baseAge.Text=age[j].ToString();baseEgg.Text=egg[j].ToString();}PreviewBreed();};
 baseAge.TextChanged+= (o,e)=>PreviewBreed();baseEgg.TextChanged+=(o,e)=>PreviewBreed();
 mode.SelectionChangeCommitted+=(o,e)=>SetMode(mode.SelectedIndex);
 quick.SelectionChangeCommitted+=(o,e)=>{try{SetQuick(quick.SelectedIndex);}catch(Exception ex){Alert(ex);}};
 help.SetToolTip(animal,"La especie sirve para calcular tiempos. Los ajustes se aplican a todo el servidor.");
 help.SetToolTip(baseAge,"Minutos desde que nace hasta que llega a adulta a velocidad normal. Para editar, elige Personalizada.");
 help.SetToolTip(baseEgg,"Duración base del huevo o embarazo en minutos. Elige Personalizada para cambiarla.");
 help.SetToolTip(target4,"Minutos que quieres desde el nacimiento hasta la edad adulta. Pulsa Calcular × para obtener el multiplicador.");
 help.SetToolTip(mode,"Ajusta crecimiento, incubación, intervalo y cantidad por cuidado. Conserva el bono de atributos.");
 help.SetToolTip(quick,"Cambia únicamente el intervalo entre cuidados y el progreso por cuidado.");
 animal.SelectedIndex=-1;animal.SelectedIndex=0;}
 void SetMode(int j){
 if(j<0||j>=speeds.Length)return;
 reading=true;inputs[0].Text=inputs[1].Text=speeds[j].ToString();inputs[2].Text=Ini.N(intervals[j]);inputs[3].Text=j==0?"1":Ini.N(Recommended(speeds[j],intervals[j],age.Max()));mode.SelectedIndex=j;quick.SelectedIndex=0;reading=false;Edited();}
 void SetQuick(int j){
 if(j<=0)return;
 double iv=new[]{1d,1,.01,.001,.05,.025}[j];
 double n=j==2||j==3?Recommended(Ini.Number(inputs[0].Text),iv,Math.Max(age.Max(),Ini.Number(baseAge.Text))):j==4?2:1;
 reading=true;inputs[2].Text=Ini.N(iv);inputs[3].Text=Ini.N(n);mode.SelectedIndex=speeds.Length;reading=false;Edited();}
 void OneCare(){
 double duration=Ini.Number(baseAge.Text)/Ini.Number(inputs[0].Text);
 double iv=Math.Round(Math.Min(1,duration/(480*3)),10);
 Need(iv>0,"Tiempo demasiado corto.");inputs[2].Text=Ini.N(iv);inputs[3].Text=Ini.N(Recommended(Ini.Number(inputs[0].Text),iv,Ini.Number(baseAge.Text)));}
 void Edited(){breedDirty=true;PreviewBreed();Note("Crianza pendiente de aplicar");}
 void ReadBreed(){
 reading=true;for(int j=0;j<5;j++)inputs[j].Text=GetG(breedKeys[j],"1");
 mode.SelectedIndex=BreedPreset(Data(1));quick.SelectedIndex=0;reading=breedDirty=false;PreviewBreed();}
 double[] Values4(){
 var a=inputs.Select((v,i)=>Ini.Number(v.Text,i==4)).ToArray();
 Need(a.All(x=>x<=1000000),"El máximo del formulario es 1000000.");
 return a;}
 void ApplyBreed(){
 var a=Values4();var s=Data(1);
 for(int i=0;i<5;i++)if(Canonical(GetG(breedKeys[i],"1"))!=Ini.N(a[i]))s=Ini.Change(s,Ini.G,breedKeys[i],Ini.N(a[i]));
 raw[1].Text=s;ReadBreed();Note("Crianza aplicada al borrador");}
 void PreviewBreed(){
 if(reading)return;
 try{var v=Values4();double grow=Ini.Number(baseAge.Text)/v[0],hatch=Ini.Number(baseEgg.Text,true)/v[1],first=v[2]*480;
 double total=Math.Floor(grow/first+1e-9),per=total<1?0:Math.Min(100,100*v[3]/total),n=per==0?0:Math.Ceiling(100/per-1e-9);
 estimate.Text="Adulto en "+Duration(grow)+"      /      Incubación o gestación  "+Duration(hatch)+"      /      Primer cuidado  "+Duration(first)
 +"\r\nProgreso por cuidado  "+per.ToString("0.##")+" %      /      Cuidados para 100 %  "+(n==0?"—":n.ToString("0"))+"      /      Bono base estimado  +"+(20*v[4]).ToString("0.##")+" %";
 warning.Text=first>=grow?"La cría puede madurar antes del primer cuidado. Reduce el intervalo.":n*first>=grow?"Falta margen para completar la impronta. Aumenta la cantidad o reduce el intervalo.":v[3]>100?"Cantidad alta. Usa «Un cuidado para esta cría» para calcular un valor menor.":"Margen para atender los cuidados: "+Duration(grow-n*first)+". La bonificación se estima al 100 % de impronta.";
 }catch(Exception e){estimate.Text="Revisa los valores de la calculadora.";warning.Text=e.Message;}}
}

partial class Editor {
 Label guide;
 static readonly string[][] tips4={
 new[]{"Crecimiento","Controla cuánto tarda la cría en llegar a adulta.","Al subir tarda menos. Al bajar tarda más y permite más cuidados.","A ×500, un Rex tarda unos 11 min desde que nace."},
 new[]{"Incubación","Ajusta la velocidad de incubación del huevo o de gestación.","Al subir nace antes. Al bajar hay que esperar más.","A ×2 se reduce a la mitad la espera hasta el nacimiento."},
 new[]{"Intervalo","Multiplica el tiempo de espera entre solicitudes de cuidado.","Al subir se alarga la espera. Al bajar se acorta.","Con 0.002, el primer cuidado tarda unos 58 s sobre una base de 8 h."},
 new[]{"Impronta","Multiplica el porcentaje de impronta obtenido en cada cuidado.","Al subir hacen falta menos cuidados. Al bajar pueden hacer falta más.","Si un cuidado da 10 %, a ×2 dará 20 %. El progreso se limita al 100 %."},
 new[]{"Bono de atributos","Modifica el beneficio de la impronta en los atributos compatibles.","Al subir aumenta el bono. Al bajar se reduce. En 0 se desactiva.","A ×2, un bono base del 20 % pasa al 40 % con impronta completa."}
 };
 void AttachHelp(int i,Label cap){
 var t=tips4[i];string tooltip=t[0]+"   /   "+breedKeys[i]+"\r\n"+string.Join("\r\n",t.Skip(1));
 foreach(Control c in new Control[]{inputs[i],cap}){
 help.SetToolTip(c,tooltip);c.AccessibleName=t[0];c.AccessibleDescription=t[1]+" "+t[2];
 EventHandler show=(o,e)=>{if(guide!=null)guide.Text=t[0]+"   /   "+t[1]+" "+t[2];};
 c.MouseEnter+=show;c.Enter+=show;}
 }
}
