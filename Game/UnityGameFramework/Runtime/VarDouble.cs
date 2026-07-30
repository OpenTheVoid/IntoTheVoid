// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarDouble
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarDouble : Variable<double>
{
  public static implicit operator VarDouble(double value)
  {
    VarDouble varDouble = ReferencePool.Acquire<VarDouble>();
    varDouble.Value = value;
    return varDouble;
  }

  public static implicit operator double(VarDouble value) => value.Value;
}
