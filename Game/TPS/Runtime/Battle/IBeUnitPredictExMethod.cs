// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.IBeUnitPredictExMethod
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime.Battle;

public static class IBeUnitPredictExMethod
{
  public static void Filter(this List<BeUnit> self, IBeUnitPredict[] predicts, List<BeUnit> result)
  {
    if (predicts == null || predicts.Length == 0)
    {
      result.Clear();
      result.AddRange((IEnumerable<BeUnit>) self);
    }
    else
    {
      result.Clear();
      foreach (BeUnit unit in self)
      {
        if (unit != null && !unit.Invalid())
        {
          bool flag = true;
          for (int index = 0; index < predicts.Length; ++index)
          {
            bool? nullable = predicts[index]?.Invoke(unit);
            if (0 == (nullable ?? default ? 1 : 0) & nullable.HasValue)
            {
              flag = false;
              break;
            }
          }
          if (flag)
            result.Add(unit);
        }
      }
    }
  }

  public static void SafeSetReferenceID(this IBeUnitPredict[] beUnitPredicts, int UID)
  {
    if (beUnitPredicts == null)
      return;
    for (int index = 0; index < beUnitPredicts.Length; ++index)
      beUnitPredicts[index]?.SafeSetReferenceID(UID);
  }

  public static void Release(this IBeUnitPredict[] beUnitPredicts)
  {
    if (beUnitPredicts == null)
      return;
    for (int index = 0; index < beUnitPredicts.Length; ++index)
    {
      IBeUnitPredict beUnitPredict = beUnitPredicts[index];
      if (beUnitPredict != null)
        ((IReference) beUnitPredict).Release();
    }
  }

  public static IBeUnitPredict[] Copy(this IBeUnitPredict[] beUnitPredicts)
  {
    if (beUnitPredicts == null)
      return (IBeUnitPredict[]) null;
    IBeUnitPredict[] ibeUnitPredictArray = new IBeUnitPredict[beUnitPredicts.Length];
    for (int index = 0; index < beUnitPredicts.Length; ++index)
      ibeUnitPredictArray[index] = beUnitPredicts[index]?.Copy();
    return ibeUnitPredictArray;
  }

  public static bool _invoke(this IBeUnitPredict[] beUnitPredicts, BeUnit unit)
  {
    if (beUnitPredicts == null)
      return true;
    for (int index = 0; index < beUnitPredicts.Length; ++index)
    {
      if (!beUnitPredicts[index].Invoke(unit))
        return false;
    }
    return true;
  }

  public static bool _invokeOR(this IBeUnitPredict[] beUnitPredicts, BeUnit unit)
  {
    if (beUnitPredicts == null)
      return true;
    for (int index = 0; index < beUnitPredicts.Length; ++index)
    {
      if (beUnitPredicts[index].Invoke(unit))
        return true;
    }
    return false;
  }

  public static void Clear(this IBeUnitPredict[] beUnitPredicts)
  {
    if (beUnitPredicts == null)
      return;
    for (int index = 0; index < beUnitPredicts.Length; ++index)
    {
      IBeUnitPredict beUnitPredict = beUnitPredicts[index];
      if (beUnitPredict != null)
        ((IReference) beUnitPredict).Release();
    }
  }
}
