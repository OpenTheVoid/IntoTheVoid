// Decompiled with JetBrains decompiler
// Type: SetEnemyDeadTimerComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class SetEnemyDeadTimerComponent : BuffComponentBase
{
  public SharedPInt DestroyTimer;
  public SharedPInt DeadMaterialDelayTime;

  public override void OnAwake(int uid)
  {
    this.DestroyTimer?.SafeSetReferenceID(uid);
    this.DeadMaterialDelayTime?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    SetEnemyDeadTimerComponent deadTimerComponent = ReferencePool.Acquire<SetEnemyDeadTimerComponent>();
    deadTimerComponent.DeadMaterialDelayTime = this.DeadMaterialDelayTime?.Copy();
    deadTimerComponent.DestroyTimer = this.DestroyTimer?.Copy();
    return (IComponent) deadTimerComponent;
  }

  public override void Clear()
  {
    SharedPInt materialDelayTime = this.DeadMaterialDelayTime;
    if (materialDelayTime != null)
      ((IReference) materialDelayTime).Release();
    SharedPInt destroyTimer = this.DestroyTimer;
    if (destroyTimer == null)
      return;
    ((IReference) destroyTimer).Release();
  }

  public override bool OnEnter()
  {
    if (this.m_BuffTarget is EnemyUnit mBuffTarget)
    {
      if (this.DestroyTimer != null)
        mBuffTarget.DestroyTimer = this.DestroyTimer.Value;
      if (this.DeadMaterialDelayTime != null)
        mBuffTarget.DeadMaterialDelayTime = this.DeadMaterialDelayTime.Value;
    }
    return true;
  }

  public override bool OnExit() => true;
}
