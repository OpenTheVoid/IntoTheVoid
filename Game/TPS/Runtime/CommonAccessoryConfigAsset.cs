// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CommonAccessoryConfigAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[CreateAssetMenu(fileName = "CommonAccessoryConfigAsset", menuName = "TPS/CommonAccessoryConfigAsset")]
public class CommonAccessoryConfigAsset : ScriptableObject
{
  public CommonAccessoryConfigAsset.AccessoryTypeData tailData = new CommonAccessoryConfigAsset.AccessoryTypeData();
  public CommonAccessoryConfigAsset.AccessoryTypeData helmetData = new CommonAccessoryConfigAsset.AccessoryTypeData();
  public CommonAccessoryConfigAsset.AccessoryTypeData cloakData = new CommonAccessoryConfigAsset.AccessoryTypeData();
  public CommonAccessoryConfigAsset.AccessoryTypeData circletData = new CommonAccessoryConfigAsset.AccessoryTypeData();
  public CommonAccessoryConfigAsset.AccessoryTypeData AfterimageData = new CommonAccessoryConfigAsset.AccessoryTypeData();
  public CommonAccessoryConfigAsset.AccessoryTypeData SuspensionData = new CommonAccessoryConfigAsset.AccessoryTypeData();
  public CommonAccessoryConfigAsset.AccessoryTypeData wingData = new CommonAccessoryConfigAsset.AccessoryTypeData();
  public CommonAccessoryConfigAsset.AccessoryTypeData phantomData = new CommonAccessoryConfigAsset.AccessoryTypeData();
  public CommonAccessoryConfigAsset.WearData SuspensionDefaultWearData = new CommonAccessoryConfigAsset.WearData()
  {
    accessoryID = -1,
    characterID = -1,
    scale = Vector3.one,
    posOffset = Vector3.zero,
    rotOffset = Vector3.zero
  };

  public static int ParseAccessoryIDFromName(string assetName)
  {
    if (string.IsNullOrEmpty(assetName))
      return -1;
    int num = assetName.LastIndexOf('_');
    int result;
    return num >= 0 && num < assetName.Length - 1 && int.TryParse(assetName.Substring(num + 1), out result) ? result : -1;
  }

  public void SetColorDataFast(
    AccessoryType type,
    int accResID,
    string propertyName,
    string colorHex)
  {
    this.GetAccessoryTypeData(type).SetColorDataFast(accResID, propertyName, colorHex);
  }

  public void SetWearDataFast(
    AccessoryType type,
    int accResID,
    int characterID,
    Vector3 scale,
    Vector3 position,
    Vector3 rotation,
    bool followRotation,
    bool lockConfigRotation,
    Quaternion lockRotation,
    string desc = "",
    List<CommonAccessoryConfigAsset.NodeWearData> nodeConfigs = null)
  {
    this.GetAccessoryTypeData(type).SetWearDataFast(accResID, characterID, scale, position, rotation, followRotation, lockConfigRotation, lockRotation, desc, nodeConfigs);
  }

  public CommonAccessoryConfigAsset.ColorData GetColorDataFast(
    AccessoryType type,
    int accResID,
    string propertyName)
  {
    return this.GetAccessoryTypeData(type).GetColorDataFast(accResID, propertyName);
  }

  public CommonAccessoryConfigAsset.WearData GetWearDataFast(
    AccessoryType type,
    int accResID,
    int characterID)
  {
    CommonAccessoryConfigAsset.WearData wearDataFast = this.GetAccessoryTypeData(type).GetWearDataFast(accResID, characterID);
    if (wearDataFast != null || type != AccessoryType.Suspension)
      return wearDataFast;
    return new CommonAccessoryConfigAsset.WearData()
    {
      accessoryID = accResID,
      characterID = characterID,
      scale = this.SuspensionDefaultWearData.scale,
      posOffset = this.SuspensionDefaultWearData.posOffset,
      rotOffset = this.SuspensionDefaultWearData.rotOffset,
      followRotation = this.SuspensionDefaultWearData.followRotation,
      lockConfigRotation = this.SuspensionDefaultWearData.lockConfigRotation,
      lockRotation = this.SuspensionDefaultWearData.lockRotation
    };
  }

  public List<CommonAccessoryConfigAsset.ColorData> GetAllColorDataForAccessory(
    AccessoryType type,
    int accResID)
  {
    return this.GetAccessoryTypeData(type).GetAllColorDataForAccessory(accResID);
  }

  public List<CommonAccessoryConfigAsset.WearData> GetAllWearDataForAccessory(
    AccessoryType type,
    int accResID)
  {
    return this.GetAccessoryTypeData(type).GetAllWearDataForAccessory(accResID);
  }

  public void ClearColorDataFast(AccessoryType type, int accResID)
  {
    this.GetAccessoryTypeData(type).ClearColorDataFast(accResID);
  }

  public void ClearWearDataFast(AccessoryType type, int accResID)
  {
    this.GetAccessoryTypeData(type).ClearWearDataFast(accResID);
  }

  public void InitializeAllLookups()
  {
    this.tailData.InitializeLookup();
    this.helmetData.InitializeLookup();
    this.cloakData.InitializeLookup();
    this.circletData.InitializeLookup();
    this.AfterimageData.InitializeLookup();
    this.SuspensionData.InitializeLookup();
    this.wingData.InitializeLookup();
    this.phantomData.InitializeLookup();
  }

  private CommonAccessoryConfigAsset.AccessoryTypeData GetAccessoryTypeData(AccessoryType type)
  {
    switch (type)
    {
      case AccessoryType.Tail:
        return this.tailData;
      case AccessoryType.Helmet:
        return this.helmetData;
      case AccessoryType.Cloak:
        return this.cloakData;
      case AccessoryType.Circlet:
        return this.circletData;
      case AccessoryType.Afterimage:
        return this.AfterimageData;
      case AccessoryType.Suspension:
        return this.SuspensionData;
      case AccessoryType.Phantom:
        return this.phantomData;
      case AccessoryType.Wing:
        return this.wingData;
      default:
        throw new ArgumentException($"Unknown accessory type: {type}");
    }
  }

  [Serializable]
  public class ColorData
  {
    public int resID;
    public string propertyName;
    public string colorHex;
  }

  [Serializable]
  public class NodeWearData
  {
    public string nodeName;
    public Vector3 posOffset = Vector3.zero;
    public Vector3 rotOffset = Vector3.zero;
  }

  [Serializable]
  public class WearData
  {
    public int accessoryID;
    public int characterID;
    public Vector3 scale = Vector3.one;
    public Vector3 posOffset = Vector3.zero;
    public Vector3 rotOffset = Vector3.zero;
    public bool followRotation = true;
    public bool lockConfigRotation;
    public Quaternion lockRotation;
    public string des;
    public List<CommonAccessoryConfigAsset.NodeWearData> nodeConfigs = new List<CommonAccessoryConfigAsset.NodeWearData>();

    public Vector3 GetPosOffset(string nodeName)
    {
      if (LinqExtensions.IsNullOrEmpty<CommonAccessoryConfigAsset.NodeWearData>((IList<CommonAccessoryConfigAsset.NodeWearData>) this.nodeConfigs))
        return this.posOffset;
      CommonAccessoryConfigAsset.NodeWearData nodeWearData = this.nodeConfigs.Find((Predicate<CommonAccessoryConfigAsset.NodeWearData>) (x => x.nodeName == nodeName));
      return nodeWearData == null ? this.posOffset : nodeWearData.posOffset;
    }

    public Vector3 GetRotOffset(string nodeName)
    {
      if (LinqExtensions.IsNullOrEmpty<CommonAccessoryConfigAsset.NodeWearData>((IList<CommonAccessoryConfigAsset.NodeWearData>) this.nodeConfigs))
        return this.rotOffset;
      CommonAccessoryConfigAsset.NodeWearData nodeWearData = this.nodeConfigs.Find((Predicate<CommonAccessoryConfigAsset.NodeWearData>) (x => x.nodeName == nodeName));
      return nodeWearData == null ? this.rotOffset : nodeWearData.rotOffset;
    }
  }

  [Serializable]
  public class AccessoryTypeData
  {
    public List<CommonAccessoryConfigAsset.ColorData> colorConfigs = new List<CommonAccessoryConfigAsset.ColorData>();
    public List<CommonAccessoryConfigAsset.WearData> wearConfigs = new List<CommonAccessoryConfigAsset.WearData>();
    [NonSerialized]
    private Dictionary<int, Dictionary<string, CommonAccessoryConfigAsset.ColorData>> colorLookup;
    [NonSerialized]
    private Dictionary<int, Dictionary<int, CommonAccessoryConfigAsset.WearData>> wearLookup;

    public void InitializeLookup()
    {
      this.colorLookup = new Dictionary<int, Dictionary<string, CommonAccessoryConfigAsset.ColorData>>();
      foreach (CommonAccessoryConfigAsset.ColorData colorConfig in this.colorConfigs)
      {
        if (!this.colorLookup.ContainsKey(colorConfig.resID))
          this.colorLookup[colorConfig.resID] = new Dictionary<string, CommonAccessoryConfigAsset.ColorData>();
        this.colorLookup[colorConfig.resID][colorConfig.propertyName] = colorConfig;
      }
      this.wearLookup = new Dictionary<int, Dictionary<int, CommonAccessoryConfigAsset.WearData>>();
      foreach (CommonAccessoryConfigAsset.WearData wearConfig in this.wearConfigs)
      {
        if (!this.wearLookup.ContainsKey(wearConfig.accessoryID))
          this.wearLookup[wearConfig.accessoryID] = new Dictionary<int, CommonAccessoryConfigAsset.WearData>();
        this.wearLookup[wearConfig.accessoryID][wearConfig.characterID] = wearConfig;
      }
    }

    public CommonAccessoryConfigAsset.ColorData GetColorDataFast(int accResID, string propertyName)
    {
      if (this.colorLookup == null)
        this.InitializeLookup();
      Dictionary<string, CommonAccessoryConfigAsset.ColorData> dictionary;
      if (!this.colorLookup.TryGetValue(accResID, out dictionary))
        return (CommonAccessoryConfigAsset.ColorData) null;
      CommonAccessoryConfigAsset.ColorData colorDataFast;
      dictionary.TryGetValue(propertyName, out colorDataFast);
      return colorDataFast;
    }

    public CommonAccessoryConfigAsset.WearData GetWearDataFast(int accResID, int characterID)
    {
      if (this.wearLookup == null)
        this.InitializeLookup();
      Dictionary<int, CommonAccessoryConfigAsset.WearData> dictionary;
      if (!this.wearLookup.TryGetValue(accResID, out dictionary))
        return (CommonAccessoryConfigAsset.WearData) null;
      CommonAccessoryConfigAsset.WearData wearDataFast;
      dictionary.TryGetValue(characterID, out wearDataFast);
      return wearDataFast;
    }

    public void SetColorDataFast(int accessoryID, string propertyName, string colorHex)
    {
      if (this.colorLookup == null)
        this.InitializeLookup();
      if (!this.colorLookup.ContainsKey(accessoryID))
        this.colorLookup[accessoryID] = new Dictionary<string, CommonAccessoryConfigAsset.ColorData>();
      CommonAccessoryConfigAsset.ColorData colorData1;
      if (this.colorLookup[accessoryID].TryGetValue(propertyName, out colorData1))
      {
        colorData1.colorHex = colorHex;
      }
      else
      {
        CommonAccessoryConfigAsset.ColorData colorData2 = new CommonAccessoryConfigAsset.ColorData()
        {
          resID = accessoryID,
          propertyName = propertyName,
          colorHex = colorHex
        };
        this.colorConfigs.Add(colorData2);
        this.colorLookup[accessoryID][propertyName] = colorData2;
      }
    }

    public void SetWearDataFast(
      int accessoryID,
      int characterID,
      Vector3 scale,
      Vector3 offsetPos,
      Vector3 offsetRot,
      bool followRotation,
      bool lockConfigRotation,
      Quaternion lockRotation,
      string desc = "",
      List<CommonAccessoryConfigAsset.NodeWearData> nodeConfigs = null)
    {
      if (this.wearLookup == null)
        this.InitializeLookup();
      if (!this.wearLookup.ContainsKey(accessoryID))
        this.wearLookup[accessoryID] = new Dictionary<int, CommonAccessoryConfigAsset.WearData>();
      CommonAccessoryConfigAsset.WearData wearData1;
      if (this.wearLookup[accessoryID].TryGetValue(characterID, out wearData1))
      {
        wearData1.scale = scale;
        wearData1.posOffset = offsetPos;
        wearData1.rotOffset = offsetRot;
        wearData1.des = desc;
        if (nodeConfigs == null)
          return;
        wearData1.nodeConfigs = new List<CommonAccessoryConfigAsset.NodeWearData>((IEnumerable<CommonAccessoryConfigAsset.NodeWearData>) nodeConfigs);
      }
      else
      {
        CommonAccessoryConfigAsset.WearData wearData2 = new CommonAccessoryConfigAsset.WearData()
        {
          accessoryID = accessoryID,
          characterID = characterID,
          scale = scale,
          posOffset = offsetPos,
          rotOffset = offsetRot,
          followRotation = followRotation,
          lockConfigRotation = lockConfigRotation,
          lockRotation = lockRotation,
          des = desc,
          nodeConfigs = nodeConfigs != null ? new List<CommonAccessoryConfigAsset.NodeWearData>((IEnumerable<CommonAccessoryConfigAsset.NodeWearData>) nodeConfigs) : new List<CommonAccessoryConfigAsset.NodeWearData>()
        };
        this.wearConfigs.Add(wearData2);
        this.wearLookup[accessoryID][characterID] = wearData2;
      }
    }

    public List<CommonAccessoryConfigAsset.ColorData> GetAllColorDataForAccessory(int accResID)
    {
      if (this.colorLookup == null)
        this.InitializeLookup();
      Dictionary<string, CommonAccessoryConfigAsset.ColorData> dictionary;
      return this.colorLookup.TryGetValue(accResID, out dictionary) ? dictionary.Values.ToList<CommonAccessoryConfigAsset.ColorData>() : new List<CommonAccessoryConfigAsset.ColorData>();
    }

    public List<CommonAccessoryConfigAsset.WearData> GetAllWearDataForAccessory(int accessoryID)
    {
      if (this.wearLookup == null)
        this.InitializeLookup();
      Dictionary<int, CommonAccessoryConfigAsset.WearData> dictionary;
      return this.wearLookup.TryGetValue(accessoryID, out dictionary) ? dictionary.Values.ToList<CommonAccessoryConfigAsset.WearData>() : new List<CommonAccessoryConfigAsset.WearData>();
    }

    public void ClearColorDataFast(int accessoryID)
    {
      if (this.colorLookup == null)
        this.InitializeLookup();
      if (this.colorLookup.ContainsKey(accessoryID))
        this.colorLookup.Remove(accessoryID);
      this.colorConfigs.RemoveAll((Predicate<CommonAccessoryConfigAsset.ColorData>) (c => c.resID == accessoryID));
    }

    public void ClearWearDataFast(int accessoryID)
    {
      if (this.wearLookup == null)
        this.InitializeLookup();
      if (this.wearLookup.ContainsKey(accessoryID))
        this.wearLookup.Remove(accessoryID);
      this.wearConfigs.RemoveAll((Predicate<CommonAccessoryConfigAsset.WearData>) (w => w.accessoryID == accessoryID));
    }
  }
}
