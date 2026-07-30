// Decompiled with JetBrains decompiler
// Type: WeaponTypeCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class WeaponTypeCond : ConditionBase
{
  public ModType WeaponType;

  public override IConditionComponent Copy()
  {
    WeaponTypeCond weaponTypeCond = ReferencePool.Acquire<WeaponTypeCond>();
    weaponTypeCond.WeaponType = this.WeaponType;
    return (IConditionComponent) weaponTypeCond;
  }

  public override bool OnCondition()
  {
    if (!(this.beUnit is BuffUnit beUnit))
    {
      LogManager.LogError($"{this.beUnit.ExcelID}:武器类型判定(Buff限定) 只能用在buff里");
      return false;
    }
    if (!(beUnit.Target is CharacterUnit target) || target.Invalid())
      return false;
    ModType[] modType1 = target.weaponSht?.ModType;
    if (modType1 == null)
      return false;
    foreach (ModType modType2 in modType1)
    {
      if (modType2 == this.WeaponType)
        return true;
    }
    return false;
  }
}
