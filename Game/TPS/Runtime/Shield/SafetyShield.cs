// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Shield.SafetyShield
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Shield;

public class SafetyShield : ShieldBase
{
  private float lastShd;

  public override float ShieldBeHit(float damage, out float changedShield)
  {
    if (!this.isWait)
      this.lastShd = this.curShield;
    this.ResetDelayTimer();
    changedShield = damage;
    float num1 = Mathf.Min(damage, this.curShield);
    this.curShield -= num1;
    if ((double) this.curShield <= 0.0 && (double) num1 > 0.0 && this.owner != null)
    {
      Singleton<BuffManager>.instance.AddBuff((IBuffTarget) this.owner, 13149974);
      BuffUnit buff = Singleton<BuffManager>.instance.GetBuff((IBuffTarget) this.owner, 13149974);
      FormulaUtilities.ShdDefTime shdDefTime = FormulaCalculate.ShdDefTime;
      shdDefTime.LastShd = (double) this.lastShd;
      int num2 = (int) (shdDefTime.GetValue() * 1000.0);
      buff.TotalDurationTime = num2;
    }
    return 0.0f;
  }
}
