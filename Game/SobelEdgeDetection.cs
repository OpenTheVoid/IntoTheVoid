// Decompiled with JetBrains decompiler
// Type: SobelEdgeDetection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class SobelEdgeDetection
{
  private float _alphaThreshold;
  private float _grayscaleThreshold;
  public static int[,] sobelRectGx = new int[3, 3]
  {
    {
      -1,
      0,
      1
    },
    {
      -2,
      0,
      2
    },
    {
      -1,
      0,
      1
    }
  };
  public static int[,] sobelRectGy = new int[3, 3]
  {
    {
      -1,
      -2,
      -1
    },
    {
      0,
      0,
      0
    },
    {
      1,
      2,
      1
    }
  };
  private Texture2D _sourceTexture;

  public Texture2D Detect(Texture2D sourceTexture, float alphaThreshold = 0.9f, float grayscaleThreshold = 0.01f)
  {
    this._sourceTexture = sourceTexture;
    this._alphaThreshold = alphaThreshold;
    this._grayscaleThreshold = grayscaleThreshold;
    Texture2D texture2D = new Texture2D(sourceTexture.width, sourceTexture.height, TextureFormat.ARGB32, false);
    for (int x = 0; x < sourceTexture.width; ++x)
    {
      for (int y = 0; y < sourceTexture.height; ++y)
      {
        Color color1 = (float) SobelEdgeDetection.sobelRectGx[0, 0] * this.GetBlackOrWhitePixel(x - 1, y - 1) + (float) SobelEdgeDetection.sobelRectGx[0, 1] * this.GetBlackOrWhitePixel(x, y - 1) + (float) SobelEdgeDetection.sobelRectGx[0, 2] * this.GetBlackOrWhitePixel(x + 1, y - 1) + (float) SobelEdgeDetection.sobelRectGx[1, 0] * this.GetBlackOrWhitePixel(x - 1, y) + (float) SobelEdgeDetection.sobelRectGx[1, 1] * this.GetBlackOrWhitePixel(x, y) + (float) SobelEdgeDetection.sobelRectGx[1, 2] * this.GetBlackOrWhitePixel(x + 1, y) + (float) SobelEdgeDetection.sobelRectGx[2, 0] * this.GetBlackOrWhitePixel(x - 1, y + 1) + (float) SobelEdgeDetection.sobelRectGx[2, 1] * this.GetBlackOrWhitePixel(x, y + 1) + (float) SobelEdgeDetection.sobelRectGx[2, 2] * this.GetBlackOrWhitePixel(x + 1, y + 1);
        Color color2 = (float) SobelEdgeDetection.sobelRectGy[0, 0] * this.GetBlackOrWhitePixel(x - 1, y - 1) + (float) SobelEdgeDetection.sobelRectGy[0, 1] * this.GetBlackOrWhitePixel(x, y - 1) + (float) SobelEdgeDetection.sobelRectGy[0, 2] * this.GetBlackOrWhitePixel(x + 1, y - 1) + (float) SobelEdgeDetection.sobelRectGy[1, 0] * this.GetBlackOrWhitePixel(x - 1, y) + (float) SobelEdgeDetection.sobelRectGy[1, 1] * this.GetBlackOrWhitePixel(x, y) + (float) SobelEdgeDetection.sobelRectGy[1, 2] * this.GetBlackOrWhitePixel(x + 1, y) + (float) SobelEdgeDetection.sobelRectGy[2, 0] * this.GetBlackOrWhitePixel(x - 1, y + 1) + (float) SobelEdgeDetection.sobelRectGy[2, 1] * this.GetBlackOrWhitePixel(x, y + 1) + (float) SobelEdgeDetection.sobelRectGy[2, 2] * this.GetBlackOrWhitePixel(x + 1, y + 1);
        if ((double) this.GetPixel(x, y).a >= (double) this._alphaThreshold)
        {
          if ((double) color1.grayscale * (double) color1.grayscale + (double) color2.grayscale * (double) color2.grayscale > (double) this._grayscaleThreshold)
            texture2D.SetPixel(x, y, Color.red);
          else
            texture2D.SetPixel(x, y, Color.clear);
          if ((x == 0 || x == sourceTexture.width - 1 || y == 0 || y == sourceTexture.height - 1) && (double) this.GetPixel(x, y).a >= (double) this._alphaThreshold)
            texture2D.SetPixel(x, y, Color.red);
        }
        else
          texture2D.SetPixel(x, y, Color.clear);
      }
    }
    texture2D.Apply();
    return texture2D;
  }

  public Color GetBlackOrWhitePixel(int x, int y)
  {
    return (double) this.GetPixel(x, y).a >= (double) this._alphaThreshold ? Color.white : Color.black;
  }

  public Color GetPixel(int x, int y) => this._sourceTexture.GetPixel(x, y);

  public double GetGray(Color c)
  {
    return 0.299 * (double) c.r + 0.587 * (double) c.g + 0.114 * (double) c.b;
  }
}
