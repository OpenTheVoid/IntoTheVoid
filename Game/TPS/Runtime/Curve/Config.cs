// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Curve.Config
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Curve;

public struct Config
{
  public byte bInited;
  public Fields Fields;
  public int Parts;
  public byte UsePointPositionsToCalcTangents;
  public byte OptimizeStraightLines;
  public float Tolerance;

  public void Reset()
  {
    this.Fields = Fields.Position;
    this.Parts = 30;
    this.Tolerance = 0.2f;
  }

  public byte Equals(Config other)
  {
    return this.Fields != other.Fields || this.Parts != other.Parts || (int) this.UsePointPositionsToCalcTangents != (int) other.UsePointPositionsToCalcTangents || (int) this.OptimizeStraightLines != (int) other.OptimizeStraightLines ? (byte) 0 : (byte) 1;
  }
}
