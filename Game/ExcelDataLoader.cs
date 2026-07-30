// Decompiled with JetBrains decompiler
// Type: ExcelDataLoader
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class ExcelDataLoader : Singleton<ExcelDataLoader>
{
  private EEDataManager _eeDataManager;
  private int _characterFirstID;
  private int _enemyFirstID;
  private int _alliedFirstID;
  private int _interactionFirstID;
  private int _enemyFirstLevelID;
  private int _alliedFirstLevelID;
  private int _interactionFirstLevelID;
  private int _resourceFirstID;
  private int _resourceLastID;
  private List<int> allFrameID;

  public override void Init()
  {
    base.Init();
    this._eeDataManager = new EEDataManager();
    this._eeDataManager.Init();
    this._characterFirstID = this.GetList<CharacterSht>()[0].ID;
    this._alliedFirstID = this.GetList<AlliedSht>()[0].ID;
    this._interactionFirstID = this.GetList<InteractionSht>()[0].ID;
    this._enemyFirstID = this.GetList<EnemySht>()[0].ID;
    this._enemyFirstLevelID = this.GetList<EnemyLevelSht>()[0].ID;
    this._interactionFirstLevelID = this.GetList<InteractionLevelSht>()[0].ID;
    this._alliedFirstLevelID = this.GetList<AlliedLevelSht>()[0].ID;
    this._resourceFirstID = this.GetList<ResourceSht>()[0].ID;
    List<ResourceSht> list = this.GetList<ResourceSht>();
    this._resourceLastID = list[list.Count - 1].ID;
  }

  public void ForceClean() => this._eeDataManager?.ForceCleanupUnusedCache();

  public System.Type GetLevelIDType(int id)
  {
    if (id >= this._alliedFirstLevelID)
      return typeof (AlliedLevelSht);
    if (id >= this._enemyFirstLevelID)
      return typeof (EnemyLevelSht);
    return id >= this._interactionFirstLevelID ? typeof (InteractionLevelSht) : (System.Type) null;
  }

  public System.Type GetIDType(int id)
  {
    if (id >= this._enemyFirstID)
      return typeof (EnemySht);
    if (id >= this._interactionFirstID)
      return typeof (InteractionSht);
    if (id >= this._alliedFirstID)
      return typeof (AlliedSht);
    return id >= this._characterFirstID ? typeof (CharacterSht) : (System.Type) null;
  }

  public bool CheckIDIsInResource(int id)
  {
    return id >= this._resourceFirstID && id <= this._resourceLastID;
  }

  public T Get<T>(int key) where T : EERowData
  {
    return this._eeDataManager == null || key <= 0 ? default (T) : this._eeDataManager.Get<T>(key);
  }

  public EERowData Get(int key, System.Type type)
  {
    return this._eeDataManager == null ? (EERowData) null : this._eeDataManager.Get(key, type);
  }

  public List<T> GetList<T>() where T : EERowData
  {
    return this._eeDataManager == null ? (List<T>) null : this._eeDataManager.GetList<T>();
  }

  public List<EERowData> GetListByType(System.Type type) => this._eeDataManager.GetList(type);

  public List<int> GetAllFrameID()
  {
    if (this.allFrameID != null)
      return this.allFrameID;
    List<MasteryRankSht> list = this.GetList<MasteryRankSht>();
    if (LinqExtensions.IsNullOrEmpty<MasteryRankSht>((IList<MasteryRankSht>) list))
      return (List<int>) null;
    this.allFrameID = new List<int>();
    for (int index1 = 0; index1 < list.Count; ++index1)
    {
      int[] unlockEquip = list[index1].UnlockEquip;
      if (!LinqExtensions.IsNullOrEmpty<int>((IList<int>) unlockEquip))
      {
        for (int index2 = 0; index2 < unlockEquip.Length; ++index2)
        {
          FrameSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSht>(unlockEquip[index2]);
          if (shtByItemLinkId != null)
            this.allFrameID.Add(shtByItemLinkId.ID);
        }
      }
    }
    return this.allFrameID;
  }

  public class DataLoaderResources : IEEDataLoader
  {
    public EERowDataCollection Load(string sheetClassName)
    {
      string str = sheetClassName;
      return Resources.Load(EESettings.Current.GeneratedAssetPath.Substring(EESettings.Current.GeneratedAssetPath.IndexOf("Resources/", StringComparison.Ordinal) + "Resources/".Length) + str) as EERowDataCollection;
    }

    public void Release(EERowDataCollection collection)
    {
      Resources.UnloadAsset((UnityEngine.Object) collection);
    }
  }

  public class DataLoaderABRes : IEEDataLoader
  {
    public EERowDataCollection Load(string sheetClassName)
    {
      return ResourceManager.LoadAssetSync<EERowDataCollection>($"{EESettings.Current.GeneratedAssetPath}{sheetClassName}.asset");
    }

    public void Release(EERowDataCollection collection)
    {
      ResourceManager.UnloadAsset((object) collection);
    }
  }
}
