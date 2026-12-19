extern alias mg;
using System;
using System.IO;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using X=mg::Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public static class Desktop {
 public static string Profile=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"RedungeonPC");
 static Dictionary<string,string> values=new Dictionary<string,string>();
 public static void Load(){
  Directory.CreateDirectory(Profile);
  string path=Path.Combine(Profile,"perfil.dat");
  if(!File.Exists(path))return;
  using(var reader=new BinaryReader(File.OpenRead(path))){
   while(reader.BaseStream.Position<reader.BaseStream.Length) values[reader.ReadString()]=reader.ReadString();
  }
 }
 public static void SetField(string key,string value){values[key]=value??"";}
 public static bool FieldExist(string key)=>values.ContainsKey(key);
 public static string GetField(string key)=>FieldExist(key)?values[key]:"";
 public static void Save(){
  string path=Path.Combine(Profile,"perfil.dat");
  using(var writer=new BinaryWriter(File.Create(path+".tmp"))){
   foreach(var pair in values){writer.Write(pair.Key);writer.Write(pair.Value);}
  }
  if(File.Exists(path))File.Replace(path+".tmp",path,path+".bak");
  else File.Move(path+".tmp",path);
 }
 public static Stream Open(string path)=>File.OpenRead(path);
 public static string[] Split(string text,char c,StringSplitOptions options)=>text.Split(new[]{c},options);
 public static bool Test;
 public static int MoveX,MoveY;
 public static bool Skill;
 public static void Keyboard(object scheme){
  if(MoveX==0&&MoveY==0&&!Skill)return;
  var type=scheme.GetType();
  var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public;
  var parent=type.BaseType;
  var play=parent.GetField("playState",flags).GetValue(scheme);
  if(MoveX!=0||MoveY!=0)play.GetType().GetMethod("Jump",flags).Invoke(play,new object[]{new X.Vector2(MoveX,MoveY)});
  if(Skill)parent.GetMethod("TapSkillButton",flags).Invoke(scheme,null);
 }

}
namespace Microsoft.Xna.Framework {
 public class GameTime {public TimeSpan ElapsedGameTime=>TimeSpan.FromTicks(166667);} public class Game {
  public Content.ContentManager Content {get;}=new Content.ContentManager();
  public GraphicsDevice GraphicsDevice {get;}=new GraphicsDevice();
  public bool IsActive=>true;
  protected virtual void Initialize(){LoadContent();}
  protected virtual void LoadContent(){}
  protected virtual void UnloadContent(){}
  protected virtual void Update(GameTime time){}
  protected virtual void Draw(GameTime time){}
  public void Start(){Initialize();}

  public void Step(bool draw=true){
   var time=new GameTime();
   Update(time); Desktop.MoveX=Desktop.MoveY=0; Desktop.Skill=false;
   if(draw)Draw(time);
  }
 }
 public class GraphicsDeviceManager {
  public GraphicsDevice GraphicsDevice {get;}
  public GraphicsDeviceManager(Game game){GraphicsDevice=game.GraphicsDevice;}
  public int PreferredBackBufferWidth=>354;
  public int PreferredBackBufferHeight=>600;
  public bool IsFullScreen {get;set;}
  public X.DisplayOrientation SupportedOrientations {get;set;}
 }
}
namespace Microsoft.Xna.Framework.Content {
 public class ContentManager {
  public string RootDirectory {get;set;}
  readonly Dictionary<string,object> assets=new Dictionary<string,object>();
  public T Load<T>(string name){
   string path=Path.Combine(RootDirectory,name);
   if(Path.HasExtension(path))path=Path.ChangeExtension(path,null); if(!assets.ContainsKey(path)){
    if(typeof(T)==typeof(Texture2D))assets[path]=Texture2D.Read(path);
    else if(typeof(T)==typeof(Media.Song))assets[path]=new Media.Song{Path=path+".mp3"};
    else assets[path]=new Audio.SoundEffect(path+".xnb");
   }
   return (T)assets[path];
  }
 }
}
namespace Microsoft.Xna.Framework.Media {
 public class Song {
  public string Path;
  public static bool operator ==(Song a,Song b)=>ReferenceEquals(a,b);
  public static bool operator !=(Song a,Song b)=>!ReferenceEquals(a,b);
  public override bool Equals(object obj)=>ReferenceEquals(this,obj);
  public override int GetHashCode()=>base.GetHashCode();
 }
 public static class MediaPlayer {
  [DllImport("winmm.dll",CharSet=CharSet.Unicode)] static extern int mciSendString(string cmd,StringBuilder result,int length,IntPtr window);
  static void Cmd(string text){if(!Desktop.Test)mciSendString(text,null,0,IntPtr.Zero);}
  static float volume=1;
  static bool muted;
  public static bool IsRepeating {get;set;}
  public static bool IsMuted {get=>muted;set{muted=value;Apply();}}
  public static float Volume {get=>volume;set{volume=value;Apply();}}
  static void Apply()=>Cmd("setaudio trilha volume to "+(muted?0:(int)(1000*volume)));
  public static void Play(Song song){
   Stop();
   Cmd("open \""+Path.GetFullPath(song.Path)+"\" type mpegvideo alias trilha");
   Apply();Cmd("play trilha"+(IsRepeating?" repeat":""));
  }
  public static void Stop()=>Cmd("close trilha");
 }
}
namespace Microsoft.Xna.Framework.Audio {
 public class SoundEffect {
  readonly string path;
  System.Media.SoundPlayer player;
  public SoundEffect(string file){path=file;}
  public SoundEffectInstance CreateInstance()=>new SoundEffectInstance();
  public bool Play(float volume,float pitch,float pan){
   if(Desktop.Test||volume<=0||!File.Exists(path))return false;
   if(player==null){
    using(var input=new BinaryReader(File.OpenRead(path))){
     input.BaseStream.Position=11;input.ReadString();input.BaseStream.Position+=6;
     var format=input.ReadBytes(input.ReadInt32());
     var data=input.ReadBytes(input.ReadInt32());
     var stream=new MemoryStream();
     var writer=new BinaryWriter(stream);
     writer.Write(0x46464952);writer.Write(20+format.Length+data.Length);writer.Write(0x45564157);
     writer.Write(0x20746d66);writer.Write(format.Length);writer.Write(format);
     writer.Write(0x61746164);writer.Write(data.Length);writer.Write(data);stream.Position=0;
     player=new System.Media.SoundPlayer(stream);
    }
   }
   player.Play();return true;
  }
 }
 public class SoundEffectInstance {public float Volume{get;set;} public float Pan{get;set;} public float Pitch{get;set;}}
}




