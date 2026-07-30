// Decompiled with JetBrains decompiler
// Type: RotationCorrectionComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class RotationCorrectionComponent : EntityComponentBase
{
  public SharedPVector3 rotation;
  public CoordinateSpaceType coordType = CoordinateSpaceType.World;

  public override void OnAwake(int uid) => this.rotation?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    RotationCorrectionComponent correctionComponent = ReferencePool.Acquire<RotationCorrectionComponent>();
    correctionComponent.rotation = this.rotation?.Copy();
    correctionComponent.coordType = this.coordType;
    return (IComponent) correctionComponent;
  }

  public override void Clear()
  {
    SharedPVector3 rotation = this.rotation;
    if (rotation == null)
      return;
    ((IReference) rotation).Release();
  }

  public override bool OnEnter()
  {
    if ((Object) this.m_EntityObj == (Object) null)
      return false;
    switch (this.coordType)
    {
      case CoordinateSpaceType.Local:
        Transform transform1 = this.m_EntityObj.transform;
        SharedPVector3 rotation1 = this.rotation;
        Quaternion quaternion1 = Quaternion.Euler(rotation1 != null ? rotation1.Value : this.m_EntityObj.transform.localEulerAngles);
        transform1.localRotation = quaternion1;
        break;
      case CoordinateSpaceType.World:
        Transform transform2 = this.m_EntityObj.transform;
        SharedPVector3 rotation2 = this.rotation;
        Quaternion quaternion2 = Quaternion.Euler(rotation2 != null ? rotation2.Value : this.m_EntityObj.transform.eulerAngles);
        transform2.rotation = quaternion2;
        break;
    }
    return base.OnEnter();
  }

  public override bool OnExit() => base.OnExit();
}
