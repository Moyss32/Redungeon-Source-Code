extern alias mg;
using System;
using System.Collections.Generic;
using X=mg::Microsoft.Xna.Framework;
namespace Microsoft.Xna.Framework.Input {
 public enum ButtonState{Released,Pressed}
 public struct GamePadButtons {public ButtonState Back=>GamePad.Back?ButtonState.Pressed:ButtonState.Released;}
 public struct GamePadState {public GamePadButtons Buttons=>new GamePadButtons();}
 public static class GamePad {public static bool Back;public static GamePadState GetState(X.PlayerIndex p)=>new GamePadState();}
}
namespace Microsoft.Xna.Framework.Input.Touch {
 public enum TouchLocationState {Invalid,Moved,Pressed,Released}
 public struct TouchLocation {
  public int Id=>1;
  public TouchLocationState State{get;set;}
  public X.Vector2 Position{get;set;}
 }
 public struct TouchCollection {
  public TouchLocation Point;
  public int Count=>Point.State==0?0:1;
  public TouchLocation this[int index]=>Point;
  public Enumerator GetEnumerator()=>new Enumerator{Current=Point};
  public struct Enumerator:IDisposable {
   bool used;
   public TouchLocation Current{get;set;}
   public bool MoveNext(){if(used||Current.State==0)return false;used=true;return true;}
   public void Dispose(){}
  }
 }
 public static class TouchPanel {
  public static int DisplayWidth{get;set;}
  public static int DisplayHeight{get;set;}
  static Queue<TouchLocation> queue=new Queue<TouchLocation>();
  static TouchLocation current; static TouchLocation? motion;
  public static void Send(int x,int y,int state){var point=new TouchLocation{State=(TouchLocationState)state,Position=new X.Vector2(x*DisplayWidth/354f,y*DisplayHeight/600f)};
   if(state==1){motion=point;return;}
   if(motion.HasValue){queue.Enqueue(motion.Value);motion=null;}
   queue.Enqueue(point);}
  public static void Advance(){
   if(queue.Count>0)current=queue.Dequeue();
   else if(motion.HasValue){current=motion.Value;motion=null;} else if(current.State==TouchLocationState.Released)current=default;
   else if(current.State==TouchLocationState.Pressed)current.State=TouchLocationState.Moved;
  }
  public static TouchCollection GetState()=>new TouchCollection{Point=current};
 }
}


