// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.PriorityFilter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

public class PriorityFilter
{
  private static readonly Dictionary<CommonSeekEmyAct.PriorityFilterType, IPriorityFilter> filterDict = new Dictionary<CommonSeekEmyAct.PriorityFilterType, IPriorityFilter>()
  {
    {
      CommonSeekEmyAct.PriorityFilterType.CharacterTarget,
      (IPriorityFilter) new CharacterTargetFilter()
    },
    {
      CommonSeekEmyAct.PriorityFilterType.DistanceWithUnit,
      (IPriorityFilter) new DistanceFilter()
    },
    {
      CommonSeekEmyAct.PriorityFilterType.DistanceWithUnitAndRandom,
      (IPriorityFilter) new DistanceWithUnitAndRandomFilter()
    }
  };

  public static BeObject GeyTarget(
    BeAIObject ownerObj,
    Collider[] colliders,
    int count,
    CommonSeekEmyAct.PriorityFilterType[] filterArray)
  {
    if (LinqExtensions.IsNullOrEmpty<CommonSeekEmyAct.PriorityFilterType>((IList<CommonSeekEmyAct.PriorityFilterType>) filterArray))
      return (BeObject) null;
    for (int index = 0; index < filterArray.Length; ++index)
    {
      CommonSeekEmyAct.PriorityFilterType filter = filterArray[index];
      IPriorityFilter priorityFilter;
      if (PriorityFilter.filterDict.TryGetValue(filter, out priorityFilter))
      {
        BeObject selectCharacter = priorityFilter.GetSelectCharacter(ownerObj, colliders, count);
        if ((bool) (Object) selectCharacter)
          return selectCharacter;
      }
    }
    return (BeObject) null;
  }
}
