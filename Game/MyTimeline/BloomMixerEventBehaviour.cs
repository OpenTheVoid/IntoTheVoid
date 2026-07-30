// Decompiled with JetBrains decompiler
// Type: MyTimeline.BloomMixerEventBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

#nullable disable
namespace MyTimeline;

public class BloomMixerEventBehaviour : PlayableBehaviour
{
  private bool _captured;
  private Bloom _cachedBloom;
  private float _origIntensity;
  private bool _origIntensityOverride;
  private float _origThreshold;
  private bool _origThresholdOverride;
  private float _origScatter;
  private bool _origScatterOverride;
  private float _origClamp;
  private bool _origClampOverride;
  private Color _origTint;
  private bool _origTintOverride;
  private bool _origHighQualityFiltering;
  private bool _origHighQualityFilteringOverride;
  private int _origSkipIterations;
  private bool _origSkipIterationsOverride;
  private Texture _origDirtTexture;
  private bool _origDirtTextureOverride;
  private float _origDirtIntensity;
  private bool _origDirtIntensityOverride;
  private const float Epsilon = 0.0001f;

  public override void OnGraphStop(Playable playable)
  {
    if (!((Object) this._cachedBloom != (Object) null) || !this._captured)
      return;
    this.RestoreOriginal(this._cachedBloom);
    this._captured = false;
    this._cachedBloom = (Bloom) null;
  }

  public override void ProcessFrame(Playable playable, FrameData info, object playerData)
  {
    if (!this._captured)
    {
      Bloom bloom = BloomMixerEventBehaviour.ResolveBloom(playerData);
      if ((Object) bloom == (Object) null)
        return;
      this._cachedBloom = bloom;
      this.CacheOriginal(this._cachedBloom);
      this._captured = true;
    }
    Bloom cachedBloom = this._cachedBloom;
    if ((Object) cachedBloom == (Object) null)
      return;
    int inputCount = PlayableExtensions.GetInputCount<Playable>(playable);
    bool flag1 = false;
    bool flag2 = false;
    bool flag3 = false;
    bool flag4 = false;
    bool flag5 = false;
    float num1 = 0.0f;
    float num2 = 0.0f;
    float num3 = 0.0f;
    float num4 = 0.0f;
    float num5 = 0.0f;
    float num6 = 0.0f;
    float num7 = 0.0f;
    float num8 = 0.0f;
    float num9 = 0.0f;
    float num10 = 0.0f;
    float num11 = 0.0f;
    float num12 = 0.0f;
    float num13 = 0.0f;
    bool flag6 = false;
    bool flag7 = false;
    bool flag8 = false;
    bool flag9 = false;
    float num14 = 0.0f;
    float num15 = 0.0f;
    float f = 0.0f;
    float num16 = 0.0f;
    Texture texture = (Texture) null;
    float num17 = -1f;
    float num18 = 0.0f;
    float num19 = 0.0f;
    for (int index = 0; index < inputCount; ++index)
    {
      float inputWeight = PlayableExtensions.GetInputWeight<Playable>(playable, index);
      if ((double) inputWeight > 0.0)
      {
        BloomEventBehaviour behaviour = ((ScriptPlayable<BloomEventBehaviour>) PlayableExtensions.GetInput<Playable>(playable, index)).GetBehaviour();
        if (behaviour != null)
        {
          if (behaviour.useIntensity)
          {
            flag1 = true;
            num1 += behaviour.intensity * inputWeight;
            num2 += inputWeight;
          }
          if (behaviour.useThreshold)
          {
            flag2 = true;
            num3 += behaviour.threshold * inputWeight;
            num4 += inputWeight;
          }
          if (behaviour.useScatter)
          {
            flag3 = true;
            num5 += behaviour.scatter * inputWeight;
            num6 += inputWeight;
          }
          if (behaviour.useClamp)
          {
            flag4 = true;
            num7 += behaviour.clamp * inputWeight;
            num8 += inputWeight;
          }
          if (behaviour.useTint)
          {
            flag5 = true;
            Color tint = behaviour.tint;
            num9 += tint.r * inputWeight;
            num10 += tint.g * inputWeight;
            num11 += tint.b * inputWeight;
            num12 += tint.a * inputWeight;
            num13 += inputWeight;
          }
          if (behaviour.useHighQualityFiltering)
          {
            flag6 = true;
            num15 += inputWeight;
            if (behaviour.highQualityFiltering)
              num14 += inputWeight;
          }
          if (behaviour.useSkipIterations)
          {
            flag7 = true;
            f += (float) behaviour.skipIterations * inputWeight;
            num16 += inputWeight;
          }
          if (behaviour.useDirtTexture)
          {
            flag8 = true;
            if ((double) inputWeight > (double) num17)
            {
              num17 = inputWeight;
              texture = behaviour.dirtTexture;
            }
          }
          if (behaviour.useDirtIntensity)
          {
            flag9 = true;
            num18 += behaviour.dirtIntensity * inputWeight;
            num19 += inputWeight;
          }
        }
      }
    }
    if (flag1)
    {
      float b = (double) num2 > 0.0 ? num1 / num2 : num1;
      if (!Mathf.Approximately(cachedBloom.intensity.value, b))
      {
        cachedBloom.intensity.overrideState = true;
        cachedBloom.intensity.value = b;
      }
    }
    if (flag2)
    {
      float b = (double) num4 > 0.0 ? num3 / num4 : num3;
      if (!Mathf.Approximately(cachedBloom.threshold.value, b))
      {
        cachedBloom.threshold.overrideState = true;
        cachedBloom.threshold.value = b;
      }
    }
    if (flag3)
    {
      float b = (double) num6 > 0.0 ? num5 / num6 : num5;
      if (!Mathf.Approximately(cachedBloom.scatter.value, b))
      {
        cachedBloom.scatter.overrideState = true;
        cachedBloom.scatter.value = b;
      }
    }
    if (flag4)
    {
      float b = (double) num8 > 0.0 ? num7 / num8 : num7;
      if (!Mathf.Approximately(cachedBloom.clamp.value, b))
      {
        cachedBloom.clamp.overrideState = true;
        cachedBloom.clamp.value = b;
      }
    }
    if (flag5)
    {
      float num20 = (double) num13 > 0.0 ? 1f / num13 : 1f;
      Color b = new Color(num9 * num20, num10 * num20, num11 * num20, num12 * num20);
      if (!BloomMixerEventBehaviour.ApproximatelyColor(cachedBloom.tint.value, b))
      {
        cachedBloom.tint.overrideState = true;
        cachedBloom.tint.value = b;
      }
    }
    if (flag6)
    {
      bool flag10 = (double) num14 >= (double) num15 - (double) num14;
      if (cachedBloom.highQualityFiltering.value != flag10)
      {
        cachedBloom.highQualityFiltering.overrideState = true;
        cachedBloom.highQualityFiltering.value = flag10;
      }
    }
    if (flag7)
    {
      int num21 = (double) num16 > 0.0 ? Mathf.RoundToInt(f / num16) : Mathf.RoundToInt(f);
      if (cachedBloom.skipIterations.value != num21)
      {
        cachedBloom.skipIterations.overrideState = true;
        cachedBloom.skipIterations.value = num21;
      }
    }
    if (flag8 && (Object) cachedBloom.dirtTexture.value != (Object) texture)
    {
      cachedBloom.dirtTexture.overrideState = true;
      cachedBloom.dirtTexture.value = texture;
    }
    if (!flag9)
      return;
    float b1 = (double) num19 > 0.0 ? num18 / num19 : num18;
    if (Mathf.Approximately(cachedBloom.dirtIntensity.value, b1))
      return;
    cachedBloom.dirtIntensity.overrideState = true;
    cachedBloom.dirtIntensity.value = b1;
  }

  private void CacheOriginal(Bloom bloom)
  {
    this._cachedBloom = bloom;
    this._origIntensity = bloom.intensity.value;
    this._origIntensityOverride = bloom.intensity.overrideState;
    this._origThreshold = bloom.threshold.value;
    this._origThresholdOverride = bloom.threshold.overrideState;
    this._origScatter = bloom.scatter.value;
    this._origScatterOverride = bloom.scatter.overrideState;
    this._origClamp = bloom.clamp.value;
    this._origClampOverride = bloom.clamp.overrideState;
    this._origTint = bloom.tint.value;
    this._origTintOverride = bloom.tint.overrideState;
    this._origHighQualityFiltering = bloom.highQualityFiltering.value;
    this._origHighQualityFilteringOverride = bloom.highQualityFiltering.overrideState;
    this._origSkipIterations = bloom.skipIterations.value;
    this._origSkipIterationsOverride = bloom.skipIterations.overrideState;
    this._origDirtTexture = bloom.dirtTexture.value;
    this._origDirtTextureOverride = bloom.dirtTexture.overrideState;
    this._origDirtIntensity = bloom.dirtIntensity.value;
    this._origDirtIntensityOverride = bloom.dirtIntensity.overrideState;
  }

  private void RestoreOriginal(Bloom bloom)
  {
    bloom.intensity.overrideState = this._origIntensityOverride;
    bloom.intensity.value = this._origIntensity;
    bloom.threshold.overrideState = this._origThresholdOverride;
    bloom.threshold.value = this._origThreshold;
    bloom.scatter.overrideState = this._origScatterOverride;
    bloom.scatter.value = this._origScatter;
    bloom.clamp.overrideState = this._origClampOverride;
    bloom.clamp.value = this._origClamp;
    bloom.tint.overrideState = this._origTintOverride;
    bloom.tint.value = this._origTint;
    bloom.highQualityFiltering.overrideState = this._origHighQualityFilteringOverride;
    bloom.highQualityFiltering.value = this._origHighQualityFiltering;
    bloom.skipIterations.overrideState = this._origSkipIterationsOverride;
    bloom.skipIterations.value = this._origSkipIterations;
    bloom.dirtTexture.overrideState = this._origDirtTextureOverride;
    bloom.dirtTexture.value = this._origDirtTexture;
    bloom.dirtIntensity.overrideState = this._origDirtIntensityOverride;
    bloom.dirtIntensity.value = this._origDirtIntensity;
  }

  private static Bloom ResolveBloom(object playerData)
  {
    Bloom component1;
    Bloom component2;
    switch (playerData)
    {
      case null:
        return (Bloom) null;
      case Bloom bloom:
        return bloom;
      case Volume volume when (Object) volume.profile != (Object) null && volume.profile.TryGet<Bloom>(out component1):
        return component1;
      case VolumeProfile volumeProfile when volumeProfile.TryGet<Bloom>(out component2):
        return component2;
      default:
        return (Bloom) null;
    }
  }

  private static bool ApproximatelyColor(Color a, Color b)
  {
    return (double) Mathf.Abs(a.r - b.r) < 9.9999997473787516E-05 && (double) Mathf.Abs(a.g - b.g) < 9.9999997473787516E-05 && (double) Mathf.Abs(a.b - b.b) < 9.9999997473787516E-05 && (double) Mathf.Abs(a.a - b.a) < 9.9999997473787516E-05;
  }
}
