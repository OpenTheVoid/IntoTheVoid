// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject.CompareLayerMask
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject;

[TaskCategory("Unity/GameObject")]
[TaskDescription("Returns Success if the layermasks match, otherwise Failure.")]
public class CompareLayerMask : Conditional
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The layermask to compare against")]
  public LayerMask layermask;

  public override TaskStatus OnUpdate()
  {
    return (1 << this.GetDefaultGameObject(this.targetGameObject.Value).layer & this.layermask.value) == 0 ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnReset() => this.targetGameObject = (SharedGameObject) null;
}
