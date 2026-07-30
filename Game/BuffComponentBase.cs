// Decompiled with JetBrains decompiler
// Type: BuffComponentBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Skill;

#nullable disable
public abstract class BuffComponentBase : IBuffComponent, IComponent, IReference
{
  public int UID { get; set; }

  public int OwnerExcelID { get; set; }

  public ComponentType Type { get; set; } = ComponentType.Buff;

  public BuffUnit m_Buff => Singleton<BuffManager>.GetInstance().GetUnit(this.UID);

  protected BeUnit m_BuffTarget => this.m_Buff.Target.GetBeUnit();

  protected BeObject m_BuffTargetObj => this.m_Buff.Target.GetBeObject();

  public virtual bool IsStateless => false;

  public virtual void OnEnter(BaseUnit context)
  {
  }

  public virtual IComponent Copy() => (IComponent) null;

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

  public virtual bool OnExit() => false;

  public virtual void Clear()
  {
  }

  protected BaseUnit TryGetOriginalSkillOrBuff()
  {
    SkillUnitBase skillUnit;
    if (Singleton<ContextManager>.instance.BuffTryGetSkillData(this.m_Buff, out skillUnit))
      return (BaseUnit) skillUnit;
    BuffUnit buff;
    return Singleton<ContextManager>.instance.TryGetRootBuff((BaseUnit) this.m_Buff, out buff) ? (BaseUnit) buff : (BaseUnit) null;
  }

  protected SkillUnitBase TryGetOriginalSkill()
  {
    SkillUnitBase skillUnit;
    return Singleton<ContextManager>.instance.BuffTryGetSkillData(this.m_Buff, out skillUnit) ? skillUnit : (SkillUnitBase) null;
  }
}
