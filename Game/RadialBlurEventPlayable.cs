// Decompiled with JetBrains decompiler
// Type: RadialBlurEventPlayable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class RadialBlurEventPlayable : PlayableAsset
{
  public RadialBlur radialBlur;
  [Range(0.0f, 1f)]
  public float radialCenterX;
  [Range(0.0f, 1f)]
  public float radialCenterY;
  [Range(-10f, 10f)]
  public float blurRadius;
  [Range(0.0f, 5f)]
  public float blurRange;
  [Range(0.0f, 10f)]
  public int loopStep;

  public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
  {
    ScriptPlayable<RadialBlurEventBehaviour> playable = ScriptPlayable<RadialBlurEventBehaviour>.Create(graph);
    RadialBlurEventBehaviour behaviour = playable.GetBehaviour();
    behaviour.radialBlur = this.radialBlur;
    behaviour.radialCenterX = this.radialCenterX;
    behaviour.radialCenterY = this.radialCenterY;
    behaviour.blurRadius = this.blurRadius;
    behaviour.blurRange = this.blurRange;
    behaviour.loopStep = this.loopStep;
    return (Playable) playable;
  }
}
