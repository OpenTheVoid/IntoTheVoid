// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator.GetStringToHash
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator;

[TaskCategory("Unity/Animator")]
[TaskDescription("Converts the state name to its corresponding hash code. Returns Success.")]
public class GetStringToHash : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The name of the state to convert to a hash code")]
  public SharedString stateName;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The hash value")]
  [RequiredField]
  public SharedInt storeValue;

  public override TaskStatus OnUpdate()
  {
    this.storeValue.Value = Animator.StringToHash(this.stateName.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.stateName = (SharedString) "";
    this.storeValue = (SharedInt) 0;
  }
}
