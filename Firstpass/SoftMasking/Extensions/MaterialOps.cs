// Decompiled with JetBrains decompiler
// Type: SoftMasking.Extensions.MaterialOps
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace SoftMasking.Extensions;

public static class MaterialOps
{
  public static bool SupportsSoftMask(this Material mat) => mat.HasProperty("_SoftMask");

  public static bool HasDefaultUIShader(this Material mat)
  {
    return (Object) mat.shader == (Object) Canvas.GetDefaultCanvasMaterial().shader;
  }

  public static bool HasDefaultETC1UIShader(this Material mat)
  {
    return (Object) mat.shader == (Object) Canvas.GetETC1SupportedCanvasMaterial().shader;
  }

  public static void EnableKeyword(this Material mat, string keyword, bool enabled)
  {
    if (enabled)
      mat.EnableKeyword(keyword);
    else
      mat.DisableKeyword(keyword);
  }
}
