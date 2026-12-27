using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using System.Diagnostics;
using System.Text;
partial class MainForm {
 ModEngine manager; bool modsDirty,loadingMods; Dictionary<string,CheckBox> modChecks=new Dictionary<string,CheckBox>(); Dictionary<string,Label> modStates=new Dictionary<string,Label>(); Label modNote, buildInfo; Button applyMods, allMods, clearMods, resetMods; TabControl launcherTabs; ComboBox language,voiceLanguage; CheckBox hdr, hdrCal; NumericUpDown hdrNits; ComboBox framegen,targetFps;
 void BuildMods(TabControl tabs){
  launcherTabs=tabs;
  var t=new TabPage("Mods e restauro"){BackColor=panel,ForeColor=fg};tabs.TabPages.Add(t);
  var root=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(14),ColumnCount=1,RowCount=5,BackColor=panel};root.RowStyles.Add(new RowStyle(SizeType.Absolute,40));root.RowStyles.Add(new RowStyle(SizeType.Absolute,82));root.RowStyles.Add(new RowStyle(SizeType.Percent,100));root.RowStyles.Add(new RowStyle(SizeType.Absolute,57));root.RowStyles.Add(new RowStyle(SizeType.Absolute,62));t.Controls.Add(root);
  buildInfo=new Label{Text="A localizar a instalação…",Dock=DockStyle.Fill,ForeColor=muted,TextAlign=ContentAlignment.MiddleLeft};root.Controls.Add(buildInfo,0,0);var languages=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=2};languages.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,180));languages.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));languages.RowStyles.Add(new RowStyle(SizeType.Percent,50));languages.RowStyles.Add(new RowStyle(SizeType.Percent,50));
  languages.Controls.Add(new Label{Text="Idioma dos menus",ForeColor=fg,Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft},0,0);
  language=Combo();language.AccessibleName="Idioma dos menus";foreach(var l in new[]{new Choice("Português (mod)","pt"),new Choice("Inglês","en"),new Choice("Francês","fr"),new Choice("Alemão","de"),new Choice("Russo","ru")})language.Items.Add(l);language.SelectedIndex=1;languages.Controls.Add(language,1,0);
  languages.Controls.Add(new Label{Text="Idioma do áudio",ForeColor=fg,Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft},0,1);
  voiceLanguage=Combo();voiceLanguage.AccessibleName="Idioma do áudio";foreach(var l in new[]{new Choice("Português (mod)","pt"),new Choice("Inglês","en"),new Choice("Russo","ru")})voiceLanguage.Items.Add(l);voiceLanguage.SelectedIndex=1;languages.Controls.Add(voiceLanguage,1,1);root.Controls.Add(languages,0,1);
  language.SelectedIndexChanged+=(s,e)=>SelectLanguageMod(language,"menus");
  voiceLanguage.SelectedIndexChanged+=(s,e)=>SelectLanguageMod(voiceLanguage,"voices");
  var scroll=new Panel{AutoScroll=true,Dock=DockStyle.Fill};root.Controls.Add(scroll,0,2);var table=new TableLayoutPanel{Dock=DockStyle.Top,AutoSize=true,ColumnCount=2,BackColor=panel};table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,63));table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,37));scroll.Controls.Add(table);
  foreach(string id in ModKit.Groups){var check=new CheckBox{Text=ModKit.Titles[id],ForeColor=fg,Dock=DockStyle.Fill,Height=29,ThreeState=false};var state=new Label{Text="A verificar",ForeColor=muted,Dock=DockStyle.Fill,AutoEllipsis=true,TextAlign=ContentAlignment.MiddleLeft};int row=table.RowCount++;table.RowStyles.Add(new RowStyle(SizeType.Absolute,29));table.Controls.Add(check,0,row);table.Controls.Add(state,1,row);modChecks[id]=check;modStates[id]=state;check.CheckedChanged+=(s,e)=>{if(!loadingMods){if(id=="menus"||id=="voices"){var selector=id=="menus"?language:voiceLanguage;loadingMods=true;try{if(check.Checked)Choose(selector,"pt");else if(Val(selector)=="pt")Choose(selector,"en");}finally{loadingMods=false;}}modsDirty=true;modNote.Text="Alterações por aplicar.";}};}
  var buttons=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=4};for(int i=0;i<4;i++)buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,25));
  allMods=Btn("Selecionar todos*",false);clearMods=Btn("Limpar seleção",false);applyMods=Btn("Aplicar mods",true);resetMods=Btn("Restaurar originais",false);
  buttons.Controls.Add(allMods,0,0);buttons.Controls.Add(clearMods,1,0);buttons.Controls.Add(applyMods,2,0);buttons.Controls.Add(resetMods,3,0);root.Controls.Add(buttons,0,3);
  allMods.Click+=(s,e)=>{foreach(var item in modChecks)if(item.Value.Enabled&&item.Key!="traffic"&&item.Key!="intro")item.Value.Checked=true;};
  clearMods.Click+=(s,e)=>{foreach(var item in modChecks)if(item.Value.Enabled)item.Value.Checked=false;};
  applyMods.Click+=(s,e)=>ApplyModsUi(false);resetMods.Click+=(s,e)=>{if(MessageBox.Show(this,"Restaurar os mods originais? Os saves serão preservados.","Restauro dos originais",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)ApplyModsUi(true);};
  modNote=new Label{Text="* Mods experimentais: ativação individual. Idiomas independentes. Guarda com o jogo fechado.",Dock=DockStyle.Fill,ForeColor=muted,TextAlign=ContentAlignment.MiddleLeft};root.Controls.Add(modNote,0,4);
  allMods.Enabled=clearMods.Enabled=applyMods.Enabled=resetMods.Enabled=false;
 }
 void SelectLanguageMod(ComboBox selector,string id){if(loadingMods||!modChecks.ContainsKey(id))return;loadingMods=true;try{
   if(Val(selector)=="pt"){if(modChecks[id].Enabled)modChecks[id].Checked=true;else if(!modChecks[id].Checked){Choose(selector,"en");modNote.Text="O módulo português não está disponível.";return;}}
   modsDirty=true;modNote.Text="Alterações por aplicar.";
 }finally{loadingMods=false;}}
 void RefreshMods(Dictionary<string,Tuple<string,string>> snapshot=null){if(buildInfo==null)return;loadingMods=true;try{string validated=ModKit.GameDir(game);if(validated==null){manager=null;buildInfo.Text="Seleciona a pasta do jogo.";foreach(var c in modChecks.Values)c.Enabled=false;language.Enabled=voiceLanguage.Enabled=false;allMods.Enabled=clearMods.Enabled=applyMods.Enabled=resetMods.Enabled=false;return;}game=validated;manager=ModEngine.ForGame(game,config);string build=ModKit.GameBuild(game);buildInfo.Text="Build Steam "+(String.IsNullOrEmpty(build)?"desconhecida":build)+(build==ModKit.Build?" · Compatível":" · Versão não suportada");
  var scan=snapshot??manager.InspectGroups();foreach(var id in ModKit.Groups){var result=scan[id];string state=result.Item1,error=result.Item2;var c=modChecks[id];c.Checked=state=="Ativo"||state=="Atualizar";c.Enabled=String.IsNullOrEmpty(error);modStates[id].Text=String.IsNullOrEmpty(error)?state:state+" · "+error;modStates[id].ForeColor=state=="Ativo"?Color.LightGreen:state=="Conflito"||!String.IsNullOrEmpty(error)?Color.Salmon:muted;}
  string current=config!=null&&File.Exists(config)?File.ReadAllText(config):"";
  string culture=Ini.Get(current,"Internationalization","Culture","en"),voice=Ini.Get(current,"Game","Voice","en");
  if(culture=="pt-PT")culture="pt";if(voice=="pt-PT")voice="pt";
  if(!new[]{"pt","en","fr","de","ru"}.Contains(culture))culture="en";if(!new[]{"pt","en","ru"}.Contains(voice))voice="en";
  Choose(language,culture);Choose(voiceLanguage,voice);language.Enabled=voiceLanguage.Enabled=config!=null&&File.Exists(config);allMods.Enabled=clearMods.Enabled=applyMods.Enabled=resetMods.Enabled=true;modsDirty=scan["wheel"].Item1=="Atualizar";modNote.Text="Idiomas independentes. Guarda com o jogo fechado.";
 }catch(Exception e){modNote.Text=e.Message;allMods.Enabled=clearMods.Enabled=applyMods.Enabled=resetMods.Enabled=false;}finally{loadingMods=false;}}
 bool ApplySelected(bool restore){if(manager==null)throw new IOException("Localiza primeiro o jogo.");var requested=new Dictionary<string,bool>();foreach(string id in ModKit.Groups){if(restore){if(manager.GroupState(id)=="Conflito")throw new IOException("Existe um conflito no mod "+ModKit.Titles[id]+". Nenhum ficheiro foi substituído.");requested[id]=false;}else if(modChecks[id].Enabled)requested[id]=modChecks[id].Checked;}string res=manager.Apply(requested,config,false,restore?null:Val(language),restore?null:Val(voiceLanguage));RefreshMods();modNote.Text=res;if(config!=null&&File.Exists(config))raw=File.ReadAllText(config);return true;}
 void ApplyModsUi(bool restore){try{ApplySelected(restore);}catch(Exception e){MessageBox.Show(this,e.Message,"Mods não alterados",MessageBoxButtons.OK,MessageBoxIcon.Warning);modNote.Text=e.Message;}}
 void ExtraGraphics(TableLayoutPanel g,TableLayoutPanel q){
  hdr=new CheckBox{Text="HDR, se suportado pelo monitor",AutoSize=true,ForeColor=fg};hdrCal=new CheckBox{Text="Calibração HDR",AutoSize=true,ForeColor=fg};hdrNits=Num(100,4000,0,50);targetFps=Combo();targetFps.Enabled=false;framegen=Combo();Add(g,"HDR",hdr);Add(g,"Calibração HDR",hdrCal);Add(g,"Brilho HDR (nits)",hdrNits);ExtraHdrControls(g);
 }
 void RefreshFrameGeneration(){if(framegen==null||raw==null)return;string current=Ini.Get(raw,Ini.Game,"FrameGenerationMethod","None");framegen.Items.Clear();framegen.Items.Add(new Choice("Manter atual: "+current,""));framegen.Items.Add(new Choice("Desativada","None"));if(FrameGenerationOptions.HasFsr(game))framegen.Items.Add(new Choice("AMD FSR · 2× (experimental)","FSRFI"));framegen.SelectedIndex=0;if(current=="None"||current=="FSRFI"&&FrameGenerationOptions.HasFsr(game))Choose(framegen,current);}
 void LoadExtra(){hdr.Checked=Ini.Get(raw,Ini.Game,"bUseHDRDisplayOutput")=="True";hdrCal.Checked=Ini.Get(raw,Ini.Game,"bUseHDRDisplayCalibration")=="True";SetNum(hdrNits,Ini.Get(raw,Ini.Game,"HDRDisplayOutputNits","1000"));LoadCadence(targetFps,Ini.Get(raw,Ini.Game,"DynamicResolutionFrameTarget","0"),true);targetFps.Enabled=dynamic.Checked;RefreshFrameGeneration();LoadHdrExtras();}
 void SaveExtra(Action<string,string,string> set){set(Ini.Game,"bUseHDRDisplayOutput",hdr.Checked?"True":"False");set(Ini.Game,"bUseHDRDisplayCalibration",hdrCal.Checked?"True":"False");SetNumericIfChanged(set,Ini.Game,"HDRDisplayOutputNits",hdrNits);if(dynamic.Checked){decimal oldTarget;if(!Decimal.TryParse(Ini.Get(raw,Ini.Game,"DynamicResolutionFrameTarget","0"),System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out oldTarget)||oldTarget!=Decimal.Parse(Val(targetFps),System.Globalization.CultureInfo.InvariantCulture))set(Ini.Game,"DynamicResolutionFrameTarget",Val(targetFps));}string fgChoice=Val(framegen);if(fgChoice=="FSRFI"&&!FrameGenerationOptions.HasFsr(game))throw new IOException("Geração de fotogramas AMD não confirmada nesta instalação.");FrameGenerationOptions.Edit(fgChoice,set);SaveHdrExtras(set);}
}
static class FrameGenerationOptions {
 public static bool HasFsr(string game){try{return ModKit.GameDir(game)!=null&&ModKit.GameBuild(game)==ModKit.Build&&File.Exists(ModKit.Safe(game,@"CityCarDriving2\Plugins\FSR\Source\fidelityfx-sdk\Kits\FidelityFX\signedbin\amd_fidelityfx_framegeneration_dx12.dll"));}catch{return false;}}
 public static void Edit(string choice,Action<string,string,string> set){if(choice=="None"||choice=="FSRFI"){set(Ini.Game,"FrameGenerationMethod",choice);set(Ini.Game,"FrameGenerationMode",choice=="FSRFI"?"FSRFI::On2X":"None");}}
}
static class LauncherTest {
 public static void Run(string mode,string[] args){
  string baseDir=AppDomain.CurrentDomain.BaseDirectory;string log=Path.Combine(baseDir,mode=="--seed-local"?"seed-local.txt":"teste-launcher.txt");var lines=new List<string>();try{
   string game=FindGame.Locate(),cfg=FindGame.Config();if(game==null||cfg==null)throw new Exception("Jogo ou config não localizado.");var kit=ModEngine.ForGame(game,cfg);
   if(mode=="--seed-local"){string source=args[1];string oldWheel=args[2];foreach(var s in ModKit.Specs.Where(x=>x.OldHash!="-"&&x.Group!="intro")){string name=Path.GetFileNameWithoutExtension(s.Target);string f=s.Group=="wheel"?oldWheel:Path.Combine(source,name+".ORIGINAL.bank");kit.SeedOriginal(s,f);lines.Add("PASS original "+Path.GetFileName(s.Target));}}
   else {
    foreach(var s in ModKit.Specs){if(ModKit.Sha(kit.Source(s))!=s.NewHash)throw new Exception("Payload hash inválido: "+s.Payload);lines.Add("PASS payload "+s.Payload);}
    var snap=kit.InspectGroups();foreach(string g in ModKit.Groups){if(snap[g].Item1!=kit.GroupState(g)||snap[g].Item2!=kit.ValidateGroup(g))throw new Exception("Scan mismatch "+g);lines.Add("LIVE READ-ONLY "+g+" "+snap[g].Item1+" "+snap[g].Item2);}lines.Add("PASS one-pass scan equals individual checks");
    string fixture=Path.Combine(baseDir,"test-fixture-"+Guid.NewGuid().ToString("N"));string gameMock=Path.Combine(fixture,"game"),saveMock=Path.Combine(fixture,"saved"),modsMock=Path.Combine(fixture,"mods"),backup=Path.Combine(fixture,"backups");Directory.CreateDirectory(gameMock);Directory.CreateDirectory(saveMock);Directory.CreateDirectory(modsMock);
    string bank=Path.Combine(gameMock,"voice.bank"),pak=Path.Combine(gameMock,"mod.pak"),wheel=Path.Combine(saveMock,"profile.xml"),ini=Path.Combine(saveMock,"GameUserSettings.ini"),sentinel=Path.Combine(saveMock,"untouched.sav");
    File.WriteAllText(bank,"ORIGINAL");File.WriteAllText(Path.Combine(modsMock,"voice.bank"),"PORTUGUES");File.WriteAllText(Path.Combine(modsMock,"mod.pak"),"PAK");File.WriteAllText(Path.Combine(modsMock,"profile.xml"),"MOZA");File.WriteAllText(ini,"[Internationalization]\r\nCulture=en\r\n[Game]\r\nLanguage=en\r\nVoice=en\r\n[Input]\r\nInputPreset=Original\r\n");File.WriteAllText(sentinel,"save sentinel");string sh=ModKit.Sha(sentinel);
    var specs=new[]{new ModSpec("voices","G","voice.bank","voice.bank",ModKit.Sha(Path.Combine(modsMock,"voice.bank")),ModKit.Sha(bank)),new ModSpec("menus","G","mod.pak","mod.pak",ModKit.Sha(Path.Combine(modsMock,"mod.pak")),"-"),new ModSpec("wheel","U","profile.xml","profile.xml",ModKit.Sha(Path.Combine(modsMock,"profile.xml")),"UNKNOWN",true)};
    var m=new ModEngine(gameMock,saveMock,modsMock,backup,specs,true);
    var choices=specs.Select(s=>s.Group).Distinct().ToDictionary(x=>x,x=>true);m.Apply(choices,ini);if(m.GroupState("voices")!="Ativo"||m.GroupState("menus")!="Ativo"||m.GroupState("wheel")!="Ativo"||Ini.Get(File.ReadAllText(ini),"Internationalization","Culture")!="pt"||Ini.Get(File.ReadAllText(ini),"Game","Language")!="pt"||Ini.Get(File.ReadAllText(ini),"Game","Voice")!="pt")throw new Exception("Activation failed");
    lines.Add("PASS activation and culture");
    m.Apply(choices,ini,false,"pt","ru");if(Ini.Get(File.ReadAllText(ini),"Game","Language")!="pt"||Ini.Get(File.ReadAllText(ini),"Game","Voice")!="ru"||m.GroupState("voices")!="Ativo")throw new Exception("Independent voice selection failed");
    m.Apply(choices,ini,false,"de","pt");if(Ini.Get(File.ReadAllText(ini),"Game","Language")!="de"||Ini.Get(File.ReadAllText(ini),"Game","Voice")!="pt"||m.GroupState("menus")!="Ativo")throw new Exception("Independent menu selection failed");
    m.Apply(choices,ini,false,"pt","pt");lines.Add("PASS independent menus and audio, modules remain installed");
    m.Apply(choices.ToDictionary(x=>x.Key,x=>false),ini);if(File.ReadAllText(bank)!="ORIGINAL"||File.Exists(pak)||File.Exists(wheel)||Ini.Get(File.ReadAllText(ini),"Internationalization","Culture")!="en"||Ini.Get(File.ReadAllText(ini),"Game","Language")!="en"||Ini.Get(File.ReadAllText(ini),"Game","Voice")!="en"||ModKit.Sha(sentinel)!=sh)throw new Exception("Restoration or save isolation failed");
    lines.Add("PASS full original restoration, absence marker, culture restore, save preserved");m.Apply(choices.ToDictionary(x=>x.Key,x=>false),ini,false,"fr");if(Ini.Get(File.ReadAllText(ini),"Internationalization","Culture")!="fr")throw new Exception("Native French selection failed");m.Apply(choices.ToDictionary(x=>x.Key,x=>false),ini,false,"en");lines.Add("PASS native language selection independent of Portuguese mods");
    File.WriteAllText(bank,"UNRECOGNISED");bool blocked=false;try{m.Apply(choices,ini);}catch(IOException){blocked=true;}if(!blocked||File.ReadAllText(bank)!="UNRECOGNISED"||File.Exists(pak))throw new Exception("Conflict not blocked");lines.Add("PASS unknown files protected and preflight prevented partial change");
    File.WriteAllText(bank,"ORIGINAL");File.WriteAllText(Path.Combine(modsMock,"mod.pak"),"TAMPER");blocked=false;try{m.Apply(choices,ini);}catch(IOException){blocked=true;}if(!blocked||File.ReadAllText(bank)!="ORIGINAL"||File.Exists(pak))throw new Exception("Tampered payload not blocked");lines.Add("PASS tampered payload refused");
    // Simulate a file locked by another process during application. First operation must roll back.
    File.WriteAllText(Path.Combine(modsMock,"mod.pak"),"PAK");File.WriteAllText(wheel,"MOZA");File.Delete(wheel);Directory.CreateDirectory(pak);
    blocked=false;try{m.Apply(choices,ini);}catch(IOException){blocked=true;}if(!blocked||File.ReadAllText(bank)!="ORIGINAL"||ModKit.Sha(sentinel)!=sh)throw new Exception("Transaction rollback failed");
    lines.Add("PASS forced transaction failure rolls back prior bank write");
    string legacy=Path.Combine(gameMock,"legacy.xml"),legacyPayload=Path.Combine(modsMock,"legacy.xml"),legacyOriginal=Path.Combine(fixture,"legacy-original.xml");
    File.WriteAllText(legacy,"OLD_MOD");File.WriteAllText(legacyPayload,"NEW_MOD");File.WriteAllText(legacyOriginal,"BASE");
    var legacySpec=new ModSpec("wheel","G","legacy.xml","legacy.xml",ModKit.Sha(legacyPayload),ModKit.Sha(legacyOriginal),false,ModKit.Sha(legacy));
    var legacyEngine=new ModEngine(gameMock,saveMock,modsMock,Path.Combine(fixture,"legacy-backup"),new[]{legacySpec},true);
    legacyEngine.SeedOriginal(legacySpec,legacyOriginal);
    if(legacyEngine.GroupState("wheel")!="Atualizar")throw new Exception("Legacy version not detected");
    legacyEngine.Apply(new Dictionary<string,bool>{{"wheel",true}});
    if(File.ReadAllText(legacy)!="NEW_MOD")throw new Exception("Upgrade failed");
    legacyEngine.Apply(new Dictionary<string,bool>{{"wheel",false}});
    if(File.ReadAllText(legacy)!="BASE")throw new Exception("Original backup lost");
    lines.Add("PASS previous MOZA mod upgrades and restores original");
    string audioIni="[Audio]\r\nMaster=1.0\r\nDialogue=1.0\r\nMusic=1.0\r\nEngine=0.8\r\n[Input]\r\nInputPreset=Original\r\n";
    string audioEdit=Ini.Set(audioIni,"Audio","Music","0.0");
    if(audioEdit!=audioIni.Replace("Music=1.0","Music=0.0"))throw new Exception("Audio isolation failed");
    lines.Add("PASS music setting changes only music");
    string fgIni="["+Ini.Game+"]\r\nFrameGenerationMethod=None\r\nFrameGenerationMode=None\r\nAntiAliasingMethod=DLSS\r\nFrameRateLimit=60\r\n";
    string editedFg=fgIni;FrameGenerationOptions.Edit("FSRFI",(sec,key,v)=>editedFg=Ini.Set(editedFg,sec,key,v));
    if(editedFg!=fgIni.Replace("FrameGenerationMethod=None","FrameGenerationMethod=FSRFI").Replace("FrameGenerationMode=None","FrameGenerationMode=FSRFI::On2X"))throw new Exception("FG settings isolate failed");
    FrameGenerationOptions.Edit("None",(sec,key,v)=>editedFg=Ini.Set(editedFg,sec,key,v));if(editedFg!=fgIni)throw new Exception("FG disable failed");
    lines.Add("PASS FSR frame generation settings and disable, no FPS/upscaler changes");lines.Add("LIVE READ-ONLY Native FSR library "+FrameGenerationOptions.HasFsr(game));

    lines.Add("PASS build "+ModKit.GameBuild(game));lines.Add("PASS real installation read-only; no game started");
   }
  }catch(Exception e){lines.Add("FAIL "+e);}File.WriteAllLines(log,lines,Encoding.UTF8);
 }
}

