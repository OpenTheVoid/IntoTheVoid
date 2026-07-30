// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DefaultSetting
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class DefaultSetting
{
  private readonly SortedDictionary<string, string> m_Settings = new SortedDictionary<string, string>((IComparer<string>) StringComparer.Ordinal);

  public int Count => this.m_Settings.Count;

  public string[] GetAllSettingNames()
  {
    int num = 0;
    string[] allSettingNames = new string[this.m_Settings.Count];
    foreach (KeyValuePair<string, string> setting in this.m_Settings)
      allSettingNames[num++] = setting.Key;
    return allSettingNames;
  }

  public void GetAllSettingNames(List<string> results)
  {
    if (results == null)
      throw new GameFrameworkException("Results is invalid.");
    results.Clear();
    foreach (KeyValuePair<string, string> setting in this.m_Settings)
      results.Add(setting.Key);
  }

  public bool HasSetting(string settingName) => this.m_Settings.ContainsKey(settingName);

  public bool RemoveSetting(string settingName) => this.m_Settings.Remove(settingName);

  public void RemoveAllSettings() => this.m_Settings.Clear();

  public bool GetBool(string settingName)
  {
    string s = (string) null;
    return this.m_Settings.TryGetValue(settingName, out s) && int.Parse(s) != 0;
  }

  public bool GetBool(string settingName, bool defaultValue)
  {
    string s = (string) null;
    return !this.m_Settings.TryGetValue(settingName, out s) ? defaultValue : int.Parse(s) != 0;
  }

  public void SetBool(string settingName, bool value)
  {
    this.m_Settings[settingName] = value ? "1" : "0";
  }

  public int GetInt(string settingName)
  {
    string s = (string) null;
    return !this.m_Settings.TryGetValue(settingName, out s) ? 0 : int.Parse(s);
  }

  public int GetInt(string settingName, int defaultValue)
  {
    string s = (string) null;
    return !this.m_Settings.TryGetValue(settingName, out s) ? defaultValue : int.Parse(s);
  }

  public void SetInt(string settingName, int value)
  {
    this.m_Settings[settingName] = value.ToString();
  }

  public float GetFloat(string settingName)
  {
    string s = (string) null;
    return !this.m_Settings.TryGetValue(settingName, out s) ? 0.0f : float.Parse(s);
  }

  public float GetFloat(string settingName, float defaultValue)
  {
    string s = (string) null;
    return !this.m_Settings.TryGetValue(settingName, out s) ? defaultValue : float.Parse(s);
  }

  public void SetFloat(string settingName, float value)
  {
    this.m_Settings[settingName] = value.ToString();
  }

  public string GetString(string settingName)
  {
    string str = (string) null;
    return !this.m_Settings.TryGetValue(settingName, out str) ? (string) null : str;
  }

  public string GetString(string settingName, string defaultValue)
  {
    string str = (string) null;
    return !this.m_Settings.TryGetValue(settingName, out str) ? defaultValue : str;
  }

  public void SetString(string settingName, string value) => this.m_Settings[settingName] = value;

  public void Serialize(Stream stream)
  {
    using (BinaryWriter binaryWriter = new BinaryWriter(stream, Encoding.UTF8))
    {
      binaryWriter.Write7BitEncodedInt32(this.m_Settings.Count);
      foreach (KeyValuePair<string, string> setting in this.m_Settings)
      {
        binaryWriter.Write(setting.Key);
        binaryWriter.Write(setting.Value);
      }
    }
  }

  public void Deserialize(Stream stream)
  {
    this.m_Settings.Clear();
    using (BinaryReader binaryReader = new BinaryReader(stream, Encoding.UTF8))
    {
      int num = binaryReader.Read7BitEncodedInt32();
      for (int index = 0; index < num; ++index)
        this.m_Settings.Add(binaryReader.ReadString(), binaryReader.ReadString());
    }
  }
}
