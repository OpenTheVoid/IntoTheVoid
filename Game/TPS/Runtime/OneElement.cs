// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.OneElement
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;

#nullable disable
namespace TPS.RunTime;

public struct OneElement(ElementFlag flag, float damage)
{
  public ElementFlag ElementFlag { get; set; } = flag;

  public ElementDamageInfo Damage { get; set; } = new ElementDamageInfo(damage);

  public ElementRateInfo Rate { get; set; } = new ElementRateInfo();

  public void ResetElement()
  {
    if (this.ElementFlag != ElementFlag.Null)
      return;
    this.ElementFlag = ElementFlag.ELMT0;
  }

  public void Cal(float newDamage)
  {
    this.Damage = this.Damage with
    {
      CalculatedDamage = newDamage,
      RemainingDamage = newDamage
    };
  }

  public void SetRate(float baseRate, float extraRate)
  {
    this.Rate = this.Rate with
    {
      BaseRate = baseRate,
      ExtraRate = extraRate
    };
  }

  public void AddOriginDamage(float damage)
  {
    ElementDamageInfo damage1 = this.Damage;
    if ((double) damage1.OriginDamage > 2147483648.0 - (double) damage)
      damage1.OriginDamage = (float) int.MaxValue;
    else
      damage1.OriginDamage += damage;
    this.Damage = damage1;
  }

  public void AddCalculatedDamage(float damage)
  {
    ElementDamageInfo damage1 = this.Damage;
    damage1.CalculatedDamage += damage;
    this.Damage = damage1;
  }

  public void AddRemainingDamage(float damage)
  {
    ElementDamageInfo damage1 = this.Damage;
    damage1.RemainingDamage += damage;
    this.Damage = damage1;
  }

  public void UpdateCalculatedDamage(float damage)
  {
    this.Damage = this.Damage with
    {
      CalculatedDamage = damage
    };
  }

  public void UpdateRemainingDamage(float damage)
  {
    this.Damage = this.Damage with
    {
      RemainingDamage = damage
    };
  }
}
