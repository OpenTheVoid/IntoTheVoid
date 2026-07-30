// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.WaitAttack
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskCategory("Procedure")]
[TaskDescription("怪物技能冷却组件")]
[TaskIcon("{SkinColor}WaitIcon.png")]
public class WaitAttack : Wait
{
  private BeUnit m_BeUnit;

  public override void OnStart()
  {
    this.m_BeUnit = this.gameObject.GetComponent<BeObject>()?.beUnit;
    this.SetWaitTime();
    this.StartTime = Time.time;
    this.WaitDuration = (float) this.waitTime.Value;
    this.WaitDuration /= 1000f;
  }

  private void SetWaitTime()
  {
    switch (this.type)
    {
      case Wait.WaitTimeEnum.Fixed:
        break;
      case Wait.WaitTimeEnum.Random:
        this.waitTime = (SharedInt) UnityEngine.Random.Range(this.randomWaitMin.Value, this.randomWaitMax.Value);
        break;
      case Wait.WaitTimeEnum.Attr:
        this.waitTime = (SharedInt) (int) this.m_BeUnit.GetAttrValue(AttributeType.EnmAttackSpd, AttributeStateType.Final, false);
        break;
      case Wait.WaitTimeEnum.IndexedSkill:
        this.waitTime = (SharedInt) (int) this.m_BeUnit.GetSkillCoolDown(this.index.Value);
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_BeUnit = (BeUnit) null;
  }
}
