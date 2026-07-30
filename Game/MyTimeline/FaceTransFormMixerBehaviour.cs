// Decompiled with JetBrains decompiler
// Type: MyTimeline.FaceTransFormMixerBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Playables;

#nullable disable
namespace MyTimeline;

public class FaceTransFormMixerBehaviour : PlayableBehaviour
{
  private FaceTransForm m_TrackBinding;
  private bool m_FirstFrameHappened;
  private bool m_TrackBindingInitialized;
  private GameObject m_OriginalBody;
  private Transform m_OriginalFaceTransform;
  private Vector3 m_OriginalForward;
  private Vector3 m_OriginalLeft;
  private static readonly Vector3 VectorZero = Vector3.zero;
  private const int PARAM_CHANGED_BODY = 1;
  private const int PARAM_CHANGED_FACETRANSFORM = 2;
  private const int PARAM_CHANGED_VECTORS = 4;
  private int m_LastFrameCount = -1;
  private int m_ChangedFlags;

  private void InitializeTrackBinding(object playerData)
  {
    if (this.m_TrackBindingInitialized)
      return;
    this.m_TrackBinding = playerData as FaceTransForm;
    if (!((Object) this.m_TrackBinding != (Object) null))
      return;
    this.m_OriginalBody = this.m_TrackBinding.body;
    this.m_OriginalFaceTransform = this.m_TrackBinding.faceTransform;
    this.m_OriginalForward = this.m_TrackBinding.forward;
    this.m_OriginalLeft = this.m_TrackBinding.left;
    this.m_TrackBindingInitialized = true;
  }

  public override void OnGraphStart(Playable playable)
  {
    this.m_FirstFrameHappened = false;
    this.m_TrackBindingInitialized = false;
    this.m_LastFrameCount = -1;
    this.m_ChangedFlags = 0;
  }

  public override void ProcessFrame(Playable playable, FrameData info, object playerData)
  {
    this.InitializeTrackBinding(playerData);
    if ((Object) this.m_TrackBinding == (Object) null)
      return;
    int frameCount = Time.frameCount;
    if (this.m_LastFrameCount == frameCount)
      return;
    this.m_LastFrameCount = frameCount;
    this.m_ChangedFlags = 0;
    int inputCount = PlayableExtensions.GetInputCount<Playable>(playable);
    switch (inputCount)
    {
      case 0:
        return;
      case 1:
        if ((double) PlayableExtensions.GetInputWeight<Playable>(playable, 0) > 0.99000000953674316)
        {
          this.ApplySingleClipParameters(((ScriptPlayable<FaceTransFormPlayableBehaviour>) PlayableExtensions.GetInput<Playable>(playable, 0)).GetBehaviour());
          if (this.m_FirstFrameHappened)
            return;
          this.m_FirstFrameHappened = true;
          return;
        }
        break;
    }
    GameObject gameObject = this.m_TrackBinding.body;
    Transform transform = this.m_TrackBinding.faceTransform;
    float x1 = 0.0f;
    float y1 = 0.0f;
    float z1 = 0.0f;
    float x2 = 0.0f;
    float y2 = 0.0f;
    float z2 = 0.0f;
    float num1 = 0.0f;
    int num2 = 0;
    for (int index = 0; index < inputCount; ++index)
    {
      float inputWeight = PlayableExtensions.GetInputWeight<Playable>(playable, index);
      if ((double) inputWeight > 1.0 / 1000.0)
      {
        FaceTransFormPlayableBehaviour behaviour = ((ScriptPlayable<FaceTransFormPlayableBehaviour>) PlayableExtensions.GetInput<Playable>(playable, index)).GetBehaviour();
        if ((double) inputWeight > (double) num1)
        {
          num1 = inputWeight;
          GameObject bodyGameObject = behaviour.GetBodyGameObject();
          if ((Object) bodyGameObject != (Object) gameObject)
          {
            gameObject = bodyGameObject;
            this.m_ChangedFlags |= 1;
          }
          Transform faceTransform = behaviour.GetFaceTransform();
          if ((Object) faceTransform != (Object) transform)
          {
            transform = faceTransform;
            this.m_ChangedFlags |= 2;
          }
        }
        Vector3 forward = behaviour.forward;
        Vector3 left = behaviour.left;
        x1 += forward.x * inputWeight;
        y1 += forward.y * inputWeight;
        z1 += forward.z * inputWeight;
        x2 += left.x * inputWeight;
        y2 += left.y * inputWeight;
        z2 += left.z * inputWeight;
        ++num2;
        this.m_ChangedFlags |= 4;
      }
    }
    if ((double) num1 > 0.0)
    {
      if ((this.m_ChangedFlags & 1) != 0 && (Object) gameObject != (Object) null)
        this.m_TrackBinding.body = gameObject;
      if ((this.m_ChangedFlags & 2) != 0 && (Object) transform != (Object) null)
        this.m_TrackBinding.faceTransform = transform;
    }
    if (num2 > 0 && (this.m_ChangedFlags & 4) != 0)
    {
      Vector3 vector3_1 = new Vector3(x1, y1, z1);
      Vector3 vector3_2 = new Vector3(x2, y2, z2);
      this.m_TrackBinding.forward = vector3_1;
      this.m_TrackBinding.left = vector3_2;
    }
    if (this.m_FirstFrameHappened)
      return;
    this.m_FirstFrameHappened = true;
  }

  private void ApplySingleClipParameters(FaceTransFormPlayableBehaviour input)
  {
    GameObject bodyGameObject = input.GetBodyGameObject();
    if ((Object) bodyGameObject != (Object) null && (Object) this.m_TrackBinding.body != (Object) bodyGameObject)
      this.m_TrackBinding.body = bodyGameObject;
    Transform faceTransform = input.GetFaceTransform();
    if ((Object) faceTransform != (Object) null && (Object) this.m_TrackBinding.faceTransform != (Object) faceTransform)
      this.m_TrackBinding.faceTransform = faceTransform;
    if ((double) Vector3.SqrMagnitude(this.m_TrackBinding.forward - input.forward) > 1.0 / 1000.0)
      this.m_TrackBinding.forward = input.forward;
    if ((double) Vector3.SqrMagnitude(this.m_TrackBinding.left - input.left) <= 1.0 / 1000.0)
      return;
    this.m_TrackBinding.left = input.left;
  }

  public override void OnPlayableDestroy(Playable playable)
  {
    if ((Object) this.m_TrackBinding == (Object) null || !this.m_TrackBindingInitialized)
      return;
    this.m_TrackBinding.body = this.m_OriginalBody;
    this.m_TrackBinding.faceTransform = this.m_OriginalFaceTransform;
    this.m_TrackBinding.forward = this.m_OriginalForward;
    this.m_TrackBinding.left = this.m_OriginalLeft;
    this.m_FirstFrameHappened = false;
    this.m_TrackBindingInitialized = false;
    this.m_LastFrameCount = -1;
    this.m_ChangedFlags = 0;
  }
}
