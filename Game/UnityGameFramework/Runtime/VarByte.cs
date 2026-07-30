// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarByte
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarByte : Variable<byte>
{
  public static implicit operator VarByte(byte value)
  {
    VarByte varByte = ReferencePool.Acquire<VarByte>();
    varByte.Value = value;
    return varByte;
  }

  public static implicit operator byte(VarByte value) => value.Value;
}
