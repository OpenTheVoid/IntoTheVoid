// Decompiled with JetBrains decompiler
// Type: UnityEngine.Rendering.Universal.MobileLutUrp
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace UnityEngine.Rendering.Universal;

public class MobileLutUrp : ScriptableRendererFeature
{
  public MobileLutUrp.MobileLutSettings settings = new MobileLutUrp.MobileLutSettings();
  private MobileLutUrpPass mobileLutUrpPass;

  public override void Create()
  {
    this.mobileLutUrpPass = new MobileLutUrpPass(this.settings.Event, this.settings.blitMaterial, this.settings.SourceLut, this.settings.LutAmount, this.settings.lutDimension, this.name);
  }

  public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
  {
    this.mobileLutUrpPass.Setup(renderer.cameraColorTarget);
    renderer.EnqueuePass((ScriptableRenderPass) this.mobileLutUrpPass);
  }

  [Serializable]
  public class MobileLutSettings
  {
    public RenderPassEvent Event = RenderPassEvent.AfterRenderingTransparents;
    public Material blitMaterial;
    [Range(2f, 3f)]
    public int lutDimension = 2;
    [Range(0.0f, 1f)]
    public float LutAmount = 1f;
    public Texture2D SourceLut;
  }
}
