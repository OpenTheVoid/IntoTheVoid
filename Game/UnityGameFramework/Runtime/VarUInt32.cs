// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarUInt32
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarUInt32 : Variable<uint>
{
  public static implicit operator VarUInt32(uint value)
  {
    VarUInt32 varUint32 = ReferencePool.Acquire<VarUInt32>();
    varUint32.Value = value;
    return varUint32;
  }

  public static implicit operator uint(VarUInt32 value) => value.Value;
}
