// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DefaultSettingHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public class DefaultSettingHelper : SettingHelperBase
{
  private const string SettingFileName = "GameFrameworkSetting.dat";
  private string m_FilePath;
  private DefaultSetting m_Settings;
  private DefaultSettingSerializer m_Serializer;

  public override int Count => this.m_Settings == null ? 0 : this.m_Settings.Count;

  public string FilePath => this.m_FilePath;

  public DefaultSetting Setting => this.m_Settings;

  public DefaultSettingSerializer Serializer => this.m_Serializer;

  public override bool Load()
  {
    try
    {
      if (!File.Exists(this.m_FilePath))
      {
        Debug.Log((object) $"ZZR LOG : {this.m_FilePath} not exist");
        return true;
      }
      using (FileStream fileStream = new FileStream(this.m_FilePath, FileMode.Open, FileAccess.Read))
      {
        this.m_Serializer.Deserialize((Stream) fileStream);
        return true;
      }
    }
    catch (Exception ex)
    {
      return false;
    }
  }

  public override bool Save()
  {
    try
    {
      using (FileStream fileStream = new FileStream(this.m_FilePath, FileMode.Create, FileAccess.Write))
        return this.m_Serializer.Serialize((Stream) fileStream, this.m_Settings);
    }
    catch (Exception ex)
    {
      return false;
    }
  }

  public override string[] GetAllSettingNames() => this.m_Settings.GetAllSettingNames();

  public override void GetAllSettingNames(List<string> results)
  {
    this.m_Settings.GetAllSettingNames(results);
  }

  public override bool HasSetting(string settingName) => this.m_Settings.HasSetting(settingName);

  public override bool RemoveSetting(string settingName)
  {
    return this.m_Settings.RemoveSetting(settingName);
  }

  public override void RemoveAllSettings() => this.m_Settings.RemoveAllSettings();

  public override bool GetBool(string settingName) => this.m_Settings.GetBool(settingName);

  public override bool GetBool(string settingName, bool defaultValue)
  {
    return this.m_Settings.GetBool(settingName, defaultValue);
  }

  public override void SetBool(string settingName, bool value)
  {
    this.m_Settings.SetBool(settingName, value);
  }

  public override int GetInt(string settingName) => this.m_Settings.GetInt(settingName);

  public override int GetInt(string settingName, int defaultValue)
  {
    return this.m_Settings.GetInt(settingName, defaultValue);
  }

  public override void SetInt(string settingName, int value)
  {
    this.m_Settings.SetInt(settingName, value);
  }

  public override float GetFloat(string settingName) => this.m_Settings.GetFloat(settingName);

  public override float GetFloat(string settingName, float defaultValue)
  {
    return this.m_Settings.GetFloat(settingName, defaultValue);
  }

  public override void SetFloat(string settingName, float value)
  {
    this.m_Settings.SetFloat(settingName, value);
  }

  public override string GetString(string settingName) => this.m_Settings.GetString(settingName);

  public override string GetString(string settingName, string defaultValue)
  {
    return this.m_Settings.GetString(settingName, defaultValue);
  }

  public override void SetString(string settingName, string value)
  {
    this.m_Settings.SetString(settingName, value);
  }

  public override T GetObject<T>(string settingName)
  {
    return GameFramework.Utility.Json.ToObject<T>(this.GetString(settingName));
  }

  public override object GetObject(System.Type objectType, string settingName)
  {
    return GameFramework.Utility.Json.ToObject(objectType, this.GetString(settingName));
  }

  public override T GetObject<T>(string settingName, T defaultObj)
  {
    string str = this.GetString(settingName, (string) null);
    return str == null ? defaultObj : GameFramework.Utility.Json.ToObject<T>(str);
  }

  public override object GetObject(System.Type objectType, string settingName, object defaultObj)
  {
    string str = this.GetString(settingName, (string) null);
    return str == null ? defaultObj : GameFramework.Utility.Json.ToObject(objectType, str);
  }

  public override void SetObject<T>(string settingName, T obj)
  {
    this.SetString(settingName, GameFramework.Utility.Json.ToJson((object) obj));
  }

  public override void SetObject(string settingName, object obj)
  {
    this.SetString(settingName, GameFramework.Utility.Json.ToJson(obj));
  }

  private void Awake()
  {
    this.m_FilePath = Utility.Path.GetRegularPath(Path.Combine(Application.persistentDataPath, "GameFrameworkSetting.dat"));
    this.m_Settings = new DefaultSetting();
    this.m_Serializer = new DefaultSettingSerializer();
    this.m_Serializer.RegisterSerializeCallback((byte) 0, new GameFrameworkSerializer<DefaultSetting>.SerializeCallback(this.SerializeDefaultSettingCallback));
    this.m_Serializer.RegisterDeserializeCallback((byte) 0, new GameFrameworkSerializer<DefaultSetting>.DeserializeCallback(this.DeserializeDefaultSettingCallback));
  }

  private bool SerializeDefaultSettingCallback(Stream stream, DefaultSetting defaultSetting)
  {
    this.m_Settings.Serialize(stream);
    return true;
  }

  private DefaultSetting DeserializeDefaultSettingCallback(Stream stream)
  {
    this.m_Settings.Deserialize(stream);
    return this.m_Settings;
  }
}
