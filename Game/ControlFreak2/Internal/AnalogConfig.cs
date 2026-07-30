// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Internal.AnalogConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace ControlFreak2.Internal;

[Serializable]
public class AnalogConfig
{
  public float analogDeadZone;
  public float analogEndZone;
  public float analogRangeStartValue;
  public float digitalEnterThresh;
  public float digitalLeaveThresh;
  public float digitalToAnalogPressSpeed;
  public float digitalToAnalogReleaseSpeed;
  public const float DIGITAL_TO_ANALOG_SMOOTHING_TIME = 0.2f;
  public bool useRamp;
  public AnimationCurve ramp;
  private const float MIN_DIGITAL_DEADZONE = 0.05f;
  private const float MAX_DIGITAL_DEADZONE = 0.9f;
  private const float MIN_ANALOG_DEADZONE = 0.0f;
  private const float MAX_ANALOG_DEADZONE = 0.9f;
  private const float MIN_ANALOG_ENDZONE = 0.1f;
  private const float MAX_ANALOG_ENDZONE = 1f;
  private const float MAX_DIGI_LEAVE_MARGIN = 0.1f;
  private const float MIN_DIGI_LEAVE_THRESH = 0.1f;

  public AnalogConfig()
  {
    this.analogDeadZone = 0.1f;
    this.analogEndZone = 1f;
    this.analogRangeStartValue = 0.0f;
    this.digitalEnterThresh = 0.5f;
    this.digitalLeaveThresh = 0.2f;
    this.digitalToAnalogPressSpeed = 0.5f;
    this.digitalToAnalogReleaseSpeed = 0.5f;
    this.ramp = new AnimationCurve(new Keyframe[3]
    {
      new Keyframe(0.0f, 0.0f),
      new Keyframe(0.5f, 0.5f),
      new Keyframe(1f, 1f)
    });
  }

  public float GetAnalogVal(float rawVal)
  {
    float num1 = Mathf.Abs(rawVal);
    if ((double) num1 <= (double) this.analogDeadZone)
      return 0.0f;
    if ((double) num1 >= (double) this.analogEndZone)
      return (double) rawVal >= 0.0 ? 1f : -1f;
    float num2 = (float) (((double) num1 - (double) this.analogDeadZone) / ((double) this.analogEndZone - (double) this.analogDeadZone));
    float num3 = !this.useRamp || this.ramp == null ? Mathf.Lerp(this.analogRangeStartValue, 1f, num2) : Mathf.Clamp01(this.ramp.Evaluate(num2));
    return (double) rawVal < 0.0 ? -num3 : num3;
  }

  public int GetSignedDigitalVal(float rawVal, int prevDigiVal)
  {
    return (double) rawVal >= 0.0 ? ((double) rawVal <= (prevDigiVal == 1 ? (double) this.digitalLeaveThresh : (double) this.digitalEnterThresh) ? 0 : 1) : ((double) rawVal >= (prevDigiVal == -1 ? -(double) this.digitalLeaveThresh : -(double) this.digitalEnterThresh) ? 0 : -1);
  }

  public bool GetDigitalVal(float rawVal, bool prevDigiVal)
  {
    return (double) rawVal > (prevDigiVal ? (double) this.digitalLeaveThresh : (double) this.digitalEnterThresh);
  }

  public float AnimateDigitalToAnalog(float curVal, float targetVal, bool pressed)
  {
    return CFUtils.SmoothTowards(curVal, targetVal, (float) ((pressed ? (double) this.digitalToAnalogPressSpeed : (double) this.digitalToAnalogReleaseSpeed) * 0.20000000298023224), CFUtils.realDeltaTime, 1f / 1000f);
  }
}
