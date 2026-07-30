// Decompiled with JetBrains decompiler
// Type: ModifyPreviousAccelerationComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class ModifyPreviousAccelerationComponent : BuffComponentBase
{
  public SharedPFloat PreviousAccelerationInfluence;
  public SharedPFloat MotorDamping;

  public override void OnAwake(int uid)
  {
    this.PreviousAccelerationInfluence?.SafeSetReferenceID(uid);
    this.MotorDamping?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    ModifyPreviousAccelerationComponent accelerationComponent = ReferencePool.Acquire<ModifyPreviousAccelerationComponent>();
    accelerationComponent.PreviousAccelerationInfluence = this.PreviousAccelerationInfluence?.Copy();
    accelerationComponent.MotorDamping = this.MotorDamping?.Copy();
    return (IComponent) accelerationComponent;
  }

  public override void Clear()
  {
    SharedPFloat accelerationInfluence = this.PreviousAccelerationInfluence;
    if (accelerationInfluence != null)
      ((IReference) accelerationInfluence).Release();
    SharedPFloat motorDamping = this.MotorDamping;
    if (motorDamping == null)
      return;
    ((IReference) motorDamping).Release();
  }
}
