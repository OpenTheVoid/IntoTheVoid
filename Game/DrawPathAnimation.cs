// Decompiled with JetBrains decompiler
// Type: DrawPathAnimation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class DrawPathAnimation : MonoBehaviour
{
  [Range(0.0f, 2f)]
  public float TimeScale = 0.7f;
  private float AnimationDuration = 0.1f;
  public bool Active = true;
  [Range(1f, 10f)]
  public int Step = 3;
  public Color HighLight = new Color(0.318f, 0.839f, 1f, 1f);
  [Range(1f, 10f)]
  public float FadeSpeed = 1f;
  private float fade;
  [Range(0.0f, 1f)]
  public float minAlpha = 0.22f;
  [Range(0.0f, 1f)]
  public float Interval = 0.6f;
  private List<SpriteRenderer> sprites = new List<SpriteRenderer>();

  public void setAnimationDuration(float duration) => this.AnimationDuration = duration;

  public void setHighlightColor(Color color) => this.HighLight = color;

  private void Start()
  {
    foreach (Component component in this.transform)
    {
      SpriteRenderer componentInChildren = component.GetComponentInChildren<SpriteRenderer>();
      if ((UnityEngine.Object) componentInChildren != (UnityEngine.Object) null)
        this.sprites.Add(componentInChildren);
    }
  }

  private float Remap(float x, float t1, float t2, float s1, float s2)
  {
    return (float) (((double) s2 - (double) s1) / ((double) t2 - (double) t1) * ((double) x - (double) t1)) + s1;
  }

  private void Update()
  {
    if (!this.Active && (double) this.fade <= 0.0 || this.sprites.Count == 0)
      return;
    if (this.Active)
      this.fade += Time.deltaTime * this.FadeSpeed;
    else
      this.fade -= Time.deltaTime * this.FadeSpeed;
    this.fade = Mathf.Clamp(this.fade, 0.0f, 1f);
    for (int index = 0; index < this.sprites.Count; ++index)
    {
      SpriteRenderer sprite = this.sprites[index];
      float a = this.Remap((float) Math.Sin((double) this.Step * ((double) Time.realtimeSinceStartup * (double) this.TimeScale - 0.10000000149011612 * (double) index)) - this.Interval, -1f, 1f, this.minAlpha, 1f) * this.fade;
      if ((double) Math.Abs(sprite.color.a - a) >= 0.0099999997764825821)
        sprite.color = new Color(this.HighLight.r, this.HighLight.g, this.HighLight.b, a);
    }
  }
}
