// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.SurfaceSystem.ImpactEffect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.SurfaceSystem;

[Serializable]
public struct ImpactEffect
{
  [Tooltip("The SurfaceImpact which triggers the SurfaceEffect.")]
  [SerializeField]
  private SurfaceImpact m_SurfaceImpact;
  [Tooltip("The SurfaceEffect to spawn when triggered by the SurfaceImpact.")]
  [SerializeField]
  private SurfaceEffect m_SurfaceEffect;

  public SurfaceImpact SurfaceImpact => this.m_SurfaceImpact;

  public SurfaceEffect SurfaceEffect => this.m_SurfaceEffect;
}
