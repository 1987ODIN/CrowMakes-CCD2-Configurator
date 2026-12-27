using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Windows.Forms;
using System.Drawing;
using System.Diagnostics;
using System.Text.RegularExpressions;

sealed class ModSpec {
 public string Group, Scope, Target, Payload, NewHash, OldHash;
 public bool OptionalOriginal; public string PreviousHash; public bool IsPrevious(string h){return h!="-"&&!String.IsNullOrEmpty(PreviousHash)&&PreviousHash.Split(',').Contains(h);}
 public ModSpec(string g,string s,string t,string p,string n,string o,bool optional=false,string previous=null){Group=g;Scope=s;Target=t;Payload=p;NewHash=n;OldHash=o;OptionalOriginal=optional;PreviousHash=previous;}
}
sealed class Mutation { public string Target, Source, Before, After, Snapshot; }
static class ModKit {
 public const string Build="27466218";
 const string P=@"CityCarDriving2\Content\Paks\", A=@"CityCarDriving2\Content\Common\Audio\FMOD\Desktop\", U=@"Bindings\Presets\Joystick\";
 public static readonly string[] Groups={"menus","voices","rules","euro","wheel","traffic","intro"};
 public static readonly Dictionary<string,string> Titles=new Dictionary<string,string>{{"menus","Português · menus"},{"voices","Português · 262 falas"},{"rules","Regras de trânsito de Portugal (experimental)"},{"euro","Moeda em euros (símbolo)"},{"wheel","MOZA R5 · perfil de botões"},{"traffic","IA do trânsito (experimental, não validada)"},{"intro","Vídeos de arranque sem som (teste)"}};
 public static readonly ModSpec[] Specs={
 new ModSpec("menus","G",P+"CCD2_Menus_PTPT_P.pak",@"Menus\CCD2_Menus_PTPT_P.pak","2A3B6DC473A6D4CB1B9CBBF4E976A7A486AEFA46ABC296ECECD2FF76AFAB20C0","-"),
 new ModSpec("voices","G",A+"FMB_Fines_pt.bank",@"Vozes\FMB_Fines_pt.bank","9831375803BA0E0A5FC3563FC385FE616BDEDC32E6CEB47824E6DC7816A121E1","-"),
 new ModSpec("voices","G",A+"FMB_TrainingMissions_pt.bank",@"Vozes\FMB_TrainingMissions_pt.bank","7B26EA849E0B9D5B5A4D154F1D848BAD99E10969A3D9F94631F1080C476A6C56","-"),
 new ModSpec("voices","G",A+"FMB_Prologue_pt.bank",@"Vozes\FMB_Prologue_pt.bank","525A3CE69D52F9FB840A3E9877EC5072821BA22FB0EBAE24D81E1B8757F76638","-"),
 new ModSpec("voices","G",A+"FMB_Story_pt.bank",@"Vozes\FMB_Story_pt.bank","459E535BFD59D5C3E0E7CC0C9986FD03DB084AC42204999E26A369D9C38FC530","-"),
 new ModSpec("voices","G",P+"CCD2_Vozes_PTPT_Lookup_P.pak",@"Vozes\CCD2_Vozes_PTPT_Lookup_P.pak","D7F8F7DFCCE099F7982E6AC9C204FC5CF23F12ED4140B8208CCD3A798152D63C","-"),
 new ModSpec("voices","G",@"CityCarDriving2\Config\UserEngine.ini",@"Vozes\UserEngine.ini","AE3C9587F9358BDAF432AABDD37C1456961E82508CA2FB18F84BB82C13F7C750","-"),
 new ModSpec("rules","G",P+"CCD2_Perfil_Portugal_v1_P.pak",@"Portugal\CCD2_Perfil_Portugal_v1_P.pak","8F6E2344D0930A75061A5DD65256F5C67C8CCE9FCAD470F9CF9CD13CAAAB8670","-"),
 new ModSpec("euro","G",P+"CCD2_Moeda_Euro_P.pak",@"Visual\CCD2_Moeda_Euro_P.pak","5959212AC2A33F7ACA2DCBCFB564F91DD2B77F19B543AAF1FD2C53E254FC5FAD","-"),
 new ModSpec("wheel","U",U+"Moza R5 Custom.xml",@"MOZA\Moza R5 Custom.xml","743E4920146A0054068D817C3188A65C135613B2B4D21B7DE221BEEEE47CB7C2","E5CD52E4B8D67B9A448A09D2E16FAD34A762FB8E39A9E07A0A35588B92E7ED21",true,"C767F0FD457EE446C271DF0724C97EFAFC4625BCD63E7E25D8B9A0D9AE34F558,6619BEF8005ABAE6D6C38CC3A2CC86B6FDEE856D5CAF3E6B04F27422082C558C"),
 new ModSpec("traffic","U",@"Config\Windows\Traffic.ini",@"Trafego\Traffic.ini","CE8E21074FA3051D3804915D787F176ED3E647A639538D5B5B6E000B90EAF219","-"),
 new ModSpec("intro","G",@"CityCarDriving2\Content\Movies\Startup_Logo_Forward.bk2",@"Arranque\Startup_Logo_Forward.bk2","B4D67981645ACF68D59113D3F4B885989880208C5FB59B978CA4B196CA9F0F6B","DC5F6F0E51A3EAFBCC211196A2B77DA1E8FFC680AF4649A6ED3EA7C8302BD8E7"),
 new ModSpec("intro","G",@"CityCarDriving2\Content\Movies\UE5_Startup_Moving_Logo_4K.bk2",@"Arranque\UE5_Startup_Moving_Logo_4K.bk2","364F1E25444CCB395DBCAEDED1C1D92C0E3707D910A9F3CB52720F85C741ABC0","558DB2BB4D829CDFB1BB770A05A81E1637AF83F1884DF20B6BDB8C08AACF1A7D"),
 new ModSpec("intro","G",@"CityCarDriving2\Content\Movies\FMOD_Startup_Moving_Logo_4K.bk2",@"Arranque\FMOD_Startup_Moving_Logo_4K.bk2","804014207B97BEDF7E62DF8B493294AE7788DB02FE9894C3C72FE21CED1228A7","6138CFE4040676373DE5213B40ECF499C0C368ACC0310B2F9E12074D94D04153")
 };
 public static string Sha(string file){if(!File.Exists(file))return "-";using(var s=File.OpenRead(file))using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(s)).Replace("-","");}
 public static string HashString(string x){using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(Encoding.UTF8.GetBytes(x))).Replace("-","");}
 public static string Safe(string root,string relative){if(String.IsNullOrEmpty(root)||Path.IsPathRooted(relative))throw new IOException("Caminho inválido.");string p=Path.GetFullPath(Path.Combine(root,relative)),r=Path.GetFullPath(root).TrimEnd('\\')+"\\";if(!p.StartsWith(r,StringComparison.OrdinalIgnoreCase))throw new IOException("Caminho fora da pasta selecionada.");return p;}
 public static string GameDir(string path){if(String.IsNullOrEmpty(path))return null;try{path=Path.GetFullPath(path);if(Path.GetFileName(path).Equals("CityCarDriving2",StringComparison.OrdinalIgnoreCase))path=Directory.GetParent(path).FullName;return File.Exists(Safe(path,@"CityCarDriving2\Binaries\Win64\CityCarDriving2-Win64-Shipping.exe"))&&File.Exists(Safe(path,P+"pakchunk0-Windows.pak"))?path:null;}catch{return null;}}
 public static string GameBuild(string game){try{var common=Directory.GetParent(game);var steamapps=common.Parent;string f=Path.Combine(steamapps.FullName,"appmanifest_2327720.acf");return Regex.Match(File.ReadAllText(f),"\"buildid\"\\s*\"(\\d+)\"").Groups[1].Value;}catch{return "";}}
 public static string SavedDir(string config){if(!String.IsNullOrEmpty(config))return Directory.GetParent(Directory.GetParent(Directory.GetParent(config).FullName).FullName).FullName;return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),@"Forward Development\CityCarDriving2\Saved");}
 public static string LocalRoot(){return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),@"CrowMakes\CCD2Launcher");}
}
sealed class ModEngine {
 readonly string game,saved,payload,archive; readonly ModSpec[] specs; readonly bool test;
 public ModEngine(string g,string s,string m,string a=null,ModSpec[] custom=null,bool testing=false){game=g;saved=s;payload=m;specs=custom??ModKit.Specs;test=testing;archive=a??Path.Combine(ModKit.LocalRoot(),"Originals",ModKit.HashString(Path.GetFullPath(g).TrimEnd('\\').ToUpperInvariant()+"|"+Path.GetFullPath(s).TrimEnd('\\').ToUpperInvariant()).Substring(0,20));}
 public string Target(ModSpec s){return ModKit.Safe(s.Scope=="G"?game:saved,s.Target);}
 public string Source(ModSpec s){return ModKit.Safe(payload,s.Payload);}
 public string Original(ModSpec s){return ModKit.Safe(archive,s.Scope+"\\"+s.Target);}
 public string Marker(ModSpec s){return Original(s)+".absent";}
 static void CopyVerified(string src,string dst,string hash){Directory.CreateDirectory(Path.GetDirectoryName(dst));if(File.Exists(dst)){if(ModKit.Sha(dst)!=hash)throw new IOException("Cópia existente diferente: "+Path.GetFileName(dst));return;}string t=dst+".tmp-"+Guid.NewGuid().ToString("N");try{File.Copy(src,t,false);if(ModKit.Sha(t)!=hash)throw new IOException("Falhou verificação da cópia.");File.Move(t,dst);}finally{if(File.Exists(t))File.Delete(t);}}
 public void SeedOriginal(ModSpec s,string src){if(s.OldHash=="-"||ModKit.Sha(src)!=s.OldHash)throw new IOException("Original não corresponde: "+s.Target);CopyVerified(src,Original(s),s.OldHash);}
 static string StateFrom(ModSpec s,string h){if(h==s.NewHash)return "Ativo";if(s.IsPrevious(h))return "Atualizar";if(h==s.OldHash||(s.OptionalOriginal&&h=="-"))return "Desativado";return "Conflito";}
 public string State(ModSpec s){return StateFrom(s,ModKit.Sha(Target(s)));}
 public Dictionary<string,Tuple<string,string>> InspectGroups(){var hashes=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);Func<string,string> hash=path=>{string value;if(!hashes.TryGetValue(path,out value)){value=ModKit.Sha(path);hashes[path]=value;}return value;};var result=new Dictionary<string,Tuple<string,string>>();foreach(var group in specs.GroupBy(s=>s.Group)){var all=group.Select(s=>Tuple.Create(s,StateFrom(s,hash(Target(s))))).ToArray();var states=all.Select(x=>x.Item2).Distinct().ToArray();string state=states.Contains("Conflito")?"Conflito":states.Length==1?states[0]:"Parcial";string error="";if(state=="Conflito")error="Ficheiro diferente, não será substituído.";else if(all.Any(x=>hash(Source(x.Item1))!=x.Item1.NewHash))error="Ficheiro do mod ausente ou diferente.";else foreach(var x in all){var s=x.Item1;if((x.Item2=="Ativo"||x.Item2=="Atualizar")&&s.OldHash!="-"&&hash(Original(s))!=s.OldHash&&!(s.OptionalOriginal&&File.Exists(Marker(s)))){error="Falta o original verificado: "+Path.GetFileName(s.Target);break;}}result[group.Key]=Tuple.Create(state,error);}return result;}
 public string GroupState(string g){var states=specs.Where(s=>s.Group==g).Select(s=>State(s)).Distinct().ToArray();return states.Contains("Conflito")?"Conflito":states.Length==1?states[0]:"Parcial";}
 public bool Ready(string g){return specs.Where(s=>s.Group==g).All(s=>ModKit.Sha(Source(s))==s.NewHash);}
 public string CheckRestorable(ModSpec s){if((State(s)!="Ativo"&&State(s)!="Atualizar")||s.OldHash=="-")return null;if(ModKit.Sha(Original(s))==s.OldHash||s.OptionalOriginal&&File.Exists(Marker(s)))return null;return "Falta o original verificado: "+Path.GetFileName(s.Target);}
 public string ValidateGroup(string g){if(GroupState(g)=="Conflito")return "Ficheiro diferente, não será substituído.";if(!Ready(g))return "Ficheiro do mod ausente ou diferente.";foreach(var s in specs.Where(s=>s.Group==g)){var e=CheckRestorable(s);if(e!=null)return e;}return "";}
 static void AssertClosed(bool test){if(!test&&FindGame.Running())throw new InvalidOperationException("Fecha o jogo antes de aplicar ou restaurar mods.");}
 static void WriteTarget(Mutation op){if(ModKit.Sha(op.Target)!=op.Before)throw new IOException("O ficheiro mudou durante a operação: "+Path.GetFileName(op.Target));if(op.After=="-"){if(File.Exists(op.Target))File.Delete(op.Target);return;}Directory.CreateDirectory(Path.GetDirectoryName(op.Target));string tmp=op.Target+".launcher-"+Guid.NewGuid().ToString("N")+".tmp";try{File.Copy(op.Source,tmp,false);if(ModKit.Sha(tmp)!=op.After)throw new IOException("Falhou verificação antes da instalação.");if(File.Exists(op.Target))File.Replace(tmp,op.Target,null);else File.Move(tmp,op.Target);if(ModKit.Sha(op.Target)!=op.After)throw new IOException("Falhou verificação após instalação.");}finally{if(File.Exists(tmp))File.Delete(tmp);}}
 public string Apply(Dictionary<string,bool> desired,string cultureConfig=null,bool allowUnknownBuild=false,string nativeCulture=null,string nativeVoice=null){
  AssertClosed(test);var ops=new List<Mutation>();var pending=new List<Action>();string build=test?ModKit.Build:ModKit.GameBuild(game);string tx=Path.Combine(archive,"Transactions",DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+"-"+Guid.NewGuid().ToString("N").Substring(0,8));
  foreach(var s in specs){bool on;if(!desired.TryGetValue(s.Group,out on))continue;string target=Target(s),h=ModKit.Sha(target);if(on&&h==s.NewHash||!on&&(h==s.OldHash||s.OptionalOriginal&&h=="-"))continue;
   if(State(s)=="Conflito")throw new IOException("Conflito: "+Path.GetFileName(s.Target)+". Não foi substituído.");
   if(on){if(!test&&build!=ModKit.Build&&!allowUnknownBuild)throw new IOException("Versão Steam diferente ou desconhecida ("+build+"). Ativação bloqueada para evitar incompatibilidades.");
    if(ModKit.Sha(Source(s))!=s.NewHash)throw new IOException("Mod ausente ou alterado: "+s.Payload);
    if(s.OldHash!="-"){if(h==s.OldHash)pending.Add(()=>CopyVerified(target,Original(s),s.OldHash));else if(s.IsPrevious(h)&&CheckRestorable(s)==null){}else if(s.OptionalOriginal&&h=="-")pending.Add(()=>{if(File.Exists(Original(s)))throw new IOException("Já existe uma cópia original para este perfil.");Directory.CreateDirectory(Path.GetDirectoryName(Marker(s)));File.WriteAllText(Marker(s),"Perfil inexistente antes da instalação.");});else throw new IOException("Original não confirmado.");}
    ops.Add(new Mutation{Target=target,Before=h,After=s.NewHash,Source=Source(s)});
   }else{string src=null,after="-";if(s.OldHash!="-"){if(ModKit.Sha(Original(s))==s.OldHash){src=Original(s);after=s.OldHash;}else if(!(s.OptionalOriginal&&File.Exists(Marker(s))))throw new IOException("Não existe cópia original verificada: "+s.Target);}ops.Add(new Mutation{Target=target,Before=h,After=after,Source=src});}
  }
  if(File.Exists(cultureConfig)){
   string raw=File.ReadAllText(cultureConfig),changed=raw; bool menu,voice;
   bool menuRequested=desired.TryGetValue("menus",out menu),voiceRequested=desired.TryGetValue("voices",out voice);
   bool activeMenu=menuRequested?menu:specs.Any(x=>x.Group=="menus")&&GroupState("menus")=="Ativo";
   bool activeVoice=voiceRequested?voice:specs.Any(x=>x.Group=="voices")&&GroupState("voices")=="Ativo";
   if(menuRequested||nativeCulture!=null){
    string old=Ini.Get(raw,"Internationalization","Culture");
    string next=new[]{"en","de","fr","ru"}.Contains(nativeCulture)?nativeCulture:nativeCulture=="pt"?(activeMenu?"pt":"en"):menuRequested&&menu?"pt":(old=="pt"||old=="pt-PT")?"en":old;
    if(!String.IsNullOrEmpty(old)&&old!=next)changed=Ini.Set(changed,"Internationalization","Culture",next);
    if(!String.IsNullOrEmpty(Ini.Get(raw,"Game","Language"))&&!String.IsNullOrEmpty(next))changed=Ini.Set(changed,"Game","Language",next);
   }
   if(voiceRequested||nativeVoice!=null){
    string old=Ini.Get(raw,"Game","Voice");
    string next=new[]{"en","ru"}.Contains(nativeVoice)?nativeVoice:nativeVoice=="pt"?(activeVoice?"pt":"en"):voiceRequested&&voice?"pt":(old=="pt"||old=="pt-PT")?"en":old;
    if(!String.IsNullOrEmpty(old)&&old!=next)changed=Ini.Set(changed,"Game","Voice",next);
   }
   if(raw!=changed){Directory.CreateDirectory(tx);string temp=Path.Combine(tx,"Idiomas-new.ini");File.WriteAllText(temp,changed,new UTF8Encoding(false));ops.Add(new Mutation{Target=cultureConfig,Before=ModKit.Sha(cultureConfig),After=ModKit.Sha(temp),Source=temp});}
  }
  if(ops.Count==0)return "Sem alterações nos mods.";
  Directory.CreateDirectory(tx);foreach(var p in pending)p();for(int i=0;i<ops.Count;i++){var op=ops[i];if(ModKit.Sha(op.Target)!=op.Before)throw new IOException("Um ficheiro mudou antes da operação.");if(op.Before!="-"){op.Snapshot=Path.Combine(tx,i.ToString("00")+".original");CopyVerified(op.Target,op.Snapshot,op.Before);}}
  string manifest=String.Join(Environment.NewLine,ops.Select(o=>o.Before+"\t"+o.After+"\t"+o.Target));File.WriteAllText(Path.Combine(tx,"manifest.tsv"),manifest);
  var applied=new List<Mutation>();try{foreach(var op in ops){AssertClosed(test);applied.Add(op);WriteTarget(op);}File.WriteAllText(Path.Combine(tx,"SUCCESS.txt"),"Verificado "+DateTime.Now.ToString("s"));return "Mods aplicados.";}
  catch(Exception e){var failures=new List<string>();foreach(var op in applied.AsEnumerable().Reverse()){try{string h=ModKit.Sha(op.Target);if(h==op.Before)continue;if(h!=op.After)throw new IOException("Estado inesperado");WriteTarget(new Mutation{Target=op.Target,Before=h,After=op.Before,Source=op.Snapshot});}catch(Exception x){failures.Add(op.Target+": "+x.Message);}}File.WriteAllText(Path.Combine(tx,"ROLLBACK.txt"),e+"\r\n"+String.Join("\r\n",failures));throw new IOException(failures.Count==0?"Operação cancelada. Alterações revertidas: "+e.Message:"Restauro incompleto: "+String.Join("; ",failures)+" — cópias em "+tx,e);}
 }
 public static ModEngine ForGame(string g,string config){return new ModEngine(g,ModKit.SavedDir(config),Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Mods"));}
}

