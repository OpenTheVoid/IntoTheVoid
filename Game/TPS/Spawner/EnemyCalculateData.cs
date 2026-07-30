// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.EnemyCalculateData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.Spawner;

public class EnemyCalculateData
{
  public Dictionary<EnmType, int> emySpawnerDict;
  public Dictionary<EnmType, int> emyDelDict;
  public Dictionary<EnmType, int> emyRecDict;
  public List<EnemyUnit> allEnemys;
  private const int EnemyOffset = 2;

  public EnemyCalculateData()
  {
    this.emySpawnerDict = new Dictionary<EnmType, int>();
    this.emyDelDict = new Dictionary<EnmType, int>();
    this.emyRecDict = new Dictionary<EnmType, int>();
    this.allEnemys = new List<EnemyUnit>();
  }

  public void AddSpawnerEmy(EnemyUnit enemyUnit)
  {
    if (enemyUnit == null || enemyUnit.IsDead)
      return;
    if (this.emySpawnerDict.ContainsKey(enemyUnit.EnemyLevelSht.EnmType))
      this.emySpawnerDict[enemyUnit.EnemyLevelSht.EnmType]++;
    else
      this.emySpawnerDict[enemyUnit.EnemyLevelSht.EnmType] = 1;
    this.allEnemys.Add(enemyUnit);
  }

  public void AddDelEmy(EnemyUnit enemyUnit)
  {
    if (enemyUnit == null || !(bool) (Object) enemyUnit.beObject)
      return;
    EnmType enmType = enemyUnit.EnemyLevelSht.EnmType;
    int num1;
    this.emyDelDict[enmType] = !this.emyDelDict.TryGetValue(enmType, out num1) ? 1 : num1 + 1;
    if (!this.emySpawnerDict.TryGetValue(enmType, out int _))
      return;
    int num2 = this.emyDelDict[enmType];
  }

  public int GetCurrentEmyCount(EnmType enmType)
  {
    int currentEmyCount;
    if (!this.emySpawnerDict.TryGetValue(enmType, out currentEmyCount))
      return 0;
    int num1;
    if (this.emyDelDict.TryGetValue(enmType, out num1))
      currentEmyCount -= num1;
    int num2;
    if (this.emyRecDict.TryGetValue(enmType, out num2))
      currentEmyCount -= num2;
    return currentEmyCount;
  }

  public bool EnmIsClear(EnmType enmType)
  {
    int num1;
    if (!this.emySpawnerDict.TryGetValue(enmType, out num1))
      return false;
    int num2;
    this.emyDelDict.TryGetValue(enmType, out num2);
    int num3;
    this.emyRecDict.TryGetValue(enmType, out num3);
    return num2 + num3 >= num1;
  }

  public bool AllEmyIsClear()
  {
    int num1 = 0;
    int num2 = 0;
    int num3 = 0;
    foreach (KeyValuePair<EnmType, int> keyValuePair in this.emySpawnerDict)
      num1 += keyValuePair.Value;
    if (num1 <= 0)
      return false;
    foreach (KeyValuePair<EnmType, int> keyValuePair in this.emyDelDict)
      num3 += keyValuePair.Value;
    foreach (KeyValuePair<EnmType, int> keyValuePair in this.emyRecDict)
      num2 += keyValuePair.Value;
    if (num1 <= num3 + num2)
      return true;
    return num1 - (num3 + num2) <= 2 && this.AllEnemyDead();
  }

  private bool AllEnemyDead()
  {
    if (this.allEnemys != null)
    {
      for (int index = 0; index < this.allEnemys.Count; ++index)
      {
        if (this.allEnemys[index] != null && !this.allEnemys[index].Invalid())
          return false;
      }
      return true;
    }
    LogManager.LogError("Spanwer AllEnemys is Null");
    return false;
  }

  public void SetAllEmyNoTriggerDead()
  {
    List<EnemyUnit> allEnemys = this.allEnemys;
    // ISSUE: explicit non-virtual call
    if ((allEnemys != null ? ((allEnemys.Count) > 0 ? 1 : 0) : 0) != 0)
    {
      foreach (EnemyUnit allEnemy in this.allEnemys)
      {
        if (allEnemy != null && !allEnemy.isDestroyed)
          allEnemy.NoTriggerDying();
      }
    }
    this.allEnemys?.Clear();
  }

  public void Dispose()
  {
    if (!LinqExtensions.IsNullOrEmpty<EnemyUnit>((IList<EnemyUnit>) this.allEnemys))
    {
      foreach (EnemyUnit allEnemy in this.allEnemys)
      {
        // ISSUE: explicit non-virtual call
        if ((allEnemy != null ? (!(allEnemy.isDestroyed) ? 1 : 0) : 1) != 0 && allEnemy != null)
          allEnemy.OnRecycle();
      }
    }
    this.allEnemys?.Clear();
    this.emyDelDict?.Clear();
    this.emyRecDict?.Clear();
    this.emySpawnerDict?.Clear();
  }
}
