// Decompiled with JetBrains decompiler
// Type: QualityManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Reflection;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

#nullable disable
public class QualityManager : Singleton<QualityManager>
{
  public int AntiAliasing = 4;
  private ScriptableRendererData[] m_rendererDataArray;
  private static int masterTextureLimit;
  public static EffectLevel EffectLevel = EffectLevel.High;
  public static GraphicsQualityType SceneLevel = GraphicsQualityType.High;
  private AntiAliasingType _antiAliasingType;

  public GraphicsQualityType graphicsQualityType { get; private set; }

  public UniversalRenderPipelineAsset renderPipeline
  {
    get => QualitySettings.renderPipeline as UniversalRenderPipelineAsset;
  }

  public ScriptableRendererData[] rendererDataArray
  {
    get
    {
      if (this.m_rendererDataArray == null)
      {
        if ((UnityEngine.Object) this.renderPipeline == (UnityEngine.Object) null)
        {
          LogManager.LogError("Dont Find RenderPipeline");
          return (ScriptableRendererData[]) null;
        }
        this.m_rendererDataArray = (ScriptableRendererData[]) this.renderPipeline.GetType().GetField("m_RendererDataList", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue((object) this.renderPipeline);
      }
      return this.m_rendererDataArray;
    }
  }

  private void DebugSMAA()
  {
    string name = "Hidden/Universal Render Pipeline/SMAA";
    Shader shader = Shader.Find(name);
    if ((UnityEngine.Object) shader == (UnityEngine.Object) null)
    {
      Debug.LogError((object) $"[SMAA Check] Shader '{name}' NOT found! It might be stripped or missing from build.");
    }
    else
    {
      Debug.Log((object) $"[SMAA Check] Shader found. IsSupported: {shader.isSupported}");
      if (shader.isSupported)
        return;
      Debug.LogWarning((object) "[SMAA Check] Shader found but NOT supported on this device.");
    }
  }

  public override void Init()
  {
    Singleton<URPRenderManager>.Initialize();
    GlobalEvent.AddEvent((Enum) GameSettingTag.Graphic, new EventHandle(this.OnGraphicChange));
    base.Init();
  }

  public override void UnInit()
  {
    Singleton<URPRenderManager>.DestroyInstance();
    GlobalEvent.RemoveEvent((Enum) GameSettingTag.Graphic, new EventHandle(this.OnGraphicChange));
    base.UnInit();
  }

  public void Update(float elapseSeconds, float realElapseSeconds)
  {
  }

  public void CustomPostFeatureEnable(bool enable)
  {
    Singleton<URPRenderManager>.GetInstance().CustomPostFeatureEnable(enable);
  }

  public void DecalFeatureEnable(bool enable)
  {
    Singleton<URPRenderManager>.GetInstance().DecalFeatureEnable(enable);
  }

  public void SSPREnable(bool enable)
  {
    Singleton<URPRenderManager>.GetInstance().SSPREnable(enable);
  }

  public void InitGameSetting(GameSettingGraphics setting)
  {
    this.TextureSettingByIndex(setting.TextureQuality);
    this.ResolutionSettingByIndex(setting.ResolutionRatio);
    this.FpsSetting(setting.Fps);
    this.PostProcessingSetting(setting.PostProcessing);
    this.PostProcessingLevelSetting(setting.PostProcessingLevel);
    this.SetEffectLevel(setting.EffectLevel);
    this.SetSceneLevel(setting.SceneLevel);
    this.SetScreenMode(setting.ScreenMode);
    this.SetAntiAliasing(setting.antiAliasing);
  }

  public void OnGraphicChange(object[] args)
  {
    if (!(args[0] is SettingGraphicType settingGraphicType))
      return;
    switch (settingGraphicType)
    {
      case SettingGraphicType.GraphicGlobal:
        if (!(args[1] is int _))
          break;
        break;
      case SettingGraphicType.TextureQuality:
        if (!(args[1] is GraphicsQualityType textureType))
          break;
        this.TextureSettingByIndex(textureType);
        break;
      case SettingGraphicType.ResolutionRatio:
        if (!(args[1] is ResolutionQualityType qualityLevel1))
          break;
        this.ResolutionSettingByIndex(qualityLevel1);
        break;
      case SettingGraphicType.ShadowQuality:
        if (!(args[1] is ShadowQualityType qualityLevel2))
          break;
        this.ShadowQualitySetting(qualityLevel2);
        break;
      case SettingGraphicType.FPS:
        if (!(args[1] is FPSType fpsIndex))
          break;
        this.FpsSetting(fpsIndex);
        break;
      case SettingGraphicType.HDR:
        break;
      case SettingGraphicType.PostProcessing:
        if (!(args[1] is bool enable))
          break;
        this.PostProcessingSetting(enable);
        break;
      case SettingGraphicType.ScreenJitter:
        break;
      case SettingGraphicType.Msaa:
        if (!(args[1] is AntiAliasingType antiAliasingType))
          break;
        this.SetAntiAliasing(antiAliasingType);
        break;
      case SettingGraphicType.FullScreen:
        if (!(args[1] is FullScreenMode mode))
          break;
        this.SetScreenMode(mode);
        break;
      case SettingGraphicType.VSync:
        if (!(args[1] is bool b))
          break;
        this.SetVSync(b);
        break;
      case SettingGraphicType.PostProcessingLevel:
        if (!(args[1] is PostProcessingLevel level1))
          break;
        this.PostProcessingLevelSetting(level1);
        break;
      case SettingGraphicType.EffectLevel:
        if (!(args[1] is EffectLevel level2))
          break;
        this.SetEffectLevel(level2);
        break;
      case SettingGraphicType.SceneLevel:
        if (!(args[1] is GraphicsQualityType level3))
          break;
        this.SetSceneLevel(level3);
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  public static int MasterTextureLimit => QualityManager.masterTextureLimit;

  public void TextureSettingByIndex(GraphicsQualityType textureType)
  {
    QualityManager.masterTextureLimit = 0;
    this.graphicsQualityType = textureType;
    bool enable = false;
    switch (textureType)
    {
      case GraphicsQualityType.Lowes:
      case GraphicsQualityType.Low:
        QualityManager.masterTextureLimit = 1;
        break;
      case GraphicsQualityType.Middle:
        QualityManager.masterTextureLimit = 1;
        break;
      case GraphicsQualityType.High:
        QualityManager.masterTextureLimit = 0;
        break;
      case GraphicsQualityType.Highest:
        QualityManager.masterTextureLimit = 0;
        enable = true;
        break;
      default:
        throw new ArgumentOutOfRangeException(nameof (textureType), (object) textureType, (string) null);
    }
    QualitySettings.masterTextureLimit = QualityManager.masterTextureLimit;
    QualitySettings.streamingMipmapsActive = false;
    Singleton<URPRenderManager>.GetInstance().HFeatureEnable(enable);
  }

  public void ResolutionSettingByIndex(ResolutionQualityType qualityLevel)
  {
    if (Application.isEditor || Application.platform == RuntimePlatform.WindowsPlayer)
      this.ResolutionSettingPC(qualityLevel);
    else
      this.ResolutionSettingIPhone(qualityLevel);
  }

  public void ResolutionSettingIPhone(ResolutionQualityType qualityLevel)
  {
    if ((UnityEngine.Object) this.renderPipeline != (UnityEngine.Object) null)
    {
      switch (qualityLevel)
      {
        case ResolutionQualityType.Low:
          this.renderPipeline.renderScale = 0.75f;
          break;
        case ResolutionQualityType.Middle:
          this.renderPipeline.renderScale = 0.8f;
          break;
        case ResolutionQualityType.High:
          this.renderPipeline.renderScale = 1f;
          break;
        default:
          this.renderPipeline.renderScale = 1f;
          break;
      }
    }
    int a1;
    int a2;
    switch (qualityLevel)
    {
      case ResolutionQualityType.Low:
        a1 = 1280 /*0x0500*/;
        a2 = 640;
        break;
      case ResolutionQualityType.Middle:
        a1 = 1280 /*0x0500*/;
        a2 = 720;
        break;
      case ResolutionQualityType.High:
        a1 = 1536 /*0x0600*/;
        a2 = 864;
        break;
      case ResolutionQualityType.Highest:
        a1 = 1920;
        a2 = 1080;
        break;
      case ResolutionQualityType.UltraHigh:
        a1 = 1920;
        a2 = 1080;
        break;
      default:
        a1 = 1280 /*0x0500*/;
        a2 = 720;
        break;
    }
    Resolution[] resolutions = Screen.resolutions;
    int a3 = 0;
    int b = 0;
    if (resolutions != null && resolutions.Length != 0)
    {
      foreach (Resolution resolution in resolutions)
      {
        if (resolution.width * resolution.height > a3 * b)
        {
          a3 = resolution.width;
          b = resolution.height;
        }
      }
    }
    else
    {
      a3 = Screen.currentResolution.width;
      b = Screen.currentResolution.height;
    }
    int num1;
    int num2;
    if (Screen.width > Screen.height)
    {
      num1 = Mathf.Max(a3, b);
      num2 = Mathf.Min(a3, b);
    }
    else
    {
      num1 = Mathf.Min(a3, b);
      num2 = Mathf.Max(a3, b);
    }
    float num3 = (float) num1 / (float) num2;
    if ((double) num3 <= 1.3400000333786011)
    {
      if ((UnityEngine.Object) this.renderPipeline != (UnityEngine.Object) null)
        this.renderPipeline.renderScale = 1f;
      QualitySettings.resolutionScalingFixedDPIFactor = 1f;
    }
    else
    {
      switch (qualityLevel)
      {
        case ResolutionQualityType.Low:
          QualitySettings.resolutionScalingFixedDPIFactor = 0.8f;
          break;
        case ResolutionQualityType.Middle:
          QualitySettings.resolutionScalingFixedDPIFactor = 0.9f;
          break;
        case ResolutionQualityType.High:
          QualitySettings.resolutionScalingFixedDPIFactor = 1f;
          break;
        default:
          QualitySettings.resolutionScalingFixedDPIFactor = 1f;
          break;
      }
    }
    int num4;
    int num5;
    if ((double) num3 <= 1.3400000333786011)
    {
      int a4;
      switch (qualityLevel)
      {
        case ResolutionQualityType.Low:
          a4 = 906;
          break;
        case ResolutionQualityType.Middle:
          a4 = 1080;
          break;
        case ResolutionQualityType.High:
          a4 = 1268;
          break;
        default:
          a4 = Mathf.Min(a2, num2);
          break;
      }
      num4 = Mathf.Min(a4, num2);
      num5 = Mathf.RoundToInt((float) num4 * num3);
    }
    else
    {
      num4 = Mathf.Min(a2, num2);
      num5 = Mathf.RoundToInt((float) num4 * num3);
      if ((double) num5 < (double) a1 * 0.89999997615814209)
      {
        num5 = Mathf.Min(a1, num1);
        num4 = Mathf.RoundToInt((float) num5 / num3);
      }
    }
    Screen.SetResolution(Mathf.Clamp(num5, 1, num1), Mathf.Clamp(num4, 1, num2), true);
  }

  public void ResolutionSettingPC(ResolutionQualityType qualityLevel)
  {
    GameSettingGraphicsData graphicsSettingData = Singleton<GameSettingManager>.instance.GetGraphicsSettingData();
    int graphicsIndexUser = graphicsSettingData.GraphicsIndexUser;
    AspectRatioType key = graphicsIndexUser >= graphicsSettingData.GameSettingGraphicsDefault.Length ? graphicsSettingData.GameSettingGraphicsCustom.AspectRatio : graphicsSettingData.GameSettingGraphicsDefault[graphicsIndexUser].AspectRatio;
    ResolutionType resolutionType = GameSettingGraphics.PcResolutionPreset[key][qualityLevel];
    Screen.SetResolution(resolutionType.width, resolutionType.height, true);
  }

  public Vector2 GetTextureSizeByGraphicsQuality(Vector2 standSize) => standSize;

  public FilterMode GetTextureFilterMode()
  {
    switch (this.graphicsQualityType)
    {
      case GraphicsQualityType.Lowes:
      case GraphicsQualityType.Low:
      case GraphicsQualityType.Middle:
      case GraphicsQualityType.High:
        return FilterMode.Bilinear;
      case GraphicsQualityType.Highest:
        return FilterMode.Trilinear;
      default:
        return FilterMode.Bilinear;
    }
  }

  public int GetRTAAByGraphicsQuality()
  {
    switch (this._antiAliasingType)
    {
      case AntiAliasingType.Fxaa:
        return 1;
      case AntiAliasingType.Taa:
        return 1;
      case AntiAliasingType.Msaa2X:
        return 2;
      case AntiAliasingType.Msaa4X:
        return 4;
      case AntiAliasingType.Msaa8X:
        return 8;
      default:
        return 2;
    }
  }

  public void ShadowQualitySetting(ShadowQualityType qualityLevel)
  {
    Singleton<URPRenderManager>.GetInstance().CharacterOutlineLayer(1);
    switch (qualityLevel)
    {
      case ShadowQualityType.Low:
        QualitySettings.shadowResolution = UnityEngine.ShadowResolution.Low;
        if (!((UnityEngine.Object) this.renderPipeline != (UnityEngine.Object) null))
          break;
        this.renderPipeline.shadowDistance = 0.0f;
        this.renderPipeline.ShadowAtlasResolution = UnityEngine.Rendering.Universal.ShadowResolution._256;
        this.renderPipeline.shadowCascadeCount = 1;
        Singleton<URPRenderManager>.GetInstance().FrontHairShadow(false);
        break;
      case ShadowQualityType.Middle:
        QualitySettings.shadowResolution = UnityEngine.ShadowResolution.Low;
        if (!((UnityEngine.Object) this.renderPipeline != (UnityEngine.Object) null))
          break;
        this.renderPipeline.shadowDistance = 50f;
        this.renderPipeline.ShadowAtlasResolution = UnityEngine.Rendering.Universal.ShadowResolution._256;
        this.renderPipeline.shadowCascadeCount = 1;
        Singleton<URPRenderManager>.GetInstance().FrontHairShadow(false);
        break;
      case ShadowQualityType.High:
        if ((UnityEngine.Object) this.renderPipeline != (UnityEngine.Object) null)
        {
          this.renderPipeline.shadowDistance = 50f;
          this.renderPipeline.ShadowAtlasResolution = UnityEngine.Rendering.Universal.ShadowResolution._512;
          this.renderPipeline.shadowCascadeCount = 2;
        }
        QualitySettings.shadowResolution = UnityEngine.ShadowResolution.Medium;
        break;
      case ShadowQualityType.VeryHigh:
        QualitySettings.shadowResolution = UnityEngine.ShadowResolution.VeryHigh;
        if (!((UnityEngine.Object) this.renderPipeline != (UnityEngine.Object) null))
          break;
        this.renderPipeline.ShadowAtlasResolution = UnityEngine.Rendering.Universal.ShadowResolution._2048;
        this.renderPipeline.shadowDistance = 50f;
        this.renderPipeline.shadowCascadeCount = 4;
        Singleton<URPRenderManager>.GetInstance().FrontHairShadow(true);
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  public void PostProcessingSetting(bool enable)
  {
    if (Application.isMobilePlatform)
    {
      enable = QualityManager.SceneLevel != GraphicsQualityType.Low && QualityManager.EffectLevel != EffectLevel.Low;
      Singleton<VolumeManager>.GetInstance().SetPostProcessingLevel(enable ? PostProcessingLevel.High : PostProcessingLevel.Low);
      Singleton<URPRenderManager>.instance.SetPostProcessingState(true);
    }
    else
      Singleton<URPRenderManager>.instance.SetPostProcessingState(enable);
  }

  private void EnablePostProcessing()
  {
  }

  public void SetEffectLevel(EffectLevel level) => QualityManager.EffectLevel = level;

  public void SetSceneLevel(GraphicsQualityType level)
  {
    QualityManager.SceneLevel = level;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<GraphicsQualityType>(nameof (SetSceneLevel), QualityManager.SceneLevel);
  }

  public void PostProcessingLevelSetting(PostProcessingLevel level)
  {
    VolumeManager instance = Singleton<VolumeManager>.GetInstance();
    instance.SetPostProcessingLevel(level);
    if (!Application.isMobilePlatform)
      return;
    instance.SetPostProcessingLevel(PostProcessingLevel.Low);
  }

  public AntiAliasingType antiAliasingType => this._antiAliasingType;

  public void SetAntiAliasing(AntiAliasingType antiAliasingType)
  {
    this._antiAliasingType = antiAliasingType;
    int massSampleCount = this.GetMassSampleCount(antiAliasingType);
    if ((UnityEngine.Object) this.renderPipeline != (UnityEngine.Object) null)
    {
      this.renderPipeline.msaaSampleCount = massSampleCount;
      this.renderPipeline.supportsCameraDepthTexture = !Application.isMobilePlatform || massSampleCount <= 1;
    }
    QualitySettings.antiAliasing = massSampleCount == 1 ? 0 : massSampleCount;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<AntiAliasingType>(nameof (SetAntiAliasing), antiAliasingType);
    GlobalEvent.DispatchEvent("RenderQualityChange");
  }

  public void SetCameraAA(Camera target, AntiAliasingType antiAliasingType)
  {
    UniversalAdditionalCameraData component = target.transform.GetComponent<UniversalAdditionalCameraData>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      return;
    component.antialiasing = AntialiasingMode.None;
    bool enable = false;
    switch (antiAliasingType)
    {
      case AntiAliasingType.Fxaa:
        if (Application.isMobilePlatform)
        {
          target.allowMSAA = false;
          component.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
          break;
        }
        target.allowMSAA = false;
        component.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
        break;
      case AntiAliasingType.Taa:
        enable = true;
        target.allowMSAA = false;
        component.antialiasing = AntialiasingMode.None;
        break;
      case AntiAliasingType.Msaa2X:
      case AntiAliasingType.Msaa4X:
      case AntiAliasingType.Msaa8X:
        target.allowMSAA = true;
        target.allowDynamicResolution = true;
        break;
      case AntiAliasingType.None:
        target.allowMSAA = false;
        component.antialiasing = AntialiasingMode.None;
        break;
      default:
        throw new ArgumentOutOfRangeException(nameof (antiAliasingType), (object) antiAliasingType, (string) null);
    }
    if (!((UnityEngine.Object) target == (UnityEngine.Object) Camera.main))
      return;
    Singleton<URPRenderManager>.GetInstance().Taa(enable);
  }

  public void SetDynamicCameraDataByQuality(Camera target)
  {
    UniversalAdditionalCameraData component = target.transform.GetComponent<UniversalAdditionalCameraData>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      return;
    this.SetCameraAA(target, this._antiAliasingType);
    UnityEngine.ShadowResolution shadowResolution = QualitySettings.shadowResolution;
    component.renderShadows = shadowResolution != 0;
  }

  private int GetMassSampleCount(AntiAliasingType aliasingType)
  {
    int sampleCount;
    switch (aliasingType)
    {
      case AntiAliasingType.Fxaa:
      case AntiAliasingType.None:
        sampleCount = 1;
        break;
      case AntiAliasingType.Taa:
        sampleCount = 1;
        break;
      case AntiAliasingType.Msaa2X:
        sampleCount = 2;
        break;
      case AntiAliasingType.Msaa4X:
        sampleCount = 4;
        break;
      case AntiAliasingType.Msaa8X:
        sampleCount = 8;
        break;
      default:
        throw new ArgumentOutOfRangeException(nameof (aliasingType), (object) aliasingType, (string) null);
    }
    if (Application.isMobilePlatform && sampleCount > 1 && !this.IsDeviceSupportMSAA(sampleCount))
      sampleCount = sampleCount != 8 || !this.IsDeviceSupportMSAA(4) ? 1 : 4;
    return sampleCount;
  }

  private bool IsDeviceSupportMSAA(int sampleCount)
  {
    if (sampleCount <= 1)
      return true;
    return SystemInfo.GetRenderTextureSupportedMSAASampleCount(new RenderTextureDescriptor()
    {
      width = 256 /*0x0100*/,
      height = 256 /*0x0100*/,
      colorFormat = RenderTextureFormat.Default,
      depthBufferBits = 24,
      msaaSamples = sampleCount,
      dimension = TextureDimension.Tex2D
    }) >= sampleCount;
  }

  public void FpsSetting(FPSType fpsIndex)
  {
    switch (fpsIndex)
    {
      case FPSType.Low:
        GameEntry.Base.FrameRate = 30;
        break;
      case FPSType.Middle:
        GameEntry.Base.FrameRate = 45;
        break;
      case FPSType.High:
        GameEntry.Base.FrameRate = 60;
        break;
      case FPSType.Highest:
        GameEntry.Base.FrameRate = 90;
        break;
      case FPSType.Level4:
        if (Application.isMobilePlatform)
        {
          GameEntry.Base.FrameRate = 90;
          break;
        }
        GameEntry.Base.FrameRate = 120;
        break;
      case FPSType.Level5:
        if (Application.isMobilePlatform)
        {
          GameEntry.Base.FrameRate = 90;
          break;
        }
        GameEntry.Base.FrameRate = -1;
        break;
      default:
        Debug.LogWarning((object) ("Unsupported FpsSetting level: " + fpsIndex.ToString()));
        break;
    }
  }

  public void SetScreenMode(FullScreenMode mode)
  {
    if (Application.platform != RuntimePlatform.WindowsPlayer)
      return;
    if (mode == FullScreenMode.ExclusiveFullScreen)
      Screen.fullScreen = true;
    if (mode == FullScreenMode.Windowed)
      Screen.fullScreen = false;
    Screen.fullScreenMode = mode;
  }

  public void SetVSync(bool b)
  {
    if (Application.platform != RuntimePlatform.WindowsPlayer)
      return;
    if (b)
      QualitySettings.vSyncCount = 1;
    else
      QualitySettings.vSyncCount = 0;
  }

  private bool IsDeviceSupportMSAA2X()
  {
    if (!Application.isMobilePlatform)
      return true;
    if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLES2 || SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLES3 || SystemInfo.deviceModel.Contains("HUAWEI") || SystemInfo.graphicsDeviceName.Contains("Mali"))
      return false;
    return SystemInfo.GetRenderTextureSupportedMSAASampleCount(new RenderTextureDescriptor()
    {
      width = 128 /*0x80*/,
      height = 128 /*0x80*/,
      colorFormat = RenderTextureFormat.Default,
      depthBufferBits = 24,
      msaaSamples = 2,
      dimension = TextureDimension.Tex2D
    }) != 1;
  }
}
