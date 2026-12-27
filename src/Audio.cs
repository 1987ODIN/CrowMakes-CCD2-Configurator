using System;using System.Drawing;using System.Windows.Forms;using System.Globalization;
partial class MainForm {
 NumericUpDown musicVolume;bool musicTouched;
 void BuildAudio(TabControl tabs){var t=new TabPage("Áudio"){BackColor=panel,ForeColor=fg};tabs.TabPages.Add(t);var g=Grid(t);musicVolume=Num(0,100,0,5);musicVolume.AccessibleName="Volume da música";musicVolume.ValueChanged+=(s,e)=>{if(!loading)musicTouched=true;};Add(g,"Música do jogo (%)",musicVolume);
  var mute=Btn("Silenciar música",false);mute.Click+=(s,e)=>{musicVolume.Value=0;musicTouched=true;status.Text="Música silenciada.";};Add(g,"Música",mute);
  var silence=new CheckBox{Text="Silenciar apenas os três logótipos (experimental)",AutoSize=true,ForeColor=fg,AccessibleName="Silenciar vídeos de arranque"};var source=modChecks["intro"];silence.Checked=source.Checked;silence.Enabled=source.Enabled;silence.CheckedChanged+=(sender,args)=>{if(!loadingMods&&source.Enabled&&source.Checked!=silence.Checked)source.Checked=silence.Checked;};source.CheckedChanged+=(sender,args)=>{if(silence.Checked!=source.Checked)silence.Checked=source.Checked;};source.EnabledChanged+=(sender,args)=>silence.Enabled=source.Enabled;Add(g,"Logótipos iniciais",silence);var notes=new Label{Text="Vídeos de arranque sem áudio (experimental).",AutoSize=true,MaximumSize=new Size(650,0),ForeColor=muted};Add(g,"Arranque",notes);

 }
 void LoadAudio(){decimal n;if(!Decimal.TryParse(Ini.Get(raw,"Audio","Music","1.0"),NumberStyles.Float,CultureInfo.InvariantCulture,out n))n=1;musicVolume.Value=Math.Max(0,Math.Min(100,n*100));musicTouched=false;}
 void SaveAudio(Action<string,string,string> set){if(musicTouched)set("Audio","Music",(musicVolume.Value/100m).ToString("0.0###",CultureInfo.InvariantCulture));}
}

