// Decompiled with JetBrains decompiler
// Type: MyTimeline.DepthOfFieldEventBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

#nullable disable
namespace MyTimeline;

public class DepthOfFieldEventBehaviour : PlayableBehaviour
{
  public DepthOfField DepthOfField;
  public DepthOfFieldMode Mode;
  public float FocusDistance;
  public float FocalLength;
  public float Aperture;
  public float BladeCount;
  public float BladeCurvature;
  public float BladeRotation;
  private DepthOfFieldModeParameter _originalMode;
  private FloatParameter _originalFocusDistance = new FloatParameter(10f);
  private FloatParameter _originalFocalLength = new FloatParameter(50f);
  private FloatParameter _originalAperture = new FloatParameter(5.6f);
  private IntParameter _originalBladeCount = new IntParameter(5);
  private FloatParameter _originalBladeCurvature = new FloatParameter(1f);
  private FloatParameter _originalBladeRotation = new FloatParameter(0.0f);
  private readonly DepthOfFieldModeParameter _tempMode = new DepthOfFieldModeParameter(DepthOfFieldMode.Off, true);
  private readonly FloatParameter _tempFocusDistance = new FloatParameter(0.0f, true);
  private readonly FloatParameter _tempFocalLength = new FloatParameter(0.0f, true);
  private readonly FloatParameter _tempAperture = new FloatParameter(0.0f, true);
  private readonly IntParameter _tempBladeCount = new IntParameter(0, true);
  private readonly FloatParameter _tempBladeCurvature = new FloatParameter(0.0f, true);
  private readonly FloatParameter _tempBladeRotation = new FloatParameter(0.0f, true);

  public override void OnGraphStart(Playable playable) => this.RecordOriginalData();

  public override void OnGraphStop(Playable playable) => this.ResetVolumeData();

  public override void OnBehaviourPlay(Playable playable, FrameData info)
  {
    if ((Object) this.DepthOfField == (Object) null)
      return;
    this._tempMode.value = this.Mode;
    this.DepthOfField.mode.SetValue((VolumeParameter) this._tempMode);
  }

  public override void ProcessFrame(Playable playable, FrameData info, object playerData)
  {
    base.ProcessFrame(playable, info, playerData);
    int inputCount = PlayableExtensions.GetInputCount<Playable>(playable);
    if (inputCount == 0)
      return;
    int num1 = 0;
    int inputPort1 = -1;
    int inputPort2 = -1;
    bool flag = false;
    float t = 1f;
    for (int index = 0; index < inputCount; ++index)
    {
      float inputWeight = PlayableExtensions.GetInputWeight<Playable>(playable, index);
      if ((double) inputWeight > 0.0)
      {
        Playable input1 = PlayableExtensions.GetInput<Playable>(playable, index);
        if (PlayableExtensions.IsValid<Playable>(input1))
        {
          ScriptPlayable<DepthOfFieldEventBehaviour> playable1 = (ScriptPlayable<DepthOfFieldEventBehaviour>) input1;
          if (playable1.GetBehaviour() != null && PlayableExtensions.GetPlayState<Playable>(playable) == PlayState.Playing)
          {
            inputPort1 = inputPort2;
            inputPort2 = index;
            t = inputWeight;
            if (++num1 == 2)
            {
              Playable input2 = PlayableExtensions.GetInput<Playable>(playable, inputPort1);
              double f = PlayableExtensions.GetTime<ScriptPlayable<DepthOfFieldEventBehaviour>>(playable1) - PlayableExtensions.GetTime<Playable>(input2);
              flag = f > 1E-05;
              if ((double) Mathf.Abs((float) f) < 1E-05)
              {
                flag = PlayableExtensions.GetDuration<ScriptPlayable<DepthOfFieldEventBehaviour>>(playable1) < PlayableExtensions.GetDuration<Playable>(input2);
                break;
              }
              break;
            }
          }
        }
      }
    }
    if (num1 == 1 && (double) t < 1.0 && inputPort2 >= 0)
    {
      Playable input = PlayableExtensions.GetInput<Playable>(playable, inputPort2);
      if (PlayableExtensions.IsValid<Playable>(input) && PlayableExtensions.GetTime<Playable>(input) > PlayableExtensions.GetDuration<Playable>(input) * 0.5)
        flag = true;
    }
    if (flag)
    {
      int num2 = inputPort2;
      int num3 = inputPort1;
      inputPort1 = num2;
      inputPort2 = num3;
      t = 1f - t;
    }
    if (inputPort1 < 0 && inputPort2 < 0)
      return;
    DepthOfFieldEventBehaviour fieldEventBehaviour1 = (DepthOfFieldEventBehaviour) null;
    DepthOfFieldEventBehaviour fieldEventBehaviour2 = (DepthOfFieldEventBehaviour) null;
    DepthOfField depthOfField = (DepthOfField) null;
    if (inputPort1 >= 0)
    {
      Playable input = PlayableExtensions.GetInput<Playable>(playable, inputPort1);
      if (PlayableExtensions.IsValid<Playable>(input))
      {
        fieldEventBehaviour1 = ((ScriptPlayable<DepthOfFieldEventBehaviour>) input).GetBehaviour();
        depthOfField = fieldEventBehaviour1.DepthOfField;
      }
    }
    if (inputPort2 >= 0)
    {
      Playable input = PlayableExtensions.GetInput<Playable>(playable, inputPort2);
      if (PlayableExtensions.IsValid<Playable>(input))
      {
        fieldEventBehaviour2 = ((ScriptPlayable<DepthOfFieldEventBehaviour>) input).GetBehaviour();
        if ((Object) depthOfField == (Object) null)
          depthOfField = fieldEventBehaviour2.DepthOfField;
      }
    }
    if (fieldEventBehaviour1 == null && fieldEventBehaviour2 == null || (Object) depthOfField == (Object) null)
      return;
    float a1 = fieldEventBehaviour1 != null ? fieldEventBehaviour1.FocusDistance : 0.0f;
    float a2 = fieldEventBehaviour1 != null ? fieldEventBehaviour1.FocalLength : 0.0f;
    float a3 = fieldEventBehaviour1 != null ? fieldEventBehaviour1.Aperture : 0.0f;
    float a4 = fieldEventBehaviour1 != null ? fieldEventBehaviour1.BladeCount : 0.0f;
    float a5 = fieldEventBehaviour1 != null ? fieldEventBehaviour1.BladeCurvature : 0.0f;
    float a6 = fieldEventBehaviour1 != null ? fieldEventBehaviour1.BladeRotation : 0.0f;
    float b1 = fieldEventBehaviour2 != null ? fieldEventBehaviour2.FocusDistance : 0.0f;
    float b2 = fieldEventBehaviour2 != null ? fieldEventBehaviour2.FocalLength : 0.0f;
    float b3 = fieldEventBehaviour2 != null ? fieldEventBehaviour2.Aperture : 0.0f;
    float b4 = fieldEventBehaviour2 != null ? fieldEventBehaviour2.BladeCount : 0.0f;
    float b5 = fieldEventBehaviour2 != null ? fieldEventBehaviour2.BladeCurvature : 0.0f;
    float b6 = fieldEventBehaviour2 != null ? fieldEventBehaviour2.BladeRotation : 0.0f;
    this._tempFocusDistance.value = Mathf.Lerp(a1, b1, t);
    this._tempFocalLength.value = Mathf.Lerp(a2, b2, t);
    this._tempAperture.value = Mathf.Lerp(a3, b3, t);
    this._tempBladeCount.value = (int) Mathf.Lerp(a4, b4, t);
    this._tempBladeCurvature.value = Mathf.Lerp(a5, b5, t);
    this._tempBladeRotation.value = Mathf.Lerp(a6, b6, t);
    depthOfField.focusDistance.SetValue((VolumeParameter) this._tempFocusDistance);
    depthOfField.focalLength.SetValue((VolumeParameter) this._tempFocalLength);
    depthOfField.aperture.SetValue((VolumeParameter) this._tempAperture);
    depthOfField.bladeCount.SetValue((VolumeParameter) this._tempBladeCount);
    depthOfField.bladeCurvature.SetValue((VolumeParameter) this._tempBladeCurvature);
    depthOfField.bladeRotation.SetValue((VolumeParameter) this._tempBladeRotation);
    depthOfField.active = true;
  }

  private void RecordOriginalData()
  {
    if ((Object) this.DepthOfField == (Object) null)
      return;
    this._originalMode = this.DepthOfField.mode.CreateDeepCopy<DepthOfFieldModeParameter>();
    this._originalFocusDistance = (FloatParameter) this.DepthOfField.focusDistance.CreateDeepCopy<MinFloatParameter>();
    this._originalFocalLength = (FloatParameter) this.DepthOfField.focalLength.CreateDeepCopy<ClampedFloatParameter>();
    this._originalAperture = (FloatParameter) this.DepthOfField.aperture.CreateDeepCopy<ClampedFloatParameter>();
    this._originalBladeCount = (IntParameter) this.DepthOfField.bladeCount.CreateDeepCopy<ClampedIntParameter>();
    this._originalBladeCurvature = (FloatParameter) this.DepthOfField.bladeCurvature.CreateDeepCopy<ClampedFloatParameter>();
    this._originalBladeRotation = (FloatParameter) this.DepthOfField.bladeRotation.CreateDeepCopy<ClampedFloatParameter>();
  }

  private void ResetVolumeData()
  {
    if ((Object) this.DepthOfField == (Object) null)
      return;
    this.DepthOfField.mode.SetValue((VolumeParameter) this._originalMode);
    this.DepthOfField.focusDistance.SetValue((VolumeParameter) this._originalFocusDistance);
    this.DepthOfField.focalLength.SetValue((VolumeParameter) this._originalFocalLength);
    this.DepthOfField.aperture.SetValue((VolumeParameter) this._originalAperture);
    this.DepthOfField.bladeCount.SetValue((VolumeParameter) this._originalBladeCount);
    this.DepthOfField.bladeCurvature.SetValue((VolumeParameter) this._originalBladeCurvature);
    this.DepthOfField.bladeRotation.SetValue((VolumeParameter) this._originalBladeRotation);
  }
}
