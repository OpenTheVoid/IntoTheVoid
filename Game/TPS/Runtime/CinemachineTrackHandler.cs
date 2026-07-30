// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CinemachineTrackHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Cinemachine;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public class CinemachineTrackHandler : BaseTrackBindingHandler
{
  public override bool CanHandle(string streamName) => streamName == "Cinemachine Track";

  protected override bool HandleInternal(PlayableDirector playable, PlayableBinding bind)
  {
    CinemachineBrain cinemachineBrain = Singleton<CameraManager>.instance.CinemachineBrain;
    if ((Object) cinemachineBrain == (Object) null)
      return false;
    ((Behaviour) cinemachineBrain).enabled = true;
    playable.SetGenericBinding(bind.sourceObject, (Object) cinemachineBrain);
    return true;
  }
}
