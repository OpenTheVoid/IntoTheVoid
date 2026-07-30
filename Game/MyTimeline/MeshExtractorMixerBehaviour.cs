// Decompiled with JetBrains decompiler
// Type: MyTimeline.MeshExtractorMixerBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
namespace MyTimeline;

public class MeshExtractorMixerBehaviour : PlayableBehaviour
{
  private MeshExtractor m_TrackBinding;
  private bool m_FirstFrameHappened;
  private bool m_TrackBindingInitialized;
  private const int PARAM_CHANGED_BONDROOT = 1;
  private const int PARAM_CHANGED_BONDNAMES = 2;
  private const int PARAM_CHANGED_AUTOSTART = 4;
  private int m_LastFrameCount = -1;
  private int m_ChangedFlags;

  private void InitializeTrackBinding(object playerData)
  {
    if (this.m_TrackBindingInitialized)
      return;
    this.m_TrackBinding = playerData as MeshExtractor;
    if ((Object) this.m_TrackBinding == (Object) null)
      return;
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
          this.ApplySingleClipParameters(((ScriptPlayable<MeshExtractorPlayableBehaviour>) PlayableExtensions.GetInput<Playable>(playable, 0)).GetBehaviour());
          if (this.m_FirstFrameHappened)
            return;
          this.m_FirstFrameHappened = true;
          return;
        }
        break;
    }
    bool autoStart = this.m_TrackBinding.autoStart;
    Transform root = this.m_TrackBinding.bondRoot;
    List<string> stringList = this.m_TrackBinding.bondNames;
    float num = 0.0f;
    for (int index = 0; index < inputCount; ++index)
    {
      float inputWeight = PlayableExtensions.GetInputWeight<Playable>(playable, index);
      if ((double) inputWeight > 1.0 / 1000.0)
      {
        MeshExtractorPlayableBehaviour behaviour = ((ScriptPlayable<MeshExtractorPlayableBehaviour>) PlayableExtensions.GetInput<Playable>(playable, index)).GetBehaviour();
        if ((double) inputWeight > (double) num)
        {
          num = inputWeight;
          Transform bondRootTransform = behaviour.GetBondRootTransform();
          if ((Object) bondRootTransform != (Object) root)
          {
            root = bondRootTransform;
            this.m_ChangedFlags |= 1;
          }
          List<string> bondNames = behaviour.bondNames;
          if (!MeshExtractorMixerBehaviour.AreListsEqual<string>(stringList, bondNames))
          {
            stringList = bondNames;
            this.m_ChangedFlags |= 2;
          }
          if (autoStart != behaviour.autoStart)
          {
            autoStart = behaviour.autoStart;
            this.m_ChangedFlags |= 4;
          }
        }
      }
    }
    if ((double) num > 0.0)
    {
      bool flag = false;
      if ((this.m_ChangedFlags & 1) != 0)
      {
        this.m_TrackBinding.bondRoot = root;
        flag = true;
      }
      if ((this.m_ChangedFlags & 4) != 0)
      {
        this.m_TrackBinding.autoStart = autoStart;
        flag = true;
      }
      if ((this.m_ChangedFlags & 2) != 0)
      {
        this.m_TrackBinding.RecordBonds(stringList);
        flag = true;
      }
      if (flag || !this.m_FirstFrameHappened)
        this.m_TrackBinding.SetMeshBonds(root);
    }
    if (this.m_FirstFrameHappened)
      return;
    this.m_FirstFrameHappened = true;
  }

  private void ApplySingleClipParameters(MeshExtractorPlayableBehaviour input)
  {
    bool flag = false;
    Transform bondRootTransform = input.GetBondRootTransform();
    if ((Object) this.m_TrackBinding.bondRoot != (Object) bondRootTransform)
    {
      this.m_TrackBinding.bondRoot = bondRootTransform;
      flag = true;
    }
    if (this.m_TrackBinding.autoStart != input.autoStart)
    {
      this.m_TrackBinding.autoStart = input.autoStart;
      flag = true;
    }
    if (!MeshExtractorMixerBehaviour.AreListsEqual<string>(this.m_TrackBinding.bondNames, input.bondNames))
    {
      this.m_TrackBinding.RecordBonds(input.bondNames);
      flag = true;
    }
    if (!flag && this.m_FirstFrameHappened || !(bool) (Object) bondRootTransform)
      return;
    this.m_TrackBinding.SetMeshBonds(bondRootTransform);
  }

  public override void OnPlayableDestroy(Playable playable)
  {
    if ((Object) this.m_TrackBinding == (Object) null || !this.m_TrackBindingInitialized)
      return;
    this.m_FirstFrameHappened = false;
    this.m_TrackBindingInitialized = false;
    this.m_LastFrameCount = -1;
    this.m_ChangedFlags = 0;
  }

  private static bool AreListsEqual<T>(List<T> list1, List<T> list2)
  {
    if (list1 == null && list2 == null)
      return true;
    if (list1 == null || list2 == null || list1.Count != list2.Count)
      return false;
    for (int index = 0; index < list1.Count; ++index)
    {
      if (!list1[index].Equals((object) list2[index]))
        return false;
    }
    return true;
  }
}
