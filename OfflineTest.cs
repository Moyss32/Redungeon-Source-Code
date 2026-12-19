using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Input.Touch;
using System.Diagnostics;
class Host:Form {

 Bitmap image=new Bitmap(354,600,System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
 Rectangle area;
 static void Swipe(int x,int y){
  Desktop.MoveX=x;
  Desktop.MoveY=y;
  
 }
 static void SaveGame(Game game){
  var flags=System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
  game.GetType().GetMethod("OnEnteringBackground",flags)?.Invoke(game,null);
  Desktop.Save();
 }
 [STAThread] static void Main(string[] args){
  Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);
  Desktop.Test=args.Length==1 && args[0]=="test";
  if(Desktop.Test)Desktop.Profile=Path.GetFullPath("../work/testOffline");
  try{
   Desktop.Load();
   var game=(Game)Activator.CreateInstance(System.Reflection.Assembly.LoadFrom("KnighterAndroid.dll").GetType("Knighter.Game1"));
   game.Start();
   if(Desktop.Test){
    using(var view=new Host(game)){
    view.CreateControl();
    var asm=game.GetType().Assembly;
    var coreType=asm.GetType("Knighter.Core");
    var flags=System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Instance;
    var core=coreType.GetProperty("Instance",flags).GetValue(null);
    Action<int,int> click=(x,y)=>{TouchPanel.Send(x,y,2);TouchPanel.Send(x,y,3);};
    string screen=File.ReadAllText("../work/screen.txt").Trim();
    for(int i=0;i<2701;i++){
     if(i==350)click(177,330);
     if(i==1150){
      if(screen=="submenu")click(330,20);
      else if(screen=="shop")click(177,550);
      else click(177,230);
     }
     if(i==1290&&screen=="pause")click(26,21);
     if(i==1320&&screen=="facts") {
      var facts=asm.GetType("Knighter.States.FactsState");
      var page=Enum.ToObject(facts.GetNestedType("FactsPage",flags),0);
      coreType.GetMethod("PushState",flags).Invoke(core,new object[]{Activator.CreateInstance(facts,new object[]{page})});
     }
     if(screen=="facts"&&i==1600)click(330,285);
     if(screen=="shop"&&i==1600)click(177,480);
     if(screen=="death"&&i>1200&&i<2100&&i%20==0)view.OnKeyDown(new KeyEventArgs(Keys.W));
     if(screen=="death"&&i==2180)click(177,310);
     if(screen=="death"&&i==2300)click(177,300);
     if(screen=="death"&&i==2420)click(268,180);
     TouchPanel.Advance();game.Step(i%10==0);
     if(i%100==0)using(var file=File.Create("../work/frame"+screen+i+".png"))game.GraphicsDevice.Screen.SaveAsPng(file,354,600);
    }
    } SaveGame(game);File.WriteAllText("../work/status.txt","OK");Environment.Exit(0);return;
   }
   Application.EnableVisualStyles();
   using(var window=new Host(game)){
    window.Show();
    var clock=Stopwatch.StartNew();double next=0;
    while(window.Visible){
     Application.DoEvents();
     if(!window.Visible)break;
     var now=clock.Elapsed.TotalMilliseconds;
     if(!window.ContainsFocus||window.WindowState==FormWindowState.Minimized){next=now;System.Threading.Thread.Sleep(30);continue;}
     if(now<next){System.Threading.Thread.Sleep(1);continue;}
     next=Math.Max(next+1000d/60,now-40);
     TouchPanel.Advance();game.Step();game.GraphicsDevice.Screen.Copy(window.image);window.Invalidate();
    }
    SaveGame(game);Environment.Exit(0);
   }
  }catch(Exception e){
   Directory.CreateDirectory(Desktop.Profile);
   File.WriteAllText(Desktop.Test?"../work/status.txt":Path.Combine(Desktop.Profile,"erro.txt"),e.ToString());
   if(!Desktop.Test)MessageBox.Show(e.GetBaseException().Message,"Redungeon PC");
   Environment.Exit(1);
  }
 }
 Host(Game g){
  Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);Text="Redungeon  •  WASD / Setas  •  F11";
  DoubleBuffered=true;BackColor=System.Drawing.Color.Black;StartPosition=FormStartPosition.CenterScreen;
  int h=Math.Min(Screen.PrimaryScreen.WorkingArea.Height-85,900);
  ClientSize=new Size(h*354/600,h);MinimumSize=new Size(250,420);
 }
 protected override void OnPaint(PaintEventArgs e){
  float s=Math.Min(ClientSize.Width/354f,ClientSize.Height/600f);
  area=new Rectangle((ClientSize.Width-(int)(354*s))/2,(ClientSize.Height-(int)(600*s))/2,(int)(354*s),(int)(600*s));
  e.Graphics.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
  e.Graphics.PixelOffsetMode=System.Drawing.Drawing2D.PixelOffsetMode.Half;
  e.Graphics.DrawImage(image,area);
 }
 void Touch(MouseEventArgs e,int state){if(area.Width>0)TouchPanel.Send((e.X-area.X)*354/area.Width,(e.Y-area.Y)*600/area.Height,state);}
 protected override void OnMouseDown(MouseEventArgs e){Touch(e,2);}
 protected override void OnMouseMove(MouseEventArgs e){if(e.Button==MouseButtons.Left)Touch(e,1);}
 protected override void OnMouseUp(MouseEventArgs e){Touch(e,3);}
 protected override bool IsInputKey(Keys keyData){
  switch(keyData & Keys.KeyCode){
   case Keys.Left: case Keys.Right: case Keys.Up: case Keys.Down: return true;
   default: return base.IsInputKey(keyData);
  }
 }
 protected override void OnKeyUp(KeyEventArgs e){if(e.KeyCode==Keys.Escape)GamePad.Back=false;}
 protected override void OnKeyDown(KeyEventArgs e){
  switch(e.KeyCode){
   case Keys.W:case Keys.Up:Swipe(0,-1);break;
   case Keys.S:case Keys.Down:Swipe(0,1);break;
   case Keys.A:case Keys.Left:Swipe(-1,0);break;
   case Keys.D:case Keys.Right:Swipe(1,0);break;
   case Keys.Escape:GamePad.Back=true;break;
   case Keys.Space:Desktop.Skill=true;break; case Keys.Enter:TouchPanel.Send(177,330,2);TouchPanel.Send(177,330,3);break;
   case Keys.F11:
    bool full=FormBorderStyle==FormBorderStyle.None;
    WindowState=FormWindowState.Normal;
    FormBorderStyle=full?FormBorderStyle.Sizable:FormBorderStyle.None;
    if(!full)WindowState=FormWindowState.Maximized;
    break;
  }
 }
}








