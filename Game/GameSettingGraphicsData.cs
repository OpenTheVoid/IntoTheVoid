// Decompiled with JetBrains decompiler
// Type: GameSettingGraphicsData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSLuaFramework.GameSettingAttribute;
using UnityEngine;

#nullable disable
[Serializable]
public class GameSettingGraphicsData
{
  [Range(1f, 6f)]
  public int GraphicsIndexDefault;
  public GameSettingGraphics[] GameSettingGraphicsDefault;
  [UIBoxGroup("整体画面设置")]
  [UILabelText("整体画面")]
  [UIStyle(UIStyleEnum.Custom)]
  [Range(1f, 6f)]
  public int GraphicsIndexUser;
  public GameSettingGraphics GameSettingGraphicsCustom;
}
