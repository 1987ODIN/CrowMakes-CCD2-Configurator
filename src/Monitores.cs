using System;using System.Collections.Generic;using System.Drawing;using System.Linq;using System.Management;using System.Runtime.InteropServices;using System.Windows.Forms;
class DisplayChoice {
 public Screen Screen;public int Index;public string Id,Name;public Size Native,Current;public List<Size> Modes=new List<Size>();public int MaxHz;
 public bool NativeKnown{get{return Native.Width>0&&Native.Height>0;}}
 public override string ToString(){if(Screen==null)return "Automático";var n=System.Text.RegularExpressions.Regex.Match(Screen.DeviceName,@"\d+$");return (n.Success?n.Value:(Index+1).ToString())+" — "+(String.IsNullOrWhiteSpace(Name)?"Monitor":Name);}
 public string Details(){if(Screen==null)return "Monitor principal do Windows";return (String.IsNullOrEmpty(Name)?"Monitor":Name)+" · atual "+Current.Width+" × "+Current.Height+(NativeKnown?" · nativa "+Native.Width+" × "+Native.Height:" · nativa não confirmada");}
}
static class WinMon {
 [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)] struct DD{public int cb;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)]public string DeviceName;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)]public string DeviceString;public int StateFlags;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)]public string DeviceID;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)]public string DeviceKey;}
 [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)] struct DM{[MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)]public string Name;public ushort SpecVersion,DriverVersion,Size,DriverExtra;public uint Fields;public int PosX,PosY;public uint Orientation,FixedOutput;public short Color,Duplex,YRes,TTOption,Collate;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)]public string FormName;public ushort LogPixels;public uint Bits,Width,Height,Flags,Hz,ICMMethod,ICMIntent,MediaType,DitherType,Reserved1,Reserved2,PanningWidth,PanningHeight;}
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern bool EnumDisplayDevices(string name,uint i,ref DD d,uint flags);
 [DllImport("user32.dll",CharSet=CharSet.Unicode,EntryPoint="EnumDisplaySettingsW")]static extern bool EnumDisplaySettings(string n,int mode,ref DM d);
 [DllImport("user32.dll")]static extern bool SetProcessDPIAware();
 public static void Dpi(){try{SetProcessDPIAware();}catch{}}
 class Edid {public string Instance,Name;public Size Native;public readonly List<Size> Modes=new List<Size>();}
 static string Clean(string x){if(x==null)return "";return x.EndsWith("_0",StringComparison.Ordinal)?x.Substring(0,x.Length-2):x;}
 static string TextValue(object a){var ar=a as Array;if(ar==null)return "";var chars=new List<char>();foreach(var x in ar){char c=(char)Convert.ToUInt16(x);if(c!=0)chars.Add(c);}return new string(chars.ToArray()).Trim();}
 static Dictionary<string,Edid> ReadEdid(){var r=new Dictionary<string,Edid>(StringComparer.OrdinalIgnoreCase);
  try{using(var q=new ManagementObjectSearcher(@"root\wmi","SELECT InstanceName,UserFriendlyName FROM WmiMonitorID"))using(var rows=q.Get())foreach(ManagementObject x in rows){string k=Clean(Convert.ToString(x["InstanceName"]));r[k]=new Edid{Instance=k,Name=TextValue(x["UserFriendlyName"])};}}catch{}
  try{using(var q=new ManagementObjectSearcher(@"root\wmi","SELECT InstanceName,PreferredMonitorSourceModeIndex,MonitorSourceModes FROM WmiMonitorListedSupportedSourceModes"))using(var rows=q.Get())foreach(ManagementObject x in rows){string k=Clean(Convert.ToString(x["InstanceName"]));Edid ed;if(!r.TryGetValue(k,out ed)){ed=new Edid{Instance=k};r[k]=ed;}var a=x["MonitorSourceModes"] as Array;if(a==null)continue;int i=0,preferred=Convert.ToInt32(x["PreferredMonitorSourceModeIndex"]);foreach(ManagementBaseObject s in a){int w=Convert.ToInt32(s["HorizontalActivePixels"]),h=Convert.ToInt32(s["VerticalActivePixels"]);if(w>0&&h>0){var sz=new Size(w,h);if(!ed.Modes.Contains(sz))ed.Modes.Add(sz);if(i==preferred)ed.Native=sz;}i++;}}}catch{}
  return r;
 }
 static string Product(string id){if(String.IsNullOrEmpty(id))return "";var p=id.Replace('#','\\').Split('\\');for(int i=0;i<p.Length-1;i++)if(p[i].Equals("DISPLAY",StringComparison.OrdinalIgnoreCase)||p[i].Equals("MONITOR",StringComparison.OrdinalIgnoreCase))return p[i+1];return "";}
 static Edid Match(Dictionary<string,Edid> edids,string id,string deviceInterface){string x=(deviceInterface??"").Replace('#','\\');var exact=edids.Values.Where(y=>x.IndexOf(y.Instance,StringComparison.OrdinalIgnoreCase)>=0).ToArray();if(exact.Length==1)return exact[0];string prod=Product(id);var same=edids.Values.Where(y=>Product(y.Instance).Equals(prod,StringComparison.OrdinalIgnoreCase)).ToArray();return same.Length==1?same[0]:null;}
 static void ReadDriverModes(DisplayChoice d){var all=new HashSet<Size>();for(int n=0;n<4096;n++){DM m=new DM();m.Size=(ushort)Marshal.SizeOf(m);if(!EnumDisplaySettings(d.Screen.DeviceName,n,ref m))break;if(m.Bits<24||m.Width<640||m.Height<400)continue;all.Add(new Size((int)m.Width,(int)m.Height));if(m.Width==(uint)d.Native.Width&&m.Height==(uint)d.Native.Height)d.MaxHz=Math.Max(d.MaxHz,(int)m.Hz);}
  DM cur=new DM();cur.Size=(ushort)Marshal.SizeOf(cur);if(EnumDisplaySettings(d.Screen.DeviceName,-1,ref cur)&&cur.Width>0&&cur.Height>0)d.Current=new Size((int)cur.Width,(int)cur.Height);else d.Current=d.Screen.Bounds.Size;
  all.Add(d.Current);if(all.Count==1&&d.NativeKnown)all.Add(d.Native);d.Modes=all.OrderByDescending(s=>(long)s.Width*s.Height).ThenByDescending(s=>s.Width).ToList();
 }
 public static List<DisplayChoice> List(){var a=new List<DisplayChoice>{new DisplayChoice{Index=-1,Id="",Name="Automático"}};var screens=Screen.AllScreens;var edids=ReadEdid();for(int i=0;i<screens.Length;i++){Screen s=screens[i];DD m=new DD();m.cb=Marshal.SizeOf(m);EnumDisplayDevices(s.DeviceName,0,ref m,0);DD dev=new DD();dev.cb=Marshal.SizeOf(dev);EnumDisplayDevices(s.DeviceName,0,ref dev,1);var ed=Match(edids,m.DeviceID,dev.DeviceID);var d=new DisplayChoice{Screen=s,Index=i,Id=m.DeviceID??"",Name=ed!=null&&!String.IsNullOrEmpty(ed.Name)?ed.Name:m.DeviceString,Native=ed!=null?ed.Native:Size.Empty};ReadDriverModes(d);a.Add(d);}return a;}
}

