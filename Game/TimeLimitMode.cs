// Decompiled with JetBrains decompiler
// Type: TimeLimitMode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Threading;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPSData;
using UniRx.Async;

#nullable disable
public class TimeLimitMode : SurvivalMode
{
  private float emyPercent;
  private int allEmyCount;

  public int liveEmyCount { get; private set; }

  public TimeLimitMode(LevelSht levelSht)
    : base(levelSht)
  {
    Dictionary<int, int> roomEmyIdNum = Singleton<MapManager>.instance.activeRoom?.GetRoomEmyIDNum();
    if (roomEmyIdNum == null || roomEmyIdNum.Count <= 0)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in roomEmyIdNum)
      this.allEmyCount += keyValuePair.Value;
    this.liveEmyCount = this.allEmyCount;
  }

  protected override async UniTaskVoid TimeStart()
  {
    TimeLimitMode timeLimitMode = this;
    timeLimitMode.m_source = timeLimitMode.m_source ?? new CancellationTokenSource();
    RoomBase room = Singleton<MapManager>.instance.activeRoom;
    if (room == null)
    {
      LogManager.LogError("Room == Null");
      room = (RoomBase) null;
    }
    else
    {
      bool isSucess = false;
      for (; timeLimitMode.allSecond > 0; --timeLimitMode.allSecond)
      {
        await UniTask.Delay(1000, cancellationToken: GameGlobalManager.Token.Token);
        if (room.SpawnersIsClear())
        {
          isSucess = true;
          timeLimitMode.emyPercent = 1f;
          break;
        }
        int emyDestroyCount = room.GetEmyDestroyCount();
        timeLimitMode.emyPercent = (float) emyDestroyCount / (float) timeLimitMode.allEmyCount;
        timeLimitMode.liveEmyCount = timeLimitMode.allEmyCount - emyDestroyCount;
      }
      timeLimitMode.m_source?.Cancel();
      Singleton<MapManager>.instance.SetBattlePass(isSucess);
      room = (RoomBase) null;
    }
  }
}
