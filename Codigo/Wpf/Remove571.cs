using System;
using System.Linq;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Threading.Tasks;
using static Ui51;
partial class Servers43{
 async void Remove571(Server43 item){
   if(copying||guiding57||!profiles.Contains(item))return;
   bool locked=false;
   try{
     Stopped();if(Cluster61.Load().Find(item)!=null)throw new IOException("Quita el mapa del clúster antes de eliminarlo.");
     var dirs=Removal571.Targets(item,profiles,AppContext.BaseDirectory);
     int decision=0;
     var form=Col(Txt51("Eliminar servidor",21,"#FF9D9D",true),Txt51(item.Name,17,pale,true));
     form.Width=660;
     void Line(string value){var t=Txt51(value,13,muted);t.TextWrapping=TextWrapping.Wrap;form.Children.Add(t);}
     Line("Se quitará este perfil del catálogo junto con su instalación, partida, jugadores, mods y configuración de juego en las siguientes carpetas.");
     foreach(var dir in dirs)Line(dir);
     Line("Mover a Eliminados conserva la carpeta principal. Desvincular deja todos los archivos en su sitio.");
     var permanent=new CheckBox{Content="Borrar definitivamente y liberar espacio",Margin=new Thickness(6,11,6,8)};
     var explanation=Txt51("",13,cyan,true);explanation.TextWrapping=TextWrapping.Wrap;
     var typed=new TextBox{Height=34,Margin=new Thickness(5)};
     form.Children.Add(permanent);form.Children.Add(explanation);
     Line("Escribe exactamente el nombre del servidor para confirmar.");
     form.Children.Add(typed);
     var accept=Act("Mover a Eliminados",()=>{if(typed.Text==item.Name)decision=1;});
     void Update(){
       bool purge=permanent.IsChecked==true;
       accept.IsEnabled=typed.Text==item.Name;
       accept.Content=purge?"Eliminar definitivamente":"Mover a Eliminados";
       accept.Foreground=Ink(purge?"#FF999B":cyan);
       explanation.Text=purge?"Se borrará TODA la carpeta principal, incluidos ASA, SteamCMD y todos los archivos adicionales, incluso documentos personales. Guarda una copia externa antes de continuar.\n"+item.Home:"Se puede recuperar. No libera espacio. Destino  "+Path.Combine(item.Home,"Eliminados");
     }
     permanent.Click+=(o,e)=>{typed.Clear();Update();};typed.TextChanged+=(o,e)=>Update();Update();
     form.Children.Add(Row(Act("Cancelar",()=>decision=-1),accept));
     Shell52.Overlay(form,()=>decision!=0,()=>decision=-1);
     if(decision!=1||typed.Text!=item.Name||!profiles.Contains(item))return;
     bool erase=permanent.IsChecked==true;
     if(erase&&!Confirm("¿Borrar definitivamente la carpeta completa de "+item.Name+" y todo su contenido?\n"+item.Home+"\nEsta acción no se puede deshacer."))return;
     Stopped();if(Cluster61.Load().Find(item)!=null)throw new IOException("Quita el mapa del clúster antes de eliminarlo.");Forget62(item);Stopped();
     copying=true;locked=true;Enabled=false;feedback.Text="Comprobando archivos de "+item.Name+"…";
     if(erase)await Task.Run(()=>{Delete573.Guard(item,profiles,AppContext.BaseDirectory,catalog);Removal571.Inspect(item.Home);});
     Stopped();if(Cluster61.Load().Find(item)!=null)throw new IOException("Quita el mapa del clúster antes de eliminarlo.");
     if(!dirs.SequenceEqual(Removal571.Targets(item,profiles,AppContext.BaseDirectory)))throw new IOException("La instalación cambió. Revisa la ruta y vuelve a intentarlo.");
     var remaining=profiles.Where(p=>p!=item).ToList();
     if(erase)Delete573.Guard(item,profiles,AppContext.BaseDirectory,catalog);
     var target=erase?Delete573.Stage(item,()=>Server43.Store(catalog,remaining)):Removal571.Stage(item,dirs,()=>Server43.Store(catalog,remaining));
     profiles=remaining;RefreshList(0);
     if(erase){
       try{await Task.Run(()=>Delete573.Purge(target));}
       catch(Exception ex){throw new IOException("Se quitó el perfil. El borrado quedó incompleto en "+target+". "+ex.Message);}
       feedback.Text="Carpeta principal eliminada · "+item.Name;
     }else{
       feedback.Text="Servidor retirado · "+target;
       if(Confirm("Servidor movido a "+target+". Para recuperarlo, devuelve las carpetas a "+item.Game+" y vincula la instalación. ¿Abrir la carpeta ahora?"))Server43.Explore(target);
     }
   }catch(Exception ex){feedback.Text=ex.Message;Warn(ex.Message);}
   finally{if(locked){copying=false;Enabled=true;}}
 }
}
