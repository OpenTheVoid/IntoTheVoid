// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.Math.J_SkillPriority
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Linq;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskCategory("Unity/Math")]
[TaskDescription("GetArraysPriorty")]
public class J_SkillPriority : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("变化值")]
  public SharedInt intFixed;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The variable to store the result")]
  public SharedInt storeResult;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("技能优先级数组")]
  public SharedIntList skillPriorityArr;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("技能权重数组")]
  public SharedIntList skillWeightArr;
  private int nowIndex;
  private int maxIndex_p;
  private int maxIndex_w;
  private int executionCount;
  private int minPriority;
  private int maxPriority;

  public override void OnAwake()
  {
    this.maxIndex_p = this.skillPriorityArr.Value.Count - 1;
    this.maxIndex_w = this.skillWeightArr.Value.Count - 1;
    this.minPriority = this.skillPriorityArr.Value.Min();
    this.maxPriority = this.skillPriorityArr.Value.Max();
    if (this.maxIndex_p == this.maxIndex_w)
      return;
    Debug.LogError((object) "@策划[BH_SkillPriority]=>输入的技能权重数组,优先级数组长度不等.");
  }

  public override TaskStatus OnUpdate()
  {
    if (this.executionCount == 0)
      this.nowIndex = this.minPriority + this.intFixed.Value;
    else
      this.nowIndex += this.intFixed.Value;
    if (this.nowIndex > this.maxPriority)
      this.nowIndex = this.minPriority;
    else if (this.nowIndex < this.minPriority)
      this.nowIndex = this.maxPriority;
    this.storeResult.Value = this.nowIndex;
    return TaskStatus.Success;
  }

  public override void OnEnd() => ++this.executionCount;

  public override void OnReset()
  {
    this.executionCount = 0;
    this.nowIndex = 0;
    this.minPriority = 0;
    this.maxPriority = 0;
    this.maxIndex_p = 0;
    this.maxIndex_w = 0;
  }
}
