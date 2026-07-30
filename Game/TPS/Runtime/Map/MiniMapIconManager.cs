// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.MiniMapIconManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Map;

public class MiniMapIconManager : BattleSingletonBase<MiniMapIconManager>
{
  private Dictionary<int, Queue<MapIconData>> m_IconPool;
  private Transform m_Parent;

  public void SetParent(Transform parent) => this.m_Parent = parent;

  public override void Init()
  {
    if ((Object) this.m_Parent == (Object) null)
      return;
    base.Init();
    if (this.m_IconPool != null)
      return;
    this.m_IconPool = new Dictionary<int, Queue<MapIconData>>();
  }

  public override void UnInit()
  {
    base.UnInit();
    this.m_Parent = (Transform) null;
    if (this.m_IconPool == null)
      return;
    foreach (KeyValuePair<int, Queue<MapIconData>> keyValuePair in this.m_IconPool)
    {
      int num;
      Queue<MapIconData> mapIconDataQueue1;
      keyValuePair.Deconstruct(out num, out mapIconDataQueue1);
      Queue<MapIconData> mapIconDataQueue2 = mapIconDataQueue1;
      while (mapIconDataQueue2.Count > 0)
      {
        MapIconData reference = mapIconDataQueue2.Dequeue();
        if (reference != null)
          ((IReference) reference).Release();
      }
    }
    this.m_IconPool.Clear();
    this.m_IconPool = (Dictionary<int, Queue<MapIconData>>) null;
  }

  public override void OnEnter()
  {
    base.OnEnter();
    if (LevelManager.InCity)
      return;
    this.PreloadEnemyIcon();
    this.PreloadOther();
  }

  protected override void OnExit()
  {
    base.OnExit();
    if (this.m_IconPool == null)
      return;
    foreach (KeyValuePair<int, Queue<MapIconData>> keyValuePair in this.m_IconPool)
    {
      int num;
      Queue<MapIconData> mapIconDataQueue1;
      keyValuePair.Deconstruct(out num, out mapIconDataQueue1);
      Queue<MapIconData> mapIconDataQueue2 = mapIconDataQueue1;
      while (mapIconDataQueue2.Count > 0)
      {
        MapIconData reference = mapIconDataQueue2.Dequeue();
        if (reference != null)
          ((IReference) reference).Release();
      }
    }
    this.m_IconPool.Clear();
  }

  private void PreloadEnemyIcon()
  {
    Dictionary<int, int> dictionary = IDictionaryPool<int, int>.Get();
    if (Singleton<MapManager>.instance.GetPreLoadMapAllRoomEmys(dictionary) && dictionary != null && dictionary.Count > 0)
    {
      foreach (KeyValuePair<int, int> keyValuePair in dictionary)
      {
        int num1;
        int num2;
        keyValuePair.Deconstruct(out num1, out num2);
        int key = num1;
        int count = num2;
        EnemySht enemySht = Singleton<ExcelDataLoader>.instance.Get<EnemySht>(key);
        EnemyLevelSht enemyLevelSht = Singleton<ExcelDataLoader>.instance.Get<EnemyLevelSht>(key);
        int miniMapIcon1 = enemySht != null ? enemySht.MiniMapIcon : 0;
        int miniMapIcon2 = enemyLevelSht != null ? enemyLevelSht.MiniMapIcon : 0;
        this.Preload(miniMapIcon2 > 0 ? miniMapIcon2 : miniMapIcon1, count);
      }
    }
    IDictionaryPool<int, int>.Release(dictionary);
  }

  private void PreloadOther()
  {
    GameSettingAsset settingAsset = Singleton<GameSettingManager>.instance?.settingAsset;
    if ((!((Object) settingAsset != (Object) null) ? 0 : (settingAsset.GameSettingDataUser?.GameSettingGamePlay?.HideMapIconUnderA ?? default ? 1 : 0)) != 0 || GameConfigUtilities.MiniMapUnderA == null || GameConfigUtilities.MiniMapUnderA.Count <= 0)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in GameConfigUtilities.MiniMapUnderA)
    {
      int resID;
      int count;
      keyValuePair.Deconstruct(out resID, out count);
      this.Preload(resID, count);
    }
  }

  private void Preload(int resID, int count)
  {
    string path = "";
    if (!ResourceSheetMananger.GetPath(resID, ref path))
      return;
    if (this.m_IconPool == null)
      this.m_IconPool = new Dictionary<int, Queue<MapIconData>>();
    Queue<MapIconData> mapIconDataQueue;
    if (!this.m_IconPool.TryGetValue(resID, out mapIconDataQueue))
    {
      mapIconDataQueue = new Queue<MapIconData>();
      this.m_IconPool.Add(resID, mapIconDataQueue);
    }
    for (int index = 0; index < count; ++index)
    {
      MapIconData one = this.CreateOne(path, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
      {
        entity.transform.SetParent(this.m_Parent);
        entity.gameObject.CustomActive(false);
      }));
      one.resID = resID;
      mapIconDataQueue.Enqueue(one);
    }
  }

  private MapIconData CreateOne(string path, TPSFramework.CreateBeObjectSuccessCallback callback = null)
  {
    return EntityExtension.ShowMapIcon(path, callback);
  }

  public MapIconData Create(int resID, TPSFramework.CreateBeObjectSuccessCallback callback = null)
  {
    string path = "";
    if (!ResourceSheetMananger.GetPath(resID, ref path))
      return (MapIconData) null;
    Queue<MapIconData> mapIconDataQueue;
    if (this.m_IconPool.TryGetValue(resID, out mapIconDataQueue) && mapIconDataQueue.Count > 0)
    {
      MapIconData mapIconData = mapIconDataQueue.Dequeue();
      if ((Object) mapIconData.BeObject != (Object) null)
      {
        mapIconData.BeObject.CustomActive(true);
        if (callback != null)
          callback(mapIconData.BeObject);
        return mapIconData;
      }
      mapIconDataQueue.Enqueue(mapIconData);
    }
    MapIconData one = this.CreateOne(path, callback);
    one.resID = resID;
    return one;
  }

  public void Recycle(MapIconData data)
  {
    if (this.m_IconPool == null || data == null)
      return;
    Queue<MapIconData> mapIconDataQueue;
    if (!this.m_IconPool.TryGetValue(data.resID, out mapIconDataQueue))
    {
      mapIconDataQueue = new Queue<MapIconData>();
      this.m_IconPool.Add(data.resID, mapIconDataQueue);
    }
    if ((Object) data.BeObject != (Object) null)
    {
      data.BeObject.CustomActive(false);
      mapIconDataQueue.Enqueue(data);
    }
    else
      ((IReference) data).Release();
  }
}
