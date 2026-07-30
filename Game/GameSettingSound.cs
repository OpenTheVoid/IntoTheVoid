// Decompiled with JetBrains decompiler
// Type: GameSettingSound
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime.GameEvent;
using TPSLuaFramework.GameSettingAttribute;
using UnityEngine;

#nullable disable
[Serializable]
public class GameSettingSound
{
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("主音量")]
  [Range(0.0f, 100f)]
  public int MainVolume;
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("音乐音量")]
  [Range(0.0f, 100f)]
  public int BGMVolume;
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("音效音量")]
  [Range(0.0f, 100f)]
  public int SoundEffectVolume;
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("对话音量")]
  [Range(0.0f, 100f)]
  public int DialogueVolume;
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("过场音量")]
  [Range(0.0f, 100f)]
  public int CutsceneVolume;
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("界面音量")]
  [Range(0.0f, 100f)]
  public int UIVolume;
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("环境音量")]
  [Range(0.0f, 100f)]
  public int AmbVolume;
  [Range(0.0f, 100f)]
  public int MicVolume;
  public JoystickLanguageType JoystickLanguage;
}
