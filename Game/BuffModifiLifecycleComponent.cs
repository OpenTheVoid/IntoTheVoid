// Decompiled with JetBrains decompiler
// Type: BuffModifiLifecycleComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class BuffModifiLifecycleComponent : BuffComponentBase
{
  public SharedPFloat delayDeadTimer;
  public SharedPFloat m_AppendDelayDead;
  public SharedPFloat intervalTimer;
  public SharedPBool ResetDuration;

  public override void EditorInit()
  {
    this.delayDeadTimer = SharedPFloat.Acquire();
    this.m_AppendDelayDead = SharedPFloat.Acquire();
    this.intervalTimer = SharedPFloat.Acquire();
    this.ResetDuration = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.delayDeadTimer?.SafeSetReferenceID(uid);
    this.m_AppendDelayDead?.SafeSetReferenceID(uid);
    this.intervalTimer?.SafeSetReferenceID(uid);
    this.ResetDuration?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BuffModifiLifecycleComponent lifecycleComponent = ReferencePool.Acquire<BuffModifiLifecycleComponent>();
    lifecycleComponent.delayDeadTimer = this.delayDeadTimer?.Copy();
    lifecycleComponent.m_AppendDelayDead = this.m_AppendDelayDead?.Copy();
    lifecycleComponent.intervalTimer = this.intervalTimer?.Copy();
    lifecycleComponent.ResetDuration = this.ResetDuration?.Copy();
    return (IComponent) lifecycleComponent;
  }

  public override void Clear()
  {
    SharedPFloat delayDeadTimer = this.delayDeadTimer;
    if (delayDeadTimer != null)
      ((IReference) delayDeadTimer).Release();
    SharedPFloat appendDelayDead = this.m_AppendDelayDead;
    if (appendDelayDead != null)
      ((IReference) appendDelayDead).Release();
    SharedPFloat intervalTimer = this.intervalTimer;
    if (intervalTimer != null)
      ((IReference) intervalTimer).Release();
    SharedPBool resetDuration = this.ResetDuration;
    if (resetDuration == null)
      return;
    ((IReference) resetDuration).Release();
  }

  public override bool IsStateless => true;

  public override void OnEnter(BaseUnit context)
  {
    if (!(context is BuffUnit buffUnit))
      return;
    int uid = context.UID;
    BeUnit beUnit = buffUnit.Target?.GetBeUnit();
    if (this.intervalTimer != null)
      buffUnit.IntervalTimer = (int) this.intervalTimer.GetValue(uid);
    if (this.delayDeadTimer != null)
    {
      float num1 = this.delayDeadTimer.GetValue(uid);
      if ((int) num1 != -1)
      {
        if (buffUnit.BuffType == BuffType.Debuff && beUnit != null)
        {
          float num2 = Mathf.Clamp(beUnit.GetAttrValue(AttributeType.Toughness, AttributeStateType.Final, false), 0.0f, 100f);
          buffUnit.TotalDurationTime = (int) ((double) num1 * (100.0 - (double) num2) / 100.0);
        }
        else
          buffUnit.TotalDurationTime = (int) num1;
      }
      else
        buffUnit.TotalDurationTime = -1;
    }
    if (this.m_AppendDelayDead != null)
    {
      if (buffUnit.BuffType == BuffType.Debuff && beUnit != null)
      {
        float num = Mathf.Clamp(beUnit.GetAttrValue(AttributeType.Toughness, AttributeStateType.Final, false), 0.0f, 100f);
        buffUnit.TotalDurationTime += (int) ((double) this.m_AppendDelayDead.GetValue(uid) * (100.0 - (double) num) / 100.0);
      }
      else
        buffUnit.TotalDurationTime += (int) this.m_AppendDelayDead.GetValue(uid);
    }
    if (this.ResetDuration == null || !this.ResetDuration.GetValue(uid))
      return;
    buffUnit.ResetDelayRemoveTimer(true);
  }
}
