// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ColorPicker.HsvColor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions.ColorPicker;

public struct HsvColor(double h, double s, double v)
{
  public double H = h;
  public double S = s;
  public double V = v;

  public float NormalizedH
  {
    get => (float) this.H / 360f;
    set => this.H = (double) value * 360.0;
  }

  public float NormalizedS
  {
    get => (float) this.S;
    set => this.S = (double) value;
  }

  public float NormalizedV
  {
    get => (float) this.V;
    set => this.V = (double) value;
  }

  public override string ToString()
  {
    return $"{{{this.H.ToString("f2")},{this.S.ToString("f2")},{this.V.ToString("f2")}}}";
  }
}
