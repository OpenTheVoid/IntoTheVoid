// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityInput.IsKeyUp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityInput;

[TaskCategory("Unity/Input")]
[TaskDescription("Returns success when the specified key is released.")]
public class IsKeyUp : Conditional
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The key to test")]
  public KeyCode key;

  public override TaskStatus OnUpdate()
  {
    return !Input.GetKeyUp(this.key) ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnReset() => this.key = KeyCode.None;
}
