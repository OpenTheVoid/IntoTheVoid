// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.LocalizationHelperBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Localization;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public abstract class LocalizationHelperBase : 
  MonoBehaviour,
  IDataProviderHelper<ILocalizationManager>,
  ILocalizationHelper
{
  public abstract LanguageEnum SystemLanguageEnum { get; }

  public abstract bool ReadData(
    ILocalizationManager localizationManager,
    string dictionaryAssetName,
    object dictionaryAsset,
    object userData);

  public abstract bool ReadData(
    ILocalizationManager localizationManager,
    string dictionaryAssetName,
    byte[] dictionaryBytes,
    int startIndex,
    int length,
    object userData);

  public abstract bool ParseData(
    ILocalizationManager localizationManager,
    string dictionaryString,
    object userData);

  public abstract bool ParseData(
    ILocalizationManager localizationManager,
    byte[] dictionaryBytes,
    int startIndex,
    int length,
    object userData);

  public abstract void ReleaseDataAsset(
    ILocalizationManager localizationManager,
    object dictionaryAsset);
}
