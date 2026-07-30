// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.SettingComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Setting;
using System.Collections.Generic;
using UnityEngine;
using XLua;

#nullable disable
namespace UnityGameFramework.Runtime;

[DisallowMultipleComponent]
[AddComponentMenu("Game Framework/Setting")]
[ReflectionUse]
public sealed class SettingComponent : GameFrameworkComponent
{
  private ISettingManager m_SettingManager;
  [SerializeField]
  private string m_SettingHelperTypeName = "UnityGameFramework.Runtime.DefaultSettingHelper";
  [SerializeField]
  private SettingHelperBase m_CustomSettingHelper;

  public int Count => this.m_SettingManager.Count;

  protected override void Awake()
  {
    base.Awake();
    this.m_SettingManager = GameFrameworkEntry.GetModule<ISettingManager>();
    if (this.m_SettingManager == null)
    {
      Log.Fatal("Setting manager is invalid.");
    }
    else
    {
      SettingHelperBase helper = Helper.CreateHelper<SettingHelperBase>(this.m_SettingHelperTypeName, this.m_CustomSettingHelper);
      if ((UnityEngine.Object) helper == (UnityEngine.Object) null)
      {
        Log.Error("Can not create setting helper.");
      }
      else
      {
        helper.name = "Setting Helper";
        Transform transform = helper.transform;
        transform.SetParent(this.transform);
        transform.localScale = Vector3.one;
        this.m_SettingManager.SetSettingHelper((ISettingHelper) helper);
      }
    }
  }

  private void Start()
  {
    if (this.m_SettingManager.Load())
      return;
    Log.Error("Load settings failure.");
  }

  public void Save() => this.m_SettingManager.Save();

  public string[] GetAllSettingNames() => this.m_SettingManager.GetAllSettingNames();

  public void GetAllSettingNames(List<string> results)
  {
    this.m_SettingManager.GetAllSettingNames(results);
  }

  public bool HasSetting(string settingName) => this.m_SettingManager.HasSetting(settingName);

  public void TryRemoveSetting(string settingName)
  {
    if (!this.HasSetting(settingName))
      return;
    this.m_SettingManager.RemoveSetting(settingName);
  }

  public void RemoveSetting(string settingName) => this.m_SettingManager.RemoveSetting(settingName);

  public void RemoveAllSettings() => this.m_SettingManager.RemoveAllSettings();

  public bool GetBool(string settingName) => this.m_SettingManager.GetBool(settingName);

  public bool GetBool(string settingName, bool defaultValue)
  {
    return this.m_SettingManager.GetBool(settingName, defaultValue);
  }

  public void SetBool(string settingName, bool value)
  {
    this.m_SettingManager.SetBool(settingName, value);
  }

  public int GetInt(string settingName) => this.m_SettingManager.GetInt(settingName);

  public int GetInt(string settingName, int defaultValue)
  {
    return this.m_SettingManager.GetInt(settingName, defaultValue);
  }

  public void SetInt(string settingName, int value)
  {
    this.m_SettingManager.SetInt(settingName, value);
  }

  public float GetFloat(string settingName) => this.m_SettingManager.GetFloat(settingName);

  public float GetFloat(string settingName, float defaultValue)
  {
    return this.m_SettingManager.GetFloat(settingName, defaultValue);
  }

  public void SetFloat(string settingName, float value)
  {
    this.m_SettingManager.SetFloat(settingName, value);
  }

  public string GetString(string settingName) => this.m_SettingManager.GetString(settingName);

  public string GetString(string settingName, string defaultValue)
  {
    return this.m_SettingManager.GetString(settingName, defaultValue);
  }

  public void SetString(string settingName, string value)
  {
    this.m_SettingManager.SetString(settingName, value);
  }

  public T GetObject<T>(string settingName) => this.m_SettingManager.GetObject<T>(settingName);

  public object GetObject(System.Type objectType, string settingName)
  {
    return this.m_SettingManager.GetObject(objectType, settingName);
  }

  public T GetObject<T>(string settingName, T defaultObj)
  {
    return this.m_SettingManager.GetObject<T>(settingName, defaultObj);
  }

  public object GetObject(System.Type objectType, string settingName, object defaultObj)
  {
    return this.m_SettingManager.GetObject(objectType, settingName, defaultObj);
  }

  public void SetObject<T>(string settingName, T obj)
  {
    this.m_SettingManager.SetObject<T>(settingName, obj);
  }

  public void SetObject(string settingName, object obj)
  {
    this.m_SettingManager.SetObject(settingName, obj);
  }
}
