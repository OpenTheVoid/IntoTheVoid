// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.Utils
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public class Utils
{
  public static Vector4 ComputePadding(Texture2D texture)
  {
    return Utils.ComputePadding(texture, new Rect(0.0f, 0.0f, (float) texture.width, (float) texture.height));
  }

  public static Vector4 ComputePadding(Texture2D texture, Rect rect)
  {
    Color32[] pixels32 = texture.GetPixels32();
    float num1 = 0.0f;
    float num2 = 0.0f;
    float num3 = 0.0f;
    float num4 = 0.0f;
    int width = texture.width;
    int xMin = (int) rect.xMin;
    int yMin = (int) rect.yMin;
    int num5 = (int) ((double) rect.xMax - 1.0);
    int num6 = (int) ((double) rect.yMax - 1.0);
    for (int x = xMin; x < num5; ++x)
    {
      if (Utils.HasVisibleVert(x, pixels32, rect, width))
      {
        num1 = (float) x;
        break;
      }
    }
    for (int index = xMin; index < num5; ++index)
    {
      if (Utils.HasVisibleVert(num5 - index - 1, pixels32, rect, width))
      {
        num2 = (float) index;
        break;
      }
    }
    for (int y = yMin; y < num6; ++y)
    {
      if (Utils.HasVisibleHoriz(y, pixels32, rect, width))
      {
        num4 = (float) y;
        break;
      }
    }
    for (int index = yMin; index < num6; ++index)
    {
      if (Utils.HasVisibleHoriz(num6 - index - 1, pixels32, rect, width))
      {
        num3 = (float) index;
        break;
      }
    }
    return new Vector4(Mathf.Max(0.0f, num1 - 2f), Mathf.Max(0.0f, num4 - 2f), Mathf.Max(0.0f, num2 - 2f), Mathf.Max(0.0f, num3 - 2f));
  }

  private static bool HasVisibleHoriz(int y, Color32[] colors, Rect rect, int stride)
  {
    return Utils.HasVisible((int) rect.xMin, y, (int) rect.xMax - 1, y, colors, stride);
  }

  private static bool HasVisibleVert(int x, Color32[] colors, Rect rect, int stride)
  {
    return Utils.HasVisible(x, (int) rect.yMin, x, (int) rect.yMax - 1, colors, stride);
  }

  private static bool HasVisible(
    int minX,
    int minY,
    int maxX,
    int maxY,
    Color32[] colors,
    int stride)
  {
    for (int y = minY; y <= maxY; ++y)
    {
      for (int x = minX; x <= maxX; ++x)
      {
        int index = Utils.Index(x, y, stride);
        if (index >= colors.Length)
        {
          Debug.LogError((object) $"out of range {index.ToString()}, size {colors.Length.ToString()}");
          return false;
        }
        if (colors[index].a != (byte) 0)
          return true;
      }
    }
    return false;
  }

  private static int Index(int x, int y, int w) => y * w + x;

  private void Start()
  {
  }

  private void Update()
  {
  }

  public class TextureReadable : IDisposable
  {
    private readonly bool isReadable;
    private readonly string assetPath;

    public TextureReadable(Texture texture) => this.DisplayError(texture);

    private void DisplayError(Texture texture)
    {
      Debug.LogError((object) $"Texture {texture?.ToString()} must be set as readable!");
    }

    public void Dispose()
    {
    }
  }
}
