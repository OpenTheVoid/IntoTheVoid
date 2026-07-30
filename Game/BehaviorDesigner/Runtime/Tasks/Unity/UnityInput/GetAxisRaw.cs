// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityInput.GetAxisRaw
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityInput;

[TaskCategory("Unity/Input")]
[TaskDescription("Stores the raw value of the specified axis and stores it in a float.")]
public class GetAxisRaw : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The name of the axis")]
  public SharedString axisName;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Axis values are in the range -1 to 1. Use the multiplier to set a larger range")]
  public SharedFloat multiplier;
  [RequiredField]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The stored result")]
  public SharedFloat storeResult;

  public override TaskStatus OnUpdate()
  {
    float axis = Input.GetAxis(this.axisName.Value);
    if (!this.multiplier.IsNone)
      axis *= this.multiplier.Value;
    this.storeResult.Value = axis;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.axisName = (SharedString) "";
    this.multiplier = (SharedFloat) 1f;
    this.storeResult = (SharedFloat) 0.0f;
  }
}
