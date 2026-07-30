// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.ExtendBehaviorReference
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("拓展 BehaviorReference")]
[TaskIcon("BehaviorTreeReferenceIcon.png")]
public class ExtendBehaviorReference : BehaviorReference
{
  [HideInInspector]
  public Dictionary<string, SharedVariable> overrideValDict;

  public override ExternalBehavior[] GetExternalBehaviors()
  {
    this.RewriteVariables();
    return base.GetExternalBehaviors();
  }

  protected virtual void RewriteVariables()
  {
    this.overrideValDict = new Dictionary<string, SharedVariable>();
  }
}
