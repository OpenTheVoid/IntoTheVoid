// Decompiled with JetBrains decompiler
// Type: SkillLookAtComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class SkillLookAtComponent : SkillComponentBase
{
  public ILookAt LookAt;

  public override void OnAwake(int uid) => this.LookAt?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    SkillLookAtComponent skillLookAtComponent = ReferencePool.Acquire<SkillLookAtComponent>();
    skillLookAtComponent.LookAt = this.LookAt?.Copy();
    return (IComponent) skillLookAtComponent;
  }

  public override void Clear()
  {
    ILookAt lookAt = this.LookAt;
    if (lookAt == null)
      return;
    ((IReference) lookAt).Release();
  }

  public override bool OnEnter()
  {
    this.LookAt?.Invoke(this);
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    this.LookAt?.OnExit();
    return base.OnExit();
  }
}
