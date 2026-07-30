// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AssignTargetByRandom
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class AssignTargetByRandom : EntityAssignTargetFunc
{
  public override IEntityGetTarget Copy()
  {
    return (IEntityGetTarget) ReferencePool.Acquire<AssignTargetBySequence>();
  }

  public override BeUnit[] GetTarget(List<BeUnit> inputTarget, int count)
  {
    List<BeUnit> beUnitList = new List<BeUnit>();
    for (int index1 = 0; index1 < count; ++index1)
    {
      int index2 = Random.Range(0, inputTarget.Count);
      beUnitList.Add(inputTarget[index2]);
    }
    return beUnitList.ToArray();
  }
}
