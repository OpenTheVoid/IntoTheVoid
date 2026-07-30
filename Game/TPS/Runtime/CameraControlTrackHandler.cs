// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CameraControlTrackHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public class CameraControlTrackHandler : BaseTrackBindingHandler
{
  public override bool CanHandle(string streamName) => streamName == "Camera Control Track";

  protected override bool HandleInternal(PlayableDirector playable, PlayableBinding bind)
  {
    return TimelineManager.SetCameraControlTrackBindingInternal(playable, bind);
  }
}
