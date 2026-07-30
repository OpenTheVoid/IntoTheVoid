// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.EOptimizingMethod
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

public enum EOptimizingMethod
{
  [Tooltip("Using just Unity's Culling Groups API, detection sphere and static distance ranges from initial position")] Static,
  [Tooltip("No Unity's Culing Groups API involved, just Optimizers Manager different interval clocks")] Dynamic,
  [Tooltip("Detecting if object stays in one place, then using refreshing Culling Groups API with Optimizers Manager clocks to effectively detect object visibility and detect distances like Dynamic method")] Effective,
  [Tooltip("Defining optimization levels with trigger colliders setup")] TriggerBased,
}
