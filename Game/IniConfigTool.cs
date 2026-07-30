// Decompiled with JetBrains decompiler
// Type: IniConfigTool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

#nullable disable
public class IniConfigTool
{
  public Dictionary<string, string> configData;

  public IniConfigTool(string filePath)
  {
    this.configData = new Dictionary<string, string>();
    if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
      return;
    StreamReader streamReader = new StreamReader(filePath, Encoding.Default);
    int index = 0;
    string line;
    while ((line = streamReader.ReadLine()) != null)
      this.Parse(ref index, line);
    streamReader.Close();
  }

  public void ReInit(string content)
  {
    if (string.IsNullOrEmpty(content))
      return;
    string[] strArray = content.Split(new string[1]
    {
      "\r\n"
    }, StringSplitOptions.RemoveEmptyEntries);
    int index = 0;
    foreach (string line in strArray)
      this.Parse(ref index, line);
  }

  private void Parse(ref int index, string line)
  {
    try
    {
      if (line.StartsWith("#") || string.IsNullOrEmpty(line))
        this.configData.Add("#" + index++.ToString(), line);
      else if (line.Contains("="))
      {
        int length = line.IndexOf('=');
        string key = line.Substring(0, length);
        string str = line.Substring(length + 1);
        if (this.configData.ContainsKey(key))
          Debug.LogError((object) ("已包含key:" + key));
        else
          this.configData.Add(key, str);
      }
      else
        this.configData.Add("#" + index++.ToString(), line);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex);
    }
  }

  private string Get(string key)
  {
    if (this.configData.Count <= 0)
      return (string) null;
    return this.configData.ContainsKey(key) ? this.configData[key] : (string) null;
  }

  public bool GetBool(string key, bool defaultValue) => this.GetValue<bool>(key, defaultValue);

  public int GetInt(string key, int defaultValue) => this.GetValue<int>(key, defaultValue);

  public string GetString(string key, string defaultValue)
  {
    return this.GetValue<string>(key, defaultValue);
  }

  public T GetValue<T>(string key, T defaultValue)
  {
    string str = this.Get(key);
    if (string.IsNullOrEmpty(str))
      return defaultValue;
    try
    {
      return (T) Convert.ChangeType((object) str, typeof (T));
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex);
    }
    return defaultValue;
  }

  public void Set(string key, string value)
  {
    if (this.configData.ContainsKey(key))
      this.configData[key] = value;
    else
      this.configData.Add(key, value);
  }
}
