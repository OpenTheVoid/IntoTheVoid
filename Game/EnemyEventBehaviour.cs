// Decompiled with JetBrains decompiler
// Type: EnemyEventBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPS.RunTime.Map;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class EnemyEventBehaviour : PlayableBehaviour
{
  public string enemyUID;
  public PlayableDirector playableDirector;

  public override void OnBehaviourPlay(Playable playable, FrameData info)
  {
    if (!(this.enemyUID != string.Empty))
      return;
    RoomBase activeRoom = Singleton<MapManager>.instance.activeRoom;
    if (activeRoom == null || !((Object) activeRoom.performerGroup != (Object) null))
      return;
    activeRoom.performerGroup.ShowObjectByID(this.enemyUID, true);
    if (!(bool) (Object) this.playableDirector)
      return;
    foreach (PlayableBinding output in this.playableDirector.playableAsset.outputs)
    {
      if (output.streamName.Contains(this.enemyUID))
        this.playableDirector.SetGenericBinding(output.sourceObject, (Object) null);
    }
  }
}
