// Decompiled with JetBrains decompiler
// Type: SkinColorAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using Sirenix.Serialization;
using System;
using System.Collections.Generic;

#nullable disable
public class SkinColorAsset : SerializedScriptableObject
{
  [OdinSerialize]
  [NonSerialized]
  public Dictionary<int, SkinColorAsset.SkinColorData> SkinDataDict;

  public void SetData(int skinID, string propertyName, string color)
  {
    if (string.IsNullOrEmpty(propertyName) || string.IsNullOrEmpty(color))
    {
      LogManager.LogError($"Skin 数据有问题{propertyName}_{color}");
    }
    else
    {
      if (this.SkinDataDict == null)
        this.SkinDataDict = new Dictionary<int, SkinColorAsset.SkinColorData>();
      SkinColorAsset.SkinColorData skinColorData;
      if (!this.SkinDataDict.TryGetValue(skinID, out skinColorData))
      {
        skinColorData = new SkinColorAsset.SkinColorData();
        this.SkinDataDict[skinID] = skinColorData;
      }
      skinColorData.skinID = skinID;
      skinColorData.SetData(propertyName, color);
    }
  }

  public string GetColor(int skinID, string proName)
  {
    SkinColorAsset.SkinColorData skinColorData;
    if (this.SkinDataDict.TryGetValue(skinID, out skinColorData))
      return skinColorData?.GetColor(proName);
    LogManager.LogError($"@xwh 缺少皮肤配置 SkinID={skinID}");
    return "";
  }

  public void SetCloakData(int skinID, string propertyName, string color)
  {
    if (string.IsNullOrEmpty(propertyName) || string.IsNullOrEmpty(color))
    {
      LogManager.LogError($"Skin 数据有问题{propertyName}_{color}");
    }
    else
    {
      if (this.SkinDataDict == null)
        this.SkinDataDict = new Dictionary<int, SkinColorAsset.SkinColorData>();
      SkinColorAsset.SkinColorData skinColorData;
      if (!this.SkinDataDict.TryGetValue(skinID, out skinColorData))
      {
        skinColorData = new SkinColorAsset.SkinColorData();
        this.SkinDataDict[skinID] = skinColorData;
      }
      skinColorData.skinID = skinID;
      skinColorData.SetCloakData(propertyName, color);
    }
  }

  public string GetCloakColor(int skinID, string proName)
  {
    SkinColorAsset.SkinColorData skinColorData;
    if (this.SkinDataDict.TryGetValue(skinID, out skinColorData))
      return skinColorData?.GetCloakColor(proName);
    LogManager.LogError($"缺少皮肤配置 SkinID={skinID}");
    return "";
  }

  public void SetHelmetData(int skinID, string propertyName, string color)
  {
    if (string.IsNullOrEmpty(propertyName) || string.IsNullOrEmpty(color))
    {
      LogManager.LogError($"Skin 数据有问题{propertyName}_{color}");
    }
    else
    {
      if (this.SkinDataDict == null)
        this.SkinDataDict = new Dictionary<int, SkinColorAsset.SkinColorData>();
      SkinColorAsset.SkinColorData skinColorData;
      if (!this.SkinDataDict.TryGetValue(skinID, out skinColorData))
      {
        skinColorData = new SkinColorAsset.SkinColorData();
        this.SkinDataDict[skinID] = skinColorData;
      }
      skinColorData.skinID = skinID;
      skinColorData.SetHelmetData(propertyName, color);
    }
  }

  public string GetHelmetColor(int skinID, string proName)
  {
    SkinColorAsset.SkinColorData skinColorData;
    if (this.SkinDataDict.TryGetValue(skinID, out skinColorData))
      return skinColorData?.GetHelmetColor(proName);
    LogManager.LogError($"缺少皮肤配置 SkinID={skinID}");
    return "";
  }

  public void SetTailData(int skinID, string propertyName, string color)
  {
    if (string.IsNullOrEmpty(propertyName) || string.IsNullOrEmpty(color))
    {
      LogManager.LogError($"Skin 数据有问题{propertyName}_{color}");
    }
    else
    {
      if (this.SkinDataDict == null)
        this.SkinDataDict = new Dictionary<int, SkinColorAsset.SkinColorData>();
      SkinColorAsset.SkinColorData skinColorData;
      if (!this.SkinDataDict.TryGetValue(skinID, out skinColorData))
      {
        skinColorData = new SkinColorAsset.SkinColorData();
        this.SkinDataDict[skinID] = skinColorData;
      }
      skinColorData.skinID = skinID;
      skinColorData.SetTailData(propertyName, color);
    }
  }

  public string GetTailColor(int skinID, string proName)
  {
    SkinColorAsset.SkinColorData skinColorData;
    if (this.SkinDataDict.TryGetValue(skinID, out skinColorData))
      return skinColorData?.GetTailColor(proName);
    LogManager.LogError($"缺少皮肤配置 SkinID={skinID}");
    return "";
  }

  [Serializable]
  public class SkinColorData
  {
    [OdinSerialize]
    public int skinID;
    [OdinSerialize]
    [NonSerialized]
    public Dictionary<string, string> colorDict;
    public Dictionary<string, string> cloakColorDict;
    public Dictionary<string, string> helmetColorDict;
    public Dictionary<string, string> tailColorDict;

    public void SetData(string propertyName, string color)
    {
      if (string.IsNullOrEmpty(propertyName) || string.IsNullOrEmpty(color))
      {
        LogManager.LogError($"Skin 数据有问题{propertyName}_{color}");
      }
      else
      {
        if (this.colorDict == null)
          this.colorDict = new Dictionary<string, string>();
        this.colorDict[propertyName] = color;
      }
    }

    public void SetCloakData(string propertyName, string color)
    {
      if (string.IsNullOrEmpty(propertyName) || string.IsNullOrEmpty(color))
      {
        LogManager.LogError($"Skin 数据有问题{propertyName}_{color}");
      }
      else
      {
        if (this.cloakColorDict == null)
          this.cloakColorDict = new Dictionary<string, string>();
        this.cloakColorDict[propertyName] = color;
      }
    }

    public void SetHelmetData(string propertyName, string color)
    {
      if (string.IsNullOrEmpty(propertyName) || string.IsNullOrEmpty(color))
      {
        LogManager.LogError($"Skin 数据有问题{propertyName}_{color}");
      }
      else
      {
        if (this.helmetColorDict == null)
          this.helmetColorDict = new Dictionary<string, string>();
        this.helmetColorDict[propertyName] = color;
      }
    }

    public void SetTailData(string propertyName, string color)
    {
      if (string.IsNullOrEmpty(propertyName) || string.IsNullOrEmpty(color))
      {
        LogManager.LogError($"Skin 数据有问题{propertyName}_{color}");
      }
      else
      {
        if (this.tailColorDict == null)
          this.tailColorDict = new Dictionary<string, string>();
        this.tailColorDict[propertyName] = color;
      }
    }

    public string GetColor(string proName)
    {
      if (this.colorDict == null)
        return "";
      string color;
      this.colorDict.TryGetValue(proName, out color);
      return color;
    }

    public string GetCloakColor(string proName)
    {
      if (this.cloakColorDict == null)
        return "";
      string cloakColor;
      this.cloakColorDict.TryGetValue(proName, out cloakColor);
      return cloakColor;
    }

    public string GetHelmetColor(string proName)
    {
      if (this.helmetColorDict == null)
        return "";
      string helmetColor;
      this.helmetColorDict.TryGetValue(proName, out helmetColor);
      return helmetColor;
    }

    public string GetTailColor(string proName)
    {
      if (this.tailColorDict == null)
        return "";
      string tailColor;
      this.tailColorDict.TryGetValue(proName, out tailColor);
      return tailColor;
    }
  }
}
