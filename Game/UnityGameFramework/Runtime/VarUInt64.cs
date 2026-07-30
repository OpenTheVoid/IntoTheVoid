// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarUInt64
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarUInt64 : Variable<ulong>
{
  public static implicit operator VarUInt64(ulong value)
  {
    VarUInt64 varUint64 = ReferencePool.Acquire<VarUInt64>();
    varUint64.Value = value;
    return varUint64;
  }

  public static implicit operator ulong(VarUInt64 value) => value.Value;
}
