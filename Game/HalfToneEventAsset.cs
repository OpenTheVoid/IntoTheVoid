// Decompiled with JetBrains decompiler
// Type: HalfToneEventAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Universal;
using UnityEngine.Timeline;

#nullable disable
public class HalfToneEventAsset : PlayableAsset
{
  public HalfTone halfTone;
  public HalfTone.PostTypes mode;
  [Header("ȥɫ")]
  public float deColor;
  public Color color01;
  public Color color02;
  [Header("x:HalfToneFactor y:SourceFactor, z:lightness")]
  public Vector4 halfToneParam;
  [Header("x_Frequency y:_RGBSplit, z:Amount")]
  public Vector3 glitchParam;
  public bool glitchVertical;
  [Header("ģ��")]
  public int loopStep;
  public int downSample;
  public float blurRange;
  [Header("ColorAdjustments")]
  public ColorAdjustments colorAdjustments;
  public bool postExposureActive;
  public float postExposure;
  [NonSerialized]
  public TimelineClip owningClip;

  public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
  {
    ScriptPlayable<HalfToneEventBehavior> playable = ScriptPlayable<HalfToneEventBehavior>.Create(graph);
    HalfToneEventBehavior behaviour = playable.GetBehaviour();
    behaviour.halfTone = this.halfTone;
    behaviour.mode = this.mode;
    behaviour.deColor = this.deColor;
    behaviour.color01 = this.color01;
    behaviour.color02 = this.color02;
    behaviour.halfToneParam = this.halfToneParam;
    behaviour.glitchParam = this.glitchParam;
    behaviour.glitchVertical = this.glitchVertical;
    behaviour.loopStep = this.loopStep;
    behaviour.downSample = this.downSample;
    behaviour.blurRange = this.blurRange;
    behaviour.colorAdjustments = this.colorAdjustments;
    behaviour.postExposureActive = this.postExposureActive;
    behaviour.postExposure = this.postExposure;
    return (Playable) playable;
  }
}
