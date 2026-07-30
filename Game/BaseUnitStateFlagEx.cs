// Decompiled with JetBrains decompiler
// Type: BaseUnitStateFlagEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
public static class BaseUnitStateFlagEx
{
  public static void AddFlag(this BaseUnit baseUnit, UnitStateFlag flag)
  {
    baseUnit.LifeFlag |= flag;
  }

  public static void RemoveFlag(this BaseUnit baseUnit, UnitStateFlag flag)
  {
    baseUnit.LifeFlag &= ~flag;
  }

  public static bool HasFlag(this BaseUnit baseUnit, UnitStateFlag flag)
  {
    return (baseUnit.LifeFlag & flag) != 0;
  }
}
