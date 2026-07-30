// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.RangeType`2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public abstract class RangeType<T, V> : IDynamicCopy<RangeType<T, V>>, IDynamicReference, IReference where T : SharedParams
{
  [SerializeField]
  protected T max;
  [SerializeField]
  protected T min;

  public abstract void SafeSetReferenceID(int uid);

  public abstract V RandomValue { get; }

  public abstract RangeType<T, V> Copy();

  public void Clear()
  {
    // ISSUE: variable of a boxed type
    var max = (object) this.max;
    if (max != null)
      ((IReference) (object) (T) max).Release();
    // ISSUE: variable of a boxed type
    var min = (object) this.min;
    if (min == null)
      return;
    ((IReference) (object) (T) min).Release();
  }
}
