// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.PickSkill
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("根据优先级、权重随机切换技能")]
[TaskCategory("BehaviorData")]
public class PickSkill : Action
{
  [Tooltip("指定技能优先级")]
  public SharedInt priority;
  [Tooltip("输出随机结果-技能序号")]
  public SharedInt returnIndex;
  [Tooltip("技能优先级数组")]
  public SharedIntList skillPriorityList;
  [Tooltip("技能权重数组")]
  public SharedIntList skillWeightList;

  public override void OnStart()
  {
    if (!this.skillPriorityList.Value.Exists((Predicate<int>) (val => val == this.priority.Value)))
      this.priority.Value = this.skillPriorityList.Value.Min();
    if (this.skillPriorityList.Value.Count == this.skillWeightList.Value.Count)
      return;
    Debug.LogError((object) "@策划[BH_PickSkill]=>输入的技能权重数组,优先级数组长度不等.");
  }

  public override TaskStatus OnUpdate()
  {
    List<int> intList = new List<int>();
    int num1 = 0;
    for (int index = 0; index < this.skillPriorityList.Value.Count; ++index)
    {
      if (this.skillPriorityList.Value[index] == this.priority.Value)
      {
        num1 += this.skillWeightList.Value[index];
        intList.Add(index);
      }
    }
    if (intList.Count == 0)
      return TaskStatus.Failure;
    float num2 = (float) num1 * UnityEngine.Random.value;
    int num3 = 0;
    for (int index1 = 0; index1 < intList.Count; ++index1)
    {
      int index2 = intList[index1];
      num3 += this.skillWeightList.Value[index2];
      if ((double) num3 >= (double) num2)
      {
        this.returnIndex.Value = index2;
        break;
      }
    }
    return TaskStatus.Success;
  }

  public override void OnReset() => base.OnReset();
}
