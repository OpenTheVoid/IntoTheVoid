// Decompiled with JetBrains decompiler
// Type: MyTimeline.BloomEventBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
namespace MyTimeline;

[Serializable]
public class BloomEventBehaviour : PlayableBehaviour
{
  public bool useThreshold;
  public float threshold = 1f;
  public bool useIntensity;
  public float intensity = 1f;
  public bool useTint;
  public Color tint = Color.white;
  public bool useClamp;
  public float clamp = 65472f;
  public bool useScatter;
  [Range(0.0f, 1f)]
  public float scatter = 0.7f;
  public bool useHighQualityFiltering;
  public bool highQualityFiltering;
  public bool useSkipIterations;
  [Range(0.0f, 16f)]
  public int skipIterations;
  public bool useDirtTexture;
  public Texture dirtTexture;
  public bool useDirtIntensity;
  public float dirtIntensity;
}
