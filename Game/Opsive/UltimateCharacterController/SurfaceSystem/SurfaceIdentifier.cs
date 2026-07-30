// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.SurfaceSystem.SurfaceIdentifier
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.SurfaceSystem;

public class SurfaceIdentifier : MonoBehaviour
{
  [Tooltip("The SurfaceType of the object.")]
  [SerializeField]
  protected SurfaceType m_SurfaceType;
  [Tooltip("Are decals allowed on this object?")]
  [SerializeField]
  protected bool m_AllowDecals = true;

  public SurfaceType SurfaceType => this.m_SurfaceType;

  public bool AllowDecals => this.m_AllowDecals;
}
