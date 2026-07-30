// Decompiled with JetBrains decompiler
// Type: LayerConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
[Serializable]
public class LayerConfig
{
  public string name;
  public int layerIndex;
  public int blendingMode;
  public float defaultWeight;
  public string defaultState;
  public List<AnimationStateConfig> states = new List<AnimationStateConfig>();
  public List<AnimationTransitionConfig> transitions = new List<AnimationTransitionConfig>();
  public Dictionary<string, object> layerParameters = new Dictionary<string, object>();
}
