// Decompiled with JetBrains decompiler
// Type: ME_ColorHelper
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
public static class ME_ColorHelper
{
  private const float TOLERANCE = 0.0001f;
  private static string[] colorProperties = new string[10]
  {
    "_TintColor",
    "_Color",
    "_EmissionColor",
    "_BorderColor",
    "_ReflectColor",
    "_RimColor",
    "_MainColor",
    "_CoreColor",
    "_FresnelColor",
    "_CutoutColor"
  };

  public static ME_ColorHelper.HSBColor ColorToHSV(Color color)
  {
    ME_ColorHelper.HSBColor hsv = new ME_ColorHelper.HSBColor(0.0f, 0.0f, 0.0f, color.a);
    float r = color.r;
    float g = color.g;
    float b = color.b;
    float num1 = Mathf.Max(r, Mathf.Max(g, b));
    if ((double) num1 <= 0.0)
      return hsv;
    float num2 = Mathf.Min(r, Mathf.Min(g, b));
    float num3 = num1 - num2;
    if ((double) num1 > (double) num2)
    {
      hsv.H = (double) Math.Abs(g - num1) >= 9.9999997473787516E-05 ? ((double) Math.Abs(b - num1) >= 9.9999997473787516E-05 ? ((double) b <= (double) g ? (float) (((double) g - (double) b) / (double) num3 * 60.0) : (float) (((double) g - (double) b) / (double) num3 * 60.0 + 360.0)) : (float) (((double) r - (double) g) / (double) num3 * 60.0 + 240.0)) : (float) (((double) b - (double) r) / (double) num3 * 60.0 + 120.0);
      if ((double) hsv.H < 0.0)
        hsv.H += 360f;
    }
    else
      hsv.H = 0.0f;
    hsv.H *= 1f / 360f;
    hsv.S = (float) ((double) num3 / (double) num1 * 1.0);
    hsv.B = num1;
    return hsv;
  }

  public static Color HSVToColor(ME_ColorHelper.HSBColor hsbColor)
  {
    float num1 = hsbColor.B;
    float num2 = hsbColor.B;
    float num3 = hsbColor.B;
    if ((double) Math.Abs(hsbColor.S) > 9.9999997473787516E-05)
    {
      float b = hsbColor.B;
      float num4 = hsbColor.B * hsbColor.S;
      float num5 = hsbColor.B - num4;
      float num6 = hsbColor.H * 360f;
      if ((double) num6 < 60.0)
      {
        num1 = b;
        num2 = (float) ((double) num6 * (double) num4 / 60.0) + num5;
        num3 = num5;
      }
      else if ((double) num6 < 120.0)
      {
        num1 = (float) (-((double) num6 - 120.0) * (double) num4 / 60.0) + num5;
        num2 = b;
        num3 = num5;
      }
      else if ((double) num6 < 180.0)
      {
        num1 = num5;
        num2 = b;
        num3 = (float) (((double) num6 - 120.0) * (double) num4 / 60.0) + num5;
      }
      else if ((double) num6 < 240.0)
      {
        num1 = num5;
        num2 = (float) (-((double) num6 - 240.0) * (double) num4 / 60.0) + num5;
        num3 = b;
      }
      else if ((double) num6 < 300.0)
      {
        num1 = (float) (((double) num6 - 240.0) * (double) num4 / 60.0) + num5;
        num2 = num5;
        num3 = b;
      }
      else if ((double) num6 <= 360.0)
      {
        num1 = b;
        num2 = num5;
        num3 = (float) (-((double) num6 - 360.0) * (double) num4 / 60.0) + num5;
      }
      else
      {
        num1 = 0.0f;
        num2 = 0.0f;
        num3 = 0.0f;
      }
    }
    return new Color(Mathf.Clamp01(num1), Mathf.Clamp01(num2), Mathf.Clamp01(num3), hsbColor.A);
  }

  public static Color ConvertRGBColorByHUE(Color rgbColor, float hue)
  {
    float num = ME_ColorHelper.ColorToHSV(rgbColor).B;
    if ((double) num < 9.9999997473787516E-05)
      num = 0.0001f;
    return (ME_ColorHelper.HSVToColor(ME_ColorHelper.ColorToHSV(rgbColor / num) with
    {
      H = hue
    }) * num) with
    {
      a = rgbColor.a
    };
  }

  public static void ChangeObjectColorByHUE(GameObject go, float hue)
  {
    foreach (Renderer componentsInChild in go.GetComponentsInChildren<Renderer>(true))
    {
      Material[] materialArray = Application.isPlaying ? componentsInChild.materials : componentsInChild.sharedMaterials;
      if (materialArray.Length != 0)
      {
        foreach (string colorProperty in ME_ColorHelper.colorProperties)
        {
          foreach (Material mat in materialArray)
          {
            if ((UnityEngine.Object) mat != (UnityEngine.Object) null && mat.HasProperty(colorProperty))
              ME_ColorHelper.setMatHUEColor(mat, colorProperty, hue);
          }
        }
      }
    }
    foreach (ParticleSystemRenderer componentsInChild in go.GetComponentsInChildren<ParticleSystemRenderer>(true))
    {
      Material trailMaterial = componentsInChild.trailMaterial;
      if (!((UnityEngine.Object) trailMaterial == (UnityEngine.Object) null))
      {
        Material material = new Material(trailMaterial);
        material.name = trailMaterial.name + " (Instance)";
        Material mat = material;
        componentsInChild.trailMaterial = mat;
        foreach (string colorProperty in ME_ColorHelper.colorProperties)
        {
          if ((UnityEngine.Object) mat != (UnityEngine.Object) null && mat.HasProperty(colorProperty))
            ME_ColorHelper.setMatHUEColor(mat, colorProperty, hue);
        }
      }
    }
    foreach (SkinnedMeshRenderer componentsInChild in go.GetComponentsInChildren<SkinnedMeshRenderer>(true))
    {
      Material[] materialArray = Application.isPlaying ? componentsInChild.materials : componentsInChild.sharedMaterials;
      if (materialArray.Length != 0)
      {
        foreach (string colorProperty in ME_ColorHelper.colorProperties)
        {
          foreach (Material mat in materialArray)
          {
            if ((UnityEngine.Object) mat != (UnityEngine.Object) null && mat.HasProperty(colorProperty))
              ME_ColorHelper.setMatHUEColor(mat, colorProperty, hue);
          }
        }
      }
    }
    foreach (Projector componentsInChild in go.GetComponentsInChildren<Projector>(true))
    {
      if (!componentsInChild.material.name.EndsWith("(Instance)"))
      {
        Projector projector = componentsInChild;
        Material material = new Material(componentsInChild.material);
        material.name = componentsInChild.material.name + " (Instance)";
        projector.material = material;
      }
      Material material1 = componentsInChild.material;
      if (!((UnityEngine.Object) material1 == (UnityEngine.Object) null))
      {
        foreach (string colorProperty in ME_ColorHelper.colorProperties)
        {
          if ((UnityEngine.Object) material1 != (UnityEngine.Object) null && material1.HasProperty(colorProperty))
            componentsInChild.material = ME_ColorHelper.setMatHUEColor(material1, colorProperty, hue);
        }
      }
    }
    foreach (Light componentsInChild in go.GetComponentsInChildren<Light>(true))
    {
      ME_ColorHelper.HSBColor hsv = ME_ColorHelper.ColorToHSV(componentsInChild.color) with
      {
        H = hue
      };
      componentsInChild.color = ME_ColorHelper.HSVToColor(hsv);
    }
    foreach (ParticleSystem componentsInChild in go.GetComponentsInChildren<ParticleSystem>(true))
    {
      ParticleSystem.MainModule main1 = componentsInChild.main;
      ParticleSystem.MainModule main2 = componentsInChild.main;
      ParticleSystem.MinMaxGradient minMaxGradient = main2.startColor;
      ME_ColorHelper.HSBColor hsv = ME_ColorHelper.ColorToHSV((minMaxGradient).color) with
      {
        H = hue
      };
      (main1).startColor = (ME_ColorHelper.HSVToColor(hsv));
      ParticleSystem.ColorOverLifetimeModule colorOverLifetime = componentsInChild.colorOverLifetime;
      ParticleSystem.MinMaxGradient color = (colorOverLifetime).color;
      minMaxGradient = (colorOverLifetime).color;
      Gradient gradient = (minMaxGradient).gradient;
      minMaxGradient = (colorOverLifetime).color;
      GradientColorKey[] colorKeys = (minMaxGradient).gradient.colorKeys;
      hsv = ME_ColorHelper.ColorToHSV(colorKeys[0].color);
      float num = Math.Abs(ME_ColorHelper.ColorToHSV(colorKeys[1].color).H - hsv.H);
      hsv.H = hue;
      colorKeys[0].color = ME_ColorHelper.HSVToColor(hsv);
      for (int index = 1; index < colorKeys.Length; ++index)
      {
        hsv = ME_ColorHelper.ColorToHSV(colorKeys[index].color);
        hsv.H = Mathf.Repeat(hsv.H + num, 1f);
        colorKeys[index].color = ME_ColorHelper.HSVToColor(hsv);
      }
      gradient.colorKeys = colorKeys;
      (color).gradient = gradient;
      (colorOverLifetime).color = color;
    }
  }

  private static Material setMatHUEColor(Material mat, string name, float hueColor)
  {
    Color color = ME_ColorHelper.ConvertRGBColorByHUE(mat.GetColor(name), hueColor);
    mat.SetColor(name, color);
    return mat;
  }

  private static Material setMatAlphaColor(Material mat, string name, float alpha)
  {
    Color color = mat.GetColor(name) with { a = alpha };
    mat.SetColor(name, color);
    return mat;
  }

  public struct HSBColor(float h, float s, float b, float a)
  {
    public float H = h;
    public float S = s;
    public float B = b;
    public float A = a;
  }
}
