// Decompiled with JetBrains decompiler
// Type: SetTrackMoveSpeedComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using TPS.RunTime;

#nullable disable
public class SetTrackMoveSpeedComponent : EntityComponentBase
{
  public SharedPFloat Speed;

  public override void OnAwake(int uid) => this.Speed?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    SetTrackMoveSpeedComponent moveSpeedComponent = ReferencePool.Acquire<SetTrackMoveSpeedComponent>();
    moveSpeedComponent.Speed = this.Speed?.Copy();
    return (IComponent) moveSpeedComponent;
  }

  public override void Clear()
  {
    SharedPFloat speed = this.Speed;
    if (speed == null)
      return;
    ((IReference) speed).Release();
  }

  public override bool OnEnter()
  {
    if (this.Speed != null)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<float>((object) this.m_Entity, "GameEventTrackMoveSpeedChange", this.Speed.GetValue());
    return base.OnEnter();
  }

  public override bool OnExit() => base.OnExit();
}
