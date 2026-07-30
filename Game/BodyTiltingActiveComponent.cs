// Decompiled with JetBrains decompiler
// Type: BodyTiltingActiveComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class BodyTiltingActiveComponent : SkillComponentBase
{
  public SharedPBool Active;
  public SharedPFloat Speed;
  public SharedPFloat TiltSensitivity;
  public SharedPBool Reset;
  public SharedPBool FromSkill;

  public override void OnAwake(int uid)
  {
    this.Active?.SafeSetReferenceID(uid);
    this.Speed?.SafeSetReferenceID(uid);
    this.TiltSensitivity?.SafeSetReferenceID(uid);
    this.Reset?.SafeSetReferenceID(uid);
    this.FromSkill?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BodyTiltingActiveComponent tiltingActiveComponent = ReferencePool.Acquire<BodyTiltingActiveComponent>();
    tiltingActiveComponent.Active = this.Active?.Copy();
    tiltingActiveComponent.Speed = this.Speed?.Copy();
    tiltingActiveComponent.TiltSensitivity = this.TiltSensitivity?.Copy();
    tiltingActiveComponent.Reset = this.Reset?.Copy();
    tiltingActiveComponent.FromSkill = this.FromSkill?.Copy();
    return (IComponent) tiltingActiveComponent;
  }

  public override void Clear()
  {
    SharedPBool active = this.Active;
    if (active != null)
      ((IReference) active).Release();
    SharedPFloat speed = this.Speed;
    if (speed != null)
      ((IReference) speed).Release();
    SharedPFloat tiltSensitivity = this.TiltSensitivity;
    if (tiltSensitivity != null)
      ((IReference) tiltSensitivity).Release();
    SharedPBool reset = this.Reset;
    if (reset != null)
      ((IReference) reset).Release();
    SharedPBool fromSkill = this.FromSkill;
    if (fromSkill == null)
      return;
    ((IReference) fromSkill).Release();
  }

  public override bool OnEnter()
  {
    if (this.m_Caster is CharacterUnit mCaster)
    {
      CharacterObject beObject = mCaster.beObject;
      SharedPBool active = this.Active;
      int num1 = active != null ? (active.Value ? 1 : 0) : 0;
      SharedPBool fromSkill = this.FromSkill;
      int num2 = fromSkill != null ? (fromSkill.Value ? 1 : 0) : 0;
      beObject.SetBodyTiltWeight(num1 != 0, num2 != 0);
      if (this.Speed != null && this.TiltSensitivity != null)
        mCaster.beObject.SetBodyTileSpeed(this.Speed.Value, this.TiltSensitivity.Value);
    }
    return true;
  }

  public override bool OnExit()
  {
    if (this.m_Caster is CharacterUnit mCaster)
    {
      SharedPBool reset1 = this.Reset;
      if ((reset1 != null ? (reset1.Value ? 1 : 0) : 0) != 0)
        mCaster.beObject?.SetBodyTiltWeight(false);
      if (this.Speed != null && this.TiltSensitivity != null)
      {
        SharedPBool reset2 = this.Reset;
        if ((reset2 != null ? (reset2.Value ? 1 : 0) : 0) != 0)
          mCaster.beObject?.ReSetBodyTileSpeed();
      }
    }
    return true;
  }
}
