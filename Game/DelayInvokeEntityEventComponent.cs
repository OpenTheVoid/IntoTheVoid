// Decompiled with JetBrains decompiler
// Type: DelayInvokeEntityEventComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class DelayInvokeEntityEventComponent : EntityComponentBase
{
  public EntityTriggerType type;
  public SharedPInt timer;

  public override void OnAwake(int uid) => this.timer?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    DelayInvokeEntityEventComponent entityEventComponent = ReferencePool.Acquire<DelayInvokeEntityEventComponent>();
    entityEventComponent.type = this.type;
    entityEventComponent.timer = this.timer?.Copy();
    return (IComponent) entityEventComponent;
  }

  public override void Clear()
  {
    SharedPInt timer = this.timer;
    if (timer == null)
      return;
    ((IReference) timer).Release();
  }

  public override bool OnEnter()
  {
    base.OnEnter();
    this.m_Entity.SetEventDelayerCall(this.type, this.timer.Value);
    return true;
  }

  public override bool OnExit()
  {
    base.OnExit();
    return true;
  }
}
