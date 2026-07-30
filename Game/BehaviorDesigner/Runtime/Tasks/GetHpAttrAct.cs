// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.GetHpAttrAct
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPSData;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("获取血量属性")]
[TaskCategory("RORCustom/HPAttr")]
public class GetHpAttrAct : Action
{
  [Tooltip("检测对象类型")]
  public AIUnitType targetType;
  [Tooltip("当前血量值")]
  public SharedFloat curentHP;
  [Tooltip("血量百分比")]
  public SharedFloat hpPercent;
  private BeUnit targetBeUnit;

  public override void OnStart()
  {
    switch (this.targetType)
    {
      case AIUnitType.Self:
        this.targetBeUnit = this.Owner.GetComponent<BeObject>()?.beUnit;
        break;
      case AIUnitType.Drone:
        this.targetBeUnit = (BeUnit) ((IEnumerable<AlliedUnit>) Singleton<AlliedManager>.instance.GetAllUnit()).First<AlliedUnit>();
        break;
      case AIUnitType.Chara:
        this.targetBeUnit = (BeUnit) Singleton<CharacterManager>.instance.Character;
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  public override TaskStatus OnUpdate()
  {
    BeUnit targetBeUnit = this.targetBeUnit;
    if ((targetBeUnit != null ? (targetBeUnit.Invalid() ? 1 : 0) : 1) != 0)
      return TaskStatus.Failure;
    float attrValue1 = this.targetBeUnit.GetAttrValue(AttributeType.CurHp, AttributeStateType.Final, false);
    float attrValue2 = this.targetBeUnit.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false);
    this.curentHP.Value = attrValue1;
    this.hpPercent = (SharedFloat) (attrValue1 / attrValue2);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.targetBeUnit = (BeUnit) null;
  }
}
