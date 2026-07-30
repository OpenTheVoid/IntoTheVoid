// Decompiled with JetBrains decompiler
// Type: CommonChangeAimAssistPropertyComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonChangeAimAssistPropertyComponent : CommonComponentBase
{
  public SharedPFloat RotateSpd;
  public SharedPFloat MinDistance;
  public SharedPFloat BreakForce;
  public SharedPFloat FollowTime;
  public SharedPBool Reset;

  public override void OnAwake(int uid)
  {
    this.RotateSpd?.SafeSetReferenceID(uid);
    this.MinDistance?.SafeSetReferenceID(uid);
    this.BreakForce?.SafeSetReferenceID(uid);
    this.FollowTime?.SafeSetReferenceID(uid);
    this.Reset?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonChangeAimAssistPropertyComponent propertyComponent = ReferencePool.Acquire<CommonChangeAimAssistPropertyComponent>();
    propertyComponent.RotateSpd = this.RotateSpd?.Copy();
    propertyComponent.MinDistance = this.MinDistance?.Copy();
    propertyComponent.BreakForce = this.BreakForce?.Copy();
    propertyComponent.FollowTime = this.FollowTime?.Copy();
    propertyComponent.Reset = this.Reset?.Copy();
    return (IComponent) propertyComponent;
  }

  public override void Clear()
  {
    SharedPFloat rotateSpd = this.RotateSpd;
    if (rotateSpd != null)
      ((IReference) rotateSpd).Release();
    SharedPFloat minDistance = this.MinDistance;
    if (minDistance != null)
      ((IReference) minDistance).Release();
    SharedPFloat breakForce = this.BreakForce;
    if (breakForce != null)
      ((IReference) breakForce).Release();
    SharedPFloat followTime = this.FollowTime;
    if (followTime != null)
      ((IReference) followTime).Release();
    SharedPBool reset = this.Reset;
    if (reset == null)
      return;
    ((IReference) reset).Release();
  }

  public override bool OnEnter()
  {
    if (this.RotateSpd != null)
      Singleton<CameraManager>.instance.AimAssist.RotateSpd = this.RotateSpd.GetValue();
    if (this.MinDistance != null)
      Singleton<CameraManager>.instance.AimAssist.MinDistance = this.MinDistance.GetValue();
    if (this.BreakForce != null)
      Singleton<CameraManager>.instance.AimAssist.BreakForce = this.BreakForce.GetValue();
    if (this.FollowTime != null)
      Singleton<CameraManager>.instance.AimAssist.FollowTime = this.FollowTime.GetValue();
    SharedPBool reset = this.Reset;
    if ((reset != null ? (reset.GetValue() ? 1 : 0) : 0) != 0)
      Singleton<CameraManager>.instance.AimAssist.InitData((CharacterUnit) Singleton<CharacterManager>.instance.Character);
    return true;
  }

  public override bool OnExit() => true;
}
