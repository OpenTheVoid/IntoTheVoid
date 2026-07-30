// Decompiled with JetBrains decompiler
// Type: SkillSetCharacterRotationComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.Character;
using TPS.RunTime;

#nullable disable
public class SkillSetCharacterRotationComponent : SkillComponentBase
{
  public AnimatorMonitor.MonitorRotationType _monitorRotationType;
  public SharedPVector3 Forward;
  private AnimatorMonitor.MonitorRotationType LookRotation;

  public override void OnAwake(int uid) => this.Forward?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    SkillSetCharacterRotationComponent rotationComponent = ReferencePool.Acquire<SkillSetCharacterRotationComponent>();
    rotationComponent._monitorRotationType = this._monitorRotationType;
    rotationComponent.Forward = this.Forward?.Copy();
    return (IComponent) rotationComponent;
  }

  public override void Clear()
  {
    SharedPVector3 forward = this.Forward;
    if (forward == null)
      return;
    ((IReference) forward).Release();
  }

  public override bool OnEnter()
  {
    if (this.m_Caster is CharacterUnit mCaster)
    {
      this.LookRotation = mCaster.beObject.AnimatorMonitor.GetRotationType();
      mCaster.beObject.AnimatorMonitor.SetRotationType(this._monitorRotationType);
    }
    return true;
  }

  public override bool OnExit() => true;
}
