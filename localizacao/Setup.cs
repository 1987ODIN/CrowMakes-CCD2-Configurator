using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;
using System.Drawing;
using System.Text;
static class Setup {
 const string Version="2.1.8";
#if PESSOAL
 const string Edition="Pessoal";
#else
 const string Edition="Português";
#endif
 static string Hash(string f){using(var s=File.OpenRead(f))using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(s)).Replace("-","");}
 static string Safe(string root,string relative){
  if(String.IsNullOrEmpty(relative)||Path.IsPathRooted(relative)||relative.Contains(":"))throw new IOException("Caminho inválido.");
  string p=Path.GetFullPath(Path.Combine(root,relative.Replace('/','\\'))); string r=Path.GetFullPath(root).TrimEnd('\\')+"\\";
  if(!p.StartsWith(r,StringComparison.OrdinalIgnoreCase))throw new IOException("Ficheiro fora da instalação.");return p;
 }
 static void Extract(string dest){
  Directory.CreateDirectory(dest);
  using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream("payload.zip"))
  using(var z=new ZipArchive(s,ZipArchiveMode.Read)){
   var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
   foreach(var e in z.Entries){if(String.IsNullOrEmpty(e.Name))continue;string f=Safe(dest,e.FullName);
    if(!seen.Add(f))throw new IOException("Ficheiro repetido.");Directory.CreateDirectory(Path.GetDirectoryName(f));
    using(var a=e.Open())using(var b=new FileStream(f,FileMode.CreateNew,FileAccess.Write,FileShare.None))a.CopyTo(b);
   }
  }
  string manifest=Safe(dest,"manifest.sha256");
  var expected=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  foreach(string line in File.ReadAllLines(manifest)){
   if(line.Length<67||line.Substring(64,2)!="  ")throw new IOException("Manifesto inválido.");
   string f=Safe(dest,line.Substring(66));if(!expected.Add(f)||!File.Exists(f)||Hash(f)!=line.Substring(0,64))throw new IOException("Verificação falhou: "+Path.GetFileName(f));
  }
  if(Directory.GetFiles(dest,"*",SearchOption.AllDirectories).Length!=expected.Count+1||!expected.Contains(Safe(dest,"Configurador.exe")))throw new IOException("Conteúdo não previsto.");
 }
 static void Shortcut(string dest){
  string desktop=Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
  string file=Path.Combine(desktop,"City Car Driving 2.0 - Configurador "+Edition+".lnk");
  Type t=Type.GetTypeFromProgID("WScript.Shell");if(t==null)return;
  dynamic w=Activator.CreateInstance(t);dynamic link=w.CreateShortcut(file);link.TargetPath=Path.Combine(dest,"Configurador.exe");link.WorkingDirectory=dest;link.IconLocation=Path.Combine(dest,"Configurador.exe")+",0";link.Save();
 }
 static string selectedGame;
 static void Install(string dest,bool test){
  dest=Path.GetFullPath(dest).TrimEnd('\\');
  if(dest.Length<5||Directory.GetParent(dest)==null)throw new IOException("Escolha uma pasta dedicada.");
  string parent=Path.GetDirectoryName(dest);Directory.CreateDirectory(parent);
  if(Directory.Exists(dest)&&(File.GetAttributes(dest)&FileAttributes.ReparsePoint)!=0)throw new IOException("A pasta é uma ligação.");
  string marker=Path.Combine(dest,".crowmakes-ccd2");
  bool exist=Directory.Exists(dest),update=exist&&Directory.EnumerateFileSystemEntries(dest).Any();
  if(update&&(!File.Exists(marker)||File.ReadAllText(marker)!=Edition))throw new IOException("Escolhe uma pasta vazia ou uma instalação da mesma edição.");
  if(!test&&Process.GetProcessesByName("Configurador").Any())throw new IOException("Fecha o configurador antes de atualizar.");
  string tmp=dest+".stage-"+Guid.NewGuid().ToString("N");string old=dest+".anterior-"+Guid.NewGuid().ToString("N").Substring(0,8);
  Extract(tmp);LocalizationBuilder.Build(selectedGame??FindGame.Locate(),tmp);File.WriteAllText(Path.Combine(tmp,".crowmakes-ccd2"),Edition,new UTF8Encoding(false));
  bool moved=false;try{
   if(exist){Directory.Move(dest,old);moved=true;}Directory.Move(tmp,dest);
  }catch{if(moved&&!Directory.Exists(dest))Directory.Move(old,dest);throw;}
  if(!test){Shortcut(dest);MessageBox.Show("Instalação concluída."+ (moved?"\nA edição anterior foi guardada em:\n"+old:""),"Configurador "+Version,MessageBoxButtons.OK,MessageBoxIcon.Information);}
 }
 [STAThread] static int Main(string[] args){
  try{
   if(args.Length==2&&args[0]=="--selftest"){Install(args[1],true);return 0;}
   Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
   string defaultPath=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Programs","CrowMakes","CCD2 Configurador "+Edition);
   using(var f=new Form{Text="Instalar Configurador "+Version+" · "+Edition,ClientSize=new Size(570,248),StartPosition=FormStartPosition.CenterScreen,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,BackColor=Color.FromArgb(25,27,32),ForeColor=Color.White,Font=new Font("Segoe UI",10)}){
    var l=new Label{Text="Pasta da aplicação",Left=20,Top=18,Width=530};var p=new TextBox{Left=20,Top=45,Width=448,Text=defaultPath};var browse=new Button{Text="…",Left=479,Top=43,Width=64,Height=30};var gl=new Label{Text="Pasta da instalação Steam do jogo",Left=20,Top=83,Width=520};var gp=new TextBox{Left=20,Top=107,Width=448,Text=FindGame.Locate()??""};var gb=new Button{Text="…",Left=479,Top=105,Width=64,Height=30};var note=new Label{Text="Prepara as vozes localmente. Não inicia nem altera o jogo.",Left=20,Top=150,Width=520,Height=30};var ok=new Button{Text="Instalar",Left=405,Top=194,Width=138,Height=34};var cancel=new Button{Text="Cancelar",Left=260,Top=194,Width=130,Height=34,DialogResult=DialogResult.Cancel};
    browse.Click+=(s,e)=>{using(var d=new FolderBrowserDialog{Description="Selecionar pasta de instalação",ShowNewFolderButton=true})if(d.ShowDialog()==DialogResult.OK)p.Text=d.SelectedPath;};
    gb.Click+=(s,e)=>{using(var d=new FolderBrowserDialog{Description="Selecionar pasta City Car Driving 2.0",ShowNewFolderButton=false})if(d.ShowDialog()==DialogResult.OK)gp.Text=d.SelectedPath;};
    ok.Click+=(s,e)=>{try{ok.Enabled=false;selectedGame=gp.Text;Install(p.Text,false);f.Close();}catch(Exception x){MessageBox.Show(x.Message,"Instalação",MessageBoxButtons.OK,MessageBoxIcon.Warning);ok.Enabled=true;}};
    f.Controls.AddRange(new Control[]{l,p,browse,gl,gp,gb,note,ok,cancel});f.CancelButton=cancel;Application.Run(f);
   }return 0;
  }catch(Exception e){if(args.Length>0){Console.Error.WriteLine(e);return 1;}MessageBox.Show(e.Message,"Instalação",MessageBoxButtons.OK,MessageBoxIcon.Error);return 1;}
 }
}