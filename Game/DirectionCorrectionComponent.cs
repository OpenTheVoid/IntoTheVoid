// Decompiled with JetBrains decompiler
// Type: DirectionCorrectionComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class DirectionCorrectionComponent : EntityComponentBase
{
  public SharedPVector3 direction;

  public override void OnAwake(int uid) => this.direction?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    DirectionCorrectionComponent correctionComponent = ReferencePool.Acquire<DirectionCorrectionComponent>();
    correctionComponent.direction = this.direction?.Copy();
    return (IComponent) correctionComponent;
  }

  public override void Clear()
  {
    SharedPVector3 direction = this.direction;
    if (direction == null)
      return;
    ((IReference) direction).Release();
  }

  public override bool OnEnter()
  {
    Transform transform = this.m_EntityObj.transform;
    SharedPVector3 direction = this.direction;
    Vector3 vector3 = direction != null ? direction.Value : this.m_EntityObj.transform.forward;
    transform.forward = vector3;
    return base.OnEnter();
  }

  public override bool OnExit() => base.OnExit();
}
