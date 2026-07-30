// Decompiled with JetBrains decompiler
// Type: TPSFramework.EffectTriggerPlayableData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace TPSFramework;

[Serializable]
public struct EffectTriggerPlayableData
{
  public string clipPath;
  public bool fixedDuration;
  [Min(0.0f)]
  public float exitTime;
  [Min(0.0f)]
  public float transitionDuration;
  public string triggerName;
}
