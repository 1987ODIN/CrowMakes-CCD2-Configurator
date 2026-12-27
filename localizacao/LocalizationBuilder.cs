using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.Security.Cryptography;
static class LocalizationBuilder {
 static string Hash(string f){using(var s=File.OpenRead(f))using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(s)).Replace("-","");}
 static void CopyExact(Stream input,Stream output,long n){
  byte[] buf=new byte[1<<20];while(n>0){int ct=input.Read(buf,0,(int)Math.Min(buf.Length,n));if(ct<=0)throw new EndOfStreamException("Patch truncado.");output.Write(buf,0,ct);n-=ct;}
 }
 public static void Build(string game,string stage){
  if(FindGame.Running())throw new IOException("Fecha o jogo antes de preparar os idiomas.");
  game=ModKit.GameDir(game);if(game==null)throw new IOException("Não foi encontrada uma instalação válida.");
  if(ModKit.GameBuild(game)!=ModKit.Build)throw new IOException("Versão do jogo incompatível. Steam build esperado: "+ModKit.Build);
  string source=Path.Combine(game,@"CityCarDriving2\Content\Common\Audio\FMOD\Desktop");
  string patches=Path.Combine(stage,"Patches"),dest=Path.Combine(stage,@"Mods\Vozes");Directory.CreateDirectory(dest);
  string[] names={"FMB_Fines_en.bank","FMB_TrainingMissions_EN.bank","FMB_Prologue_EN.bank","FMB_Story_EN.bank"};
  string[] outputNames={"FMB_Fines_pt.bank","FMB_TrainingMissions_pt.bank","FMB_Prologue_pt.bank","FMB_Story_pt.bank"};
  int seen=0;
  foreach(string line in File.ReadAllLines(Path.Combine(patches,"banks.txt"))){
   string[] p=line.Split('|');if(p.Length!=5||seen>=names.Length||p[0]!=names[seen]||p[1]!=outputNames[seen])throw new IOException("Manifesto dos bancos inválido.");seen++;
   string original=Path.Combine(source,p[0]),outpath=Path.Combine(dest,p[1]),delta=Path.Combine(patches,Path.GetFileNameWithoutExtension(p[1])+".delta");
   if(!File.Exists(original)||Hash(original)!=p[2])throw new IOException("Banco original diferente: "+p[0]+". Verifica os ficheiros do jogo na Steam.");
   long expected=Int64.Parse(p[4]);if(expected<=0||expected>200000000)throw new IOException("Tamanho inválido.");
   using(var b=new FileStream(original,FileMode.Open,FileAccess.Read,FileShare.Read))
   using(var d=new BinaryReader(File.OpenRead(delta)))
   using(var o=new FileStream(outpath,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
    if(Encoding.ASCII.GetString(d.ReadBytes(6))!="CCD2D1")throw new IOException("Formato do patch inválido.");
    while(true){byte tag=d.ReadByte();if(tag==255)break;
     if(tag==0){uint off=d.ReadUInt32(),n=d.ReadUInt32();if((long)off+n>b.Length||o.Length+n>expected)throw new IOException("Cópia inválida.");b.Position=off;CopyExact(b,o,n);}
     else if(tag==1){uint n=d.ReadUInt32();if(o.Length+n>expected)throw new IOException("Dados inválidos.");CopyExact(d.BaseStream,o,n);}
     else throw new IOException("Comando inválido.");
    }
    if(d.BaseStream.Position!=d.BaseStream.Length||o.Length!=expected)throw new IOException("Tamanho final inválido.");
   }
   if(Hash(outpath)!=p[3])throw new IOException("Hash final não corresponde: "+p[1]);
  }
  if(seen!=4)throw new IOException("Faltam bancos no manifesto.");
  // Only the known transient patch files in the newly extracted staging directory.
  foreach(string f in Directory.GetFiles(patches)){File.Delete(f);}Directory.Delete(patches);
 }
}