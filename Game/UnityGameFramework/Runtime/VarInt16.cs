// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarInt16
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarInt16 : Variable<short>
{
  public static implicit operator VarInt16(short value)
  {
    VarInt16 varInt16 = ReferencePool.Acquire<VarInt16>();
    varInt16.Value = value;
    return varInt16;
  }

  public static implicit operator short(VarInt16 value) => value.Value;
}
