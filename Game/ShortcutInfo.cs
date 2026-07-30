// Decompiled with JetBrains decompiler
// Type: ShortcutInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
[Serializable]
public class ShortcutInfo
{
  public SkillConfig.CustomKeyboardType? ConfigurableType { get; set; }

  public KeyCode? FixedKeyCode { get; set; }

  public KeyCode? SecondaryKeyCode { get; set; }

  public KeyCode? ModifierKey { get; set; }

  public Action Event { get; set; }

  public IShortcutContext Context { get; set; }

  public int? SystemLockID { get; set; }

  public int Priority { get; set; }

  public bool IsKeyUp { get; set; }

  public int OwnerId { get; set; }
}
