// Decompiled with JetBrains decompiler
// Type: RandomInt
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class RandomInt : 
  IGetRandom,
  IDynamicParams<IGetRandom>,
  IDynamicReference,
  IDynamicCopy<IGetRandom>,
  IReference,
  IDynamicEditorInit
{
  public SharedPInt RangeMax;
  public SharedPInt RangeMin;
  public SharedPInt Result;

  public void EditorInit()
  {
    this.RangeMax = SharedPInt.Acquire();
    this.RangeMin = SharedPInt.Acquire();
    this.Result = SharedPInt.Acquire();
  }

  public void SafeSetReferenceID(int uid)
  {
    this.RangeMax?.SafeSetReferenceID(uid);
    this.RangeMin?.SafeSetReferenceID(uid);
    this.Result?.SafeSetReferenceID(uid);
  }

  public IGetRandom Copy()
  {
    RandomInt randomInt = ReferencePool.Acquire<RandomInt>();
    randomInt.RangeMax = this.RangeMax?.Copy();
    randomInt.RangeMin = this.RangeMin?.Copy();
    randomInt.Result = this.Result?.Copy();
    return (IGetRandom) randomInt;
  }

  public void Clear()
  {
    SharedPInt rangeMax = this.RangeMax;
    if (rangeMax != null)
      ((IReference) rangeMax).Release();
    SharedPInt rangeMin = this.RangeMin;
    if (rangeMin != null)
      ((IReference) rangeMin).Release();
    SharedPInt result = this.Result;
    if (result == null)
      return;
    ((IReference) result).Release();
  }

  public void Random(AnimationCurve mControlCurve, int count)
  {
    int num1 = this.RangeMax.Value;
    int num2 = this.RangeMin.Value;
    Dictionary<int, int> dictionary = IDictionaryPool<int, int>.Get();
    int time = 0;
    int num3 = 1 / count;
    for (int index = 0; index < count; ++index)
    {
      int key = time;
      int num4 = (int) mControlCurve.Evaluate((float) time);
      dictionary.Add(key, num4);
      time += num3;
    }
    this.Result?.SetValue(WeightedRandomUltraFast.GetInt(dictionary) * (num1 - num2) + num2);
    IDictionaryPool<int, int>.Release(dictionary);
  }
}
