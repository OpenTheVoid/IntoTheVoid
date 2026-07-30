// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AssignTargetByRandomNotRepeated
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class AssignTargetByRandomNotRepeated : EntityAssignTargetFunc
{
  public override IEntityGetTarget Copy()
  {
    return (IEntityGetTarget) ReferencePool.Acquire<AssignTargetBySequence>();
  }

  public override BeUnit[] GetTarget(List<BeUnit> inputTarget, int count)
  {
    BeUnit[] target = new BeUnit[count];
    int[] nonRepeatedRandom = AssignTargetByRandomNotRepeated.UseDoubleArrayToNonRepeatedRandom(count);
    for (int index1 = 0; index1 < count; ++index1)
    {
      if (index1 >= nonRepeatedRandom.Length)
      {
        int index2 = nonRepeatedRandom[index1 - nonRepeatedRandom.Length];
        target[index1] = inputTarget[index2];
      }
      else
      {
        int index3 = nonRepeatedRandom[index1];
        target[index1] = inputTarget[index3];
      }
    }
    return target;
  }

  private static int[] UseDoubleArrayToNonRepeatedRandom(int length)
  {
    int[] numArray = new int[length];
    for (int index = 0; index < length; ++index)
      numArray[index] = index + 1;
    int[] nonRepeatedRandom = new int[length];
    int num = length;
    for (int index1 = 0; index1 < length; ++index1)
    {
      int index2 = Random.Range(0, num - 1);
      nonRepeatedRandom[index1] = numArray[index2];
      numArray[index2] = numArray[num - 1];
      --num;
    }
    return nonRepeatedRandom;
  }
}
