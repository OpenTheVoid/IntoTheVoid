// Decompiled with JetBrains decompiler
// Type: MyInk.MyTextDisplay
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace MyInk;

public class MyTextDisplay : TextDisplay
{
  private static readonly string reNameStr = "[n]";
  private static readonly string enter = "[enter]";

  public override void Play(string text, Action onComplete)
  {
    if (text.Contains(MyTextDisplay.reNameStr))
    {
      string userName = GameEntry.Lua.GetUserName();
      text = text.Replace(MyTextDisplay.reNameStr, userName);
    }
    if (text.Contains(MyTextDisplay.enter))
      text = text.Replace(MyTextDisplay.enter, "\n");
    base.Play(text, onComplete);
  }
}
