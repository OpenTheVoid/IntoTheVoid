// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarSingle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarSingle : Variable<float>
{
  public static implicit operator VarSingle(float value)
  {
    VarSingle varSingle = ReferencePool.Acquire<VarSingle>();
    varSingle.Value = value;
    return varSingle;
  }

  public static implicit operator float(VarSingle value) => value.Value;
}
