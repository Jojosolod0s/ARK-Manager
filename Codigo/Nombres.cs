// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Model52;
using System.Drawing;
using System.Runtime.Serialization.Json;

public sealed class PluginInfo411 { public string FriendlyName { get;set; } }
partial class Manager {
 const string formUrl="https://forms.monday.com/forms/dce5ccb7afda9a1c21dab1a1aa1d84eb?r=use1";
 string cacheFile{get{return Path.Combine(local41,"Mods.tsv");}}
 string aliasFile{get{return Path.Combine(local41,"Alias.tsv");}}
 readonly Dictionary<string,string> aliases=new Dictionary<string,string>();
 readonly HashSet<string> checked411=new HashSet<string>();
 bool looking,again,forceNext;
 int generation;
 Label nameStatus;
 static string CleanName(string value){
 string s=Regex.Replace(value??"",@"[\p{Cc}\p{Cf}]+"," ").Trim();
 return s.Length>170?s.Substring(0,170):s;}
 static void ReadNames(string f,Dictionary<string,string> names){
 try{foreach(var line in Ini.Rows(Core.Read(f))){var x=line.Split('\t');if(x.Length==2&&IsId41(x[0])&&CleanName(x[1])!="")names[x[0]]=CleanName(x[1]);}}catch(IOException){}catch(UnauthorizedAccessException){}}
 static void WriteNames(string f,Dictionary<string,string> names){
 Core.Write(f,string.Join("\r\n",names.Where(p=>IsId41(p.Key)&&CleanName(p.Value)!="").OrderBy(p=>p.Key).Select(p=>p.Key+"\t"+CleanName(p.Value))));}
 string Title411(string id){
 if(aliases.ContainsKey(id))return aliases[id];
 return modNames.ContainsKey(id)?modNames[id]:"Nombre pendiente";}
 internal static string Payload411(IEnumerable<string> ids){
 var a=ids.Distinct().ToArray();int n;
 Require(a.Length>0&&a.Length<=25&&a.All(id=>IsId41(id)&&int.TryParse(id,out n)),"Revisa los ID de la consulta.");
 return "{\"modIds\":["+string.Join(",",a)+"]}";}
 internal static Dictionary<string,string> Filter411(IEnumerable<string> ids,CfMod[] mods411){
 var keep=new HashSet<string>(ids);var map=new Dictionary<string,string>();
 foreach(var m in mods411)if(m!=null&&m.gameId==83374&&keep.Contains(m.id.ToString())&&CleanName(m.name)!="")map[m.id.ToString()]=CleanName(m.name);
 return map;}
 static string ReadPlugin(string file){
 try{var info=new FileInfo(file);if(!info.Exists||info.Length>512000||(info.Attributes&FileAttributes.ReparsePoint)!=0)return "";
 using(var input=new MemoryStream(Encoding.UTF8.GetBytes(File.ReadAllText(file)))){
 var plugin=(PluginInfo411)new DataContractJsonSerializer(typeof(PluginInfo411)).ReadObject(input);
 return CleanName(plugin.FriendlyName);}}catch{return "";}}
 internal static Dictionary<string,string> Local411(string[] folders,string[] ids){
 var output=new Dictionary<string,string>();var wanted=new HashSet<string>(ids);
 foreach(string root411 in folders){
 try{if(!Directory.Exists(root411))continue;
 foreach(var folder in Directory.GetDirectories(root411)){
 var match=Regex.Match(Path.GetFileName(folder),@"^(\d+)(?:[_-]\d+)?$");
 if(!match.Success||!wanted.Contains(match.Groups[1].Value))continue;
 string id=match.Groups[1].Value;
 try{if((File.GetAttributes(folder)&FileAttributes.ReparsePoint)!=0)continue;
 var paths=new[]{folder}.Concat(Directory.GetDirectories(folder).Where(d=>(File.GetAttributes(d)&FileAttributes.ReparsePoint)==0).Take(24));
 foreach(string d in paths){
 var hits=Directory.GetFiles(d,"*.uplugin");if(hits.Length!=1)continue;
 string value=ReadPlugin(hits[0]);if(value!=""){output[id]=value;break;}}
 }catch(IOException){}catch(UnauthorizedAccessException){}
 }}catch(IOException){}catch(UnauthorizedAccessException){}
 }return output;}
 static string Explain411(Exception ex){
 var err=ex as WebException;
 if(err!=null){var res=err.Response as HttpWebResponse;
 if(res!=null){int status=(int)res.StatusCode;res.Close();
 if(status==401||status==403)return "Clave rechazada o sin permiso para ASA.";
 if(status==429)return "Límite de solicitudes. Inténtalo más tarde.";
 return "Error HTTP "+status+". Inténtalo de nuevo.";}
 return "No hay conexión con CurseForge.";}
 return "No se pudieron leer los datos. Revisa los ID y la conexión.";}
 void Label411(string msg){
 if(IsDisposed)return;
 nameStatus.Text=msg;
 if(hub!=null&&!hub.IsDisposed&&hub.Visible&&areas[4].Visible)Status41(msg);}
 void UseKey411(string key,bool force){
 key=key.Trim();Require(!Regex.IsMatch(key,@"[\s\p{Cc}]"),"La clave contiene espacios o saltos de línea.");
 bool changed=key!=sessionKey;
 if(changed){sessionKey=key;generation++;checked411.Clear();}
 if(force||changed)Resolve411(true);
 }
 async void Resolve411(bool force=false){
 if(!IsHandleCreated||IsDisposed)return;
 if(looking){again=true;forceNext|=force;return;}
 var all=mods.Items.Cast<string>().ToArray();
 if(all.Length==0){Label411("Lista vacía. Añade un ID para buscar su nombre.");return;}
 var key=sessionKey;int version=generation;looking=true;string issue="";
 try{
 Label411("Consultando nombres de mods…");
 string[] ids=all.Where(i=>force||!modNames.ContainsKey(i)).ToArray();
 var local=await Task.Run(()=>Local411(new[]{game+@"\ShooterGame\Binaries\Win64\ShooterGame\Mods\83374",game+@"\ShooterGame\Mods\83374",game+@"\ShooterGame\Saved\Mods\83374"},ids));
 if(IsDisposed||generation!=version)return;
 foreach(var x in local)if(!modNames.ContainsKey(x.Key))modNames[x.Key]=x.Value;
 mods.Invalidate();
 var pending=all.Where(id=>{int n;return int.TryParse(id,out n)&&(force||(!modNames.ContainsKey(id)&&!checked411.Contains(id)));}).ToArray();
 if(key!="")for(int i=0;i<pending.Length;i+=25){
 var batch=pending.Skip(i).Take(25).ToArray();
 try{
 var found=await Task.Run(()=>Filter411(batch,Decode41(Download41("https://api.curseforge.com/v1/mods",key,Payload411(batch)))));
 if(IsDisposed||generation!=version)return;
 foreach(var item in found)modNames[item.Key]=item.Value;
 foreach(string id in batch)checked411.Add(id);
 mods.Invalidate();
 }catch(Exception e){if(IsDisposed||generation!=version)return;issue=Explain411(e);break;}}
 if(IsDisposed||generation!=version)return;
 if(local.Count>0||key!=""&&pending.Length>0)try{WriteNames(cacheFile,modNames);}catch{issue="No se pudo guardar la caché local.";}
 int total=all.Count(id=>aliases.ContainsKey(id)||modNames.ContainsKey(id));
 Label411(total+" / "+all.Length+" con nombre. "+(issue!=""?issue:key==""?"Sin clave. Usa Catálogo o doble clic para asignar un nombre.":total==all.Length?"Nombres disponibles.":"Revisa los ID o asigna un nombre con doble clic."));
 }catch(Exception ex){if(!IsDisposed)Label411(Explain411(ex));}
 finally{looking=false;if(again&&!IsDisposed){bool run=forceNext;again=forceNext=false;Resolve411(run);}}
 }
 void Alias411(){
 if(mods.SelectedIndex<0)return;string id=mods.SelectedItem.ToString();
 using(var f=new Form{Icon=AppIcon42.MainIcon,Text="Nombre local   /   "+id,ClientSize=new Size(490,195),StartPosition=FormStartPosition.CenterParent,Font=Font,ForeColor=Color.White,BackColor=panel,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false}){
 L("Escribe un alias. Déjalo vacío para volver al nombre detectado.",16,18,457,10,47,f);
 var field=Put(new TextBox{MaxLength=120,ForeColor=Color.White,BackColor=box,Text=aliases.ContainsKey(id)?aliases[id]:""},17,73,450,30,f);
 f.AcceptButton=B("Guardar alias",17,124,204,()=>f.DialogResult=DialogResult.OK,true,f);
 f.CancelButton=B("Cancelar",246,124,222,()=>f.DialogResult=DialogResult.Cancel,false,f);
 if(f.ShowDialog(this)!=DialogResult.OK)return;
 string alias=CleanName(field.Text);var draft=new Dictionary<string,string>(aliases);
 if(alias=="")draft.Remove(id);else draft[id]=alias;
 WriteNames(aliasFile,draft);aliases.Clear();foreach(var pair in draft)aliases[pair.Key]=pair.Value;mods.Invalidate();Resolve411();}
 }
}
