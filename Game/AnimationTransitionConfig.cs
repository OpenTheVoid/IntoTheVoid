// Decompiled with JetBrains decompiler
// Type: AnimationTransitionConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
[Serializable]
public class AnimationTransitionConfig
{
  public string fromStateName;
  public string toStateName;
  public float transitionDuration = 0.25f;
  public float exitTime = 0.75f;
  public float offset;
  public bool hasFixedDuration = true;
  public bool hasExitTime = true;
  public List<AnimationConditionConfig> conditions = new List<AnimationConditionConfig>();
}
