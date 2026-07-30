// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.SurfaceSystem.SurfaceType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.SurfaceSystem;

public class SurfaceType : ScriptableObject
{
  [Tooltip("The SurfaceImpactEffects array maps the SurfaceImpact object with the SurfaceEffect object.")]
  [SerializeField]
  protected ImpactEffect[] m_ImpactEffects;
  [Tooltip("Does the SurfaceType allow footprints?")]
  [SerializeField]
  protected bool m_AllowFootprints = true;

  public ImpactEffect[] ImpactEffects => this.m_ImpactEffects;

  public bool AllowFootprints => this.m_AllowFootprints;
}
