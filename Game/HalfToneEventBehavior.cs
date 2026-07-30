// Decompiled with JetBrains decompiler
// Type: HalfToneEventBehavior
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

#nullable disable
public class HalfToneEventBehavior : PlayableBehaviour
{
  public float blurRange;
  public Color color01;
  public Color color02;
  [Header("ColorAdjustments")]
  public ColorAdjustments colorAdjustments;
  [Header("ȥɫ")]
  public float deColor;
  public int downSample;
  [Header("x_Frequency y:_RGBSplit, z:Amount")]
  public Vector3 glitchParam;
  public bool glitchVertical;
  public HalfTone halfTone;
  [Header("x:HalfToneFactor y:SourceFactor, z:lightness")]
  public Vector4 halfToneParam;
  [Header("ģ��")]
  public int loopStep;
  public HalfTone.PostTypes mode;
  public FloatParameter originBlurRange = (FloatParameter) new ClampedFloatParameter(1.5f, 0.0f, 10f);
  private ColorParameter originColor01 = new ColorParameter(Color.black, true);
  private ColorParameter originColor02 = new ColorParameter(Color.black, true);
  private ClampedFloatParameter originDeColor = new ClampedFloatParameter(1f, 0.0f, 1f);
  public ClampedIntParameter originDownSmaple = new ClampedIntParameter(1, 1, 8);
  private Vector3Parameter originGlitch = new Vector3Parameter(Vector3.one);
  private BoolParameter originGlitchVertical = new BoolParameter(false);
  private Vector4Parameter originHalfTone = new Vector4Parameter(Vector4.one);
  public ClampedIntParameter originLoopStep = new ClampedIntParameter(1, 0, 4);
  private HalfTone.HalfToneModeParameter originMode = new HalfTone.HalfToneModeParameter(HalfTone.PostTypes.None);
  public FloatParameter originPostExposure = new FloatParameter(0.0f);
  public float postExposure;
  public bool postExposureActive;

  public override void OnGraphStart(Playable playable)
  {
    base.OnGraphStart(playable);
    if ((bool) (UnityEngine.Object) this.halfTone)
    {
      this.originMode = this.halfTone.mode.CreateDeepCopy<HalfTone.HalfToneModeParameter>();
      this.originDeColor = this.halfTone.deColor.CreateDeepCopy<ClampedFloatParameter>();
      this.originColor01 = this.halfTone.color01.CreateDeepCopy<ColorParameter>();
      this.originColor02 = this.halfTone.color02.CreateDeepCopy<ColorParameter>();
      this.originHalfTone = this.halfTone.halfToneParams.CreateDeepCopy<Vector4Parameter>();
      this.originGlitch = this.halfTone.glitchParams.CreateDeepCopy<Vector3Parameter>();
      this.originGlitchVertical = this.halfTone.glitchVertical.CreateDeepCopy<BoolParameter>();
      this.originLoopStep = this.halfTone.loopStep.CreateDeepCopy<ClampedIntParameter>();
      this.originDownSmaple = this.halfTone.downSmaple.CreateDeepCopy<ClampedIntParameter>();
      this.originBlurRange = this.halfTone.blurRange.CreateDeepCopy<FloatParameter>();
    }
    if (!(bool) (UnityEngine.Object) this.colorAdjustments)
      return;
    this.originPostExposure = this.colorAdjustments.postExposure.CreateDeepCopy<FloatParameter>();
  }

  public override void OnGraphStop(Playable playable)
  {
    base.OnGraphStop(playable);
    if ((bool) (UnityEngine.Object) this.halfTone)
    {
      this.halfTone.SetMode(this.originMode);
      this.halfTone.SetDeColor(this.originDeColor);
      this.halfTone.SetColor(this.originColor01, 1);
      this.halfTone.SetColor(this.originColor02, 2);
      this.halfTone.SetHalfToneParams(this.originHalfTone);
      this.halfTone.SetGlitchParams(this.originGlitch);
      this.halfTone.SetGlitchVertical(this.originGlitchVertical);
      this.halfTone.SetLoopStep(this.originLoopStep);
      this.halfTone.SetDownSample(this.originDownSmaple);
      this.halfTone.SetBlurRange(this.originBlurRange);
      this.halfTone.active = false;
    }
    if ((bool) (UnityEngine.Object) this.colorAdjustments)
      this.colorAdjustments.postExposure.SetValue((VolumeParameter) this.originPostExposure);
    this.Clear();
  }

  public override void OnBehaviourPlay(Playable playable, FrameData info)
  {
    if (!(bool) (UnityEngine.Object) this.halfTone)
      return;
    this.halfTone.SetMode(new HalfTone.HalfToneModeParameter(this.mode));
    this.halfTone.SetGlitchVertical(new BoolParameter(this.glitchVertical));
  }

  public override void ProcessFrame(Playable playable, FrameData info, object playerData)
  {
    base.ProcessFrame(playable, info, playerData);
    int num1 = 0;
    int inputPort1 = -1;
    int inputPort2 = -1;
    bool flag = false;
    float t = 1f;
    for (int index = 0; index < PlayableExtensions.GetInputCount<Playable>(playable); ++index)
    {
      float inputWeight = PlayableExtensions.GetInputWeight<Playable>(playable, index);
      ScriptPlayable<HalfToneEventBehavior> input1 = (ScriptPlayable<HalfToneEventBehavior>) PlayableExtensions.GetInput<Playable>(playable, index);
      if (input1.GetBehaviour() != null && PlayableExtensions.GetPlayState<Playable>(playable) == PlayState.Playing && (double) inputWeight > 0.0)
      {
        inputPort1 = inputPort2;
        inputPort2 = index;
        t = inputWeight;
        if (++num1 == 2)
        {
          Playable input2 = PlayableExtensions.GetInput<Playable>(playable, inputPort1);
          flag = PlayableExtensions.GetTime<ScriptPlayable<HalfToneEventBehavior>>(input1) >= PlayableExtensions.GetTime<Playable>(input2);
          if (PlayableExtensions.GetTime<ScriptPlayable<HalfToneEventBehavior>>(input1) == PlayableExtensions.GetTime<Playable>(input2))
          {
            flag = PlayableExtensions.GetDuration<ScriptPlayable<HalfToneEventBehavior>>(input1) < PlayableExtensions.GetDuration<Playable>(input2);
            break;
          }
          break;
        }
      }
    }
    if (num1 == 1 && (double) t < 1.0 && PlayableExtensions.GetTime<Playable>(PlayableExtensions.GetInput<Playable>(playable, inputPort2)) > PlayableExtensions.GetDuration<Playable>(PlayableExtensions.GetInput<Playable>(playable, inputPort2)) / 2.0)
      flag = true;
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
    HalfTone halfTone = (HalfTone) null;
    ColorAdjustments colorAdjustments = (ColorAdjustments) null;
    Vector4 a1 = Vector4.zero;
    Vector3 a2 = Vector3.zero;
    float a3 = 0.0f;
    Color a4 = new Color();
    Color a5 = new Color();
    int a6 = 0;
    int a7 = 0;
    float a8 = 0.0f;
    float a9 = 0.0f;
    if (inputPort1 >= 0)
    {
      HalfToneEventBehavior behaviour = ((ScriptPlayable<HalfToneEventBehavior>) PlayableExtensions.GetInput<Playable>(playable, inputPort1)).GetBehaviour();
      a1 = behaviour.halfToneParam;
      a2 = behaviour.glitchParam;
      a3 = behaviour.deColor;
      a4 = behaviour.color01;
      a5 = behaviour.color02;
      a6 = behaviour.loopStep;
      a7 = behaviour.downSample;
      a8 = behaviour.blurRange;
      a9 = behaviour.postExposure;
      halfTone = behaviour.halfTone;
      colorAdjustments = behaviour.colorAdjustments;
    }
    Vector4 b1 = Vector4.zero;
    Vector3 b2 = Vector3.zero;
    float b3 = 0.0f;
    Color b4 = new Color();
    Color b5 = new Color();
    int b6 = 0;
    int b7 = 0;
    float b8 = 0.0f;
    float b9 = 0.0f;
    if (inputPort2 >= 0)
    {
      HalfToneEventBehavior behaviour = ((ScriptPlayable<HalfToneEventBehavior>) PlayableExtensions.GetInput<Playable>(playable, inputPort2)).GetBehaviour();
      b1 = behaviour.halfToneParam;
      b2 = behaviour.glitchParam;
      b3 = behaviour.deColor;
      b4 = behaviour.color01;
      b5 = behaviour.color02;
      b6 = behaviour.loopStep;
      b7 = behaviour.downSample;
      b8 = behaviour.blurRange;
      b9 = behaviour.postExposure;
      if (!(bool) (UnityEngine.Object) halfTone)
        halfTone = behaviour.halfTone;
      if (!(bool) (UnityEngine.Object) colorAdjustments)
        colorAdjustments = behaviour.colorAdjustments;
    }
    Vector4Parameter vector4Parameter = new Vector4Parameter(Vector4.Lerp(a1, b1, t));
    if ((bool) (UnityEngine.Object) halfTone)
      halfTone.SetHalfToneParams(vector4Parameter);
    Vector3Parameter vector3Parameter = new Vector3Parameter((Vector3) Vector4.Lerp((Vector4) a2, (Vector4) b2, t));
    if ((bool) (UnityEngine.Object) halfTone)
      halfTone.SetGlitchParams(vector3Parameter);
    float num4 = Mathf.Lerp(a3, b3, t);
    Color color1 = Color.Lerp(a4, b4, t);
    Color color2 = Color.Lerp(a5, b5, t);
    ClampedFloatParameter clampedFloatParameter = new ClampedFloatParameter(num4, 0.0f, 1f);
    ColorParameter colorParameter1 = new ColorParameter(color1, true);
    ColorParameter colorParameter2 = new ColorParameter(color2, true);
    if ((bool) (UnityEngine.Object) halfTone)
    {
      halfTone.SetDeColor(clampedFloatParameter);
      halfTone.SetColor(colorParameter1, 1);
      halfTone.SetColor(colorParameter2, 2);
    }
    double num5 = (double) Mathf.Lerp((float) a6, (float) b6, t);
    float num6 = Mathf.Lerp((float) a7, (float) b7, t);
    float num7 = Mathf.Lerp(a8, b8, t);
    ClampedIntParameter clampedIntParameter1 = new ClampedIntParameter(Convert.ToInt32((float) num5), 0, 4);
    ClampedIntParameter clampedIntParameter2 = new ClampedIntParameter(Convert.ToInt32(num6), 1, 8);
    FloatParameter floatParameter = (FloatParameter) new ClampedFloatParameter(num7, 0.0f, 10f);
    if ((bool) (UnityEngine.Object) halfTone)
    {
      halfTone.SetLoopStep(clampedIntParameter1);
      halfTone.SetDownSample(clampedIntParameter2);
      halfTone.SetBlurRange(floatParameter);
    }
    float num8 = Mathf.Lerp(a9, b9, t);
    if ((bool) (UnityEngine.Object) colorAdjustments)
    {
      colorAdjustments.postExposure.value = num8;
      colorAdjustments.postExposure.overrideState = true;
    }
    if (!(bool) (UnityEngine.Object) this.halfTone)
      return;
    this.halfTone.active = true;
  }

  private void Clear()
  {
    this.originMode = (HalfTone.HalfToneModeParameter) null;
    this.originDeColor = (ClampedFloatParameter) null;
    this.originColor01 = (ColorParameter) null;
    this.originColor02 = (ColorParameter) null;
    this.originHalfTone = (Vector4Parameter) null;
    this.originGlitch = (Vector3Parameter) null;
    this.originGlitchVertical = (BoolParameter) null;
    this.originLoopStep = (ClampedIntParameter) null;
    this.originDownSmaple = (ClampedIntParameter) null;
    this.originBlurRange = (FloatParameter) null;
    this.originPostExposure = (FloatParameter) null;
  }
}
