// Decompiled with JetBrains decompiler
// Type: PostOutLineEventPlayable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class PostOutLineEventPlayable : PlayableAsset
{
  public PostOutLine postOutLine;
  public bool toggle;
  [Range(-10f, 10f)]
  public float scale;
  [Range(-10f, 20f)]
  public float depthThreshold;
  [Range(0.0f, 1f)]
  public float normalThreshold;
  [Range(0.0f, 1f)]
  public float depthNormalThreshold;
  [Range(0.0f, 20f)]
  public float depthNormalThresholdScale;
  public Color color;

  public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
  {
    ScriptPlayable<PostOutLineEventBehaviour> playable = ScriptPlayable<PostOutLineEventBehaviour>.Create(graph);
    PostOutLineEventBehaviour behaviour = playable.GetBehaviour();
    behaviour.postOutLine = this.postOutLine;
    behaviour.toggle.value = this.toggle;
    behaviour.scale.value = this.scale;
    behaviour.depthThreshold.value = this.depthThreshold;
    behaviour.normalThreshold.value = this.normalThreshold;
    behaviour.depthNormalThreshold.value = this.depthNormalThreshold;
    behaviour.depthNormalThresholdScale.value = this.depthNormalThresholdScale;
    behaviour.color.value = this.color;
    return (Playable) playable;
  }
}
