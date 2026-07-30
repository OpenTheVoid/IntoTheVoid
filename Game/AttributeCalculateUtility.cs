// Decompiled with JetBrains decompiler
// Type: AttributeCalculateUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.DesData;
using TPS.Lua;
using TPS.RunTime;
using TPSData;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
public class AttributeCalculateUtility
{
  private static List<(AttributeType, float)> elementList = new List<(AttributeType, float)>();
  private static readonly Dictionary<AfkTowerType, TechTreeBuffType[]> AfkTowerTypeToTechTreeBuffType = new Dictionary<AfkTowerType, TechTreeBuffType[]>()
  {
    {
      AfkTowerType.AfkTower1,
      new TechTreeBuffType[1]
      {
        TechTreeBuffType.AfkTowerType1AttributeUp
      }
    },
    {
      AfkTowerType.AfkTower2,
      new TechTreeBuffType[1]
      {
        TechTreeBuffType.AfkTowerType2AttributeUp
      }
    },
    {
      AfkTowerType.AfkTower3,
      new TechTreeBuffType[1]
      {
        TechTreeBuffType.AfkTowerType3AttributeUp
      }
    },
    {
      AfkTowerType.AfkTower4,
      new TechTreeBuffType[1]
      {
        TechTreeBuffType.AfkTowerType4AttributeUp
      }
    },
    {
      AfkTowerType.AfkTower5,
      new TechTreeBuffType[1]
      {
        TechTreeBuffType.AfkTowerType5AttributeUp
      }
    },
    {
      AfkTowerType.AfkTower6,
      new TechTreeBuffType[1]
      {
        TechTreeBuffType.AfkTowerType6AttributeUp
      }
    },
    {
      AfkTowerType.AfkTower7,
      new TechTreeBuffType[1]
      {
        TechTreeBuffType.AfkTowerType7AttributeUp
      }
    },
    {
      AfkTowerType.AfkTower8,
      new TechTreeBuffType[1]
      {
        TechTreeBuffType.AfkTowerType8AttributeUp
      }
    },
    {
      AfkTowerType.AfkTower9,
      new TechTreeBuffType[1]
      {
        TechTreeBuffType.AfkTowerType9AttributeUp
      }
    },
    {
      AfkTowerType.AfkTower10,
      new TechTreeBuffType[1]
      {
        TechTreeBuffType.AfkTowerType10AttributeUp
      }
    }
  };
  public static readonly Dictionary<int, List<TechTreeBuffType>> AlliedTreeTypeDict = new Dictionary<int, List<TechTreeBuffType>>()
  {
    {
      10,
      new List<TechTreeBuffType>()
      {
        TechTreeBuffType.BattlePassSupportTowerLastTime,
        TechTreeBuffType.BattleSupportTowerFirstCallCD,
        TechTreeBuffType.BattleSupportTowerSecondCallCD
      }
    },
    {
      9,
      new List<TechTreeBuffType>()
      {
        TechTreeBuffType.BattlePassSupportServantLastTime,
        TechTreeBuffType.BattleSupportServantFirstCallCD,
        TechTreeBuffType.BattleSupportServantSecondCallCD
      }
    }
  };
  public static readonly Dictionary<AttributeType, TechTreeBuffType> MechaSupportAttr2TechTreeType = new Dictionary<AttributeType, TechTreeBuffType>()
  {
    {
      AttributeType.BattleSupCoolDown,
      TechTreeBuffType.BattlePassSupportMechaLastTime
    },
    {
      AttributeType.BattleSupStartTime,
      TechTreeBuffType.BattleSupportMechaFirstCallCD
    },
    {
      AttributeType.BattleSupDuration,
      TechTreeBuffType.BattleSupportMechaSecondCallCD
    }
  };
  public static readonly Dictionary<AttributeType, TechTreeBuffType> TowerSupportAttr2TechTreeType = new Dictionary<AttributeType, TechTreeBuffType>()
  {
    {
      AttributeType.BattleSupCoolDown,
      TechTreeBuffType.BattlePassSupportTowerLastTime
    },
    {
      AttributeType.BattleSupStartTime,
      TechTreeBuffType.BattleSupportTowerFirstCallCD
    },
    {
      AttributeType.BattleSupDuration,
      TechTreeBuffType.BattleSupportTowerSecondCallCD
    }
  };
  public static readonly Dictionary<AttributeType, TechTreeBuffType> ServantSupportAttr2TechTreeType = new Dictionary<AttributeType, TechTreeBuffType>()
  {
    {
      AttributeType.BattleSupCoolDown,
      TechTreeBuffType.BattlePassSupportServantLastTime
    },
    {
      AttributeType.BattleSupStartTime,
      TechTreeBuffType.BattleSupportServantFirstCallCD
    },
    {
      AttributeType.BattleSupDuration,
      TechTreeBuffType.BattleSupportServantSecondCallCD
    }
  };
  public static readonly TechTreeBuffType[] MechaSupportTechTreeBuffTypes = new TechTreeBuffType[3]
  {
    TechTreeBuffType.BattlePassSupportMechaLastTime,
    TechTreeBuffType.BattleSupportMechaFirstCallCD,
    TechTreeBuffType.BattleSupportMechaSecondCallCD
  };

  public static void GetFrameWithWeaponDataByItemID(
    int frameItemID,
    int weaponItemID,
    out int frameID,
    out int weaponID)
  {
    frameID = weaponID = 0;
    if (weaponItemID > 0)
    {
      WeaponSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<WeaponSht>(weaponItemID);
      weaponID = shtByItemLinkId != null ? shtByItemLinkId.ID : 0;
    }
    FrameSht shtByItemLinkId1 = ExcelUtility.GetShtByItemLinkID<FrameSht>(frameItemID);
    frameID = shtByItemLinkId1 != null ? shtByItemLinkId1.ID : 0;
  }

  public static void AddModDesValue2Dict(
    int attrType,
    System.Type calType,
    float val,
    Dictionary<int, Dictionary<System.Type, float>> modValDic)
  {
    bool flag = typeof (ValueDesData.ModValueAddMultFormulate) == calType;
    float num1 = flag ? 1f + val : val;
    Dictionary<System.Type, float> dictionary;
    if (modValDic.TryGetValue(attrType, out dictionary))
    {
      float num2;
      float num3 = !dictionary.TryGetValue(calType, out num2) ? num1 : (!flag ? num2 + num1 : num2 * num1);
      dictionary[calType] = num3;
    }
    else
      modValDic[attrType] = new Dictionary<System.Type, float>()
      {
        {
          calType,
          num1
        }
      };
  }

  public static Dictionary<int, FrameAccessorySht> GetAccessory(FrameUISht frameUISht)
  {
    if (frameUISht == null)
      return (Dictionary<int, FrameAccessorySht>) null;
    if (frameUISht.NewAccessory == 0 || frameUISht.DefaultAccessory.IntArrayIsEmpty())
      return (Dictionary<int, FrameAccessorySht>) null;
    Dictionary<int, FrameAccessorySht> accessory = new Dictionary<int, FrameAccessorySht>();
    for (int index = 0; index < frameUISht.DefaultAccessory.Length; ++index)
    {
      int key1 = frameUISht.DefaultAccessory[index];
      FrameAccessorySht frameAccessorySht = Singleton<ExcelDataLoader>.instance.Get<FrameAccessorySht>(key1);
      if (frameAccessorySht == null)
      {
        LogManager.LogError($"Dont Find FrameAccessorySht id={key1}, frameUISht={frameUISht.ID}");
      }
      else
      {
        int key2 = key1 / 100 % 10;
        accessory[key2] = frameAccessorySht;
      }
    }
    return accessory;
  }

  public static float GetUnitBaseAttrByFrameItemID(int frameItemID, AttributeType attributeType)
  {
    CharacterSht shtByFrameItemId = AttributeCalculateUtility.GetCharacterShtByFrameItemID(frameItemID);
    return shtByFrameItemId == null ? 0.0f : (float) Math.Round((double) shtByFrameItemId.GetCharacterAttr(attributeType), 2);
  }

  public static CharacterSht GetCharacterShtByFrameItemID(int frameItemID)
  {
    FrameSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSht>(frameItemID);
    return shtByItemLinkId != null ? Singleton<ExcelDataLoader>.instance.Get<CharacterSht>(shtByItemLinkId.Character) : (CharacterSht) null;
  }

  public static bool GetWeaponBaseAttr(int weaponID, AttributeType attrType, out float attrNum)
  {
    attrNum = 0.0f;
    if (weaponID != 0)
    {
      WeaponSht weapon = Singleton<ExcelDataLoader>.instance.Get<WeaponSht>(weaponID);
      if (weapon != null)
      {
        int num = weapon.GetWeaponAttr(attrType, out attrNum) ? 1 : 0;
        attrNum = (float) Math.Round((double) attrNum, 2);
        return num != 0;
      }
    }
    return false;
  }

  public static bool GetFrameShtAttr(int frameID, AttributeType atrType, out float frameBase)
  {
    frameBase = 0.0f;
    if (frameID <= 0)
      return false;
    FrameSht frameSht = Singleton<ExcelDataLoader>.instance.Get<FrameSht>(frameID);
    return frameSht != null && frameSht.GetFrameShtAttr(atrType, out frameBase);
  }

  public static float GetFrameRankAttr(int frameID, int frameRank, AttributeType atrType)
  {
    if (frameID <= 0)
      return 0.0f;
    FrameSht frameSht = Singleton<ExcelDataLoader>.instance.Get<FrameSht>(frameID);
    return frameSht == null ? 0.0f : frameSht.GetFrameUpAttr(frameRank, atrType);
  }

  public static float GetMechaRankAttr(int frameID, int frameRank, AttributeType atrType)
  {
    if (frameID <= 0)
      return 0.0f;
    FrameSht frameSht = Singleton<ExcelDataLoader>.instance.Get<FrameSht>(frameID);
    return frameSht == null ? 0.0f : frameSht.GetMechaUpAttr(frameRank, atrType);
  }

  public static float GetPetRankAttr(int PetRank, AttributeType atrType)
  {
    PetSht petSht = Singleton<ExcelDataLoader>.instance.Get<PetSht>(88900001);
    return petSht == null ? 0.0f : petSht.GetPetUpAttr(PetRank, atrType);
  }

  public static PetItemData GetPetDataBySeqID(int seqID)
  {
    return GameEntry.Lua.GetGeneralItemData<PetItemData>(seqID, ItemType.Pet) ?? (PetItemData) null;
  }

  public static float CalculateFinalOutAttributeNum(
    AttributeType attrType,
    float charaBase,
    float weaponBase,
    float frameBase,
    float modMult,
    float modAdd,
    float modAddMult,
    int weaponID)
  {
    float finalOut = FormulaCalculate.GetFinalOut(charaBase, weaponBase, frameBase, modMult, modAdd, modAddMult, 0.0f);
    AttributeCalculateUtility.LimitFinalOutAttr(attrType, weaponID, ref finalOut);
    return AttributeCalculateUtility.ConstraintAttributeNum(attrType, finalOut);
  }

  private static void LimitFinalOutAttr(
    AttributeType attributeType,
    int weaponID,
    ref float finalValue)
  {
    if (attributeType <= AttributeType.CrosshairRange)
    {
      if (attributeType <= AttributeType.Armor)
      {
        if (attributeType <= AttributeType.MaxShd)
        {
          if (attributeType != AttributeType.MaxHp && attributeType != AttributeType.MaxShd)
            goto label_18;
        }
        else if ((uint) (attributeType - 8) > 1U && attributeType != AttributeType.DefFix && attributeType != AttributeType.Armor)
          goto label_18;
      }
      else if (attributeType <= AttributeType.FrameExtraAttachFix)
      {
        if (attributeType != AttributeType.AtkSpd && attributeType != AttributeType.MaxEnergy && (uint) (attributeType - 88) > 1U)
          goto label_18;
      }
      else if (attributeType != AttributeType.SkillRDmg && attributeType != AttributeType.Pierce && attributeType != AttributeType.CrosshairRange)
        goto label_18;
    }
    else if (attributeType <= AttributeType.Shrapnel)
    {
      if (attributeType <= AttributeType.SkillRCost)
      {
        if (attributeType != AttributeType.ReloadTime)
        {
          switch (attributeType - 240 /*0xF0*/)
          {
            case AttributeType.Null:
            case AttributeType.CurShd:
            case AttributeType.Attack:
            case AttributeType.MoveSpd:
            case AttributeType.Crit:
              break;
            default:
              goto label_18;
          }
        }
      }
      else if (attributeType != AttributeType.AimAssistAngle && (uint) (attributeType - 267) > 2U && attributeType != AttributeType.Shrapnel)
        goto label_18;
    }
    else if (attributeType <= AttributeType.WeaponElementFlagDmgFix)
    {
      if ((uint) (attributeType - 302) > 4U && attributeType != AttributeType.DotDuration && attributeType != AttributeType.WeaponElementFlagDmgFix)
        goto label_18;
    }
    else if (attributeType != AttributeType.DmgIncrease && attributeType != AttributeType.FrameTriggerRate && (uint) (attributeType - 445) > 1U)
      goto label_18;
    finalValue = Mathf.Max(finalValue, 0.0f);
    return;
label_18:
    if (attributeType != AttributeType.MaxAmmo && attributeType != AttributeType.CurAmmo || weaponID <= 0)
      return;
    WeaponSht weaponSht = Singleton<ExcelDataLoader>.instance.Get<WeaponSht>(weaponID);
    if (weaponSht == null)
      return;
    finalValue = Mathf.Min(finalValue, (float) weaponSht.AmmoLimit);
    finalValue = attributeType == AttributeType.MaxAmmo ? Mathf.Max((float) weaponSht.MinAmmo, finalValue) : finalValue;
  }

  public static float ConstraintAttributeNum(AttributeType attribute, float num)
  {
    float num1;
    switch (attribute)
    {
      case AttributeType.MaxHp:
        num1 = Utility.Round(num);
        break;
      case AttributeType.CurHp:
        num1 = Utility.Round(num);
        break;
      case AttributeType.Gold:
        num1 = Utility.Round(num);
        break;
      case AttributeType.MaxEnergy:
        num1 = Utility.Round(num);
        break;
      case AttributeType.CDReduce:
        num1 = math.max(num, 0.1f);
        break;
      case AttributeType.CurEnergy:
        num1 = Utility.Round(num);
        break;
      case AttributeType.CurAmmo:
        num1 = Utility.Round(num);
        break;
      case AttributeType.MaxAmmo:
        num1 = Utility.Round(num);
        break;
      case AttributeType.SkillRCost:
        num1 = math.max(num, 0.25f);
        break;
      default:
        num1 = Utility.Round(num, 2);
        break;
    }
    return num1;
  }

  public static FrameSuitSht GetUnitSkinPrefabByFrameItemID(int itemFrameLinkID)
  {
    FrameSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSht>(itemFrameLinkID);
    if (shtByItemLinkId != null)
      return ExcelUtility.GetShtByItemLinkID<FrameSuitSht>(shtByItemLinkId.DefaultSuit);
    LogManager.LogError($"cant find frameSht id={itemFrameLinkID}");
    return (FrameSuitSht) null;
  }

  public static FrameSuitSht GetUnitSkinPrefabBySuitID(int itemSuitLinkID)
  {
    FrameSuitSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSuitSht>(itemSuitLinkID);
    if (shtByItemLinkId != null)
      return shtByItemLinkId;
    LogManager.LogError($"cant find suitSht id={itemSuitLinkID}");
    return (FrameSuitSht) null;
  }

  public static void GetModByItemData(ItemData itemData, ref List<Tuple<ModSht, int>> modList)
  {
    ModGroupData modGroupData;
    if (itemData == null || itemData.LoadModInfoGroup == null || !itemData.LoadModInfoGroup.TryGetValue(itemData.ActiveGroupID, out modGroupData) || modGroupData.LoadModInfo.Count <= 0)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in (IEnumerable<KeyValuePair<int, int>>) modGroupData.LoadModInfo.OrderBy<KeyValuePair<int, int>, int>((Func<KeyValuePair<int, int>, int>) (kv => kv.Key)))
    {
      ItemData bagItemData = GameEntry.Lua.GetBagItemData(keyValuePair.Value, ItemType.Mod);
      if (bagItemData != null)
      {
        int itemId = bagItemData.ItemID;
        int levelLv = bagItemData.LevelLv;
        ModSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<ModSht>(itemId);
        if (shtByItemLinkId != null)
          modList.Add(new Tuple<ModSht, int>(shtByItemLinkId, levelLv));
        IList<int> modBuffId = bagItemData.ModBuffID;
        if (!LinqExtensions.IsNullOrEmpty<int>(modBuffId))
        {
          foreach (int key in (IEnumerable<int>) modBuffId)
          {
            if (key > 0)
            {
              ModSht modSht = Singleton<ExcelDataLoader>.instance.Get<ModSht>(key);
              if (modSht == null)
                LogManager.LogError($"@策划 没有发现ID={key} 的 ModSht");
              else
                modList.Add(new Tuple<ModSht, int>(modSht, 1));
            }
          }
        }
      }
    }
  }

  public static void GetWeaponBrandMod(
    ItemData weaponData,
    out Dictionary<int, Dictionary<System.Type, float>> brandModDict)
  {
    brandModDict = (Dictionary<int, Dictionary<System.Type, float>>) null;
    if (weaponData == null)
      return;
    WeaponSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<WeaponSht>(weaponData.ItemID);
    if (shtByItemLinkId == null)
      return;
    Dictionary<int, int> slotByAttachment = weaponData.SlotByAttachment;
    if (slotByAttachment == null || slotByAttachment.Count == 0)
      return;
    int weaponBrand = (int) shtByItemLinkId.WeaponBrand;
    if (weaponBrand <= 0 || weaponBrand >= 10)
      return;
    WeaponBrandPointSht weaponBrandPointSht = Singleton<ExcelDataLoader>.instance.Get<WeaponBrandPointSht>(weaponBrand);
    if (weaponBrandPointSht == null)
    {
      LogManager.LogError($"Dont Find WeaponBrandPointSht By BrandID={weaponBrand}");
    }
    else
    {
      brandModDict = new Dictionary<int, Dictionary<System.Type, float>>();
      foreach (KeyValuePair<int, int> keyValuePair in slotByAttachment)
      {
        int attrType = keyValuePair.Value;
        AttributeType[] point;
        ModValueMultApply[] modValueMultApply;
        float[] pointVal;
        if (attrType > 0 && attrType < 449 && weaponBrandPointSht.GetWeaponBrandByIndex(keyValuePair.Key, out point, out modValueMultApply, out pointVal))
        {
          int index1 = -1;
          for (int index2 = 0; index2 < point.Length; ++index2)
          {
            if (point[index2] == (AttributeType) attrType)
            {
              index1 = index2;
              break;
            }
          }
          if (index1 < 0)
          {
            LogManager.LogError($"Dont Find WeaponBrandPointSht By BrandID={weaponBrand} Attribute={attrType}");
          }
          else
          {
            ValueDesData.IDesCalculate weaponBrandPontData = ValueDesData.CalculateWeaponBrandPontData(modValueMultApply[index1], pointVal[index1]);
            if (weaponBrandPontData != null)
            {
              float num = weaponBrandPontData.CalculateNum();
              if ((double) num != 0.0)
                AttributeCalculateUtility.AddModDesValue2Dict(attrType, weaponBrandPontData.GetType(), num, brandModDict);
            }
          }
        }
      }
    }
  }

  public static void GetLevelAddMod(
    ItemData frameData,
    ItemData weaponData,
    ref List<Tuple<ModSht, int>> modList)
  {
    List<int> result = new List<int>();
    Singleton<LevelManager>.instance.levelAlertInfoData?.GetCharacterAlertMods(frameData != null ? frameData.ItemID : 0, weaponData != null ? weaponData.ItemID : 0, ref result);
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
      result = Singleton<RoomManagerDemo>.instance.alertLevelMods;
    if (result == null || result.Count == 0)
      return;
    for (int index = 0; index < result.Count; ++index)
    {
      ModSht modSht = Singleton<ExcelDataLoader>.instance.Get<ModSht>(result[index]);
      if (modSht != null)
        modList.Add(new Tuple<ModSht, int>(modSht, 1));
    }
  }

  public static List<(AttributeType, float)> GetWeaponElementAttr(ItemData weaponItemData)
  {
    AttributeCalculateUtility.elementList.Clear();
    ModGroupData modGroupData;
    if (weaponItemData == null || weaponItemData.LoadModInfoGroup == null || !weaponItemData.LoadModInfoGroup.TryGetValue(weaponItemData.ActiveGroupID, out modGroupData) || modGroupData.LoadModInfo.Count <= 0)
      return AttributeCalculateUtility.elementList;
    WeaponSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<WeaponSht>(weaponItemData.ItemID);
    if (shtByItemLinkId == null)
    {
      LogManager.LogError($"Dont Find WeaponSht itemID={weaponItemData.ItemID},seqID={weaponItemData.SeqID}");
      return AttributeCalculateUtility.elementList;
    }
    int weaponMaskElementFlag = shtByItemLinkId.GetWeaponMaskElementFlag();
    IOrderedEnumerable<KeyValuePair<int, int>> orderedEnumerable = modGroupData.LoadModInfo.OrderBy<KeyValuePair<int, int>, int>((Func<KeyValuePair<int, int>, int>) (kv => kv.Key));
    bool flag1 = false;
    foreach (KeyValuePair<int, int> keyValuePair in (IEnumerable<KeyValuePair<int, int>>) orderedEnumerable)
    {
      int num1 = keyValuePair.Value;
      bool flag2 = AttributeCalculateUtility.GetWeaponModElementAttr(num1, weaponMaskElementFlag, ref AttributeCalculateUtility.elementList);
      if (!flag2 && !flag1)
        flag2 = flag1 = AttributeCalculateUtility.GetModRivenElementAttr(shtByItemLinkId.ID, num1, weaponMaskElementFlag, ref AttributeCalculateUtility.elementList);
      int num2 = flag2 ? 1 : 0;
    }
    return AttributeCalculateUtility.elementList;
  }

  public static List<(AttributeType, float)> GetFreamElementAttr(ItemData weaponItemData)
  {
    AttributeCalculateUtility.elementList.Clear();
    ModGroupData modGroupData;
    if (weaponItemData == null || weaponItemData.LoadModInfoGroup == null || !weaponItemData.LoadModInfoGroup.TryGetValue(weaponItemData.ActiveGroupID, out modGroupData) || modGroupData.LoadModInfo.Count <= 0)
      return AttributeCalculateUtility.elementList;
    foreach (KeyValuePair<int, int> keyValuePair in (IEnumerable<KeyValuePair<int, int>>) modGroupData.LoadModInfo.OrderBy<KeyValuePair<int, int>, int>((Func<KeyValuePair<int, int>, int>) (kv => kv.Key)))
      AttributeCalculateUtility.GetWeaponModElementAttr(keyValuePair.Value, 0, ref AttributeCalculateUtility.elementList);
    return AttributeCalculateUtility.elementList;
  }

  public static bool GetWeaponModMultNum(
    ItemData weaponData,
    List<AttributeType> attributes,
    ref Dictionary<int, float> resultDict)
  {
    if (LinqExtensions.IsNullOrEmpty<AttributeType>((IList<AttributeType>) attributes))
      return false;
    if (ExcelUtility.GetShtByItemLinkID<WeaponSht>(weaponData.ItemID) == null)
    {
      LogManager.LogError($"Dont Find WeaponSht By ItemID={weaponData.ItemID}");
      return false;
    }
    if (resultDict == null)
      resultDict = new Dictionary<int, float>(attributes.Count);
    Dictionary<int, Dictionary<System.Type, float>> modValDic = IDictionaryPool<int, Dictionary<System.Type, float>>.Get();
    List<Tuple<ModSht, int>> modList = IPool<Tuple<ModSht, int>>.Get();
    AttributeCalculateUtility.GetModByItemData(weaponData, ref modList);
    AttributeCalculateUtility.GetModAttrExceptElement(modList, ref modValDic);
    var result = IDictionaryPool<int, (System.Type, float)>.Get();
    AttributeCalculateUtility.GetWeaponRivenAttr(weaponData, ref result);
    if (modValDic.Count > 0 || result.Count > 0)
    {
      for (int index = 0; index < attributes.Count; ++index)
      {
        int attribute = (int) attributes[index];
        resultDict[attribute] = 0.0f;
        float num1 = 0.0f;
        Dictionary<System.Type, float> dictionary;
        if (modValDic.TryGetValue(attribute, out dictionary))
        {
          float num2;
          dictionary.TryGetValue(typeof (ValueDesData.ModValueMultFormulate), out num2);
          num1 = num2;
        }
        (System.Type, float) valueTuple;
        if (result.TryGetValue(attribute, out valueTuple) && valueTuple.Item1 == typeof (ValueDesData.ModValueMultFormulate))
          num1 += valueTuple.Item2;
        resultDict[attribute] = num1;
      }
    }
    IDictionaryPool<int, (System.Type, float)>.Release(result);
    IPool<Tuple<ModSht, int>>.Release(modList);
    IDictionaryPool<int, Dictionary<System.Type, float>>.Release(modValDic);
    return true;
  }

  public static bool GetFrameModMultNum(
    ItemData frameData,
    List<AttributeType> attributes,
    ref Dictionary<int, float> resultDict)
  {
    if (LinqExtensions.IsNullOrEmpty<AttributeType>((IList<AttributeType>) attributes))
      return false;
    if (resultDict == null)
      resultDict = new Dictionary<int, float>(attributes.Count);
    Dictionary<int, Dictionary<System.Type, float>> modValDic = IDictionaryPool<int, Dictionary<System.Type, float>>.Get();
    List<Tuple<ModSht, int>> modList = IPool<Tuple<ModSht, int>>.Get();
    AttributeCalculateUtility.GetModByItemData(frameData, ref modList);
    AttributeCalculateUtility.GetModAttrExceptElement(modList, ref modValDic);
    var result = IDictionaryPool<int, (System.Type, float)>.Get();
    AttributeCalculateUtility.GetFrameRivenAttr(frameData, ref result);
    if (modValDic.Count > 0 || result.Count > 0)
    {
      for (int index = 0; index < attributes.Count; ++index)
      {
        int attribute = (int) attributes[index];
        resultDict[attribute] = 0.0f;
        float num1 = 0.0f;
        Dictionary<System.Type, float> dictionary;
        if (modValDic.TryGetValue(attribute, out dictionary))
        {
          float num2;
          dictionary.TryGetValue(typeof (ValueDesData.ModValueMultFormulate), out num2);
          num1 = num2;
        }
        (System.Type, float) valueTuple;
        if (result.TryGetValue(attribute, out valueTuple) && valueTuple.Item1 == typeof (ValueDesData.ModValueMultFormulate))
          num1 += valueTuple.Item2;
        resultDict[attribute] = num1;
      }
    }
    IDictionaryPool<int, (System.Type, float)>.Release(result);
    IPool<Tuple<ModSht, int>>.Release(modList);
    IDictionaryPool<int, Dictionary<System.Type, float>>.Release(modValDic);
    return true;
  }

  private static bool GetWeaponModElementAttr(
    int seqID,
    int maskElementType,
    ref List<(AttributeType, float)> eleList)
  {
    ItemData bagItemData = GameEntry.Lua.GetBagItemData(seqID, ItemType.Mod);
    if (bagItemData == null)
      return false;
    int itemId = bagItemData.ItemID;
    int levelLv = bagItemData.LevelLv;
    ModSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<ModSht>(itemId);
    return shtByItemLinkId == null || shtByItemLinkId.GetWeaponModElementAttrWithLayer(levelLv, ref eleList, maskElementType);
  }

  private static bool GetModRivenElementAttr(
    int weaponID,
    int modSeqID,
    int maskElementFlag,
    ref List<(AttributeType, float)> eleList)
  {
    ItemData bagItemData = GameEntry.Lua.GetBagItemData(modSeqID, ItemType.RivenMod);
    if (bagItemData == null || LinqExtensions.IsNullOrEmpty<RivenAttribute>((IList<RivenAttribute>) bagItemData.CurrentAttributes))
      return false;
    WeaponSht weaponSht = Singleton<ExcelDataLoader>.instance.Get<WeaponSht>(weaponID);
    if (weaponSht == null)
      return false;
    if (eleList == null)
      eleList = new List<(AttributeType, float)>();
    if (!AttributeCalculateUtility.SortRivenAttr(bagItemData))
      return true;
    List<RivenAttribute> currentAttributes = bagItemData.CurrentAttributes;
    float tendencyFix = weaponSht.TendencyFix;
    for (int index = 0; index < currentAttributes.Count; ++index)
    {
      RivenModAttributeSht rivenModAttributeSht = Singleton<ExcelDataLoader>.instance.Get<RivenModAttributeSht>(currentAttributes[index].AttrIconID);
      if (rivenModAttributeSht != null && !LinqExtensions.IsNullOrEmpty<ModValueMultApply>((IList<ModValueMultApply>) rivenModAttributeSht.ModValueMultApply))
      {
        ElementFlag element = ElementFlagUtility.AttributeTypeToElement(rivenModAttributeSht.AttributeName);
        if (element != ElementFlag.Null && (element & (ElementFlag) maskElementFlag) == ElementFlag.Null)
        {
          float num = currentAttributes[index].AttrValue * tendencyFix * (float) bagItemData.LevelLv;
          eleList.Add((rivenModAttributeSht.AttributeName, num));
        }
      }
      else
        break;
    }
    return true;
  }

  public static void GetModAttrExceptElement(
    List<Tuple<ModSht, int>> allMods,
    ref Dictionary<int, Dictionary<System.Type, float>> modValDic)
  {
    if (LinqExtensions.IsNullOrEmpty<Tuple<ModSht, int>>((IList<Tuple<ModSht, int>>) allMods))
      return;
    foreach (Tuple<ModSht, int> allMod in allMods)
      allMod.Item1.GetModShtAttr(allMod.Item2, ref modValDic);
  }

  public static bool GetCharacterSingleElementFlagAttr(
    ItemData weaponData,
    int weaponID,
    int attributeType,
    out float finalNum,
    float dmgFix)
  {
    finalNum = 0.0f;
    Dictionary<int, float> elementAttrDict = IDictionaryPool<int, float>.Get();
    AttributeCalculateUtility.GetCharacterElementFlagAttr(weaponData, weaponID, ref elementAttrDict, dmgFix);
    // ISSUE: explicit non-virtual call
    int num = elementAttrDict != null ? ((elementAttrDict.TryGetValue(attributeType, out finalNum)) ? 1 : 0) : 0;
    IDictionaryPool<int, float>.Release(elementAttrDict);
    return num != 0;
  }

  public static bool GetCharacterElementFlagAttr(
    ItemData weaponData,
    int weaponID,
    ref Dictionary<int, float> elementAttrDict,
    float dmgFix)
  {
    WeaponSht weaponSht = Singleton<ExcelDataLoader>.instance.Get<WeaponSht>(weaponID);
    if (weaponSht == null)
      return false;
    List<(AttributeType, float)> weaponElementAttr = AttributeCalculateUtility.GetWeaponElementAttr(weaponData);
    ElementFlagUtility.WeaponElementAttrCombine(weaponSht, dmgFix, weaponElementAttr, ref elementAttrDict);
    return elementAttrDict != null && elementAttrDict.Count >= 0;
  }

  public static bool GetTowerElementFlagAttr(
    ItemData weaponData,
    AlliedLevelSht alliedLevelSht,
    ref Dictionary<int, float> elementAttrDict,
    float dmgFix)
  {
    if (alliedLevelSht == null)
      return false;
    List<(AttributeType, float)> freamElementAttr = AttributeCalculateUtility.GetFreamElementAttr(weaponData);
    ElementFlagUtility.ToweElementAttrCombine(alliedLevelSht, dmgFix, freamElementAttr, ref elementAttrDict);
    return elementAttrDict != null && elementAttrDict.Count >= 0;
  }

  public static Dictionary<int, FrameAccessorySht> GetAccessoryByItemData(ItemData frameData)
  {
    if (frameData == null)
      return (Dictionary<int, FrameAccessorySht>) null;
    FrameUISht uiShtFromItemData = AttributeCalculateUtility.GetFrameUIShtFromItemData(frameData);
    if (uiShtFromItemData == null)
      return (Dictionary<int, FrameAccessorySht>) null;
    Dictionary<int, FrameAccessorySht> accessory = AttributeCalculateUtility.GetAccessory(uiShtFromItemData);
    if (frameData.CurrentSkin > 0 && frameData.SeqID > 0)
    {
      FrameSuitSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSuitSht>(frameData.CurrentSkin);
      if (shtByItemLinkId != null)
      {
        Dictionary<int, int> frameMapAccessory = GameEntry.Lua.GetFrameMapAccessory(frameData.SeqID, shtByItemLinkId.ID);
        if (frameMapAccessory != null && frameMapAccessory.Count > 0)
          AttributeCalculateUtility.ApplyCustomAccessories(frameMapAccessory, ref accessory);
      }
    }
    return accessory;
  }

  private static FrameUISht GetFrameUIShtFromItemData(ItemData frameData)
  {
    if (frameData.CurrentSkin > 0)
    {
      FrameSuitSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSuitSht>(frameData.CurrentSkin);
      if (shtByItemLinkId != null)
        return Singleton<ExcelDataLoader>.instance.Get<FrameUISht>(shtByItemLinkId.FrameUIID);
    }
    else
    {
      FrameSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSht>(frameData.ItemID);
      if (shtByItemLinkId != null && shtByItemLinkId.FrameUI > 0)
        return Singleton<ExcelDataLoader>.instance.Get<FrameUISht>(shtByItemLinkId.FrameUI);
    }
    return (FrameUISht) null;
  }

  public static FrameCommonAccessorySht GetCommonAccShtByItemData(
    CommonAccessoryType commonAccessoryType,
    ItemData frameData)
  {
    if (frameData == null)
      return (FrameCommonAccessorySht) null;
    FrameCommonAccessorySht accShtByItemData = (FrameCommonAccessorySht) null;
    if (AttributeCalculateUtility.GetFrameUIShtFromItemData(frameData) == null)
      return (FrameCommonAccessorySht) null;
    if (frameData.CurrentSkin > 0 && frameData.SeqID > 0)
    {
      FrameSuitSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSuitSht>(frameData.CurrentSkin);
      if (shtByItemLinkId != null)
        accShtByItemData = GameEntry.Lua.GetCommonAccessorySht(commonAccessoryType, frameData.SeqID, shtByItemLinkId.ID);
    }
    return accShtByItemData;
  }

  private static void ApplyCustomAccessories(
    Dictionary<int, int> customAccessories,
    ref Dictionary<int, FrameAccessorySht> accessoryDict)
  {
    foreach (KeyValuePair<int, int> customAccessory in customAccessories)
    {
      FrameAccessorySht frameAccessorySht = Singleton<ExcelDataLoader>.instance.Get<FrameAccessorySht>(customAccessory.Value);
      if (frameAccessorySht == null)
        LogManager.LogError($"找不到配件配置，ID:{customAccessory.Value}");
      else
        accessoryDict[customAccessory.Key] = frameAccessorySht;
    }
  }

  public static bool GetRivenAttr(
    ItemData itemData,
    ref Dictionary<int, (System.Type, float)> result,
    ItemType itemType = ItemType.Weapon)
  {
    ModGroupData modGroupData;
    if (itemData == null || itemData.LoadModInfoGroup == null || !itemData.LoadModInfoGroup.TryGetValue(itemData.ActiveGroupID, out modGroupData) || modGroupData.LoadModInfo.Count <= 0)
      return false;
    float tendencyFixByItemType = AttributeCalculateUtility.GetTendencyFixByItemType(itemData, itemType);
    if ((double) tendencyFixByItemType == 0.0)
      return false;
    if (result == null)
      result = IDictionaryPool<int, (System.Type, float)>.Get();
    ItemData rivenModData = (ItemData) null;
    foreach (KeyValuePair<int, int> keyValuePair in modGroupData.LoadModInfo)
    {
      rivenModData = GameEntry.Lua.GetBagItemData(keyValuePair.Value, ItemType.RivenMod);
      if (rivenModData != null)
        break;
    }
    if (rivenModData == null || LinqExtensions.IsNullOrEmpty<RivenAttribute>((IList<RivenAttribute>) rivenModData.CurrentAttributes))
      return false;
    List<RivenAttribute> currentAttributes = rivenModData.CurrentAttributes;
    if (!AttributeCalculateUtility.SortRivenAttr(rivenModData))
      return false;
    for (int index = 0; index < currentAttributes.Count; ++index)
    {
      int attributeName;
      ModValueMultApply modValueMultApply;
      if (!AttributeCalculateUtility.GetRivenModAttribute(currentAttributes[index].AttrIconID, itemType, out attributeName, out modValueMultApply))
        return false;
      float num = currentAttributes[index].AttrValue * tendencyFixByItemType * (float) Math.Max(1, rivenModData.LevelLv);
      System.Type valueFormulateType = AttributeCalculateUtility.GetModValueFormulateType(modValueMultApply);
      result.Add(attributeName, (valueFormulateType, num));
    }
    Dictionary<int, (System.Type, float)> dictionary = result;
    // ISSUE: explicit non-virtual call
    return dictionary != null && (dictionary.Count) > 0;
  }

  private static bool GetRivenModAttribute(
    int attrIconID,
    ItemType itemType,
    out int attributeName,
    out ModValueMultApply modValueMultApply)
  {
    attributeName = 0;
    modValueMultApply = ModValueMultApply.Null;
    switch (itemType)
    {
      case ItemType.Weapon:
        RivenModAttributeSht rivenModAttributeSht1 = Singleton<ExcelDataLoader>.instance.Get<RivenModAttributeSht>(attrIconID);
        if (rivenModAttributeSht1 == null || LinqExtensions.IsNullOrEmpty<ModValueMultApply>((IList<ModValueMultApply>) rivenModAttributeSht1.ModValueMultApply))
          return false;
        attributeName = (int) rivenModAttributeSht1.AttributeName;
        modValueMultApply = rivenModAttributeSht1.ModValueMultApply[0];
        return true;
      case ItemType.Frame:
        FrameRivenModAttributeSht rivenModAttributeSht2 = Singleton<ExcelDataLoader>.instance.Get<FrameRivenModAttributeSht>(attrIconID);
        if (rivenModAttributeSht2 == null || LinqExtensions.IsNullOrEmpty<ModValueMultApply>((IList<ModValueMultApply>) rivenModAttributeSht2.ModValueMultApply))
          return false;
        attributeName = (int) rivenModAttributeSht2.AttributeName;
        modValueMultApply = rivenModAttributeSht2.ModValueMultApply[0];
        return true;
      default:
        return false;
    }
  }

  private static float GetTendencyFixByItemType(ItemData itemData, ItemType itemType)
  {
    switch (itemType)
    {
      case ItemType.Weapon:
        WeaponSht shtByItemLinkId1 = ExcelUtility.GetShtByItemLinkID<WeaponSht>(itemData.ItemID);
        return shtByItemLinkId1 == null ? 0.0f : shtByItemLinkId1.TendencyFix;
      case ItemType.Frame:
        FrameSht shtByItemLinkId2 = ExcelUtility.GetShtByItemLinkID<FrameSht>(itemData.ItemID);
        return shtByItemLinkId2 == null ? 0.0f : shtByItemLinkId2.FrameTendencyFix;
      default:
        LogManager.LogError($"不支持的物品类型: {itemType}");
        return 0.0f;
    }
  }

  private static System.Type GetModValueFormulateType(ModValueMultApply modValueMultApply)
  {
    System.Type valueFormulateType;
    switch (modValueMultApply)
    {
      case ModValueMultApply.ModValueMult:
        valueFormulateType = typeof (ValueDesData.ModValueMultFormulate);
        break;
      case ModValueMultApply.ModValueAdd:
        valueFormulateType = typeof (ValueDesData.ModValueAddFormulate);
        break;
      case ModValueMultApply.ModValueAddMult:
        valueFormulateType = typeof (ValueDesData.ModValueAddMultFormulate);
        break;
      default:
        valueFormulateType = typeof (ValueDesData.ModValueAddMultFormulate);
        break;
    }
    return valueFormulateType;
  }

  public static bool GetWeaponRivenAttr(
    ItemData weaponData,
    ref Dictionary<int, (System.Type, float)> result)
  {
    return AttributeCalculateUtility.GetRivenAttr(weaponData, ref result);
  }

  public static bool GetFrameRivenAttr(
    ItemData frameData,
    ref Dictionary<int, (System.Type, float)> result)
  {
    return AttributeCalculateUtility.GetRivenAttr(frameData, ref result, ItemType.Frame);
  }

  private static bool SortRivenAttr(ItemData rivenModData)
  {
    ItemSht itemSht = Singleton<ExcelDataLoader>.GetInstance().Get<ItemSht>(rivenModData.ItemID);
    if (itemSht == null)
      return false;
    ModSht modSht = Singleton<ExcelDataLoader>.GetInstance().Get<ModSht>(itemSht.LinkID);
    if (modSht == null)
      return false;
    float[] combinedFix = GameConfigUtilities.CombinedFix;
    LinqExtensions.Sort<float>((IList<float>) combinedFix);
    double num1 = (double) GameConfigUtilities.FluctuateFix[1];
    float[] numArray = combinedFix;
    double num2 = (double) numArray[numArray.Length - 1];
    float maxFix = (float) (num1 * num2);
    rivenModData.CurrentAttributes.Sort((Comparison<RivenAttribute>) ((a, b) =>
    {
      ItemType itemType = Singleton<ExcelDataLoader>.GetInstance().Get<ItemSht>(rivenModData.ItemID).ItemType;
      object obj1 = (object) null;
      object obj2 = (object) null;
      int num3 = int.MaxValue;
      int num4 = int.MaxValue;
      switch (itemType)
      {
        case ItemType.Weapon:
          RivenModAttributeSht rivenModAttributeSht1 = Singleton<ExcelDataLoader>.instance.Get<RivenModAttributeSht>(a.AttrIconID);
          RivenModAttributeSht rivenModAttributeSht2 = Singleton<ExcelDataLoader>.instance.Get<RivenModAttributeSht>(b.AttrIconID);
          obj1 = (object) rivenModAttributeSht1;
          obj2 = (object) rivenModAttributeSht2;
          if (rivenModAttributeSht1 != null)
            num3 = rivenModAttributeSht1.Sequence;
          if (rivenModAttributeSht2 != null)
          {
            num4 = rivenModAttributeSht2.Sequence;
            break;
          }
          break;
        case ItemType.Frame:
          FrameRivenModAttributeSht rivenModAttributeSht3 = Singleton<ExcelDataLoader>.instance.Get<FrameRivenModAttributeSht>(a.AttrIconID);
          FrameRivenModAttributeSht rivenModAttributeSht4 = Singleton<ExcelDataLoader>.instance.Get<FrameRivenModAttributeSht>(b.AttrIconID);
          obj1 = (object) rivenModAttributeSht3;
          obj2 = (object) rivenModAttributeSht4;
          if (rivenModAttributeSht3 != null)
            num3 = rivenModAttributeSht3.Sequence;
          if (rivenModAttributeSht4 != null)
          {
            num4 = rivenModAttributeSht4.Sequence;
            break;
          }
          break;
      }
      if (obj1 == null || obj2 == null)
        return 1;
      float num5 = 1f;
      float num6 = 1f;
      switch (itemType)
      {
        case ItemType.Weapon:
          RivenModAttributeSht rivenModAttributeSht5 = (RivenModAttributeSht) obj1;
          RivenModAttributeSht rivenModAttributeSht6 = (RivenModAttributeSht) obj2;
          double num7 = (double) a.AttrValue * (double) rivenModAttributeSht5.Rifle;
          float num8 = b.AttrValue * rivenModAttributeSht6.Rifle;
          if (num7 < 0.0)
            return 1;
          if ((double) num8 < 0.0)
            return -1;
          if (modSht.ModType == ModType.Rifle)
          {
            num5 = rivenModAttributeSht5.Rifle;
            num6 = rivenModAttributeSht6.Rifle;
            break;
          }
          if (modSht.ModType == ModType.Shotgun)
          {
            num5 = rivenModAttributeSht5.Shotgun;
            num6 = rivenModAttributeSht6.Shotgun;
            break;
          }
          if (modSht.ModType == ModType.Handgun)
          {
            num5 = rivenModAttributeSht5.Handgun;
            num6 = rivenModAttributeSht6.Handgun;
            break;
          }
          if (modSht.ModType == ModType.Missile)
          {
            num5 = rivenModAttributeSht5.Missile;
            num6 = rivenModAttributeSht6.Missile;
            break;
          }
          if (modSht.ModType == ModType.Melee)
          {
            num5 = rivenModAttributeSht5.Melee;
            num6 = rivenModAttributeSht6.Melee;
            break;
          }
          break;
        case ItemType.Frame:
          FrameRivenModAttributeSht rivenModAttributeSht7 = (FrameRivenModAttributeSht) obj1;
          FrameRivenModAttributeSht rivenModAttributeSht8 = (FrameRivenModAttributeSht) obj2;
          double num9 = (double) a.AttrValue * (double) rivenModAttributeSht7.Frame;
          float num10 = b.AttrValue * rivenModAttributeSht8.Frame;
          if (num9 < 0.0)
            return 1;
          if ((double) num10 < 0.0)
            return -1;
          if (modSht.ModType == ModType.Frame)
          {
            num5 = rivenModAttributeSht7.Frame;
            num6 = rivenModAttributeSht8.Frame;
            break;
          }
          break;
      }
      double num11 = (double) num5 * (double) maxFix - (double) a.AttrValue;
      float num12 = num6 * maxFix - b.AttrValue;
      float num13 = Math.Abs((float) num11);
      float num14 = Math.Abs(num12);
      if ((double) Math.Abs(num13 - num14) < 9.9999997473787516E-05)
        return num3.CompareTo(num4);
      return (double) num13 >= (double) num14 ? 1 : -1;
    }));
    return true;
  }

  public static float GetPreinstallCharacterBaseAttr(int preinstallID, AttributeType attributeType)
  {
    CharacterPreinstallSht characterPreinstallSht = Singleton<ExcelDataLoader>.instance.Get<CharacterPreinstallSht>(preinstallID);
    if (characterPreinstallSht == null)
    {
      LogManager.LogError($"Dot find CharacterPreinstallSht id ={preinstallID}");
      return 0.0f;
    }
    CharacterSht chara = Singleton<ExcelDataLoader>.instance.Get<CharacterSht>(ExcelUtility.GetShtByItemLinkID<FrameSht>(characterPreinstallSht.ItemID).Character);
    if (chara != null)
      return (float) Math.Round((double) chara.GetCharacterAttr(attributeType), 2);
    LogManager.LogError($"Dont Find CharacterSht ={characterPreinstallSht.ItemID}");
    return 0.0f;
  }

  public static bool GetPreinstallWeaponModInfos(
    int preinstallID,
    out Dictionary<int, Dictionary<System.Type, float>> modValDic)
  {
    modValDic = (Dictionary<int, Dictionary<System.Type, float>>) null;
    List<Tuple<ModSht, int>> modList = IPool<Tuple<ModSht, int>>.Get();
    AttributeCalculateUtility.GetPreinstallWeaponMod(preinstallID, ref modList);
    if (LinqExtensions.IsNullOrEmpty<Tuple<ModSht, int>>((IList<Tuple<ModSht, int>>) modList))
    {
      IPool<Tuple<ModSht, int>>.Release(modList);
      return false;
    }
    modValDic = new Dictionary<int, Dictionary<System.Type, float>>();
    AttributeCalculateUtility.GetModAttrExceptElement(modList, ref modValDic);
    return true;
  }

  public static bool GetPreinstallFrameModInfos(
    int preinstallID,
    out Dictionary<int, Dictionary<System.Type, float>> modValDic)
  {
    modValDic = (Dictionary<int, Dictionary<System.Type, float>>) null;
    List<Tuple<ModSht, int>> modList = IPool<Tuple<ModSht, int>>.Get();
    AttributeCalculateUtility.GetPreinstallFrameMod(preinstallID, ref modList);
    if (LinqExtensions.IsNullOrEmpty<Tuple<ModSht, int>>((IList<Tuple<ModSht, int>>) modList))
    {
      IPool<Tuple<ModSht, int>>.Release(modList);
      return false;
    }
    modValDic = new Dictionary<int, Dictionary<System.Type, float>>();
    AttributeCalculateUtility.GetModAttrExceptElement(modList, ref modValDic);
    IPool<Tuple<ModSht, int>>.Release(modList);
    return true;
  }

  public static bool GetPreinstallWeaponMod(int preinstallID, ref List<Tuple<ModSht, int>> modList)
  {
    if (modList == null)
      modList = new List<Tuple<ModSht, int>>();
    CharacterPreinstallSht characterPreinstallSht = Singleton<ExcelDataLoader>.instance.Get<CharacterPreinstallSht>(preinstallID);
    if (characterPreinstallSht == null)
    {
      LogManager.LogError($"Dont Find preinstallSht by ID={preinstallID}");
      return false;
    }
    if (characterPreinstallSht.WeaponModList.IntArrayIsEmpty())
      return false;
    for (int index1 = 0; index1 < characterPreinstallSht.WeaponModList.Length; ++index1)
    {
      ModSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<ModSht>(characterPreinstallSht.WeaponModList[index1]);
      if (shtByItemLinkId != null)
      {
        int index2 = Util.ClamArrayIndex(index1, characterPreinstallSht.WeaponModLevelList.Length);
        if (characterPreinstallSht.WeaponModLevelList[index2] > 0)
          modList.Add(new Tuple<ModSht, int>(shtByItemLinkId, characterPreinstallSht.WeaponModLevelList[index2]));
      }
    }
    return true;
  }

  public static bool GetPreinstallFrameMod(int preinstallID, ref List<Tuple<ModSht, int>> modList)
  {
    if (modList == null)
      modList = new List<Tuple<ModSht, int>>();
    CharacterPreinstallSht characterPreinstallSht = Singleton<ExcelDataLoader>.instance.Get<CharacterPreinstallSht>(preinstallID);
    if (characterPreinstallSht == null)
    {
      LogManager.LogError($"Dont Find preinstallSht by ID={preinstallID}");
      return false;
    }
    if (characterPreinstallSht.FrameModList.IntArrayIsEmpty())
      return false;
    for (int index1 = 0; index1 < characterPreinstallSht.FrameModList.Length; ++index1)
    {
      ModSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<ModSht>(characterPreinstallSht.FrameModList[index1]);
      if (shtByItemLinkId != null)
      {
        int index2 = Util.ClamArrayIndex(index1, characterPreinstallSht.FrameModLevelList.Length);
        modList.Add(new Tuple<ModSht, int>(shtByItemLinkId, characterPreinstallSht.FrameModLevelList[index2]));
      }
    }
    return true;
  }

  public static bool GetPreinstallElementFlagAttr(
    int preirnstallID,
    int weaponID,
    float dmgFix,
    ref Dictionary<int, float> elementAttrDict)
  {
    if (Singleton<ExcelDataLoader>.instance.Get<CharacterPreinstallSht>(preirnstallID) == null)
    {
      LogManager.LogError($"Dont Find preinstallSht by ID={preirnstallID}");
      return false;
    }
    WeaponSht weaponSht = Singleton<ExcelDataLoader>.instance.Get<WeaponSht>(weaponID);
    if (weaponSht == null)
      return false;
    List<Tuple<ModSht, int>> modList = IPool<Tuple<ModSht, int>>.Get();
    AttributeCalculateUtility.GetPreinstallWeaponMod(preirnstallID, ref modList);
    int weaponMaskElementFlag = weaponSht.GetWeaponMaskElementFlag();
    List<(AttributeType, float)> elementList = IPool<(AttributeType, float)>.Get();
    if (!LinqExtensions.IsNullOrEmpty<Tuple<ModSht, int>>((IList<Tuple<ModSht, int>>) modList))
    {
      for (int index = 0; index < modList.Count; ++index)
      {
        Tuple<ModSht, int> tuple = modList[index];
        tuple.Item1.GetWeaponModElementAttrWithLayer(tuple.Item2, ref elementList, weaponMaskElementFlag);
      }
    }
    IPool<Tuple<ModSht, int>>.Release(modList);
    ElementFlagUtility.WeaponElementAttrCombine(weaponSht, dmgFix, elementList, ref elementAttrDict);
    IPool<(AttributeType, float)>.Release(elementList);
    return elementAttrDict != null && elementAttrDict.Count >= 0;
  }

  public static bool GetPreinstallFrameData(
    int preinstallID,
    out int frameShtID,
    out int frameItemID,
    out int frameRank,
    out int frameExp)
  {
    frameRank = 1;
    frameExp = frameShtID = frameItemID = 0;
    CharacterPreinstallSht characterPreinstallSht = Singleton<ExcelDataLoader>.instance.Get<CharacterPreinstallSht>(preinstallID);
    if (characterPreinstallSht == null)
    {
      LogManager.LogError($"Dont Find preinstallSht by ID={preinstallID}");
      return false;
    }
    frameItemID = characterPreinstallSht.ItemID;
    frameRank = characterPreinstallSht.FrameLevel;
    FrameSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSht>(characterPreinstallSht.ItemID);
    frameShtID = shtByItemLinkId.ID;
    return true;
  }

  public static void GetPreinstallWeaponData(
    int preinstallID,
    out int weaponID,
    out int weaponSeqID,
    out int weaponItemID,
    out int weaponExp,
    out int weaponRank)
  {
    weaponID = weaponSeqID = weaponExp = weaponRank = weaponItemID = 0;
    CharacterPreinstallSht characterPreinstallSht = Singleton<ExcelDataLoader>.instance.Get<CharacterPreinstallSht>(preinstallID);
    if (characterPreinstallSht == null)
    {
      LogManager.LogError($"Dont Find preinstallSht id={preinstallID}");
    }
    else
    {
      weaponRank = 1;
      if (characterPreinstallSht.WeaponItemID > 0)
      {
        weaponItemID = characterPreinstallSht.WeaponItemID;
        weaponID = ExcelUtility.GetShtByItemLinkID<WeaponSht>(characterPreinstallSht.WeaponItemID).ID;
      }
      else
      {
        CharacterSht characterSht = Singleton<ExcelDataLoader>.instance.Get<CharacterSht>(ExcelUtility.GetShtByItemLinkID<FrameSht>(characterPreinstallSht.ItemID).Character);
        weaponItemID = characterSht.DefaultWeapon;
        weaponID = ExcelUtility.GetShtByItemLinkID<WeaponSht>(characterSht.DefaultWeapon).ID;
      }
    }
  }

  public static Dictionary<int, FrameAccessorySht> GetPreinstallAccessory(int preinstallID)
  {
    CharacterPreinstallSht characterPreinstallSht = Singleton<ExcelDataLoader>.instance.Get<CharacterPreinstallSht>(preinstallID);
    if (characterPreinstallSht == null)
    {
      LogManager.LogError($"Dont Find preinstallSht id={preinstallID}");
      return (Dictionary<int, FrameAccessorySht>) null;
    }
    FrameSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSht>(characterPreinstallSht.ItemID);
    if (shtByItemLinkId != null)
      return AttributeCalculateUtility.GetAccessory(Singleton<ExcelDataLoader>.instance.Get<FrameUISht>(shtByItemLinkId.FrameUI));
    LogManager.LogError($"Dont Find FrameSht id={characterPreinstallSht.ItemID}");
    return (Dictionary<int, FrameAccessorySht>) null;
  }

  public static FrameSuitSht GetPreinstallSkinSht(int preinstallID)
  {
    FrameSuitSht frameSuitSht = (FrameSuitSht) null;
    CharacterPreinstallSht characterPreinstallSht = Singleton<ExcelDataLoader>.instance.Get<CharacterPreinstallSht>(preinstallID);
    if (characterPreinstallSht != null)
      frameSuitSht = ExcelUtility.GetShtByItemLinkID<FrameSuitSht>(characterPreinstallSht.SuitItemID);
    return frameSuitSht ?? AttributeCalculateUtility.GetUnitSkinPrefabByFrameItemID(characterPreinstallSht.ItemID);
  }

  public static bool GetShareRivenAttr(
    ShareItemData frameOrWeaponData,
    ref Dictionary<int, (System.Type, float)> result,
    ItemType itemType = ItemType.Weapon)
  {
    if (frameOrWeaponData == null)
      return false;
    float tendencyFixByItemType = AttributeCalculateUtility.GetTendencyFixByItemType((ItemData) frameOrWeaponData, itemType);
    if ((double) tendencyFixByItemType == 0.0)
      return false;
    if (result == null)
      result = IDictionaryPool<int, (System.Type, float)>.Get();
    List<RivenAttribute> currentAttributes = frameOrWeaponData.PreCurrentAttributes;
    if (LinqExtensions.IsNullOrEmpty<RivenAttribute>((IList<RivenAttribute>) currentAttributes))
      return false;
    for (int index = 0; index < currentAttributes.Count; ++index)
    {
      int attributeName;
      ModValueMultApply modValueMultApply;
      if (!AttributeCalculateUtility.GetRivenModAttribute(currentAttributes[index].AttrIconID, itemType, out attributeName, out modValueMultApply))
        return false;
      float num = currentAttributes[index].AttrValue * tendencyFixByItemType * (float) Math.Max(1, currentAttributes[index].RivenModLv);
      System.Type valueFormulateType = AttributeCalculateUtility.GetModValueFormulateType(modValueMultApply);
      result.Add(attributeName, (valueFormulateType, num));
    }
    Dictionary<int, (System.Type, float)> dictionary = result;
    // ISSUE: explicit non-virtual call
    return dictionary != null && (dictionary.Count) > 0;
  }

  public static bool GetShareModByItemData(
    ShareItemData shareItemData,
    ref List<Tuple<ModSht, int>> modList)
  {
    if (shareItemData == null)
      return false;
    Dictionary<int, SimpleModData> loadModInfoGroup = shareItemData.PreLoadModInfoGroup;
    if (loadModInfoGroup == null || loadModInfoGroup.Count == 0)
      return false;
    foreach (KeyValuePair<int, SimpleModData> keyValuePair in (IEnumerable<KeyValuePair<int, SimpleModData>>) loadModInfoGroup.OrderBy<KeyValuePair<int, SimpleModData>, int>((Func<KeyValuePair<int, SimpleModData>, int>) (kv => kv.Key)))
    {
      int itemId = keyValuePair.Value.ItemID;
      int levelLv = keyValuePair.Value.LevelLv;
      ModSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<ModSht>(itemId);
      if (shtByItemLinkId != null)
        modList.Add(new Tuple<ModSht, int>(shtByItemLinkId, levelLv));
    }
    return true;
  }

  public static bool GetShareCharacterElementFlagAttr(
    ShareItemData weaponData,
    int weaponID,
    ref Dictionary<int, float> elementAttrDict,
    float dmgFix)
  {
    WeaponSht weaponSht = Singleton<ExcelDataLoader>.instance.Get<WeaponSht>(weaponID);
    if (weaponSht == null)
      return false;
    List<(AttributeType, float)> weaponElementAttr = AttributeCalculateUtility.GetShareWeaponElementAttr(weaponData);
    ElementFlagUtility.WeaponElementAttrCombine(weaponSht, dmgFix, weaponElementAttr, ref elementAttrDict);
    return elementAttrDict != null && elementAttrDict.Count >= 0;
  }

  public static List<(AttributeType, float)> GetShareWeaponElementAttr(ShareItemData weaponItemData)
  {
    AttributeCalculateUtility.elementList.Clear();
    if (weaponItemData == null)
      return AttributeCalculateUtility.elementList;
    WeaponSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<WeaponSht>(weaponItemData.ItemID);
    if (shtByItemLinkId == null)
    {
      LogManager.LogError($"Dont Find WeaponSht itemID={weaponItemData.ItemID},seqID={weaponItemData.SeqID}");
      return AttributeCalculateUtility.elementList;
    }
    int weaponMaskElementFlag = shtByItemLinkId.GetWeaponMaskElementFlag();
    Dictionary<int, SimpleModData> loadModInfoGroup = weaponItemData.PreLoadModInfoGroup;
    if (loadModInfoGroup == null || loadModInfoGroup.Count == 0)
      return AttributeCalculateUtility.elementList;
    IOrderedEnumerable<KeyValuePair<int, SimpleModData>> orderedEnumerable = loadModInfoGroup.OrderBy<KeyValuePair<int, SimpleModData>, int>((Func<KeyValuePair<int, SimpleModData>, int>) (kv => kv.Key));
    bool flag = false;
    foreach (KeyValuePair<int, SimpleModData> keyValuePair in (IEnumerable<KeyValuePair<int, SimpleModData>>) orderedEnumerable)
    {
      if (!AttributeCalculateUtility.GetWeaponModElementAttr(keyValuePair.Value.ItemID, keyValuePair.Value.LevelLv, weaponMaskElementFlag, ref AttributeCalculateUtility.elementList) && !flag)
        flag = AttributeCalculateUtility.GetShareModRivenElementAttr(shtByItemLinkId.ID, weaponItemData.PreCurrentAttributes, weaponMaskElementFlag, ref AttributeCalculateUtility.elementList);
    }
    return AttributeCalculateUtility.elementList;
  }

  private static bool GetShareModRivenElementAttr(
    int weaponID,
    List<RivenAttribute> rivenAttributes,
    int maskElementFlag,
    ref List<(AttributeType, float)> eleList)
  {
    if (LinqExtensions.IsNullOrEmpty<RivenAttribute>((IList<RivenAttribute>) rivenAttributes))
      return false;
    WeaponSht weaponSht = Singleton<ExcelDataLoader>.instance.Get<WeaponSht>(weaponID);
    if (weaponSht == null)
      return false;
    if (eleList == null)
      eleList = new List<(AttributeType, float)>();
    float tendencyFix = weaponSht.TendencyFix;
    for (int index = 0; index < rivenAttributes.Count; ++index)
    {
      RivenModAttributeSht rivenModAttributeSht = Singleton<ExcelDataLoader>.instance.Get<RivenModAttributeSht>(rivenAttributes[index].AttrIconID);
      if (rivenModAttributeSht != null && !LinqExtensions.IsNullOrEmpty<ModValueMultApply>((IList<ModValueMultApply>) rivenModAttributeSht.ModValueMultApply))
      {
        ElementFlag element = ElementFlagUtility.AttributeTypeToElement(rivenModAttributeSht.AttributeName);
        if (element != ElementFlag.Null && (element & (ElementFlag) maskElementFlag) == ElementFlag.Null)
        {
          float num = rivenAttributes[index].AttrValue * tendencyFix * (float) rivenAttributes[index].RivenModLv;
          eleList.Add((rivenModAttributeSht.AttributeName, num));
        }
      }
      else
        break;
    }
    return true;
  }

  private static bool GetWeaponModElementAttr(
    int modItemID,
    int modLv,
    int maskElementType,
    ref List<(AttributeType, float)> eleList)
  {
    ModSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<ModSht>(modItemID);
    return shtByItemLinkId == null || shtByItemLinkId.GetWeaponModElementAttrWithLayer(modLv, ref eleList, maskElementType);
  }

  public static void GetTechTreeBuffTypeBuffVal(
    TechTreeBuffType techTreeBuffType,
    ref Dictionary<int, float> treeNodeValDict)
  {
    List<int> techTreeIds = GameEntry.Lua.GetTechTreeIDs(techTreeBuffType);
    if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) techTreeIds))
      return;
    if (treeNodeValDict == null)
      treeNodeValDict = new Dictionary<int, float>();
    AttributeCalculateUtility.GetTechTreeBuffValData(techTreeIds, techTreeBuffType, ref treeNodeValDict);
  }

  public static void GetTechTreeTowerBuffs(
    TechTreeBuffType[] techTreeBuffTypes,
    ref List<int> buffIDs)
  {
    if (techTreeBuffTypes == null)
      return;
    if (techTreeBuffTypes.Length == 0)
      return;
    try
    {
      foreach (TechTreeBuffType techTreeBuffType in techTreeBuffTypes)
      {
        List<int> techTreeIds = GameEntry.Lua.GetTechTreeIDs(techTreeBuffType);
        if (!LinqExtensions.IsNullOrEmpty<int>((IList<int>) techTreeIds))
        {
          if (buffIDs == null)
            buffIDs = new List<int>();
          AttributeCalculateUtility.GetTechTreeBuffs(techTreeIds, techTreeBuffType, ref buffIDs);
        }
      }
    }
    catch (Exception ex)
    {
      LogManager.LogError(ex.Message);
    }
  }

  public static TechTreeBuffType[] AfkTowerType2TechTreeBuffTypes(AfkTowerType afkTowerType)
  {
    TechTreeBuffType[] techTreeBuffTypeArray;
    AttributeCalculateUtility.AfkTowerTypeToTechTreeBuffType.TryGetValue(afkTowerType, out techTreeBuffTypeArray);
    return techTreeBuffTypeArray;
  }

  public static void GetAFKTowerModData(
    AlliedSht alliedSht,
    ref Dictionary<int, Dictionary<System.Type, float>> modValDic)
  {
    if (alliedSht == null)
      return;
    TechTreeBuffType[] techTreeBuffTypeArray = AttributeCalculateUtility.AfkTowerType2TechTreeBuffTypes(alliedSht.AfkTowerType);
    if (techTreeBuffTypeArray == null || techTreeBuffTypeArray.Length == 0)
      return;
    Dictionary<int, float> treeNodeValDic = IDictionaryPool<int, float>.Get();
    try
    {
      foreach (TechTreeBuffType techTreeBuffType in techTreeBuffTypeArray)
      {
        treeNodeValDic.Clear();
        List<int> techTreeIds = GameEntry.Lua.GetTechTreeIDs(techTreeBuffType);
        if (!LinqExtensions.IsNullOrEmpty<int>((IList<int>) techTreeIds))
        {
          AttributeCalculateUtility.GetTechTreeBuffValData(techTreeIds, techTreeBuffType, ref treeNodeValDic);
          AttributeCalculateUtility.ApplyTechTreeDataToModDict(treeNodeValDic, ref modValDic);
        }
      }
    }
    finally
    {
      IDictionaryPool<int, float>.Release(treeNodeValDic);
    }
  }

  private static void ApplyTechTreeDataToModDict(
    Dictionary<int, float> treeNodeValDict,
    ref Dictionary<int, Dictionary<System.Type, float>> modValDic)
  {
    if (treeNodeValDict.Count == 0)
      return;
    System.Type key = typeof (ValueDesData.ModValueMultFormulate);
    foreach (KeyValuePair<int, float> keyValuePair in treeNodeValDict)
    {
      Dictionary<System.Type, float> dictionary;
      if (!modValDic.TryGetValue(keyValuePair.Key, out dictionary))
      {
        dictionary = new Dictionary<System.Type, float>();
        modValDic[keyValuePair.Key] = dictionary;
      }
      float num;
      dictionary[key] = !dictionary.TryGetValue(key, out num) ? keyValuePair.Value : num + keyValuePair.Value;
    }
  }

  private static void GetTechTreeBuffValData(
    List<int> treeNodeShtIDs,
    TechTreeBuffType treeBuffType,
    ref Dictionary<int, float> treeNodeValDic)
  {
    if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) treeNodeShtIDs))
      return;
    if (treeNodeValDic == null)
      treeNodeValDic = new Dictionary<int, float>();
    foreach (int treeNodeShtId in treeNodeShtIDs)
    {
      TechTreeNodeSht sht = Singleton<ExcelDataLoader>.instance.Get<TechTreeNodeSht>(treeNodeShtId);
      if (sht == null)
        LogManager.LogError($"GetTechTreeData: Cannot find TechTreeNodeSht with ID={treeNodeShtId}");
      else if (AttributeCalculateUtility.IsValidTechTreeNodeBufModfVal(sht, treeBuffType))
        AttributeCalculateUtility.ProcessTechTreeNodeAttributes(sht, ref treeNodeValDic);
    }
  }

  private static void GetTechTreeBuffs(
    List<int> treeNodeShtIDs,
    TechTreeBuffType treeBuffType,
    ref List<int> techTreeBuffIDs)
  {
    if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) treeNodeShtIDs))
      return;
    if (techTreeBuffIDs == null)
      techTreeBuffIDs = new List<int>();
    foreach (int treeNodeShtId in treeNodeShtIDs)
    {
      TechTreeNodeSht sht = Singleton<ExcelDataLoader>.instance.Get<TechTreeNodeSht>(treeNodeShtId);
      if (sht == null)
        LogManager.LogError($"GetTechTreeData: Cannot find TechTreeNodeSht with ID={treeNodeShtId}");
      else if (AttributeCalculateUtility.IsValidTechTreeNodeBuffId(sht, treeBuffType))
        techTreeBuffIDs.Add(sht.BuffID);
    }
  }

  private static bool IsValidTechTreeNodeBufModfVal(
    TechTreeNodeSht sht,
    TechTreeBuffType treeBuffType)
  {
    return AttributeCalculateUtility.IsValidTechTreeNode(sht, treeBuffType) && !LinqExtensions.IsNullOrEmpty<float>((IList<float>) sht.BuffVal);
  }

  private static bool IsValidTechTreeNodeBuffId(TechTreeNodeSht sht, TechTreeBuffType treeBuffType)
  {
    return AttributeCalculateUtility.IsValidTechTreeNode(sht, treeBuffType) && sht.BuffID > 0;
  }

  private static bool IsValidTechTreeNode(TechTreeNodeSht sht, TechTreeBuffType treeBuffType)
  {
    return sht.TechTreeBuffType == treeBuffType && !LinqExtensions.IsNullOrEmpty<AttributeType>((IList<AttributeType>) sht.TechTreeAttributeType);
  }

  private static void ProcessTechTreeNodeAttributes(
    TechTreeNodeSht sht,
    ref Dictionary<int, float> treeNodeValDic)
  {
    for (int index1 = 0; index1 < sht.TechTreeAttributeType.Length; ++index1)
    {
      AttributeType attributeType = sht.TechTreeAttributeType[index1];
      if (attributeType != AttributeType.Null)
      {
        int index2 = Util.ClamArrayIndex(index1, sht.BuffVal.Length);
        float num1 = sht.BuffVal[index2];
        int key = (int) attributeType;
        float num2;
        treeNodeValDic[key] = !treeNodeValDic.TryGetValue(key, out num2) ? num1 : num2 + num1;
      }
    }
  }

  [Obsolete("This method is deprecated. Use TechTreeNodeSht.TechTreeAttributeType instead.")]
  private static AttributeType TechTreeBuffType2AttributeType(TechTreeBuffType treeBuffType)
  {
    switch (treeBuffType)
    {
      case TechTreeBuffType.AfkTowerType1AttributeUp:
      case TechTreeBuffType.AfkTowerType2AttributeUp:
      case TechTreeBuffType.AfkTowerType3AttributeUp:
      case TechTreeBuffType.AfkTowerType4AttributeUp:
      case TechTreeBuffType.AfkTowerType5AttributeUp:
      case TechTreeBuffType.AfkTowerType6AttributeUp:
      case TechTreeBuffType.AfkTowerType7AttributeUp:
      case TechTreeBuffType.AfkTowerType8AttributeUp:
      case TechTreeBuffType.AfkTowerType9AttributeUp:
      case TechTreeBuffType.AfkTowerType10AttributeUp:
        return AttributeType.AtkFix;
      default:
        LogManager.LogError($"Unsupported TechTreeBuffType to AttributeType conversion: {treeBuffType}");
        return AttributeType.Null;
    }
  }
}
