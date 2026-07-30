// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.SurfaceSystem.UVTexture
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.SurfaceSystem;

[Serializable]
public struct UVTexture
{
  [Tooltip("The texture to map the UV coordinates to.")]
  [SerializeField]
  private Texture m_Texture;
  [Tooltip("The UV coordinates of the texture.")]
  [SerializeField]
  private Rect m_UV;

  public Texture Texture
  {
    get => this.m_Texture;
    set => this.m_Texture = value;
  }

  public Rect UV
  {
    get => this.m_UV;
    set => this.m_UV = value;
  }
}
