// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Internal.SpriteConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace ControlFreak2.Internal;

[Serializable]
public class SpriteConfig
{
  public bool enabled;
  public Sprite sprite;
  public Color color;
  public float scale;
  public float rotation;
  public Vector2 offset;
  public bool resetOffset;
  public bool resetRotation;
  public bool resetScale;
  [NonSerialized]
  public bool oneShotState;
  public float duration;
  public float baseTransitionTime;
  public float colorTransitionFactor;
  public float scaleTransitionFactor;
  public float rotationTransitionFactor;
  public float offsetTransitionFactor;

  public SpriteConfig()
  {
    this.enabled = true;
    this.color = Color.white;
    this.rotation = 0.0f;
    this.scale = 1f;
    this.duration = 0.1f;
    this.baseTransitionTime = 0.1f;
    this.colorTransitionFactor = 1f;
    this.scaleTransitionFactor = 1f;
    this.rotationTransitionFactor = 1f;
    this.offsetTransitionFactor = 1f;
    this.oneShotState = false;
  }

  public SpriteConfig(Sprite sprite, Color color)
    : this()
  {
    this.sprite = sprite;
    this.color = color;
  }

  public SpriteConfig(bool enabled, bool oneShot, float scale)
    : this()
  {
    this.scale = scale;
    this.enabled = enabled;
    this.oneShotState = oneShot;
    this.resetOffset = oneShot;
    this.resetScale = oneShot;
    this.resetRotation = oneShot;
  }
}
