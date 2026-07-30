// Decompiled with JetBrains decompiler
// Type: Modify_ThreatConfusion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime;
using TPS.RunTime;
using TPS.RunTime.Battle.Manager;
using UnityEngine;

#nullable disable
public class Modify_ThreatConfusion : OnStateChangeTrigger
{
  private EnemyUnit beUnit;
  private BeUnitCamp oriCamp;

  protected override bool CurState => this.beUnit.HasState(StateFlag.ThreatConfusion);

  public void Init(EnemyUnit beUnit) => this.beUnit = beUnit;

  public override void OnChange(bool curState)
  {
    if (curState)
      this.oriCamp = this.beUnit.BeUnitCamp;
    this.beUnit.AddState(StateFlag.InterruptSkills);
    this.beUnit.SetBeUnitCamp(curState ? BeUnitCamp.Confusion : this.oriCamp);
    Singleton<ThreatManager>.instance.ClearUnitThreatTarget((BeUnit) this.beUnit);
    if (!(bool) (Object) BehaviorManager.instance)
      return;
    BehaviorManager.instance.RestartBehavior((Behavior) this.beUnit.beObject.behaviorTree);
  }

  public override void Clear()
  {
    base.Clear();
    this.beUnit = (EnemyUnit) null;
    this.oriCamp = BeUnitCamp.None;
  }
}
