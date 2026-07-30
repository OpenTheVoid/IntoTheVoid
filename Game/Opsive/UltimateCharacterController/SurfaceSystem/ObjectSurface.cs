// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.SurfaceSystem.ObjectSurface
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.SurfaceSystem;

[Serializable]
public struct ObjectSurface
{
  [Tooltip("The type of surface represented.")]
  [SerializeField]
  private SurfaceType m_SurfaceType;
  [Tooltip("The textures which go along with the specified SurfaceType.")]
  [SerializeField]
  private UVTexture[] m_UVTextures;

  public SurfaceType SurfaceType
  {
    get => this.m_SurfaceType;
    set => this.m_SurfaceType = value;
  }

  public UVTexture[] UVTextures
  {
    get => this.m_UVTextures;
    set => this.m_UVTextures = value;
  }
}
