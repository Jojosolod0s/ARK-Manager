using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.Threading.Tasks;
using static Ui51;
sealed class Terminal54:DockPanel{
 readonly Manager m;
 readonly TextBlock status=Txt51("",12,muted),indicator=Txt51("",12,cyan);
 readonly TextBox search=new(){Height=31,Width=160,Margin=new Thickness(4),ToolTip="Buscar texto en la consola"};
 readonly ComboBox filter=new(){Width=125,Height=31,Margin=new Thickness(4),ItemsSource=new[]{"Todo","Errores","Avisos","Mods","Éxitos","RCON","Panel"},SelectedIndex=0};
 readonly CheckBox follow=new(){Content="Seguir",IsChecked=true,Margin=new Thickness(7,0,5,0)};
 readonly StackPanel output=Col();
 readonly ScrollViewer viewer;
 readonly TextBox command=new(){Height=35,Margin=new Thickness(4),MaxLength=512,ToolTip="Sin cheat · Tab completa · ↑ ↓ historial · Enter envía"};
 readonly TextBox answer=new(){Height=73,IsReadOnly=true,Foreground=Ink(cyan),FontFamily=new FontFamily("Consolas"),VerticalScrollBarVisibility=ScrollBarVisibility.Auto,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(4)};
 readonly StackPanel rcon=Col();
 readonly Button[] tabs=new Button[3];
 readonly Button pause,start,send;
 readonly ProgressBar steamBar572=new(){Minimum=0,Maximum=1000,Height=5,Margin=new Thickness(4),Visibility=Visibility.Collapsed,ToolTip="Bytes descargados según Steam. La validación puede continuar después del 100 %."};
 readonly bool[] paused=new bool[3];
 readonly List<string>[] lines={new(),new(),new()};
 readonly string[] previous={"","","",""};
 readonly string[] states={"","",""};
 readonly string[] colors={"#CBD4E3","#FF838C","#FFCA69","#CA9AFF","#69E4AB","#62D4FF","#69A9FF"};
 readonly DispatcherTimer poll=new(){Interval=TimeSpan.FromMilliseconds(1100)};
 int index;bool running;string lastAnswer="";string export="";
 void Top(UIElement v){SetDock(v,Dock.Top);Children.Add(v);}
 void Bottom(UIElement v){SetDock(v,Dock.Bottom);Children.Add(v);}
 internal Terminal54(Manager owner){
 m=owner;Background=Ink("#24252A");LastChildFill=true;
 var header=new DockPanel();var expand=Act("Ampliar",()=>{});expand.ToolTip="Maximizar o restaurar el administrador";
 expand.Click+=(s,e)=>{var shell=Window.GetWindow(this);if(shell==null)return;
 shell.WindowState=shell.WindowState==WindowState.Maximized?WindowState.Normal:WindowState.Maximized;};
 SetDock(expand,Dock.Right);header.Children.Add(expand);var opts=Act("⚙   Preferencias",Settings);SetDock(opts,Dock.Right);header.Children.Add(opts);header.Children.Add(Txt51("Consola",23,pale,true));Top(header);
 var bar=Row();bar.Children.Add(Act("Todas",()=>Shell52.Fleet62(2)));for(int i=0;i<3;i++){int k=i;tabs[i]=Act(new[]{"ASA  ·  RCON","SteamCMD","Playit.gg"}[i],()=>Select(k));tabs[i].Width=135;bar.Children.Add(tabs[i]);}
 start=Act("",()=>{if(index==0)m.Toggle541();else if(index==1)m.SteamStart54();else if(index==2)m.PlayStart54();});bar.Children.Add(start);Top(bar);
 status.TextWrapping=TextWrapping.Wrap;Top(status);Top(steamBar572);
 viewer=Scroll(output);viewer.HorizontalScrollBarVisibility=ScrollBarVisibility.Auto;
 pause=Act("Pausar",()=>{paused[index]=!paused[index];Select(index);});
 var tools=new WrapPanel();
 foreach(var x in new UIElement[]{Txt51("Buscar",12,muted),search,filter,follow,pause,Act("↓ Final",()=>{follow.IsChecked=true;viewer.ScrollToEnd();}),Act("Limpiar",()=>{lines[index].Clear();if(index==0){answer.Clear();lastAnswer=m.Answers54;}Draw();}),Act("Exportar",Save)})tools.Children.Add(x);Top(tools);
 Bottom(indicator);Bottom(rcon);
 var dock=new DockPanel();send=Act("Enviar RCON",Submit,true);SetDock(send,Dock.Right);dock.Children.Add(send);dock.Children.Add(command);rcon.Children.Add(answer);rcon.Children.Add(dock);
 Children.Add(Box(viewer,9,"@terminal"));
 viewer.ScrollChanged+=(o,e)=>{if(e.VerticalChange<0&&e.ExtentHeightChange==0)follow.IsChecked=false;};viewer.PreviewMouseWheel+=(o,e)=>{if(e.Delta>0)follow.IsChecked=false;};
 var hint55=new ToolTip{PlacementTarget=command,Placement=System.Windows.Controls.Primitives.PlacementMode.Top,StaysOpen=true};
 command.TextChanged+=(o,e)=>{var hint=Manager.Hint55(command.Text);hint55.Content=hint;hint55.IsOpen=command.IsKeyboardFocused&&hint!="";};
 command.LostKeyboardFocus+=(o,e)=>hint55.IsOpen=false;
 command.PreviewKeyDown+=(o,e)=>{if(e.Key==Key.Enter)Submit();else if(e.Key==Key.Up||e.Key==Key.Down)command.Text=m.Prev54(e.Key==Key.Up?-1:1);
 else if(e.Key==Key.Tab&&command.Text.Length>0)command.Text=m.Complete54(command.Text);else return;
 e.Handled=true;command.CaretIndex=command.Text.Length;};
 search.TextChanged+=(o,e)=>Draw();filter.SelectionChanged+=(o,e)=>Draw();follow.Checked+=(o,e)=>{fresh55=false;viewer.ScrollToEnd();};
 poll.Tick+=(o,e)=>Refresh54();IsVisibleChanged+=(o,e)=>{if(IsVisible){poll.Start();Refresh54();}else poll.Stop();};
 owner.ChangeTerm62=Select;owner.FocusAsa541+=()=>{paused[0]=false;search.Clear();filter.SelectedIndex=0;follow.IsChecked=true;Select(0);};owner.FormClosed+=(o,e)=>poll.Stop();Select(owner.term62);}
 void Settings(){
 var ext=new CheckBox{Content="Mostrar consola externa en los próximos inicios",IsChecked=m.external54,Margin=new Thickness(8)};
 var integrated=new CheckBox{Content="Consola integrada para los próximos inicios",IsChecked=!m.external54,Margin=new Thickness(8)};
 integrated.Click+=(o,e)=>ext.IsChecked=integrated.IsChecked!=true;
 ext.Click+=(o,e)=>integrated.IsChecked=ext.IsChecked!=true;
 var keep=new CheckBox{Content="Mantener ASA activo al cerrar ARK Manager",IsChecked=m.keep54,Margin=new Thickness(8)};
 var info=Txt51("La consola integrada es la opción predeterminada. El modo externo conserva el registro de ASA y RCON. Los servicios de Windows se gestionan por separado. Si desactivas mantener ASA, el cierre solicitará guardar y detener por RCON.",13,muted);info.TextWrapping=TextWrapping.Wrap;
 bool done=false;var box=Col(Txt51("Consolas de "+m.Name52,18,cyan,true),integrated,ext,keep,info,Row(Act("Cancelar",()=>done=true),Act("Guardar",()=>{m.Pref54(ext.IsChecked==true,keep.IsChecked==true);done=true;},true)));box.Width=535;Shell52.Overlay(box,()=>done,()=>done=true);}
 void Submit(){if(index!=0||m.Busy54||string.IsNullOrWhiteSpace(command.Text))return;m.Submit54(command.Text);command.Clear();}
 void Save(){var file=new Microsoft.Win32.SaveFileDialog{FileName=Feed54.Names[index]+"-"+DateTime.Now.ToString("yyyyMMdd-HHmm")+".txt",Filter="Texto|*.txt"};
 if(file.ShowDialog(Shell52.win)==true)File.WriteAllText(file.FileName,Manager.Sanitize(export+(index==0?"\r\n"+answer.Text:"")));}
 void Select(int i){m.term62=i;
 if(i!=1)steamBar572.Visibility=Visibility.Collapsed;if(index!=i)Look55.Enter(viewer);index=i;for(int j=0;j<3;j++){tabs[j].Foreground=Ink(i==j?cyan:muted);tabs[j].Background=Ink(i==j?"#253E4E":"#1F2026");}
 rcon.Visibility=i==0?Visibility.Visible:Visibility.Collapsed;start.Visibility=Visibility.Visible;start.Content=i==0?"Mostrar / ocultar ASA":i==1?"Instalar / validar ASA":"Iniciar Playit";
 pause.Content=paused[i]?"Reanudar":"Pausar";status.Text=states[i];Draw();Refresh54();}
 bool fresh55;
 void Draw(){
 var offset=viewer.VerticalOffset;output.Children.Clear();var selected=lines[index].Where(s=>s.Contains(search.Text.Trim(),StringComparison.OrdinalIgnoreCase)&&(filter.SelectedIndex<=0||Feed54.Kind(s)==filter.SelectedIndex)).TakeLast(400).ToArray();
 export=string.Join("\r\n",selected);
 foreach(var s in selected){var t=Txt51(s,13,colors[Feed54.Kind(s)]);t.FontFamily=new FontFamily("Consolas");t.Margin=new Thickness(3,1,3,1);output.Children.Add(t);}
 if(selected.Length==0)output.Children.Add(Txt51(lines[index].Count==0?"Esperando actividad…":"Sin coincidencias",13,muted));
 indicator.Text=Feed54.Names[index]+"    /    "+selected.Length+" líneas visibles    /    "+(paused[index]?"Pausado":"Actualización automática")+"    ·    "+(index==0?"ShooterGame.log + proceso + RCON":index==1?"Instalación, validación y versiones":"Agente y servicio local");
 if(follow.IsChecked==true)viewer.ScrollToEnd();else {viewer.ScrollToVerticalOffset(offset);if(fresh55)indicator.Text+="    ·    ↓ Nuevas líneas";}}
 bool Append(int i,int source,string text,string tag){
 var old=previous[source];if(text==old||text=="")return false;
 if(follow.IsChecked!=true)fresh55=true;previous[source]=text;var extra=Feed54.Delta(old,text);
 foreach(var raw in extra.Split('\n',StringSplitOptions.RemoveEmptyEntries).TakeLast(400))lines[i].Add(tag+Feed54.Clean(raw));
 if(lines[i].Count>800)lines[i].RemoveRange(0,lines[i].Count-800);return true;}
 async void Refresh54(){
 if(running||!IsVisible||m.IsDisposed)return;running=true;int i=index;
 try{
 send.IsEnabled=!m.Busy54;start.IsEnabled=!m.Busy54;
 var file=Feed54.FileName(m.LogDir54,i);string log=m.LogFile54;
 var result=await Task.Run(()=> (Feed54.Tail(file),i==0?Feed54.Tail(log):"",i==0?m.Asa54():i==1?m.Steam54():m.Play54()));
 if(m.IsDisposed||i!=index)return;
 string label=(result.Item3?"●  Activo":"○  Detenido")+"    /    ";
 states[i]=label+(i==0?m.Rcon54:i==1?"La validación requiere detener ASA. Se muestran los últimos registros disponibles.":"La detección local no confirma el túnel. Un servicio o agente externo puede no exponer su salida.");
 if(i==1){
 var reading=m.SteamStatus572;int ratio=m.SteamRatio572;
 steamBar572.Visibility=reading.Length>0?Visibility.Visible:Visibility.Collapsed;
 steamBar572.IsIndeterminate=reading.Length>0&&ratio<0;
 steamBar572.Value=Math.Max(0,ratio);
 if(reading.Length>0)states[i]="●  SteamCMD    /    "+reading;
 }
 status.Text=states[i];if(i==2)start.IsEnabled=!m.Busy54&&!result.Item3;
 if(paused[i])return;
 bool changed=Append(i,i,result.Item1,i==0?"[Proceso]  ":"");
 if(i==0){changed|=Append(0,3,result.Item2,"[ASA]  ");
 if(lastAnswer!=m.Answers54){lastAnswer=m.Answers54;answer.Text=Manager.Sanitize(lastAnswer);answer.ScrollToHome();
 if(answer.Text.Length>0){lines[0].Add("[RCON]  "+answer.Text.Split('\n')[0].Trim());if(lines[0].Count>800)lines[0].RemoveAt(0);changed=true;}}}
 if(changed)Draw();
 }catch(Exception ex){status.Text="No se pudo leer la consola. "+ex.Message;}finally{running=false;}}
}
