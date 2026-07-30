// Decompiled with JetBrains decompiler
// Type: FPD_SuffixAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class FPD_SuffixAttribute : PropertyAttribute
{
  public readonly float Min;
  public readonly float Max;
  public readonly FPD_SuffixAttribute.SuffixMode Mode;
  public readonly string Suffix;
  public readonly bool editableValue;

  public FPD_SuffixAttribute(
    float min,
    float max,
    FPD_SuffixAttribute.SuffixMode mode = FPD_SuffixAttribute.SuffixMode.From0to100,
    string suffix = "%",
    bool editable = true)
  {
    this.Min = min;
    this.Max = max;
    this.Mode = mode;
    this.Suffix = suffix;
    this.editableValue = editable;
  }

  public enum SuffixMode
  {
    From0to100,
    PercentageUnclamped,
    FromMinToMax,
    FromMinToMaxRounded,
  }
}
