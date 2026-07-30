// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BaseUnitManagerExpand
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public static class BaseUnitManagerExpand
{
  public static void CleanData<T1, T2>(this BaseUnitManager<T1, T2> manager)
    where T1 : DataUnit
    where T2 : class, new()
  {
    IReadOnlyList<T1> allUnit = manager.GetAllUnit();
    List<int> destroyUnit = manager.GetDestroyUnit();
    Dictionary<int, T1> allUnitDic = manager.GetAllUnitDic();
    for (int index = 0; index < ((IReadOnlyCollection<T1>) allUnit).Count; ++index)
    {
      T1 obj = allUnit[index];
      if ((object) obj != null && obj.isDestroyed && !destroyUnit.Contains(obj.UID))
        destroyUnit.Add(obj.UID);
    }
    if (destroyUnit.Count <= 0)
      return;
    for (int index = 0; index < destroyUnit.Count; ++index)
    {
      int key = destroyUnit[index];
      T1 unit;
      if (allUnitDic.TryGetValue(key, out unit))
      {
        unit.OnDestroy();
        manager.RemoveUnit(unit);
      }
    }
    destroyUnit.Clear();
  }
}
