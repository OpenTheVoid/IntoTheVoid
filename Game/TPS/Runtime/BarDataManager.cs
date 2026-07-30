// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BarDataManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Map;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class BarDataManager : BattleSingletonBase<BarDataManager>
{
  private Dictionary<BeUnit, List<BarEntityData>> barDic;
  private Dictionary<int, BarEntityData> delayBarPool;
  private Dictionary<BeUnit, float> beAimTimeStamp;
  private GameSettingManager.GameSettingFieldObserver observer;
  public bool isShowHp;
  private const string GroupName = "BarEntity";

  public override void Init()
  {
    base.Init();
    this.barDic = new Dictionary<BeUnit, List<BarEntityData>>();
    this.delayBarPool = new Dictionary<int, BarEntityData>();
    this.beAimTimeStamp = new Dictionary<BeUnit, float>();
    this.observer = Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.GamePlay, 4, (Action<object>) (value => this.isShowHp = (bool) value));
    if (LevelManager.InCity)
      return;
    this.PreloadEnemyBar();
  }

  public override void UnInit()
  {
    base.UnInit();
    this.observer?.Release();
    this.observer = (GameSettingManager.GameSettingFieldObserver) null;
    this.Clear();
  }

  public override void OnEnter()
  {
    GameGlobalManager.s_OnApplicationUpdate += new Action<float>(this.Update);
    this.Clean();
  }

  protected override void OnExit()
  {
    GameGlobalManager.s_OnApplicationUpdate -= new Action<float>(this.Update);
    this.Clean();
  }

  private void Clear()
  {
    if (this.barDic != null)
    {
      foreach (KeyValuePair<BeUnit, List<BarEntityData>> keyValuePair in this.barDic)
      {
        BeUnit beUnit;
        List<BarEntityData> barEntityDataList1;
        keyValuePair.Deconstruct(out beUnit, out barEntityDataList1);
        List<BarEntityData> barEntityDataList2 = barEntityDataList1;
        if (!LinqExtensions.IsNullOrEmpty<BarEntityData>((IList<BarEntityData>) barEntityDataList2))
        {
          for (int index = 0; index < this.barDic.Count; ++index)
            ((IReference) barEntityDataList2[index]).Release();
        }
      }
      this.barDic.Clear();
      this.barDic = (Dictionary<BeUnit, List<BarEntityData>>) null;
    }
    if (this.delayBarPool != null)
    {
      foreach (KeyValuePair<int, BarEntityData> keyValuePair in this.delayBarPool)
      {
        int num;
        BarEntityData barEntityData;
        keyValuePair.Deconstruct(out num, out barEntityData);
        BarEntityData reference = barEntityData;
        if (reference != null)
          ((IReference) reference).Release();
      }
      this.delayBarPool?.Clear();
      this.delayBarPool = (Dictionary<int, BarEntityData>) null;
    }
    this.beAimTimeStamp?.Clear();
    this.beAimTimeStamp = (Dictionary<BeUnit, float>) null;
  }

  private void Clean()
  {
    if (this.barDic != null)
    {
      foreach (KeyValuePair<BeUnit, List<BarEntityData>> keyValuePair in this.barDic)
      {
        BeUnit beUnit;
        List<BarEntityData> barEntityDataList1;
        keyValuePair.Deconstruct(out beUnit, out barEntityDataList1);
        List<BarEntityData> barEntityDataList2 = barEntityDataList1;
        if (!LinqExtensions.IsNullOrEmpty<BarEntityData>((IList<BarEntityData>) barEntityDataList2))
        {
          for (int index = 0; index < this.barDic.Count; ++index)
            ((IReference) barEntityDataList2[index]).Release();
        }
      }
      this.barDic.Clear();
    }
    if (this.delayBarPool != null)
    {
      foreach (KeyValuePair<int, BarEntityData> keyValuePair in this.delayBarPool)
      {
        int num;
        BarEntityData barEntityData;
        keyValuePair.Deconstruct(out num, out barEntityData);
        BarEntityData reference = barEntityData;
        if (reference != null)
          ((IReference) reference).Release();
      }
      this.delayBarPool.Clear();
    }
    this.beAimTimeStamp?.Clear();
  }

  private void PreloadEnemyBar()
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
        int num3 = num2;
        EnemyLevelSht enemyLevelSht = Singleton<ExcelDataLoader>.instance.Get<EnemyLevelSht>(key);
        if (enemyLevelSht.EnmType != EnmType.Epic)
        {
          bool flag = enemyLevelSht.EnmType == EnmType.Elite;
          for (int index = 0; index < num3; ++index)
          {
            this.PreloadEntity<HpBarEntityObject>(flag ? 61270050 : 61270051);
            this.PreloadEntity<FalterBarEntityObject>(flag ? 61266028 : 61266027);
          }
        }
      }
    }
    IDictionaryPool<int, int>.Release(dictionary);
  }

  private void PreloadEntity<T>(int excelID)
  {
    int serialId = EntityExtension.GenerateSerialId();
    string entityGroupName = this.CheckBarEntityGroup();
    string path = this.GetPath(excelID);
    GameEntry.Entity.PreLoadEntity(serialId, typeof (T), path, entityGroupName, (object) this);
  }

  private string CheckBarEntityGroup()
  {
    if (!GameEntry.Entity.HasEntityGroup("BarEntity"))
      GameEntry.Entity.AddEntityGroup("BarEntity", 20f, 100, 60f, 0);
    return "BarEntity";
  }

  private string GetPath(int excelID)
  {
    if (excelID == 0)
    {
      LogManager.LogError("@策划 [RESLoad] error id == 0");
      return (string) null;
    }
    string path = "";
    if (!ResourceSheetMananger.GetPath(excelID, ref path))
      LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] not find @id:{0}", excelID));
    if (string.IsNullOrEmpty(path))
    {
      LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] path is empty  @id:{0}", excelID));
      return (string) null;
    }
    path = AssetPathUtility.GetResFullPath(path);
    return path;
  }

  private void Update(float deltaTime)
  {
    if (this.barDic == null)
      return;
    foreach (KeyValuePair<BeUnit, List<BarEntityData>> keyValuePair in this.barDic)
    {
      BeUnit beUnit1;
      List<BarEntityData> barEntityDataList;
      keyValuePair.Deconstruct(out beUnit1, out barEntityDataList);
      BeUnit beUnit2 = beUnit1;
      if (!LinqExtensions.IsNullOrEmpty<BarEntityData>((IList<BarEntityData>) barEntityDataList))
        Opsive.Shared.Events.EventHandler.ExecuteEvent<float>((object) beUnit2, "UpdateBar", deltaTime);
    }
  }

  public void Add(BeUnit beUnit, BarEntityData data)
  {
    if (beUnit == null || data == null)
      return;
    List<BarEntityData> barEntityDataList;
    if (this.barDic.TryGetValue(beUnit, out barEntityDataList))
      barEntityDataList.Add(data);
    else
      this.barDic.Add(beUnit, new List<BarEntityData>()
      {
        data
      });
  }

  public bool Remove(BeUnit beUnit, BarEntityData data, bool force = false)
  {
    List<BarEntityData> barEntityDataList;
    if (beUnit == null || data == null || !this.barDic.TryGetValue(beUnit, out barEntityDataList) || !barEntityDataList.Remove(data))
      return false;
    if (data.CanDestroyImmediate() | force)
    {
      ((IReference) data).Release();
    }
    else
    {
      this.AddDelay(data);
      data.SetFadeAnimation();
    }
    return true;
  }

  private void AddDelay(BarEntityData data)
  {
    if (this.delayBarPool == null || data == null)
      return;
    this.delayBarPool[data.Id] = data;
  }

  public void RemoveDelay(int id)
  {
    BarEntityData reference;
    if (this.delayBarPool == null || !this.delayBarPool.TryGetValue(id, out reference))
      return;
    this.delayBarPool.Remove(id);
    ((IReference) reference).Release();
  }

  public void BeAim(BeUnit beUnit) => this.beAimTimeStamp[beUnit] = Time.time;

  public bool IsBeAim(BeUnit beUnit)
  {
    float num;
    return this.beAimTimeStamp.TryGetValue(beUnit, out num) && (double) Time.time - (double) num < 2.0;
  }
}
