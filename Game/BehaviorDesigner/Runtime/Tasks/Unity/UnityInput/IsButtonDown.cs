// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityInput.IsButtonDown
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityInput;

[TaskCategory("Unity/Input")]
[TaskDescription("Returns success when the specified button is pressed.")]
public class IsButtonDown : Conditional
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The name of the button")]
  public SharedString buttonName;

  public override TaskStatus OnUpdate()
  {
    return !Input.GetButtonDown(this.buttonName.Value) ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnReset() => this.buttonName = (SharedString) "Fire1";
}
