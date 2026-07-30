// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CharacterObjectEventTrackHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public class CharacterObjectEventTrackHandler : BaseTrackBindingHandler
{
  public override bool CanHandle(string streamName) => streamName == "Character Object Event Track";

  protected override bool HandleInternal(PlayableDirector playable, PlayableBinding bind)
  {
    SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
    return (Object) characterObj != (Object) null && TimelineManager.SetBeObjectEventTrackBindingInternal(playable, bind, (BeObject) characterObj);
  }
}
