// Decompiled with JetBrains decompiler
// Type: CODEROR.ExclusiveSlotConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace CODEROR;

[Serializable]
public class ExclusiveSlotConfig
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
  [Header("资源配置列表")]
  [SerializeField]
  [Tooltip("该部位下的所有资源配置")]
  public List<ExclusiveResourceConfig> resourceConfigs = new List<ExclusiveResourceConfig>();

  public void AddResourceConfig(ExclusiveResourceConfig resourceConfig)
  {
    if (resourceConfig == null)
      LogManager.LogError("[ExclusiveSlotConfig] AddResourceConfig 资源配置对象为空");
    else if (resourceConfig.frameAccID <= 0)
      LogManager.LogError($"[ExclusiveSlotConfig] AddResourceConfig FrameAccessory ID无效: {resourceConfig.frameAccID}");
    else if (this.resourceConfigs.Find((Predicate<ExclusiveResourceConfig>) (x => x.frameAccID == resourceConfig.frameAccID)) != null)
      LogManager.LogError($"[ExclusiveSlotConfig] AddResourceConfig FrameAccessory ID已存在: {resourceConfig.frameAccID}");
    else
      this.resourceConfigs.Add(resourceConfig);
  }

  public ExclusiveResourceConfig AddResourceConfig(int resourceId, string resourceName = "")
  {
    if (resourceId <= 0)
    {
      LogManager.LogError($"[ExclusiveSlotConfig] AddResourceConfig 资源ID无效: {resourceId}");
      return (ExclusiveResourceConfig) null;
    }
    if (this.resourceConfigs.Find((Predicate<ExclusiveResourceConfig>) (x => x.frameAccID == resourceId)) != null)
    {
      LogManager.LogError($"[ExclusiveSlotConfig] AddResourceConfig frameAccID 已存在: {resourceId}");
      return (ExclusiveResourceConfig) null;
    }
    ExclusiveResourceConfig exclusiveResourceConfig = new ExclusiveResourceConfig()
    {
      frameAccID = resourceId,
      resourceName = resourceName,
      nodeNamesToHide = new List<string>(),
      slotsToHide = new List<int>()
    };
    this.resourceConfigs.Add(exclusiveResourceConfig);
    return exclusiveResourceConfig;
  }

  public void RemoveResourceConfig(int resourceId)
  {
    this.resourceConfigs.RemoveAll((Predicate<ExclusiveResourceConfig>) (x => x.frameAccID == resourceId));
  }

  public ExclusiveResourceConfig GetResourceConfig(int frameAccID)
  {
    return this.resourceConfigs.Find((Predicate<ExclusiveResourceConfig>) (x => x.frameAccID == frameAccID));
  }

  public List<int> GetAllResourceIds()
  {
    return this.resourceConfigs.Select<ExclusiveResourceConfig, int>((Func<ExclusiveResourceConfig, int>) (x => x.frameAccID)).ToList<int>();
  }

  public bool IsEmpty() => this.resourceConfigs == null || this.resourceConfigs.Count == 0;

  public void Clear() => this.resourceConfigs?.Clear();
}
