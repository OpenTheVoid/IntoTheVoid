// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.RandomProbability
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("The random probability task will return success when the random probability is below the succeed probability. It will otherwise return failure.")]
public class RandomProbability : Conditional
{
  [Tooltip("The chance that the task will return success")]
  public SharedFloat successProbability = (SharedFloat) 0.5f;
  [Tooltip("Seed the random number generator to make things easier to debug")]
  public SharedInt seed;
  [Tooltip("Do we want to use the seed?")]
  public SharedBool useSeed;

  public override void OnAwake()
  {
    if (!this.useSeed.Value)
      return;
    Random.InitState(this.seed.Value);
  }

  public override TaskStatus OnUpdate()
  {
    return (double) Random.value < (double) this.successProbability.Value ? TaskStatus.Success : TaskStatus.Failure;
  }

  public override void OnReset()
  {
    this.successProbability = (SharedFloat) 0.5f;
    this.seed = (SharedInt) 0;
    this.useSeed = (SharedBool) false;
  }
}
