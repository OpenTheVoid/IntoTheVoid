// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.QueueRandomToIdleBlendNode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public class QueueRandomToIdleBlendNode : QueueClipBlendNode
{
  public int loopCount;

  public override IClipNode Instance(
    AnimatorMonitor monitor,
    PlayableGraph graph,
    AnimationMixerPlayable mixer)
  {
    return (IClipNode) new QueueRandomToIdleBlendNode.GraphInstance(monitor, graph, mixer, (QueueClipBlendNode) this);
  }

  public new class GraphInstance(
    AnimatorMonitor monitor,
    PlayableGraph graph,
    AnimationMixerPlayable mixer,
    QueueClipBlendNode node) : QueueClipBlendNode.GraphInstance(monitor, graph, mixer, node)
  {
    private float _duration;
    private int _count;
    private float _timer;

    public override void SetDuration(float duration)
    {
      this._duration = duration;
      if (this._node.loop)
        return;
      PlayableExtensions.SetDuration<AnimationClipPlayable>(this._playable, (double) duration);
    }

    public override bool IsDone()
    {
      this._timer += Time.deltaTime;
      if (this._node.loop)
      {
        if ((double) this._timer < (double) this._duration)
          return false;
        ++this._count;
        this._timer = 0.0f;
        if (this._count >= ((QueueRandomToIdleBlendNode) this._node).loopCount)
        {
          this._count = 0;
          return true;
        }
      }
      if ((double) this._timer < (double) this._duration)
        return false;
      this._timer = 0.0f;
      return true;
    }
  }
}
