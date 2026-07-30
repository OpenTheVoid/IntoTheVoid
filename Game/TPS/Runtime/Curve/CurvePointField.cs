// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Curve.CurvePointField
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime.Curve;

public struct CurvePointField : IEquatable<CurvePointField>
{
  private TypeEnum type;
  private int hashCode;

  public TypeEnum Type => this.type;

  public int HashCode
  {
    get => this.hashCode;
    set
    {
      if (value == this.hashCode)
        return;
      this.hashCode = value;
    }
  }

  public bool Equals(CurvePointField other)
  {
    return this.type == other.type && this.hashCode == other.hashCode;
  }

  public override int GetHashCode() => (int) this.type * 397 ^ this.hashCode;
}
