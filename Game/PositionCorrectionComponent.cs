// Decompiled with JetBrains decompiler
// Type: PositionCorrectionComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class PositionCorrectionComponent : EntityComponentBase
{
  public SharedPVector3 position;

  public override void OnAwake(int uid) => this.position?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    PositionCorrectionComponent correctionComponent = ReferencePool.Acquire<PositionCorrectionComponent>();
    correctionComponent.position = this.position?.Copy();
    return (IComponent) correctionComponent;
  }

  public override void Clear()
  {
    SharedPVector3 position = this.position;
    if (position == null)
      return;
    ((IReference) position).Release();
  }

  public override bool OnEnter()
  {
    Transform transform = this.m_EntityObj.transform;
    SharedPVector3 position = this.position;
    Vector3 vector3 = position != null ? position.Value : this.m_EntityObj.transform.localPosition;
    transform.localPosition = vector3;
    return base.OnEnter();
  }

  public override bool OnExit() => base.OnExit();
}
