// Decompiled with JetBrains decompiler
// Type: GameSettingGamePlay
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime.GameEvent;
using TPSLuaFramework.GameSettingAttribute;
using UnityEngine;

#nullable disable
[Serializable]
public class GameSettingGamePlay
{
  [UISettingPage("ToggleGraphics")]
  [UIBoxGroup("显示设置")]
  [UIShowIf(UIShowIfAttribute.Platform.Mobile)]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("UI边界偏移值")]
  [Range(0.0f, 200f)]
  public int UIRootOffset;
  [UISettingPage("ToggleGamePlay")]
  [UIBoxGroup("基础设置")]
  [UIStyle(UIStyleEnum.Switch)]
  [UILabelText("跳过入场运镜")]
  public bool IsShowTimeline;
  [UISettingPage("ToggleGamePlay")]
  [UIBoxGroup("基础设置")]
  [UIStyle(UIStyleEnum.Choice)]
  [UILabelText("伤害数字大小")]
  public DamageSizeType DamageTextSize;
  [UISettingPage("ToggleGamePlay")]
  [UIBoxGroup("基础设置")]
  [UIStyle(UIStyleEnum.Choice)]
  [UILabelText("伤害数字合并")]
  public DamageTextMergeType DamageTextMerge;
  [UISettingPage("ToggleGamePlay")]
  [UIStyle(UIStyleEnum.Switch)]
  [UIBoxGroup("隐藏设置")]
  [UILabelText("显示怪物血量")]
  public bool IsShowEnemyHp;
  [UISettingPage("ToggleGamePlay")]
  [UIBoxGroup("隐藏设置")]
  [UIStyle(UIStyleEnum.Switch)]
  [UILabelText("隐藏自己特效")]
  public bool HideSelfEffect;
  [UISettingPage("ToggleGamePlay")]
  [UIBoxGroup("隐藏设置")]
  [UIStyle(UIStyleEnum.Switch)]
  [UILabelText("隐藏队友特效")]
  public bool HideOtherPlayerEffect;
  [UISettingPage("ToggleGamePlay")]
  [UIBoxGroup("隐藏设置")]
  [UIStyle(UIStyleEnum.Switch)]
  [UILabelText("隐藏受击特效")]
  public bool HideBeHitEffect;
  [UISettingPage("ToggleGamePlay")]
  [UIBoxGroup("隐藏设置")]
  [UIStyle(UIStyleEnum.Switch)]
  [UILabelText("隐藏A级以下物品小地图图标")]
  public bool HideMapIconUnderA;
  [UISettingPage("ToggleGamePlay")]
  [UIBoxGroup("隐藏设置")]
  [UIStyle(UIStyleEnum.Switch)]
  [UILabelText("隐藏己方视角自己称号显示")]
  public bool HideSelfTitle;
}
