// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.BuffEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPSData;



#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Buff事件")]
[TaskCategory("RORCustom/Buff")]
[TaskIcon("{SkinColor}HasReceivedEventIcon.png")]
public class BuffEvent : Conditional
{
  public BuffEvent.BuffEventEnum n_EventName;
  public int m_BuffID;
  public BuffType m_BuffType;
  public SubBuffType m_SubBuffType;
  private EnemyUnit m_EnemyUnit;
  private bool m_EventReceived;
  private bool registered;

  public override void OnStart()
  {
    this.m_EnemyUnit = this.Owner.GetComponent<EnemyObject>().beUnit;
    if (this.registered)
      return;
    switch (this.n_EventName)
    {
      case BuffEvent.BuffEventEnum.Add:
        Opsive.Shared.Events.EventHandler.RegisterEvent<BuffUnit>((object) this.m_EnemyUnit, "AfterAddBuff", new Action<BuffUnit>(this.ReceiveEvent));
        break;
      case BuffEvent.BuffEventEnum.Remove:
        Opsive.Shared.Events.EventHandler.RegisterEvent<BuffUnit>((object) this.m_EnemyUnit, "AfterRemoveBuff", new Action<BuffUnit>(this.ReceiveEvent));
        break;
    }
    this.registered = true;
  }

  public override TaskStatus OnUpdate()
  {
    return !this.m_EventReceived ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnEnd() => this.m_EventReceived = false;

  public override void OnBehaviorComplete()
  {
    switch (this.n_EventName)
    {
      case BuffEvent.BuffEventEnum.Add:
        Opsive.Shared.Events.EventHandler.UnregisterEvent<BuffUnit>((object) this.m_EnemyUnit, "AfterAddBuff", new Action<BuffUnit>(this.ReceiveEvent));
        break;
      case BuffEvent.BuffEventEnum.Remove:
        Opsive.Shared.Events.EventHandler.UnregisterEvent<BuffUnit>((object) this.m_EnemyUnit, "AfterRemoveBuff", new Action<BuffUnit>(this.ReceiveEvent));
        break;
    }
    this.m_EventReceived = false;
    this.registered = false;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_EventReceived = false;
    this.m_EnemyUnit = (EnemyUnit) null;
    this.registered = false;
  }

  private void ReceiveEvent(BuffUnit buffUnit)
  {
    if (this.m_EventReceived)
      return;
    this.m_EventReceived = this.CheckCondition(buffUnit);
  }

  private bool CheckCondition(BuffUnit buffUnit)
  {
    return (this.m_BuffID == 0 || buffUnit.ExcelID == this.m_BuffID) && (this.m_BuffType == BuffType.Null || buffUnit.BuffType == this.m_BuffType) && (this.m_SubBuffType == SubBuffType.Null || buffUnit.BuffSht.SubBuffType == this.m_SubBuffType);
  }

  public enum BuffEventEnum
  {
    Add,
    Remove,
  }
}
