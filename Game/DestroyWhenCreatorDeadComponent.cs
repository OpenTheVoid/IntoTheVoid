// Decompiled with JetBrains decompiler
// Type: DestroyWhenCreatorDeadComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using TPS.RunTime;

#nullable disable
public class DestroyWhenCreatorDeadComponent : EntityComponentBase
{
  public DestroyWhenCreatorDeadComponent.CreatorType m_CreatorType;
  public SharedPBool destoryDirectCreator;
  private bool originalRegister;
  private bool directRegister;

  public override void EditorInit()
  {
    this.m_CreatorType = DestroyWhenCreatorDeadComponent.CreatorType.OriginalCreator;
    this.destoryDirectCreator = SharedPBool.Acquire(false);
  }

  public override void OnAwake(int uid) => this.destoryDirectCreator?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    DestroyWhenCreatorDeadComponent creatorDeadComponent = ReferencePool.Acquire<DestroyWhenCreatorDeadComponent>();
    creatorDeadComponent.m_CreatorType = this.m_CreatorType;
    creatorDeadComponent.destoryDirectCreator = this.destoryDirectCreator?.Copy();
    return (IComponent) creatorDeadComponent;
  }

  public override void Clear()
  {
    SharedPBool destoryDirectCreator = this.destoryDirectCreator;
    if (destoryDirectCreator == null)
      return;
    ((IReference) destoryDirectCreator).Release();
  }

  public override bool OnEnter()
  {
    this.originalRegister = false;
    this.directRegister = false;
    if (this.m_CreatorType.HasFlag((Enum) DestroyWhenCreatorDeadComponent.CreatorType.OriginalCreator))
      this.OriginalCreatorRegister();
    if (this.m_CreatorType.HasFlag((Enum) DestroyWhenCreatorDeadComponent.CreatorType.DirectCreator))
      this.DirectCreatorRegister();
    return true;
  }

  public override bool OnExit()
  {
    if (this.originalRegister)
      this.OriginalCreatorUnRegister();
    if (this.directRegister)
      this.DirectCreatorUnRegister();
    return true;
  }

  private void OriginalCreatorRegister()
  {
    BeUnit originalCreator = this.m_Entity.OriginalCreator;
    if (originalCreator == null || originalCreator.IsDead || originalCreator.isDestroyed)
    {
      this.m_Entity.SetDestroyed();
    }
    else
    {
      this.originalRegister = true;
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) originalCreator, "OnDeath", new Action(this.m_Entity.SetDestroyed));
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) originalCreator, "OnBeUnitDestroy", new Action(this.m_Entity.SetDestroyed));
    }
  }

  private void OriginalCreatorUnRegister()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Entity.OriginalCreator, "OnDeath", new Action(this.m_Entity.SetDestroyed));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Entity.OriginalCreator, "OnBeUnitDestroy", new Action(this.m_Entity.SetDestroyed));
  }

  private void DirectCreatorRegister()
  {
    if (this.m_Entity == null)
      return;
    if (this.m_Entity.EntityMetaInfo == null)
    {
      LogManager.UnitLogError((BaseUnit) this.m_Entity, "@策划 [创建者死亡则销毁]组件配置错误 没有直接创造者");
    }
    else
    {
      BaseUnit creator = this.m_Entity.EntityMetaInfo.Creator;
      if (creator == null || creator.isDestroyed)
      {
        this.m_Entity.SetDestroyed();
      }
      else
      {
        this.directRegister = true;
        Opsive.Shared.Events.EventHandler.RegisterEvent((object) creator, "OnEntityDestroy", new Action(this.m_Entity.SetDestroyed));
      }
    }
  }

  private void DirectCreatorUnRegister()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Entity.EntityMetaInfo.Creator, "OnEntityDestroy", new Action(this.m_Entity.SetDestroyed));
  }

  [Flags]
  public enum CreatorType
  {
    None = 0,
    OriginalCreator = 1,
    DirectCreator = 2,
  }
}
