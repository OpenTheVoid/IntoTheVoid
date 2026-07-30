// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.WeaknessBreakCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime;



#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("弱点被击破事件")]
[TaskCategory("RORCustom/Event")]
public class WeaknessBreakCond : Conditional
{
  public int m_AttachPointID;
  private EnemyUnit m_EnemyUnit;
  private bool m_Registered;
  private BeAttachPointUnit m_BeBreakedAttachPoint;

  public override void OnAwake()
  {
    this.m_EnemyUnit = this.Owner.GetComponent<EnemyObject>().beUnit;
    if (this.m_Registered)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeAttachPointUnit>((object) this.m_EnemyUnit, "OnBreakAttachPoint", new Action<BeAttachPointUnit>(this.WeaknessBreakEventFun));
    this.m_Registered = true;
  }

  public override TaskStatus OnUpdate()
  {
    BeAttachPointUnit breakedAttachPoint = this.m_BeBreakedAttachPoint;
    return (breakedAttachPoint != null ? (breakedAttachPoint.IsBroken ? 1 : 0) : 0) != 0 ? TaskStatus.Success : TaskStatus.Failure;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_BeBreakedAttachPoint = (BeAttachPointUnit) null;
    this.m_EnemyUnit = (EnemyUnit) null;
    this.m_Registered = false;
  }

  public override void OnBehaviorComplete()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeAttachPointUnit>((object) this.m_EnemyUnit, "OnBreakAttachPoint", new Action<BeAttachPointUnit>(this.WeaknessBreakEventFun));
    this.m_Registered = false;
    this.m_BeBreakedAttachPoint = (BeAttachPointUnit) null;
  }

  private void WeaknessBreakEventFun(BeAttachPointUnit weakUnit)
  {
    int? id = weakUnit?.attachPointSht?.ID;
    int attachPointId = this.m_AttachPointID;
    if (!((id ?? default) == attachPointId & id.HasValue))
      return;
    this.m_BeBreakedAttachPoint = weakUnit;
  }
}
