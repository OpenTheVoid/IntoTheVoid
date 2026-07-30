// Decompiled with JetBrains decompiler
// Type: BuffResurgenceComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.GameEvent;

#nullable disable
public class BuffResurgenceComponent : BuffComponentBase
{
  public SharedPInt LockHp;
  public SharedPFloat ResurgenceHp;
  public SharedPFloat ResurgenceTimer;
  public SharedPInt IntervalCount;
  public ResurgenceState ResurgenceState;
  private GameEventBuffResurgence eventBuffResurgence;

  public override void EditorInit()
  {
    this.LockHp = SharedPInt.EditorAcquire(1);
    this.ResurgenceHp = SharedPFloat.EditorAcquire(1f);
    this.ResurgenceTimer = SharedPFloat.EditorAcquire(0.1f);
  }

  public override void OnAwake(int uid)
  {
    this.LockHp?.SafeSetReferenceID(uid);
    this.ResurgenceHp?.SafeSetReferenceID(uid);
    this.ResurgenceTimer?.SafeSetReferenceID(uid);
    this.IntervalCount?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BuffResurgenceComponent resurgenceComponent = ReferencePool.Acquire<BuffResurgenceComponent>();
    resurgenceComponent.LockHp = this.LockHp?.Copy();
    resurgenceComponent.ResurgenceHp = this.ResurgenceHp?.Copy();
    resurgenceComponent.ResurgenceTimer = this.ResurgenceTimer?.Copy();
    resurgenceComponent.IntervalCount = this.IntervalCount?.Copy();
    resurgenceComponent.ResurgenceState = this.ResurgenceState;
    return (IComponent) resurgenceComponent;
  }

  public override void Clear()
  {
    SharedPInt lockHp = this.LockHp;
    if (lockHp != null)
      ((IReference) lockHp).Release();
    SharedPFloat resurgenceHp = this.ResurgenceHp;
    if (resurgenceHp != null)
      ((IReference) resurgenceHp).Release();
    SharedPFloat resurgenceTimer = this.ResurgenceTimer;
    if (resurgenceTimer != null)
      ((IReference) resurgenceTimer).Release();
    SharedPInt intervalCount = this.IntervalCount;
    if (intervalCount == null)
      return;
    ((IReference) intervalCount).Release();
  }

  public override bool OnEnter()
  {
    if (this.m_BuffTarget != null)
    {
      SharedPInt lockHp1 = this.LockHp;
      int lockHp2 = lockHp1 != null ? lockHp1.Value : 1;
      SharedPFloat resurgenceHp1 = this.ResurgenceHp;
      double resurgenceHp2 = resurgenceHp1 != null ? (double) resurgenceHp1.Value : 1.0;
      SharedPFloat resurgenceTimer1 = this.ResurgenceTimer;
      double resurgenceTimer2 = resurgenceTimer1 != null ? (double) resurgenceTimer1.Value : 0.10000000149011612;
      SharedPInt intervalCount1 = this.IntervalCount;
      int intervalCount2 = intervalCount1 != null ? intervalCount1.Value : 1;
      int resurgenceState = (int) this.ResurgenceState;
      this.eventBuffResurgence = new GameEventBuffResurgence(lockHp2, (float) resurgenceHp2, (float) resurgenceTimer2, intervalCount2, (ResurgenceState) resurgenceState);
      GameEventManager.AddGameEvent((BaseUnit) this.m_BuffTarget, (IGameEvent) this.eventBuffResurgence);
    }
    return true;
  }

  public override bool OnExit()
  {
    if (this.m_BuffTarget != null)
      GameEventManager.RemoveGameEvent((BaseUnit) this.m_BuffTarget, (IGameEvent) this.eventBuffResurgence);
    return true;
  }
}
