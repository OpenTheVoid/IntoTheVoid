// Decompiled with JetBrains decompiler
// Type: CommonComponentBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
public class CommonComponentBase : 
  IEntityComponent,
  IComponent,
  IReference,
  ISkillComponent,
  IBuffComponent
{
  [SerializeField]
  public CommonComponentBase.ExecutionSide ExecSide { get; set; }

  public int UID { get; set; }

  public int OwnerExcelID { get; set; }

  public ComponentType Type { get; set; }

  public virtual bool IsStateless => false;

  public virtual void OnEnter(BaseUnit context)
  {
  }

  public virtual void EditorInit()
  {
  }

  public virtual void OnAwake(int uid)
  {
  }

  public virtual bool OnEnter() => true;

  public virtual bool OnUpdate() => true;

  public virtual void OnRuntimeExit(int uid)
  {
  }

  public virtual bool OnExit() => true;

  public virtual IComponent Copy() => (IComponent) null;

  public virtual void Clear()
  {
  }

  public virtual void Release() => this.Clear();

  public static BeUnit GetCasterFromContext(BaseUnit context)
  {
    BeUnit casterFromContext = (BeUnit) null;
    switch (context)
    {
      case EntityUnit entityUnit:
        casterFromContext = entityUnit.OriginalCreator;
        break;
      case SkillUnitBase skillUnitBase:
        casterFromContext = skillUnitBase.OriginalCreator;
        break;
      case BuffUnit buffUnit:
        casterFromContext = buffUnit.OriginalCreator;
        break;
    }
    return casterFromContext;
  }

  public static ComponentType GetContextType(BaseUnit context)
  {
    switch (context)
    {
      case EntityUnit _:
        return ComponentType.Entity;
      case SkillUnitBase _:
        return ComponentType.SKill;
      case BuffUnit _:
        return ComponentType.Buff;
      default:
        return ComponentType.Entity;
    }
  }

  protected static BeUnit GetOwner(BeUnit caster, BaseUnit self, BeUnit target)
  {
    BeUnit owner = (BeUnit) null;
    switch (self)
    {
      case BuffUnit _:
        owner = target;
        break;
      case EntityUnit _:
      case SkillUnitBase _:
        owner = caster;
        break;
    }
    return owner;
  }

  public static BeUnit GetOwnerFromContext(BaseUnit context, ComponentType type)
  {
    BeUnit ownerFromContext = (BeUnit) null;
    switch (type)
    {
      case ComponentType.Entity:
        if (context is EntityUnit entityUnit)
        {
          ownerFromContext = (BeUnit) entityUnit;
          break;
        }
        break;
      case ComponentType.SKill:
        if (context is SkillUnitBase skillUnitBase)
        {
          ownerFromContext = skillUnitBase.OriginalCreator;
          break;
        }
        break;
      case ComponentType.Buff:
        if (context is BuffUnit buffUnit)
        {
          ownerFromContext = buffUnit.Target?.GetBeUnit();
          break;
        }
        break;
    }
    return ownerFromContext;
  }

  public BeUnit Owner
  {
    get
    {
      switch (this.Type)
      {
        case ComponentType.Entity:
          return (BeUnit) this.Self;
        case ComponentType.SKill:
          return this.Caster;
        case ComponentType.Buff:
          return this.Target;
        default:
          throw new ArgumentOutOfRangeException();
      }
    }
  }

  public BeUnit Caster
  {
    get
    {
      switch (this.Type)
      {
        case ComponentType.Entity:
          return Singleton<EntityManager>.GetInstance().GetUnit(this.UID)?.OriginalCreator;
        case ComponentType.SKill:
          return Singleton<SkillManager>.GetInstance().GetUnit(this.UID)?.OriginalCreator;
        case ComponentType.Buff:
          return Singleton<BuffManager>.GetInstance().GetUnit(this.UID)?.OriginalCreator;
        default:
          throw new ArgumentOutOfRangeException();
      }
    }
  }

  public BaseUnit Self
  {
    get
    {
      switch (this.Type)
      {
        case ComponentType.Entity:
          return (BaseUnit) Singleton<EntityManager>.GetInstance().GetUnit(this.UID);
        case ComponentType.SKill:
          return (BaseUnit) Singleton<SkillManager>.GetInstance().GetUnit(this.UID);
        case ComponentType.Buff:
          return (BaseUnit) Singleton<BuffManager>.GetInstance().GetUnit(this.UID);
        default:
          throw new ArgumentOutOfRangeException();
      }
    }
  }

  protected BeUnit Target
  {
    get
    {
      if (this.Type != ComponentType.Buff)
        return (BeUnit) null;
      return Singleton<BuffManager>.GetInstance().GetUnit(this.UID)?.Target?.GetBeUnit();
    }
  }

  public enum ExecutionSide
  {
    Both,
    ServerOnly,
    ClientOnly,
  }
}
