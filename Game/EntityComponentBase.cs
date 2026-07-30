// Decompiled with JetBrains decompiler
// Type: EntityComponentBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
public abstract class EntityComponentBase : IEntityComponent, IComponent, IReference
{
  [SerializeField]
  public EntityComponentBase.ExecutionSide ExecSide { get; set; }

  public int UID { get; set; }

  public int OwnerExcelID { get; set; }

  public ComponentType Type { get; set; }

  public EntityUnit m_Entity => Singleton<EntityManager>.GetInstance().GetUnit(this.UID);

  public EntityObject m_EntityObj => this.m_Entity?.beObject;

  public GameObject m_EntityGO
  {
    get
    {
      return !(bool) (Object) this.m_Entity?.beObject ? (GameObject) null : this.m_Entity.beObject.gameObject;
    }
  }

  protected bool Invalid
  {
    get
    {
      return this.m_Entity == null || (Object) this.m_Entity.beObject == (Object) null || (Object) this.m_Entity.beObject.gameObject == (Object) null;
    }
  }

  protected float DeltaTime
  {
    get
    {
      EntityUnit mEntity = this.m_Entity;
      return (mEntity != null ? mEntity.LocalTimeScale : 1f) * GameGlobalManager.GlobalDeltaTime;
    }
  }

  public virtual void EditorInit()
  {
  }

  public virtual IComponent Copy() => (IComponent) null;

  public virtual void OnAwake(int uid)
  {
  }

  public virtual bool IsStateless => false;

  public virtual void OnEnter(BaseUnit context)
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

  protected BaseUnit TryGetOriginalSkillOrBuff()
  {
    SkillUnitBase skillUnit;
    if (Singleton<ContextManager>.instance.TryGetSkillData(this.m_Entity, out skillUnit))
      return (BaseUnit) skillUnit;
    BuffUnit buff;
    return Singleton<ContextManager>.instance.TryGetRootBuff((BaseUnit) this.m_Entity, out buff) ? (BaseUnit) buff : (BaseUnit) null;
  }

  public enum ExecutionSide
  {
    Both,
    ServerOnly,
    ClientOnly,
  }
}
