// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Internal.MultiTouchGestureThresholds
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace ControlFreak2.Internal;

[Serializable]
public class MultiTouchGestureThresholds : TouchGestureThresholds
{
  public float pinchDistThreshCm;
  public float pinchAnalogRangeCm;
  public float pinchDeltaRangeCm;
  public float pinchDigitalThreshCm;
  public float pinchScrollStepCm;
  public float pinchScrollMagnet;
  public float twistMinDistCm;
  public float twistAngleThresh;
  public float twistAnalogRange;
  public float twistDeltaRange;
  public float twistDigitalThresh;
  public float twistScrollStep;
  public float twistScrollMagnet;
  public float multiFingerTapMaxFingerDistCm;
  private float _pinchDistThreshPx;
  private float _pinchAnalogRangePx;
  private float _pinchDeltaRangePx;
  private float _pinchDigitalThreshPx;
  private float _pinchScrollStepPx;
  private float _twistMinDistPx;
  private float _multiFingerTapMaxFingerDistPx;

  public float pinchDistThreshPx => this._pinchDistThreshPx;

  public float pinchDistThreshPxSq => this._pinchDistThreshPx * this._pinchDistThreshPx;

  public float pinchAnalogRangePx => this._pinchAnalogRangePx;

  public float pinchAnalogRangePxSq => this._pinchAnalogRangePx * this._pinchAnalogRangePx;

  public float pinchDeltaRangePx => this._pinchDeltaRangePx;

  public float pinchDeltaRangePxSq => this._pinchDeltaRangePx * this._pinchDeltaRangePx;

  public float pinchDigitalThreshPx => this._pinchDigitalThreshPx;

  public float pinchDigitalThreshPxSq => this._pinchDigitalThreshPx * this._pinchDigitalThreshPx;

  public float pinchScrollStepPx => this._pinchScrollStepPx;

  public float pinchScrollStepPxSq => this._pinchScrollStepPx * this._pinchScrollStepPx;

  public float twistMinDistPx => this._twistMinDistPx;

  public float twistMinDistPxSq => this._twistMinDistPx * this._twistMinDistPx;

  public float multiFingerTapMaxFingerDistPx => this._multiFingerTapMaxFingerDistPx;

  public float multiFingerTapMaxFingerDistPxSq
  {
    get => this._multiFingerTapMaxFingerDistPx * this._multiFingerTapMaxFingerDistPx;
  }

  public MultiTouchGestureThresholds()
  {
    this.twistMinDistCm = 0.5f;
    this._twistMinDistPx = 2f;
    this.twistAngleThresh = 2f;
    this.twistDigitalThresh = 25f;
    this.twistAnalogRange = 45f;
    this.twistDeltaRange = 90f;
    this.pinchAnalogRangeCm = 1.5f;
    this._pinchAnalogRangePx = 30f;
    this.pinchDeltaRangeCm = 2.5f;
    this._pinchDeltaRangePx = 60f;
    this.pinchDistThreshCm = 0.2f;
    this._pinchDistThreshPx = 2f;
    this.pinchDigitalThreshCm = 1f;
    this._pinchDigitalThreshPx = 20f;
    this.pinchScrollStepCm = 0.5f;
    this._pinchScrollStepPx = 10f;
    this.twistScrollStep = 30f;
    this.multiFingerTapMaxFingerDistCm = 3f;
    this._multiFingerTapMaxFingerDistPx = 90f;
  }

  protected override void OnRecalc(float dpcm)
  {
    base.OnRecalc(dpcm);
    this._pinchDistThreshPx = Mathf.Max(2f, this.pinchDistThreshCm * dpcm);
    this._pinchDigitalThreshPx = Mathf.Max(2f, this.pinchDigitalThreshCm * dpcm);
    this._twistMinDistPx = Mathf.Max(2f, this.twistMinDistCm * dpcm);
    this._pinchAnalogRangePx = Mathf.Max(2f, this.pinchAnalogRangeCm * dpcm);
    this._pinchDeltaRangePx = Mathf.Max(2f, this.pinchDeltaRangeCm * dpcm);
    this._multiFingerTapMaxFingerDistPx = Mathf.Max(2f, this.multiFingerTapMaxFingerDistCm * dpcm);
    this._pinchScrollStepPx = Mathf.Max(2f, this.pinchScrollStepCm * dpcm);
  }
}
