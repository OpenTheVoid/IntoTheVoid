// Decompiled with JetBrains decompiler
// Type: Exploder.FragmentSFX
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
namespace Exploder;

[Serializable]
public class FragmentSFX
{
  public GameObject FragmentEmitter;
  public int ChanceToPlay = 100;
  public bool PlayOnlyOnce;
  public bool MixMultipleSounds;
  public int EmitersMax;
  public float ParticleTimeout;

  public FragmentSFX Clone()
  {
    return new FragmentSFX()
    {
      FragmentEmitter = this.FragmentEmitter,
      ChanceToPlay = this.ChanceToPlay,
      PlayOnlyOnce = this.PlayOnlyOnce,
      MixMultipleSounds = this.MixMultipleSounds,
      EmitersMax = this.EmitersMax,
      ParticleTimeout = this.ParticleTimeout
    };
  }
}
