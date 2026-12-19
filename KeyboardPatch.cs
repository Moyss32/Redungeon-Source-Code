using System;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;
class KeyboardPatch {
 static void Main(){
  using(var module=ModuleDefinition.ReadModule("PC/KnighterAndroid.dll")){
   var play=module.GetType("Knighter.States.PlayState");
   var start=play.Methods.Single(m=>m.Name=="StartPlaying").Body.Instructions;
   var check=start.First(i=>i.OpCode==OpCodes.Brfalse_S);
   var normal=(Instruction)check.Operand;
   if(!start.TakeWhile(i=>i!=normal).Any(i=>i.Operand is FieldReference f && f.Name=="ControlsSelectorPending"))throw new Exception();
   while(start.First()!=normal)start.RemoveAt(0);
   var controls=play.Methods.Single(m=>m.Name=="InitControls").Body.Instructions;
   var create=controls.Single(i=>i.OpCode==OpCodes.Newobj && ((MethodReference)i.Operand).DeclaringType.Name=="PlayerControlSchemeSwipe");
   var target=(Instruction)create.Next.Next.Operand;
   while(controls.First()!=create.Previous.Previous)controls.RemoveAt(0);
   while(create.Next.Next!=target)controls.Remove(create.Next.Next);
   var options=module.GetType("Knighter.States.OptionsState");
   var layout=options.Methods.Single(m=>m.Name==".ctor").Body.GetILProcessor();
   foreach(var index in layout.Body.Instructions.Where(i=>(i.OpCode==OpCodes.Ldc_I4_0||i.OpCode==OpCodes.Ldc_I4_1) && i.Previous?.Operand is FieldReference field && field.Name=="touchMenu" && i.Next.OpCode==OpCodes.Ldloc_2).ToArray()){
    var x=index.Next;
    var shift=layout.Create(OpCodes.Ldc_R4,20f);
    layout.InsertAfter(x,shift);
    layout.InsertAfter(shift,layout.Create(OpCodes.Add));
   }
   var transition=options.Methods.Single(m=>m.Name=="UpdateTransition");
   var get=transition.Body.Instructions.Single(i=>i.Previous?.OpCode==OpCodes.Ldc_I4_2 && i.Operand is MethodReference r && r.Name=="get_Item");
   var hidden=new FieldReference("Hidden",module.TypeSystem.Boolean,((FieldReference)get.Next.Operand).DeclaringType);
   var il=transition.Body.GetILProcessor();
   var dup=il.Create(OpCodes.Dup);
   var yes=il.Create(OpCodes.Ldc_I4_1);
   il.InsertAfter(get,dup);
   il.InsertAfter(dup,yes);
   il.InsertAfter(yes,il.Create(OpCodes.Stfld,hidden));
   var button=options.Methods.Single(m=>m.Name=="OnButtonRelease").Body.Instructions;
   var selector=button.Single(i=>i.OpCode==OpCodes.Newobj && ((MethodReference)i.Operand).DeclaringType.Name=="ControlsSelectorState");
   var cursor=selector.Previous.Previous;
   while(cursor.OpCode!=OpCodes.Ret){cursor.OpCode=OpCodes.Nop;cursor.Operand=null;cursor=cursor.Next;}
   module.Write("work/KnighterAndroid.dll");
  }
 }
}

