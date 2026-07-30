// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarByteArray
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarByteArray : Variable<byte[]>
{
  public static implicit operator VarByteArray(byte[] value)
  {
    VarByteArray varByteArray = ReferencePool.Acquire<VarByteArray>();
    varByteArray.Value = value;
    return varByteArray;
  }

  public static implicit operator byte[](VarByteArray value) => value.Value;
}
