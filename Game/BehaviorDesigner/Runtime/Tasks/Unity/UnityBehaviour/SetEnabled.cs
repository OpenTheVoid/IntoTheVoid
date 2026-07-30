// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityBehaviour.SetEnabled
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityBehaviour;

[TaskCategory("Unity/Behaviour")]
[TaskDescription("Enables/Disables the object. Returns Success.")]
public class SetEnabled : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Behavior to use")]
  public SharedBehaviour specifiedObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The enabled/disabled state")]
  public SharedBool enabled;

  public override TaskStatus OnUpdate()
  {
    if (this.specifiedObject == null)
    {
      Debug.LogWarning((object) "SpecifiedObject is null");
      return TaskStatus.Failure;
    }
    this.specifiedObject.Value.enabled = this.enabled.Value;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.specifiedObject.Value = (Behaviour) null;
    this.enabled = (SharedBool) false;
  }
}
