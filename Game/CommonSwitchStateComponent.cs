// Decompiled with JetBrains decompiler
// Type: CommonSwitchStateComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPSData;
using UnityEngine;

#nullable disable
public class CommonSwitchStateComponent : CommonComponentBase
{
  public RoomType setlevelstate;
  public SharedPInt StateIndex;
  public SharedPBool PlayBool;

  public override void EditorInit()
  {
    this.setlevelstate = RoomType.Peace;
    this.StateIndex = SharedPInt.EditorAcquire(1);
    this.PlayBool = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.StateIndex?.SafeSetReferenceID(uid);
    this.PlayBool?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonSwitchStateComponent switchStateComponent = ReferencePool.Acquire<CommonSwitchStateComponent>();
    switchStateComponent.StateIndex = this.StateIndex?.Copy();
    switchStateComponent.setlevelstate = this.setlevelstate;
    switchStateComponent.PlayBool = this.PlayBool?.Copy();
    return (IComponent) switchStateComponent;
  }

  public override void Clear()
  {
    SharedPInt stateIndex = this.StateIndex;
    if (stateIndex != null)
      ((IReference) stateIndex).Release();
    SharedPBool playBool = this.PlayBool;
    if (playBool == null)
      return;
    ((IReference) playBool).Release();
  }

  public override bool OnEnter()
  {
    SharedPInt stateIndex1 = this.StateIndex;
    int num = stateIndex1 != null ? stateIndex1.Value : 0;
    if (num == 0)
      return false;
    if (this.setlevelstate == RoomType.Battle)
      Singleton<MapManager>.GetInstance().m_BattleSoundsIndex = num;
    else if (this.setlevelstate == RoomType.Peace)
    {
      Singleton<MapManager>.GetInstance().m_PeaceSoundsIndex = num;
    }
    else
    {
      LogManager.LogError("@策划 【【音乐】切换当前BGM的CUT序号】设置关卡状态未支持,请查看配置!");
      return false;
    }
    if (this.PlayBool.GetValue())
    {
      RoomBase activeRoom = Singleton<MapManager>.GetInstance().activeRoom;
      if (activeRoom == null || activeRoom.roomSht == null)
        return false;
      int excelID = 0;
      if (activeRoom.curRoomState == RoomState.Fighting)
        excelID = activeRoom.roomSht.BattleSounds;
      else if (activeRoom.curRoomState == RoomState.Peace)
        excelID = activeRoom.roomSht.PeaceSounds;
      if (excelID == 0)
        return false;
      AudioResAsset data = Singleton<AudioManager>.instance.GetData(excelID);
      if ((Object) data == (Object) null)
        return false;
      SharedPInt stateIndex2 = this.StateIndex;
      int index = stateIndex2 != null ? stateIndex2.Value : 0;
      (string, string) bgmState = data.GetBGMState(index);
      Singleton<AudioManager>.instance.SetState(bgmState.Item1, bgmState.Item2);
    }
    return false;
  }

  public override bool OnExit() => true;
}
