// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Utility.ImageEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace CODEROR.Scripts.Utility;

public static class ImageEx
{
  public static void SetAlpha(this Graphic graphic, float alpha)
  {
    if ((Object) graphic == (Object) null)
      return;
    Color color = graphic.color with { a = alpha };
    graphic.color = color;
  }

  public static void SetAlpha(this Image[] list, float alpha)
  {
    if (list == null)
      return;
    foreach (Image image in list)
    {
      Color color = image.color with { a = alpha };
      image.color = color;
    }
  }
}
