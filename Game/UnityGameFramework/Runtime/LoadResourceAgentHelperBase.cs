// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.LoadResourceAgentHelperBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.FileSystem;
using GameFramework.Resource;
using System;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public abstract class LoadResourceAgentHelperBase : MonoBehaviour, ILoadResourceAgentHelper
{
  public abstract event EventHandler<LoadResourceAgentHelperUpdateEventArgs> LoadResourceAgentHelperUpdate;

  public abstract event EventHandler<LoadResourceAgentHelperReadFileCompleteEventArgs> LoadResourceAgentHelperReadFileComplete;

  public abstract event EventHandler<LoadResourceAgentHelperReadBytesCompleteEventArgs> LoadResourceAgentHelperReadBytesComplete;

  public abstract event EventHandler<LoadResourceAgentHelperParseBytesCompleteEventArgs> LoadResourceAgentHelperParseBytesComplete;

  public abstract event EventHandler<LoadResourceAgentHelperLoadCompleteEventArgs> LoadResourceAgentHelperLoadComplete;

  public abstract event EventHandler<LoadResourceAgentHelperErrorEventArgs> LoadResourceAgentHelperError;

  public abstract void ReadFile(string fullPath);

  public abstract void ReadFile(IFileSystem fileSystem, string name);

  public abstract void ReadBytes(string fullPath);

  public abstract void ReadBytes(IFileSystem fileSystem, string name);

  public abstract void ParseBytes(byte[] bytes);

  public abstract void LoadAsset(object resource, string assetName, System.Type assetType, bool isScene);

  public abstract void Reset();
}
