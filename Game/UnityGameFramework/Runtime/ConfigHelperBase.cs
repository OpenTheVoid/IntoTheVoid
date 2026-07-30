// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.ConfigHelperBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Config;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public abstract class ConfigHelperBase : 
  MonoBehaviour,
  IDataProviderHelper<IConfigManager>,
  IConfigHelper
{
  public abstract bool ReadData(
    IConfigManager configManager,
    string configAssetName,
    object configAsset,
    object userData);

  public abstract bool ReadData(
    IConfigManager configManager,
    string configAssetName,
    byte[] configBytes,
    int startIndex,
    int length,
    object userData);

  public abstract bool ParseData(
    IConfigManager configManager,
    string configString,
    object userData);

  public abstract bool ParseData(
    IConfigManager configManager,
    byte[] configBytes,
    int startIndex,
    int length,
    object userData);

  public abstract void ReleaseDataAsset(IConfigManager configManager, object configAsset);
}
