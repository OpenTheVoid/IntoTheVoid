// Decompiled with JetBrains decompiler
// Type: UnityEngine.Rendering.Universal.MobileLutUrpPass
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace UnityEngine.Rendering.Universal;

internal class MobileLutUrpPass : ScriptableRenderPass
{
  public Material material;
  private Texture2D previous;
  private Texture2D current;
  private Texture2D converted2D;
  private Texture3D converted3D;
  private readonly string tag;
  private int previousLutDimension;
  private readonly int isLinear;
  private readonly float lutAmount;
  private readonly int lutDimension;
  private static readonly int lutTexture2DString = Shader.PropertyToID("_LutTex2D");
  private static readonly int lutTexture3DString = Shader.PropertyToID("_LutTex3D");
  private static readonly int lutAmountString = Shader.PropertyToID("_LutAmount");
  private static readonly int tempCopyString = Shader.PropertyToID("_TempCopy");
  private RenderTargetIdentifier source;
  private RenderTargetIdentifier tempCopy = new RenderTargetIdentifier(MobileLutUrpPass.tempCopyString);

  public MobileLutUrpPass(
    RenderPassEvent renderPassEvent,
    Material material,
    Texture2D texture,
    float lutAmount,
    int lutDimension,
    string tag)
  {
    this.previousLutDimension = this.lutDimension;
    this.isLinear = QualitySettings.activeColorSpace == ColorSpace.Linear ? 1 : 0;
    this.renderPassEvent = renderPassEvent;
    this.tag = tag;
    this.material = material;
    this.lutAmount = lutAmount;
    this.lutDimension = lutDimension;
    this.current = texture;
  }

  public void Setup(RenderTargetIdentifier source) => this.source = source;

  public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
  {
    CommandBuffer commandBuffer = CommandBufferPool.Get(this.tag);
    RenderTextureDescriptor targetDescriptor = renderingData.cameraData.cameraTargetDescriptor with
    {
      depthBufferBits = 0
    };
    this.isConverted();
    commandBuffer.GetTemporaryRT(MobileLutUrpPass.tempCopyString, targetDescriptor, FilterMode.Bilinear);
    commandBuffer.CopyTexture(this.source, this.tempCopy);
    this.material.SetFloat(MobileLutUrpPass.lutAmountString, this.lutAmount);
    if (this.lutDimension == 2)
      this.material.SetTexture(MobileLutUrpPass.lutTexture2DString, (Texture) this.converted2D);
    else
      this.material.SetTexture(MobileLutUrpPass.lutTexture3DString, (Texture) this.converted3D);
    commandBuffer.Blit(this.tempCopy, this.source, this.material, 2 * (this.lutDimension - 2) + this.isLinear);
    context.ExecuteCommandBuffer(commandBuffer);
    CommandBufferPool.Release(commandBuffer);
  }

  public override void FrameCleanup(CommandBuffer cmd)
  {
    cmd.ReleaseTemporaryRT(MobileLutUrpPass.tempCopyString);
  }

  private void isConverted()
  {
    if (this.previousLutDimension != this.lutDimension)
    {
      this.previousLutDimension = this.lutDimension;
      this.Convert(this.current);
    }
    else
    {
      if (!((Object) this.current != (Object) this.previous))
        return;
      this.previous = this.current;
      this.Convert(this.current);
    }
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
    Texture2D texture2D = new Texture2D(256 /*0x0100*/, 256 /*0x0100*/, TextureFormat.ARGB32, false);
    texture2D.hideFlags = HideFlags.HideAndDontSave;
    texture2D.wrapMode = TextureWrapMode.Clamp;
    this.converted2D = texture2D;
    this.converted2D.SetPixels(colors);
    this.converted2D.Apply();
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
    Texture3D texture3D = new Texture3D(16 /*0x10*/, 16 /*0x10*/, 16 /*0x10*/, TextureFormat.ARGB32, false);
    texture3D.hideFlags = HideFlags.HideAndDontSave;
    texture3D.wrapMode = TextureWrapMode.Clamp;
    this.converted3D = texture3D;
    this.converted3D.SetPixels(colors);
    this.converted3D.Apply();
  }

  private void Convert(Texture2D source)
  {
    if (this.lutDimension == 2)
      this.Convert2D(source);
    else
      this.Convert3D(source);
  }
}
