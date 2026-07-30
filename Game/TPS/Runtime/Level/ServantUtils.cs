// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.ServantUtils
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime.Level;

public class ServantUtils : IGetBuffTargetUtils
{
  public bool GetBuffTargets(ref List<IBuffTarget> list)
  {
    List<AlliedUnit> servantList = Singleton<AlliedManager>.instance.ServantList;
    if (LinqExtensions.IsNullOrEmpty<AlliedUnit>((IList<AlliedUnit>) servantList))
      return false;
    if (list == null)
      list = new List<IBuffTarget>();
    foreach (AlliedUnit alliedUnit in servantList)
    {
      if (alliedUnit != null && !alliedUnit.IsDead)
        list.Add((IBuffTarget) alliedUnit);
    }
    return true;
  }
}
