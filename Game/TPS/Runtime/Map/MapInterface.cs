// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.MapInterface
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using UniRx.Async;

#nullable disable
namespace TPS.RunTime.Map;

public interface MapInterface
{
  void InitialMapData(LevelSht levelSht);

  void InitialModeData(LevelSht levelSht);

  bool IsEndRoom();

  void Dispose();

  int maxLayer { get; }

  bool canRepeatEnterSameRoom { get; }

  bool GetTrapIndex(int roomIndex, out int index);

  IRoom GetRoomDataByIndex(int index);

  BattleModeData battleModeData { get; }

  void GetRoomEmyGroup(int roomID, int index, Action<EnemyGroupAsset, int> cbFun);

  UniTask PreLoadNextRoomEntity(int roomIndex);
}
