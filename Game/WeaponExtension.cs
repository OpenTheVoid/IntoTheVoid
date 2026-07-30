// Decompiled with JetBrains decompiler
// Type: WeaponExtension
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;

#nullable disable
public static class WeaponExtension
{
  public static AttributeType[] GetPointByIndex(
    this WeaponBrandPointSht weaponBrandPointSht,
    int pointIndex)
  {
    switch (pointIndex)
    {
      case 1:
        return weaponBrandPointSht.Point1;
      case 2:
        return weaponBrandPointSht.Point2;
      case 3:
        return weaponBrandPointSht.Point3;
      case 4:
        return weaponBrandPointSht.Point4;
      case 5:
        return weaponBrandPointSht.Point5;
      default:
        return (AttributeType[]) null;
    }
  }

  public static ModValueMultApply[] GetModValueMultApplyByIndex(
    this WeaponBrandPointSht weaponBrandPointSht,
    int pointIndex)
  {
    switch (pointIndex)
    {
      case 1:
        return weaponBrandPointSht.ModValueMultApply1;
      case 2:
        return weaponBrandPointSht.ModValueMultApply2;
      case 3:
        return weaponBrandPointSht.ModValueMultApply3;
      case 4:
        return weaponBrandPointSht.ModValueMultApply4;
      case 5:
        return weaponBrandPointSht.ModValueMultApply5;
      default:
        return (ModValueMultApply[]) null;
    }
  }

  public static float[] GetPointValByIndex(
    this WeaponBrandPointSht weaponBrandPointSht,
    int pointIndex)
  {
    switch (pointIndex)
    {
      case 1:
        return weaponBrandPointSht.Point1Val;
      case 2:
        return weaponBrandPointSht.Point2Val;
      case 3:
        return weaponBrandPointSht.Point3Val;
      case 4:
        return weaponBrandPointSht.Point4Val;
      case 5:
        return weaponBrandPointSht.Point5Val;
      default:
        return (float[]) null;
    }
  }

  public static bool GetWeaponBrandByIndex(
    this WeaponBrandPointSht weaponBrandPointSht,
    int pointIndex,
    out AttributeType[] point,
    out ModValueMultApply[] modValueMultApply,
    out float[] pointVal)
  {
    point = weaponBrandPointSht.GetPointByIndex(pointIndex);
    modValueMultApply = weaponBrandPointSht.GetModValueMultApplyByIndex(pointIndex);
    pointVal = weaponBrandPointSht.GetPointValByIndex(pointIndex);
    return point != null && modValueMultApply != null && pointVal != null && point.Length == modValueMultApply.Length && point.Length == pointVal.Length && point.Length != 0;
  }
}
