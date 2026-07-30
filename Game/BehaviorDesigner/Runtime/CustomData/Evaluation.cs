// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.CustomData.Evaluation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Tasks;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.CustomData;

[Serializable]
public class Evaluation
{
  public int defaultRank;
  public int defaultWeightBase;
  public int defaultWeightMult = 1;
  [SerializeField]
  private List<ConsiderationData> _considerationSet;
  [HideInInspector]
  public int runingRank;
  [HideInInspector]
  public float runingWeight;
  private float weightBase;
  private float weightMult;

  public List<ConsiderationData> ConsiderationSet => this._considerationSet;

  public float GetUtility(Task task, bool ignoreRefreshRate, out bool inRefreshRate)
  {
    inRefreshRate = false;
    if (LinqExtensions.IsNullOrEmpty<ConsiderationData>((IList<ConsiderationData>) this.ConsiderationSet))
    {
      this.runingWeight = (float) (this.defaultWeightBase * this.defaultWeightMult);
      return this.runingWeight;
    }
    this.weightBase = (float) this.defaultWeightBase;
    this.weightMult = (float) this.defaultWeightMult;
    foreach (ConsiderationData consideration in this.ConsiderationSet)
    {
      if (consideration != null)
      {
        if (consideration.considerationType == ConsiderationType.WeightBase)
        {
          if (ignoreRefreshRate)
            this.weightBase += consideration.GetValueDirect(task);
          else
            this.weightBase += consideration.GetValue(task, ref inRefreshRate);
        }
        else if (consideration.considerationType == ConsiderationType.WeightMultiplier)
        {
          if (ignoreRefreshRate)
            this.weightMult *= consideration.GetValueDirect(task);
          else
            this.weightMult *= consideration.GetValue(task, ref inRefreshRate);
        }
      }
    }
    float utility = this.weightBase * this.weightMult;
    this.runingWeight = utility;
    return utility;
  }

  public float GetPriority(Task task, bool ignoreRefreshRate, out bool inRefreshRate)
  {
    inRefreshRate = false;
    if (LinqExtensions.IsNullOrEmpty<ConsiderationData>((IList<ConsiderationData>) this.ConsiderationSet))
    {
      this.runingRank = this.defaultRank;
      return (float) this.defaultRank;
    }
    List<ConsiderationData> list = IPool<ConsiderationData>.Get();
    for (int index = 0; index < this.ConsiderationSet.Count; ++index)
    {
      ConsiderationData consideration = this._considerationSet[index];
      if (consideration.considerationType == ConsiderationType.Rank)
        list.Add(consideration);
    }
    if (LinqExtensions.IsNullOrEmpty<ConsiderationData>((IList<ConsiderationData>) list))
    {
      IPool<ConsiderationData>.Release(list);
      this.runingRank = this.defaultRank;
      return (float) this.defaultRank;
    }
    float f = float.MinValue;
    bool flag = false;
    foreach (ConsiderationData considerationData in list)
    {
      if (considerationData.SatisfyCalCondition(task))
      {
        flag = true;
        float num = !ignoreRefreshRate ? considerationData.GetValue(task, ref inRefreshRate) : considerationData.GetValueDirect(task);
        f = (double) num > (double) f ? num : f;
      }
    }
    IPool<ConsiderationData>.Release(list);
    if (!flag)
    {
      this.runingRank = this.defaultRank;
      return (float) this.defaultRank;
    }
    this.runingRank = Mathf.RoundToInt(f);
    return f;
  }
}
