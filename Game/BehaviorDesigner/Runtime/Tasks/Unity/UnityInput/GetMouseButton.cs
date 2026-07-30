// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityInput.GetMouseButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityInput;

[TaskCategory("Unity/Input")]
[TaskDescription("Stores the state of the specified mouse button.")]
public class GetMouseButton : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The index of the button")]
  public SharedInt buttonIndex;
  [RequiredField]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The stored result")]
  public SharedBool storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = Input.GetMouseButton(this.buttonIndex.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.buttonIndex = (SharedInt) 0;
    this.storeResult = (SharedBool) false;
  }
}
