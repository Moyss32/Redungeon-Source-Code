using System;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;
class OfflinePatch {
 static ModuleDefinition module;
 static MethodDefinition State(string name,string method="Draw")=>module.GetType("Knighter.States."+name+"State").Methods.Single(f=>f.Name==method);
 static Instruction At(MethodDefinition f,int offset)=>f.Body.Instructions.Single(i=>i.Offset==offset);
 static void Skip(string name,int start,int end){
  var method=State(name);
  var instruction=At(method,start);
  instruction.OpCode=OpCodes.Br;
  instruction.Operand=At(method,end);
 }
 static void Main(){
  module=ModuleDefinition.ReadModule("KeyboardPC/KnighterAndroid.dll");
  var menu=module.GetType("Knighter.TouchMenu`1");
  foreach(var method in menu.Methods.Where(f=>f.Name=="HandleInput"||f.Name=="Draw")){
   var field=(FieldReference)method.Body.Instructions.First(i=>i.Operand is FieldReference a&&a.Name=="buttons").Operand;
   var il=method.Body.GetILProcessor();
   var first=method.Body.Instructions.First();
   il.InsertBefore(first,il.Create(OpCodes.Ldarg_0));
   il.InsertBefore(first,il.Create(OpCodes.Ldfld,field));
   il.InsertBefore(first,il.Create(OpCodes.Call,module.ImportReference(typeof(LocalMenus).GetMethod("Filter"))));
  }
  Skip("Options",0x6d4,0x879);
  Skip("Menu",0x772,0xbbf);
  Skip("SubMenu",0x115,0x191);
  Skip("Shop",0x197a,0x1a54);
  At(State("Facts",".ctor"),0x104).OpCode=OpCodes.Ldc_I4_2;
  var content=State("Facts","DrawContent");
  foreach(var offset in new[]{0x695,0x696}){
   var draw=At(content,offset);
   draw.OpCode=OpCodes.Nop;
   draw.Operand=null;
  }
  var input=State("Facts","HandleInput");
  var hit=At(input,0xbd);
  hit.OpCode=OpCodes.Br;
  hit.Operand=At(input,0x398);
  var settings=State("Options",".ctor");
  var layout=settings.Body.GetILProcessor();
  var label=settings.Body.Instructions.Single(i=>i.OpCode==OpCodes.Ldc_I4_7 && i.Previous?.Operand is FieldReference a && a.Name=="touchMenu" && i.Next.OpCode==OpCodes.Ldloc_2);
  var center=layout.Create(OpCodes.Ldc_R4,40f);
  layout.InsertAfter(label.Next,center);
  layout.InsertAfter(center,layout.Create(OpCodes.Add));
  label.Next.Next.Next.Next.Next.Operand=48f;
  At(State("SubMenu",".ctor"),0x16e).Operand=39f;
  At(State("Continue","SetupButtons"),0x1d1).Operand=18f;
  var events=module.GetType("Knighter.Core").Methods.Single(f=>f.Name=="ProcessCoreEvent");
  var popup=StateCtor("Popup","System.String");
  var shop=At(events,0x32d);
  shop.Operand=popup;
  var processor=events.Body.GetILProcessor();
  processor.InsertBefore(shop,processor.Create(OpCodes.Ldstr,"Moedas insuficientes"));
  module.Write("OfflinePC/KnighterAndroid.dll");
 }
 static MethodDefinition StateCtor(string name,string parameter)=>module.GetType("Knighter.States."+name+"State").Methods.Single(f=>f.Name==".ctor"&&f.Parameters.Count==1&&f.Parameters[0].ParameterType.FullName==parameter);
}

