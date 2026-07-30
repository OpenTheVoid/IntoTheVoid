// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Shield.LimitShield
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Shield;

public class LimitShield : ShieldBase
{
  public override float ShieldBeHit(float damage, out float changedShield)
  {
    this.ResetDelayTimer();
    changedShield = 0.0f;
    if ((double) this.curShield <= 0.0)
      return damage;
    changedShield = 1f;
    this.curShield -= changedShield;
    return 0.0f;
  }
}
