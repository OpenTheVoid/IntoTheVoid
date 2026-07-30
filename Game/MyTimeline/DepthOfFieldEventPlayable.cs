// Decompiled with JetBrains decompiler
// Type: MyTimeline.DepthOfFieldEventPlayable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Universal;

#nullable disable
namespace MyTimeline;

public class DepthOfFieldEventPlayable : PlayableAsset
{
  [HideInInspector]
  public DepthOfField depthOfField;
  public DepthOfFieldMode mode;
  public float focusDistance;
  [Range(1f, 300f)]
  public float focalLength;
  [Range(0.0f, 32f)]
  public float aperture;
  [Range(3f, 9f)]
  public int bladeCount;
  [Range(0.0f, 1f)]
  public float bladeCurvature;
  [Range(-180f, 180f)]
  public float bladeRotation;

  public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
  {
    ScriptPlayable<DepthOfFieldEventBehaviour> playable = ScriptPlayable<DepthOfFieldEventBehaviour>.Create(graph);
    DepthOfFieldEventBehaviour behaviour = playable.GetBehaviour();
    behaviour.DepthOfField = this.depthOfField;
    behaviour.Mode = this.mode;
    behaviour.FocusDistance = this.focusDistance;
    behaviour.FocalLength = this.focalLength;
    behaviour.Aperture = this.aperture;
    behaviour.BladeCount = (float) this.bladeCount;
    behaviour.BladeCurvature = this.bladeCurvature;
    behaviour.BladeRotation = this.bladeRotation;
    return (Playable) playable;
  }
}
