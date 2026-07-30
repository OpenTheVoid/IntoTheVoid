// Decompiled with JetBrains decompiler
// Type: InteractUIActiveComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using TPS.RunTime;

#nullable disable
public class InteractUIActiveComponent : EntityComponentBase
{
  public SharedPBool Active;

  public override void OnAwake(int uid) => this.Active?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    InteractUIActiveComponent uiActiveComponent = ReferencePool.Acquire<InteractUIActiveComponent>();
    uiActiveComponent.Active = this.Active?.Copy();
    return (IComponent) uiActiveComponent;
  }

  public override void Clear()
  {
    SharedPBool active = this.Active;
    if (active == null)
      return;
    ((IReference) active).Release();
  }

  public override bool OnEnter()
  {
    SharedPBool active = this.Active;
    bool flag = active == null || active.GetValue();
    if (this.m_Entity.linkInteractiveUnit != null)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_Entity.linkInteractiveUnit, "GameEventInteractUI", flag);
    return true;
  }

  public override bool OnExit() => true;
}
