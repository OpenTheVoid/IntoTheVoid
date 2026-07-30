// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.Optimizers_EditorHelperMethods
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

public static class Optimizers_EditorHelperMethods
{
  public static readonly Color[] lODColors = new Color[8]
  {
    new Color(0.2231376f, 0.8011768f, 0.1619608f, 1f),
    new Color(0.2070592f, 0.6333336f, 0.7556864f, 1f),
    new Color(0.159216f, 0.5578432f, 0.3435296f, 1f),
    new Color(0.1333336f, 0.4f, 0.7982352f, 1f),
    new Color(0.3827448f, 0.2886272f, 0.5239216f, 1f),
    new Color(0.8f, 0.4423528f, 0.0f, 1f),
    new Color(0.4886272f, 0.1078432f, 0.80196f, 1f),
    new Color(0.7749016f, 0.6368624f, 0.0250984f, 1f)
  };
  public static readonly Color culledLODColor = new Color(0.38f, 0.43f, 0.25f, 1f);
  public static readonly Color hiddenLODColor = new Color(0.38f, 0.43f, 0.25f, 0.8f);

  public static bool CanDrawErrorMessage() => false;

  public static void DisplayError(string title, string message, string buttonText)
  {
  }

  public static Color GetLODColor(
    int index,
    int count,
    float multiply = 1f,
    float saturation = 1f,
    float value = 1f,
    float multiplyHiddenCull = 1f)
  {
    Color rgbColor = index != count ? (index != count + 1 ? Optimizers_EditorHelperMethods.lODColors[index] : Optimizers_EditorHelperMethods.hiddenLODColor) : Optimizers_EditorHelperMethods.culledLODColor;
    if ((double) multiply != 1.0)
      rgbColor *= Color.white * multiply;
    if ((double) multiplyHiddenCull != 1.0 && (index == count || index == count + 1))
      rgbColor *= Color.white * multiplyHiddenCull;
    if ((double) saturation != 1.0 || (double) value != 1.0)
    {
      float H;
      float S;
      float V;
      Color.RGBToHSV(rgbColor, out H, out S, out V);
      rgbColor = Color.HSVToRGB(H, S * saturation, V * value);
    }
    return rgbColor;
  }
}
