// Decompiled with JetBrains decompiler
// Type: TPS.UI.StepEventConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Serialization;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.UI;

public class StepEventConfig
{
  public string clipName;
  public float triggerTime;
  public Transform ctrlTarget;
  [OdinSerialize]
  public List<Transform> ctrlTargetList;
}
