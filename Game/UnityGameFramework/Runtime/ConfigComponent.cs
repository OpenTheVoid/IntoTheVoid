// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.ConfigComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Config;
using GameFramework.Event;
using GameFramework.Resource;
using System;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

[DisallowMultipleComponent]
[AddComponentMenu("Game Framework/Config")]
public sealed class ConfigComponent : GameFrameworkComponent
{
  private const int DefaultPriority = 0;
  private IConfigManager m_ConfigManager;
  private EventComponent m_EventComponent;
  [SerializeField]
  private bool m_EnableLoadConfigUpdateEvent;
  [SerializeField]
  private bool m_EnableLoadConfigDependencyAssetEvent;
  [SerializeField]
  private string m_ConfigHelperTypeName = "UnityGameFramework.Runtime.DefaultConfigHelper";
  [SerializeField]
  private ConfigHelperBase m_CustomConfigHelper;
  [SerializeField]
  private int m_CachedBytesSize;

  public int Count => this.m_ConfigManager.Count;

  public int CachedBytesSize => this.m_ConfigManager.CachedBytesSize;

  protected override void Awake()
  {
    base.Awake();
    this.m_ConfigManager = GameFrameworkEntry.GetModule<IConfigManager>();
    if (this.m_ConfigManager == null)
    {
      Log.Fatal("Config manager is invalid.");
    }
    else
    {
      ((IDataProvider<IConfigManager>) this.m_ConfigManager).ReadDataSuccess += new EventHandler<ReadDataSuccessEventArgs>(this.OnReadDataSuccess);
      ((IDataProvider<IConfigManager>) this.m_ConfigManager).ReadDataFailure += new EventHandler<ReadDataFailureEventArgs>(this.OnReadDataFailure);
      if (this.m_EnableLoadConfigUpdateEvent)
        ((IDataProvider<IConfigManager>) this.m_ConfigManager).ReadDataUpdate += new EventHandler<ReadDataUpdateEventArgs>(this.OnReadDataUpdate);
      if (!this.m_EnableLoadConfigDependencyAssetEvent)
        return;
      ((IDataProvider<IConfigManager>) this.m_ConfigManager).ReadDataDependencyAsset += new EventHandler<ReadDataDependencyAssetEventArgs>(this.OnReadDataDependencyAsset);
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
          this.m_ConfigManager.SetResourceManager(component.EditorResourceHelper);
        else
          this.m_ConfigManager.SetResourceManager(GameFrameworkEntry.GetModule<IResourceManager>());
        ConfigHelperBase helper = Helper.CreateHelper<ConfigHelperBase>(this.m_ConfigHelperTypeName, this.m_CustomConfigHelper);
        if ((UnityEngine.Object) helper == (UnityEngine.Object) null)
        {
          Log.Error("Can not create config helper.");
        }
        else
        {
          helper.name = "Config Helper";
          Transform transform = helper.transform;
          transform.SetParent(this.transform);
          transform.localScale = Vector3.one;
          this.m_ConfigManager.SetDataProviderHelper((IDataProviderHelper<IConfigManager>) helper);
          this.m_ConfigManager.SetConfigHelper((IConfigHelper) helper);
          if (this.m_CachedBytesSize <= 0)
            return;
          this.EnsureCachedBytesSize(this.m_CachedBytesSize);
        }
      }
    }
  }

  public void EnsureCachedBytesSize(int ensureSize)
  {
    this.m_ConfigManager.EnsureCachedBytesSize(ensureSize);
  }

  public void FreeCachedBytes() => this.m_ConfigManager.FreeCachedBytes();

  public void ReadData(string configAssetName)
  {
    ((IDataProvider<IConfigManager>) this.m_ConfigManager).ReadData(configAssetName);
  }

  public void ReadData(string configAssetName, int priority)
  {
    ((IDataProvider<IConfigManager>) this.m_ConfigManager).ReadData(configAssetName, priority);
  }

  public void ReadData(string configAssetName, object userData)
  {
    ((IDataProvider<IConfigManager>) this.m_ConfigManager).ReadData(configAssetName, userData);
  }

  public void ReadData(string configAssetName, int priority, object userData)
  {
    ((IDataProvider<IConfigManager>) this.m_ConfigManager).ReadData(configAssetName, priority, userData);
  }

  public bool ParseData(string configString)
  {
    return ((IDataProvider<IConfigManager>) this.m_ConfigManager).ParseData(configString);
  }

  public bool ParseData(string configString, object userData)
  {
    return ((IDataProvider<IConfigManager>) this.m_ConfigManager).ParseData(configString, userData);
  }

  public bool ParseData(byte[] configBytes)
  {
    return ((IDataProvider<IConfigManager>) this.m_ConfigManager).ParseData(configBytes);
  }

  public bool ParseData(byte[] configBytes, object userData)
  {
    return ((IDataProvider<IConfigManager>) this.m_ConfigManager).ParseData(configBytes, userData);
  }

  public bool ParseData(byte[] configBytes, int startIndex, int length)
  {
    return ((IDataProvider<IConfigManager>) this.m_ConfigManager).ParseData(configBytes, startIndex, length);
  }

  public bool ParseData(byte[] configBytes, int startIndex, int length, object userData)
  {
    return ((IDataProvider<IConfigManager>) this.m_ConfigManager).ParseData(configBytes, startIndex, length, userData);
  }

  public bool HasConfig(string configName) => this.m_ConfigManager.HasConfig(configName);

  public bool GetBool(string configName) => this.m_ConfigManager.GetBool(configName);

  public bool GetBool(string configName, bool defaultValue)
  {
    return this.m_ConfigManager.GetBool(configName, defaultValue);
  }

  public int GetInt(string configName) => this.m_ConfigManager.GetInt(configName);

  public int GetInt(string configName, int defaultValue)
  {
    return this.m_ConfigManager.GetInt(configName, defaultValue);
  }

  public float GetFloat(string configName) => this.m_ConfigManager.GetFloat(configName);

  public float GetFloat(string configName, float defaultValue)
  {
    return this.m_ConfigManager.GetFloat(configName, defaultValue);
  }

  public string GetString(string configName) => this.m_ConfigManager.GetString(configName);

  public string GetString(string configName, string defaultValue)
  {
    return this.m_ConfigManager.GetString(configName, defaultValue);
  }

  public bool AddConfig(
    string configName,
    bool boolValue,
    int intValue,
    float floatValue,
    string stringValue)
  {
    return this.m_ConfigManager.AddConfig(configName, boolValue, intValue, floatValue, stringValue);
  }

  public bool RemoveConfig(string configName) => this.m_ConfigManager.RemoveConfig(configName);

  public void RemoveAllConfigs() => this.m_ConfigManager.RemoveAllConfigs();

  private void OnReadDataSuccess(object sender, ReadDataSuccessEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) LoadConfigSuccessEventArgs.Create(e));
  }

  private void OnReadDataFailure(object sender, ReadDataFailureEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) LoadConfigFailureEventArgs.Create(e));
  }

  private void OnReadDataUpdate(object sender, ReadDataUpdateEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) LoadConfigUpdateEventArgs.Create(e));
  }

  private void OnReadDataDependencyAsset(object sender, ReadDataDependencyAssetEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) LoadConfigDependencyAssetEventArgs.Create(e));
  }
}
