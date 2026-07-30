// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BeUnitQueryFilter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public struct BeUnitQueryFilter
{
  public bool IgnoreDead;
  public bool OnlyCreatedBySelf;
  public BeUnit Creator;
  public bool Reverse;

  public bool Matches(BeUnit unit)
  {
    return unit != null && (!this.IgnoreDead || !unit.IsDead && unit.isReadyInit || unit.IsDemiDead || unit.ServerMarkDemiDead) && (!this.OnlyCreatedBySelf || unit.OriginalCreator == this.Creator);
  }

  public static BeUnitQueryFilter IgnoreDeadUnits
  {
    get => new BeUnitQueryFilter() { IgnoreDead = true };
  }

  public static BeUnitQueryFilter Filter(BeUnit creator)
  {
    if (creator == null)
      return BeUnitQueryFilter.IgnoreDeadUnits;
    return new BeUnitQueryFilter()
    {
      IgnoreDead = true,
      OnlyCreatedBySelf = true,
      Creator = creator
    };
  }

  public static BeUnitQueryFilter Filter(bool onlyCreatedBySelf, BeUnit creator = null)
  {
    if (creator == null)
      return BeUnitQueryFilter.IgnoreDeadUnits;
    return new BeUnitQueryFilter()
    {
      IgnoreDead = true,
      OnlyCreatedBySelf = onlyCreatedBySelf,
      Creator = creator
    };
  }

  public static BeUnitQueryFilter Filter(BeUnit creator, bool reverse, bool onlyCreatedBySelf)
  {
    if (creator == null)
      return BeUnitQueryFilter.IgnoreDeadUnits;
    return new BeUnitQueryFilter()
    {
      IgnoreDead = true,
      OnlyCreatedBySelf = onlyCreatedBySelf,
      Creator = creator,
      Reverse = reverse
    };
  }

  public static BeUnitQueryFilter Filter(bool reverse, bool onlyCreatedBySelf)
  {
    return new BeUnitQueryFilter()
    {
      IgnoreDead = true,
      OnlyCreatedBySelf = onlyCreatedBySelf,
      Reverse = reverse
    };
  }
}
