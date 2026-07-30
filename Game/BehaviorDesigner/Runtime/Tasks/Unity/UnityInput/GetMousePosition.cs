// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityInput.GetMousePosition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityInput;

[TaskCategory("Unity/Input")]
[TaskDescription("Stores the mouse position.")]
public class GetMousePosition : Action
{
  [RequiredField]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The stored result")]
  public SharedVector3 storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = Input.mousePosition;
    return TaskStatus.Success;
  }

  public override void OnReset() => this.storeResult = (SharedVector3) Vector3.zero;
}
