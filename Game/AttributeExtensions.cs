// Decompiled with JetBrains decompiler
// Type: AttributeExtensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TPS.DesData;
using TPS.RunTime;
using TPS.Utility;
using TPSData;
using UnityEngine;

#nullable disable
public static class AttributeExtensions
{
  private static readonly Dictionary<int, Dictionary<AttributeType, float>> AllDroneShtData = new Dictionary<int, Dictionary<AttributeType, float>>();
  private static readonly Dictionary<int, Dictionary<AttributeType, float>> RankAttributeData = new Dictionary<int, Dictionary<AttributeType, float>>();
  private static readonly Dictionary<AttributeType, AttributeIconSht> AttrIconShtData = new Dictionary<AttributeType, AttributeIconSht>();
  private static readonly Dictionary<SystemAttributeType, AttributeIconSht> SystemAttrIconShtData = new Dictionary<SystemAttributeType, AttributeIconSht>();

  public static float GetCharacterAttr(this CharacterSht chara, AttributeType attrType)
  {
    if (chara == null)
      return 0.0f;
    float num;
    ExcelUtility.GetCharaAttrNum(chara.ID, (int) attrType, out num);
    return num;
  }

  public static AttributeIconSht GetAttriIconByType(this AttributeType attributeType)
  {
    if (AttributeExtensions.AttrIconShtData.Count <= 0)
    {
      List<AttributeIconSht> list = Singleton<ExcelDataLoader>.GetInstance().GetList<AttributeIconSht>();
      if (!LinqExtensions.IsNullOrEmpty<AttributeIconSht>((IList<AttributeIconSht>) list))
      {
        foreach (AttributeIconSht attributeIconSht in list)
          AttributeExtensions.AttrIconShtData[attributeIconSht.AttributeName] = attributeIconSht;
      }
    }
    AttributeIconSht attributeIconSht1;
    return AttributeExtensions.AttrIconShtData.TryGetValue(attributeType, out attributeIconSht1) ? attributeIconSht1 : (AttributeIconSht) null;
  }

  public static AttributeIconSht GetSystemAttrIconByType(this SystemAttributeType attributeType)
  {
    if (AttributeExtensions.SystemAttrIconShtData.Count <= 0)
    {
      List<AttributeIconSht> list = Singleton<ExcelDataLoader>.GetInstance().GetList<AttributeIconSht>();
      if (!LinqExtensions.IsNullOrEmpty<AttributeIconSht>((IList<AttributeIconSht>) list))
      {
        foreach (AttributeIconSht attributeIconSht in list)
        {
          if (attributeIconSht.SystemAttributeName != SystemAttributeType.Null)
            AttributeExtensions.SystemAttrIconShtData[attributeIconSht.SystemAttributeName] = attributeIconSht;
        }
      }
    }
    AttributeIconSht attributeIconSht1;
    return AttributeExtensions.SystemAttrIconShtData.TryGetValue(attributeType, out attributeIconSht1) ? attributeIconSht1 : (AttributeIconSht) null;
  }

  public static bool GetFrameShtAttr(
    this FrameSht frameSht,
    AttributeType attrType,
    out float frameBase)
  {
    frameBase = 0.0f;
    return frameSht != null && ExcelUtility.GetFrameAttrNum(frameSht.ID, (int) attrType, out frameBase);
  }

  public static float GetFrameUpAttr(this FrameSht frameSht, int rank, AttributeType attrType)
  {
    rank = Mathf.Max(1, rank);
    AttributeType[] upAttribute = frameSht.UpAttribute;
    float[] frameRankAttr = ExcelUtility.GetFrameRankAttr(rank);
    if (!LinqExtensions.IsNullOrEmpty<float>((IList<float>) frameRankAttr) && !LinqExtensions.IsNullOrEmpty<AttributeType>((IList<AttributeType>) upAttribute) && ((IEnumerable<AttributeType>) upAttribute).Contains<AttributeType>(attrType))
    {
      for (int index = 0; index < upAttribute.Length; ++index)
      {
        if (upAttribute[index] == attrType && index < frameRankAttr.Length)
          return frameRankAttr[index];
      }
    }
    return 0.0f;
  }

  public static float GetMechaUpAttr(this FrameSht frameSht, int rank, AttributeType attrType)
  {
    rank = Mathf.Max(1, rank);
    AttributeType[] upAttribute = frameSht.UpAttribute;
    float[] mechaRankAttr = ExcelUtility.GetMechaRankAttr(rank);
    if (!LinqExtensions.IsNullOrEmpty<float>((IList<float>) mechaRankAttr) && !LinqExtensions.IsNullOrEmpty<AttributeType>((IList<AttributeType>) upAttribute) && ((IEnumerable<AttributeType>) upAttribute).Contains<AttributeType>(attrType))
    {
      for (int index = 0; index < upAttribute.Length; ++index)
      {
        if (upAttribute[index] == attrType && index < mechaRankAttr.Length)
          return mechaRankAttr[index];
      }
    }
    return 0.0f;
  }

  public static float GetPetUpAttr(this PetSht petSht, int rank, AttributeType attrType)
  {
    rank = Mathf.Max(1, rank);
    AttributeType[] array = new AttributeType[4]
    {
      AttributeType.MaxHp,
      AttributeType.Armor,
      AttributeType.MaxEnergy,
      AttributeType.MaxShd
    };
    float[] petRankAttr = ExcelUtility.GetPetRankAttr(rank);
    if (petRankAttr == null || petRankAttr.Length == 0)
      return 0.0f;
    int index = Array.IndexOf<AttributeType>(array, attrType);
    return index >= 0 && index < petRankAttr.Length ? petRankAttr[index] : 0.0f;
  }

  public static int GetWeaponMaskElementFlag(this WeaponSht weapon) => 0;

  public static bool GetWeaponAttr(this WeaponSht weapon, AttributeType attrType, out float num)
  {
    num = 0.0f;
    return weapon != null && ExcelUtility.GetWeaponAttrNum(weapon.ID, (int) attrType, out num);
  }

  public static float GetRankAttribute(this RankAttributeSht rankSht, AttributeType attributeType)
  {
    Dictionary<AttributeType, float> dictionary1;
    if (AttributeExtensions.RankAttributeData.TryGetValue(rankSht.ID, out dictionary1))
    {
      float num;
      return !dictionary1.TryGetValue(attributeType, out num) ? 0.0f : num;
    }
    Dictionary<AttributeType, float> dictionary2 = new Dictionary<AttributeType, float>();
    if (rankSht.Attribute.Length != rankSht.Value.Length)
      LogManager.LogError($"@策划 RankAttributeSht ID={rankSht.ID} Attribute Length !=Value Length ");
    for (int index1 = 0; index1 < rankSht.Attribute.Length; ++index1)
    {
      int index2 = Util.ClamArrayIndex(index1, rankSht.Value.Length);
      dictionary2[rankSht.Attribute[index1]] = rankSht.Value[index2];
    }
    AttributeExtensions.RankAttributeData[rankSht.ID] = dictionary2;
    float num1;
    return !dictionary2.TryGetValue(attributeType, out num1) ? 0.0f : num1;
  }

  public static float GetDroneAttr(this AlliedLevelSht alliedLevelSht, AttributeType attrType)
  {
    if (alliedLevelSht != null)
    {
      Dictionary<AttributeType, float> dictionary1;
      if (AttributeExtensions.AllDroneShtData.TryGetValue(alliedLevelSht.ID, out dictionary1))
      {
        float num;
        return dictionary1.TryGetValue(attrType, out num) ? num : 0.0f;
      }
      PropertyInfo[] properties = alliedLevelSht.GetType().GetProperties();
      if (properties.Length != 0)
      {
        Dictionary<AttributeType, float> dictionary2 = new Dictionary<AttributeType, float>();
        for (int index = 0; index < properties.Length; ++index)
        {
          AttributeType attrType1;
          if (AttributeTypeUtility.GetAttributeTypeByString(properties[index].Name, out attrType1))
          {
            float single = Convert.ToSingle(properties[index].GetValue((object) alliedLevelSht));
            dictionary2.Add(attrType1, single);
          }
        }
        AttributeExtensions.AllDroneShtData.Add(alliedLevelSht.ID, dictionary2);
        float num;
        return dictionary2.TryGetValue(attrType, out num) ? num : 0.0f;
      }
    }
    return 0.0f;
  }

  public static void GetBuffAddAttr(this BuffSht buffSht, Dictionary<int, float> dict, int buffLv = 1)
  {
    dict.Clear();
    if (buffSht?.AttributeType == null || buffSht.ModifyAttributeAdd == null)
      return;
    for (int index = 0; index < buffSht.AttributeType.Length && buffSht.ModifyAttributeAdd.Length > index; ++index)
    {
      int key = (int) buffSht.AttributeType[index];
      float num = buffSht.ModifyAttributeAdd[index];
      if ((double) num != 0.0 && !dict.TryAdd(key, num))
        dict[key] += num;
    }
    if (buffLv <= 1 || dict.Count <= 0)
      return;
    foreach (int key in new List<int>((IEnumerable<int>) dict.Keys))
      dict[key] *= (float) buffLv;
  }

  public static Dictionary<int, float> GetBuffAddAttr(this BuffSht buffSht, int buffLv = 1)
  {
    Dictionary<int, float> dict = new Dictionary<int, float>();
    buffSht.GetBuffAddAttr(dict, buffLv);
    return dict;
  }

  public static void GetBuffMultAttr(this BuffSht buffSht, Dictionary<int, float> dict, int buffLv = 1)
  {
    dict.Clear();
    if (buffSht?.AttributeType == null || buffSht.ModifyAttributeMult == null)
      return;
    for (int index = 0; index < buffSht.AttributeType.Length && buffSht.ModifyAttributeMult.Length > index; ++index)
    {
      int key = (int) buffSht.AttributeType[index];
      float num = buffSht.ModifyAttributeMult[index];
      if (num.Hundred() != 0)
      {
        if (dict.ContainsKey(key))
          dict[key] += num;
        else
          dict[key] = num;
      }
    }
    if (buffLv <= 1 || dict.Count <= 0)
      return;
    foreach (int key in new List<int>((IEnumerable<int>) dict.Keys))
      dict[key] *= (float) buffLv;
  }

  public static Dictionary<int, float> GetBuffMultAttr(this BuffSht buffSht, int buffLv = 1)
  {
    Dictionary<int, float> dict = new Dictionary<int, float>();
    buffSht.GetBuffMultAttr(dict, buffLv);
    return dict;
  }

  public static void GetModShtAttr(
    this ModSht modSht,
    int lv,
    ref Dictionary<int, Dictionary<System.Type, float>> modValDic)
  {
    Dictionary<int, (System.Type, float, string)> modTypeValue = ValueDesData.GetModTypeValue(modSht.ID, lv);
    if (modTypeValue == null || modTypeValue.Count <= 0)
      return;
    if (modValDic == null)
      modValDic = new Dictionary<int, Dictionary<System.Type, float>>();
    foreach (KeyValuePair<int, (System.Type, float, string)> keyValuePair in modTypeValue)
    {
      if (!ElementFlagUtility.IsElementAttr((AttributeType) keyValuePair.Key))
      {
        bool flag = typeof (ValueDesData.ModValueAddMultFormulate) == keyValuePair.Value.Item1;
        float num1 = flag ? 1f + keyValuePair.Value.Item2 : keyValuePair.Value.Item2;
        Dictionary<System.Type, float> dictionary;
        if (modValDic.TryGetValue(keyValuePair.Key, out dictionary))
        {
          float num2;
          if (dictionary.TryGetValue(keyValuePair.Value.Item1, out num2))
          {
            if (flag)
              num2 *= num1;
            else
              num2 += num1;
          }
          else
            num2 = num1;
          dictionary[keyValuePair.Value.Item1] = num2;
        }
        else
          modValDic[keyValuePair.Key] = new Dictionary<System.Type, float>()
          {
            {
              keyValuePair.Value.Item1,
              num1
            }
          };
      }
    }
    IDictionaryPool<int, (System.Type, float, string)>.Release(modTypeValue);
  }

  public static void GetModShtOnlyElementAttr(
    this ModSht modSht,
    int lv,
    ref Dictionary<int, Dictionary<System.Type, float>> modValDic)
  {
    Dictionary<int, (System.Type, float, string)> modTypeValue = ValueDesData.GetModTypeValue(modSht.ID, lv);
    if (modTypeValue == null || modTypeValue.Count <= 0)
      return;
    if (modValDic == null)
      modValDic = new Dictionary<int, Dictionary<System.Type, float>>();
    foreach (KeyValuePair<int, (System.Type, float, string)> keyValuePair in modTypeValue)
    {
      if (ElementFlagUtility.IsElementAttr((AttributeType) keyValuePair.Key))
      {
        bool flag = typeof (ValueDesData.ModValueAddMultFormulate) == keyValuePair.Value.Item1;
        float num1 = flag ? 1f + keyValuePair.Value.Item2 : keyValuePair.Value.Item2;
        Dictionary<System.Type, float> dictionary;
        if (modValDic.TryGetValue(keyValuePair.Key, out dictionary))
        {
          float num2;
          if (dictionary.TryGetValue(keyValuePair.Value.Item1, out num2))
          {
            if (flag)
              num2 *= num1;
            else
              num2 += num1;
          }
          else
            num2 = num1;
          dictionary[keyValuePair.Value.Item1] = num2;
        }
        else
          modValDic[keyValuePair.Key] = new Dictionary<System.Type, float>()
          {
            {
              keyValuePair.Value.Item1,
              num1
            }
          };
      }
    }
    IDictionaryPool<int, (System.Type, float, string)>.Release(modTypeValue);
  }

  public static bool GetWeaponModElementAttrWithLayer(
    this ModSht modSht,
    int layer,
    ref List<(AttributeType, float)> elementList,
    int maskElementFlag = 0)
  {
    Dictionary<int, (System.Type, float, string)> modTypeValue = ValueDesData.GetModTypeValue(modSht.ID, 1);
    if (modTypeValue == null || modTypeValue.Count <= 0)
      return false;
    Dictionary<int, float> dict = IDictionaryPool<int, float>.Get();
    foreach (KeyValuePair<int, (System.Type, float, string)> keyValuePair in modTypeValue)
    {
      if (ElementFlagUtility.IsElementAttr((AttributeType) keyValuePair.Key))
      {
        ElementFlag element = ElementFlagUtility.AttributeTypeToElement((AttributeType) keyValuePair.Key);
        if (element != ElementFlag.Null && (maskElementFlag == 0 || (element & (ElementFlag) maskElementFlag) == ElementFlag.Null))
        {
          float num;
          if (dict.TryGetValue(keyValuePair.Key, out num))
          {
            num += keyValuePair.Value.Item2;
            dict[keyValuePair.Key] = num;
          }
          else
            dict[keyValuePair.Key] = keyValuePair.Value.Item2;
        }
      }
    }
    int count = dict.Count;
    if (count > 0)
    {
      if (elementList == null)
        elementList = new List<(AttributeType, float)>();
      foreach (KeyValuePair<int, float> keyValuePair in dict)
      {
        for (int index = 0; index < layer; ++index)
          elementList.Add(((AttributeType) keyValuePair.Key, keyValuePair.Value));
      }
    }
    IDictionaryPool<int, float>.Release(dict);
    IDictionaryPool<int, (System.Type, float, string)>.Release(modTypeValue);
    return count > 0;
  }
}
