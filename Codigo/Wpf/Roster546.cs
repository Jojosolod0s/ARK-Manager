using System;
using System.Linq;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Text.RegularExpressions;
using static Ui51;
partial class Manager{
 internal string[] Players546(int id)=>pid==id && online.Text!="—" && DateTime.UtcNow-lastPlayersD<TimeSpan.FromSeconds(40)
    ?namesD.Values.OrderBy(x=>x).ToArray():null;
 internal static string[] Parse546(string raw){
   var list=Core.Players(raw);
   if(list.Length==0&&!Regex.IsMatch(raw,"(?i)no players|no player|^0 players"))return null;
   return list.Select(PlayerD).OrderBy(x=>x).ToArray();
 }
 internal static string[] Query546(Server43 server,int pid614){
   try{
     var cfg=Core.Read(Path.Combine(server.Game,"ShooterGame","Saved","Config","WindowsServer","GameUserSettings.ini"));
     if(!string.Equals(Ini.Read(cfg,Ini.S,"RCONEnabled"),"true",StringComparison.OrdinalIgnoreCase))return null;
     var key=Ini.Read(cfg,Ini.S,"ServerAdminPassword");
     if(key.Length==0||!int.TryParse(Ini.Read(cfg,Ini.S,"RCONPort","27020"),out int port))return null;
     using var proc=System.Diagnostics.Process.GetProcessById(pid614);return Parse546(Rcon614.Send(server,proc,port,key,"ListPlayers"));
   }catch{return null;}
 }
}
static partial class Shell52{
 static Action<string[],string> Roster546(DockPanel head){
   var count=Txt51("— jugadores",12,cyan,true);
   var chip=new Border{Background=Ink("#213748"),CornerRadius=new CornerRadius(13),Padding=new Thickness(8,0,8,0),Margin=new Thickness(0,0,6,0),VerticalAlignment=VerticalAlignment.Center,Child=count};
   var tip=new ToolTip{Background=Ink("#20242C"),BorderBrush=Ink("#445363"),Padding=new Thickness(12),Foreground=Ink(pale)};
   chip.ToolTip=tip;ToolTipService.SetInitialShowDelay(chip,180);ToolTipService.SetShowDuration(chip,60000);
   System.Windows.Shell.WindowChrome.SetIsHitTestVisibleInChrome(chip,true);
   DockPanel.SetDock(chip,Dock.Right);head.Children.Add(chip);
   string previous=null;
   return (names,state)=>{
     var text=names==null?(state=="Listo para jugar"?"Esperando datos de RCON":state):names.Length==0?"Sin jugadores conectados":"Jugadores conectados\n"+string.Join("\n",names.Select(x=>"•  "+x));
     if(previous==text)return;previous=text;
     count.Text=names==null?"— jugadores":names.Length==1?"1 jugador":names.Length+" jugadores";
     var grid=new WrapPanel{Orientation=Orientation.Vertical,Height=Math.Min(SystemParameters.WorkArea.Height*.68,24*(1+(names?.Length??0)))};
     foreach(var line in text.Split('\n'))grid.Children.Add(Txt51(line,12,line.StartsWith("•")?pale:cyan,true));
     tip.Content=grid;
   };
 }
}
