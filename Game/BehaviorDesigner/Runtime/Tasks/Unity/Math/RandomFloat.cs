// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.Math.RandomFloat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskCategory("Unity/Math")]
[TaskDescription("Sets a random float value")]
public class RandomFloat : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The minimum amount")]
  public SharedFloat min;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The maximum amount")]
  public SharedFloat max;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Is the maximum value inclusive?")]
  public bool inclusive;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The variable to store the result")]
  public SharedFloat storeResult;

  public override TaskStatus OnUpdate()
  {
    if (this.inclusive)
      this.storeResult.Value = Random.Range(this.min.Value, this.max.Value);
    else
      this.storeResult.Value = Random.Range(this.min.Value, this.max.Value - 1E-05f);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.min.Value = 0.0f;
    this.max.Value = 0.0f;
    this.inclusive = false;
    this.storeResult = (SharedFloat) 0.0f;
  }
}
