// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventRecoverEnergy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using System;
using TPSData;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventRecoverEnergy : IGameEvent
{
  private BeUnit _character;
  private CoroutineHandle _delayStartRecoverEnergyTimer;
  private CoroutineHandle _recoverEnergyTimer;

  public override string GameEventTag => nameof (GameEventRecoverEnergy);

  public override void Init(BaseUnit baseUnit)
  {
    base.Init(baseUnit);
    this._character = baseUnit as BeUnit;
    this.DelayStartRecoveryEnergy();
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._character, "OnDelayStartRecoveryEnergy", new Action(this.DelayStartRecoveryEnergy));
  }

  public override void UnInit()
  {
    Timing.KillCoroutines(this._delayStartRecoverEnergyTimer);
    Timing.KillCoroutines(this._recoverEnergyTimer);
  }

  private void DelayStartRecoveryEnergy()
  {
    this._delayStartRecoverEnergyTimer = Timing.CallDelayed(1f, new Action(this.RecoverEnergy));
  }

  private void RecoverEnergy()
  {
    this._recoverEnergyTimer = Timing.CallPeriodically((float) int.MaxValue, 1f, new Action(this._RecoverEnergyImplement), MEC.Segment.Update);
  }

  private void _RecoverEnergyImplement()
  {
    if (this._character.Invalid())
      return;
    FormulaUtilities.FinalEnergy energyRecovery = FormulaCalculate.energyRecovery;
    energyRecovery.EnergyRecovery = (double) this._character.GetAttrValue(AttributeType.EnergyRegPerSec, AttributeStateType.Final, false);
    energyRecovery.EnergyReg = !this._character.beObject.Visible ? (double) this._character.GetAttrValue(AttributeType.EnergyRegPrepare, AttributeStateType.Final, false) : (double) this._character.GetAttrValue(AttributeType.EnergyReg, AttributeStateType.Final, false);
    float num1 = (float) energyRecovery.GetValue();
    float attrValue = this._character.GetAttrValue(AttributeType.HpRegPerSec, AttributeStateType.Final, false);
    float num2 = num1 * this._character.TimeScale;
    float num3 = attrValue * this._character.TimeScale;
    this._character.AddAttrValue(AttributeType.CurEnergy, num2);
    this._character.AddAttrValue(AttributeType.CurHp, num3);
  }
}
