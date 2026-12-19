// SPDX-License-Identifier: GPL-3.0-only
using System;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Threading.Tasks;
using static Ui51;
internal static partial class Data595{
 internal static bool Installed60=>Server43.Same(Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory),Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Programs","ARK Manager ASA"));
 internal static bool Prepare60(){
 if(!Installed60||Ready(Target))return true;
 if(Directory.Exists(Target)||File.Exists(Target))throw new IOException("Hay datos sin confirmar en "+Target+". No se reemplazaron. Revisa la carpeta.");
 var choice=MessageBox.Show("¿Importar Panel41 y Copias desde una versión portátil?\n\nSí    Elige la carpeta del administrador anterior. Se conservará el original.\nNo    Empieza con preferencias nuevas y conserva el catálogo existente.\nCancelar    Decide en el siguiente inicio.","ARK Manager 6.0.3 · Primer inicio",MessageBoxButton.YesNoCancel,MessageBoxImage.Question,MessageBoxResult.Cancel);
 if(choice==MessageBoxResult.Cancel)return false;
 Directory.CreateDirectory(Local);
 if(choice==MessageBoxResult.No){
 var stage=Target+".tmp-"+Guid.NewGuid().ToString("N");
 try{Directory.CreateDirectory(Path.Combine(stage,"Panel41"));Directory.CreateDirectory(Path.Combine(stage,"Copias"));File.WriteAllText(Path.Combine(stage,"Listo595.txt"),"6.0.3");Directory.Move(stage,Target);}finally{if(Directory.Exists(stage))Directory.Delete(stage,true);}
 return true;}
 var dialog=new Microsoft.Win32.OpenFolderDialog{Title="Elige la carpeta que contiene Panel41 y Copias"};
 if(dialog.ShowDialog()!=true)return false;
 var source=dialog.FolderName;
 if(!Directory.Exists(Path.Combine(source,"Panel41"))||!Directory.Exists(Path.Combine(source,"Copias")))throw new IOException("Elige la carpeta que contiene Panel41 y Copias. Vuelve a abrir el programa para intentarlo.");
 var info=new TextBlock{Text="Comprobando espacio…",Margin=new Thickness(12)};
 var bar=new ProgressBar{IsIndeterminate=true,Height=6,Margin=new Thickness(12)};
 var stop=new Button{Content="Cancelar",Margin=new Thickness(12),Height=32};
 var win=new Window{Title="ARK Manager 6.0.3 · Importar datos",Width=475,Height=190,WindowStartupLocation=WindowStartupLocation.CenterScreen,ResizeMode=ResizeMode.NoResize,Content=Col(info,bar,stop)};
 bool done=false,success=false;
 using var cancel=new CancellationTokenSource();
 stop.Click+=(s,e)=>cancel.Cancel();
 win.Closing+=(s,e)=>{if(!done){e.Cancel=true;cancel.Cancel();}};
 win.Loaded+=async(s,e)=>{
 try{
 var progress=new Progress<string>(t=>info.Text=t);
 await Task.Run(()=>Migrate(source,Target,Catalog,cancel.Token,(a,b,c)=>((IProgress<string>)progress).Report("Verificando archivos   "+a+" / "+b)));
 success=true;
 }catch(OperationCanceledException){}catch(Exception ex){Log(ex);MessageBox.Show(win,ex.Message,"Importación incompleta");}
 finally{done=true;win.Close();}
 };
 win.ShowDialog();return success;
 }
}
