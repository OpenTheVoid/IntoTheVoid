// Decompiled with JetBrains decompiler
// Type: PostOutLineEventBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;

#nullable disable
public class PostOutLineEventBehaviour : PlayableBehaviour
{
  public ColorParameter color = new ColorParameter(Color.white, true, false, false);
  public ClampedFloatParameter depthNormalThreshold = new ClampedFloatParameter(0.5f, 0.0f, 1f);
  public ClampedFloatParameter depthNormalThresholdScale = new ClampedFloatParameter(7f, 0.0f, 20f);
  public ClampedFloatParameter depthThreshold = new ClampedFloatParameter(1.5f, -10f, 20f);
  public ClampedFloatParameter normalThreshold = new ClampedFloatParameter(0.4f, 0.0f, 1f);
  public ColorParameter originColor = new ColorParameter(Color.white, true, false, false);
  public ClampedFloatParameter originDepthNormalThreshold = new ClampedFloatParameter(0.5f, 0.0f, 1f);
  public ClampedFloatParameter originDepthNormalThresholdScale = new ClampedFloatParameter(7f, 0.0f, 20f);
  public ClampedFloatParameter originDepthThreshold = new ClampedFloatParameter(1.5f, -10f, 20f);
  public ClampedFloatParameter originNormalThreshold = new ClampedFloatParameter(0.4f, 0.0f, 1f);
  public ClampedFloatParameter originScale = new ClampedFloatParameter(1f, -10f, 10f);
  public BoolParameter originToggle = new BoolParameter(true);
  public PostOutLine postOutLine;
  public ClampedFloatParameter scale = new ClampedFloatParameter(1f, -10f, 10f);
  public BoolParameter toggle = new BoolParameter(true);

  public override void OnGraphStart(Playable playable)
  {
    base.OnGraphStart(playable);
    this.RecordOriginalData();
  }

  public override void OnGraphStop(Playable playable)
  {
    base.OnGraphStop(playable);
    this.ResetVolumeData();
  }

  public override void OnBehaviourPlay(Playable playable, FrameData info)
  {
    base.OnBehaviourPlay(playable, info);
    if ((Object) this.postOutLine == (Object) null)
      return;
    this.postOutLine.toggle.SetValue((VolumeParameter) this.toggle);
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
      ScriptPlayable<PostOutLineEventBehaviour> input1 = (ScriptPlayable<PostOutLineEventBehaviour>) PlayableExtensions.GetInput<Playable>(playable, index);
      if (input1.GetBehaviour() != null && PlayableExtensions.GetPlayState<Playable>(playable) == PlayState.Playing && (double) inputWeight > 0.0)
      {
        inputPort1 = inputPort2;
        inputPort2 = index;
        t = inputWeight;
        if (++num1 == 2)
        {
          Playable input2 = PlayableExtensions.GetInput<Playable>(playable, inputPort1);
          flag = PlayableExtensions.GetTime<ScriptPlayable<PostOutLineEventBehaviour>>(input1) >= PlayableExtensions.GetTime<Playable>(input2);
          if (PlayableExtensions.GetTime<ScriptPlayable<PostOutLineEventBehaviour>>(input1) == PlayableExtensions.GetTime<Playable>(input2))
          {
            flag = PlayableExtensions.GetDuration<ScriptPlayable<PostOutLineEventBehaviour>>(input1) < PlayableExtensions.GetDuration<Playable>(input2);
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
    PostOutLine postOutLine = (PostOutLine) null;
    float a1 = 0.0f;
    float a2 = 0.0f;
    float a3 = 0.0f;
    float a4 = 0.0f;
    float a5 = 0.0f;
    Color a6 = new Color();
    if (inputPort1 >= 0)
    {
      PostOutLineEventBehaviour behaviour = ((ScriptPlayable<PostOutLineEventBehaviour>) PlayableExtensions.GetInput<Playable>(playable, inputPort1)).GetBehaviour();
      a1 = behaviour.scale.value;
      a2 = behaviour.depthThreshold.value;
      a3 = behaviour.normalThreshold.value;
      a4 = behaviour.depthNormalThreshold.value;
      a5 = behaviour.depthNormalThresholdScale.value;
      a6 = behaviour.color.value;
      postOutLine = behaviour.postOutLine;
    }
    float b1 = 0.0f;
    float b2 = 0.0f;
    float b3 = 0.0f;
    float b4 = 0.0f;
    float b5 = 0.0f;
    Color b6 = new Color();
    if (inputPort2 >= 0)
    {
      PostOutLineEventBehaviour behaviour = ((ScriptPlayable<PostOutLineEventBehaviour>) PlayableExtensions.GetInput<Playable>(playable, inputPort2)).GetBehaviour();
      b1 = behaviour.scale.value;
      b2 = behaviour.depthThreshold.value;
      b3 = behaviour.normalThreshold.value;
      b4 = behaviour.depthNormalThreshold.value;
      b5 = behaviour.depthNormalThresholdScale.value;
      b6 = behaviour.color.value;
      if ((Object) postOutLine == (Object) null)
        postOutLine = behaviour.postOutLine;
    }
    if ((Object) postOutLine == (Object) null)
      return;
    FloatParameter parameter1 = new FloatParameter(Mathf.Lerp(a1, b1, t));
    FloatParameter parameter2 = new FloatParameter(Mathf.Lerp(a2, b2, t));
    FloatParameter parameter3 = new FloatParameter(Mathf.Lerp(a3, b3, t));
    FloatParameter parameter4 = new FloatParameter(Mathf.Lerp(a4, b4, t));
    FloatParameter parameter5 = new FloatParameter(Mathf.Lerp(a5, b5, t));
    ColorParameter parameter6 = new ColorParameter(Color.Lerp(a6, b6, t), true, false, false, true);
    postOutLine.scale.SetValue((VolumeParameter) parameter1);
    postOutLine.depthThreshold.SetValue((VolumeParameter) parameter2);
    postOutLine.normalThreshold.SetValue((VolumeParameter) parameter3);
    postOutLine.depthNormalThreshold.SetValue((VolumeParameter) parameter4);
    postOutLine.depthNormalThresholdScale.SetValue((VolumeParameter) parameter5);
    postOutLine.color.SetValue((VolumeParameter) parameter6);
    postOutLine.active = true;
  }

  private void RecordOriginalData()
  {
    if ((Object) this.postOutLine == (Object) null)
      return;
    this.originToggle = this.postOutLine.toggle.CreateDeepCopy<BoolParameter>();
    this.originScale = this.postOutLine.scale.CreateDeepCopy<ClampedFloatParameter>();
    this.originDepthThreshold = this.postOutLine.depthThreshold.CreateDeepCopy<ClampedFloatParameter>();
    this.originNormalThreshold = this.postOutLine.normalThreshold.CreateDeepCopy<ClampedFloatParameter>();
    this.originDepthNormalThreshold = this.postOutLine.depthNormalThreshold.CreateDeepCopy<ClampedFloatParameter>();
    this.originDepthNormalThresholdScale = this.postOutLine.depthNormalThresholdScale.CreateDeepCopy<ClampedFloatParameter>();
    this.originColor = this.postOutLine.color.CreateDeepCopy<ColorParameter>();
  }

  private void ResetVolumeData()
  {
    if ((Object) this.postOutLine == (Object) null)
      return;
    this.postOutLine.toggle.SetValue((VolumeParameter) this.originToggle);
    this.postOutLine.scale.SetValue((VolumeParameter) this.originScale);
    this.postOutLine.depthThreshold.SetValue((VolumeParameter) this.originDepthThreshold);
    this.postOutLine.normalThreshold.SetValue((VolumeParameter) this.originNormalThreshold);
    this.postOutLine.depthNormalThreshold.SetValue((VolumeParameter) this.originDepthNormalThreshold);
    this.postOutLine.depthNormalThresholdScale.SetValue((VolumeParameter) this.originDepthNormalThresholdScale);
    this.postOutLine.color.SetValue((VolumeParameter) this.originColor);
  }
}
