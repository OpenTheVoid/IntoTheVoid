// Decompiled with JetBrains decompiler
// Type: MyTimeline.MeshExtractorPlayableBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
namespace MyTimeline;

[Serializable]
public class MeshExtractorPlayableBehaviour : PlayableBehaviour
{
  public Transform PrefabRoot;
  public List<string> bondNames = new List<string>();
  public Transform bondRoot;
  public bool autoStart;
  public string bondRootPath;

  public override void OnPlayableCreate(Playable playable)
  {
  }

  public Transform GetBondRootTransform()
  {
    return (UnityEngine.Object) this.PrefabRoot == (UnityEngine.Object) null || string.IsNullOrEmpty(this.bondRootPath) ? this.bondRoot : this.PrefabRoot.FindTransform(this.bondRootPath);
  }

  public void UpdateAllObjectPaths()
  {
  }
}
