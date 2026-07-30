// Decompiled with JetBrains decompiler
// Type: RandomVector3
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class RandomVector3 : 
  IGetRandom,
  IDynamicParams<IGetRandom>,
  IDynamicReference,
  IDynamicCopy<IGetRandom>,
  IReference,
  IDynamicEditorInit
{
  public SharedPVector3 RangeMax;
  public SharedPVector3 RangeMin;
  public SharedPVector3 Result;

  public void EditorInit()
  {
    this.RangeMax = SharedPVector3.Acquire();
    this.RangeMin = SharedPVector3.Acquire();
    this.Result = SharedPVector3.Acquire();
  }

  public void SafeSetReferenceID(int uid)
  {
    this.RangeMax?.SafeSetReferenceID(uid);
    this.RangeMin?.SafeSetReferenceID(uid);
    this.Result?.SafeSetReferenceID(uid);
  }

  public IGetRandom Copy()
  {
    RandomVector3 randomVector3 = ReferencePool.Acquire<RandomVector3>();
    randomVector3.RangeMax = this.RangeMax?.Copy();
    randomVector3.RangeMin = this.RangeMin?.Copy();
    randomVector3.Result = this.Result?.Copy();
    return (IGetRandom) randomVector3;
  }

  public void Clear()
  {
    SharedPVector3 rangeMax = this.RangeMax;
    if (rangeMax != null)
      ((IReference) rangeMax).Release();
    SharedPVector3 rangeMin = this.RangeMin;
    if (rangeMin != null)
      ((IReference) rangeMin).Release();
    SharedPVector3 result = this.Result;
    if (result == null)
      return;
    ((IReference) result).Release();
  }

  public void Random(AnimationCurve mControlCurve, int count)
  {
    Vector3 vector3_1 = this.RangeMax.Value;
    Vector3 vector3_2 = this.RangeMin.Value;
    Dictionary<int, int> dictionary = IDictionaryPool<int, int>.Get();
    float num1 = 1f / (float) count;
    float time = 0.0f;
    for (int index = 0; index < count; ++index)
    {
      int key = (int) ((double) time * 100.0);
      int num2 = (int) ((double) mControlCurve.Evaluate(time) * 100.0);
      dictionary.Add(key, num2);
      time += num1;
    }
    int num3 = WeightedRandomUltraFast.GetInt(dictionary);
    int num4 = WeightedRandomUltraFast.GetInt(dictionary);
    int num5 = WeightedRandomUltraFast.GetInt(dictionary);
    float num6 = (float) num3 / 100f;
    float num7 = (float) num4 / 100f;
    float num8 = (float) num5 / 100f;
    Vector3 vector3_3 = vector3_1 - vector3_2;
    vector3_3 = new Vector3(vector3_3.x * num6, vector3_3.y * num7, vector3_3.z * num8);
    this.Result?.SetValue(vector3_3 + vector3_2);
    IDictionaryPool<int, int>.Release(dictionary);
  }
}
