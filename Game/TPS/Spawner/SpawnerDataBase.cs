// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.SpawnerDataBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.Spawner;

public class SpawnerDataBase
{
  public LevelType levelType { get; protected set; }

  public SpawnerType spawnerType { get; protected set; }

  public SpawnerPosType posType { get; protected set; }

  public SpawnerSht spawnerSht { get; protected set; }

  public AreaCtrlInter areaCtrl { get; protected set; }

  public RoomBase roomData { get; protected set; }

  public Vector3 point { get; set; }

  public Transform targetTrans { get; set; }

  public bool autoSpawner { get; set; }

  public Action<BeObject> spawnerCBFun { get; set; }

  public Action<SpawnerBase> spawnerEndFun { get; set; }

  public string GetAreaName => this.spawnerSht?.SpawnerType.ToString() ?? "";

  public SpawnerDataBase(SpawnerSht sht, AreaCtrlInter area, RoomBase room, LevelType level)
  {
    if (room == null)
    {
      LogManager.SpawnerLogError($"SpawnerData 数据错误 {sht == null},{area == null},room=={null}");
    }
    else
    {
      this.spawnerSht = sht;
      this.areaCtrl = area;
      this.roomData = room;
      this.levelType = level;
      this.posType = SpawnerPosType.Bonds;
      this.targetTrans = Singleton<CharacterManager>.instance.CharacterObj.transform;
      this.autoSpawner = true;
    }
  }

  public virtual void Disposoe()
  {
    this.spawnerSht = (SpawnerSht) null;
    this.spawnerEndFun = (Action<SpawnerBase>) null;
    this.spawnerCBFun = (Action<BeObject>) null;
    this.targetTrans = (Transform) null;
    this.areaCtrl = (AreaCtrlInter) null;
    this.roomData = (RoomBase) null;
  }
}
