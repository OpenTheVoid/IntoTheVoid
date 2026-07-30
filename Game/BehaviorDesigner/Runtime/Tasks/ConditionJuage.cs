// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.ConditionJuage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskCategory("Data")]
[TaskDescription("条件判定")]
public class ConditionJuage : Action
{
  [Header("判定条件")]
  public ConditionJuage.JuageConditions JuageCondition = ConditionJuage.JuageConditions.IsBeUnitDead;
  [Header("取反")]
  public SharedBool m_BoolInvert;
  [Header("返回bool值")]
  public SharedBool m_Bool;
  [Header("输入单位一")]
  public SharedGameObject m_Target1;

  public override TaskStatus OnUpdate()
  {
    if (this.JuageCondition == ConditionJuage.JuageConditions.IsBeUnitDead)
    {
      if (this.m_Target1.Value == null)
        return TaskStatus.Failure;
      SharedGameObject target1 = this.m_Target1;
      //bool flag = ((target1 != null ? (int) target1.Value.TryGetBeUnit()?.IsDead : (int) new bool?()) ?? 1) != 0;
      bool flag = (target1?.Value.TryGetBeUnit()?.IsDead ?? true);
      this.m_Bool?.SetValue((object) (bool) (this.m_BoolInvert.Value ? (!flag ? true : false) : (flag ? true : false)));
    }
    return TaskStatus.Success;
  }

  public override void OnReset() => base.OnReset();

  public enum JuageConditions
  {
    [Header("目标是否死亡")] IsBeUnitDead = 1,
  }
}
