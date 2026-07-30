// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.Math.RandomBool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskCategory("Unity/Math")]
[TaskDescription("Sets a random bool value")]
public class RandomBool : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The variable to store the result")]
  public SharedBool storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = (double) Random.value < 0.5;
    return TaskStatus.Success;
  }
}
