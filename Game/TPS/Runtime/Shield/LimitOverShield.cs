// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Shield.LimitOverShield
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime.Shield;

public class LimitOverShield : ShieldBase
{
  public override float ShieldBeHit(float damage, out float changedShield)
  {
    this.ResetDelayTimer();
    changedShield = Mathf.Min(damage, this.curShield);
    this.maxShield -= changedShield;
    this.curShield -= changedShield;
    damage -= changedShield;
    return damage;
  }
}
