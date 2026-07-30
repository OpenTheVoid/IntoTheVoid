// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.PerformanceInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public struct PerformanceInfo
{
  public int SurfaceID { get; set; }

  public AudioInfo HitAudioInfo { get; set; }

  public FollowEffectData EffectData { get; set; }

  public PerformanceInfo(int surfaceID, FollowEffectData effectData)
  {
    this.SurfaceID = surfaceID;
    this.EffectData = effectData;
    this.HitAudioInfo = new AudioInfo();
  }

  public PerformanceInfo(int surfaceID, AudioInfo hitAudioInfo, FollowEffectData effectData)
  {
    this.SurfaceID = surfaceID;
    this.HitAudioInfo = hitAudioInfo;
    this.EffectData = effectData;
  }
}
