// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.InteractionNPCTrackHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public class InteractionNPCTrackHandler : BaseTrackBindingHandler
{
  public override bool CanHandle(string streamName) => Regex.IsMatch(streamName, "^NPC_(.*)");

  protected override bool HandleInternal(PlayableDirector playable, PlayableBinding bind)
  {
    Match match = Regex.Match(bind.streamName, "^NPC_(.*)");
    int result;
    if (!match.Success || match.Groups.Count <= 1 || !int.TryParse(match.Groups[1].Value, out result))
      return false;
    InteractiveUnit unitByLevelId = Singleton<InteractiveManager>.instance.GetUnitByLevelID(result);
    return !((Object) unitByLevelId?.beObject == (Object) null) && TimelineManager.SetAnimatorTrackBindingInternal(playable, bind, (BeObject) unitByLevelId.beObject);
  }
}
