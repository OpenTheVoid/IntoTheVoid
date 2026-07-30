// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarSByte
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarSByte : Variable<sbyte>
{
  public static implicit operator VarSByte(sbyte value)
  {
    VarSByte varSbyte = ReferencePool.Acquire<VarSByte>();
    varSbyte.Value = value;
    return varSbyte;
  }

  public static implicit operator sbyte(VarSByte value) => value.Value;
}
