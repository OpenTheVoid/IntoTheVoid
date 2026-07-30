// Decompiled with JetBrains decompiler
// Type: BuffStopResurgenceComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using TPS.RunTime;

#nullable disable
public class BuffStopResurgenceComponent : BuffComponentBase
{
  public SharedPInt LockHp;

  public override void OnAwake(int uid) => this.LockHp?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    BuffStopResurgenceComponent resurgenceComponent = ReferencePool.Acquire<BuffStopResurgenceComponent>();
    resurgenceComponent.LockHp = this.LockHp?.Copy();
    return (IComponent) resurgenceComponent;
  }

  public override void Clear()
  {
    SharedPInt lockHp = this.LockHp;
    if (lockHp == null)
      return;
    ((IReference) lockHp).Release();
  }

  public override bool OnEnter()
  {
    BeUnit mBuffTarget = this.m_BuffTarget;
    SharedPInt lockHp = this.LockHp;
    int num = lockHp != null ? lockHp.Value : 1;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) mBuffTarget, "GameEventStopBuffDelayResurgence", num);
    return true;
  }

  public override bool OnExit() => true;
}
