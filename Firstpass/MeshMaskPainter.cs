// Decompiled with JetBrains decompiler
// Type: MeshMaskPainter
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (MeshCollider))]
public class MeshMaskPainter : MonoBehaviour
{
  public Texture2D targetTexture;
  public Vector2 tiling = Vector2.one;
  public Vector2 offset = Vector2.zero;
  [Range(1f, 20f)]
  public float brushRadius = 5f;
  [Range(0.0f, 1f)]
  public float brushStrength = 1f;
  [Range(0.0f, 1f)]
  public float brushHardness = 0.8f;
  public MeshMaskPainter.Channel channels = MeshMaskPainter.Channel.R;
  [HideInInspector]
  public bool painting;
  [SerializeField]
  public LayerMask layerMask = (LayerMask) 0;
  public MeshMaskPainter.RTResoluton rtResolution = MeshMaskPainter.RTResoluton.Res1024;

  public void ClearTexture(Color clearColor)
  {
    if ((UnityEngine.Object) this.targetTexture == (UnityEngine.Object) null)
      return;
    Color[] pixels = this.targetTexture.GetPixels();
    for (int index = 0; index < pixels.Length; ++index)
      pixels[index] = clearColor;
    this.targetTexture.SetPixels(pixels);
    this.targetTexture.Apply();
  }

  public enum RTResoluton
  {
    Res512 = 512, // 0x00000200
    Res1024 = 1024, // 0x00000400
    Res2048 = 2048, // 0x00000800
    Res4096 = 4096, // 0x00001000
  }

  [Flags]
  public enum Channel
  {
    None = 0,
    R = 1,
    G = 2,
    B = 4,
    A = 8,
    All = A | B | G | R, // 0x0000000F
  }
}
