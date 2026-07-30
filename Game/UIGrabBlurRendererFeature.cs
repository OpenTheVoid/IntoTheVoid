// Decompiled with JetBrains decompiler
// Type: UIGrabBlurRendererFeature
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

#nullable disable
public class UIGrabBlurRendererFeature : ScriptableRendererFeature
{
  private static UIGrabBlurRendererFeature m_Instance;
  [SerializeField]
  public UIGrabBlurRendererFeature.Config config = new UIGrabBlurRendererFeature.Config();
  private UIGrabBlurRendererFeature.UIGrabScreenBlurPass grabScreenBlurPass;

  public static UIGrabBlurRendererFeature Instance => UIGrabBlurRendererFeature.m_Instance;

  public bool executeRenderer { get; set; }

  public override void Create()
  {
    UIGrabBlurRendererFeature.m_Instance = this;
    this.grabScreenBlurPass = new UIGrabBlurRendererFeature.UIGrabScreenBlurPass(this.config);
    this.grabScreenBlurPass.renderPassEvent = this.config.passEvent;
    this.SetActive(false);
  }

  public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
  {
    if (string.IsNullOrEmpty(this.config.cameraName) || !(this.config.cameraName == renderingData.cameraData.camera.name))
      return;
    this.grabScreenBlurPass.SetUpColorRT(renderer.cameraColorTarget);
    renderer.EnqueuePass((ScriptableRenderPass) this.grabScreenBlurPass);
  }

  [Serializable]
  public class Config
  {
    public RenderPassEvent passEvent = RenderPassEvent.AfterRenderingTransparents;
    public float blurAmount = 1f;
    public Material blurMat;
    public string cameraName;
    [Range(1f, 8f)]
    public int downsample = 2;
    [Range(2f, 4f)]
    public int loop = 2;
  }

  private class UIGrabScreenBlurPass : ScriptableRenderPass
  {
    private UIGrabBlurRendererFeature.Config config;
    private Material blurMat;
    private float blurAmount;
    private int loop;
    private int downsample;
    private Shader shader;
    private RenderPassEvent passEvent;
    private Camera camera;
    private RenderTextureDescriptor rtDesc;
    private RenderTargetIdentifier colorRT;
    private int blurRT1 = Shader.PropertyToID("_BlurRT1");
    private int blurRT2 = Shader.PropertyToID("_BlurRT2");
    private RenderTexture _renderTexture;

    public UIGrabScreenBlurPass(UIGrabBlurRendererFeature.Config config)
    {
      this.config = config;
      this.passEvent = config.passEvent;
      this.downsample = config.downsample;
      this.blurAmount = config.blurAmount;
      this.shader = Shader.Find("Blur/DualKawaseBlur");
      this.blurMat = CoreUtils.CreateEngineMaterial(this.shader);
      this.blurAmount = config.blurAmount;
      this.loop = config.loop;
    }

    public void SetUpColorRT(RenderTargetIdentifier rt) => this.colorRT = rt;

    public override void Configure(
      CommandBuffer cmd,
      RenderTextureDescriptor cameraTextureDescriptor)
    {
      this.rtDesc = cameraTextureDescriptor;
    }

    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
      CommandBuffer commandBuffer = CommandBufferPool.Get();
      using (new ProfilingScope(commandBuffer, this.profilingSampler))
      {
        this.rtDesc.width = Screen.width / this.downsample;
        this.rtDesc.height = Screen.height / this.downsample;
        commandBuffer.GetTemporaryRT(this.blurRT1, this.rtDesc, FilterMode.Bilinear);
        commandBuffer.GetTemporaryRT(this.blurRT2, this.rtDesc, FilterMode.Bilinear);
        commandBuffer.Blit(this.colorRT, (RenderTargetIdentifier) this.blurRT1, this.blurMat);
        commandBuffer.SetGlobalFloat("_BlurRange", this.blurAmount);
        for (int index = 0; index < this.loop; ++index)
        {
          commandBuffer.Blit((RenderTargetIdentifier) this.blurRT1, (RenderTargetIdentifier) this.blurRT2, this.blurMat, 0);
          commandBuffer.Blit((RenderTargetIdentifier) this.blurRT2, (RenderTargetIdentifier) this.blurRT1, this.blurMat, 1);
        }
        commandBuffer.SetGlobalTexture("_BluredTexture", (RenderTargetIdentifier) this.blurRT2);
        commandBuffer.SetRenderTarget(this.colorRT);
      }
      context.ExecuteCommandBuffer(commandBuffer);
      commandBuffer.Clear();
      CommandBufferPool.Release(commandBuffer);
      UIGrabBlurRendererFeature.Instance.executeRenderer = true;
    }

    public override void FrameCleanup(CommandBuffer cmd)
    {
      cmd.ReleaseTemporaryRT(this.blurRT1);
      cmd.ReleaseTemporaryRT(this.blurRT2);
    }
  }
}
