// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.SetAICurveAct
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("设置AICondigData中evaCurveKeyList元素")]
[TaskCategory("RORCustom/SetAICurveAct")]
public class SetAICurveAct : Action
{
  [Header("List索引")]
  public int index;
  [Tooltip("索引对应的值")]
  public SharedInt num;
  private BeAIUnit m_enemy;

  public override void OnStart()
  {
    this.m_enemy = this.gameObject.GetComponent<BeAIObject>()?.beUnit;
  }

  public override TaskStatus OnUpdate()
  {
    if (this.m_enemy == null || this.m_enemy.Invalid())
      return TaskStatus.Failure;
    List<int> intList = this.m_enemy.aiData?.aiConfig?.evaCurveKeyList ?? new List<int>(5);
    if (intList.Count <= this.index)
    {
      for (int count = intList.Count; count <= this.index; ++count)
        intList.Add(0);
    }
    intList[this.index] = this.num.Value;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_enemy = (BeAIUnit) null;
  }
}
