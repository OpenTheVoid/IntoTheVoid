// Decompiled with JetBrains decompiler
// Type: Modify_ThreatTTaunted
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime;
using TPS.RunTime;
using TPS.RunTime.Battle.Manager;
using UnityEngine;

#nullable disable
public class Modify_ThreatTTaunted : OnStateChangeTrigger
{
  private EnemyUnit beUnit;

  protected override bool CurState => this.beUnit.HasState(StateFlag.ThreatTaunted);

  public void Init(EnemyUnit beUnit) => this.beUnit = beUnit;

  public override void OnChange(bool curState)
  {
    this.beUnit.AddState(StateFlag.InterruptSkills);
    Singleton<ThreatManager>.instance.ClearUnitThreatTarget((BeUnit) this.beUnit);
    if (!(bool) (Object) BehaviorManager.instance)
      return;
    BehaviorManager.instance.RestartBehavior((Behavior) this.beUnit.beObject.behaviorTree);
  }

  public override void Clear()
  {
    base.Clear();
    this.beUnit = (EnemyUnit) null;
  }
}
