// Decompiled with JetBrains decompiler
// Type: GetTrackMoveSpeedComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class GetTrackMoveSpeedComponent : EntityComponentBase
{
  public SharedPFloat Speed;
  private InteractiveObjectRegister _interactiveObjectRegister;

  public override void OnAwake(int uid) => this.Speed?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    GetTrackMoveSpeedComponent moveSpeedComponent = ReferencePool.Acquire<GetTrackMoveSpeedComponent>();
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
    InteractiveUnit interactiveUnit = this.m_Entity?.linkInteractiveUnit ?? (InteractiveUnit) null;
    if (interactiveUnit == null)
      return true;
    GameObject gameObject = interactiveUnit.beObject.gameObject;
    if ((Object) gameObject == (Object) null)
      return true;
    if ((Object) this._interactiveObjectRegister == (Object) null)
      this._interactiveObjectRegister = gameObject.GetComponent<InteractiveObjectRegister>();
    if ((Object) this._interactiveObjectRegister == (Object) null)
      return true;
    TrackMoveComponent trackMoveComponent1 = (TrackMoveComponent) null;
    foreach (InteractionComponentBase component in this._interactiveObjectRegister.Data.Components)
    {
      if (component is TrackMoveComponent trackMoveComponent2)
        trackMoveComponent1 = trackMoveComponent2;
    }
    if (trackMoveComponent1 == null)
      return true;
    this.Speed?.SetValue(interactiveUnit.GetAttrValue(AttributeType.MoveSpd, AttributeStateType.Const, false));
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    this._interactiveObjectRegister = (InteractiveObjectRegister) null;
    return base.OnExit();
  }
}
