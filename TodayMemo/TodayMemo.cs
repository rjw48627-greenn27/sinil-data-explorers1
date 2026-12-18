using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
public class Item { public string Text; public bool Done; public DateTime Due; public bool Notified; }
public class MemoState { public bool Pin; public List<Item> Items = new List<Item>(); }
public class Memo : Form {
 static string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ShinilTodayMemo","memo.xml");
 MemoState state = new MemoState(); TextBox input; DateTimePicker time; CheckBox timed,pin; FlowLayoutPanel list; Label empty; NotifyIcon notice; Timer timer;
 Color bg=Color.FromArgb(249,247,239), ink=Color.FromArgb(43,51,49), green=Color.FromArgb(38,110,88);
 public Memo() {
 Text="오늘 메모"; ClientSize=new Size(340,590); MinimumSize=new Size(320,420); StartPosition=FormStartPosition.CenterScreen; BackColor=bg; ForeColor=ink; Font=new Font("Malgun Gothic",10); MaximizeBox=false;
 try { if(File.Exists(path)) using(var s=File.OpenRead(path)) state=(MemoState)new XmlSerializer(typeof(MemoState)).Deserialize(s); } catch(Exception e){ MessageBox.Show("저장 내용을 불러오지 못했습니다: "+e.Message); }
 var header=new Panel{Dock=DockStyle.Top,Height=146,Padding=new Padding(14),BackColor=bg}; Controls.Add(header);
 var title=new Label{Text="오늘 할 일",Font=new Font("Malgun Gothic",20,FontStyle.Bold),Location=new Point(14,10),AutoSize=true}; header.Controls.Add(title);
 pin=new CheckBox{Text="항상 위",AutoSize=true,Location=new Point(240,22),Checked=state.Pin,Anchor=AnchorStyles.Top|AnchorStyles.Right}; header.Controls.Add(pin); TopMost=state.Pin; pin.CheckedChanged+=(s,e)=>{TopMost=state.Pin=pin.Checked;Save();};
 input=new TextBox{Location=new Point(14,59),Width=235,Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right}; header.Controls.Add(input);
 var add=new Button{Text="넣기",Location=new Point(254,57),Size=new Size(72,32),Anchor=AnchorStyles.Top|AnchorStyles.Right,FlatStyle=FlatStyle.Flat,BackColor=green,ForeColor=Color.White}; add.FlatAppearance.BorderSize=0; header.Controls.Add(add); add.Click+=(s,e)=>Add(); input.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;Add();}};
 timed=new CheckBox{Text="시간 알림",Location=new Point(14,103),AutoSize=true}; header.Controls.Add(timed);
 time=new DateTimePicker{Format=DateTimePickerFormat.Custom,CustomFormat="HH:mm",ShowUpDown=true,Location=new Point(125,100),Width=85,Enabled=false,Value=DateTime.Now.AddMinutes(5)}; header.Controls.Add(time); timed.CheckedChanged+=(s,e)=>time.Enabled=timed.Checked;
 list=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(12,4,12,12),BackColor=bg}; Controls.Add(list); list.BringToFront(); list.SizeChanged+=(s,e)=>ResizeRows();
 notice=new NotifyIcon{Icon=SystemIcons.Information,Text="오늘 메모",Visible=true}; timer=new Timer{Interval=1000}; timer.Tick+=(s,e)=>CheckDue(); timer.Start(); FormClosed+=(s,e)=>{timer.Stop();notice.Dispose();}; Render();
 }
 void Save(){try{Directory.CreateDirectory(Path.GetDirectoryName(path)); string tmp=path+".tmp"; using(var s=File.Create(tmp)) new XmlSerializer(typeof(MemoState)).Serialize(s,state); if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);}catch(Exception e){MessageBox.Show("저장하지 못했습니다: "+e.Message);}}
 void Add(){string t=input.Text.Trim();if(t.Length==0)return; DateTime due=DateTime.MinValue;if(timed.Checked){due=DateTime.Today.AddHours(time.Value.Hour).AddMinutes(time.Value.Minute);if(due<=DateTime.Now){MessageBox.Show("오늘의 현재 시각 이후로 설정해 주세요.");return;}}state.Items.Insert(0,new Item{Text=t,Due=due});input.Clear();timed.Checked=false;Save();Render();input.Focus();}
 void ResizeRows(){foreach(Control c in list.Controls)c.Width=Math.Max(230,list.ClientSize.Width-42);}
 void Render(){list.SuspendLayout();while(list.Controls.Count>0)list.Controls[0].Dispose(); if(state.Items.Count==0){empty=new Label{Text="아직 할 일이 없어요.\n위에서 오늘 할 일을 넣어 보세요.",AutoSize=false,Height=70,ForeColor=Color.Gray,TextAlign=ContentAlignment.MiddleCenter};list.Controls.Add(empty);}foreach(var i in state.Items.OrderBy(x=>x.Done)){var row=new Panel{Height=72,BackColor=Color.White,Margin=new Padding(0,0,0,8)};var check=new CheckBox{Checked=i.Done,AutoSize=true,Location=new Point(10,12)}; var label=new Label{Text=i.Text,Location=new Point(36,9),Height=37,Width=240,Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Top,Font=new Font("Malgun Gothic",10,i.Done?FontStyle.Strikeout:FontStyle.Regular),ForeColor=i.Done?Color.Gray:ink,AutoEllipsis=true};row.Controls.Add(check);row.Controls.Add(label);if(i.Due!=DateTime.MinValue)row.Controls.Add(new Label{Text="알림 "+i.Due.ToString("HH:mm"),Location=new Point(36,46),AutoSize=true,ForeColor=Color.Gray,Font=new Font("Malgun Gothic",9)});check.CheckedChanged+=(s,e)=>{i.Done=check.Checked;Save();BeginInvoke((Action)Render);};list.Controls.Add(row);}ResizeRows();list.ResumeLayout();}
 void CheckDue(){var due=state.Items.Where(i=>!i.Done&&!i.Notified&&i.Due!=DateTime.MinValue&&i.Due<=DateTime.Now).ToList();if(due.Count==0)return;foreach(var i in due)i.Notified=true;Save();notice.ShowBalloonTip(10000,"오늘 메모 · 시간 알림",string.Join("\n",due.Select(i=>i.Text)),ToolTipIcon.Info);System.Media.SystemSounds.Asterisk.Play();}
 [STAThread] static void Main(string[] args){ if(args.Contains("--self-test")){var s=new MemoState{Pin=true};s.Items.Add(new Item{Text="완료",Done=true});s.Items.Add(new Item{Text="수업 준비",Due=DateTime.Today.AddHours(15)});using(var m=new MemoryStream()){var x=new XmlSerializer(typeof(MemoState));x.Serialize(m,s);m.Position=0;var r=(MemoState)x.Deserialize(m);if(!r.Pin||r.Items.OrderBy(i=>i.Done).First().Text!="수업 준비")Environment.Exit(1);}return;}Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new Memo());}
}
