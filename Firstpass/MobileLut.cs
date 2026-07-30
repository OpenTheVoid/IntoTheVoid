// Decompiled with JetBrains decompiler
// Type: MobileLut
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
[ExecuteInEditMode]
public class MobileLut : MonoBehaviour
{
  [Range(2f, 3f)]
  public int lutDimension = 2;
  [Range(0.0f, 1f)]
  public float lutAmount = 1f;
  public Texture2D source;
  private static readonly int lutTexture2dString = Shader.PropertyToID("_LutTex2D");
  private static readonly int lutTexture3dString = Shader.PropertyToID("_LutTex3D");
  private static readonly int lutAmountString = Shader.PropertyToID("_LutAmount");
  public Material material;
  private int previousLutDimension;
  private Texture2D previous;
  private Texture2D converted2D;
  private Texture3D converted3D;

  private void Start() => this.previousLutDimension = this.lutDimension;

  public void Update()
  {
    if (this.previousLutDimension != this.lutDimension)
    {
      this.previousLutDimension = this.lutDimension;
      this.Convert(this.source);
    }
    else
    {
      if (!((Object) this.source != (Object) this.previous))
        return;
      this.previous = this.source;
      this.Convert(this.source);
    }
  }

  private void OnDestroy()
  {
    if ((Object) this.converted2D != (Object) null)
      Object.DestroyImmediate((Object) this.converted2D);
    this.converted2D = (Texture2D) null;
  }

  private void Convert2D(Texture2D temp2DTex)
  {
    Color[] pixels = temp2DTex.GetPixels();
    Color[] colors = new Color[65536 /*0x010000*/];
    for (int index1 = 0; index1 < 16 /*0x10*/; ++index1)
    {
      for (int index2 = 0; index2 < 16 /*0x10*/; ++index2)
      {
        for (int index3 = 0; index3 < 16 /*0x10*/; ++index3)
        {
          for (int index4 = 0; index4 < 16 /*0x10*/; ++index4)
          {
            double f = ((double) index1 + (double) index2 * 16.0) / 16.0;
            int num1 = Mathf.FloorToInt((float) f);
            int num2 = Mathf.Min(num1 + 1, 15);
            float t = (float) f - (float) num1;
            int num3 = index3 + (15 - index4) * 256 /*0x0100*/;
            Color a = pixels[num3 + num1 * 16 /*0x10*/];
            Color b = pixels[num3 + num2 * 16 /*0x10*/];
            colors[index3 + index1 * 16 /*0x10*/ + index4 * 256 /*0x0100*/ + index2 * 4096 /*0x1000*/] = Color.Lerp(a, b, t);
          }
        }
      }
    }
    if ((bool) (Object) this.converted2D)
      Object.DestroyImmediate((Object) this.converted2D);
    this.converted2D = new Texture2D(256 /*0x0100*/, 256 /*0x0100*/, TextureFormat.ARGB32, false);
    this.converted2D.SetPixels(colors);
    this.converted2D.Apply();
    this.converted2D.wrapMode = TextureWrapMode.Clamp;
  }

  private void Convert3D(Texture2D temp3DTex)
  {
    Color[] pixels = temp3DTex.GetPixels();
    Color[] colors = new Color[pixels.Length];
    for (int index1 = 0; index1 < 16 /*0x10*/; ++index1)
    {
      for (int index2 = 0; index2 < 16 /*0x10*/; ++index2)
      {
        for (int index3 = 0; index3 < 16 /*0x10*/; ++index3)
        {
          int num = 16 /*0x10*/ - index2 - 1;
          colors[index1 + index2 * 16 /*0x10*/ + index3 * 256 /*0x0100*/] = pixels[index3 * 16 /*0x10*/ + index1 + num * 256 /*0x0100*/];
        }
      }
    }
    if ((bool) (Object) this.converted3D)
      Object.DestroyImmediate((Object) this.converted3D);
    this.converted3D = new Texture3D(16 /*0x10*/, 16 /*0x10*/, 16 /*0x10*/, TextureFormat.ARGB32, false);
    this.converted3D.SetPixels(colors);
    this.converted3D.Apply();
    this.converted3D.wrapMode = TextureWrapMode.Clamp;
  }

  private void Convert(Texture2D source)
  {
    if (this.lutDimension == 2)
      this.Convert2D(source);
    else
      this.Convert3D(source);
  }

  private void OnRenderImage(RenderTexture source, RenderTexture destination)
  {
    if (this.lutDimension == 2 && (Object) this.converted2D == (Object) null || this.lutDimension == 3 && (Object) this.converted3D == (Object) null)
    {
      Graphics.Blit((Texture) source, destination);
    }
    else
    {
      this.material.SetFloat(MobileLut.lutAmountString, this.lutAmount);
      if (this.lutDimension == 2)
        this.material.SetTexture(MobileLut.lutTexture2dString, (Texture) this.converted2D);
      else
        this.material.SetTexture(MobileLut.lutTexture3dString, (Texture) this.converted3D);
      Graphics.Blit((Texture) source, destination, this.material, 2 * (this.lutDimension - 2) + (QualitySettings.activeColorSpace == ColorSpace.Linear ? 1 : 0));
    }
  }
}
