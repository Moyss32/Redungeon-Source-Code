extern alias mg;
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using X=mg::Microsoft.Xna.Framework;
using V=mg::Microsoft.Xna.Framework.Vector2;
using R=mg::Microsoft.Xna.Framework.Rectangle;
using C=mg::Microsoft.Xna.Framework.Color;
namespace Microsoft.Xna.Framework.Graphics {
 public struct Viewport {public int Width=>354;public int Height=>600;}
 public class GraphicsDevice {
  public Viewport Viewport=>new Viewport();
  public Texture2D Screen=new Texture2D(354,600);
  public Texture2D Target;
  public GraphicsDevice(){Target=Screen;}
  public void SetRenderTarget(RenderTarget2D t){Target=t??Screen;}
  public void Clear(C c){
   int color=c.A<<24|c.R<<16|c.G<<8|c.B;
   var p=Target.Pixels;
   for(int i=0;i<p.Length;i++)p[i]=color;
  }
  public SamplerStateCollection SamplerStates{get;}=new SamplerStateCollection();
 }
 public class Texture:IDisposable {public void Dispose(){}}
 public class Texture2D:Texture {
  public int Width{get;}
  public int Height{get;}
  public int[] Pixels;
  public Texture2D(int w,int h){Width=w;Height=h;Pixels=new int[w*h];}
  public static Texture2D Read(string path){
   if(!File.Exists(path+".xnb"))using(var s=File.OpenRead(path+".png"))return FromStream(null,s);
   using(var b=new BinaryReader(File.OpenRead(path+".xnb"))){
    b.BaseStream.Position=11;b.ReadString();b.BaseStream.Position+=6;
    if(b.ReadInt32()!=0)throw new InvalidDataException(path);
    var texture=new Texture2D(b.ReadInt32(),b.ReadInt32());
    b.ReadInt32();b.ReadInt32();
    for(int i=0;i<texture.Pixels.Length;i++){
     int p=b.ReadInt32();texture.Pixels[i]=(p&unchecked((int)0xff00ff00))|((p&255)<<16)|((p>>16)&255);
    }
    return texture;
   }
  }
  public static Texture2D FromStream(GraphicsDevice g,Stream stream){
   using(var image=new Bitmap(stream)){
    var result=new Texture2D(image.Width,image.Height);
    var data=image.LockBits(new Rectangle(0,0,image.Width,image.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);
    Marshal.Copy(data.Scan0,result.Pixels,0,result.Pixels.Length);image.UnlockBits(data);return result;
   }
  }
  public void Copy(Bitmap bitmap){
   var data=bitmap.LockBits(new Rectangle(0,0,Width,Height),ImageLockMode.WriteOnly,PixelFormat.Format32bppPArgb);
   Marshal.Copy(Pixels,0,data.Scan0,Pixels.Length);bitmap.UnlockBits(data);
  }
  public void SaveAsPng(Stream s,int w,int h){using(var b=new Bitmap(Width,Height)){Copy(b);b.Save(s,ImageFormat.Png);}}
 }
 public class RenderTarget2D:Texture2D {
  public RenderTarget2D(GraphicsDevice g,int w,int h):base(w,h){}
  public RenderTarget2D(GraphicsDevice g,int w,int h,bool mip,SurfaceFormat sf,DepthFormat df,int samples,RenderTargetUsage u):base(w,h){}
 }
 public enum SurfaceFormat{Color}
 public enum DepthFormat{None}
 public enum RenderTargetUsage{Default}
 public enum SpriteEffects{None,FlipHorizontally,FlipVertically}
 public enum SpriteSortMode{Deferred}
 public enum Blend{One,Zero}
 public enum BlendFunction{Add}
 public class BlendState {
  public static readonly BlendState AlphaBlend=new BlendState();
  public BlendFunction ColorBlendFunction{get;set;}
  public Blend ColorSourceBlend{get;set;}
  public Blend ColorDestinationBlend{get;set;}
 }
 public class DepthStencilState{}
 public class RasterizerState{}
 public class SamplerState {public static readonly SamplerState LinearClamp=new SamplerState(),PointClamp=new SamplerState(),PointWrap=new SamplerState();}
 public class SamplerStateCollection {public SamplerState this[int n]{set{}}}
 public class Effect:IDisposable {
  public Effect(GraphicsDevice g,byte[] data){}
  public EffectTechniqueCollection Techniques{get;}=new EffectTechniqueCollection();
  public EffectTechnique CurrentTechnique{get;set;}
  public EffectParameterCollection Parameters{get;}=new EffectParameterCollection();
  public void Dispose(){}
 }
 public class EffectTechniqueCollection{public EffectTechnique this[int n]=>new EffectTechnique();}
 public class EffectTechnique{}
 public class EffectParameterCollection{public EffectParameter this[string key]=>new EffectParameter();}
 public class EffectParameter{
  public void SetValue(X.Matrix m){} public void SetValue(V v){} public void SetValue(X.Vector4 v){}
  public void SetValue(float v){} public void SetValue(Texture t){}
 }
 public class SpriteBatch:IDisposable{
  GraphicsDevice device;
  float zoom=1;
  public SpriteBatch(GraphicsDevice gd){device=gd;}
  public void Begin(SpriteSortMode mode,BlendState b,SamplerState s,DepthStencilState d,RasterizerState r,Effect e,X.Matrix? m){zoom=m?.M11??1;}
  public void End(){}
  public void Dispose(){}
  public void Draw(Texture2D t,V? p,R? dest,R? src,V? origin,float angle,V? scale,C? tint,SpriteEffects flip,float depth){
   var pos=p??V.Zero;var size=scale??V.One;
   if(dest.HasValue){
    var rect=dest.Value;pos=new V(rect.X,rect.Y);
    size=new V((float)rect.Width/(src?.Width??t.Width),(float)rect.Height/(src?.Height??t.Height));
   }
   Draw(t,pos,src,tint??C.White,angle,origin??V.Zero,size,flip,depth);
  }
  public void Draw(Texture2D t,V p,R? src,C tint,float angle,V origin,float scale,SpriteEffects flip,float depth)=>Draw(t,p,src,tint,angle,origin,new V(scale),flip,depth);
  public void Draw(Texture2D t,V p,R? src,C tint,float angle,V origin,V scale,SpriteEffects flip,float depth){
   var dst=device.Target;
   var rect=src??new R(0,0,t.Width,t.Height);
   float sx=scale.X*zoom,sy=scale.Y*zoom;
   if(sx==0||sy==0||tint.A==0)return;
   float co=(float)Math.Cos(angle),si=(float)Math.Sin(angle);
   float w=rect.Width*sx,h=rect.Height*sy;
   float cx=p.X*zoom+(w/2-origin.X*sx)*co-(h/2-origin.Y*sy)*si;
   float cy=p.Y*zoom+(w/2-origin.X*sx)*si+(h/2-origin.Y*sy)*co;
   float dx=(Math.Abs(w*co)+Math.Abs(h*si))/2,dy=(Math.Abs(w*si)+Math.Abs(h*co))/2;
   int start=Math.Max(0,(int)Math.Floor(cx-dx)),end=Math.Min(dst.Width,(int)Math.Ceiling(cx+dx));
   int top=Math.Max(0,(int)Math.Floor(cy-dy)),bottom=Math.Min(dst.Height,(int)Math.Ceiling(cy+dy));
   int tr=tint.R,tg=tint.G,tb=tint.B,ta=tint.A;
   for(int y=top;y<bottom;y++){
    float u=((start+.5f-cx)*co+(y+.5f-cy)*si)/sx+rect.Width*.5f;
    float v=(-(start+.5f-cx)*si+(y+.5f-cy)*co)/sy+rect.Height*.5f;
    for(int x=start;x<end;x++,u+=co/sx,v-=si/sy){
     if(u<0||v<0||u>=rect.Width||v>=rect.Height)continue;
     int tx=rect.X+(((int)flip&1)==0?(int)u:rect.Width-1-(int)u);
     int ty=rect.Y+(((int)flip&2)==0?(int)v:rect.Height-1-(int)v);
     if((uint)tx>=t.Width||(uint)ty>=t.Height)continue;
     int color=t.Pixels[ty*t.Width+tx],a=(color>>24)&255;
     if(a==0)continue;
     int i=y*dst.Width+x;
     if((a&ta&tr&tg&tb)==255){dst.Pixels[i]=color;continue;}
     int old=dst.Pixels[i],inv=255-a*ta/255;
     int red=(((color>>16)&255)*tr+((old>>16)&255)*inv)/255;
     int green=(((color>>8)&255)*tg+((old>>8)&255)*inv)/255;
     int blue=((color&255)*tb+(old&255)*inv)/255;
     dst.Pixels[i]=(255-inv+((old>>24)&255)*inv/255)<<24|Math.Min(255,red)<<16|Math.Min(255,green)<<8|Math.Min(255,blue);
    }
   }
  }
 }
}
