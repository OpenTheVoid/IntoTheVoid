// Decompiled with JetBrains decompiler
// Type: LoadState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class LoadState
{
  private static LoadState completeState;
  public bool isDone;
  public float progress;

  public void UpdateProgress(ResourceRequest resourceRequest)
  {
    this.isDone = resourceRequest.isDone;
    this.progress = resourceRequest.progress;
  }

  public void UpdateProgress(AssetBundleCreateRequest assetBundleCreateRequest)
  {
    this.isDone = assetBundleCreateRequest.isDone;
    this.progress = assetBundleCreateRequest.progress;
  }
}
