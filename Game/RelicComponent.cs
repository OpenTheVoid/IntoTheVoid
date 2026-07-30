// Decompiled with JetBrains decompiler
// Type: RelicComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using TPS.RunTime;
using TPS.RunTime.Battle;

#nullable disable
public class RelicComponent : EntityComponentBase
{
  public SharedPInt id;

  public override void OnAwake(int uid) => this.id?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    RelicComponent relicComponent = ReferencePool.Acquire<RelicComponent>();
    relicComponent.id = this.id?.Copy();
    return (IComponent) relicComponent;
  }

  public override void Clear()
  {
    SharedPInt id = this.id;
    if (id == null)
      return;
    ((IReference) id).Release();
  }

  public override bool OnEnter()
  {
    this.RelicComponentOnEnter(this);
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<RelicComponent>("RelicComponent_OnExit", this);
    return base.OnExit();
  }

  private void RelicComponentOnEnter(RelicComponent com)
  {
    Singleton<BuffManager>.GetInstance().AddBuff((IBuffTarget) Singleton<GameGlobalManager>.GetInstance().Character.beUnit, com.id.Value, lastUnit: (BaseUnit) com.m_Entity, etype: ContextType.ENTITY);
  }
}
