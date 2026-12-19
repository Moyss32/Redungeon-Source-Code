using System;
using System.IO;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;
using System.Collections.Generic;
class Patch {
 static ModuleDefinition m;
 static MethodReference Reference(string name) => m.ImportReference(typeof(Desktop).GetMethod(name));
 static void Replace(MethodDefinition f, string service=null) {
  f.Body=new MethodBody(f);
  var il=f.Body.GetILProcessor();
  if(service!=null){
   foreach(var p in f.Parameters) il.Emit(OpCodes.Ldarg,p);
   il.Emit(OpCodes.Call,Reference(service));
  } else if(f.ReturnType.FullName=="System.String") il.Emit(OpCodes.Ldstr,f.Name=="GetVersionString"?"4.65 PC":"");
  else if(f.ReturnType.FullName!="System.Void"){
   f.Body.InitLocals=true;
   var v=new VariableDefinition(f.ReturnType);
   f.Body.Variables.Add(v);
   il.Emit(OpCodes.Ldloc,v);
  }
  il.Emit(OpCodes.Ret);
 }
 static void Main(){
  m=ModuleDefinition.ReadModule("redungeon-4-65-extraido/assemblies/KnighterAndroid.dll");
  var platform=m.ImportReference(typeof(Desktop)).Scope;
  var keep=new[]{"Vector2","Vector3","Vector4","Rectangle","Matrix","MathHelper","Color","DisplayOrientation","PlayerIndex"};
  foreach(var t in m.GetTypeReferences().Where(t=>t.Namespace.StartsWith("Microsoft.Xna.Framework")&&!keep.Contains(t.Name)))t.Scope=platform;
  var helper=m.GetType("KnighterAndroid.GooglePlayHelper");
  helper.BaseType=m.TypeSystem.Object;
  helper.Interfaces.Clear();
  foreach(var field in helper.Fields)field.FieldType=m.TypeSystem.Object;
  foreach(var f in helper.Methods.Where(f=>f.HasBody))Replace(f);
  var ctor=helper.Methods.First(f=>f.IsConstructor&&!f.IsStatic);
  ctor.Parameters.Clear();
  ctor.Attributes=MethodAttributes.Public|MethodAttributes.SpecialName|MethodAttributes.RTSpecialName;
  ctor.Body.Instructions.Clear();
  var init=ctor.Body.GetILProcessor();
  init.Emit(OpCodes.Ldarg_0);
  init.Emit(OpCodes.Call,m.ImportReference(typeof(object).GetConstructor(Type.EmptyTypes)));
  init.Emit(OpCodes.Ret);
  var game=m.GetType("Knighter.Game1");
  var gameCtor=game.Methods.First(f=>f.Name==".ctor");
  var gi=gameCtor.Body.GetILProcessor();
  var end=gameCtor.Body.Instructions.Last();
  gi.InsertBefore(end,gi.Create(OpCodes.Ldarg_0));
  gi.InsertBefore(end,gi.Create(OpCodes.Newobj,ctor));
  gi.InsertBefore(end,gi.Create(OpCodes.Stfld,game.Fields.First(f=>f.Name=="GooglePlayHelper")));
  var offline=new[]{"SystemCalls","Scores","Analytics","AdMobProxy","UnityAdsProxy","AdsManager","Store","CrossPromotion"};
  foreach(var t in m.GetTypes()){
   foreach(var f in t.Methods.Where(f=>f.HasBody)){
    if(t.Name=="Storage" && new[]{"Save","SetField","GetField","FieldExist"}.Contains(f.Name)){Replace(f,f.Name);continue;}
    if((t.Name=="Storage"||t.Name=="AdsManager")&& f.Name==".ctor"){
     var body=f.Body.Instructions;
     var super=body.First(i=>i.OpCode==OpCodes.Call&&i.Operand.ToString().Contains("::.ctor("));
     f.Body=new MethodBody(f);
     var il=f.Body.GetILProcessor();
     il.Emit(OpCodes.Ldarg_0);il.Emit(OpCodes.Call,(MethodReference)super.Operand);il.Emit(OpCodes.Ret);continue;
    }
    if((offline.Contains(t.Name)&&f.Name!=".ctor") || (t.Name=="Cloud"&&(f.Name.StartsWith("Platform")||f.Name=="Sync"||f.Name=="Update"))){Replace(f);continue;}
    if(t.Name=="MenuState" && f.Name=="OnBackButtonPressed"){Replace(f);continue;}
    if(t.Name=="MenuState" && f.Name=="OnButtonRelease"){
     var cursor=f.Body.Instructions.First(a=>a.OpCode==OpCodes.Call && a.Operand.ToString().Contains("Game::get_Activity()"));
     while(cursor.OpCode!=OpCodes.Ret){cursor.OpCode=OpCodes.Nop;cursor.Operand=null;cursor=cursor.Next;}
    }
    if(t.Name.StartsWith("PlayerControlScheme") && t.Name!="PlayerControlScheme" && f.Name=="HandleInput"){
     var il=f.Body.GetILProcessor();var first=f.Body.Instructions.First();
     il.InsertBefore(first,il.Create(OpCodes.Ldarg_0));
     il.InsertBefore(first,il.Create(OpCodes.Call,Reference("Keyboard")));
    }
    foreach(var i in f.Body.Instructions){
     string op=(i.Operand as MemberReference)?.ToString()??"";
     if(op.Contains("String::Split(System.Char,System.StringSplitOptions)")){i.OpCode=OpCodes.Call;i.Operand=Reference("Split");} if(op.Contains("Game::get_Activity()")||op.Contains("Context::get_Assets()")){i.OpCode=OpCodes.Nop;i.Operand=null;}
     if(op.Contains("AssetManager::Open(System.String)")){i.OpCode=OpCodes.Call;i.Operand=Reference("Open");}
     if(i.OpCode==OpCodes.Ldsfld && op.EndsWith("Settings::UseCustomShaders")){i.OpCode=OpCodes.Ldc_I4_0;i.Operand=null;}
    }
   }
  }
  m.Write("PC/KnighterAndroid.dll");
 }
}







