// Decompiled with JetBrains decompiler
// Type: InteractResetZeroComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using TPS.RunTime;

#nullable disable
public class InteractResetZeroComponent : EntityComponentBase
{
  public SharedPFloat delayTimer = new SharedPFloat();

  public override void OnAwake(int uid) => this.delayTimer?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    InteractResetZeroComponent resetZeroComponent = ReferencePool.Acquire<InteractResetZeroComponent>();
    resetZeroComponent.delayTimer = this.delayTimer?.Copy();
    return (IComponent) resetZeroComponent;
  }

  public override void Clear()
  {
    SharedPFloat delayTimer = this.delayTimer;
    if (delayTimer == null)
      return;
    ((IReference) delayTimer).Release();
  }

  public override bool OnEnter()
  {
    SharedPFloat delayTimer = this.delayTimer;
    float num = delayTimer != null ? delayTimer.Value : 0.0f;
    if ((double) num <= 0.0)
      return false;
    int interactCount = (int) this.m_Entity.GetAttrValue(EntityAttr.AttrType.InteractCount);
    if (interactCount <= 0)
      return false;
    this.m_Entity.SetAttrValue(EntityAttr.AttrType.InteractCount, 0.0f);
    Timing.CallDelayed(num / 1000f, (Action) (() => this.m_Entity?.SetAttrValue(EntityAttr.AttrType.InteractCount, (float) interactCount)));
    return true;
  }
}
