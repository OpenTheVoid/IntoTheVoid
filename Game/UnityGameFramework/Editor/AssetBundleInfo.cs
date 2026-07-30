// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Editor.AssetBundleInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace UnityGameFramework.Editor;

[Serializable]
public class AssetBundleInfo
{
  public string BundleName { get; set; }

  public DateTime LoadTime { get; set; }

  public int RefCount { get; set; }

  public long Size { get; set; }
}
