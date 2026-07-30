// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.RoomVolumeTrackHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public class RoomVolumeTrackHandler : BaseTrackBindingHandler
{
  public override bool CanHandle(string streamName) => streamName == "RoomVolumeTrack";

  protected override bool HandleInternal(PlayableDirector playable, PlayableBinding bind)
  {
    GameObject volumeGroup = Singleton<CutSceneManager>.instance.VolumeGroup;
    return (Object) volumeGroup != (Object) null && TimelineManager.SetRoomVolumeTrackBindingInternal(playable, bind, volumeGroup);
  }
}
