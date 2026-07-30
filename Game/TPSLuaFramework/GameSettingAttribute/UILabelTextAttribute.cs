// Decompiled with JetBrains decompiler
// Type: TPSLuaFramework.GameSettingAttribute.UILabelTextAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLua;

#nullable disable
namespace TPSLuaFramework.GameSettingAttribute;

[LuaCallCSharp(GenFlag.No)]
public class UILabelTextAttribute : Attribute
{
  public string text;

  public UILabelTextAttribute(string text) => this.text = text;

  public UILabelTextAttribute(string text, string mobileText)
  {
    if (Application.isMobilePlatform)
      this.text = mobileText;
    else
      this.text = text;
  }
}
