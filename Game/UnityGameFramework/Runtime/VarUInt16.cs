// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarUInt16
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarUInt16 : Variable<ushort>
{
  public static implicit operator VarUInt16(ushort value)
  {
    VarUInt16 varUint16 = ReferencePool.Acquire<VarUInt16>();
    varUint16.Value = value;
    return varUint16;
  }

  public static implicit operator ushort(VarUInt16 value) => value.Value;
}
