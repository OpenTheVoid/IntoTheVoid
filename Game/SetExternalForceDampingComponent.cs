// Decompiled with JetBrains decompiler
// Type: SetExternalForceDampingComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class SetExternalForceDampingComponent : BuffComponentBase
{
  public SharedPFloat m_ExternalForceDamping;
  public SharedPFloat m_ExternalForceAirDamping;
  private float oldExternalForceDamping;
  private float oldExternalForceAirDamping;

  public override void OnAwake(int uid)
  {
    this.m_ExternalForceDamping?.SafeSetReferenceID(uid);
    this.m_ExternalForceAirDamping?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    SetExternalForceDampingComponent dampingComponent = ReferencePool.Acquire<SetExternalForceDampingComponent>();
    dampingComponent.m_ExternalForceDamping = this.m_ExternalForceDamping?.Copy();
    dampingComponent.m_ExternalForceAirDamping = this.m_ExternalForceAirDamping?.Copy();
    return (IComponent) dampingComponent;
  }

  public override void Clear()
  {
    SharedPFloat externalForceDamping = this.m_ExternalForceDamping;
    if (externalForceDamping != null)
      ((IReference) externalForceDamping).Release();
    SharedPFloat externalForceAirDamping = this.m_ExternalForceAirDamping;
    if (externalForceAirDamping == null)
      return;
    ((IReference) externalForceAirDamping).Release();
  }

  public override bool OnEnter()
  {
    if (!(this.m_BuffTarget is CharacterUnit mBuffTarget))
      return false;
    this.oldExternalForceDamping = mBuffTarget.beObject.CharacterLocomotion.ExternalForceDamping;
    this.oldExternalForceAirDamping = mBuffTarget.beObject.CharacterLocomotion.ExternalForceAirDamping;
    if (this.m_ExternalForceDamping != null)
      mBuffTarget.beObject.CharacterLocomotion.ExternalForceDamping = this.m_ExternalForceDamping.Value;
    if (this.m_ExternalForceAirDamping != null)
      mBuffTarget.beObject.CharacterLocomotion.ExternalForceAirDamping = this.m_ExternalForceAirDamping.Value;
    return true;
  }

  public override bool OnExit()
  {
    if (!(this.m_BuffTarget is CharacterUnit mBuffTarget))
      return false;
    mBuffTarget.beObject.CharacterLocomotion.ExternalForceDamping = this.oldExternalForceDamping;
    mBuffTarget.beObject.CharacterLocomotion.ExternalForceAirDamping = this.oldExternalForceAirDamping;
    return true;
  }
}
