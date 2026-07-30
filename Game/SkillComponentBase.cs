// Decompiled with JetBrains decompiler
// Type: SkillComponentBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Skill;

#nullable disable
public abstract class SkillComponentBase : ISkillComponent, IComponent, IReference
{
  public int UID { get; set; }

  public int OwnerExcelID { get; set; }

  public ComponentType Type { get; set; } = ComponentType.SKill;

  public SkillUnitBase m_SkillUnit => Singleton<SkillManager>.GetInstance().GetUnit(this.UID);

  public BeUnit m_Caster => this.m_SkillUnit.OriginalCreator;

  public BeObject m_CasterObj => this.m_SkillUnit.OriginalCreator.beObject;

  public float DeltaTime
  {
    get
    {
      SkillUnitBase mSkillUnit = this.m_SkillUnit;
      return (mSkillUnit != null ? mSkillUnit.LocalTimeScale : 1f) * GameGlobalManager.GlobalDeltaTime;
    }
  }

  public virtual bool IsStateless => false;

  public virtual void OnEnter(BaseUnit context)
  {
  }

  public virtual IComponent Copy() => (IComponent) null;

  public object CompInfo { get; set; }

  public virtual void EditorInit()
  {
  }

  public virtual void OnAwake(int uid)
  {
  }

  public virtual bool OnEnter() => true;

  public virtual void OnRuntimeExit(int uid)
  {
  }

  public virtual bool OnExit() => true;

  public virtual void Clear()
  {
  }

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
}
