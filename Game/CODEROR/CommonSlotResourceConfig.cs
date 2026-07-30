// Decompiled with JetBrains decompiler
// Type: CODEROR.CommonSlotResourceConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace CODEROR;

[Serializable]
public class CommonSlotResourceConfig : ExclusiveResourceConfig
{
  [Header("通用部位资源标识")]
  [SerializeField]
  public int ResourcesShtID;

  public override ExclusiveResourceConfig DeepCopy()
  {
    CommonSlotResourceConfig slotResourceConfig = new CommonSlotResourceConfig();
    slotResourceConfig.frameAccID = this.frameAccID;
    slotResourceConfig.resourceName = this.resourceName;
    slotResourceConfig.description = this.description;
    slotResourceConfig.nodeNamesToHide = this.nodeNamesToHide != null ? new List<string>((IEnumerable<string>) this.nodeNamesToHide) : new List<string>();
    slotResourceConfig.slotsToHide = this.slotsToHide != null ? new List<int>((IEnumerable<int>) this.slotsToHide) : new List<int>();
    slotResourceConfig.ResourcesShtID = this.ResourcesShtID;
    return (ExclusiveResourceConfig) slotResourceConfig;
  }
}
