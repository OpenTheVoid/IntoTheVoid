// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.TowertUtils
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPSData;

#nullable disable
namespace TPS.RunTime.Level;

public class TowertUtils : IGetBuffTargetUtils
{
  public bool GetBuffTargets(ref List<IBuffTarget> list)
  {
    IReadOnlyList<AlliedUnit> allUnit = Singleton<AlliedManager>.instance.GetAllUnit();
    if (allUnit == null)
      return false;
    if (list == null)
      list = new List<IBuffTarget>();
    foreach (AlliedUnit alliedUnit in (IEnumerable<AlliedUnit>) allUnit)
    {
      if (alliedUnit != null && !alliedUnit.IsDead && alliedUnit.AlliedType == CampType.Tower)
        list.Add((IBuffTarget) alliedUnit);
    }
    return true;
  }
}
