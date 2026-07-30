// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Multiplayer.MultiplayerRoomStateMachine
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Multiplayer;

public class MultiplayerRoomStateMachine
{
  public int _loadingPlayerCount;
  public bool EndlessVoteCompleted;
  public S_SettleStatus SettleStatus;

  public MultiplayerRoomState CurrentState { get; private set; }

  public string AwaitRoomID { get; private set; } = "";

  public string RoomId { get; private set; } = "";

  public int MyNetworkedId { get; private set; }

  public bool IsInRoom
  {
    get
    {
      return this.CurrentState == MultiplayerRoomState.TownRoom || this.CurrentState == MultiplayerRoomState.BattleRoom;
    }
  }

  public event Action<MultiplayerRoomState> OnStateChanged;

  public event Action<string> OnRoomEntered;

  public event Action OnRoomLeft;

  public event Action<int> OnPlayerCreated;

  public event Action<int> OnPlayerDeleted;

  public void TransitionTo(MultiplayerRoomState newState)
  {
    if (this.CurrentState == newState)
      return;
    if (!this.IsValidTransition(newState))
    {
      Debug.LogError((object) $"Invalid state transition from {this.CurrentState} to {newState}");
    }
    else
    {
      this.OnExitState(this.CurrentState);
      int currentState = (int) this.CurrentState;
      this.CurrentState = newState;
      this.OnEnterState(newState);
      Action<MultiplayerRoomState> onStateChanged = this.OnStateChanged;
      if (onStateChanged == null)
        return;
      onStateChanged(newState);
    }
  }

  private bool IsValidTransition(MultiplayerRoomState newState)
  {
    switch (this.CurrentState)
    {
      case MultiplayerRoomState.Disconnected:
        return newState == MultiplayerRoomState.WaitingToJoin || newState == MultiplayerRoomState.TownRoom;
      case MultiplayerRoomState.WaitingToJoin:
        return newState == MultiplayerRoomState.TownRoom || newState == MultiplayerRoomState.BattleRoom || newState == MultiplayerRoomState.Disconnected;
      case MultiplayerRoomState.TownRoom:
      case MultiplayerRoomState.BattleRoom:
        return newState == MultiplayerRoomState.Leaving || newState == MultiplayerRoomState.Disconnected;
      case MultiplayerRoomState.Leaving:
        return newState == MultiplayerRoomState.Disconnected;
      default:
        return false;
    }
  }

  private void OnEnterState(MultiplayerRoomState state)
  {
    switch (state)
    {
      case MultiplayerRoomState.Disconnected:
        this.RoomId = "";
        Action onRoomLeft1 = this.OnRoomLeft;
        if (onRoomLeft1 == null)
          break;
        onRoomLeft1();
        break;
      case MultiplayerRoomState.TownRoom:
      case MultiplayerRoomState.BattleRoom:
        Action<string> onRoomEntered = this.OnRoomEntered;
        if (onRoomEntered == null)
          break;
        onRoomEntered(this.RoomId);
        break;
      case MultiplayerRoomState.Leaving:
        this.RoomId = "";
        Action onRoomLeft2 = this.OnRoomLeft;
        if (onRoomLeft2 == null)
          break;
        onRoomLeft2();
        break;
    }
  }

  public void EnterRoom(string roomId, bool battle)
  {
    if (string.IsNullOrEmpty(roomId) || this.RoomId == roomId)
      return;
    this.RoomId = roomId;
    if (battle)
      this.TransitionTo(MultiplayerRoomState.BattleRoom);
    else
      this.TransitionTo(MultiplayerRoomState.TownRoom);
  }

  public void EnterWaitingState(string roomId)
  {
    if (string.IsNullOrEmpty(roomId))
      return;
    this.AwaitRoomID = roomId;
    this.TransitionTo(MultiplayerRoomState.WaitingToJoin);
  }

  public void LeaveRoom()
  {
    if (this.CurrentState == MultiplayerRoomState.Disconnected)
      return;
    this.TransitionTo(MultiplayerRoomState.Leaving);
    this.TransitionTo(MultiplayerRoomState.Disconnected);
    this.SettleStatus = (S_SettleStatus) null;
    this.EndlessVoteCompleted = false;
    this._loadingPlayerCount = -1;
  }

  public void CreatePlayer(int networkedId)
  {
    if (this.CurrentState == MultiplayerRoomState.Disconnected)
      return;
    Action<int> onPlayerCreated = this.OnPlayerCreated;
    if (onPlayerCreated == null)
      return;
    onPlayerCreated(networkedId);
  }

  public (int, bool) PlayerLoadDoneCounter(int maxPlayerCount)
  {
    if (this._loadingPlayerCount == -1)
      return (0, false);
    ++this._loadingPlayerCount;
    return this._loadingPlayerCount >= maxPlayerCount ? (this._loadingPlayerCount * 100 / maxPlayerCount, true) : (this._loadingPlayerCount * 100 / maxPlayerCount, false);
  }

  public bool CheckIsPlayerLoad(int maxPlayerCount) => this._loadingPlayerCount >= maxPlayerCount;

  public float LoadPlayerRate(int maxPlayerCount)
  {
    return (float) this._loadingPlayerCount / (float) maxPlayerCount;
  }

  public void DeletePlayer(int networkedId)
  {
    if (this.CurrentState == MultiplayerRoomState.Disconnected)
      return;
    Action<int> onPlayerDeleted = this.OnPlayerDeleted;
    if (onPlayerDeleted == null)
      return;
    onPlayerDeleted(networkedId);
  }

  private void OnExitState(MultiplayerRoomState state)
  {
    switch (state)
    {
      case MultiplayerRoomState.WaitingToJoin:
        this.AwaitRoomID = "";
        this._loadingPlayerCount = 0;
        break;
      case MultiplayerRoomState.Leaving:
        this.RoomId = "";
        break;
    }
  }

  public bool IsInBattleRoom => this.CurrentState == MultiplayerRoomState.BattleRoom;

  public bool IsInTownRoom => this.CurrentState == MultiplayerRoomState.TownRoom;

  public bool IsWaitingToJoin => this.CurrentState == MultiplayerRoomState.WaitingToJoin;

  public bool IsLeaving => this.CurrentState == MultiplayerRoomState.Leaving;
}
