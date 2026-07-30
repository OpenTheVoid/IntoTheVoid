// Decompiled with JetBrains decompiler
// Type: MyTimeline.TransformMixerBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Playables;

#nullable disable
namespace MyTimeline;

public class TransformMixerBehaviour : PlayableBehaviour
{
  private Transform m_TrackBinding;
  private bool m_FirstFrameHappened;
  private bool m_TrackBindingInitialized;
  private Vector3 m_OriginalPosition;
  private Quaternion m_OriginalRotation;
  private Vector3 m_OriginalScale;
  private bool m_OriginalValuesStored;

  private void InitializeTrackBinding(object playerData)
  {
    if (this.m_TrackBindingInitialized)
      return;
    this.m_TrackBinding = playerData as Transform;
    if ((Object) this.m_TrackBinding == (Object) null)
      return;
    if (!this.m_OriginalValuesStored)
    {
      this.m_OriginalPosition = this.m_TrackBinding.localPosition;
      this.m_OriginalRotation = this.m_TrackBinding.localRotation;
      this.m_OriginalScale = this.m_TrackBinding.localScale;
      this.m_OriginalValuesStored = true;
    }
    this.m_TrackBindingInitialized = true;
  }

  public override void OnGraphStart(Playable playable)
  {
    this.m_FirstFrameHappened = false;
    this.m_TrackBindingInitialized = false;
  }

  public override void ProcessFrame(Playable playable, FrameData info, object playerData)
  {
    this.InitializeTrackBinding(playerData);
    if ((Object) this.m_TrackBinding == (Object) null)
      return;
    if (!this.m_FirstFrameHappened)
      this.m_FirstFrameHappened = true;
    int inputCount = PlayableExtensions.GetInputCount<Playable>(playable);
    if (inputCount == 0)
    {
      if (!this.m_OriginalValuesStored)
        return;
      this.m_TrackBinding.localPosition = this.m_OriginalPosition;
      this.m_TrackBinding.localRotation = this.m_OriginalRotation;
      this.m_TrackBinding.localScale = this.m_OriginalScale;
    }
    else
    {
      Vector3 zero1 = Vector3.zero;
      Vector3 zero2 = Vector3.zero;
      Vector3 zero3 = Vector3.zero;
      float num1 = 0.0f;
      bool flag = false;
      for (int index = 0; index < inputCount; ++index)
      {
        float inputWeight = PlayableExtensions.GetInputWeight<Playable>(playable, index);
        if ((double) inputWeight > 1.0 / 1000.0)
        {
          TransformPlayableBehaviour behaviour = ((ScriptPlayable<TransformPlayableBehaviour>) PlayableExtensions.GetInput<Playable>(playable, index)).GetBehaviour();
          flag = true;
          float num2 = inputWeight * behaviour.blendWeight;
          num1 += num2;
          if (behaviour.useLocalSpace)
          {
            zero1 += behaviour.position * num2;
            zero2 += behaviour.rotation * num2;
            zero3 += behaviour.scale * num2;
          }
          else
          {
            Vector3 vector3 = ((Object) this.m_TrackBinding.parent != (Object) null ? this.m_TrackBinding.parent.worldToLocalMatrix : Matrix4x4.identity).MultiplyPoint3x4(behaviour.position);
            zero1 += vector3 * num2;
            Quaternion quaternion1 = Quaternion.Euler(behaviour.rotation);
            Quaternion quaternion2 = (Object) this.m_TrackBinding.parent != (Object) null ? Quaternion.Inverse(this.m_TrackBinding.parent.rotation) * quaternion1 : quaternion1;
            zero2 += quaternion2.eulerAngles * num2;
            zero3 += behaviour.scale * num2;
          }
        }
      }
      if (!flag || (double) num1 <= 1.0 / 1000.0)
        return;
      if ((double) num1 < 0.99900001287460327)
      {
        float num3 = 1f - num1;
        zero1 += this.m_OriginalPosition * num3;
        zero2 += this.m_OriginalRotation.eulerAngles * num3;
        zero3 += this.m_OriginalScale * num3;
      }
      this.m_TrackBinding.localPosition = zero1;
      this.m_TrackBinding.localRotation = Quaternion.Euler(zero2);
      this.m_TrackBinding.localScale = zero3;
    }
  }

  public override void OnGraphStop(Playable playable)
  {
    this.m_FirstFrameHappened = false;
    this.m_TrackBindingInitialized = false;
  }
}
