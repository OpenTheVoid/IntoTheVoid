// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.PreloadCoordinator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.Entity;
using System;
using System.Collections.Generic;
using TPS.Performance;
using TPSData;
using TPSFramework;
using UnityEngine;
using UnityGameFramework.Editor;

#nullable disable
namespace TPS.RunTime;

public class PreloadCoordinator
{
  private readonly Dictionary<string, List<PreloadIntent>> _scopeIntents = new Dictionary<string, List<PreloadIntent>>();
  private readonly Dictionary<string, Dictionary<PreloadResourceType, HashSet<int>>> _scopeIds = new Dictionary<string, Dictionary<PreloadResourceType, HashSet<int>>>();
  private string _lastScopeKey;
  private string _currentScopeKey;
  private Dictionary<PreloadResourceType, HashSet<int>> _lastRetainIds;
  private Dictionary<PreloadResourceType, HashSet<int>> _lastReleaseIds;
  private readonly Dictionary<PreloadResourceType, Dictionary<int, UnityEngine.Object>> _pinnedAssets = new Dictionary<PreloadResourceType, Dictionary<int, UnityEngine.Object>>()
  {
    {
      PreloadResourceType.Effect,
      new Dictionary<int, UnityEngine.Object>()
    },
    {
      PreloadResourceType.Entity,
      new Dictionary<int, UnityEngine.Object>()
    },
    {
      PreloadResourceType.CommonEntity,
      new Dictionary<int, UnityEngine.Object>()
    },
    {
      PreloadResourceType.Allied,
      new Dictionary<int, UnityEngine.Object>()
    },
    {
      PreloadResourceType.Enemy,
      new Dictionary<int, UnityEngine.Object>()
    }
  };
  private int _currentTotal;
  private int _currentFinished;
  private readonly HashSet<int> _liveInstances = new HashSet<int>();
  private readonly Dictionary<PreloadResourceType, Dictionary<int, HashSet<int>>> _resourceInstanceMap = new Dictionary<PreloadResourceType, Dictionary<int, HashSet<int>>>()
  {
    {
      PreloadResourceType.Effect,
      new Dictionary<int, HashSet<int>>()
    },
    {
      PreloadResourceType.Entity,
      new Dictionary<int, HashSet<int>>()
    },
    {
      PreloadResourceType.CommonEntity,
      new Dictionary<int, HashSet<int>>()
    },
    {
      PreloadResourceType.Allied,
      new Dictionary<int, HashSet<int>>()
    },
    {
      PreloadResourceType.Enemy,
      new Dictionary<int, HashSet<int>>()
    }
  };
  private readonly Dictionary<int, UnityGameFramework.Runtime.Entity> _lockedEntities = new Dictionary<int, UnityGameFramework.Runtime.Entity>();
  private const float KeepExpireTime = 3.40282347E+38f;
  private const float KeepReleaseInterval = 3.40282347E+38f;
  private const float ReleaseExpireTime = 5f;
  private const float ReleaseIntervalTime = 1f;

  public static PreloadCoordinator Instance { get; } = new PreloadCoordinator();

  public void BeginScope(string scopeKey)
  {
    this._currentScopeKey = scopeKey ?? "default";
    if (!this._scopeIntents.ContainsKey(this._currentScopeKey))
      this._scopeIntents[this._currentScopeKey] = new List<PreloadIntent>();
    if (!this._scopeIds.ContainsKey(this._currentScopeKey))
      this._scopeIds[this._currentScopeKey] = new Dictionary<PreloadResourceType, HashSet<int>>()
      {
        {
          PreloadResourceType.Effect,
          new HashSet<int>()
        },
        {
          PreloadResourceType.Entity,
          new HashSet<int>()
        },
        {
          PreloadResourceType.CommonEntity,
          new HashSet<int>()
        },
        {
          PreloadResourceType.Allied,
          new HashSet<int>()
        },
        {
          PreloadResourceType.Enemy,
          new HashSet<int>()
        }
      };
    this._currentTotal = 0;
    this._currentFinished = 0;
    this._liveInstances.Clear();
    ResourceLoadMonitor.BeginCycle(this._currentScopeKey);
  }

  public void RegisterEffect(int id, int count)
  {
    if (id == 22500036)
      Debug.LogError((object) "RegisterEffect !!");
    if (id <= 0 || count <= 0)
      return;
    this.EnsureCurrentScope();
    this._scopeIntents[this._currentScopeKey].Add(new PreloadIntent()
    {
      Type = PreloadResourceType.Effect,
      Id = id,
      Count = count,
      GroupName = EntityExtension.CheckEffectGroup()
    });
    this._scopeIds[this._currentScopeKey][PreloadResourceType.Effect].Add(id);
    this._currentTotal += count;
  }

  public void RegisterEntity(int id, int count)
  {
    if (id == 22500036)
      Debug.LogError((object) "RegisterEntity !!");
    if (id <= 0 || count <= 0)
      return;
    this.EnsureCurrentScope();
    string entityGroupByExcelId = PreloadCoordinator.GetEntityGroupByExcelId(id);
    this._scopeIntents[this._currentScopeKey].Add(new PreloadIntent()
    {
      Type = PreloadResourceType.Entity,
      Id = id,
      Count = count,
      GroupName = entityGroupByExcelId
    });
    this._scopeIds[this._currentScopeKey][PreloadResourceType.Entity].Add(id);
    this._currentTotal += count;
  }

  public void RegisterAllied(int id, int count)
  {
    if (id <= 0 || count <= 0)
      return;
    this.EnsureCurrentScope();
    string str = EntityExtension.CheckEnemyGroup();
    this._scopeIntents[this._currentScopeKey].Add(new PreloadIntent()
    {
      Type = PreloadResourceType.Allied,
      Id = id,
      Count = count,
      GroupName = str
    });
    this._scopeIds[this._currentScopeKey][PreloadResourceType.Allied].Add(id);
    this._currentTotal += count;
  }

  public void RegisterEnemy(int id, int count)
  {
    if (id <= 0 || count <= 0)
      return;
    this.EnsureCurrentScope();
    string str = EntityExtension.CheckEnemyGroup();
    this._scopeIntents[this._currentScopeKey].Add(new PreloadIntent()
    {
      Type = PreloadResourceType.Enemy,
      Id = id,
      Count = count,
      GroupName = str
    });
    this._scopeIds[this._currentScopeKey][PreloadResourceType.Enemy].Add(id);
    this._currentTotal += count;
  }

  public void RegisterCommonEntity(int id, int count, string groupName)
  {
    if (id == 22500036)
      Debug.LogError((object) "RegisterCommonEntity !!");
    if (id <= 0 || count <= 0)
      return;
    this.EnsureCurrentScope();
    string str = string.IsNullOrEmpty(groupName) ? EntityExtension.CheckCommonEntityGroup() : EntityExtension.CheckGroup(groupName);
    this._scopeIntents[this._currentScopeKey].Add(new PreloadIntent()
    {
      Type = PreloadResourceType.CommonEntity,
      Id = id,
      Count = count,
      GroupName = str
    });
    this._scopeIds[this._currentScopeKey][PreloadResourceType.CommonEntity].Add(id);
    this._currentTotal += count;
  }

  public void EndScopeAndApplyTransition()
  {
    if (string.IsNullOrEmpty(this._currentScopeKey))
      return;
    string lastScopeKey = this._lastScopeKey;
    string currentScopeKey = this._currentScopeKey;
    if (!string.IsNullOrEmpty(lastScopeKey) && this._scopeIntents.ContainsKey(lastScopeKey) && this._scopeIntents.ContainsKey(currentScopeKey))
    {
      HashSet<string> stringSet1 = PreloadCoordinator.CollectGroups(this._scopeIntents[lastScopeKey]);
      HashSet<string> stringSet2 = PreloadCoordinator.CollectGroups(this._scopeIntents[currentScopeKey]);
      Dictionary<PreloadResourceType, HashSet<int>> scopeId1 = this._scopeIds.ContainsKey(lastScopeKey) ? this._scopeIds[lastScopeKey] : (Dictionary<PreloadResourceType, HashSet<int>>) null;
      Dictionary<PreloadResourceType, HashSet<int>> scopeId2 = this._scopeIds.ContainsKey(currentScopeKey) ? this._scopeIds[currentScopeKey] : (Dictionary<PreloadResourceType, HashSet<int>>) null;
      this._lastRetainIds = new Dictionary<PreloadResourceType, HashSet<int>>()
      {
        {
          PreloadResourceType.Effect,
          new HashSet<int>()
        },
        {
          PreloadResourceType.Entity,
          new HashSet<int>()
        },
        {
          PreloadResourceType.CommonEntity,
          new HashSet<int>()
        },
        {
          PreloadResourceType.Allied,
          new HashSet<int>()
        },
        {
          PreloadResourceType.Enemy,
          new HashSet<int>()
        }
      };
      this._lastReleaseIds = new Dictionary<PreloadResourceType, HashSet<int>>()
      {
        {
          PreloadResourceType.Effect,
          new HashSet<int>()
        },
        {
          PreloadResourceType.Entity,
          new HashSet<int>()
        },
        {
          PreloadResourceType.CommonEntity,
          new HashSet<int>()
        },
        {
          PreloadResourceType.Allied,
          new HashSet<int>()
        },
        {
          PreloadResourceType.Enemy,
          new HashSet<int>()
        }
      };
      foreach (string groupName in stringSet1)
      {
        if (stringSet2.Contains(groupName))
          PreloadCoordinator.ApplyGroupExpire(groupName, float.MaxValue, float.MaxValue);
        else
          PreloadCoordinator.ApplyGroupExpire(groupName, 5f, 1f);
      }
      foreach (string groupName in stringSet2)
        PreloadCoordinator.ApplyGroupExpire(groupName, float.MaxValue, float.MaxValue);
      if (scopeId1 != null && scopeId2 != null)
      {
        foreach (PreloadResourceType key in scopeId1.Keys)
        {
          HashSet<int> intSet1 = scopeId1[key];
          HashSet<int> intSet2 = scopeId2.ContainsKey(key) ? scopeId2[key] : new HashSet<int>();
          foreach (int num in intSet1)
          {
            if (intSet2.Contains(num))
              this._lastRetainIds[key].Add(num);
            else
              this._lastReleaseIds[key].Add(num);
          }
        }
      }
      this.PinAssetsForScope(currentScopeKey);
      this.UnlockInstancesForRelease(this._lastReleaseIds);
      this.UnpinAssets(this._lastReleaseIds);
    }
    this._lastScopeKey = this._currentScopeKey;
    this._currentScopeKey = (string) null;
    ResourceLoadMonitor.EndCycle();
  }

  private void UnlockInstancesForRelease(
    Dictionary<PreloadResourceType, HashSet<int>> releaseIds)
  {
    UWAMonitor.BeginRelease();
    if (releaseIds == null)
    {
      UWAMonitor.EndRelease();
    }
    else
    {
      foreach (KeyValuePair<PreloadResourceType, HashSet<int>> releaseId in releaseIds)
      {
        PreloadResourceType key1 = releaseId.Key;
        foreach (int key2 in releaseId.Value)
        {
          HashSet<int> intSet;
          if (this._resourceInstanceMap[key1].TryGetValue(key2, out intSet))
          {
            foreach (int num in intSet)
            {
              UnityGameFramework.Runtime.Entity entity = (UnityGameFramework.Runtime.Entity) null;
              if (this._lockedEntities.TryGetValue(num, out entity))
                this._lockedEntities.Remove(num);
              else
                entity = GameEntry.Entity.GetEntity(num);
              if ((UnityEngine.Object) entity != (UnityEngine.Object) null)
                EntityExtension.SetEntityInstanceLocked(entity, false);
            }
            this._resourceInstanceMap[key1].Remove(key2);
          }
        }
      }
      UWAMonitor.EndRelease();
    }
  }

  public void UnlockReleaseSetForCleanup() => this.UnlockInstancesForRelease(this._lastReleaseIds);

  private void EnsureCurrentScope()
  {
    if (!string.IsNullOrEmpty(this._currentScopeKey))
      return;
    this.BeginScope("default");
  }

  private static HashSet<string> CollectGroups(List<PreloadIntent> intents)
  {
    HashSet<string> stringSet = new HashSet<string>();
    for (int index = 0; index < intents.Count; ++index)
    {
      string groupName = intents[index].GroupName;
      if (!string.IsNullOrEmpty(groupName))
        stringSet.Add(groupName);
    }
    return stringSet;
  }

  private static string GetEntityGroupByExcelId(int excelId)
  {
    return AssetPathUtility.GetEntityGroupFullPath(excelId);
  }

  private static void ApplyGroupExpire(
    string groupName,
    float expireTime,
    float releaseIntervalTime)
  {
    if (string.Equals(groupName, "EffectGroup", StringComparison.Ordinal))
    {
      EntityExtension.SetEffectGroupExpire(expireTime, releaseIntervalTime);
    }
    else
    {
      IEntityGroup entityGroup = GameEntry.Entity.GetEntityGroup(groupName);
      if (entityGroup == null)
        return;
      entityGroup.InstanceExpireTime = expireTime;
      entityGroup.InstanceAutoReleaseInterval = releaseIntervalTime;
    }
  }

  public void ApplyGroupExpireStrategy()
  {
    if (string.IsNullOrEmpty(this._lastScopeKey))
      return;
    foreach (string groupName in this._scopeIntents.ContainsKey(this._lastScopeKey) ? PreloadCoordinator.CollectGroups(this._scopeIntents[this._lastScopeKey]) : new HashSet<string>())
      PreloadCoordinator.ApplyGroupExpire(groupName, float.MaxValue, float.MaxValue);
  }

  public Dictionary<PreloadResourceType, HashSet<int>> GetLastReleaseIds() => this._lastReleaseIds;

  public Dictionary<PreloadResourceType, HashSet<int>> GetLastRetainIds() => this._lastRetainIds;

  private void PinAssetsForScope(string scopeKey)
  {
    if (string.IsNullOrEmpty(scopeKey))
      return;
    List<PreloadIntent> scopeIntent = this._scopeIntents.ContainsKey(scopeKey) ? this._scopeIntents[scopeKey] : (List<PreloadIntent>) null;
    if (scopeIntent == null)
      return;
    for (int index = 0; index < scopeIntent.Count; ++index)
    {
      PreloadIntent preloadIntent = scopeIntent[index];
      if (!this._pinnedAssets[preloadIntent.Type].ContainsKey(preloadIntent.Id))
      {
        UnityEngine.Object @object = PreloadCoordinator.LoadAssetById(preloadIntent.Type, preloadIntent.Id);
        if (@object != (UnityEngine.Object) null)
          this._pinnedAssets[preloadIntent.Type][preloadIntent.Id] = @object;
      }
    }
  }

  private void UnpinAssets(
    Dictionary<PreloadResourceType, HashSet<int>> releaseIds)
  {
    if (releaseIds == null)
      return;
    foreach (KeyValuePair<PreloadResourceType, HashSet<int>> releaseId in releaseIds)
    {
      PreloadResourceType key1 = releaseId.Key;
      foreach (int key2 in releaseId.Value)
      {
        if (this._pinnedAssets[key1].TryGetValue(key2, out UnityEngine.Object _))
          this._pinnedAssets[key1].Remove(key2);
      }
    }
  }

  private static UnityEngine.Object LoadAssetById(PreloadResourceType type, int id)
  {
    try
    {
      int resID = id;
      switch (type)
      {
        case PreloadResourceType.Entity:
          EntitySht entitySht = Singleton<ExcelDataLoader>.instance.Get<EntitySht>(id);
          if (entitySht != null)
          {
            resID = entitySht.Prefab;
            break;
          }
          break;
        case PreloadResourceType.Allied:
        case PreloadResourceType.Enemy:
          return (UnityEngine.Object) null;
      }
      string resFullPath = AssetPathUtility.GetResFullPath(resID);
      return string.IsNullOrEmpty(resFullPath) ? (UnityEngine.Object) null : ResourceManager.LoadAssetSync<UnityEngine.Object>(resFullPath);
    }
    catch (Exception ex)
    {
      return (UnityEngine.Object) null;
    }
  }

  public void RegisterInstance(PreloadResourceType type, int resourceId, int serialId)
  {
    this._liveInstances.Add(serialId);
    if (!this._resourceInstanceMap[type].ContainsKey(resourceId))
      this._resourceInstanceMap[type][resourceId] = new HashSet<int>();
    this._resourceInstanceMap[type][resourceId].Add(serialId);
    UnityGameFramework.Runtime.Entity entity = GameEntry.Entity.GetEntity(serialId);
    if (!((UnityEngine.Object) entity != (UnityEngine.Object) null))
      return;
    EntityExtension.SetEntityInstanceLocked(entity, true);
    if (this._lockedEntities.ContainsKey(serialId))
      return;
    this._lockedEntities[serialId] = entity;
  }

  public void RegisterLockedEntity(int serialId, UnityGameFramework.Runtime.Entity entity)
  {
    if (!((UnityEngine.Object) entity != (UnityEngine.Object) null))
      return;
    this._lockedEntities[serialId] = entity;
  }

  public void MarkInstanceFinished(int serialId, bool success)
  {
    if (this._liveInstances.Contains(serialId))
      this._liveInstances.Remove(serialId);
    ++this._currentFinished;
  }

  public int GetTotal() => this._currentTotal;

  public int GetFinished() => this._currentFinished;
}
