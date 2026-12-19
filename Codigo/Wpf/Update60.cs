// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Threading;
using System.Threading.Tasks;
using System.Security.Cryptography;
using static Ui51;
internal static partial class Update60{
 internal static bool Valid(string repo)=>Regex.IsMatch(repo,@"\A[A-Za-z0-9_-]+/[A-Za-z0-9_][A-Za-z0-9_.-]*\z");
 internal static bool Newer(string tag){
 if(!Regex.IsMatch(tag,@"\A[vV]?\d+\.\d+(\.\d+){0,2}\z")||!Version.TryParse(tag.TrimStart('v','V'),out var v))throw new IOException("Versión no reconocida.");
 return v>new Version(6,0,3,0);}
 internal static (string tag,string name,string hash) Read(string json){
 using var doc=JsonDocument.Parse(json);
 var root=doc.RootElement;string tag=root.GetProperty("tag_name").GetString();
 if(!Newer(tag))return(tag,"","");
 foreach(var asset in root.GetProperty("assets").EnumerateArray()){
 var name=asset.GetProperty("name").GetString();
 if(name!="ARKManager_Setup_"+tag.TrimStart('v','V')+".exe")continue;
 if(asset.TryGetProperty("digest",out var d)&&d.ValueKind==JsonValueKind.String&&Regex.IsMatch(d.GetString(),@"\Asha256:[a-fA-F0-9]{64}\z"))return(tag,name,d.GetString().Substring(7));
 }
 return(tag,"","");}
 internal static void Show(){
 var repo=Txt51(Default,15,cyan,true);
 var auto=new CheckBox{Content="Buscar nuevas versiones al iniciar",IsChecked=Core.Read(preference)!="off",Margin=new Thickness(7)};
 auto.Click+=(s,e)=>{revision++;Core.Write(preference,auto.IsChecked==true?"on":"off");};
 var state=Txt51("Consulta la última publicación estable en GitHub.",13,cyan,true);state.TextWrapping=TextWrapping.Wrap;
 var notes=new TextBox{IsReadOnly=true,TextWrapping=TextWrapping.Wrap,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Height=155,Margin=new Thickness(5),Padding=new Thickness(9)};
 var bar=new ProgressBar{Height=6,Margin=new Thickness(6),Visibility=Visibility.Collapsed,Foreground=Ink(cyan)};
 bool done=false,working=false,install=false;
 using var token=new CancellationTokenSource();using var client=new HttpClient{Timeout=TimeSpan.FromMinutes(5),MaxResponseContentBufferSize=4194304};
 client.DefaultRequestHeaders.UserAgent.ParseAdd("ARKManager/6.0.3");
 string url="",name="",hash="",release="",tag="",downloaded="";
 var page=Act("Ver publicación",()=>Process.Start(new ProcessStartInfo(release){UseShellExecute=true}));
 var check=Act("Buscar ahora",()=>{},true);
 var get=Act("Solo descargar",()=>{});
 var run=Act("Descargar e instalar",()=>{},true);
 var later=Act("Posponer 24 h",()=>{Core.Write(delay,Default+"|"+tag+"|"+DateTime.UtcNow.AddHours(24).Ticks);Indicator("");done=true;});
 var close=Act("Cerrar",()=>{if(working)token.Cancel();else done=true;});
 void State(bool busy){working=busy;auto.IsEnabled=check.IsEnabled=!busy;run.IsEnabled=get.IsEnabled=!busy&&url!="";later.IsEnabled=!busy&&tag!=""&&Newer(tag);page.IsEnabled=!busy&&release!="";close.Content=busy?"Cancelar":"Cerrar";bar.Visibility=busy?Visibility.Visible:Visibility.Collapsed;bar.IsIndeterminate=busy;}
 void Apply(string id,string json){
 var result=Read(json);tag=result.tag;release="https://github.com/"+id+"/releases/tag/"+tag;notes.Text=Notes(json);
 if(!Newer(tag)){Indicator("");state.Text="Estás al día · última publicación "+tag;return;}
 state.Text="Nueva versión "+tag;
 if(!Snoozed(Core.Read(delay),id,tag,DateTime.UtcNow.Ticks))Indicator(tag);
 if(result.name==""){state.Text+=" · Falta el instalador con SHA-256. Revisa la publicación.";return;}
 name=result.name;hash=result.hash;url="https://github.com/"+id+"/releases/download/"+tag+"/"+name;}
 check.Click+=async(s,e)=>{
 try{
 var id=Default;
 revision++;url=release=tag="";State(true);state.Text="Consultando publicación estable…";
 var json=await client.GetStringAsync("https://api.github.com/repos/"+id+"/releases/latest",token.Token);
 Apply(id,json);Session602.Set("Consulta",DateTime.Now.ToString("dd/MM/yyyy HH:mm"));savedRepo=id;cached=json;
 }catch(Exception ex){state.Text="No se pudo consultar GitHub. "+ex.Message;}finally{State(false);if(token.IsCancellationRequested)done=true;}};
 async Task Fetch(bool apply){
 string part=null;
 try{
 string dest;
 if(apply){
 if(Busy())throw new IOException("Detén ASA y SteamCMD antes de instalar.");
 if(Model52.MessageBox.Show("¿Descargar "+tag+" desde "+Default+" y ejecutar el instalador? El panel se cerrará al verificar la descarga. Solo continúa si confías en el autor. "+(Data595.Installed60?"":"Se instalará la edición para Windows y se conservará tu carpeta portátil."),"Actualizar ARK Manager",Model52.MessageBoxButtons.YesNo)!=Model52.DialogResult.Yes)return;
 var folder=Path.Combine(Data595.Local,"Actualizaciones",Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);dest=Path.Combine(folder,name);
 }else{
 var dlg=new Microsoft.Win32.SaveFileDialog{FileName=name,Filter="Instalador de Windows|*.exe"};
 if(dlg.ShowDialog(Shell52.win)!=true)return;dest=dlg.FileName;}
 if(File.Exists(dest))throw new IOException("Elige otro nombre de archivo.");
 State(true);state.Text="Descargando "+name;
 part=dest+".part-"+Guid.NewGuid().ToString("N");
 using var response=await client.GetAsync(url,HttpCompletionOption.ResponseHeadersRead,token.Token);
 response.EnsureSuccessStatusCode();
 using var input=await response.Content.ReadAsStreamAsync(token.Token);
 long total=response.Content.Headers.ContentLength??0,got=0;var buffer=new byte[131072];
 using(var output=File.Open(part,FileMode.CreateNew,FileAccess.Write)){
 int n;while((n=await input.ReadAsync(buffer,token.Token))>0){
 got+=n;if(got>536870912)throw new IOException("El instalador supera 512 MiB.");
 await output.WriteAsync(buffer.AsMemory(0,n),token.Token);
 if(total>0){bar.IsIndeterminate=false;bar.Value=100d*got/total;}
 state.Text="Descargando   "+(got/1048576d).ToString("0.0")+" MiB"+(total>0?"   ·   "+bar.Value.ToString("0")+" %":"");}}
 state.Text="Verificando SHA-256…";
 if(!await Task.Run(()=>ValidFile(part,hash)))throw new IOException("La suma SHA-256 no coincide. Descarga descartada.");
 token.Token.ThrowIfCancellationRequested();File.Move(part,dest);state.Text="Descarga verificada en "+dest;
 if(apply){if(Busy())throw new IOException("ASA o SteamCMD se ha iniciado. Actualización aplazada.");downloaded=dest;install=done=true;}
 }catch(Exception ex){state.Text=ex.Message;}finally{try{if(part!=null&&File.Exists(part))File.Delete(part);}catch{}State(false);if(token.IsCancellationRequested)done=true;}
 }
 get.Click+=async(s,e)=>await Fetch(false);run.Click+=async(s,e)=>await Fetch(true);
 if(savedRepo==Default&&cached!="")Apply(savedRepo,cached);
 State(false);
 var view=Col(Txt51("Actualizar ARK Manager",22,pale,true),Txt51("6.0.3   /   "+(Data595.Installed60?"Instalada":"Portátil"),14,cyan),Txt51("Repositorio oficial · GitHub"),repo,auto,Row(check,page,later),state,Txt51("Novedades",14,pale,true),notes,bar,Row(run,get,close));view.Width=660;
 Shell52.Overlay(view,()=>done,()=>{if(working)token.Cancel();else done=true;});
 if(install){if(Shell52.Close601()){pending=downloaded;expected=hash;}else Model52.MessageBox.Show("Guarda los cambios y cierra el panel. El instalador verificado está en "+downloaded);}
 }
}
