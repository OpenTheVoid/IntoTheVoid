// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EffectLimitConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public static class EffectLimitConfig
{
  public static int PCEffectLimitPerFrame = 30;
  public static int AndroidEffectLimitPerFrame = 10;
  public static int AndroidEffectLimitPerFrameTargetFrame = 15;

  public static int GetCurrentPlatformEffectLimit() => EffectLimitConfig.PCEffectLimitPerFrame;
}
