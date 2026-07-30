// Decompiled with JetBrains decompiler
// Type: TPS.UI.TimelineResourceLoader
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Frame.Render;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using TPSFramework;
using UniRx.Async;
using UnityGameFramework.Runtime;

#nullable disable
namespace TPS.UI;

public class TimelineResourceLoader : IDisposable
{
  private readonly List<CommonEntityData> _commonEntityDatas = new List<CommonEntityData>();
  public PrefabLightmapData LightmapData;
  private const int LoadTimeoutMs = 3000;

  public async UniTask<Dictionary<string, Entity>> LoadPrefabsAsync(
    List<TimelineBindingInfo.PrefabInfo> prefabInfos,
    CancellationToken cancellationToken = default (CancellationToken))
  {
    return prefabInfos == null || prefabInfos.Count == 0 ? new Dictionary<string, Entity>() : await this.LoadPrefabsInternalAsync<TimelineBindingInfo.PrefabInfo>(prefabInfos, (Func<TimelineBindingInfo.PrefabInfo, string>) (info => info.prefabPath), (Func<TimelineBindingInfo.PrefabInfo, string>) (info => info.nodeName), cancellationToken);
  }

  public async UniTask<Dictionary<string, Entity>> LoadWeaponPrefabsAsync(
    List<TimelineBindingInfo.WeaponPrefabInfo> weaponPrefabInfos,
    CancellationToken cancellationToken = default (CancellationToken))
  {
    return weaponPrefabInfos == null || weaponPrefabInfos.Count == 0 ? new Dictionary<string, Entity>() : await this.LoadPrefabsInternalAsync<TimelineBindingInfo.WeaponPrefabInfo>(weaponPrefabInfos, (Func<TimelineBindingInfo.WeaponPrefabInfo, string>) (info => info.prefabPath), (Func<TimelineBindingInfo.WeaponPrefabInfo, string>) (info => info.nodeName), cancellationToken);
  }

  private async UniTask<Dictionary<string, Entity>> LoadPrefabsInternalAsync<T>(
    List<T> prefabInfos,
    Func<T, string> pathSelector,
    Func<T, string> nodeNameSelector,
    CancellationToken cancellationToken)
  {
    Dictionary<string, Entity> loadedEntities = new Dictionary<string, Entity>();
    cancellationToken.ThrowIfCancellationRequested();
    (List<CommonEntityData> entityDatas, List<string> nodeNames) loadingData = this.PrepareLoadingData<T>(prefabInfos, pathSelector, nodeNameSelector);
    if (loadingData.entityDatas.Count == 0)
      return loadedEntities;
    this._commonEntityDatas.AddRange((IEnumerable<CommonEntityData>) loadingData.entityDatas);
    this.BuildResultDictionary(await this.WaitForEntitiesLoadAsync(loadingData.entityDatas, cancellationToken), loadingData.nodeNames, loadedEntities);
    return loadedEntities;
  }

  private (List<CommonEntityData> entityDatas, List<string> nodeNames) PrepareLoadingData<T>(
    List<T> prefabInfos,
    Func<T, string> pathSelector,
    Func<T, string> nodeNameSelector,
    CreateBeObjectSuccessCallback createBeObjectSuccessCallback = null)
  {
    List<string> stringList = new List<string>(prefabInfos.Count);
    List<CommonEntityData> commonEntityDataList = new List<CommonEntityData>(prefabInfos.Count);
    foreach (T prefabInfo in prefabInfos)
    {
      string path = pathSelector(prefabInfo);
      if (!string.IsNullOrEmpty(path))
      {
        string str = nodeNameSelector(prefabInfo);
        stringList.Add(str);
        CommonEntityData commonEntityData = EntityExtension.Show3DUIEntity(path, createBeObjectSuccessCallback);
        commonEntityDataList.Add(commonEntityData);
      }
    }
    return (commonEntityDataList, stringList);
  }

  private async UniTask<Entity[]> WaitForEntitiesLoadAsync(
    List<CommonEntityData> entityDatas,
    CancellationToken cancellationToken)
  {
    Entity[] results = new Entity[entityDatas.Count];
    CancellationTokenSource timeoutCts = new CancellationTokenSource(3000);
    CancellationTokenSource combinedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutCts.Token);
    try
    {
      await UniTask.WaitUntil((Func<bool>) (() => entityDatas.All<CommonEntityData>(new Func<CommonEntityData, bool>(TimelineResourceLoader.IsEntityLoaded))), cancellationToken: combinedCts.Token);
      for (int index = 0; index < entityDatas.Count; ++index)
        results[index] = entityDatas[index].BeObject?.Entity;
    }
    catch (OperationCanceledException ex)
    {
      for (int index = 0; index < entityDatas.Count; ++index)
        results[index] = TimelineResourceLoader.IsEntityLoaded(entityDatas[index]) ? entityDatas[index].BeObject?.Entity : (Entity) null;
    }
    finally
    {
      timeoutCts.Dispose();
      combinedCts.Dispose();
    }
    cancellationToken.ThrowIfCancellationRequested();
    Entity[] entityArray = results;
    results = (Entity[]) null;
    timeoutCts = (CancellationTokenSource) null;
    combinedCts = (CancellationTokenSource) null;
    return entityArray;
  }

  private static bool IsEntityLoaded(CommonEntityData entityData)
  {
    return entityData != null && (bool) (UnityEngine.Object) entityData.BeObject && entityData.Id == entityData.BeObject.Id && entityData.BeObject.isActiveAndEnabled;
  }

  private void BuildResultDictionary(
    Entity[] entities,
    List<string> nodeNames,
    Dictionary<string, Entity> loadedEntities)
  {
    for (int index = 0; index < entities.Length; ++index)
    {
      Entity entity = entities[index];
      string nodeName = nodeNames[index];
      if ((bool) (UnityEngine.Object) entity && !string.IsNullOrEmpty(nodeName))
        loadedEntities[nodeName] = entity;
      else
        string.IsNullOrEmpty(nodeName);
      if (!(bool) (UnityEngine.Object) this.LightmapData)
        this.LightmapData = entity.GetComponent<PrefabLightmapData>();
    }
  }

  public void CleanupResources()
  {
    foreach (CommonEntityData commonEntityData in this._commonEntityDatas)
    {
      if (commonEntityData != null)
      {
        try
        {
          EntityExtension.HideEntityWithLoading(commonEntityData.Id);
        }
        catch (Exception ex)
        {
          LogManager.LogError("[TimelineResourceLoader]===清理实体资源时发生错误: " + ex.Message);
        }
      }
    }
    this.LightmapData = (PrefabLightmapData) null;
    this._commonEntityDatas.Clear();
  }

  public void Dispose() => this.CleanupResources();
}
