// Decompiled with JetBrains decompiler
// Type: SwitchingAttackAnimationComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class SwitchingAttackAnimationComponent : BuffComponentBase
{
  public SharedPBeUnit target;

  public override void OnAwake(int uid) => this.target?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    SwitchingAttackAnimationComponent animationComponent = ReferencePool.Acquire<SwitchingAttackAnimationComponent>();
    animationComponent.target = this.target?.Copy();
    return (IComponent) animationComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit target = this.target;
    if (target == null)
      return;
    ((IReference) target).Release();
  }

  public override bool OnEnter() => true;

  public override bool OnExit() => true;
}
