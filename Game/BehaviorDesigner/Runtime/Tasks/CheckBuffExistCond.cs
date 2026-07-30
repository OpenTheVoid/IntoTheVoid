// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.CheckBuffExistCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("检测目标是否存在buff")]
[TaskCategory("RORCustom/Buff")]
public class CheckBuffExistCond : Conditional
{
  [Tooltip("检测对象类型")]
  public AIUnitType targetType;
  [Tooltip("检测的BuffID")]
  public int buffID;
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
    Dictionary<int, BuffUnit> buffs = Singleton<BuffManager>.instance.GetBuffs((IBuffTarget) this.targetBeUnit);
    return buffs == null || !buffs.ContainsKey(this.buffID) ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.targetBeUnit = (BeUnit) null;
  }
}
