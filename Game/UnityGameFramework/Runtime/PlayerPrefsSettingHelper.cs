// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.PlayerPrefsSettingHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public class PlayerPrefsSettingHelper : SettingHelperBase
{
  public override int Count => -1;

  public override bool Load() => true;

  public override bool Save()
  {
    PlayerPrefs.Save();
    return true;
  }

  public override string[] GetAllSettingNames() => (string[]) null;

  public override void GetAllSettingNames(List<string> results)
  {
    if (results == null)
      throw new GameFrameworkException("Results is invalid.");
    results.Clear();
  }

  public override bool HasSetting(string settingName) => PlayerPrefs.HasKey(settingName);

  public override bool RemoveSetting(string settingName)
  {
    if (!PlayerPrefs.HasKey(settingName))
      return false;
    PlayerPrefs.DeleteKey(settingName);
    return true;
  }

  public override void RemoveAllSettings() => PlayerPrefs.DeleteAll();

  public override bool GetBool(string settingName) => PlayerPrefs.GetInt(settingName) != 0;

  public override bool GetBool(string settingName, bool defaultValue)
  {
    return PlayerPrefs.GetInt(settingName, defaultValue ? 1 : 0) != 0;
  }

  public override void SetBool(string settingName, bool value)
  {
    PlayerPrefs.SetInt(settingName, value ? 1 : 0);
  }

  public override int GetInt(string settingName) => PlayerPrefs.GetInt(settingName);

  public override int GetInt(string settingName, int defaultValue)
  {
    return PlayerPrefs.GetInt(settingName, defaultValue);
  }

  public override void SetInt(string settingName, int value)
  {
    PlayerPrefs.SetInt(settingName, value);
  }

  public override float GetFloat(string settingName) => PlayerPrefs.GetFloat(settingName);

  public override float GetFloat(string settingName, float defaultValue)
  {
    return PlayerPrefs.GetFloat(settingName, defaultValue);
  }

  public override void SetFloat(string settingName, float value)
  {
    PlayerPrefs.SetFloat(settingName, value);
  }

  public override string GetString(string settingName) => PlayerPrefs.GetString(settingName);

  public override string GetString(string settingName, string defaultValue)
  {
    return PlayerPrefs.GetString(settingName, defaultValue);
  }

  public override void SetString(string settingName, string value)
  {
    PlayerPrefs.SetString(settingName, value);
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
    PlayerPrefs.SetString(settingName, GameFramework.Utility.Json.ToJson((object) obj));
  }

  public override void SetObject(string settingName, object obj)
  {
    PlayerPrefs.SetString(settingName, GameFramework.Utility.Json.ToJson(obj));
  }
}
