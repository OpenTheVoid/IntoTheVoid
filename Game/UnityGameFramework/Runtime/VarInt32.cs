// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarInt32
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarInt32 : Variable<int>
{
  public static implicit operator VarInt32(int value)
  {
    VarInt32 varInt32 = ReferencePool.Acquire<VarInt32>();
    varInt32.Value = value;
    return varInt32;
  }

  public static implicit operator int(VarInt32 value) => value.Value;
}
