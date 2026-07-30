// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.NextMapPreLoad
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.PreLoad;
using System.Collections.Generic;
using TPSData;
using TPSFramework;
using UnityGameFramework.Runtime;

#nullable disable
namespace TPS.RunTime;

public class NextMapPreLoad : OnPreLoadBase
{
  private List<int> _enemyList;
  private List<EnemyUnit> _enemyunits;

  public NextMapPreLoad(List<int> enemyList)
  {
    this._enemyList = enemyList;
    this._enemyunits = new List<EnemyUnit>();
  }

  public List<EnemyUnit> GetLoadedEnemy() => this._enemyunits;

  protected override void StartLoad() => this.LoadEnemy(this._enemyList);

  private void LoadEnemy(List<int> enemyList)
  {
    foreach (int enemy in enemyList)
    {
      EnemyLevelSht enemyLevelSht = Singleton<ExcelDataLoader>.instance.Get<EnemyLevelSht>(enemy);
      if (enemyLevelSht == null)
      {
        LogManager.LogError($"@策划 获取不到怪物 EnemyLevelSht iD={enemy}");
      }
      else
      {
        EnemyUnit beUnit = Singleton<EnemyManager>.GetInstance().PreLoadUnit(enemyLevelSht.EnemyID);
        beUnit.EnemyLevelID = enemyLevelSht.ID;
        this._enemyunits.Add(beUnit);
        if (EntityExtension.PreloadEnemy(beUnit))
        {
          this.preloadEntity.Add(beUnit.UID, (Entity) null);
          this.AddTotalCount();
        }
      }
    }
  }

  private void CollectEntities(EnemyAsset asset)
  {
    if (asset.entityDic == null)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in asset.entityDic)
    {
      int key = keyValuePair.Key;
      int count = keyValuePair.Value;
      AssetPathUtility.GetEntityScriptablePath(key);
      this.CollectEntity(key, count);
    }
  }
}
