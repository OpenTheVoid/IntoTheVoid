// Decompiled with JetBrains decompiler
// Type: CommonInterface.FloatType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Pool;
using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
namespace CommonInterface;

public class FloatType : 
  ISharedFloatType,
  IDynamicReference,
  IDynamicCopy<ISharedFloatType>,
  IReference
{
  public SharedPFloat value;

  public void SafeSetReferenceID(int uid) => this.value?.SafeSetReferenceID(uid);

  public ISharedFloatType Copy()
  {
    FloatType floatType = ReferencePool.Acquire<FloatType>();
    floatType.value = this.value?.Copy();
    return (ISharedFloatType) floatType;
  }

  public void Clear() => this.value?.Clear();

  public float[] GetValue()
  {
    if (this.value == null)
      return (float[]) null;
    return new float[1]{ this.value.GetValue() };
  }

  public int GetValue(ref float[] result)
  {
    if (result == null)
      result = GameFramework.Pool.ArrayPool<float>.Shared.Rent(1);
    result[0] = this.value.GetValue();
    return 1;
  }

  public void SetValue(float[] val)
  {
    if (LinqExtensions.IsNullOrEmpty<float>((IList<float>) val))
      return;
    this.value?.SetValue(val[0]);
  }
}
