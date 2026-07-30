// Decompiled with JetBrains decompiler
// Type: RenderUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

#nullable disable
public class RenderUtility
{
  public static GraphicsFormat testFormat;

  public static GraphicsFormat MakeRenderTextureGraphicsFormat(bool isHdrEnabled, bool needsAlpha)
  {
    return isHdrEnabled && RenderUtility.testFormat != GraphicsFormat.None ? RenderUtility.testFormat : RenderUtility.GetHdrGraphicsFormat(needsAlpha);
  }

  private static GraphicsFormat GetHdrGraphicsFormat(bool needsAlpha)
  {
    GraphicsQualityType graphicsQualityType = Singleton<QualityManager>.instance.graphicsQualityType;
    if (Application.platform == RuntimePlatform.IPhonePlayer)
    {
      if (needsAlpha && RenderingUtils.SupportsGraphicsFormat(GraphicsFormat.R16G16B16A16_SFloat, FormatUsage.Blend))
        return GraphicsFormat.R16G16B16A16_SFloat;
      if (needsAlpha && RenderingUtils.SupportsGraphicsFormat(GraphicsFormat.A2B10G10R10_UNormPack32, FormatUsage.Blend))
        return GraphicsFormat.A2B10G10R10_UNormPack32;
      if (needsAlpha && RenderingUtils.SupportsGraphicsFormat(GraphicsFormat.R8G8B8A8_UNorm, FormatUsage.Blend))
        return GraphicsFormat.R8G8B8A8_UNorm;
    }
    if (!needsAlpha && RenderingUtils.SupportsGraphicsFormat(GraphicsFormat.B10G11R11_UFloatPack32, FormatUsage.Blend))
      return GraphicsFormat.B10G11R11_UFloatPack32;
    GraphicsFormat format = (!Application.isMobilePlatform ? (graphicsQualityType > GraphicsQualityType.Low ? 1 : 0) : (graphicsQualityType >= GraphicsQualityType.High ? 1 : 0)) != 0 ? GraphicsFormat.R16G16B16A16_SFloat : GraphicsFormat.R8G8B8A8_UNorm;
    return RenderingUtils.SupportsGraphicsFormat(format, FormatUsage.Blend) ? format : SystemInfo.GetGraphicsFormat(DefaultFormat.HDR);
  }

  public static void TestGraphicFormat(GraphicsFormat graphicsFormat, bool useDefault)
  {
    if (useDefault)
    {
      RenderUtility.testFormat = SystemInfo.GetGraphicsFormat(DefaultFormat.HDR);
    }
    else
    {
      if (graphicsFormat == GraphicsFormat.None)
        return;
      RenderUtility.testFormat = graphicsFormat;
    }
  }

  public static GraphicsFormat MakeUnormRenderTextureGraphicsFormat()
  {
    return RenderingUtils.SupportsGraphicsFormat(GraphicsFormat.A2B10G10R10_UNormPack32, FormatUsage.Blend) ? GraphicsFormat.A2B10G10R10_UNormPack32 : GraphicsFormat.R8G8B8A8_UNorm;
  }

  public static RenderTexture CreateRenderTexture(
    int width,
    int height,
    bool isHdrEnabled,
    bool needsAlpha,
    int antiAliasing)
  {
    RenderTexture temporary = RenderTexture.GetTemporary(RenderUtility.CreateRenderTextureDescriptor2(width, height, isHdrEnabled, antiAliasing, needsAlpha, false));
    temporary.antiAliasing = antiAliasing;
    return temporary;
  }

  public static RenderTextureDescriptor CreateRenderTextureDescriptor2(
    int width,
    int height,
    bool isHdrEnabled,
    int msaaSamples,
    bool needsAlpha,
    bool requiresOpaqueTexture)
  {
    RenderTextureDescriptor desc = new RenderTextureDescriptor(width, height)
    {
      graphicsFormat = RenderUtility.MakeRenderTextureGraphicsFormat(isHdrEnabled, needsAlpha),
      depthBufferBits = 16 /*0x10*/,
      msaaSamples = msaaSamples,
      sRGB = !(Application.platform == RuntimePlatform.IPhonePlayer & isHdrEnabled & needsAlpha) && QualitySettings.activeColorSpace == ColorSpace.Linear
    };
    desc.width = Mathf.Max(1, desc.width);
    desc.height = Mathf.Max(1, desc.height);
    desc.enableRandomWrite = false;
    desc.bindMS = false;
    desc.useDynamicScale = RenderUtility.EnableDynamicScale();
    desc.useMipMap = false;
    if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Vulkan && desc.msaaSamples == 2 && SystemInfo.GetRenderTextureSupportedMSAASampleCount(desc) == 1)
      desc.msaaSamples = 4;
    desc.msaaSamples = SystemInfo.GetRenderTextureSupportedMSAASampleCount(desc);
    if (Application.platform == RuntimePlatform.IPhonePlayer & isHdrEnabled & needsAlpha && desc.msaaSamples > 4)
      desc.msaaSamples = 4;
    if (!SystemInfo.supportsStoreAndResolveAction & requiresOpaqueTexture)
      desc.msaaSamples = 1;
    return desc;
  }

  private static bool EnableDynamicScale()
  {
    if (Singleton<QualityManager>.instance.graphicsQualityType <= GraphicsQualityType.Low)
      return true;
    return !LuaCSharpBridgeUtil.LuaGetPlatformIsPC() && Singleton<QualityManager>.instance.graphicsQualityType < GraphicsQualityType.High;
  }

  public static RenderTextureDescriptor CreateRenderTextureDescriptor(
    Camera camera,
    float renderScale,
    bool isHdrEnabled,
    int msaaSamples,
    bool needsAlpha,
    bool requiresOpaqueTexture)
  {
    RenderTextureDescriptor desc;
    if ((Object) camera.targetTexture == (Object) null)
    {
      desc = new RenderTextureDescriptor(camera.pixelWidth, camera.pixelHeight);
      desc.width = (int) ((double) desc.width * (double) renderScale);
      desc.height = (int) ((double) desc.height * (double) renderScale);
      desc.graphicsFormat = RenderUtility.MakeRenderTextureGraphicsFormat(isHdrEnabled, needsAlpha);
      desc.depthBufferBits = 32 /*0x20*/;
      desc.msaaSamples = msaaSamples;
      desc.sRGB = QualitySettings.activeColorSpace == ColorSpace.Linear;
    }
    else
    {
      desc = camera.targetTexture.descriptor with
      {
        width = camera.pixelWidth,
        height = camera.pixelHeight
      };
      if (camera.cameraType == CameraType.SceneView && !isHdrEnabled)
        desc.graphicsFormat = SystemInfo.GetGraphicsFormat(DefaultFormat.LDR);
    }
    desc.width = Mathf.Max(1, desc.width);
    desc.height = Mathf.Max(1, desc.height);
    desc.enableRandomWrite = true;
    desc.bindMS = true;
    desc.useDynamicScale = camera.allowDynamicResolution;
    if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Vulkan && desc.msaaSamples == 2 && SystemInfo.GetRenderTextureSupportedMSAASampleCount(desc) == 1)
      desc.msaaSamples = 4;
    desc.msaaSamples = SystemInfo.GetRenderTextureSupportedMSAASampleCount(desc);
    if (!SystemInfo.supportsStoreAndResolveAction & requiresOpaqueTexture)
      desc.msaaSamples = 1;
    return desc;
  }

  public static bool SetFeatureState<T>(T featureType, int rendererType, bool active)
  {
    int index1 = rendererType == 1 ? 1 : 0;
    ScriptableRendererData[] rendererDataArray = Singleton<QualityManager>.instance.rendererDataArray;
    if (LinqExtensions.IsNullOrEmpty<ScriptableRendererData>((IList<ScriptableRendererData>) rendererDataArray) || rendererDataArray.Length <= index1)
      return false;
    ScriptableRendererData scriptableRendererData = rendererDataArray[index1];
    List<ScriptableRendererFeature> rendererFeatures = scriptableRendererData.rendererFeatures;
    if (LinqExtensions.IsNullOrEmpty<ScriptableRendererFeature>((IList<ScriptableRendererFeature>) rendererFeatures))
      return false;
    for (int index2 = 0; index2 < rendererFeatures.Count; ++index2)
    {
      if (rendererFeatures[index2].GetType() == featureType.GetType())
      {
        rendererFeatures[index2].SetActive(active);
        scriptableRendererData.SetDirty();
        return true;
      }
    }
    LogManager.LogError($"Dont Find Feature index={index1},featureName={featureType.GetType()}");
    return false;
  }
}
