// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.IGameObjectPredictExMethod
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public static class IGameObjectPredictExMethod
{
  public static void Filter(
    this List<GameObject> self,
    IGameObjectPredict[] predicts,
    List<GameObject> result)
  {
    if (predicts == null || predicts.Length == 0)
    {
      result.Clear();
      result.AddRange((IEnumerable<GameObject>) self);
    }
    else
    {
      result.Clear();
      foreach (GameObject unit in self)
      {
        if (!((UnityEngine.Object) unit == (UnityEngine.Object) null))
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

  public static List<GameObject> Filter(this List<GameObject> self, IGameObjectPredict[] predicts)
  {
    if (predicts == null || predicts.Length == 0)
      return self;
    return self == null ? (List<GameObject>) null : self.Where<GameObject>(new Func<GameObject, bool>(PredictFunc)).ToList<GameObject>();

    bool PredictFunc(GameObject unit)
    {
      if ((UnityEngine.Object) unit == (UnityEngine.Object) null)
        return false;
      for (int index = 0; index < predicts.Length; ++index)
      {
        bool? nullable = predicts[index]?.Invoke(unit);
        if (0 == (nullable ?? default ? 1 : 0) & nullable.HasValue)
          return false;
      }
      return true;
    }
  }

  public static void SafeSetReferenceID(this IGameObjectPredict[] beUnitPredicts, int UID)
  {
    if (beUnitPredicts == null)
      return;
    for (int index = 0; index < beUnitPredicts.Length; ++index)
      beUnitPredicts[index]?.SafeSetReferenceID(UID);
  }

  public static void Release(this IGameObjectPredict[] beUnitPredicts)
  {
    if (beUnitPredicts == null)
      return;
    for (int index = 0; index < beUnitPredicts.Length; ++index)
    {
      IGameObjectPredict beUnitPredict = beUnitPredicts[index];
      if (beUnitPredict != null)
        ((IReference) beUnitPredict).Release();
    }
  }

  public static IGameObjectPredict[] Copy(this IGameObjectPredict[] beUnitPredicts)
  {
    if (beUnitPredicts == null)
      return (IGameObjectPredict[]) null;
    IGameObjectPredict[] igameObjectPredictArray = new IGameObjectPredict[beUnitPredicts.Length];
    for (int index = 0; index < beUnitPredicts.Length; ++index)
      igameObjectPredictArray[index] = beUnitPredicts[index]?.Copy();
    return igameObjectPredictArray;
  }

  public static bool _invoke(this IGameObjectPredict[] beUnitPredicts, GameObject unit)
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

  public static bool _invokeOR(this IGameObjectPredict[] beUnitPredicts, GameObject unit)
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

  public static void Clear(this IGameObjectPredict[] beUnitPredicts)
  {
    if (beUnitPredicts == null)
      return;
    for (int index = 0; index < beUnitPredicts.Length; ++index)
    {
      IGameObjectPredict beUnitPredict = beUnitPredicts[index];
      if (beUnitPredict != null)
        ((IReference) beUnitPredict).Release();
    }
  }
}
