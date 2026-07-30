// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.Collider.GetEnabled
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.Collider;

[TaskCategory("Unity/Collider")]
[TaskDescription("Stores the enabled state of the collider. Returns Success.")]
public class GetEnabled : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Collider to use")]
  public SharedCollider specifiedCollider;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The enabled/disabled state")]
  [RequiredField]
  public SharedBool storeValue;

  public override TaskStatus OnUpdate()
  {
    if (this.specifiedCollider == null)
    {
      Debug.LogWarning((object) "SpecifiedObject is null");
      return TaskStatus.Failure;
    }
    this.storeValue.Value = this.specifiedCollider.Value.enabled;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.specifiedCollider.Value = (UnityEngine.Collider) null;
    this.storeValue = (SharedBool) false;
  }
}
