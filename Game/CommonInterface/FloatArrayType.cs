// Decompiled with JetBrains decompiler
// Type: CommonInterface.FloatArrayType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Pool;
using TPS.RunTime;

#nullable disable
namespace CommonInterface;

public class FloatArrayType : 
  ISharedFloatType,
  IDynamicReference,
  IDynamicCopy<ISharedFloatType>,
  IReference
{
  public SharedPFloatArray2 array;

  public void SafeSetReferenceID(int uid) => this.array?.SafeSetReferenceID(uid);

  public ISharedFloatType Copy()
  {
    FloatArrayType floatArrayType = ReferencePool.Acquire<FloatArrayType>();
    floatArrayType.array = this.array?.Copy();
    return (ISharedFloatType) floatArrayType;
  }

  public void Clear()
  {
    SharedPFloatArray2 array = this.array;
    if (array == null)
      return;
    ((IReference) array).Release();
  }

  public float[] GetValue() => this.array?.GetValue();

  public int GetValue(ref float[] result)
  {
    if (this.array == null || this.array.Value == null)
      return 0;
    int length = this.array.Value.Length;
    if (result == null)
      result = GameFramework.Pool.ArrayPool<float>.Shared.Rent(length);
    for (int index = 0; index < length; ++index)
      result[index] = this.array.Value[index];
    return length;
  }

  public void SetValue(float[] val) => this.array?.SetValue(val);
}
