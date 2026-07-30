// Decompiled with JetBrains decompiler
// Type: CODEROR.AccessoryConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPSData;
using UnityEngine;

#nullable disable
namespace CODEROR;

public class AccessoryConfig : SerializedScriptableObject
{
  [Header("通用部位配置")]
  [OdinSerialize]
  [NonSerialized]
  public Dictionary<int, List<AccessorySlotConfig>> skinSlotConfigs = new Dictionary<int, List<AccessorySlotConfig>>();
  [Header("专属部位配置")]
  [OdinSerialize]
  [NonSerialized]
  public Dictionary<int, List<ExclusiveSlotConfig>> exclusiveSlotConfigs = new Dictionary<int, List<ExclusiveSlotConfig>>();
  public static readonly IReadOnlyDictionary<int, CommonAccessoryType[]> CompositeSlotTypeMap = (IReadOnlyDictionary<int, CommonAccessoryType[]>) new Dictionary<int, CommonAccessoryType[]>()
  {
    {
      9,
      new CommonAccessoryType[2]
      {
        CommonAccessoryType.Cloak,
        CommonAccessoryType.Tail
      }
    }
  };
  private static readonly CommonAccessoryType[] LegacyCompositeFallbackPriority = new CommonAccessoryType[2]
  {
    CommonAccessoryType.Cloak,
    CommonAccessoryType.Tail
  };

  public static int MaxSlotCount => 10;

  public void InitializeSlots()
  {
    if (this.skinSlotConfigs == null)
      this.skinSlotConfigs = new Dictionary<int, List<AccessorySlotConfig>>();
    if (this.exclusiveSlotConfigs != null)
      return;
    this.exclusiveSlotConfigs = new Dictionary<int, List<ExclusiveSlotConfig>>();
  }

  public AccessorySlotConfig AddSlotConfig(int skinId, int slotIndex, string slotName)
  {
    return this.AddSlotConfig(skinId, slotIndex, slotName, false, CommonAccessoryType.Null);
  }

  public AccessorySlotConfig AddSlotConfig(
    int skinId,
    int slotIndex,
    string slotName,
    bool isCompositeNode,
    CommonAccessoryType compositeSubType)
  {
    if (skinId <= 0 || slotIndex < 1)
    {
      LogManager.LogError($"[AccessoryConfig] AddSlotConfig 参数有问题 skinId={skinId} slotName={slotName}");
      return (AccessorySlotConfig) null;
    }
    if (this.skinSlotConfigs == null)
      this.skinSlotConfigs = new Dictionary<int, List<AccessorySlotConfig>>();
    if (!this.skinSlotConfigs.ContainsKey(skinId))
      this.skinSlotConfigs[skinId] = new List<AccessorySlotConfig>();
    List<AccessorySlotConfig> skinSlotConfig = this.skinSlotConfigs[skinId];
    if (!AccessoryConfig.CanAddSlotConfig(skinSlotConfig, slotIndex, isCompositeNode, compositeSubType))
    {
      LogManager.LogError($"[AccessoryConfig] AddSlotConfig 该部位配置已存在不能再添加! skinId={skinId} slotIndex={slotIndex} isCompositeNode={isCompositeNode} subType={compositeSubType}");
      return (AccessorySlotConfig) null;
    }
    AccessorySlotConfig accessorySlotConfig = new AccessorySlotConfig()
    {
      slotIndex = slotIndex,
      slotName = slotName,
      skinId = skinId,
      IsCompositeNode = isCompositeNode,
      CompositeSubType = isCompositeNode ? compositeSubType : CommonAccessoryType.Null,
      nodeNamesToHide = new List<string>(),
      slotsToHide = new List<int>(),
      resourceConfigs = new List<CommonSlotResourceConfig>()
    };
    skinSlotConfig.Add(accessorySlotConfig);
    return accessorySlotConfig;
  }

  private static bool CanAddSlotConfig(
    List<AccessorySlotConfig> skinConfigs,
    int slotIndex,
    bool isCompositeNode,
    CommonAccessoryType compositeSubType)
  {
    if (skinConfigs == null)
      return true;
    foreach (AccessorySlotConfig skinConfig in skinConfigs)
    {
      if (skinConfig != null && skinConfig.slotIndex == slotIndex && (!isCompositeNode || !skinConfig.IsCompositeNode || compositeSubType == CommonAccessoryType.Null || skinConfig.CompositeSubType == compositeSubType))
        return false;
    }
    return true;
  }

  public void RemoveSlotConfigByArrayIndex(int skinId, int index)
  {
    if (this.skinSlotConfigs == null || !this.skinSlotConfigs.ContainsKey(skinId))
      return;
    List<AccessorySlotConfig> skinSlotConfig = this.skinSlotConfigs[skinId];
    if (index < 0 || index >= skinSlotConfig.Count)
      return;
    skinSlotConfig.RemoveAt(index);
    if (skinSlotConfig.Count == 0)
      this.skinSlotConfigs.Remove(skinId);
    this.CleanupAllInvalidSlots();
  }

  public int GetSlotCount(int skinId)
  {
    return this.skinSlotConfigs != null && this.skinSlotConfigs.ContainsKey(skinId) ? this.skinSlotConfigs[skinId].Count : 0;
  }

  public void CleanupAllInvalidSlots()
  {
    if (this.skinSlotConfigs == null)
      return;
    foreach (List<AccessorySlotConfig> accessorySlotConfigList in this.skinSlotConfigs.Values)
    {
      foreach (AccessorySlotConfig accessorySlotConfig in accessorySlotConfigList)
        accessorySlotConfig?.CleanupInvalidSlots(AccessoryConfig.MaxSlotCount);
    }
  }

  public List<AccessorySlotConfig> GetSlotConfigsBySkinId(int skinId)
  {
    return this.skinSlotConfigs != null && this.skinSlotConfigs.ContainsKey(skinId) ? new List<AccessorySlotConfig>((IEnumerable<AccessorySlotConfig>) this.skinSlotConfigs[skinId]) : new List<AccessorySlotConfig>();
  }

  public List<AccessorySlotConfig> GetSlotConfigsBySkinAndSlot(int skinId, int slotIndex)
  {
    List<AccessorySlotConfig> source;
    return this.skinSlotConfigs == null || !this.skinSlotConfigs.TryGetValue(skinId, out source) ? new List<AccessorySlotConfig>() : source.Where<AccessorySlotConfig>((Func<AccessorySlotConfig, bool>) (x => x != null && x.slotIndex == slotIndex)).ToList<AccessorySlotConfig>();
  }

  public AccessorySlotConfig GetSlotConfigBySkinAndSlot(int skinId, int slotIndex)
  {
    return this.GetConfig(skinId, slotIndex);
  }

  public AccessorySlotConfig GetConfig(int skinId, int partIndex, CommonAccessoryType? subType = null)
  {
    List<AccessorySlotConfig> accessorySlotConfigList;
    if (this.skinSlotConfigs == null || !this.skinSlotConfigs.TryGetValue(skinId, out accessorySlotConfigList) || LinqExtensions.IsNullOrEmpty<AccessorySlotConfig>((IList<AccessorySlotConfig>) accessorySlotConfigList))
      return (AccessorySlotConfig) null;
    return !subType.HasValue ? accessorySlotConfigList.Find((Predicate<AccessorySlotConfig>) (x => x != null && x.slotIndex == partIndex && !x.IsCompositeNode)) : accessorySlotConfigList.Find((Predicate<AccessorySlotConfig>) (x => x != null && x.slotIndex == partIndex && x.IsCompositeNode && x.CompositeSubType == subType.Value));
  }

  public bool HasDuplicateCompositeSubType(
    int skinId,
    int slotIndex,
    CommonAccessoryType subType,
    AccessorySlotConfig ignoreConfig = null)
  {
    List<AccessorySlotConfig> accessorySlotConfigList;
    if (subType == CommonAccessoryType.Null || subType == CommonAccessoryType.MaxCount || this.skinSlotConfigs == null || !this.skinSlotConfigs.TryGetValue(skinId, out accessorySlotConfigList) || LinqExtensions.IsNullOrEmpty<AccessorySlotConfig>((IList<AccessorySlotConfig>) accessorySlotConfigList))
      return false;
    foreach (AccessorySlotConfig accessorySlotConfig in accessorySlotConfigList)
    {
      if (accessorySlotConfig != null && accessorySlotConfig != ignoreConfig && accessorySlotConfig.slotIndex == slotIndex && accessorySlotConfig.IsCompositeNode && accessorySlotConfig.CompositeSubType == subType)
        return true;
    }
    return false;
  }

  public int UpgradeLegacyCompositeSlots()
  {
    if (this.skinSlotConfigs == null || this.skinSlotConfigs.Count == 0)
      return 0;
    int num = 0;
    foreach (KeyValuePair<int, List<AccessorySlotConfig>> skinSlotConfig in this.skinSlotConfigs)
    {
      List<AccessorySlotConfig> source = skinSlotConfig.Value;
      if (!LinqExtensions.IsNullOrEmpty<AccessorySlotConfig>((IList<AccessorySlotConfig>) source))
      {
        foreach (KeyValuePair<int, CommonAccessoryType[]> compositeSlotType in (IEnumerable<KeyValuePair<int, CommonAccessoryType[]>>) AccessoryConfig.CompositeSlotTypeMap)
        {
          KeyValuePair<int, CommonAccessoryType[]> compositeSlot = compositeSlotType;
          int slotIndex = compositeSlot.Key;
          List<AccessorySlotConfig> list = source.Where<AccessorySlotConfig>((Func<AccessorySlotConfig, bool>) (x => x != null && x.slotIndex == slotIndex)).ToList<AccessorySlotConfig>();
          if (list.Count != 0)
          {
            if (!list.Any<AccessorySlotConfig>((Func<AccessorySlotConfig, bool>) (x => x.IsCompositeNode)))
            {
              AccessorySlotConfig accessorySlotConfig = list[0];
              accessorySlotConfig.IsCompositeNode = true;
              accessorySlotConfig.CompositeSubType = compositeSlot.Value[0];
              accessorySlotConfig.slotName = AccessoryConfig.GetDefaultSlotNameForSubType(accessorySlotConfig.CompositeSubType, accessorySlotConfig.slotName);
              ++num;
            }
            AccessorySlotConfig accessorySlotConfig1 = source.FirstOrDefault<AccessorySlotConfig>((Func<AccessorySlotConfig, bool>) (x => x != null && x.slotIndex == slotIndex && x.IsCompositeNode && x.CompositeSubType == compositeSlot.Value[0])) ?? list[0];
            foreach (CommonAccessoryType commonAccessoryType in compositeSlot.Value)
            {
              CommonAccessoryType subType = commonAccessoryType;
              if (!source.Any<AccessorySlotConfig>((Func<AccessorySlotConfig, bool>) (x => x != null && x.slotIndex == slotIndex && x.IsCompositeNode && x.CompositeSubType == subType)))
              {
                AccessorySlotConfig compositePlaceholder = accessorySlotConfig1.CreateCompositePlaceholder(subType);
                source.Add(compositePlaceholder);
                ++num;
              }
            }
          }
        }
      }
    }
    return num;
  }

  public List<AccessorySlotConfig> BackupAndFlattenCompositeSlot(
    int skinId,
    int slotIndex,
    AccessorySlotConfig keepConfig)
  {
    List<AccessorySlotConfig> accessorySlotConfigList = new List<AccessorySlotConfig>();
    List<AccessorySlotConfig> source;
    if (keepConfig == null || this.skinSlotConfigs == null || !this.skinSlotConfigs.TryGetValue(skinId, out source))
      return accessorySlotConfigList;
    foreach (AccessorySlotConfig accessorySlotConfig in source.Where<AccessorySlotConfig>((Func<AccessorySlotConfig, bool>) (x => x != null && x.slotIndex == slotIndex)).ToList<AccessorySlotConfig>())
      accessorySlotConfigList.Add(accessorySlotConfig.DeepCopy());
    source.RemoveAll((Predicate<AccessorySlotConfig>) (x => x != null && x.slotIndex == slotIndex && x != keepConfig));
    keepConfig.IsCompositeNode = false;
    keepConfig.CompositeSubType = CommonAccessoryType.Null;
    this.CleanupAllInvalidSlots();
    return accessorySlotConfigList;
  }

  private AccessorySlotConfig GetLegacyCompositeFallbackConfig(int skinId, int slotIndex)
  {
    foreach (CommonAccessoryType commonAccessoryType in AccessoryConfig.LegacyCompositeFallbackPriority)
    {
      AccessorySlotConfig config = this.GetConfig(skinId, slotIndex, new CommonAccessoryType?(commonAccessoryType));
      if (config != null)
        return config;
    }
    List<AccessorySlotConfig> source;
    return this.skinSlotConfigs == null || !this.skinSlotConfigs.TryGetValue(skinId, out source) ? (AccessorySlotConfig) null : source.FirstOrDefault<AccessorySlotConfig>((Func<AccessorySlotConfig, bool>) (x => x != null && x.slotIndex == slotIndex));
  }

  public static string GetDefaultSlotNameForSubType(
    CommonAccessoryType subType,
    string fallbackName = "")
  {
    switch (subType)
    {
      case CommonAccessoryType.Cloak:
        return "披风";
      case CommonAccessoryType.Tail:
        return "尾巴";
      case CommonAccessoryType.Helmet:
        return "头盔";
      case CommonAccessoryType.Circlet:
        return "头环";
      case CommonAccessoryType.Afterimage:
        return "拖尾";
      case CommonAccessoryType.Suspension:
        return "悬浮物";
      case CommonAccessoryType.Phantom:
        return "徽章";
      case CommonAccessoryType.Wing:
        return "翅膀";
      default:
        return !string.IsNullOrEmpty(fallbackName) ? fallbackName : "新部位";
    }
  }

  public List<int> GetAllSkinIds()
  {
    return this.skinSlotConfigs != null ? new List<int>((IEnumerable<int>) this.skinSlotConfigs.Keys) : new List<int>();
  }

  public bool ValidateConfig()
  {
    if (this.skinSlotConfigs == null)
      return false;
    foreach (int key in this.skinSlotConfigs.Keys)
    {
      if (key <= 0)
        return false;
    }
    foreach (List<AccessorySlotConfig> source in this.skinSlotConfigs.Values)
    {
      if (source == null)
        return false;
      for (int index = 0; index < source.Count; ++index)
      {
        if (source[index] == null)
          return false;
      }
      foreach (IGrouping<int, AccessorySlotConfig> grouping in source.GroupBy<AccessorySlotConfig, int>((Func<AccessorySlotConfig, int>) (x => x.slotIndex)))
      {
        int num = 0;
        HashSet<CommonAccessoryType> commonAccessoryTypeSet = new HashSet<CommonAccessoryType>();
        foreach (AccessorySlotConfig accessorySlotConfig in (IEnumerable<AccessorySlotConfig>) grouping)
        {
          if (!accessorySlotConfig.IsCompositeNode)
          {
            ++num;
            if (num > 1)
              return false;
          }
          else if (accessorySlotConfig.CompositeSubType == CommonAccessoryType.Null || accessorySlotConfig.CompositeSubType == CommonAccessoryType.MaxCount || !commonAccessoryTypeSet.Add(accessorySlotConfig.CompositeSubType))
            return false;
        }
      }
    }
    if (this.exclusiveSlotConfigs != null)
    {
      foreach (int key in this.exclusiveSlotConfigs.Keys)
      {
        if (key <= 0)
          return false;
      }
      foreach (List<ExclusiveSlotConfig> exclusiveSlotConfigList in this.exclusiveSlotConfigs.Values)
      {
        if (exclusiveSlotConfigList == null)
          return false;
        for (int index1 = 0; index1 < exclusiveSlotConfigList.Count; ++index1)
        {
          ExclusiveSlotConfig exclusiveSlotConfig = exclusiveSlotConfigList[index1];
          if (exclusiveSlotConfig == null || exclusiveSlotConfig.resourceConfigs == null)
            return false;
          for (int index2 = 0; index2 < exclusiveSlotConfig.resourceConfigs.Count; ++index2)
          {
            if (exclusiveSlotConfig.resourceConfigs[index2] == null)
              return false;
          }
        }
      }
    }
    return true;
  }

  public ExclusiveSlotConfig AddExclusiveSlotConfig(int skinId, int slotIndex, string slotName)
  {
    if (skinId <= 0 || slotIndex < 1)
    {
      LogManager.LogError($"[AccessoryConfig] AddExclusiveSlotConfig 参数有问题 skinId={skinId} slotName={slotName}");
      return (ExclusiveSlotConfig) null;
    }
    if (this.exclusiveSlotConfigs == null)
      this.exclusiveSlotConfigs = new Dictionary<int, List<ExclusiveSlotConfig>>();
    if (!this.exclusiveSlotConfigs.ContainsKey(skinId))
      this.exclusiveSlotConfigs[skinId] = new List<ExclusiveSlotConfig>();
    List<ExclusiveSlotConfig> exclusiveSlotConfig1 = this.exclusiveSlotConfigs[skinId];
    if (exclusiveSlotConfig1.Find((Predicate<ExclusiveSlotConfig>) (x => x.slotIndex == slotIndex)) != null)
    {
      LogManager.LogError($"[AccessoryConfig] AddExclusiveSlotConfig 该部位索引已存在不能再添加! skinId={skinId} slotIndex={slotIndex}");
      return (ExclusiveSlotConfig) null;
    }
    ExclusiveSlotConfig exclusiveSlotConfig2 = new ExclusiveSlotConfig()
    {
      slotIndex = slotIndex,
      slotName = slotName,
      skinId = skinId,
      resourceConfigs = new List<ExclusiveResourceConfig>()
    };
    exclusiveSlotConfig1.Add(exclusiveSlotConfig2);
    return exclusiveSlotConfig2;
  }

  public void RemoveExclusiveSlotConfigByArrayIndex(int skinId, int index)
  {
    if (this.exclusiveSlotConfigs == null || !this.exclusiveSlotConfigs.ContainsKey(skinId))
      return;
    List<ExclusiveSlotConfig> exclusiveSlotConfig = this.exclusiveSlotConfigs[skinId];
    if (index < 0 || index >= exclusiveSlotConfig.Count)
      return;
    exclusiveSlotConfig.RemoveAt(index);
    if (exclusiveSlotConfig.Count != 0)
      return;
    this.exclusiveSlotConfigs.Remove(skinId);
  }

  public int GetExclusiveSlotCount(int skinId)
  {
    return this.exclusiveSlotConfigs != null && this.exclusiveSlotConfigs.ContainsKey(skinId) ? this.exclusiveSlotConfigs[skinId].Count : 0;
  }

  public List<ExclusiveSlotConfig> GetExclusiveSlotConfigsBySkinId(int skinId)
  {
    return this.exclusiveSlotConfigs != null && this.exclusiveSlotConfigs.ContainsKey(skinId) ? new List<ExclusiveSlotConfig>((IEnumerable<ExclusiveSlotConfig>) this.exclusiveSlotConfigs[skinId]) : new List<ExclusiveSlotConfig>();
  }

  public ExclusiveSlotConfig GetExclusiveSlotConfigBySkinAndSlot(int skinId, int slotIndex)
  {
    List<ExclusiveSlotConfig> exclusiveSlotConfigList;
    if (this.exclusiveSlotConfigs == null || !this.exclusiveSlotConfigs.TryGetValue(skinId, out exclusiveSlotConfigList))
      return (ExclusiveSlotConfig) null;
    if (LinqExtensions.IsNullOrEmpty<ExclusiveSlotConfig>((IList<ExclusiveSlotConfig>) exclusiveSlotConfigList))
      return (ExclusiveSlotConfig) null;
    foreach (ExclusiveSlotConfig configBySkinAndSlot in exclusiveSlotConfigList)
    {
      if (configBySkinAndSlot.slotIndex == slotIndex)
        return configBySkinAndSlot;
    }
    return (ExclusiveSlotConfig) null;
  }

  public List<int> GetAllExclusiveSkinIds()
  {
    return this.exclusiveSlotConfigs != null ? new List<int>((IEnumerable<int>) this.exclusiveSlotConfigs.Keys) : new List<int>();
  }
}
