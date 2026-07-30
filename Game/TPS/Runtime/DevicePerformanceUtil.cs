// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DevicePerformanceUtil
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public static class DevicePerformanceUtil
{
  public static DevicePerformanceLevel GetDevicePerformanceLevel()
  {
    string graphicsDeviceName = SystemInfo.graphicsDeviceName;
    if (!string.IsNullOrEmpty(graphicsDeviceName))
    {
      string lower = graphicsDeviceName.ToLower();
      if (lower.Contains("adreno") && (lower.Contains("740") || lower.Contains("750") || lower.Contains("830") || lower.Contains("730")) || lower.Contains("immortalis") || lower.Contains("g715") || lower.Contains("g720") || lower.Contains("apple") && (lower.Contains("a15") || lower.Contains("a16") || lower.Contains("a17") || lower.Contains("m1") || lower.Contains("m2")))
        return DevicePerformanceLevel.High;
    }
    if (SystemInfo.graphicsDeviceVendorID == 32902 || SystemInfo.processorCount <= 4)
      return DevicePerformanceLevel.Low;
    int systemMemorySize = SystemInfo.systemMemorySize;
    if (systemMemorySize >= 14000)
      return DevicePerformanceLevel.High;
    return systemMemorySize >= 7000 ? DevicePerformanceLevel.Mid : DevicePerformanceLevel.Low;
  }

  public static void ModifySettingsBasedOnPerformance(
    int lowQuality,
    int midQuality,
    int highQuality)
  {
    switch (DevicePerformanceUtil.GetDevicePerformanceLevel())
    {
      case DevicePerformanceLevel.Low:
        QualitySettings.SetQualityLevel(lowQuality, true);
        break;
      case DevicePerformanceLevel.Mid:
        QualitySettings.SetQualityLevel(midQuality, true);
        break;
      case DevicePerformanceLevel.High:
        QualitySettings.SetQualityLevel(highQuality, true);
        break;
    }
  }

  public static void ModifySettingsBasedOnPerformance()
  {
    switch (DevicePerformanceUtil.GetDevicePerformanceLevel())
    {
      case DevicePerformanceLevel.Low:
        DevicePerformanceUtil.SetQualitySettings(QualityLevel.Low);
        break;
      case DevicePerformanceLevel.Mid:
        DevicePerformanceUtil.SetQualitySettings(QualityLevel.Mid);
        break;
      case DevicePerformanceLevel.High:
        DevicePerformanceUtil.SetQualitySettings(QualityLevel.High);
        break;
    }
  }

  public static void SetQualitySettings(QualityLevel qualityLevel)
  {
    switch (qualityLevel)
    {
      case QualityLevel.Low:
        QualitySettings.pixelLightCount = 2;
        QualitySettings.masterTextureLimit = 1;
        QualitySettings.antiAliasing = 0;
        QualitySettings.softParticles = false;
        QualitySettings.realtimeReflectionProbes = false;
        QualitySettings.billboardsFaceCameraPosition = false;
        QualitySettings.shadows = ShadowQuality.Disable;
        break;
      case QualityLevel.Mid:
        QualitySettings.pixelLightCount = 4;
        QualitySettings.antiAliasing = 2;
        QualitySettings.softParticles = false;
        QualitySettings.realtimeReflectionProbes = true;
        QualitySettings.billboardsFaceCameraPosition = true;
        QualitySettings.shadows = ShadowQuality.HardOnly;
        break;
      case QualityLevel.High:
        QualitySettings.pixelLightCount = 4;
        QualitySettings.antiAliasing = 8;
        QualitySettings.softParticles = true;
        QualitySettings.realtimeReflectionProbes = true;
        QualitySettings.billboardsFaceCameraPosition = true;
        QualitySettings.shadows = ShadowQuality.All;
        break;
    }
  }
}
