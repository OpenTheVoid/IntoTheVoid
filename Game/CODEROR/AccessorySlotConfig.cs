// Decompiled with JetBrains decompiler
// Type: CODEROR.AccessorySlotConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using TPSData;
using UnityEngine;

#nullable disable
namespace CODEROR;

[Serializable]
public class AccessorySlotConfig
{
  [Header("该部位信息")]
  [SerializeField]
  public int slotIndex;
  [SerializeField]
  public string slotName;
  [SerializeField]
  [Tooltip("配置说明")]
  public string description = "";
  [Header("皮肤配置")]
  [SerializeField]
  [Tooltip("该配置对应的皮肤ID，不同皮肤可以有不同的配置")]
  public int skinId;
  [Header("复合节点配置")]
  [SerializeField]
  [OptionalField]
  [DefaultValue(false)]
  public bool IsCompositeNode;
  [SerializeField]
  [OptionalField]
  [DefaultValue(CommonAccessoryType.Null)]
  public CommonAccessoryType CompositeSubType;
  [Header("需要隐藏的节点名称")]
  [SerializeField]
  public List<string> nodeNamesToHide = new List<string>();
  [Header("需要隐藏的其他部位列表")]
  [SerializeField]
  [Tooltip("需要隐藏的其他部位索引列表")]
  public List<int> slotsToHide = new List<int>();
  [Header("专属资源隐藏配置列表")]
  [SerializeField]
  [Tooltip("当该部位加载特定资源(ResourcesShtID)时应用的特殊隐藏规则")]
  public List<CommonSlotResourceConfig> resourceConfigs = new List<CommonSlotResourceConfig>();

  public List<int> GetValidSlotsToHide(ref List<int> result, int resID = 0)
  {
    if (result == null)
      result = new List<int>();
    foreach (int num in this.slotsToHide)
    {
      if (num != this.slotIndex && num > 0 && num <= AccessoryConfig.MaxSlotCount)
        result.Add(num);
    }
    if (resID != 0 && this.resourceConfigs != null)
    {
      CommonSlotResourceConfig slotResourceConfig = this.resourceConfigs.Find((Predicate<CommonSlotResourceConfig>) (x => x != null && x.ResourcesShtID == resID));
      if (slotResourceConfig != null && slotResourceConfig.slotsToHide != null)
      {
        foreach (int num in slotResourceConfig.slotsToHide)
        {
          if (num != this.slotIndex && num > 0 && num <= AccessoryConfig.MaxSlotCount)
            result.Add(num);
        }
      }
    }
    return result;
  }

  public IEnumerable<int> GetConflictIndex(int resID = 0)
  {
    if (!LinqExtensions.IsNullOrEmpty<int>((IList<int>) this.slotsToHide))
    {
      foreach (int num in this.slotsToHide)
        yield return num;
    }
    if (resID != 0 && this.resourceConfigs != null)
    {
      CommonSlotResourceConfig slotResourceConfig = this.resourceConfigs.Find((Predicate<CommonSlotResourceConfig>) (x => x != null && x.ResourcesShtID == resID));
      if (slotResourceConfig != null && !LinqExtensions.IsNullOrEmpty<int>((IList<int>) slotResourceConfig.slotsToHide))
      {
        foreach (int num in slotResourceConfig.slotsToHide)
          yield return num;
      }
    }
  }

  public IEnumerable<string> GetConflictNodeName(int resID = 0)
  {
    if (!LinqExtensions.IsNullOrEmpty<string>((IList<string>) this.nodeNamesToHide))
    {
      foreach (string str in this.nodeNamesToHide)
      {
        if (!string.IsNullOrEmpty(str))
          yield return str;
      }
    }
    if (resID != 0 && this.resourceConfigs != null)
    {
      CommonSlotResourceConfig slotResourceConfig = this.resourceConfigs.Find((Predicate<CommonSlotResourceConfig>) (x => x != null && x.ResourcesShtID == resID));
      if (slotResourceConfig != null && !LinqExtensions.IsNullOrEmpty<string>((IList<string>) slotResourceConfig.nodeNamesToHide))
      {
        foreach (string str in slotResourceConfig.nodeNamesToHide)
        {
          if (!string.IsNullOrEmpty(str))
            yield return str;
        }
      }
    }
  }

  public void CleanupInvalidSlots(int maxSlotCount)
  {
    if (this.slotsToHide == null)
      return;
    for (int index = this.slotsToHide.Count - 1; index >= 0; --index)
    {
      int num = this.slotsToHide[index];
      if (num == this.slotIndex || num <= 0 || num > maxSlotCount)
        this.slotsToHide.RemoveAt(index);
    }
  }

  public bool IsEmpty()
  {
    if (this.nodeNamesToHide != null && this.nodeNamesToHide.Count != 0 || this.slotsToHide != null && this.slotsToHide.Count != 0)
      return false;
    return this.resourceConfigs == null || this.resourceConfigs.Count == 0;
  }

  public void Clear()
  {
    this.nodeNamesToHide?.Clear();
    this.slotsToHide?.Clear();
    this.resourceConfigs?.Clear();
  }

  public AccessorySlotConfig DeepCopy()
  {
    AccessorySlotConfig accessorySlotConfig = new AccessorySlotConfig()
    {
      slotIndex = this.slotIndex,
      slotName = this.slotName,
      description = this.description,
      skinId = this.skinId,
      IsCompositeNode = this.IsCompositeNode,
      CompositeSubType = this.CompositeSubType,
      nodeNamesToHide = this.nodeNamesToHide != null ? new List<string>((IEnumerable<string>) this.nodeNamesToHide) : new List<string>(),
      slotsToHide = this.slotsToHide != null ? new List<int>((IEnumerable<int>) this.slotsToHide) : new List<int>(),
      resourceConfigs = new List<CommonSlotResourceConfig>()
    };
    if (!LinqExtensions.IsNullOrEmpty<CommonSlotResourceConfig>((IList<CommonSlotResourceConfig>) this.resourceConfigs))
    {
      foreach (CommonSlotResourceConfig resourceConfig in this.resourceConfigs)
      {
        if (resourceConfig != null)
          accessorySlotConfig.resourceConfigs.Add((CommonSlotResourceConfig) resourceConfig.DeepCopy());
      }
    }
    return accessorySlotConfig;
  }

  public AccessorySlotConfig CreateCompositePlaceholder(CommonAccessoryType subType)
  {
    AccessorySlotConfig compositePlaceholder = this.DeepCopy();
    compositePlaceholder.Clear();
    compositePlaceholder.description = "";
    compositePlaceholder.IsCompositeNode = true;
    compositePlaceholder.CompositeSubType = subType;
    compositePlaceholder.slotName = AccessoryConfig.GetDefaultSlotNameForSubType(subType, this.slotName);
    return compositePlaceholder;
  }

  public CommonSlotResourceConfig AddResourceConfig(int resourceId, string resourceName = "")
  {
    if (resourceId <= 0)
    {
      LogManager.LogError($"[AccessorySlotConfig] AddResourceConfig 资源ID无效: {resourceId}");
      return (CommonSlotResourceConfig) null;
    }
    if (this.resourceConfigs == null)
      this.resourceConfigs = new List<CommonSlotResourceConfig>();
    if (this.resourceConfigs.Find((Predicate<CommonSlotResourceConfig>) (x => x.ResourcesShtID == resourceId)) != null)
    {
      LogManager.LogError($"[AccessorySlotConfig] AddResourceConfig ResourcesShtID 已存在: {resourceId}");
      return (CommonSlotResourceConfig) null;
    }
    CommonSlotResourceConfig slotResourceConfig1 = new CommonSlotResourceConfig();
    slotResourceConfig1.ResourcesShtID = resourceId;
    slotResourceConfig1.resourceName = resourceName;
    slotResourceConfig1.nodeNamesToHide = new List<string>();
    slotResourceConfig1.slotsToHide = new List<int>();
    CommonSlotResourceConfig slotResourceConfig2 = slotResourceConfig1;
    this.resourceConfigs.Add(slotResourceConfig2);
    return slotResourceConfig2;
  }

  public void RemoveResourceConfig(int resourceId)
  {
    if (this.resourceConfigs == null)
      return;
    this.resourceConfigs.RemoveAll((Predicate<CommonSlotResourceConfig>) (x => x.ResourcesShtID == resourceId));
  }

  public CommonSlotResourceConfig GetResourceConfig(int resID)
  {
    return this.resourceConfigs == null ? (CommonSlotResourceConfig) null : this.resourceConfigs.Find((Predicate<CommonSlotResourceConfig>) (x => x.ResourcesShtID == resID));
  }

  public List<int> GetAllResourceIds()
  {
    return this.resourceConfigs == null ? new List<int>() : this.resourceConfigs.Select<CommonSlotResourceConfig, int>((Func<CommonSlotResourceConfig, int>) (x => x.ResourcesShtID)).ToList<int>();
  }
}
