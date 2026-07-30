// Decompiled with JetBrains decompiler
// Type: CharacterFrameCacheData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CharacterFrameCacheData
{
  private Dictionary<int, (string, Color, int)> cachedFrameAreaColorDict;
  private Dictionary<int, (string, Color)> cachedFrameExcelAreaColorDict;
  private bool isFrameAreaColorCacheDirty = true;
  private bool isFrameExcelAreaColorCacheDirty = true;
  private int lastFrameAreaColorHash;
  private int lastFrameExcelAreaColorHash;
  private Dictionary<int, (string, Color, int)> cachedCloakAreaColorDict;
  private Dictionary<int, (string, Color)> cachedCloakExcelAreaColorDict;
  private Dictionary<int, (string, Color, int)> cachedHelmetAreaColorDict;
  private Dictionary<int, (string, Color)> cachedHelmetExcelAreaColorDict;
  private Dictionary<int, (string, Color, int)> cachedTailAreaColorDict;
  private Dictionary<int, (string, Color)> cachedTailExcelAreaColorDict;
  private Dictionary<int, (string, Color, int)> cachedCircletAreaColorDict;
  private Dictionary<int, (string, Color)> cachedCircletExcelAreaColorDict;
  private Dictionary<int, (string, Color, int)> cachedAfterimageAreaColorDict;
  private Dictionary<int, (string, Color)> cachedAfterimageExcelAreaColorDict;
  private Dictionary<int, (string, Color, int)> cachedPhantomAreaColorDict;
  private Dictionary<int, (string, Color)> cachedPhantomExcelAreaColorDict;
  private Dictionary<int, (string, Color, int)> cachedWingAreaColorDict;
  private Dictionary<int, (string, Color)> cachedWingExcelAreaColorDict;
  private Dictionary<int, (string, Color, int)> cachedSuspensionAreaColorDict;
  private Dictionary<int, (string, Color)> cachedSuspensionExcelAreaColorDict;
  private bool isCloakAreaColorCacheDirty = true;
  private bool isHelmetAreaColorCacheDirty = true;
  private bool isTailAreaColorCacheDirty = true;
  private bool isCircletAreaColorCacheDirty = true;
  private bool isAfterimageAreaColorCacheDirty = true;
  private bool isPhantomAreaColorCacheDirty = true;
  private bool isWingAreaColorCacheDirty = true;
  private bool isSuspensionAreaColorCacheDirty = true;
  private int lastCloakAreaColorHash;
  private int lastHelmetAreaColorHash;
  private int lastTailAreaColorHash;
  private int lastCircletAreaColorHash;
  private int lastAfterimageAreaColorHash;
  private int lastPhantomAreaColorHash;
  private int lastWingAreaColorHash;
  private int lastSuspensionAreaColorHash;
  public bool isColorDataDirty = true;
  public bool isRenderingLayerDirty = true;
  private int lastFrameID = -1;
  private int lastFrameSeqID = -1;
  private int lastFrameSuitID = -1;
  private bool lastUseExcelColor;
  private CharacterFrameComponent ownerComp;

  public CharacterFrameCacheData(CharacterFrameComponent component) => this.ownerComp = component;

  public void CheckDataDirty()
  {
    if (this.lastFrameID == this.ownerComp.frameID && this.lastFrameSeqID == this.ownerComp.frameSeqID && this.lastFrameSuitID == this.ownerComp.frameSuitID && this.lastUseExcelColor == this.ownerComp.useExcelColor)
      return;
    this.isColorDataDirty = true;
    this.isRenderingLayerDirty = true;
    this.isFrameAreaColorCacheDirty = true;
    this.isFrameExcelAreaColorCacheDirty = true;
    this.isCloakAreaColorCacheDirty = true;
    this.isTailAreaColorCacheDirty = true;
    this.isHelmetAreaColorCacheDirty = true;
    this.isCircletAreaColorCacheDirty = true;
    this.isAfterimageAreaColorCacheDirty = true;
    this.isPhantomAreaColorCacheDirty = true;
    this.isWingAreaColorCacheDirty = true;
    this.isSuspensionAreaColorCacheDirty = true;
    this.lastFrameID = this.ownerComp.frameID;
    this.lastFrameSeqID = this.ownerComp.frameSeqID;
    this.lastFrameSuitID = this.ownerComp.frameSuitID;
    this.lastUseExcelColor = this.ownerComp.useExcelColor;
  }

  public Dictionary<int, (string, Color, int)> GetCachedFrameAreaColorDict()
  {
    if (!this.isFrameAreaColorCacheDirty && this.cachedFrameAreaColorDict != null)
    {
      Dictionary<int, (string, Color, int)> frameAreaColor = Singleton<CharacterManager>.instance.GetFrameAreaColor(this.ownerComp.frameID, this.ownerComp.frameSeqID, this.ownerComp.frameSuitID);
      if (frameAreaColor != null)
      {
        int frameAreaColorHash = this.CalculateFrameAreaColorHash(frameAreaColor);
        if (frameAreaColorHash == this.lastFrameAreaColorHash)
        {
          IDictionaryPool<int, (string, Color, int)>.Release(frameAreaColor);
          return this.cachedFrameAreaColorDict;
        }
        this.lastFrameAreaColorHash = frameAreaColorHash;
        this.UpdateAreaColorCache(this.cachedFrameAreaColorDict, frameAreaColor);
        IDictionaryPool<int, (string, Color, int)>.Release(frameAreaColor);
      }
      else
      {
        this.cachedFrameAreaColorDict?.Clear();
        this.cachedFrameAreaColorDict = (Dictionary<int, (string, Color, int)>) null;
        this.lastFrameAreaColorHash = 0;
      }
    }
    else
    {
      Dictionary<int, (string, Color, int)> frameAreaColor = Singleton<CharacterManager>.instance.GetFrameAreaColor(this.ownerComp.frameID, this.ownerComp.frameSeqID, this.ownerComp.frameSuitID);
      if (frameAreaColor != null)
      {
        this.lastFrameAreaColorHash = this.CalculateFrameAreaColorHash(frameAreaColor);
        if (this.cachedFrameAreaColorDict == null)
          this.cachedFrameAreaColorDict = new Dictionary<int, (string, Color, int)>();
        this.UpdateAreaColorCache(this.cachedFrameAreaColorDict, frameAreaColor);
        IDictionaryPool<int, (string, Color, int)>.Release(frameAreaColor);
      }
      else
      {
        this.cachedFrameAreaColorDict?.Clear();
        this.cachedFrameAreaColorDict = (Dictionary<int, (string, Color, int)>) null;
        this.lastFrameAreaColorHash = 0;
      }
      this.isFrameAreaColorCacheDirty = false;
    }
    return this.cachedFrameAreaColorDict;
  }

  private Dictionary<int, (string, Color, int)> GetCachedAccessoryAreaColorDict(
    AccessoryType accessoryType)
  {
    (Dictionary<int, (string, Color, int)> accessoryAreaColorDict, bool isDirty, int lastHash) = this.GetAccessoryCacheData(accessoryType);
    if (!isDirty && accessoryAreaColorDict != null)
    {
      Dictionary<int, (string, Color, int)> accessoryAreaColor = Singleton<CharacterManager>.instance.GetCommonAccessoryAreaColor(accessoryType, this.ownerComp.frameID, this.ownerComp.frameSeqID, this.ownerComp.frameSuitID, this.ownerComp.GetCacheCommonAccID(accessoryType), lockCommonAccID: true);
      if (accessoryAreaColor != null)
      {
        int frameAreaColorHash = this.CalculateFrameAreaColorHash(accessoryAreaColor);
        if (frameAreaColorHash == lastHash)
        {
          IDictionaryPool<int, (string, Color, int)>.Release(accessoryAreaColor);
          return accessoryAreaColorDict;
        }
        this.SetAccessoryLastHash(accessoryType, frameAreaColorHash);
        this.UpdateAreaColorCache(accessoryAreaColorDict, accessoryAreaColor);
        IDictionaryPool<int, (string, Color, int)>.Release(accessoryAreaColor);
      }
      else
        this.ClearAccessoryCache(accessoryType);
    }
    else
    {
      Dictionary<int, (string, Color, int)> accessoryAreaColor = Singleton<CharacterManager>.instance.GetCommonAccessoryAreaColor(accessoryType, this.ownerComp.frameID, this.ownerComp.frameSeqID, this.ownerComp.frameSuitID, this.ownerComp.GetCacheCommonAccID(accessoryType), lockCommonAccID: true);
      if (accessoryAreaColor != null)
      {
        int frameAreaColorHash = this.CalculateFrameAreaColorHash(accessoryAreaColor);
        this.SetAccessoryLastHash(accessoryType, frameAreaColorHash);
        this.UpdateAreaColorCache(this.GetOrCreateAccessoryCache(accessoryType), accessoryAreaColor);
        IDictionaryPool<int, (string, Color, int)>.Release(accessoryAreaColor);
      }
      else
        this.ClearAccessoryCache(accessoryType);
      this.SetAccessoryDirtyFlag(accessoryType, false);
    }
    return this.GetAccessoryCacheData(accessoryType).cachedDict;
  }

  private (Dictionary<int, (string, Color, int)> cachedDict, bool isDirty, int lastHash) GetAccessoryCacheData(
    AccessoryType accessoryType)
  {
    (Dictionary<int, (string, Color, int)>, bool, int) accessoryCacheData;
    switch (accessoryType)
    {
      case AccessoryType.Tail:
        accessoryCacheData = (this.cachedTailAreaColorDict, this.isTailAreaColorCacheDirty, this.lastTailAreaColorHash);
        break;
      case AccessoryType.Helmet:
        accessoryCacheData = (this.cachedHelmetAreaColorDict, this.isHelmetAreaColorCacheDirty, this.lastHelmetAreaColorHash);
        break;
      case AccessoryType.Cloak:
        accessoryCacheData = (this.cachedCloakAreaColorDict, this.isCloakAreaColorCacheDirty, this.lastCloakAreaColorHash);
        break;
      case AccessoryType.Circlet:
        accessoryCacheData = (this.cachedCircletAreaColorDict, this.isCircletAreaColorCacheDirty, this.lastCircletAreaColorHash);
        break;
      case AccessoryType.Afterimage:
        accessoryCacheData = (this.cachedAfterimageAreaColorDict, this.isAfterimageAreaColorCacheDirty, this.lastAfterimageAreaColorHash);
        break;
      case AccessoryType.Suspension:
        accessoryCacheData = (this.cachedSuspensionAreaColorDict, this.isSuspensionAreaColorCacheDirty, this.lastSuspensionAreaColorHash);
        break;
      case AccessoryType.Phantom:
        accessoryCacheData = (this.cachedPhantomAreaColorDict, this.isPhantomAreaColorCacheDirty, this.lastPhantomAreaColorHash);
        break;
      case AccessoryType.Wing:
        accessoryCacheData = (this.cachedWingAreaColorDict, this.isWingAreaColorCacheDirty, this.lastWingAreaColorHash);
        break;
      default:
        accessoryCacheData = ((Dictionary<int, (string, Color, int)>) null, true, 0);
        break;
    }
    return accessoryCacheData;
  }

  private void SetAccessoryLastHash(AccessoryType accessoryType, int hash)
  {
    switch (accessoryType)
    {
      case AccessoryType.Tail:
        this.lastTailAreaColorHash = hash;
        break;
      case AccessoryType.Helmet:
        this.lastHelmetAreaColorHash = hash;
        break;
      case AccessoryType.Cloak:
        this.lastCloakAreaColorHash = hash;
        break;
      case AccessoryType.Circlet:
        this.lastCircletAreaColorHash = hash;
        break;
      case AccessoryType.Afterimage:
        this.lastAfterimageAreaColorHash = hash;
        break;
      case AccessoryType.Suspension:
        this.lastSuspensionAreaColorHash = hash;
        break;
      case AccessoryType.Phantom:
        this.lastPhantomAreaColorHash = hash;
        break;
    }
  }

  private void ClearAccessoryCache(AccessoryType accessoryType)
  {
    switch (accessoryType)
    {
      case AccessoryType.Tail:
        this.cachedTailAreaColorDict?.Clear();
        this.cachedTailAreaColorDict = (Dictionary<int, (string, Color, int)>) null;
        this.lastTailAreaColorHash = 0;
        break;
      case AccessoryType.Helmet:
        this.cachedHelmetAreaColorDict?.Clear();
        this.cachedHelmetAreaColorDict = (Dictionary<int, (string, Color, int)>) null;
        this.lastHelmetAreaColorHash = 0;
        break;
      case AccessoryType.Cloak:
        this.cachedCloakAreaColorDict?.Clear();
        this.cachedCloakAreaColorDict = (Dictionary<int, (string, Color, int)>) null;
        this.lastCloakAreaColorHash = 0;
        break;
      case AccessoryType.Circlet:
        this.cachedCircletAreaColorDict?.Clear();
        this.cachedCircletAreaColorDict = (Dictionary<int, (string, Color, int)>) null;
        this.lastCircletAreaColorHash = 0;
        break;
      case AccessoryType.Afterimage:
        this.cachedAfterimageAreaColorDict?.Clear();
        this.cachedAfterimageAreaColorDict = (Dictionary<int, (string, Color, int)>) null;
        this.lastAfterimageAreaColorHash = 0;
        break;
      case AccessoryType.Suspension:
        this.cachedSuspensionAreaColorDict?.Clear();
        this.cachedSuspensionAreaColorDict = (Dictionary<int, (string, Color, int)>) null;
        this.lastSuspensionAreaColorHash = 0;
        break;
      case AccessoryType.Phantom:
        this.cachedPhantomAreaColorDict?.Clear();
        this.cachedPhantomAreaColorDict = (Dictionary<int, (string, Color, int)>) null;
        this.lastPhantomAreaColorHash = 0;
        break;
      case AccessoryType.Wing:
        this.cachedWingAreaColorDict?.Clear();
        this.cachedWingAreaColorDict = (Dictionary<int, (string, Color, int)>) null;
        this.lastWingAreaColorHash = 0;
        break;
    }
  }

  private Dictionary<int, (string, Color, int)> GetOrCreateAccessoryCache(
    AccessoryType accessoryType)
  {
    switch (accessoryType)
    {
      case AccessoryType.Tail:
        if (this.cachedTailAreaColorDict == null)
          this.cachedTailAreaColorDict = new Dictionary<int, (string, Color, int)>();
        return this.cachedTailAreaColorDict;
      case AccessoryType.Helmet:
        if (this.cachedHelmetAreaColorDict == null)
          this.cachedHelmetAreaColorDict = new Dictionary<int, (string, Color, int)>();
        return this.cachedHelmetAreaColorDict;
      case AccessoryType.Cloak:
        if (this.cachedCloakAreaColorDict == null)
          this.cachedCloakAreaColorDict = new Dictionary<int, (string, Color, int)>();
        return this.cachedCloakAreaColorDict;
      case AccessoryType.Circlet:
        if (this.cachedCircletAreaColorDict == null)
          this.cachedCircletAreaColorDict = new Dictionary<int, (string, Color, int)>();
        return this.cachedCircletAreaColorDict;
      case AccessoryType.Afterimage:
        if (this.cachedAfterimageAreaColorDict == null)
          this.cachedAfterimageAreaColorDict = new Dictionary<int, (string, Color, int)>();
        return this.cachedAfterimageAreaColorDict;
      case AccessoryType.Suspension:
        if (this.cachedSuspensionAreaColorDict == null)
          this.cachedSuspensionAreaColorDict = new Dictionary<int, (string, Color, int)>();
        return this.cachedSuspensionAreaColorDict;
      case AccessoryType.Phantom:
        if (this.cachedPhantomAreaColorDict == null)
          this.cachedPhantomAreaColorDict = new Dictionary<int, (string, Color, int)>();
        return this.cachedPhantomAreaColorDict;
      case AccessoryType.Wing:
        if (this.cachedWingAreaColorDict == null)
          this.cachedWingAreaColorDict = new Dictionary<int, (string, Color, int)>();
        return this.cachedWingAreaColorDict;
      default:
        return (Dictionary<int, (string, Color, int)>) null;
    }
  }

  public Dictionary<int, (string, Color, int)> GetCachedSuspensionAreaColorDict()
  {
    return this.GetCachedAccessoryAreaColorDict(AccessoryType.Suspension);
  }

  private void SetAccessoryDirtyFlag(AccessoryType accessoryType, bool isDirty)
  {
    switch (accessoryType)
    {
      case AccessoryType.Tail:
        this.isTailAreaColorCacheDirty = isDirty;
        break;
      case AccessoryType.Helmet:
        this.isHelmetAreaColorCacheDirty = isDirty;
        break;
      case AccessoryType.Cloak:
        this.isCloakAreaColorCacheDirty = isDirty;
        break;
      case AccessoryType.Circlet:
        this.isCircletAreaColorCacheDirty = isDirty;
        break;
      case AccessoryType.Afterimage:
        this.isAfterimageAreaColorCacheDirty = isDirty;
        break;
      case AccessoryType.Suspension:
        this.isSuspensionAreaColorCacheDirty = isDirty;
        break;
      case AccessoryType.Phantom:
        this.isPhantomAreaColorCacheDirty = isDirty;
        break;
      case AccessoryType.Wing:
        this.isWingAreaColorCacheDirty = isDirty;
        break;
    }
  }

  public Dictionary<int, (string, Color, int)> GetCachedCloakAreaColorDict()
  {
    return this.GetCachedAccessoryAreaColorDict(AccessoryType.Cloak);
  }

  public Dictionary<int, (string, Color, int)> GetCachedTailAreaColorDict()
  {
    return this.GetCachedAccessoryAreaColorDict(AccessoryType.Tail);
  }

  public Dictionary<int, (string, Color, int)> GetCachedHelmetAreaColorDict()
  {
    return this.GetCachedAccessoryAreaColorDict(AccessoryType.Helmet);
  }

  public Dictionary<int, (string, Color, int)> GetCachedWingAreaColorDict()
  {
    return this.GetCachedAccessoryAreaColorDict(AccessoryType.Wing);
  }

  public Dictionary<int, (string, Color, int)> GetCachedPhantomAreaColorDict()
  {
    return this.GetCachedAccessoryAreaColorDict(AccessoryType.Phantom);
  }

  public Dictionary<int, (string, Color, int)> GetCachedCircleAreaColorDict()
  {
    return this.GetCachedAccessoryAreaColorDict(AccessoryType.Circlet);
  }

  public Dictionary<int, (string, Color)> GetCachedFrameExcelAreaColorDict()
  {
    if (!this.isFrameExcelAreaColorCacheDirty && this.cachedFrameExcelAreaColorDict != null)
    {
      Dictionary<int, (string, Color)> frameExcelAreaColor = Singleton<CharacterManager>.instance.GetFrameExcelAreaColor(this.ownerComp.frameID);
      if (frameExcelAreaColor != null)
      {
        int excelAreaColorHash = this.CalculateFrameExcelAreaColorHash(frameExcelAreaColor);
        if (excelAreaColorHash == this.lastFrameExcelAreaColorHash)
          return this.cachedFrameExcelAreaColorDict;
        this.lastFrameExcelAreaColorHash = excelAreaColorHash;
        this.UpdateExcelAreaColorCache(this.cachedFrameExcelAreaColorDict, frameExcelAreaColor);
      }
      else
      {
        this.cachedFrameExcelAreaColorDict?.Clear();
        this.cachedFrameExcelAreaColorDict = (Dictionary<int, (string, Color)>) null;
        this.lastFrameExcelAreaColorHash = 0;
      }
    }
    else
    {
      Dictionary<int, (string, Color)> frameExcelAreaColor = Singleton<CharacterManager>.instance.GetFrameExcelAreaColor(this.ownerComp.frameID);
      if (frameExcelAreaColor != null)
      {
        this.lastFrameExcelAreaColorHash = this.CalculateFrameExcelAreaColorHash(frameExcelAreaColor);
        if (this.cachedFrameExcelAreaColorDict == null)
          this.cachedFrameExcelAreaColorDict = new Dictionary<int, (string, Color)>();
        this.UpdateExcelAreaColorCache(this.cachedFrameExcelAreaColorDict, frameExcelAreaColor);
      }
      else
      {
        this.cachedFrameExcelAreaColorDict?.Clear();
        this.cachedFrameExcelAreaColorDict = (Dictionary<int, (string, Color)>) null;
        this.lastFrameExcelAreaColorHash = 0;
      }
      this.isFrameExcelAreaColorCacheDirty = false;
    }
    return this.cachedFrameExcelAreaColorDict;
  }

  private int CalculateHashCode<T>(Dictionary<int, T> dict)
  {
    if (dict == null || dict.Count == 0)
      return 0;
    int hashCode1 = 17;
    foreach (KeyValuePair<int, T> keyValuePair in dict)
    {
      hashCode1 = hashCode1 * 31 /*0x1F*/ + keyValuePair.Key.GetHashCode();
      int num = hashCode1 * 31 /*0x1F*/;
      T obj = keyValuePair.Value;
      ref T local = ref obj;
      int hashCode2 = (object) local != null ? local.GetHashCode() : 0;
      hashCode1 = num + hashCode2;
    }
    return hashCode1;
  }

  private int CalculateFrameAreaColorHash(Dictionary<int, (string, Color, int)> dict)
  {
    return this.CalculateHashCode<(string, Color, int)>(dict);
  }

  private int CalculateFrameExcelAreaColorHash(Dictionary<int, (string, Color)> dict)
  {
    return this.CalculateHashCode<(string, Color)>(dict);
  }

  private void UpdateCache<T>(ref Dictionary<int, T> cache, Dictionary<int, T> sourceDict)
  {
    if (cache == null)
      cache = new Dictionary<int, T>();
    cache.Clear();
    foreach (KeyValuePair<int, T> keyValuePair in sourceDict)
      cache[keyValuePair.Key] = keyValuePair.Value;
  }

  private void UpdateAreaColorCache(
    Dictionary<int, (string, Color, int)> targetDict,
    Dictionary<int, (string, Color, int)> sourceDict)
  {
    if (targetDict == null)
      targetDict = new Dictionary<int, (string, Color, int)>();
    targetDict.Clear();
    foreach (KeyValuePair<int, (string, Color, int)> keyValuePair in sourceDict)
      targetDict[keyValuePair.Key] = keyValuePair.Value;
  }

  private void UpdateExcelAreaColorCache(
    Dictionary<int, (string, Color)> targetDict,
    Dictionary<int, (string, Color)> sourceDict)
  {
    if (targetDict == null)
      targetDict = new Dictionary<int, (string, Color)>();
    targetDict.Clear();
    foreach (KeyValuePair<int, (string, Color)> keyValuePair in sourceDict)
      targetDict[keyValuePair.Key] = keyValuePair.Value;
  }

  public void ClearCache()
  {
    this.cachedFrameAreaColorDict?.Clear();
    this.cachedFrameAreaColorDict = (Dictionary<int, (string, Color, int)>) null;
    this.cachedFrameExcelAreaColorDict?.Clear();
    this.cachedFrameExcelAreaColorDict = (Dictionary<int, (string, Color)>) null;
    this.cachedCloakAreaColorDict?.Clear();
    this.cachedCloakAreaColorDict = (Dictionary<int, (string, Color, int)>) null;
    this.cachedCloakExcelAreaColorDict?.Clear();
    this.cachedCloakExcelAreaColorDict = (Dictionary<int, (string, Color)>) null;
    this.cachedTailAreaColorDict?.Clear();
    this.cachedTailAreaColorDict = (Dictionary<int, (string, Color, int)>) null;
    this.cachedHelmetAreaColorDict?.Clear();
    this.cachedHelmetAreaColorDict = (Dictionary<int, (string, Color, int)>) null;
    this.cachedCircletAreaColorDict?.Clear();
    this.cachedCircletAreaColorDict = (Dictionary<int, (string, Color, int)>) null;
    this.cachedAfterimageAreaColorDict?.Clear();
    this.cachedAfterimageAreaColorDict = (Dictionary<int, (string, Color, int)>) null;
    this.cachedPhantomAreaColorDict?.Clear();
    this.cachedPhantomAreaColorDict = (Dictionary<int, (string, Color, int)>) null;
    this.cachedWingAreaColorDict?.Clear();
    this.cachedWingAreaColorDict = (Dictionary<int, (string, Color, int)>) null;
    this.cachedSuspensionAreaColorDict?.Clear();
    this.cachedSuspensionAreaColorDict = (Dictionary<int, (string, Color, int)>) null;
    this.lastFrameAreaColorHash = 0;
    this.lastFrameExcelAreaColorHash = 0;
    this.lastCloakAreaColorHash = 0;
    this.lastTailAreaColorHash = 0;
    this.lastHelmetAreaColorHash = 0;
    this.lastCircletAreaColorHash = 0;
    this.lastAfterimageAreaColorHash = 0;
    this.lastPhantomAreaColorHash = 0;
    this.lastWingAreaColorHash = 0;
    this.lastSuspensionAreaColorHash = 0;
  }

  public void SetColorDataDirty() => this.isColorDataDirty = true;
}
