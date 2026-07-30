// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.IRoomMultiWave
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPSData;

#nullable disable
namespace TPS.RunTime.Map;

public interface IRoomMultiWave
{
  List<EnemySetSht> emySetShts { get; }

  List<SpawnerSht> enemySpawnerShts { get; }

  RoomSht roomSht { get; }

  void ResetEnemySpawnerData(List<SpawnerSht> emySpawnerShts, List<EnemySetSht> emySetShts);

  void StartNewWaveEmySpawner(int amendLv, int index, bool stopOldSpawner);

  int GetCurrentWave();
}
