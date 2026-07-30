// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarInt64
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarInt64 : Variable<long>
{
  public static implicit operator VarInt64(long value)
  {
    VarInt64 varInt64 = ReferencePool.Acquire<VarInt64>();
    varInt64.Value = value;
    return varInt64;
  }

  public static implicit operator long(VarInt64 value) => value.Value;
}
