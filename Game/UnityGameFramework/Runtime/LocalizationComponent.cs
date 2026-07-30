// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.LocalizationComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Localization;
using GameFramework.Resource;
using System;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

[DisallowMultipleComponent]
[AddComponentMenu("Game Framework/Localization")]
public sealed class LocalizationComponent : GameFrameworkComponent
{
  private const int DefaultPriority = 0;
  private ILocalizationManager m_LocalizationManager;
  private EventComponent m_EventComponent;
  [SerializeField]
  private bool m_EnableLoadDictionaryUpdateEvent;
  [SerializeField]
  private bool m_EnableLoadDictionaryDependencyAssetEvent;
  [SerializeField]
  private string m_LocalizationHelperTypeName = "UnityGameFramework.Runtime.DefaultLocalizationHelper";
  [SerializeField]
  private LocalizationHelperBase m_CustomLocalizationHelper;
  [SerializeField]
  private int m_CachedBytesSize;

  public LanguageEnum LanguageEnum
  {
    get => this.m_LocalizationManager.LanguageEnum;
    set => this.m_LocalizationManager.LanguageEnum = value;
  }

  public LanguageEnum SystemLanguageEnum => this.m_LocalizationManager.SystemLanguageEnum;

  public int DictionaryCount => this.m_LocalizationManager.DictionaryCount;

  public int CachedBytesSize => this.m_LocalizationManager.CachedBytesSize;

  protected override void Awake()
  {
    base.Awake();
    this.m_LocalizationManager = GameFrameworkEntry.GetModule<ILocalizationManager>();
    if (this.m_LocalizationManager == null)
    {
      Log.Fatal("Localization manager is invalid.");
    }
    else
    {
      ((IDataProvider<ILocalizationManager>) this.m_LocalizationManager).ReadDataSuccess += new EventHandler<ReadDataSuccessEventArgs>(this.OnReadDataSuccess);
      ((IDataProvider<ILocalizationManager>) this.m_LocalizationManager).ReadDataFailure += new EventHandler<ReadDataFailureEventArgs>(this.OnReadDataFailure);
      if (this.m_EnableLoadDictionaryUpdateEvent)
        ((IDataProvider<ILocalizationManager>) this.m_LocalizationManager).ReadDataUpdate += new EventHandler<ReadDataUpdateEventArgs>(this.OnReadDataUpdate);
      if (!this.m_EnableLoadDictionaryDependencyAssetEvent)
        return;
      ((IDataProvider<ILocalizationManager>) this.m_LocalizationManager).ReadDataDependencyAsset += new EventHandler<ReadDataDependencyAssetEventArgs>(this.OnReadDataDependencyAsset);
    }
  }

  private void Start()
  {
    BaseComponent component = GameEntry.GetComponent<BaseComponent>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
    {
      Log.Fatal("Base component is invalid.");
    }
    else
    {
      this.m_EventComponent = GameEntry.GetComponent<EventComponent>();
      if ((UnityEngine.Object) this.m_EventComponent == (UnityEngine.Object) null)
      {
        Log.Fatal("Event component is invalid.");
      }
      else
      {
        if (component.EditorResourceMode)
          this.m_LocalizationManager.SetResourceManager(component.EditorResourceHelper);
        else
          this.m_LocalizationManager.SetResourceManager(GameFrameworkEntry.GetModule<IResourceManager>());
        LocalizationHelperBase helper = Helper.CreateHelper<LocalizationHelperBase>(this.m_LocalizationHelperTypeName, this.m_CustomLocalizationHelper);
        if ((UnityEngine.Object) helper == (UnityEngine.Object) null)
        {
          Log.Error("Can not create localization helper.");
        }
        else
        {
          helper.name = "Localization Helper";
          Transform transform = helper.transform;
          transform.SetParent(this.transform);
          transform.localScale = Vector3.one;
          this.m_LocalizationManager.SetDataProviderHelper((IDataProviderHelper<ILocalizationManager>) helper);
          this.m_LocalizationManager.SetLocalizationHelper((ILocalizationHelper) helper);
          this.m_LocalizationManager.LanguageEnum = !component.EditorResourceMode || component.EditorLanguageEnum == null ? this.m_LocalizationManager.SystemLanguageEnum : component.EditorLanguageEnum;
          if (this.m_CachedBytesSize <= 0)
            return;
          this.EnsureCachedBytesSize(this.m_CachedBytesSize);
        }
      }
    }
  }

  public void EnsureCachedBytesSize(int ensureSize)
  {
    this.m_LocalizationManager.EnsureCachedBytesSize(ensureSize);
  }

  public void FreeCachedBytes() => this.m_LocalizationManager.FreeCachedBytes();

  public void ReadData(string dictionaryAssetName)
  {
    ((IDataProvider<ILocalizationManager>) this.m_LocalizationManager).ReadData(dictionaryAssetName);
  }

  public void ReadData(string dictionaryAssetName, int priority)
  {
    ((IDataProvider<ILocalizationManager>) this.m_LocalizationManager).ReadData(dictionaryAssetName, priority);
  }

  public void ReadData(string dictionaryAssetName, object userData)
  {
    ((IDataProvider<ILocalizationManager>) this.m_LocalizationManager).ReadData(dictionaryAssetName, userData);
  }

  public void ReadData(string dictionaryAssetName, int priority, object userData)
  {
    ((IDataProvider<ILocalizationManager>) this.m_LocalizationManager).ReadData(dictionaryAssetName, priority, userData);
  }

  public bool ParseData(string dictionaryString)
  {
    return ((IDataProvider<ILocalizationManager>) this.m_LocalizationManager).ParseData(dictionaryString);
  }

  public bool ParseData(string dictionaryString, object userData)
  {
    return ((IDataProvider<ILocalizationManager>) this.m_LocalizationManager).ParseData(dictionaryString, userData);
  }

  public bool ParseData(byte[] dictionaryBytes)
  {
    return ((IDataProvider<ILocalizationManager>) this.m_LocalizationManager).ParseData(dictionaryBytes);
  }

  public bool ParseData(byte[] dictionaryBytes, object userData)
  {
    return ((IDataProvider<ILocalizationManager>) this.m_LocalizationManager).ParseData(dictionaryBytes, userData);
  }

  public bool ParseData(byte[] dictionaryBytes, int startIndex, int length)
  {
    return ((IDataProvider<ILocalizationManager>) this.m_LocalizationManager).ParseData(dictionaryBytes, startIndex, length);
  }

  public bool ParseData(byte[] dictionaryBytes, int startIndex, int length, object userData)
  {
    return ((IDataProvider<ILocalizationManager>) this.m_LocalizationManager).ParseData(dictionaryBytes, startIndex, length, userData);
  }

  public string GetString(string key) => this.m_LocalizationManager.GetString(key);

  public string GetString<T>(string key, T arg)
  {
    return this.m_LocalizationManager.GetString<T>(key, arg);
  }

  public string GetString<T1, T2>(string key, T1 arg1, T2 arg2)
  {
    return this.m_LocalizationManager.GetString<T1, T2>(key, arg1, arg2);
  }

  public string GetString<T1, T2, T3>(string key, T1 arg1, T2 arg2, T3 arg3)
  {
    return this.m_LocalizationManager.GetString<T1, T2, T3>(key, arg1, arg2, arg3);
  }

  public string GetString<T1, T2, T3, T4>(string key, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
  {
    return this.m_LocalizationManager.GetString<T1, T2, T3, T4>(key, arg1, arg2, arg3, arg4);
  }

  public string GetString<T1, T2, T3, T4, T5>(
    string key,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5)
  {
    return this.m_LocalizationManager.GetString<T1, T2, T3, T4, T5>(key, arg1, arg2, arg3, arg4, arg5);
  }

  public string GetString<T1, T2, T3, T4, T5, T6>(
    string key,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6)
  {
    return this.m_LocalizationManager.GetString<T1, T2, T3, T4, T5, T6>(key, arg1, arg2, arg3, arg4, arg5, arg6);
  }

  public string GetString<T1, T2, T3, T4, T5, T6, T7>(
    string key,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6,
    T7 arg7)
  {
    return this.m_LocalizationManager.GetString<T1, T2, T3, T4, T5, T6, T7>(key, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
  }

  public string GetString<T1, T2, T3, T4, T5, T6, T7, T8>(
    string key,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6,
    T7 arg7,
    T8 arg8)
  {
    return this.m_LocalizationManager.GetString<T1, T2, T3, T4, T5, T6, T7, T8>(key, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
  }

  public string GetString<T1, T2, T3, T4, T5, T6, T7, T8, T9>(
    string key,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6,
    T7 arg7,
    T8 arg8,
    T9 arg9)
  {
    return this.m_LocalizationManager.GetString<T1, T2, T3, T4, T5, T6, T7, T8, T9>(key, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
  }

  public string GetString<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(
    string key,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6,
    T7 arg7,
    T8 arg8,
    T9 arg9,
    T10 arg10)
  {
    return this.m_LocalizationManager.GetString<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(key, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
  }

  public string GetString<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(
    string key,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6,
    T7 arg7,
    T8 arg8,
    T9 arg9,
    T10 arg10,
    T11 arg11)
  {
    return this.m_LocalizationManager.GetString<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(key, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11);
  }

  public string GetString<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(
    string key,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6,
    T7 arg7,
    T8 arg8,
    T9 arg9,
    T10 arg10,
    T11 arg11,
    T12 arg12)
  {
    return this.m_LocalizationManager.GetString<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(key, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12);
  }

  public string GetString<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(
    string key,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6,
    T7 arg7,
    T8 arg8,
    T9 arg9,
    T10 arg10,
    T11 arg11,
    T12 arg12,
    T13 arg13)
  {
    return this.m_LocalizationManager.GetString<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(key, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13);
  }

  public string GetString<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(
    string key,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6,
    T7 arg7,
    T8 arg8,
    T9 arg9,
    T10 arg10,
    T11 arg11,
    T12 arg12,
    T13 arg13,
    T14 arg14)
  {
    return this.m_LocalizationManager.GetString<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(key, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14);
  }

  public string GetString<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(
    string key,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6,
    T7 arg7,
    T8 arg8,
    T9 arg9,
    T10 arg10,
    T11 arg11,
    T12 arg12,
    T13 arg13,
    T14 arg14,
    T15 arg15)
  {
    return this.m_LocalizationManager.GetString<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(key, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15);
  }

  public string GetString<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(
    string key,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6,
    T7 arg7,
    T8 arg8,
    T9 arg9,
    T10 arg10,
    T11 arg11,
    T12 arg12,
    T13 arg13,
    T14 arg14,
    T15 arg15,
    T16 arg16)
  {
    return this.m_LocalizationManager.GetString<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(key, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15, arg16);
  }

  public bool HasRawString(string key) => this.m_LocalizationManager.HasRawString(key);

  public string GetRawString(string key) => this.m_LocalizationManager.GetRawString(key);

  public bool RemoveRawString(string key) => this.m_LocalizationManager.RemoveRawString(key);

  public void RemoveAllRawStrings() => this.m_LocalizationManager.RemoveAllRawStrings();

  private void OnReadDataSuccess(object sender, ReadDataSuccessEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) LoadDictionarySuccessEventArgs.Create(e));
  }

  private void OnReadDataFailure(object sender, ReadDataFailureEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) LoadDictionaryFailureEventArgs.Create(e));
  }

  private void OnReadDataUpdate(object sender, ReadDataUpdateEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) LoadDictionaryUpdateEventArgs.Create(e));
  }

  private void OnReadDataDependencyAsset(object sender, ReadDataDependencyAssetEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) LoadDictionaryDependencyAssetEventArgs.Create(e));
  }
}
