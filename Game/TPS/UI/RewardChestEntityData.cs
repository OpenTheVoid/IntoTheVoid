// Decompiled with JetBrains decompiler
// Type: TPS.UI.RewardChestEntityData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSFramework;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
namespace TPS.UI;

public struct RewardChestEntityData
{
  public CommonEntityData Entity;
  public SkinnedMeshRenderer SkinnedMeshRenderer;
  public PlayableDirector Open;
  public PlayableDirector Switch;

  public void Clear()
  {
    this.Entity = (CommonEntityData) null;
    this.SkinnedMeshRenderer = (SkinnedMeshRenderer) null;
    this.Open = (PlayableDirector) null;
    this.Switch = (PlayableDirector) null;
  }
}
