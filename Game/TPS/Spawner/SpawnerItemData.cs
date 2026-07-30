// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.SpawnerItemData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime.Map;
using UltimateSpawner.Util;
using UnityEngine;

#nullable disable
namespace TPS.Spawner;

public class SpawnerItemData : IPoolReleaseInterface, IReference
{
  private SpawnerPosType spawnerPosType;
  private UltimateSpawner.Spawning.Spawner spawenr;
  private Vector3 pos;
  private Transform targetTrans;

  public int itemCost { get; set; }

  public LoopItemData loopData { get; private set; }

  public string resPath { get; private set; }

  public RoomBase room { get; private set; }

  public bool isValid => !string.IsNullOrEmpty(this.resPath) && this.loopData != null;

  public int excelID { get; set; }

  public bool IsRelease { get; set; }

  public bool entityLoadEnd { get; set; }

  public void ResetData(int id)
  {
    this.excelID = id;
    this.IsRelease = false;
  }

  public void SetBoundData(
    RoomBase roomBase,
    LoopItemData loop,
    string rPath,
    UltimateSpawner.Spawning.Spawner spawner,
    GameObject parent = null)
  {
    this.spawenr = spawner;
    this.room = roomBase;
    this.loopData = loop;
    this.spawnerPosType = SpawnerPosType.Bonds;
    this.resPath = rPath;
  }

  public void SetPointData(
    RoomBase roomBase,
    LoopItemData loop,
    string rPath,
    Vector3 vec,
    GameObject parent = null)
  {
    this.room = roomBase;
    this.loopData = loop;
    this.spawnerPosType = SpawnerPosType.Vector;
    this.pos = vec;
    this.resPath = rPath;
  }

  public Vector3 GetObjPos()
  {
    switch (this.spawnerPosType)
    {
      case SpawnerPosType.Vector:
      case SpawnerPosType.Transform:
        return this.pos;
      case SpawnerPosType.Bonds:
        return this.spawenr.GetLocation().SpawnPosition;
      default:
        LogManager.LogError($"没有发现SpanwerPosType={this.spawnerPosType} 的类型");
        return Vector3.zero;
    }
  }

  public bool NeedAStarProjecting()
  {
    return !(this.spawenr is SpawnIgnoreBounds spawenr) || !spawenr.NonProjecting;
  }

  public Quaternion GetObjRot()
  {
    switch (this.spawnerPosType)
    {
      case SpawnerPosType.Vector:
        return SpawnerUtility.GetRotWithCharacter(this.pos);
      case SpawnerPosType.Transform:
        return Quaternion.identity;
      case SpawnerPosType.Bonds:
        return this.spawenr.GetLocation().SpawnRotation;
      default:
        return Quaternion.identity;
    }
  }

  public bool GetPatrolData(out Vector3 p1, out Vector3 p2)
  {
    p1 = p2 = Vector3.zero;
    return this.spawnerPosType == SpawnerPosType.Bonds && this.spawenr is ISpawnerPatrol spawenr && spawenr.GetPatrolPos(out p1, out p2);
  }

  public void Clear()
  {
    this.IsRelease = true;
    this.resPath = string.Empty;
  }
}
