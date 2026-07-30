// Decompiled with JetBrains decompiler
// Type: RadialBlurEventBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;

#nullable disable
public class RadialBlurEventBehaviour : PlayableBehaviour
{
  public float blurRadius;
  public float blurRange;
  public int loopStep;
  public ClampedFloatParameter ParamBlurRadius = new ClampedFloatParameter(1f, -10f, 10f);
  public ClampedFloatParameter ParamBlurRange = new ClampedFloatParameter(0.0f, 0.0f, 5f);
  public ClampedIntParameter ParamLoopStep = new ClampedIntParameter(3, 0, 10);
  public ClampedFloatParameter ParamRadialCenterX = new ClampedFloatParameter(0.5f, 0.0f, 1f);
  public ClampedFloatParameter ParamRadialCenterY = new ClampedFloatParameter(0.5f, 0.0f, 1f);
  public RadialBlur radialBlur;
  public float radialCenterX;
  public float radialCenterY;

  public override void OnGraphStart(Playable playable)
  {
    base.OnGraphStart(playable);
    if (!(bool) (UnityEngine.Object) this.radialBlur)
      return;
    this.radialBlur.active = true;
  }

  public override void OnGraphStop(Playable playable)
  {
    base.OnGraphStop(playable);
    if (!(bool) (UnityEngine.Object) this.radialBlur)
      return;
    this.radialBlur.active = false;
  }

  public override void OnBehaviourPlay(Playable playable, FrameData info)
  {
    base.OnBehaviourPlay(playable, info);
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
      ScriptPlayable<RadialBlurEventBehaviour> input1 = (ScriptPlayable<RadialBlurEventBehaviour>) PlayableExtensions.GetInput<Playable>(playable, index);
      if (input1.GetBehaviour() != null && PlayableExtensions.GetPlayState<Playable>(playable) == PlayState.Playing && (double) inputWeight > 0.0)
      {
        inputPort1 = inputPort2;
        inputPort2 = index;
        t = inputWeight;
        if (++num1 == 2)
        {
          Playable input2 = PlayableExtensions.GetInput<Playable>(playable, inputPort1);
          flag = PlayableExtensions.GetTime<ScriptPlayable<RadialBlurEventBehaviour>>(input1) >= PlayableExtensions.GetTime<Playable>(input2);
          if (PlayableExtensions.GetTime<ScriptPlayable<RadialBlurEventBehaviour>>(input1) == PlayableExtensions.GetTime<Playable>(input2))
          {
            flag = PlayableExtensions.GetDuration<ScriptPlayable<RadialBlurEventBehaviour>>(input1) < PlayableExtensions.GetDuration<Playable>(input2);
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
    RadialBlur radialBlur = (RadialBlur) null;
    float a1 = 0.0f;
    float a2 = 0.0f;
    float a3 = 0.0f;
    float a4 = 0.0f;
    float a5 = 0.0f;
    if (inputPort1 >= 0)
    {
      RadialBlurEventBehaviour behaviour = ((ScriptPlayable<RadialBlurEventBehaviour>) PlayableExtensions.GetInput<Playable>(playable, inputPort1)).GetBehaviour();
      a1 = behaviour.radialCenterX;
      a2 = behaviour.radialCenterY;
      a3 = behaviour.blurRadius;
      a4 = behaviour.blurRange;
      a5 = (float) behaviour.loopStep;
      radialBlur = behaviour.radialBlur;
    }
    float b1 = 0.0f;
    float b2 = 0.0f;
    float b3 = 0.0f;
    float b4 = 0.0f;
    float b5 = 0.0f;
    if (inputPort2 >= 0)
    {
      RadialBlurEventBehaviour behaviour = ((ScriptPlayable<RadialBlurEventBehaviour>) PlayableExtensions.GetInput<Playable>(playable, inputPort2)).GetBehaviour();
      b1 = behaviour.radialCenterX;
      b2 = behaviour.radialCenterY;
      b3 = behaviour.blurRadius;
      b4 = behaviour.blurRange;
      b5 = (float) behaviour.loopStep;
      if (!(bool) (UnityEngine.Object) radialBlur)
        radialBlur = behaviour.radialBlur;
    }
    this.ParamRadialCenterX.value = Mathf.Lerp(a1, b1, t);
    this.ParamRadialCenterY.value = Mathf.Lerp(a2, b2, t);
    this.ParamBlurRadius.value = Mathf.Lerp(a3, b3, t);
    this.ParamBlurRange.value = Mathf.Lerp(a4, b4, t);
    this.ParamLoopStep.value = Convert.ToInt32(Mathf.Lerp(a5, b5, t));
    if ((bool) (UnityEngine.Object) radialBlur)
    {
      radialBlur.radialCenterX.SetValue((VolumeParameter) this.ParamRadialCenterX);
      radialBlur.radialCenterY.SetValue((VolumeParameter) this.ParamRadialCenterY);
      radialBlur.blurRadius.SetValue((VolumeParameter) this.ParamBlurRadius);
      radialBlur.blurRange.SetValue((VolumeParameter) this.ParamBlurRange);
      radialBlur.loopStep.SetValue((VolumeParameter) this.ParamLoopStep);
    }
    if (!(bool) (UnityEngine.Object) this.radialBlur)
      return;
    this.radialBlur.active = true;
  }
}
