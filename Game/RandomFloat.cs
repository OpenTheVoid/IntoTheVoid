// Decompiled with JetBrains decompiler
// Type: RandomFloat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class RandomFloat : 
  IGetRandom,
  IDynamicParams<IGetRandom>,
  IDynamicReference,
  IDynamicCopy<IGetRandom>,
  IReference,
  IDynamicEditorInit
{
  public SharedPFloat RangeMax;
  public SharedPFloat RangeMin;
  public SharedPFloat Result;

  public void EditorInit()
  {
    this.RangeMax = SharedPFloat.Acquire();
    this.RangeMin = SharedPFloat.Acquire();
    this.Result = SharedPFloat.Acquire();
  }

  public void SafeSetReferenceID(int uid)
  {
    this.RangeMax?.SafeSetReferenceID(uid);
    this.RangeMin?.SafeSetReferenceID(uid);
    this.Result?.SafeSetReferenceID(uid);
  }

  public IGetRandom Copy()
  {
    RandomFloat randomFloat = ReferencePool.Acquire<RandomFloat>();
    randomFloat.RangeMax = this.RangeMax?.Copy();
    randomFloat.RangeMin = this.RangeMin?.Copy();
    randomFloat.Result = this.Result?.Copy();
    return (IGetRandom) randomFloat;
  }

  public void Clear()
  {
    SharedPFloat rangeMax = this.RangeMax;
    if (rangeMax != null)
      ((IReference) rangeMax).Release();
    SharedPFloat rangeMin = this.RangeMin;
    if (rangeMin != null)
      ((IReference) rangeMin).Release();
    SharedPFloat result = this.Result;
    if (result == null)
      return;
    ((IReference) result).Release();
  }

  public void Random(AnimationCurve mControlCurve, int count)
  {
    float num1 = this.RangeMax.Value;
    float num2 = this.RangeMin.Value;
    Dictionary<int, int> dictionary = IDictionaryPool<int, int>.Get();
    float time = 0.0f;
    float num3 = 1f / (float) count;
    for (int index = 0; index < count; ++index)
    {
      int key = (int) ((double) time * 100.0);
      int num4 = (int) ((double) mControlCurve.Evaluate(time) * 100.0);
      dictionary[key] = num4;
      time += num3;
    }
    this.Result?.SetValue((float) WeightedRandomUltraFast.GetInt(dictionary) / 100f * (num1 - num2) + num2);
    IDictionaryPool<int, int>.Release(dictionary);
  }
}
