// Decompiled with JetBrains decompiler
// Type: CODEROR.ExclusiveResourceConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace CODEROR;

[Serializable]
public class ExclusiveResourceConfig
{
  [Header("资源信息")]
  [SerializeField]
  public int frameAccID;
  [SerializeField]
  public string resourceName;
  [SerializeField]
  [Tooltip("配置说明")]
  public string description = "";
  [Header("需要隐藏的节点名称")]
  [SerializeField]
  public List<string> nodeNamesToHide = new List<string>();
  [Header("需要隐藏的其他部位列表")]
  [SerializeField]
  [Tooltip("需要隐藏的其他部位索引列表")]
  public List<int> slotsToHide = new List<int>();

  public List<int> GetValidSlotsToHide(ref List<int> result, int currentSlotIndex)
  {
    if (result == null)
      result = new List<int>();
    foreach (int num in this.slotsToHide)
    {
      if (num != currentSlotIndex && num > 0 && num <= AccessoryConfig.MaxSlotCount)
        result.Add(num);
    }
    return result;
  }

  public IEnumerable<int> GetConflictIndex()
  {
    if (!LinqExtensions.IsNullOrEmpty<int>((IList<int>) this.slotsToHide))
    {
      foreach (int num in this.slotsToHide)
        yield return num;
    }
  }

  public IEnumerable<string> GetConflictNodeName()
  {
    if (!LinqExtensions.IsNullOrEmpty<string>((IList<string>) this.nodeNamesToHide))
    {
      foreach (string str in this.nodeNamesToHide)
      {
        if (!string.IsNullOrEmpty(str))
          yield return str;
      }
    }
  }

  public void CleanupInvalidSlots(int maxSlotCount, int currentSlotIndex)
  {
    if (this.slotsToHide == null)
      return;
    for (int index = this.slotsToHide.Count - 1; index >= 0; --index)
    {
      int num = this.slotsToHide[index];
      if (num == currentSlotIndex || num <= 0 || num > maxSlotCount)
        this.slotsToHide.RemoveAt(index);
    }
  }

  public bool IsEmpty()
  {
    if (this.nodeNamesToHide != null && this.nodeNamesToHide.Count != 0)
      return false;
    return this.slotsToHide == null || this.slotsToHide.Count == 0;
  }

  public void Clear()
  {
    this.nodeNamesToHide?.Clear();
    this.slotsToHide?.Clear();
  }

  public virtual ExclusiveResourceConfig DeepCopy()
  {
    return new ExclusiveResourceConfig()
    {
      frameAccID = this.frameAccID,
      resourceName = this.resourceName,
      description = this.description,
      nodeNamesToHide = this.nodeNamesToHide != null ? new List<string>((IEnumerable<string>) this.nodeNamesToHide) : new List<string>(),
      slotsToHide = this.slotsToHide != null ? new List<int>((IEnumerable<int>) this.slotsToHide) : new List<int>()
    };
  }
}
