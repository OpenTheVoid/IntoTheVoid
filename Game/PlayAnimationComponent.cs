// Decompiled with JetBrains decompiler
// Type: PlayAnimationComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class PlayAnimationComponent : EntityComponentBase
{
  public ICompAnimation animationData;

  public override void OnAwake(int uid) => this.animationData?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    PlayAnimationComponent animationComponent = ReferencePool.Acquire<PlayAnimationComponent>();
    animationComponent.animationData = this.animationData?.Copy();
    return (IComponent) animationComponent;
  }

  public override void Clear()
  {
    ICompAnimation animationData = this.animationData;
    if (animationData == null)
      return;
    ((IReference) animationData).Release();
  }

  public override bool OnEnter()
  {
    this.PlayerAnimation();
    base.OnEnter();
    return true;
  }

  public override bool OnExit() => true;

  private void PlayerAnimation()
  {
    if (this.animationData == null)
      return;
    this.animationData.PlayAnimator(this.m_Entity, this.m_EntityObj.GetComponent<Animator>());
  }
}
