using System;using System.Linq;using System.Drawing;using System.Windows.Forms;using System.Collections.Generic;using System.Globalization;using System.Diagnostics;
partial class MainForm {
 TextBox gamePath;Button pathBrowse,pathOpen;Label monitorDetail;ComboBox globalQuality;bool applyingPreset,settingPath;NumericUpDown hdrPaper,hdrUi,screenWidth,eyeDistance;Label fovResult;
 void BuildLocation(TableLayoutPanel outer){
  var top=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=4,RowCount=1};top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,116));top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,47));top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,84));info=new Label{Text="Local do jogo",Dock=DockStyle.Fill,ForeColor=muted,TextAlign=ContentAlignment.MiddleLeft};
  gamePath=new TextBox{Dock=DockStyle.Fill,BackColor=bg,ForeColor=fg,Margin=new Padding(3,10,3,7),BorderStyle=BorderStyle.FixedSingle};pathBrowse=Btn("…",false);pathOpen=Btn("Abrir",false);gamePath.AccessibleName="Local do jogo";pathBrowse.AccessibleName="Procurar pasta do jogo";pathOpen.AccessibleName="Abrir pasta do jogo";
  pathBrowse.Click+=(s,e)=>{using(var dlg=new FolderBrowserDialog{Description="Seleciona a pasta City Car Driving 2.0 ou uma biblioteca Steam.",ShowNewFolderButton=false}){if(System.IO.Directory.Exists(gamePath.Text))dlg.SelectedPath=gamePath.Text;else if(game!=null)dlg.SelectedPath=game;if(dlg.ShowDialog()==DialogResult.OK){gamePath.Text=dlg.SelectedPath;SelectPath(true);}}};
  pathOpen.Click+=(s,e)=>{if(SelectPath(false)&&game!=null)Process.Start(new ProcessStartInfo(game){UseShellExecute=true});else pathBrowse.PerformClick();};
  gamePath.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter){SelectPath(true);e.SuppressKeyPress=true;}};
  gamePath.Leave+=(s,e)=>{if(!settingPath&&!String.IsNullOrWhiteSpace(gamePath.Text)&&!String.Equals(gamePath.Text,game,StringComparison.OrdinalIgnoreCase))SelectPath(false);};
  top.Controls.Add(info,0,0);top.Controls.Add(gamePath,1,0);top.Controls.Add(pathBrowse,2,0);top.Controls.Add(pathOpen,3,0);outer.Controls.Add(top,0,1);
 }
 bool SelectPath(bool tell){string p=ModKit.GameDir(gamePath.Text)??FindGame.FromManual(gamePath.Text);if(p==null){game=null;RefreshMods();if(tell)MessageBox.Show(this,"Seleciona a pasta de instalação que contém CityCarDriving2.exe e os ficheiros do jogo.","Pasta não válida",MessageBoxButtons.OK,MessageBoxIcon.Information);return false;}if(String.Equals(game,p,StringComparison.OrdinalIgnoreCase)){LocationUpdated();return true;}game=p;ShowLocation();return true;}
 void LocationUpdated(){settingPath=true;try{if(game!=null)gamePath.Text=game;else if(String.IsNullOrWhiteSpace(gamePath.Text))gamePath.Text="";}finally{settingPath=false;}pathOpen.Enabled=game!=null;}
 void BuildGlobalQuality(TableLayoutPanel g){
  globalQuality=Combo();foreach(string s in new[]{"Personalizado","Baixa","Média","Alta","Épica","Cinematográfica","Recomendado (benchmark guardado)"})globalQuality.Items.Add(s);globalQuality.SelectedIndex=0;
  globalQuality.SelectedIndexChanged+=(s,e)=>{if(loading||applyingPreset||globalQuality.SelectedIndex<=0)return;SetGlobalQuality(globalQuality.SelectedIndex);};Add(g,"Qualidade global",globalQuality);
  monitorDetail=null;
 }
 static int Level(double value,double high){return value>=high?3:value>=42?2:value>=18?1:0;}
 void SetGlobalQuality(int i){applyingPreset=true;try{if(i<=5){int k=i-1;foreach(var c in qualities.Values)c.SelectedIndex=Math.Min(k,c.Items.Count-1);scale.Value=new[]{67,77,87,100,100}[k];}
  else {double cpu,gpu;if(!Double.TryParse(Ini.Get(raw,Ini.Game,"LastCPUBenchmarkResult"),NumberStyles.Float,CultureInfo.InvariantCulture,out cpu)||!Double.TryParse(Ini.Get(raw,Ini.Game,"LastGPUBenchmarkResult"),NumberStyles.Float,CultureInfo.InvariantCulture,out gpu)||cpu<=0||gpu<=0){MessageBox.Show(this,"Executa a deteção automática no jogo e reabre o configurador.");globalQuality.SelectedIndex=0;return;}
   int gpuLevel=Level(gpu,115),minLevel=Level(Math.Min(cpu,gpu),105);foreach(var q in qualities){if(q.Key=="sg.MirrorsQuality"||q.Key=="sg.LandscapeQuality")continue;bool min=q.Key=="sg.ViewDistanceQuality"||q.Key=="sg.ShadowQuality"||q.Key=="sg.EffectsQuality";q.Value.SelectedIndex=Math.Min(min?minLevel:gpuLevel,q.Value.Items.Count-1);}scale.Value=new[]{67,77,87,100,100}[gpuLevel];status.Text="Perfil recomendado selecionado.";}}
  finally{applyingPreset=false;}}
 void QualityChanged(){if(!loading&&!applyingPreset&&globalQuality!=null){applyingPreset=true;globalQuality.SelectedIndex=0;applyingPreset=false;}}
 void SyncQuality(){if(globalQuality==null)return;applyingPreset=true;try{int[] q=qualities.Values.Select(x=>x.SelectedIndex).Distinct().ToArray();globalQuality.SelectedIndex=q.Length==1&&q[0]>=0&&q[0]<=4&&scale.Value==new[]{67,77,87,100,100}[q[0]]?q[0]+1:0;}finally{applyingPreset=false;}}
 void RefreshMonitorInfo(DisplayChoice d){if(monitorDetail!=null)monitorDetail.Text=d==null?"Monitor não identificado":d.Details()+" · "+d.Modes.Count+" resoluções suportadas";}
 void ExtraHdrControls(TableLayoutPanel g){hdrPaper=Num(80,500,0,5);hdrUi=Num(80,500,0,5);Add(g,"Branco HDR (nits)",hdrPaper);Add(g,"Interface HDR (nits)",hdrUi);
  var b=Btn("LG C1 — ponto de partida",false);b.Click+=(s,e)=>{hdr.Checked=true;hdrNits.Value=800;hdrPaper.Value=203;hdrUi.Value=203;MessageBox.Show(this,"Referência inicial: 800 nits. Ajusta ao pico medido na calibração HDR do Windows.","HDR LG C1",MessageBoxButtons.OK,MessageBoxIcon.Information);};Add(g,"Perfil HDR opcional",b);
  var settings=Btn("Abrir ecrãs / HDR do Windows",false);settings.Click+=(s,e)=>Process.Start(new ProcessStartInfo("ms-settings:display"){UseShellExecute=true});Add(g,"Calibração externa",settings);}
 void LoadHdrExtras(){SetNum(hdrPaper,Ini.Get(raw,Ini.Game,"HDRPaperWhiteNits","203"));SetNum(hdrUi,Ini.Get(raw,Ini.Game,"HDRUILuminanceNits","203"));}
 void SaveHdrExtras(Action<string,string,string> set){SetNumericIfChanged(set,Ini.Game,"HDRPaperWhiteNits",hdrPaper);SetNumericIfChanged(set,Ini.Game,"HDRUILuminanceNits",hdrUi);}
 void BuildCabin(TabControl tabs){var c=new TabPage("Cabine"){BackColor=panel,ForeColor=fg};tabs.TabPages.Add(c);var g=Grid(c);
  var title=new Label{Text="Calcula o campo de visão horizontal.",AutoSize=true,MaximumSize=new Size(660,0),ForeColor=muted};Add(g,"Campo de visão",title);
  screenWidth=Num(20,250,1,1);screenWidth.Value=100;eyeDistance=Num(20,300,1,1);eyeDistance.Value=75;Add(g,"Largura visível do ecrã (cm)",screenWidth);Add(g,"Distância olhos–ecrã (cm)",eyeDistance);
  fovResult=new Label{ForeColor=accent,Font=new Font("Segoe UI",15,FontStyle.Bold),Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft};Add(g,"FOV horizontal de referência",fovResult);Action calc=()=>fovResult.Text=Math.Round(2*Math.Atan((double)screenWidth.Value/(2*(double)eyeDistance.Value))*180/Math.PI,1).ToString("F1")+"°";screenWidth.ValueChanged+=(s,e)=>calc();eyeDistance.ValueChanged+=(s,e)=>calc();calc();
  var use=Btn("Aplicar FOV ao jogo",false);use.Click+=(s,e)=>{decimal v=(decimal)Math.Round(2*Math.Atan((double)screenWidth.Value/(2*(double)eyeDistance.Value))*180/Math.PI,2);fov.Value=Math.Max(fov.Minimum,Math.Min(fov.Maximum,v));status.Text="FOV selecionado.";};Add(g,"Campo de visão",use);
  var notes=new Label{Text="Roda do rato: zoom. Botão central: repor. Botão direito: rodar.",AutoSize=true,MaximumSize=new Size(660,0),ForeColor=muted};Add(g,"Banco e volante",notes);
 }
 public void TestWidgets(){
  if(startupLoading!=null||!startupContent.Visible)throw new Exception("Startup overlay did not finish");if(globalQuality.FindForm()!=this||((TabPage)globalQuality.Parent.Parent.Parent).Text!="Gráficos"||((TabPage)resolution.Parent.Parent.Parent).Text!="Imagem")throw new Exception("Tab separation failed");if(!LoadFps("3.000000")||Val(fps)!="60"||!LoadFps("20")||Val(fps)!="60"||LoadFps("0")||Val(fps)!="0"||fps.Items.Count!=5||LoadFps("120")||Val(fps)!="120"||!CadenceLabel(60).Contains("16,67 ms")||!CadenceLabel(90).Contains("11,11 ms")||LoadCadence(targetFps,"60",true)||Val(targetFps)!="60"||targetFps.Items.Count!=5)throw new Exception("FPS safeguards failed");if(save.Text!="Guardar alterações")throw new Exception("Save button label failed");
  if(loading||screens==null||screens.Count<2)throw new Exception("Monitor discovery incomplete");
  var lg=screens.FirstOrDefault(x=>x.Screen!=null&&x.Native.Width==3840&&x.Native.Height==2160&&x.Modes.Any(m=>m.Width==4096&&m.Height==2160));if(lg==null)throw new Exception("LG driver modes not found");
  monitors.SelectedItem=lg;RefreshRes(true);Application.DoEvents();if(Val(resolution)!="3840x2160"||!resolution.Items.Cast<Choice>().Any(x=>x.Value=="4096x2160"))throw new Exception("LG native or alternate missing");globalQuality.SelectedIndex=4;if(qualities.Values.Any(x=>Val(x)!="3")||scale.Value!=100)throw new Exception("Epic global preset failed");
  globalQuality.SelectedIndex=2;if(qualities.Values.Any(x=>Val(x)!="1")||scale.Value!=77)throw new Exception("Medium global preset failed");globalQuality.SelectedIndex=6;
  if(Ini.Get(raw,Ini.Game,"LastGPUBenchmarkResult")!=""&&globalQuality.SelectedIndex!=6)throw new Exception("Benchmark preset failed");
  if(ModKit.GameDir(gamePath.Text)==null)throw new Exception("Game path missing");
  string result="PASS LG native 3840x2160 and alternate 4096x2160, "+lg.Modes.Count+" modes.\\r\\nPASS Epic and Medium global presets.\\r\\nPASS stored benchmark selection.\\r\\nPASS game location text. Startup scan "+scanMillis+" ms; UI load "+loadMillis+" ms.\\r\\nPASS separate graphics/image, FPS limits, save label.\\r\\n";
  System.IO.File.WriteAllText(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"teste-interface.txt"),result.Replace("\\r\\n",Environment.NewLine));
 }
 }

