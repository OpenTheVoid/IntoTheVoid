// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ConditionBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime.Skill;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public abstract class ConditionBase : IConditionComponent, IReference
{
  public virtual bool IsStateless => false;

  public virtual BaseUnit beUnit { get; set; }

  public EntityObject entity
  {
    get => !(this.beUnit is EntityUnit beUnit) ? (EntityObject) null : beUnit.beObject;
  }

  public virtual void OnAwake(int uid, BaseUnit beUnit)
  {
    this.beUnit = beUnit;
    this.OnAwake(uid);
  }

  public virtual void OnAwake(int uid)
  {
  }

  public abstract bool OnCondition();

  public virtual bool OnCondition(BaseUnit unit)
  {
    this.UpdateBeUnit(unit);
    return this.OnCondition();
  }

  protected void UpdateBeUnit(BaseUnit unit) => this.beUnit = unit;

  public abstract IConditionComponent Copy();

  public virtual void Clear()
  {
  }

  public virtual void EditorInit()
  {
  }

  protected BeUnit GetOwnerFromUnit() => ConditionBase.GetOwnerFromUnit(this.beUnit);

  protected static BeUnit GetOwnerFromUnit(BaseUnit unit)
  {
    BeUnit ownerFromUnit = (BeUnit) null;
    switch (unit)
    {
      case null:
        return (BeUnit) null;
      case BuffUnit buffUnit:
        ownerFromUnit = buffUnit.Target?.GetBeUnit();
        break;
      case EntityUnit entityUnit:
        ownerFromUnit = entityUnit.OriginalCreator;
        break;
      case SkillUnitBase skillUnitBase:
        ownerFromUnit = skillUnitBase.OriginalCreator;
        break;
    }
    return ownerFromUnit;
  }
}
