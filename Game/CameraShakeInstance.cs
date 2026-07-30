// Decompiled with JetBrains decompiler
// Type: CameraShakeInstance
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
public class CameraShakeInstance : IReference
{
  public float Magnitude;
  public float Roughness;
  public Vector3 PositionInfluence;
  public Vector3 RotationInfluence;
  public bool DeleteOnInactive = true;
  private float roughMod = 1f;
  private float magnMod = 1f;
  private float fadeOutDuration;
  private float fadeInDuration;
  private float sustainDuration;
  private bool usePerlinNoise;
  private bool sustain;
  private float currentFadeTime;
  private float tick;
  private Vector3 amt;

  public CameraShakeInstance()
  {
    this.Magnitude = 0.0f;
    this.Roughness = 0.0f;
    this.PositionInfluence = Vector3.zero;
    this.RotationInfluence = Vector3.zero;
    this.DeleteOnInactive = true;
    this.roughMod = 1f;
    this.magnMod = 1f;
    this.fadeOutDuration = 0.0f;
    this.fadeInDuration = 0.0f;
    this.sustainDuration = 0.0f;
    this.usePerlinNoise = false;
    this.sustain = false;
    this.currentFadeTime = 0.0f;
    this.tick = 0.0f;
    this.amt = Vector3.zero;
  }

  public void Init(
    float magnitude,
    float roughness,
    float fadeInTime,
    float fadeOutTime,
    bool usePerlinNoise = true)
  {
    this.Magnitude = magnitude;
    this.Roughness = roughness;
    this.fadeInDuration = fadeInTime;
    this.fadeOutDuration = fadeOutTime;
    this.usePerlinNoise = usePerlinNoise;
    if ((double) fadeInTime > 0.0)
    {
      this.sustain = true;
      this.currentFadeTime = 0.0f;
    }
    else
    {
      this.sustain = false;
      this.currentFadeTime = 1f;
    }
    this.tick = usePerlinNoise ? (float) Random.Range(-100, 100) : 0.0f;
  }

  public void Init(
    float magnitude,
    float roughness,
    float fadeInTime,
    float sustainTime,
    float fadeOutTime,
    bool usePerlinNoise = true)
  {
    this.Magnitude = magnitude;
    this.Roughness = roughness;
    this.fadeInDuration = fadeInTime;
    this.sustainDuration = sustainTime;
    this.fadeOutDuration = fadeOutTime;
    this.usePerlinNoise = usePerlinNoise;
    if ((double) fadeInTime > 0.0)
    {
      this.sustain = true;
      this.currentFadeTime = 0.0f;
    }
    else if ((double) sustainTime > 0.0)
    {
      this.sustain = true;
      this.currentFadeTime = 1f;
    }
    else
    {
      this.sustain = false;
      this.currentFadeTime = 1f;
    }
    this.tick = usePerlinNoise ? (float) Random.Range(-100, 100) : 0.0f;
  }

  public void Init(float magnitude, float roughness, bool usePerlinNoise = true)
  {
    this.Magnitude = magnitude;
    this.Roughness = roughness;
    this.sustain = true;
    this.tick = usePerlinNoise ? (float) Random.Range(-100, 100) : 0.0f;
  }

  public Vector3 UpdateShake()
  {
    if (this.usePerlinNoise)
    {
      this.amt.x = Mathf.PerlinNoise(this.tick, 0.0f) - 0.5f;
      this.amt.y = Mathf.PerlinNoise(0.0f, this.tick) - 0.5f;
      this.amt.z = Mathf.PerlinNoise(this.tick, this.tick) - 0.5f;
    }
    else
    {
      this.amt.x = Mathf.Sin((float) ((double) this.tick * 2.0 * 3.1415927410125732)) * 0.5f;
      this.amt.y = Mathf.Sin((float) ((double) this.tick * 2.0 * 3.1415927410125732)) * 0.5f;
      this.amt.z = Mathf.Sin((float) ((double) this.tick * 2.0 * 3.1415927410125732)) * 0.5f;
    }
    if ((double) this.fadeInDuration > 0.0 && this.sustain)
    {
      if ((double) this.currentFadeTime < 1.0)
        this.currentFadeTime += Time.deltaTime / this.fadeInDuration;
      else if ((double) this.sustainDuration > 0.0)
        this.sustainDuration -= Time.deltaTime;
      else if ((double) this.fadeOutDuration > 0.0)
        this.sustain = false;
    }
    if (!this.sustain)
      this.currentFadeTime -= Time.deltaTime / this.fadeOutDuration;
    if (this.sustain)
      this.tick += Time.deltaTime * this.Roughness * this.roughMod;
    else
      this.tick += Time.deltaTime * this.Roughness * this.roughMod * this.currentFadeTime;
    return this.amt * this.Magnitude * this.magnMod * this.currentFadeTime;
  }

  public void StartFadeOut(float fadeOutTime)
  {
    if ((double) fadeOutTime == 0.0)
      this.currentFadeTime = 0.0f;
    this.fadeOutDuration = fadeOutTime;
    this.fadeInDuration = 0.0f;
    this.sustain = false;
  }

  public void StartFadeIn(float fadeInTime)
  {
    if ((double) fadeInTime == 0.0)
      this.currentFadeTime = 1f;
    this.fadeInDuration = fadeInTime;
    this.fadeOutDuration = 0.0f;
    this.sustain = true;
  }

  public float ScaleRoughness
  {
    get => this.roughMod;
    set => this.roughMod = value;
  }

  public float ScaleMagnitude
  {
    get => this.magnMod;
    set => this.magnMod = value;
  }

  public float NormalizedFadeTime => this.currentFadeTime;

  private bool IsShaking => (double) this.currentFadeTime > 0.0 || this.sustain;

  private bool IsFadingOut => !this.sustain && (double) this.currentFadeTime > 0.0;

  private bool IsFadingIn
  {
    get
    {
      return (double) this.currentFadeTime < 1.0 && this.sustain && (double) this.fadeInDuration > 0.0;
    }
  }

  public CameraShakeState CurrentState
  {
    get
    {
      if (this.IsFadingIn)
        return CameraShakeState.FadingIn;
      if (this.IsFadingOut)
        return CameraShakeState.FadingOut;
      return this.IsShaking ? CameraShakeState.Sustained : CameraShakeState.Inactive;
    }
  }

  public void Clear()
  {
    this.Magnitude = 0.0f;
    this.Roughness = 0.0f;
    this.PositionInfluence = Vector3.zero;
    this.RotationInfluence = Vector3.zero;
    this.DeleteOnInactive = true;
    this.roughMod = 1f;
    this.magnMod = 1f;
    this.fadeOutDuration = 0.0f;
    this.fadeInDuration = 0.0f;
    this.sustainDuration = 0.0f;
    this.usePerlinNoise = false;
    this.sustain = false;
    this.currentFadeTime = 0.0f;
    this.tick = 0.0f;
    this.amt = Vector3.zero;
  }
}
