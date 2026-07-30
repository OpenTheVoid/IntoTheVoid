// Decompiled with JetBrains decompiler
// Type: Coverage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;

#nullable disable
[Serializable]
public class Coverage : 
  IDynamicParams<Coverage>,
  IDynamicReference,
  IDynamicCopy<Coverage>,
  IReference,
  IDynamicEditorInit
{
  public CoverageGroup[] Group;

  public int CreatorId { get; set; }

  public void SafeSetReferenceID(int uid)
  {
    CoverageGroup[] group = this.Group;
    if (group == null)
      return;
    group.SafeSetReferenceID(uid);
  }

  public Coverage Copy()
  {
    Coverage coverage = ReferencePool.Acquire<Coverage>();
    CoverageGroup[] group = this.Group;
    coverage.Group = group != null ? group.Copy() : (CoverageGroup[]) null;
    return coverage;
  }

  public void Clear()
  {
    CoverageGroup[] group = this.Group;
    if (group == null)
      return;
    CoverageFuncEX.Clear(group);
  }

  public void EditorInit()
  {
  }
}
