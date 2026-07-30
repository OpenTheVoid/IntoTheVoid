// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.Manager.ViewAngleData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle.Manager;

internal class ViewAngleData : IReference
{
  private List<SingleViewData> viewArray;
  private int maxAngleNumIndex;

  public void AddViewData(float angle, float time, bool clearAllCache = false)
  {
    if (this.viewArray == null)
      this.viewArray = new List<SingleViewData>();
    if (clearAllCache)
    {
      this.Clear();
      SingleViewData singleViewData = ReferencePool.Acquire<SingleViewData>();
      singleViewData.SetViewData(angle, time, this.viewArray.Count, new Action<int>(this.RmvViewData));
      this.viewArray.Add(singleViewData);
      this.viewArray.Sort((Comparison<SingleViewData>) ((x1, x2) => x1.angleNum.CompareTo(x2.angleNum)));
    }
    else
    {
      foreach (SingleViewData view in this.viewArray)
      {
        if ((double) Mathf.Abs(view.angleNum - angle) <= 0.10000000149011612)
          view.ResetTimeCalculate(time);
      }
    }
  }

  public float GetMaxAngleNum()
  {
    if (LinqExtensions.IsNullOrEmpty<SingleViewData>((IList<SingleViewData>) this.viewArray))
      return 0.0f;
    List<SingleViewData> viewArray = this.viewArray;
    return viewArray[viewArray.Count - 1].angleNum;
  }

  private void RmvViewData(int uid)
  {
    this.viewArray.RemoveAll((Predicate<SingleViewData>) (x => x.uid == uid));
  }

  public void Clear()
  {
    if (LinqExtensions.IsNullOrEmpty<SingleViewData>((IList<SingleViewData>) this.viewArray))
      return;
    foreach (IReference view in this.viewArray)
      ReferencePool.Release(view);
    this.viewArray?.Clear();
  }
}
