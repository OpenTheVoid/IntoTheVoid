// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.LevelNetDropData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf.Collections;
using Protos;
using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.Spawner;

#nullable disable
namespace TPS.RunTime.Level;

public class LevelNetDropData
{
  private Dictionary<SpawnerBase, LevelEnemyDropResponse> m_emySpawnerDropDict;
  private List<SingleEnemyDrop> m_bossSpawnerDropList;
  private int bossDropCount;
  private Dictionary<SpawnerBase, Dictionary<int, int>> m_spawnerEmyTypeGetCountDict;
  private Dictionary<int, int> m_interDropCountDict;

  public LevelNetDropData()
  {
    this.bossDropCount = 0;
    this.m_spawnerEmyTypeGetCountDict = new Dictionary<SpawnerBase, Dictionary<int, int>>();
    this.m_bossSpawnerDropList = new List<SingleEnemyDrop>();
    this.m_emySpawnerDropDict = new Dictionary<SpawnerBase, LevelEnemyDropResponse>();
    this.m_interDropCountDict = new Dictionary<int, int>();
  }

  public void AddBossDropData(EnemyDropInfo drop)
  {
    if (this.m_bossSpawnerDropList == null)
      return;
    foreach (KeyValuePair<int, SingleEnemyDrop> keyValuePair in drop.DropByPosition)
    {
      if (keyValuePair.Value != null)
        this.m_bossSpawnerDropList.Add(keyValuePair.Value);
    }
  }

  public void AddEnemySpawnerDrop(SpawnerBase spawner, LevelEnemyDropResponse dropRes)
  {
    if (this.m_emySpawnerDropDict == null)
      return;
    this.m_emySpawnerDropDict.Add(spawner, dropRes);
  }

  public SingleEnemyDrop GetEmyDropItem(SpawnerBase spawner, int emyType)
  {
    lock (this.m_spawnerEmyTypeGetCountDict)
    {
      LevelEnemyDropResponse enemyDropResponse = (LevelEnemyDropResponse) null;
      if (spawner != null)
      {
        Dictionary<SpawnerBase, LevelEnemyDropResponse> emySpawnerDropDict = this.m_emySpawnerDropDict;
        // ISSUE: explicit non-virtual call
        if ((emySpawnerDropDict != null ? ((emySpawnerDropDict.TryGetValue(spawner, out enemyDropResponse)) ? 1 : 0) : 0) != 0)
        {
          MapField<int, EnemyDropInfo> typeDropList = enemyDropResponse.TypeDropList;
          EnemyDropInfo enemyDropInfo;
          if (typeDropList == null || typeDropList.Count <= 0 || !enemyDropResponse.TypeDropList.TryGetValue(emyType, out enemyDropInfo) || enemyDropInfo == null)
            return (SingleEnemyDrop) null;
          MapField<int, SingleEnemyDrop> dropByPosition = enemyDropInfo.DropByPosition;
          if (dropByPosition == null || dropByPosition.Count <= 0)
            return (SingleEnemyDrop) null;
          if (this.m_spawnerEmyTypeGetCountDict == null)
            this.m_spawnerEmyTypeGetCountDict = new Dictionary<SpawnerBase, Dictionary<int, int>>();
          Dictionary<int, int> dictionary;
          if (!this.m_spawnerEmyTypeGetCountDict.TryGetValue(spawner, out dictionary) || dictionary == null)
          {
            dictionary = new Dictionary<int, int>(7);
            this.m_spawnerEmyTypeGetCountDict[spawner] = dictionary;
          }
          int num = 0;
          dictionary.TryGetValue(emyType, out num);
          dictionary[emyType] = num + 1;
          SingleEnemyDrop singleEnemyDrop;
          return !enemyDropInfo.DropByPosition.TryGetValue(num, out singleEnemyDrop) || singleEnemyDrop == null ? (SingleEnemyDrop) null : singleEnemyDrop;
        }
      }
      return (SingleEnemyDrop) null;
    }
  }

  public SingleEnemyDrop GetBossDropItem()
  {
    if (LinqExtensions.IsNullOrEmpty<SingleEnemyDrop>((IList<SingleEnemyDrop>) this.m_bossSpawnerDropList) || this.m_bossSpawnerDropList.Count <= this.bossDropCount)
      return (SingleEnemyDrop) null;
    SingleEnemyDrop bossSpawnerDrop = this.m_bossSpawnerDropList[this.bossDropCount];
    ++this.bossDropCount;
    return bossSpawnerDrop;
  }

  public SingleEnemyDrop GetInteractionDropItem(int interLevelShtID)
  {
    if (this.m_interDropCountDict == null)
      return (SingleEnemyDrop) null;
    LevelBeginResponse levelBeginRes = Singleton<LevelManager>.instance.levelBeginRes;
    lock (this.m_interDropCountDict)
    {
      if (levelBeginRes != null)
      {
        MapField<int, EnemyDropInfo> interactionDropList = levelBeginRes.InteractionDropList;
        EnemyDropInfo enemyDropInfo;
        if (interactionDropList != null && interactionDropList.Count > 0 && levelBeginRes.InteractionDropList.TryGetValue(interLevelShtID, out enemyDropInfo))
        {
          int num = 0;
          if (enemyDropInfo != null && enemyDropInfo.DropByPosition != null)
          {
            this.m_interDropCountDict.TryGetValue(interLevelShtID, out num);
            this.m_interDropCountDict[interLevelShtID] = num + 1;
            SingleEnemyDrop interactionDropItem;
            if (enemyDropInfo.DropByPosition.TryGetValue(num, out interactionDropItem))
              return interactionDropItem;
          }
          return (SingleEnemyDrop) null;
        }
      }
      return (SingleEnemyDrop) null;
    }
  }

  public void Dispose()
  {
    this.bossDropCount = 0;
    this.m_spawnerEmyTypeGetCountDict?.Clear();
    this.m_bossSpawnerDropList?.Clear();
    this.m_emySpawnerDropDict?.Clear();
    lock (this.m_interDropCountDict)
      this.m_interDropCountDict?.Clear();
  }
}
