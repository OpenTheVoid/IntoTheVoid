// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.HpIndicator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("HP指示器(任务只返回成功)")]
[TaskCategory("RORCustom/Indicator")]
public class HpIndicator : Conditional
{
  [Tooltip("血量百分比判断临界值")]
  public SharedFloat m_HpLowCriteria;
  [Tooltip("返回血量低判断值")]
  public bool m_bLowHp;
  [Tooltip("反转输出")]
  public bool Revert;
  [Tooltip("返回血量百分比")]
  public SharedFloat m_HpPercent;
  private BeUnit m_BeUnit;

  public override void OnStart()
  {
    this.m_BeUnit = this.Owner.GetComponent<BeObject>().beUnit;
    if ((double) this.m_HpLowCriteria.Value <= 100.0 && (double) this.m_HpLowCriteria.Value >= 0.0)
      return;
    Debug.LogError((object) $"@策划[HPIndicator]=>HP Criteria value Should be between 0 to 100 UnitID={this.m_BeUnit.ExcelID} percent={this.m_HpLowCriteria}");
  }

  public override TaskStatus OnUpdate()
  {
    this.m_HpPercent.Value = this.m_BeUnit.GetAttrValue(AttributeType.CurHp, AttributeStateType.Final, false) / this.m_BeUnit.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false);
    return (double) this.m_HpPercent.Value < (double) this.m_HpLowCriteria.Value ? (!this.Revert ? TaskStatus.Success : TaskStatus.Failure) : (!this.Revert ? TaskStatus.Failure : TaskStatus.Success);
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_HpPercent.Value = 0.0f;
    this.m_bLowHp = false;
    this.m_BeUnit = (BeUnit) null;
  }
}
