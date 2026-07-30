// Decompiled with JetBrains decompiler
// Type: TPSLuaFramework.GameSettingAttribute.UITipsBtnAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLua;

#nullable disable
namespace TPSLuaFramework.GameSettingAttribute;

[LuaCallCSharp(GenFlag.No)]
public class UITipsBtnAttribute : Attribute
{
  public string text;
  public int langid;

  public UITipsBtnAttribute(int langid) => this.langid = langid;

  public UITipsBtnAttribute(string text) => this.text = text;

  public string GetText() => this.langid != 0 ? LanguageManager.GetText(this.langid) : this.text;
}
