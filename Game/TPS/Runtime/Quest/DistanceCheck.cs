// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.DistanceCheck
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using TPS.Lua;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Quest;

public class DistanceCheck : StepListenerBase
{
  protected CoroutineHandle timer;

  public override void RegisterEvent()
  {
    EnemyUnit enemyUnit = Singleton<EnemyManager>.GetInstance().GetUnitByLevelID(this._data.Val1);
    this.timer = Timing.CallPeriodically((float) int.MaxValue, 0.0f, (Action) (() =>
    {
      if (enemyUnit == null)
        enemyUnit = Singleton<EnemyManager>.GetInstance().GetUnitByLevelID(this._data.Val1);
      if (enemyUnit == null || (UnityEngine.Object) enemyUnit.beObject == (UnityEngine.Object) null)
        return;
      int num = (int) Vector3.Distance(enemyUnit.beObject.gameObject.transform.position, Singleton<CharacterManager>.GetInstance().CharacterObj.gameObject.transform.position);
      LuaCSharpBridgeUtil.StepDistanceEvent(this._stepID, num);
      this.ActionEvent(this._data.Val1, num, 0, 0, 0);
    }));
  }

  public override void UnRegisterEvent() => Timing.KillCoroutines(this.timer);

  public override bool CheckParams(int val1, int val2, int val3, int val4, int val5)
  {
    return this._data.Val2 <= val2;
  }

  public override void ActionEvent(int val1, int val2, int val3, int val4, int val5)
  {
    if (!this.CheckParams(val1, val2, val3, val4, val5))
      return;
    this._listenerEvent?.Invoke();
  }
}
