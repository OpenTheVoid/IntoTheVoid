// Decompiled with JetBrains decompiler
// Type: RuntimeCollectPreloadData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class RuntimeCollectPreloadData : SerializedScriptableObject
{
  public int id;
  public int SkillTimeMs;
  public PreloadCollectType CollectType;
  public List<RuntimeCollectPreloadDataCount> resList;
  public List<RuntimeCollectPreloadDataCount> dbuffList;
  public List<RuntimeCollectPreloadDataCount> entityList;
  public List<RuntimeCollectPreloadDataCount> alliedList;
  public List<RuntimeCollectPreloadDataCount> commonEntityList;
  public List<RuntimeCollectPreloadDataCount> blackList;

  public bool ShowIfSkillTime()
  {
    PreloadCollectType collectType = this.CollectType;
    return (collectType == PreloadCollectType.Enemy ? 0 : (collectType != PreloadCollectType.Allied ? 1 : 0)) == 0;
  }

  public List<RuntimeCollectPreloadDataCount> ShouldAddToList(RuntimeCollectPreloadDataCount data)
  {
    bool flag = Singleton<ExcelDataLoader>.instance.Get<EntitySht>(data.Id) != null;
    bool isBlack = data.isBlack;
    bool isCommonEntity = data.isCommonEntity;
    if ((Object) ResourceManager.LoadAssetSync<DBuffData>(AssetPathUtility.GetBuffScriptablePath(data.Id)) != (Object) null)
      return this.dbuffList;
    if (isBlack)
      return this.blackList;
    if (!flag)
      return this.resList;
    return isCommonEntity ? this.commonEntityList : this.entityList;
  }

  public void PostProcess()
  {
    List<RuntimeCollectPreloadDataCount> preloadDataCountList = new List<RuntimeCollectPreloadDataCount>();
    preloadDataCountList.AddRange((IEnumerable<RuntimeCollectPreloadDataCount>) this.resList);
    preloadDataCountList.AddRange((IEnumerable<RuntimeCollectPreloadDataCount>) this.entityList);
    preloadDataCountList.AddRange((IEnumerable<RuntimeCollectPreloadDataCount>) this.commonEntityList);
    preloadDataCountList.AddRange((IEnumerable<RuntimeCollectPreloadDataCount>) this.blackList);
    preloadDataCountList.AddRange((IEnumerable<RuntimeCollectPreloadDataCount>) this.dbuffList);
    this.resList.Clear();
    this.entityList.Clear();
    this.commonEntityList.Clear();
    this.blackList.Clear();
    this.dbuffList.Clear();
    foreach (RuntimeCollectPreloadDataCount data in preloadDataCountList)
      this.ShouldAddToList(data).Add(data);
  }

  public void Init(int id)
  {
    this.id = id;
    if (this.resList == null)
      this.resList = new List<RuntimeCollectPreloadDataCount>();
    if (this.entityList == null)
      this.entityList = new List<RuntimeCollectPreloadDataCount>();
    if (this.commonEntityList == null)
      this.commonEntityList = new List<RuntimeCollectPreloadDataCount>();
    if (this.blackList == null)
      this.blackList = new List<RuntimeCollectPreloadDataCount>();
    if (this.dbuffList != null)
      return;
    this.dbuffList = new List<RuntimeCollectPreloadDataCount>();
  }
}
