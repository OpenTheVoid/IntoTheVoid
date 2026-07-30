// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityInput.IsMouseDown
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityInput;

[TaskCategory("Unity/Input")]
[TaskDescription("Returns success when the specified mouse button is pressed.")]
public class IsMouseDown : Conditional
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The button index")]
  public SharedInt buttonIndex;

  public override TaskStatus OnUpdate()
  {
    return !Input.GetMouseButtonDown(this.buttonIndex.Value) ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnReset() => this.buttonIndex = (SharedInt) 0;
}
