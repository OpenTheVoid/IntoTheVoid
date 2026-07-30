// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.EmySpawnerWaitData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using TPSData;

#nullable disable
namespace TPS.Spawner;

public class EmySpawnerWaitData
{
  private Action<SpawnerBase> callBack;

  public EnemyLootSht emyLootSht { get; private set; }

  public SpawnerDataBase dataBase { get; private set; }

  public int uid { get; private set; }

  public EmySpawnerWaitData(SpawnerDataBase dataBase, Action<SpawnerBase> callBack, int id)
  {
    this.dataBase = dataBase;
    this.callBack = callBack;
    this.uid = id;
    this.SetEmyLootSht();
  }

  private int GetEmyLootCompareID()
  {
    if (this.dataBase is EnemyGroupAssetSpawnerData dataBase1)
      return dataBase1.emyGroupAssetID;
    return this.dataBase is EmySpawnerData dataBase2 ? dataBase2.emySetSht.ID : 0;
  }

  private void SetEmyLootSht()
  {
    int emyLootCompareId = this.GetEmyLootCompareID();
    if (emyLootCompareId == 0)
    {
      LogManager.DropLogError($"@wzk 获取不到Spawner对应的EnemyLootSht data={this.dataBase.GetType()}");
    }
    else
    {
      int[] enemyLoot = Singleton<LevelManager>.instance.levelSht?.EnemyLoot;
      if (enemyLoot.IntArrayIsEmpty())
        return;
      for (int index = 0; index < enemyLoot.Length; ++index)
      {
        EnemyLootSht enemyLootSht = Singleton<ExcelDataLoader>.instance.Get<EnemyLootSht>(enemyLoot[index]);
        if (enemyLootSht == null)
        {
          LogManager.LogError($"@wzk cant find EnemyLootSht by id:{enemyLoot[index]}");
        }
        else
        {
          if (enemyLootSht.linkEnemySet == emyLootCompareId)
          {
            this.emyLootSht = enemyLootSht;
            break;
          }
          if (enemyLootSht.LinkEnemyGroup == emyLootCompareId)
          {
            this.emyLootSht = enemyLootSht;
            break;
          }
        }
      }
    }
  }

  public void InvokeFun(SpawnerBase spawnerBase)
  {
    Action<SpawnerBase> callBack = this.callBack;
    if (callBack == null)
      return;
    callBack(spawnerBase);
  }

  public void Dispose()
  {
    this.callBack = (Action<SpawnerBase>) null;
    this.dataBase.Disposoe();
    this.dataBase = (SpawnerDataBase) null;
  }
}
