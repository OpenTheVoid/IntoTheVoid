// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.TetherInter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;
using UltimateSpawner.Spawning;
using UnityEngine;

#nullable disable
namespace TPS.Spawner;

public interface TetherInter
{
  bool GetPosInSmallTP(int emyUID, out int tetherID, out Vector3 pos);

  bool GetPosInBigTP(int emyUID, int needVolume, out int tetherID, out Vector3 pos);

  void AddEmyToTP(int emyID, int tetherID, int costVolume);

  void RmvEmyVolume(int emyID, int tetherID);

  void RmvEmyFromTP(int emyID);

  List<EnemyUnit> CheckTPEnemyCount(int tetherID);

  List<TetherPoint> GetValidRateTPs(int needVolume, int filterEmyID = -1);

  void RefreshTPData();

  void Dispose();

  Dictionary<int, TetherPoint> GetAllTetherPts();
}
