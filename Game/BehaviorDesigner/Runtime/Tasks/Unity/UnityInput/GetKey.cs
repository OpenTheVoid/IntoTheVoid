// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityInput.GetKey
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityInput;

[TaskCategory("Unity/Input")]
[TaskDescription("Stores the pressed state of the specified key.")]
public class GetKey : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The key to test.")]
  public KeyCode key;
  [RequiredField]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The stored result")]
  public SharedBool storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = Input.GetKey(this.key);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.key = KeyCode.None;
    this.storeResult = (SharedBool) false;
  }
}
