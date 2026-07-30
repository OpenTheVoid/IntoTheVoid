// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.BehaviorReference
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Behavior Reference allows you to run another behavior tree within the current behavior tree.")]
[HelpURL("https://www.opsive.com/support/documentation/behavior-designer/external-behavior-trees/")]
[TaskIcon("BehaviorTreeReferenceIcon.png")]
public abstract class BehaviorReference : Action
{
  [Tooltip("External behavior array that this task should reference")]
  public ExternalBehavior[] externalBehaviors;
  [Tooltip("Any variables that should be set for the specific tree")]
  public SharedNamedVariable[] variables;
  [HideInInspector]
  public bool collapsed;

  public virtual ExternalBehavior[] GetExternalBehaviors() => this.externalBehaviors;

  public override void OnReset() => this.externalBehaviors = (ExternalBehavior[]) null;
}
