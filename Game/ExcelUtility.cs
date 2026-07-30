// Decompiled with JetBrains decompiler
// Type: ExcelUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Reflection;
using TPS.RunTime;
using TPS.Utility;
using TPSData;
using UnityEngine;

#nullable disable
public class ExcelUtility
{
  private static List<FrameRankSht> frameRanks;
  private static List<PetRankSht> PetRanks;
  private static List<float[]> frameRankUpAttrs;
  private static List<float[]> PetRankUpAttrs;
  private static List<float[]> mechaRankUpAttrs;
  private static Dictionary<int, Dictionary<int, int>> rankSkillDict;
  private static readonly Dictionary<SkillType, SkillIndex> SkillType2SkillIndexDict = new Dictionary<SkillType, SkillIndex>()
  {
    {
      SkillType.Skill_A1,
      SkillIndex.Skill_A1
    },
    {
      SkillType.Skill_R,
      SkillIndex.Skill_R
    },
    {
      SkillType.Skill_A5,
      SkillIndex.Skill_A5
    },
    {
      SkillType.Skill_P,
      SkillIndex.Skill_P1
    }
  };
  private static bool hadInit;
  private static Dictionary<int, Dictionary<int, float>> characterAttrProperties = new Dictionary<int, Dictionary<int, float>>();
  private static int MaxFrameCacheSize = 20;
  private static LRUCache<int, Dictionary<int, float>> frameAttrCache = new LRUCache<int, Dictionary<int, float>>(ExcelUtility.MaxFrameCacheSize);
  private static TimeLRUCache<int, ExcelUtility.ValueShtCache> allValueShtCache;
  private static List<int> invalidValueShtList;
  private const int AllValueCacheSize = 20;
  private const float CleanupInterval = 30f;
  private static float lastCleanupTime = 0.0f;
  private static DoubleMap<int, int> systemAttributeMap;
  private static DoubleMap<int, int> systemAttributeMap_R;
  private static Dictionary<int, string> systemFixMap;
  private static Dictionary<int, string> systemFixMap_R;
  private static readonly Dictionary<int, Dictionary<int, float>> wpSystemElementFixedAttrDict = new Dictionary<int, Dictionary<int, float>>();
  private static readonly Dictionary<int, Dictionary<int, float>> wpSystemElementAttrDict = new Dictionary<int, Dictionary<int, float>>();
  private static readonly Dictionary<int, Dictionary<int, float>> wpSystemElementFixedAttrDict_R = new Dictionary<int, Dictionary<int, float>>();
  private static readonly Dictionary<int, Dictionary<int, float>> wpSystemElementAttrDict_R = new Dictionary<int, Dictionary<int, float>>();
  private static List<int> invalidWeaponAttrList;
  private static TimeLRUCache<int, WeaponAttrTypeCache> weaponAttrCache = new TimeLRUCache<int, WeaponAttrTypeCache>(60);
  private const int WeaponCacheSize = 60;
  private const float WeaponCacheCleanupInterval = 30f;
  private static float weaponCacheLastCleanupTime = 0.0f;

  private static void InitWeaponExcelProperties()
  {
    if (ExcelUtility.invalidWeaponAttrList == null)
      ExcelUtility.invalidWeaponAttrList = new List<int>();
    ExcelUtility.weaponAttrCache = new TimeLRUCache<int, WeaponAttrTypeCache>(60);
    ExcelUtility.weaponCacheLastCleanupTime = Time.realtimeSinceStartup;
  }

  private static void InitCharacterExcelProperties()
  {
    List<CharacterSht> list = Singleton<ExcelDataLoader>.instance.GetList<CharacterSht>();
    for (int index = 0; index < list.Count; ++index)
      ExcelUtility.WrapCharacterAttr(list[index]);
  }

  private static void InitSkillValProperties()
  {
    ExcelUtility.allValueShtCache = new TimeLRUCache<int, ExcelUtility.ValueShtCache>(20);
    ExcelUtility.invalidValueShtList = new List<int>();
    ExcelUtility.lastCleanupTime = Time.realtimeSinceStartup;
  }

  private static void InitFrameExcelProperties()
  {
    ExcelUtility.frameAttrCache = new LRUCache<int, Dictionary<int, float>>(ExcelUtility.MaxFrameCacheSize);
  }

  public static void InitialExcelUtility()
  {
    if (ExcelUtility.hadInit)
      return;
    ExcelUtility.InitWeaponExcelProperties();
    ExcelUtility.InitCharacterExcelProperties();
    ExcelUtility.InitSkillValProperties();
    ExcelUtility.InitFrameExcelProperties();
    ExcelUtility.hadInit = true;
  }

  public static void ReleaseCache()
  {
    ExcelUtility.ReleaseFrameExcelCache();
    ExcelUtility.ReleaseSkillValExcelCache();
    ExcelUtility.ReleaseWeaponExcelCache();
  }

  public static T GetShtByItemLinkID<T>(int itemID) where T : EERowData
  {
    int shtLinkId = ExcelUtility.GetShtLinkID(itemID);
    return shtLinkId <= 0 ? default (T) : Singleton<ExcelDataLoader>.instance.Get<T>(shtLinkId);
  }

  public static int GetShtLinkID(int itemID)
  {
    ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(itemID);
    return itemSht == null ? 0 : itemSht.LinkID;
  }

  private static void InitFrameData()
  {
    if (!LinqExtensions.IsNullOrEmpty<FrameRankSht>((IList<FrameRankSht>) ExcelUtility.frameRanks) && !LinqExtensions.IsNullOrEmpty<float[]>((IList<float[]>) ExcelUtility.frameRankUpAttrs))
      return;
    ExcelUtility.frameRanks = Singleton<ExcelDataLoader>.instance.GetList<FrameRankSht>();
    ExcelUtility.InitFrameRankUpAttr();
    ExcelUtility.InitMechaRankUpAttr();
  }

  public static float[] GetFrameRankAttr(int rank)
  {
    if (LinqExtensions.IsNullOrEmpty<float[]>((IList<float[]>) ExcelUtility.frameRankUpAttrs))
      ExcelUtility.InitFrameData();
    return rank - 1 < ExcelUtility.frameRankUpAttrs.Count ? ExcelUtility.frameRankUpAttrs[rank - 1] : (float[]) null;
  }

  public static float[] GetMechaRankAttr(int rank)
  {
    if (LinqExtensions.IsNullOrEmpty<float[]>((IList<float[]>) ExcelUtility.frameRankUpAttrs))
      ExcelUtility.InitFrameData();
    return rank - 1 < ExcelUtility.mechaRankUpAttrs.Count ? ExcelUtility.mechaRankUpAttrs[rank - 1] : (float[]) null;
  }

  private static void InitPetData()
  {
    if (!LinqExtensions.IsNullOrEmpty<PetRankSht>((IList<PetRankSht>) ExcelUtility.PetRanks) && !LinqExtensions.IsNullOrEmpty<float[]>((IList<float[]>) ExcelUtility.PetRankUpAttrs))
      return;
    ExcelUtility.PetRanks = Singleton<ExcelDataLoader>.instance.GetList<PetRankSht>();
    ExcelUtility.InitPetRankUpAttr();
  }

  public static float[] GetPetRankAttr(int rank)
  {
    if (LinqExtensions.IsNullOrEmpty<float[]>((IList<float[]>) ExcelUtility.PetRankUpAttrs))
      ExcelUtility.InitPetData();
    return rank - 1 < ExcelUtility.PetRankUpAttrs.Count ? ExcelUtility.PetRankUpAttrs[rank - 1] : (float[]) null;
  }

  public static int GetSkillRankByFrameRank(int frameRank, SkillIndex skillIndex)
  {
    if (ExcelUtility.rankSkillDict == null)
      ExcelUtility.InitFrameRankSkill();
    Dictionary<int, int> dictionary;
    return ExcelUtility.rankSkillDict == null || !ExcelUtility.rankSkillDict.TryGetValue(frameRank, out dictionary) ? 1 : CollectionExtensions.GetValueOrDefault<int, int>((IReadOnlyDictionary<int, int>) dictionary, (int) skillIndex, 0);
  }

  private static void InitFrameRankUpAttr()
  {
    ExcelUtility.frameRankUpAttrs = new List<float[]>(ExcelUtility.frameRanks.Count);
    ExcelUtility.frameRankUpAttrs.Add(new float[ExcelUtility.frameRanks[0].UpLvAttrValue.Length]);
    Array.Copy((Array) ExcelUtility.frameRanks[0].UpLvAttrValue, (Array) ExcelUtility.frameRankUpAttrs[0], ExcelUtility.frameRanks[0].UpLvAttrValue.Length);
    float[] frameRankUpAttr = ExcelUtility.frameRankUpAttrs[0];
    int length = ExcelUtility.frameRankUpAttrs[0].Length;
    for (int index1 = 2; index1 <= ExcelUtility.frameRanks.Count; ++index1)
    {
      float[] upLvAttrValue = ExcelUtility.frameRanks[index1 - 1].UpLvAttrValue;
      ExcelUtility.frameRankUpAttrs.Add(new float[length]);
      for (int index2 = 0; index2 < upLvAttrValue.Length; ++index2)
        ExcelUtility.frameRankUpAttrs[index1 - 1][index2] = frameRankUpAttr[index2] + upLvAttrValue[index2];
      frameRankUpAttr = ExcelUtility.frameRankUpAttrs[index1 - 1];
    }
  }

  private static void InitMechaRankUpAttr()
  {
    ExcelUtility.mechaRankUpAttrs = new List<float[]>(ExcelUtility.frameRanks.Count);
    ExcelUtility.mechaRankUpAttrs.Add(new float[ExcelUtility.frameRanks[0].MechaUpLvAttrValue.Length]);
    Array.Copy((Array) ExcelUtility.frameRanks[0].MechaUpLvAttrValue, (Array) ExcelUtility.mechaRankUpAttrs[0], ExcelUtility.frameRanks[0].MechaUpLvAttrValue.Length);
    float[] mechaRankUpAttr = ExcelUtility.mechaRankUpAttrs[0];
    int length = ExcelUtility.mechaRankUpAttrs[0].Length;
    for (int index1 = 2; index1 <= ExcelUtility.frameRanks.Count; ++index1)
    {
      float[] mechaUpLvAttrValue = ExcelUtility.frameRanks[index1 - 1].MechaUpLvAttrValue;
      ExcelUtility.mechaRankUpAttrs.Add(new float[length]);
      for (int index2 = 0; index2 < mechaUpLvAttrValue.Length; ++index2)
        ExcelUtility.mechaRankUpAttrs[index1 - 1][index2] = mechaRankUpAttr[index2] + mechaUpLvAttrValue[index2];
      mechaRankUpAttr = ExcelUtility.mechaRankUpAttrs[index1 - 1];
    }
  }

  private static void InitPetRankUpAttr()
  {
    ExcelUtility.PetRankUpAttrs = new List<float[]>(ExcelUtility.PetRanks.Count);
    ExcelUtility.PetRankUpAttrs.Add(new float[ExcelUtility.PetRanks[0].UpLvAttrValue.Length]);
    Array.Copy((Array) ExcelUtility.PetRanks[0].UpLvAttrValue, (Array) ExcelUtility.PetRankUpAttrs[0], ExcelUtility.PetRanks[0].UpLvAttrValue.Length);
    float[] petRankUpAttr = ExcelUtility.PetRankUpAttrs[0];
    int length = ExcelUtility.PetRankUpAttrs[0].Length;
    for (int index1 = 2; index1 <= ExcelUtility.PetRanks.Count; ++index1)
    {
      float[] upLvAttrValue = ExcelUtility.PetRanks[index1 - 1].UpLvAttrValue;
      ExcelUtility.PetRankUpAttrs.Add(new float[length]);
      for (int index2 = 0; index2 < upLvAttrValue.Length; ++index2)
        ExcelUtility.PetRankUpAttrs[index1 - 1][index2] = petRankUpAttr[index2] + upLvAttrValue[index2];
      petRankUpAttr = ExcelUtility.PetRankUpAttrs[index1 - 1];
    }
  }

  private static void InitFrameRankSkill()
  {
    ExcelUtility.rankSkillDict = new Dictionary<int, Dictionary<int, int>>(ExcelUtility.frameRanks.Count);
    for (int key = 1; key <= ExcelUtility.frameRanks.Count; ++key)
    {
      ExcelUtility.rankSkillDict[key] = new Dictionary<int, int>();
      FrameRankSht frameRank = ExcelUtility.frameRanks[key - 1];
      if (frameRank.A5Level > 0)
        ExcelUtility.rankSkillDict[key][105] = frameRank.A5Level;
      if (frameRank.A1Level > 0)
        ExcelUtility.rankSkillDict[key][3] = frameRank.A1Level;
      if (frameRank.R1Level > 0)
        ExcelUtility.rankSkillDict[key][25] = frameRank.R1Level;
      if (frameRank.PassiveLevel > 0)
        ExcelUtility.rankSkillDict[key][8] = frameRank.PassiveLevel;
      if (frameRank.QTELevel > 0)
        ExcelUtility.rankSkillDict[key][6] = frameRank.QTELevel;
      if (frameRank.Dash > 0)
        ExcelUtility.rankSkillDict[key][5] = frameRank.Dash;
    }
  }

  public static SkillIndex GetSkillIndexBySkillType(SkillType skillType)
  {
    return CollectionExtensions.GetValueOrDefault<SkillType, SkillIndex>((IReadOnlyDictionary<SkillType, SkillIndex>) ExcelUtility.SkillType2SkillIndexDict, skillType, SkillIndex.Null);
  }

  private static void WrapCharacterAttr(CharacterSht characterSht)
  {
    PropertyInfo[] properties = characterSht.GetType().GetProperties();
    if (properties.Length == 0)
      return;
    Dictionary<int, float> dictionary = new Dictionary<int, float>();
    for (int index = 0; index < properties.Length; ++index)
    {
      string name = properties[index].Name;
      object obj = properties[index].GetValue((object) characterSht);
      AttributeType attrType;
      if (obj != null && AttributeTypeUtility.GetAttributeTypeByString(name, out attrType))
      {
        float num1;
        switch (obj)
        {
          case float num2:
            num1 = num2;
            break;
          case int num3:
            num1 = (float) num3;
            break;
          default:
            continue;
        }
        dictionary.Add((int) attrType, num1);
      }
    }
    ExcelUtility.characterAttrProperties.Add(characterSht.ID, dictionary);
  }

  public static bool GetCharaAttrNum(int charaID, int attrType, out float num)
  {
    num = 0.0f;
    Dictionary<int, float> dictionary;
    if (ExcelUtility.characterAttrProperties.TryGetValue(charaID, out dictionary))
      return dictionary.TryGetValue(attrType, out num);
    LogManager.LogError($"没有找到CharacterID={charaID}的属性");
    return false;
  }

  private static Dictionary<int, float> WrapFrameAttr(FrameSht frameSht)
  {
    PropertyInfo[] properties = frameSht.GetType().GetProperties();
    if (LinqExtensions.IsNullOrEmpty<PropertyInfo>((IList<PropertyInfo>) properties))
      return (Dictionary<int, float>) null;
    Dictionary<int, float> dictionary = new Dictionary<int, float>();
    if (properties.Length != 0)
    {
      for (int index = 0; index < properties.Length; ++index)
      {
        AttributeType attrType;
        if (AttributeTypeUtility.GetAttributeTypeByString(properties[index].Name, out attrType))
        {
          if (!(properties[index].GetValue((object) frameSht) is float num2))
          {
            if (properties[index].GetValue((object) frameSht) is int num1)
              num2 = (float) num1;
            else
              continue;
          }
          dictionary[(int) attrType] = num2;
        }
      }
    }
    return dictionary;
  }

  public static bool GetFrameAttrNum(int frameID, int attrType, out float num)
  {
    num = 0.0f;
    if (ExcelUtility.frameAttrCache == null)
      ExcelUtility.frameAttrCache = new LRUCache<int, Dictionary<int, float>>(ExcelUtility.MaxFrameCacheSize);
    Dictionary<int, float> dictionary1 = ExcelUtility.frameAttrCache.Get(frameID);
    if (dictionary1 != null)
      return dictionary1.TryGetValue(attrType, out num);
    FrameSht frameSht = Singleton<ExcelDataLoader>.instance.Get<FrameSht>(frameID);
    if (frameSht == null)
      return false;
    Dictionary<int, float> dictionary2 = ExcelUtility.WrapFrameAttr(frameSht);
    if (dictionary2 == null)
      return false;
    ExcelUtility.frameAttrCache.Add(frameID, dictionary2);
    return dictionary2.TryGetValue(attrType, out num);
  }

  public static void ReleaseFrameExcelCache() => ExcelUtility.frameAttrCache?.Clear();

  private static ExcelUtility.ValueShtCache WrapAllValeSht2(AllValueSht allValueSht)
  {
    PropertyInfo[] properties = allValueSht.GetType().GetProperties();
    if (LinqExtensions.IsNullOrEmpty<PropertyInfo>((IList<PropertyInfo>) properties))
      return (ExcelUtility.ValueShtCache) null;
    Dictionary<string, float> dict1 = new Dictionary<string, float>();
    Dictionary<string, float[]> dict2 = new Dictionary<string, float[]>();
    for (int index = 0; index < properties.Length; ++index)
    {
      string name = properties[index].Name;
      object obj = properties[index].GetValue((object) allValueSht);
      if (name.StartsWith("Val_"))
      {
        if (!(obj.GetType() != typeof (float)))
          dict1[name] = (float) obj;
        else
          continue;
      }
      if (name.StartsWith("StackMult_") && !(obj.GetType() != typeof (float[])))
        dict2[name] = (float[]) obj;
    }
    return dict1.Count <= 0 && dict2.Count <= 0 ? (ExcelUtility.ValueShtCache) null : ExcelUtility.ValueShtCache.Create(dict1, dict2);
  }

  public static bool GetValMult(
    int allValueShtID,
    string valKey,
    string multKey,
    out float val,
    out float[] mult)
  {
    val = 0.0f;
    mult = (float[]) null;
    if (ExcelUtility.invalidValueShtList.Contains(allValueShtID))
      return false;
    if (ExcelUtility.allValueShtCache == null)
      ExcelUtility.allValueShtCache = new TimeLRUCache<int, ExcelUtility.ValueShtCache>(20);
    ExcelUtility.ValueShtCache valueShtCache1 = ExcelUtility.allValueShtCache.Get(allValueShtID);
    if (valueShtCache1 != null)
    {
      valueShtCache1.GetFloatVal(valKey, out val);
      valueShtCache1.GetArrayVal(multKey, out mult);
      return true;
    }
    AllValueSht allValueSht = Singleton<ExcelDataLoader>.instance.Get<AllValueSht>(allValueShtID);
    if (allValueSht == null)
      return false;
    ExcelUtility.ValueShtCache valueShtCache2 = ExcelUtility.WrapAllValeSht2(allValueSht);
    if (valueShtCache2 == null)
    {
      ExcelUtility.invalidValueShtList.Add(allValueShtID);
      return false;
    }
    ExcelUtility.allValueShtCache.Add(allValueShtID, valueShtCache2);
    valueShtCache2.GetFloatVal(valKey, out val);
    valueShtCache2.GetArrayVal(multKey, out mult);
    float realtimeSinceStartup = Time.realtimeSinceStartup;
    if ((double) realtimeSinceStartup - (double) ExcelUtility.lastCleanupTime > 30.0)
    {
      ExcelUtility.lastCleanupTime = realtimeSinceStartup;
      ExcelUtility.allValueShtCache.RmvTimeOutItem();
    }
    return true;
  }

  public static void ReleaseSkillValExcelCache() => ExcelUtility.allValueShtCache?.Clear();

  private static WeaponAttrTypeCache WrapWeaponAttr(WeaponSht weaponSht)
  {
    PropertyInfo[] properties = weaponSht.GetType().GetProperties();
    if (properties.Length == 0)
      return (WeaponAttrTypeCache) null;
    Dictionary<int, float> dict2 = new Dictionary<int, float>();
    Dictionary<string, float[]> dict1 = new Dictionary<string, float[]>();
    for (int index = 0; index < properties.Length; ++index)
    {
      string name = properties[index].Name;
      object obj = properties[index].GetValue((object) weaponSht);
      if (obj != null)
      {
        if (obj.GetType() == typeof (float[]))
        {
          dict1[name] = (float[]) obj;
        }
        else
        {
          AttributeType attrType;
          if (AttributeTypeUtility.GetAttributeTypeByString(name, out attrType))
          {
            float num1;
            switch (obj)
            {
              case float num2:
                num1 = num2;
                break;
              case int num3:
                num1 = (float) num3;
                break;
              default:
                continue;
            }
            dict2.Add((int) attrType, num1);
          }
        }
      }
    }
    return dict2.Count <= 0 && dict1.Count <= 0 ? (WeaponAttrTypeCache) null : WeaponAttrTypeCache.Create(dict1, dict2);
  }

  public static bool GetWeaponAttrNum(int weaponID, int attrType, out float num)
  {
    num = 0.0f;
    WeaponAttrTypeCache weaponAttrWrapData = ExcelUtility.GetWeaponAttrWrapData(weaponID);
    if (weaponAttrWrapData == null)
      return false;
    weaponAttrWrapData.GetFloatVal(attrType, out num);
    ExcelUtility.TimeOutClear();
    return true;
  }

  public static bool GetWeaponSystemAttributeFixed(
    WeaponSht weapon,
    SystemAttributeType systemAttribute,
    out float[] finalNum)
  {
    finalNum = (float[]) null;
    if (weapon == null || systemAttribute <= SystemAttributeType.Null || systemAttribute >= SystemAttributeType.MaxCount)
      return false;
    string key = ExcelUtility.SystemAttr2FixName((int) systemAttribute, out bool _);
    if (string.IsNullOrEmpty(key))
    {
      LogManager.LogError($"没有发现 systemAttribute={systemAttribute} 对应的属性Fix");
      return false;
    }
    WeaponAttrTypeCache weaponAttrWrapData = ExcelUtility.GetWeaponAttrWrapData(weapon.ID);
    if (weaponAttrWrapData == null)
      return false;
    weaponAttrWrapData.GetArrayVal(key, out finalNum);
    ExcelUtility.TimeOutClear();
    return true;
  }

  private static WeaponAttrTypeCache GetWeaponAttrWrapData(int id)
  {
    if (ExcelUtility.invalidWeaponAttrList.Contains(id))
      return (WeaponAttrTypeCache) null;
    if (ExcelUtility.weaponAttrCache == null)
      ExcelUtility.weaponAttrCache = new TimeLRUCache<int, WeaponAttrTypeCache>(60);
    WeaponAttrTypeCache weaponAttrWrapData = ExcelUtility.weaponAttrCache.Get(id);
    if (weaponAttrWrapData == null)
    {
      WeaponSht weaponSht = Singleton<ExcelDataLoader>.instance.Get<WeaponSht>(id);
      if (weaponSht == null)
        return (WeaponAttrTypeCache) null;
      weaponAttrWrapData = ExcelUtility.WrapWeaponAttr(weaponSht);
      if (weaponAttrWrapData == null)
      {
        ExcelUtility.invalidWeaponAttrList.Add(id);
        return (WeaponAttrTypeCache) null;
      }
      ExcelUtility.weaponAttrCache.Add(id, weaponAttrWrapData);
    }
    return weaponAttrWrapData;
  }

  private static void TimeOutClear()
  {
    float realtimeSinceStartup = Time.realtimeSinceStartup;
    if ((double) realtimeSinceStartup - (double) ExcelUtility.weaponCacheLastCleanupTime <= 30.0)
      return;
    ExcelUtility.weaponCacheLastCleanupTime = realtimeSinceStartup;
    ExcelUtility.weaponAttrCache.RmvTimeOutItem();
  }

  private static void InitSystemAttributeSht()
  {
    DoubleMap<int, int> systemAttributeMap = ExcelUtility.systemAttributeMap;
    if (systemAttributeMap != null && systemAttributeMap.Count > 0)
      return;
    List<SystemAttributeSht> list = Singleton<ExcelDataLoader>.instance.GetList<SystemAttributeSht>();
    if (ExcelUtility.systemAttributeMap == null)
      ExcelUtility.systemAttributeMap = new DoubleMap<int, int>(list.Count);
    if (ExcelUtility.systemAttributeMap_R == null)
      ExcelUtility.systemAttributeMap_R = new DoubleMap<int, int>(list.Count);
    ExcelUtility.systemFixMap = new Dictionary<int, string>(list.Count);
    ExcelUtility.systemFixMap_R = new Dictionary<int, string>(list.Count);
    for (int index = 0; index < list.Count; ++index)
    {
      SystemAttributeSht systemAttributeSht = list[index];
      int systemAttributeType = (int) systemAttributeSht.SystemAttributeType;
      int rsystemAttributeType = (int) systemAttributeSht.RSystemAttributeType;
      if (systemAttributeType != 0 && systemAttributeType != 67)
        ExcelUtility.systemAttributeMap.Add(systemAttributeType, (int) list[index].MapAttribute);
      if (rsystemAttributeType != 0 && rsystemAttributeType != 67)
        ExcelUtility.systemAttributeMap_R.Add(rsystemAttributeType, (int) list[index].MapAttribute);
      if (!systemAttributeSht.SystemAttributeFixType.StringIsNull())
        ExcelUtility.systemFixMap[systemAttributeType] = systemAttributeSht.SystemAttributeFixType;
      if (!systemAttributeSht.RSystemAttributeFixType.StringIsNull())
        ExcelUtility.systemFixMap_R[rsystemAttributeType] = systemAttributeSht.RSystemAttributeFixType;
    }
  }

  public static bool GetSystemWeaponElementAttr(
    WeaponSht weaponSht,
    int systemAttrType,
    out float elementFixedNum,
    out float fixedAllElementNum,
    out float oriElementNum,
    out float oriAllElementNum)
  {
    elementFixedNum = fixedAllElementNum = oriElementNum = oriAllElementNum = 0.0f;
    if (weaponSht == null)
      return false;
    bool isRSystemAttr;
    AttributeType attributeType = ExcelUtility.SystemAttr2AttrType(systemAttrType, out isRSystemAttr);
    if (!ElementFlagUtility.IsElementAttr(attributeType))
    {
      LogManager.LogError($"非元素属性不可获取, systemAttrType={systemAttrType}");
      return false;
    }
    Dictionary<int, Dictionary<int, float>> fixedDict = isRSystemAttr ? ExcelUtility.wpSystemElementFixedAttrDict_R : ExcelUtility.wpSystemElementFixedAttrDict;
    Dictionary<int, Dictionary<int, float>> attrDict = isRSystemAttr ? ExcelUtility.wpSystemElementAttrDict_R : ExcelUtility.wpSystemElementAttrDict;
    if (!fixedDict.ContainsKey(weaponSht.ID))
      ExcelUtility.WrapWeaponElementData(weaponSht);
    return ExcelUtility.TryGetElementValues(fixedDict, attrDict, weaponSht.ID, (int) attributeType, out elementFixedNum, out fixedAllElementNum, out oriElementNum, out oriAllElementNum);
  }

  private static bool TryGetElementValues(
    Dictionary<int, Dictionary<int, float>> fixedDict,
    Dictionary<int, Dictionary<int, float>> attrDict,
    int weaponId,
    int attributeType,
    out float elementFixedNum,
    out float fixedAllElementNum,
    out float oriElementNum,
    out float oriAllElementNum)
  {
    elementFixedNum = fixedAllElementNum = oriElementNum = oriAllElementNum = 0.0f;
    Dictionary<int, float> dictionary1;
    Dictionary<int, float> dictionary2;
    if (!fixedDict.TryGetValue(weaponId, out dictionary1) || !attrDict.TryGetValue(weaponId, out dictionary2) || dictionary1.Count == 0 || dictionary2.Count == 0)
      return false;
    dictionary1.TryGetValue(attributeType, out elementFixedNum);
    dictionary1.TryGetValue(-1, out fixedAllElementNum);
    dictionary2.TryGetValue(attributeType, out oriElementNum);
    dictionary2.TryGetValue(-1, out oriAllElementNum);
    return true;
  }

  private static void WrapWeaponElementData(WeaponSht weaponSht)
  {
    ExcelUtility.SetWeaponElementData(weaponSht, false);
    ExcelUtility.SetWeaponElementData(weaponSht, true);
  }

  private static void SetWeaponElementData(WeaponSht weaponSht, bool isR)
  {
    Dictionary<int, float> elementAttr = IDictionaryPool<int, float>.Get();
    int num1 = ElementFlagUtility.GetWeaponOriginalElementAttr(weaponSht, ref elementAttr) ? 1 : 0;
    Dictionary<int, Dictionary<int, float>> dictionary1 = isR ? ExcelUtility.wpSystemElementFixedAttrDict_R : ExcelUtility.wpSystemElementFixedAttrDict;
    Dictionary<int, Dictionary<int, float>> dictionary2 = isR ? ExcelUtility.wpSystemElementAttrDict_R : ExcelUtility.wpSystemElementAttrDict;
    if (num1 != 0)
    {
      float num2 = 0.0f;
      float num3 = 0.0f;
      Dictionary<int, float> dictionary3 = new Dictionary<int, float>();
      Dictionary<int, float> dictionary4 = new Dictionary<int, float>();
      dictionary1[weaponSht.ID] = dictionary3;
      dictionary2[weaponSht.ID] = dictionary4;
      foreach (KeyValuePair<int, float> keyValuePair in elementAttr)
      {
        SystemAttributeType systemAttribute = ExcelUtility.AttrType2SystemAttr(keyValuePair.Key, isR);
        float[] finalNum;
        int num4 = ExcelUtility.GetWeaponSystemAttributeFixed(weaponSht, systemAttribute, out finalNum) ? 1 : 0;
        float timeAddFormula = keyValuePair.Value;
        num3 += timeAddFormula;
        dictionary4[keyValuePair.Key] = timeAddFormula;
        if (num4 != 0 && finalNum.Length >= 2)
          timeAddFormula = FormulaCalculate.GetTimeAddFormula(timeAddFormula, finalNum[0], finalNum[1]);
        dictionary3[keyValuePair.Key] = timeAddFormula;
        num2 += timeAddFormula;
      }
      dictionary3[-1] = num2;
      dictionary4[-1] = num3;
    }
    else
    {
      dictionary1[weaponSht.ID] = (Dictionary<int, float>) null;
      dictionary2[weaponSht.ID] = (Dictionary<int, float>) null;
    }
    IDictionaryPool<int, float>.Release(elementAttr);
  }

  public static AttributeType SystemAttr2AttrType(int systemAttrType, out bool isRSystemAttr)
  {
    isRSystemAttr = false;
    ExcelUtility.InitSystemAttributeSht();
    if (ExcelUtility.systemAttributeMap.ContainsKey(systemAttrType))
      return (AttributeType) ExcelUtility.systemAttributeMap.GetValueByKey(systemAttrType);
    AttributeType valueByKey = (AttributeType) ExcelUtility.systemAttributeMap_R.GetValueByKey(systemAttrType);
    isRSystemAttr = valueByKey != 0;
    return valueByKey;
  }

  public static SystemAttributeType AttrType2SystemAttr(int atrType, bool isRSystemAttr)
  {
    ExcelUtility.InitSystemAttributeSht();
    return isRSystemAttr ? (SystemAttributeType) ExcelUtility.systemAttributeMap_R.GetKeyByValue(atrType) : (SystemAttributeType) ExcelUtility.systemAttributeMap.GetKeyByValue(atrType);
  }

  public static bool IsRSystemAttr(SystemAttributeType systemAttributeType)
  {
    return ExcelUtility.systemAttributeMap_R != null && ExcelUtility.systemAttributeMap_R.ContainsKey((int) systemAttributeType);
  }

  public static string SystemAttr2FixName(int systemAttrType, out bool isRSystemAttr)
  {
    isRSystemAttr = false;
    ExcelUtility.InitSystemAttributeSht();
    string str1;
    if (ExcelUtility.systemFixMap.TryGetValue(systemAttrType, out str1))
      return str1;
    string str2;
    if (!ExcelUtility.systemFixMap_R.TryGetValue(systemAttrType, out str2))
      return string.Empty;
    isRSystemAttr = true;
    return str2;
  }

  public static bool GetWeaponSystemFixedElement(
    int weaponID,
    bool isRSystem,
    out Dictionary<int, float> result)
  {
    result = (Dictionary<int, float>) null;
    Dictionary<int, Dictionary<int, float>> dictionary = isRSystem ? ExcelUtility.wpSystemElementFixedAttrDict_R : ExcelUtility.wpSystemElementFixedAttrDict;
    if (!dictionary.ContainsKey(weaponID))
    {
      WeaponSht weaponSht = Singleton<ExcelDataLoader>.instance.Get<WeaponSht>(weaponID);
      if (weaponSht == null)
        return false;
      ExcelUtility.WrapWeaponElementData(weaponSht);
    }
    return dictionary.TryGetValue(weaponID, out result);
  }

  public static bool GetWeaponSystemElement(
    int weaponID,
    bool isRSystem,
    out Dictionary<int, float> result)
  {
    result = (Dictionary<int, float>) null;
    Dictionary<int, Dictionary<int, float>> dictionary = isRSystem ? ExcelUtility.wpSystemElementAttrDict_R : ExcelUtility.wpSystemElementAttrDict;
    if (!dictionary.ContainsKey(weaponID))
    {
      WeaponSht weaponSht = Singleton<ExcelDataLoader>.instance.Get<WeaponSht>(weaponID);
      if (weaponSht == null)
        return false;
      ExcelUtility.WrapWeaponElementData(weaponSht);
    }
    return dictionary.TryGetValue(weaponID, out result);
  }

  public static void ReleaseWeaponExcelCache()
  {
    ExcelUtility.systemAttributeMap?.Clear();
    ExcelUtility.systemAttributeMap_R?.Clear();
    ExcelUtility.systemFixMap?.Clear();
    ExcelUtility.systemFixMap_R?.Clear();
    ExcelUtility.wpSystemElementFixedAttrDict?.Clear();
    ExcelUtility.wpSystemElementAttrDict?.Clear();
    ExcelUtility.weaponAttrCache?.Clear();
  }

  public class ValueShtCache : TimerCacheBase
  {
    private Dictionary<string, float> floatDict;
    private Dictionary<string, float[]> floatArrayDict;
    private static readonly float TimeOutMinutes = 8f;

    public static ExcelUtility.ValueShtCache Create(
      Dictionary<string, float> dict1,
      Dictionary<string, float[]> dict2)
    {
      ExcelUtility.ValueShtCache valueShtCache = new ExcelUtility.ValueShtCache();
      valueShtCache.floatDict = dict1;
      valueShtCache.floatArrayDict = dict2;
      valueShtCache.MaxWaitMinutes = ExcelUtility.ValueShtCache.TimeOutMinutes;
      valueShtCache.UpdateAccessTime();
      return valueShtCache;
    }

    public bool GetFloatVal(string key, out float num) => this.floatDict.TryGetValue(key, out num);

    public bool GetArrayVal(string key, out float[] array)
    {
      int num = this.floatArrayDict.TryGetValue(key, out array) ? 1 : 0;
      this.UpdateAccessTime();
      return num != 0;
    }

    public override void Release()
    {
      if (this.floatDict != null)
      {
        this.floatDict.Clear();
        this.floatDict = (Dictionary<string, float>) null;
      }
      if (this.floatArrayDict == null)
        return;
      this.floatArrayDict.Clear();
      this.floatArrayDict = (Dictionary<string, float[]>) null;
    }
  }
}
