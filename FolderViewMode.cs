using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Threading;
using System.Xml.Linq;
using System.Collections.Generic;
using System.Runtime.InteropServices;
[assembly: System.Reflection.AssemblyTitle("Folder View Mode")]
[assembly: System.Reflection.AssemblyProduct("Folder View Mode")]
[assembly: System.Reflection.AssemblyVersion("1.1.1.0")]
[assembly: System.Reflection.AssemblyCopyright("Copyright © 2026 Adollo-Labs")]

[ComImport,Guid("55272A00-42CB-11CE-8135-00AA004BB851"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface Bag {
 void Read([MarshalAs(UnmanagedType.LPWStr)] string key,[In,Out,MarshalAs(UnmanagedType.Struct)] ref object val, IntPtr err);
 void Write([MarshalAs(UnmanagedType.LPWStr)] string key,[In,MarshalAs(UnmanagedType.Struct)] ref object val);
}
class Engine {
 [DllImport("shell32.dll",CharSet=CharSet.Unicode,PreserveSig=false)]
 static extern void SHParseDisplayName(string path,IntPtr ctx,out IntPtr pidl,uint mask,IntPtr attrs);
 [DllImport("shlwapi.dll",CharSet=CharSet.Unicode,PreserveSig=false)]
 static extern void SHGetViewStatePropertyBag(IntPtr pidl,string name,uint flags,ref Guid iid,out Bag bag);
 [DllImport("shell32.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]
 static extern bool SHGetPathFromIDListEx(byte[] pidl,StringBuilder path,uint size,uint flags);
 [StructLayout(LayoutKind.Sequential,Pack=4)]
 struct Key { public Guid fmt; public int pid; }
 [DllImport("propsys.dll",CharSet=CharSet.Unicode,ExactSpelling=true,PreserveSig=false)]
 static extern void PSGetPropertyKeyFromName(string name,out Key key);
 // Slot numbers belong to a single BagMRU tree. Never reuse them across stores.
 enum Store { Local, Roaming }
 static string Root(Store store){
     return store==Store.Roaming ? @"Software\Microsoft\Windows\Shell\" : LocalRoot;
 }
 const string LocalRoot=@"Software\Classes\Local Settings\Software\Microsoft\Windows\Shell\";
 static string[] templates=("5c4f28b5-f869-4e84-8e60-f11db97c5cc7 5fa96407-7e77-483c-ac93-691d05850de8 7d49d726-3c21-4f05-99aa-fdc2c9474656 885a186e-a440-4ada-812b-db871b942259 94d6ddcc-4a68-4175-a374-bd584a510b78 b3690e58-e961-423b-b687-386ebfd83239 4F01EBC5-2385-41f2-A28E-2C5C91FB56E0 51294DA1-D7B1-485b-9E9A-17CFFE33E187 672ECD7E-AF04-4399-875C-0290845B6247 71D642A9-F2B1-42cd-AD92-EB9300C7CC0A DD61BD66-70E8-48dd-9655-65C5E1AAC2D1").Split(' ').Select(s=>new Guid(s).ToString("B").ToUpperInvariant()).ToArray();
 static string[] props="ItemNameDisplay DateModified DateCreated Size ItemTypeText FileExtension DateAccessed ItemFolderPathDisplay Media.Duration Photo.DateTaken Image.Dimensions Rating".Split();
 static string[] vids="137E7700-3573-11CF-AE69-08002B2E1262 0E1FA5E0-3573-11CF-AE69-08002B2E1262 0057D0E0-3573-11CF-AE69-08002B2E1262 65F125E5-7BE1-4810-BA9D-D271C8432CE3 30C2C434-0889-4C8D-985D-A9F71830B0A9".Split();
 public static string backup=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"FolderView","last.xml");
 static Dictionary<string,object> Values(int view,int sort,int sd,int group,int gd){
 var v=new Dictionary<string,object>();
 if(view>0){
 int i=new[]{0,0,1,2,2,2,2,3,4}[view];
 v["Mode"]=new[]{4,3,1,6,8}[i];v["LogicalViewMode"]=new[]{1,4,3,2,5}[i];
 v["IconSize"]=new[]{0,16,16,16,48,96,256,48,32}[view];v["Vid"]="{"+vids[i]+"}";
 }
 Key k;
 if(sort>0){
 PSGetPropertyKeyFromName("System."+props[sort-1],out k);
 byte[] bytes=new byte[44];bytes[16]=1;k.fmt.ToByteArray().CopyTo(bytes,20);
 BitConverter.GetBytes(k.pid).CopyTo(bytes,36);BitConverter.GetBytes(sd).CopyTo(bytes,40);v["Sort"]=bytes;
 }
 if(group>0){
 v["GroupView"]=group==1?0:-1;
 if(group==1){v["GroupByKey:FMTID"]=Guid.Empty.ToString("B");v["GroupByKey:PID"]=0;v["GroupByDirection"]=1;} if(group>1){PSGetPropertyKeyFromName("System."+props[group-2],out k);
 v["GroupByKey:FMTID"]=k.fmt.ToString("B").ToUpperInvariant();v["GroupByKey:PID"]=k.pid;v["GroupByDirection"]=gd;}
 }
 return v;
 }
 static string Shell(Store store,int slot){return Root(store)+@"Bags\"+slot+@"\Shell";}
 // Ask the shell to allocate the canonical slot, even for an unvisited folder.
 static int Identify(Store store,string path){
 IntPtr p;SHParseDisplayName(path,IntPtr.Zero,out p,0,IntPtr.Zero);
 string token="FolderView_"+Guid.NewGuid().ToString("N");
 try{
 Guid id=typeof(Bag).GUID;Bag b;SHGetViewStatePropertyBag(p,"Shell",store==Store.Roaming ? 0x25u : 5u,ref id,out b);
 try{object one=1;b.Write(token,ref one);}finally{Marshal.ReleaseComObject(b);}
 }finally{Marshal.FreeCoTaskMem(p);}
 using(var bags=Registry.CurrentUser.OpenSubKey(Root(store)+"Bags")){
 foreach(string s in bags.GetSubKeyNames()){
 int n;if(!int.TryParse(s,out n))continue;
 using(var k=Registry.CurrentUser.OpenSubKey(Shell(store,n))){
 if(k==null||k.GetValue(token)==null)continue;
 using(var w=Registry.CurrentUser.OpenSubKey(Shell(store,n),true))w.DeleteValue(token);
 return n;
 }}}
 throw new IOException(Ui.NoSlot);
 }
 static string Norm(string path){return path.TrimEnd('\\')+"\\";}
 static void Scan(RegistryKey node,byte[] parent,string root,bool recursive,Dictionary<int,string> found,int depth){
 if(depth>256)return;
 foreach(string s in node.GetSubKeyNames()){
 int index;if(!int.TryParse(s,out index))continue;
 var part=node.GetValue(s) as byte[];
 if(part==null||part.Length<4)continue;
 int len=BitConverter.ToUInt16(part,0);if(len<2||len+2!=part.Length)continue;
 var full=new byte[parent.Length+part.Length];parent.CopyTo(full,0);part.CopyTo(full,parent.Length);
 using(var child=node.OpenSubKey(s)){
 if(child==null)continue;
 var slot=child.GetValue("NodeSlot");
 if(slot is int){
 var buf=new StringBuilder(1024);
 if(SHGetPathFromIDListEx(full,buf,1024,0)){
 string path=Norm(buf.ToString());
 if(path.Equals(root,StringComparison.OrdinalIgnoreCase)||(recursive&&path.StartsWith(root,StringComparison.OrdinalIgnoreCase)))found[(int)slot]=path;
 }}
 if(child.SubKeyCount>0){Array.Resize(ref full,full.Length-2);Scan(child,full,root,recursive,found,depth+1);}
 }}
 }
 static Dictionary<int,string> Find(Store store,string path,bool rec){
 var result=new Dictionary<int,string>();
 using(var k=Registry.CurrentUser.OpenSubKey(Root(store)+"BagMRU"))if(k!=null)Scan(k,new byte[0],Norm(path),rec,result,0);
 return result;
 }
 static string Encode(object val){return val is byte[]?Convert.ToBase64String((byte[])val):val==null?"":val.ToString();}
 // Backups from 1.0 and 1.1.0 contain local entries only.
 static Store RowStore(XElement row){
     return (bool?)row.Attribute("roaming")==true ? Store.Roaming : Store.Local;
 }
 static string Sub(XElement row){
 int slot=(int)row.Attribute("n");int t=(int)row.Attribute("t");
 return Shell(RowStore(row),slot)+"\\"+templates[t]+((bool)row.Attribute("inherit")?"\\Inherit":"");
 }
 static void Snapshot(XElement doc,Store store,int slot,string path,int t,bool inherit,Dictionary<string,object> values){
 var row=new XElement("folder",new XAttribute("n",slot),new XAttribute("path",path),new XAttribute("t",t),new XAttribute("inherit",inherit));
 if(store==Store.Roaming)row.SetAttributeValue("roaming",true);
 using(var k=Registry.CurrentUser.OpenSubKey(Sub(row))){
 foreach(var kv in values){
 object old=k==null?null:k.GetValue(kv.Key);
 if(old!=null&&old.GetType()!=kv.Value.GetType())throw new IOException(Ui.Unknown+kv.Key);
 row.Add(new XElement("v",new XAttribute("key",kv.Key),new XAttribute("exists",old!=null),new XAttribute("after",Encode(kv.Value)),Encode(old)));
 }}
 doc.Add(row);
 }
 static XElement Plan(string path,bool rec,Dictionary<string,object> values){
     var doc=new XElement("backup",new XAttribute("root",path));
     string root=Norm(path);
     foreach(Store store in new[]{Store.Local,Store.Roaming}){
         var found=Find(store,path,rec);
         if(!found.Values.Contains(root,StringComparer.OrdinalIgnoreCase) &&
            (store==Store.Local || path.StartsWith(@"\\"))){
             int slot=Identify(store,path);
             found=Find(store,path,rec);
             string actual;
             if(!found.TryGetValue(slot,out actual) ||
                !actual.Equals(root,StringComparison.OrdinalIgnoreCase))
                 throw new IOException(Ui.Unverified);
         }
         foreach(var pair in found){
             bool top=pair.Value.Equals(root,StringComparison.OrdinalIgnoreCase);
             using(var shell=Registry.CurrentUser.OpenSubKey(Shell(store,pair.Key))){
                 if(!top && shell==null)continue;
                 for(int t=0;t<templates.Length;t++){
                     if(top){
                         Snapshot(doc,store,pair.Key,pair.Value,t,false,values);
                         if(rec)Snapshot(doc,store,pair.Key,pair.Value,t,true,values);
                         continue;
                     }
                     using(var k=shell.OpenSubKey(templates[t])){
                         if(k==null)continue;
                         Snapshot(doc,store,pair.Key,pair.Value,t,false,values);
                         using(var inh=k.OpenSubKey("Inherit"))
                             if(inh!=null)Snapshot(doc,store,pair.Key,pair.Value,t,true,values);
                     }
                 }
             }
         }
     }
     return doc;
 }
 public static string Apply(string path,bool rec,int view,int sort,int sd,int group,int gd){
 if(!Directory.Exists(path))throw new IOException(Ui.Unavailable);
 var values=Values(view,sort,sd,group,gd);
 if(values.Count==0)throw new IOException(Ui.Select);
 var doc=Plan(path,rec,values);
 int count=doc.Elements().Select(row=>(string)row.Attribute("path")).Distinct(StringComparer.OrdinalIgnoreCase).Count();
 Directory.CreateDirectory(Path.GetDirectoryName(backup));
 doc.Save(backup+".tmp");
 if(File.Exists(backup))File.Replace(backup+".tmp",backup,null);else File.Move(backup+".tmp",backup);
 foreach(var row in doc.Elements())using(var k=Registry.CurrentUser.CreateSubKey(Sub(row))){
 foreach(var kv in values)k.SetValue(kv.Key,kv.Value);
 }
 return string.Format(Ui.Done, count, rec ? Ui.Inherited : Ui.Single);
 }
 public static string Undo(){
 var doc=XElement.Load(backup);var maps=doc.Elements().Select(RowStore).Distinct()
     .ToDictionary(store=>store,store=>Find(store,(string)doc.Attribute("root"),true));
 var types=Values(1,1,1,2,1);int skipped=0,done=0;
 foreach(var row in doc.Elements()){
 string path; if(!maps[RowStore(row)].TryGetValue((int)row.Attribute("n"),out path)||!path.Equals((string)row.Attribute("path"),StringComparison.OrdinalIgnoreCase)){skipped++;continue;}
 using(var k=Registry.CurrentUser.OpenSubKey(Sub(row),true)){
 if(k==null){skipped++;continue;}
 foreach(var item in row.Elements()){
 string name=(string)item.Attribute("key");var type=types[name];var current=k.GetValue(name);
 if(current==null||Encode(current)!=(string)item.Attribute("after")){skipped++;continue;}
 if(!(bool)item.Attribute("exists"))k.DeleteValue(name);
 else if(type is byte[])k.SetValue(name,Convert.FromBase64String(item.Value));
 else if(type is int)k.SetValue(name,int.Parse(item.Value));else k.SetValue(name,item.Value);
 done++;
 }}}
 return string.Format(Ui.Restored, done, skipped);
 }
}

class MainWindow:Form {
 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 [STAThread] static void Main(string[] args){
 SetProcessDPIAware();Application.EnableVisualStyles();
 using(var m=new Mutex(true,@"Local\FolderView_App_927b35",out created)){
 if(!created){MessageBox.Show(Ui.Already);return;}
 Application.Run(new MainWindow(args));
 }}
 static bool created;
 readonly Color blue=Color.FromArgb(21,92,181),ink=Color.FromArgb(28,43,65),muted=Color.FromArgb(78,96,118);
 TextBox path;CheckBox rec;ComboBox view,sort,sd,group,gd;
 Label info;Button apply,undo,browse;ProgressBar progress;bool busy;float scale;
 int Px(int n){return (int)Math.Round(n*scale);}
 T Add<T>(T c,int x,int y,int w,int h,string text) where T:Control{
 c.Text=text;c.SetBounds(Px(x),Px(y),Px(w),Px(h));Controls.Add(c);return c;
 }
 Label Title(string text,int x,int y,int width){
 return Add(new Label{TextAlign=ContentAlignment.MiddleLeft,Font=new Font("Segoe UI Semibold",10)},x,y,width,26,text);
 }
 ComboBox List(int x,int y,int width,string items,int index){
 var c=Add(new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Standard,MaxDropDownItems=15,IntegralHeight=false,DropDownHeight=Px(330)},x,y,width,32,"");
 c.Items.AddRange(items.Split('|'));c.SelectedIndex=index;return c;
 }
 Button Btn(string name,int x,int y,int w,bool primary){
 var b=Add(new Button{FlatStyle=FlatStyle.Flat,BackColor=primary?blue:Color.White,ForeColor=primary?Color.White:ink,Cursor=Cursors.Hand},x,y,w,36,name);
 b.FlatAppearance.BorderColor=primary?blue:Color.FromArgb(194,204,217);return b;
 }
 public MainWindow(string[] args){
 using(var g=CreateGraphics())scale=g.DpiX/96f;
 AutoScaleMode=AutoScaleMode.None;Font=new Font("Segoe UI",10);ForeColor=ink;BackColor=Color.FromArgb(245,248,252);
 Text="Folder View Mode";Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
 ClientSize=new Size(Px(622),Px(508));
 Add(new Label{Font=new Font("Segoe UI Semibold",17),TextAlign=ContentAlignment.MiddleLeft},26,14,562,40,Ui.Heading);
 Add(new Label{ForeColor=muted},28,59,570,26,Ui.Hint);
 path=Add(new TextBox(),29,92,451,32,args.Length>0?args[0]:"");
 browse=Btn(Ui.Browse,491,87,102,false);
 browse.Click+=delegate{using(var dlg=new FolderBrowserDialog{ShowNewFolderButton=false,Description=Ui.Choose,RootFolder=Environment.SpecialFolder.Desktop}){
 if(Directory.Exists(path.Text))dlg.SelectedPath=path.Text;
 if(dlg.ShowDialog(this)==DialogResult.OK)path.Text=dlg.SelectedPath;}};
 rec=Add(new CheckBox{Checked=true},29,127,566,30,Ui.Recursive);
 Add(new Panel{BackColor=Color.FromArgb(218,226,237)},29,169,564,1,"");
 string names=Ui.Columns;
 string dirs=Ui.Directions;
 Title(Ui.View,29,188,135);
 view=List(172,188,421,Ui.Modes,1);
 Title(Ui.Sort,29,237,135);
 sort=List(172,237,230,Ui.Keep+names,1);sd=List(413,237,180,dirs,0);
 Title(Ui.Group,29,286,140);
 group=List(172,286,230,Ui.Grouping+names,1);gd=List(413,286,180,dirs,0);
 sort.SelectedIndexChanged+=delegate{sd.Enabled=sort.SelectedIndex>0;};
 group.SelectedIndexChanged+=delegate{gd.Enabled=group.SelectedIndex>1;};gd.Enabled=false;
 Add(new Label{ForeColor=muted,Font=new Font("Segoe UI",9.5f)},29,338,570,49,Ui.Warning);
 progress=Add(new ProgressBar{Visible=false,Style=ProgressBarStyle.Marquee},29,389,564,5,"");
 info=Add(new Label{ForeColor=blue,AutoEllipsis=true},29,400,565,42,"");
 undo=Btn(Ui.Undo,29,448,286,false);undo.Enabled=File.Exists(Engine.backup);
 apply=Btn(Ui.Apply,421,448,172,true);
 apply.Click+=delegate{Run(false);};undo.Click+=delegate{Run(true);};
 AllowDrop=true;
 DragEnter+=delegate(object o,DragEventArgs e){if(!busy&&e.Data.GetDataPresent(DataFormats.FileDrop))e.Effect=DragDropEffects.Copy;};
 DragDrop+=delegate(object o,DragEventArgs e){var a=e.Data.GetData(DataFormats.FileDrop) as string[];
 if(!busy&&a!=null&&a.Length==1&&Directory.Exists(a[0])){path.Text=a[0];info.Text="";}else info.Text=Ui.Drop;};
 FormClosing+=delegate(object o,FormClosingEventArgs e){e.Cancel=busy;};
 }
 void Run(bool restore){
 if(busy)return;
 try{
 string dir=restore?(string)XElement.Load(Engine.backup).Attribute("root"):Environment.ExpandEnvironmentVariables(path.Text.Trim().Trim('"'));
 if(dir.Length==2&&dir[1]==':')dir+="\\";
 if(!Path.IsPathRooted(dir)||(!dir.StartsWith(@"\\")&&(dir.Length<3||dir[1]!=':'||(dir[2]!='\\'&&dir[2]!='/'))))throw new IOException(Ui.FullPath);
 dir=Path.GetFullPath(dir);
 bool all=rec.Checked;int v=view.SelectedIndex,s=sort.SelectedIndex,g=group.SelectedIndex,a=sd.SelectedIndex==0?1:-1,b=gd.SelectedIndex==0?1:-1;
 if(!restore&&v+s+g==0)throw new IOException(Ui.Select);
 string msg=restore?Ui.RestorePrompt:all?Ui.TreePrompt:Ui.FolderPrompt;
 if(MessageBox.Show(this,msg+"\n\n"+dir+"\n\n"+(restore?Ui.RestoreNote:Ui.Overwrite),Text,MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
 busy=true;Enabled=false;progress.Visible=true;info.Text=Ui.Progress;
 var worker=new Thread(new ThreadStart(delegate{
 string result;bool failed=false;
 try{result=restore?Engine.Undo():Engine.Apply(dir,all,v,s,a,g,b);}
 catch(Exception ex){failed=true;result=ex.Message;}
 BeginInvoke(new Action(delegate{busy=false;Enabled=true;progress.Visible=false;undo.Enabled=File.Exists(Engine.backup);
 info.Text=failed?Ui.Failed:result;
 if(failed)MessageBox.Show(this,result,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);}));
 }));
 worker.SetApartmentState(ApartmentState.STA);worker.Start();
 }catch(Exception ex){MessageBox.Show(this,ex.Message,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
 }
}
