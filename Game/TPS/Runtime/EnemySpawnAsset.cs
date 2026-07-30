// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EnemySpawnAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Spawner;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public struct EnemySpawnAsset : ISpawnerPatrol
{
  public int EnemyLevelId;
  public Vector3 position;
  public EmyRotType emyRotType;
  public Vector3 euler;
  public string appearUID;
  public PatrolType patroltype;
  public float randomPatrolRange;
  public Vector3[] patrolPointGroup;

  public string EnemyName()
  {
    EnemyLevelSht enemyLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<EnemyLevelSht>(this.EnemyLevelId);
    return enemyLevelSht == null ? "未知敌人" : enemyLevelSht.Name;
  }

  public bool GetPatrolType(out PatrolType patrolType)
  {
    patrolType = this.patroltype;
    return true;
  }

  public bool GetPatrolPosGroup(out Vector3[] vec3group)
  {
    vec3group = this.patrolPointGroup;
    if ((this.patroltype == PatrolType.PointGroupCirclePatrol || this.patroltype == PatrolType.PointGroupTurnBackPatrol) && vec3group == null)
      Debug.Log((object) "$EnemyName 巡逻点组配置为空，策划检查配置");
    return true;
  }

  public bool GetEmySpawnerPosition(out Vector3 spawnerPosition)
  {
    spawnerPosition = this.position;
    return true;
  }

  public bool GetEmySpawnerRot(out Quaternion rotation)
  {
    rotation = Quaternion.identity;
    if (this.emyRotType == EmyRotType.Original)
      rotation = Quaternion.Euler(this.euler);
    else if (this.emyRotType == EmyRotType.Face2Character)
    {
      SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
      if (!(bool) (UnityEngine.Object) characterObj)
        return false;
      Vector3 forward = characterObj.CachedTransform.position.WithY(this.position.y) - this.position;
      rotation = Quaternion.LookRotation(forward);
    }
    return true;
  }

  public bool GetPatrolPos(out Vector3 a, out Vector3 b)
  {
    a = b = Vector3.zero;
    return true;
  }

  public bool GetRandomPatrolRange(out float PatrolRange)
  {
    if ((double) this.randomPatrolRange == 0.0)
    {
      if (Singleton<ExcelDataLoader>.GetInstance().Get<EnemyLevelSht>(this.EnemyLevelId) == null)
        PatrolRange = 0.0f;
      PatrolRange = Singleton<ExcelDataLoader>.GetInstance().Get<EnemyLevelSht>(this.EnemyLevelId).PatrolRange;
    }
    PatrolRange = this.randomPatrolRange;
    return true;
  }
}
