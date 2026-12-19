using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

public static class LocalMenus {
 static readonly Dictionary<string,string[]> Removed=new Dictionary<string,string[]> {
  {"MenuState",new[]{"GPlay","Scores","NoAds","MoreNitrome","Share"}},
  {"SubMenuState",new[]{"Scores","NoAds"}},
  {"OptionsState",new[]{"Cloud","RestoreIap","Feedback","PrivacyPolicy","Controls"}},
  {"ShopState",new[]{"Share","GetCoins","XPromo"}},
  {"ContinueState",new[]{"WatchAd"}},
  {"PauseState",new[]{"Share"}},
  {"NewCharState",new[]{"Share"}},
  {"UpgradeState",new[]{"Share"}},
  {"FactsState",new[]{"Share"}},
  {"ScreenshotState",new[]{"Share"}}
 };
 sealed class Rule {
  public FieldInfo Hidden;
  public object[] Keys;
 }
 static readonly Dictionary<Type,Rule> Rules=new Dictionary<Type,Rule>();
 public static void Filter(IDictionary buttons){
  Type type=buttons.GetType();
  if(!Rules.TryGetValue(type,out var rule)){
   Type[] types=type.GetGenericArguments();
   if(Removed.TryGetValue(types[0].DeclaringType?.Name??"",out var names)){
    rule=new Rule{
     Hidden=types[1].GetField("Hidden",BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance),
     Keys=Array.ConvertAll(names,name=>Enum.Parse(types[0],name))
    };
   }
   Rules.Add(type,rule);
  }
  if(rule==null)return;
  foreach(var key in rule.Keys){
   var button=buttons[key];
   if(button!=null)rule.Hidden.SetValue(button,true);
  }
 }
}
