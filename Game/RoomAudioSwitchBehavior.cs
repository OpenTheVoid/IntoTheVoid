// Decompiled with JetBrains decompiler
// Type: RoomAudioSwitchBehavior
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPS.RunTime.Map;
using TPSData;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class RoomAudioSwitchBehavior : PlayableBehaviour
{
  public RoomType SetLevelState;
  public int StateIndex;
  public bool PlayBool;

  public override void OnBehaviourPlay(Playable playable, FrameData info)
  {
    if (this.StateIndex == 0)
      return;
    switch (this.SetLevelState)
    {
      case RoomType.Peace:
        Singleton<MapManager>.GetInstance().m_PeaceSoundsIndex = this.StateIndex;
        break;
      case RoomType.Battle:
        Singleton<MapManager>.GetInstance().m_BattleSoundsIndex = this.StateIndex;
        break;
      default:
        LogManager.LogError("[RoomAudioSwitchBehavior]@策划 【【音乐】切换当前BGM的CUT序号】设置关卡状态未支持,请查看配置!");
        return;
    }
    if (!this.PlayBool)
      return;
    RoomBase activeRoom = Singleton<MapManager>.GetInstance().activeRoom;
    if (activeRoom?.roomSht == null)
      return;
    int excelID = 0;
    if (activeRoom.curRoomState == RoomState.Fighting)
      excelID = activeRoom.roomSht.BattleSounds;
    else if (activeRoom.curRoomState == RoomState.Peace)
      excelID = activeRoom.roomSht.PeaceSounds;
    if (excelID == 0)
      return;
    AudioResAsset data = Singleton<AudioManager>.instance.GetData(excelID);
    if ((Object) data == (Object) null)
      return;
    (string, string) bgmState = data.GetBGMState(this.StateIndex);
    Singleton<AudioManager>.instance.SetState(bgmState.Item1, bgmState.Item2);
  }
}
