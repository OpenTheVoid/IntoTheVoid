// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EnemySpawnMono
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EnemySpawnMono : MonoBehaviour
{
  public int EnemyLevelId;
  [Header("演出对应的UID")]
  public string appearUID;
  public PatrolType patroltype;
  public Vector3[] patrolPointGroup;
  public float randomPatrolRange;
  [Header("朝向类型")]
  public EmyRotType emyRotType;

  public void SetName()
  {
    string str = "";
    EnemyLevelSht enemyLevelSht = Singleton<ExcelDataLoader>.instance.Get<EnemyLevelSht>(this.EnemyLevelId);
    if (enemyLevelSht != null)
      str = enemyLevelSht.Name;
    this.gameObject.name = $"EnemySpawn_{this.EnemyLevelId}_{str}";
  }
}
