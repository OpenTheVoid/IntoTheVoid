// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.AddHpLerp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using System;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class AddHpLerp : IResurgenceAddHp
{
  private CoroutineHandle? timer;
  private int index;

  public int ResurgenceOnHpChange(BeUnit beUnit, IResurgenceData data)
  {
    if (!this.timer.HasValue)
    {
      IResurgenceAddHp.OnResurgence(beUnit, data.State);
      Opsive.Shared.Events.EventHandler.ExecuteEvent((object) beUnit, "OnResurgenceStart");
      float precisionLevel = (float) BeUnitAttrExFunc.GetPrecisionFactor(BeUnitAttrExFunc.GetAttributeValueType(2));
      this.timer = new CoroutineHandle?(Timing.CallPeriodically(data.ResurgenceTimer, data.ResurgenceTimer / (float) data.IntervalCount, (Action) (() =>
      {
        ++this.index;
        beUnit.SetAttrValue(AttributeType.CurHp, (float) ((double) beUnit.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false) * ((double) data.ResurgenceHp / (double) data.IntervalCount) * (double) this.index + (double) data.LockHp / (double) precisionLevel));
      }), (Action) (() => this.OnResurgenceComplete(beUnit, data))));
    }
    return Mathf.Max(data.LockHp, (int) beUnit.GetAttrValue(AttributeType.CurHp, AttributeStateType.Final, false));
  }

  public void OnResurgenceComplete(BeUnit beUnit, IResurgenceData data)
  {
    if (this.timer.HasValue)
      Timing.KillCoroutines(this.timer.Value);
    this.timer = new CoroutineHandle?();
    this.index = 0;
    IResurgenceAddHp.OnResurgence(beUnit, ResurgenceState.Complete);
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) beUnit, nameof (OnResurgenceComplete));
  }

  public void Stop(IResurgenceData data)
  {
    if (!this.timer.HasValue)
      return;
    Timing.KillCoroutines(this.timer.Value);
  }

  public bool CheckHp(int value, IResurgenceData data) => value > data.LockHp;
}
