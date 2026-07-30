// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.ScrOptimizer_LODSettings
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

public class ScrOptimizer_LODSettings : ScriptableObject
{
  public List<ScrLOD_Base> LevelOfDetailSets;

  public ScrOptimizer_LODSettings() => this.LevelOfDetailSets = new List<ScrLOD_Base>();

  public ScrOptimizer_LODSettings CreateCopy()
  {
    ScrOptimizer_LODSettings instance = ScriptableObject.CreateInstance<ScrOptimizer_LODSettings>();
    for (int index = 0; index < this.LevelOfDetailSets.Count; ++index)
      instance.LevelOfDetailSets.Add(this.LevelOfDetailSets[index].CreateNewScrCopy());
    return instance;
  }
}
