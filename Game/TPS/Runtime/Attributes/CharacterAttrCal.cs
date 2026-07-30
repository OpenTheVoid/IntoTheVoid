// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Attributes.CharacterAttrCal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.DesData;
using TPS.Lua;
using TPSData;

#nullable disable
namespace TPS.RunTime.Attributes;

public class CharacterAttrCal : IUnitAttrCalInterface
{
  private IUnitAttrStrategyInterface _mTemporaryUnitData;
  private IUnitAttrStrategyInterface _mNormalUnitData;
  private IUnitAttrStrategyInterface m_testUnitData;
  private IUnitAttrStrategyInterface m_systemPreShowUnitData;
  private IUnitAttrStrategyInterface m_shareShowUnitData;
  private IUnitAttrStrategyInterface _mMechaUnitData;
  private IUnitAttrStrategyInterface _mTempMechaUnitData;
  private IUnitAttrStrategyInterface _mTestMechaUnitData;
  private IUnitAttrStrategyInterface _mAlliedUnitData;
  private IUnitAttrStrategyInterface _mTestAlliedUnitData;
  private IUnitAttrStrategyInterface _mPetUnitData;
  private IUnitAttrStrategyInterface _mTowerUnitData;
  private IUnitAttrStrategyInterface _mSharedTowerUnitData;
  private IUnitAttrStrategyInterface _mNetworkedPlayerData;

  private IUnitAttrStrategyInterface TemporaryUnitData
  {
    get
    {
      if (this._mTemporaryUnitData == null)
        this._mTemporaryUnitData = (IUnitAttrStrategyInterface) new TemporaryUnitAttrStrategy(this);
      return this._mTemporaryUnitData;
    }
  }

  private IUnitAttrStrategyInterface NormalUnitData
  {
    get
    {
      if (this._mNormalUnitData == null)
        this._mNormalUnitData = (IUnitAttrStrategyInterface) new NormalUnitAttrStrategy(this);
      return this._mNormalUnitData;
    }
  }

  private IUnitAttrStrategyInterface TestUnitData
  {
    get
    {
      if (this.m_testUnitData == null)
        this.m_testUnitData = (IUnitAttrStrategyInterface) new TestUnitAttrStrategy(this);
      return this.m_testUnitData;
    }
  }

  private IUnitAttrStrategyInterface SystemPreShowUnitData
  {
    get
    {
      if (this.m_systemPreShowUnitData == null)
        this.m_systemPreShowUnitData = (IUnitAttrStrategyInterface) new SystemPreviewAttrStrategy(this);
      return this.m_systemPreShowUnitData;
    }
  }

  private IUnitAttrStrategyInterface shareShowUnitData
  {
    get
    {
      if (this.m_shareShowUnitData == null)
        this.m_shareShowUnitData = (IUnitAttrStrategyInterface) new SharePreviewAttrStrategy(this);
      return this.m_shareShowUnitData;
    }
  }

  private IUnitAttrStrategyInterface MechaUnitData
  {
    get
    {
      if (this._mMechaUnitData == null)
        this._mMechaUnitData = (IUnitAttrStrategyInterface) new MechaUnitAttrStrategy(this);
      return this._mMechaUnitData;
    }
  }

  private IUnitAttrStrategyInterface teamMechaData
  {
    get
    {
      if (this._mTempMechaUnitData == null)
        this._mTempMechaUnitData = (IUnitAttrStrategyInterface) new TemporaryMechaUnitAttrStrategy(this);
      return this._mTempMechaUnitData;
    }
  }

  private IUnitAttrStrategyInterface testMechaData
  {
    get
    {
      if (this._mTestMechaUnitData == null)
        this._mTestMechaUnitData = (IUnitAttrStrategyInterface) new TestMechaAttrStrategy(this);
      return this._mTestMechaUnitData;
    }
  }

  private IUnitAttrStrategyInterface AlliedUnitData
  {
    get
    {
      if (this._mAlliedUnitData == null)
        this._mAlliedUnitData = (IUnitAttrStrategyInterface) new AlliedAttrStrategy(this);
      return this._mAlliedUnitData;
    }
  }

  private IUnitAttrStrategyInterface TestAlliedUnitData
  {
    get
    {
      if (this._mTestAlliedUnitData == null)
        this._mTestAlliedUnitData = (IUnitAttrStrategyInterface) new TestAlliedAttrStrategy(this);
      return this._mTestAlliedUnitData;
    }
  }

  private IUnitAttrStrategyInterface PetUnitData
  {
    get
    {
      if (this._mPetUnitData == null)
        this._mPetUnitData = (IUnitAttrStrategyInterface) new PetAttrStrategy(this);
      return this._mPetUnitData;
    }
  }

  private IUnitAttrStrategyInterface TowerUnitData
  {
    get
    {
      if (this._mTowerUnitData == null)
        this._mTowerUnitData = (IUnitAttrStrategyInterface) new TowerAttrStrategy(this);
      return this._mTowerUnitData;
    }
  }

  private IUnitAttrStrategyInterface SharedTowerUnitData
  {
    get
    {
      if (this._mSharedTowerUnitData == null)
        this._mSharedTowerUnitData = (IUnitAttrStrategyInterface) new SharedTowerAttrStrategy(this);
      return this._mSharedTowerUnitData;
    }
  }

  private IUnitAttrStrategyInterface NetworkedPlayerData
  {
    get
    {
      if (this._mNetworkedPlayerData == null)
        this._mNetworkedPlayerData = (IUnitAttrStrategyInterface) new NetworkedPlayerAttrStrategy(this);
      return this._mNetworkedPlayerData;
    }
  }

  private IUnitAttrStrategyInterface GetCharaStrategyByType(FriendCampUnitType characterType)
  {
    switch (characterType)
    {
      case FriendCampUnitType.NormalCharacter:
        return this.NormalUnitData;
      case FriendCampUnitType.TempCharacter:
        return this.TemporaryUnitData;
      case FriendCampUnitType.TestCharacter:
        return this.TestUnitData;
      case FriendCampUnitType.SystemPreviewCharacter:
        return this.SystemPreShowUnitData;
      case FriendCampUnitType.MechaCharacter:
        return this.MechaUnitData;
      case FriendCampUnitType.TempMechaCharacter:
        return this.teamMechaData;
      case FriendCampUnitType.TestMechaCharacter:
        return this.testMechaData;
      case FriendCampUnitType.Allied:
        return this.AlliedUnitData;
      case FriendCampUnitType.TestAllied:
        return this.TestAlliedUnitData;
      case FriendCampUnitType.Tower:
        return this.TowerUnitData;
      case FriendCampUnitType.SharedTower:
        return this.SharedTowerUnitData;
      case FriendCampUnitType.NetworkedPlayer:
        return this.NetworkedPlayerData;
      case FriendCampUnitType.SharedCharacter:
        return this.shareShowUnitData;
      case FriendCampUnitType.Pet:
        return this.PetUnitData;
      default:
        throw new ArgumentOutOfRangeException(nameof (characterType), (object) characterType, (string) null);
    }
  }

  public void GetUnitWeaponData(
    ItemData frameItemData,
    out int weaponID,
    out int weaponSeqID,
    out int weaponItemID,
    out int weaponLv,
    out int weaponRank,
    FriendCampUnitType characterType)
  {
    this.GetCharaStrategyByType(characterType).GetUnitWeaponData(frameItemData, out weaponID, out weaponSeqID, out weaponItemID, out weaponLv, out weaponRank);
  }

  public Dictionary<int, FrameAccessorySht> GetUnitAccessoryData(
    ItemData frameData,
    FriendCampUnitType characterType)
  {
    return this.GetCharaStrategyByType(characterType).GetUnitAccessoryData(frameData, characterType);
  }

  public FrameCommonAccessorySht GetCommonAccSht(
    CommonAccessoryType commonAccessoryType,
    ItemData frameData,
    FriendCampUnitType characterType)
  {
    return this.GetCharaStrategyByType(characterType).GetCommonAccSht(commonAccessoryType, frameData, characterType);
  }

  public float GetUnitFinalOutAttr(
    ItemData frameItemData,
    AttributeType attrType,
    FriendCampUnitType characterType)
  {
    return this.GetCharaStrategyByType(characterType).GetUnitFinalOutAttr(frameItemData, attrType);
  }

  public float GetUnitFinalOutAttr(
    ItemData frameItemData,
    ItemData weaponItemData,
    AttributeType attrType,
    out float charaBase,
    out float weaponBase,
    out float frameBase,
    out float modAdd,
    out float modMult,
    FriendCampUnitType characterType)
  {
    charaBase = weaponBase = frameBase = modAdd = modMult = 0.0f;
    float modAddMult = 0.0f;
    IUnitAttrStrategyInterface charaStrategyByType = this.GetCharaStrategyByType(characterType);
    Dictionary<int, Dictionary<Type, float>> modValDic;
    charaStrategyByType.GetUnitModInfos(frameItemData, weaponItemData, out modValDic);
    int frameID;
    int weaponID;
    charaStrategyByType.GetFrameWithWeaponData(frameItemData, weaponItemData, out frameID, out weaponID);
    this.CorrectionModAttr(frameID, weaponID, modValDic);
    charaBase = charaStrategyByType.GetUnitBaseAttr(frameItemData, attrType);
    AttributeCalculateUtility.GetWeaponBaseAttr(weaponID, attrType, out weaponBase);
    AttributeCalculateUtility.GetFrameShtAttr(frameID, attrType, out frameBase);
    frameBase = this.CorrectFrameRankAttr(frameID, frameItemData.Rank, frameBase, attrType, characterType);
    Dictionary<Type, float> dictionary1 = (Dictionary<Type, float>) null;
    modValDic?.TryGetValue((int) attrType, out dictionary1);
    if (dictionary1 != null && dictionary1.Count > 0)
    {
      dictionary1.TryGetValue(typeof (ValueDesData.ModValueAddFormulate), out modAdd);
      dictionary1.TryGetValue(typeof (ValueDesData.ModValueMultFormulate), out modMult);
      dictionary1.TryGetValue(typeof (ValueDesData.ModValueAddMultFormulate), out modAddMult);
    }
    Dictionary<int, Dictionary<Type, float>> brandModDict;
    AttributeCalculateUtility.GetWeaponBrandMod(weaponItemData, out brandModDict);
    Dictionary<Type, float> dictionary2;
    if (brandModDict != null && brandModDict.Count > 0 && brandModDict.TryGetValue((int) attrType, out dictionary2))
    {
      float num1;
      dictionary2.TryGetValue(typeof (ValueDesData.ModValueAddFormulate), out num1);
      float num2;
      dictionary2.TryGetValue(typeof (ValueDesData.ModValueMultFormulate), out num2);
      float num3;
      dictionary2.TryGetValue(typeof (ValueDesData.ModValueAddMultFormulate), out num3);
      float num4;
      dictionary2.TryGetValue(typeof (ValueDesData.ModBaseValueAddFormulate), out num4);
      modAdd += num1;
      modMult += num2;
      modAddMult += num3;
      weaponBase += num4;
    }
    if (ElementFlagUtility.IsElementAttr(attrType) || attrType == AttributeType.ElementWeaponDmgShow)
    {
      float finalNum;
      charaStrategyByType.GetUnitSingleElementFlagAttr(frameItemData, weaponItemData, (int) attrType, out finalNum);
      weaponBase += finalNum;
    }
    else
      this.GetCharacterRivenAttr(frameItemData, weaponItemData, charaStrategyByType, attrType, ref modAdd, ref modMult, ref modAddMult);
    float finalOutAttributeNum = AttributeCalculateUtility.CalculateFinalOutAttributeNum(attrType, charaBase, weaponBase, frameBase, modMult, modAdd, modAddMult, weaponID);
    return this.CorrectionFinalAttr(attrType, characterType, finalOutAttributeNum, modValDic, out float _, out float _);
  }

  private float CorrectFrameRankAttr(
    int frameID,
    int frameRank,
    float frameBase,
    AttributeType attrType,
    FriendCampUnitType charaType)
  {
    if (charaType == FriendCampUnitType.MechaCharacter || charaType == FriendCampUnitType.TempMechaCharacter || charaType == FriendCampUnitType.TestMechaCharacter)
    {
      float mechaRankAttr = AttributeCalculateUtility.GetMechaRankAttr(frameID, frameRank, attrType);
      return frameBase + frameBase * mechaRankAttr;
    }
    frameBase += AttributeCalculateUtility.GetFrameRankAttr(frameID, frameRank, attrType);
    return frameBase;
  }

  public Dictionary<int, UnitFinalOutAttrResult> GetUnitFinalOutAttrs(
    ItemData frameData,
    ItemData weaponData,
    List<AttributeType> attrs,
    FriendCampUnitType characterType)
  {
    if (LinqExtensions.IsNullOrEmpty<AttributeType>((IList<AttributeType>) attrs))
    {
      LogManager.LogError("[GetCharacterFinalOutAttrs] =>attrs is Null");
      return (Dictionary<int, UnitFinalOutAttrResult>) null;
    }
    Dictionary<int, UnitFinalOutAttrResult> unitFinalOutAttrs = new Dictionary<int, UnitFinalOutAttrResult>(attrs.Count);
    IUnitAttrStrategyInterface charaStrategyByType = this.GetCharaStrategyByType(characterType);
    Dictionary<int, Dictionary<Type, float>> modValDic;
    charaStrategyByType.GetUnitModInfos(frameData, weaponData, out modValDic);
    int frameID;
    int weaponID;
    charaStrategyByType.GetFrameWithWeaponData(frameData, weaponData, out frameID, out weaponID);
    Dictionary<int, float> elementAttrDict = IDictionaryPool<int, float>.Get();
    charaStrategyByType.GetUnitElementFlagAttr(frameData, weaponData, ref elementAttrDict);
    Dictionary<int, (Type, float)> rivenDict = IDictionaryPool<int, (Type, float)>.Get();
    this.GetRivenAllAttrs(frameData, weaponData, charaStrategyByType, ref rivenDict);
    Dictionary<int, Dictionary<Type, float>> brandModDict;
    AttributeCalculateUtility.GetWeaponBrandMod(weaponData, out brandModDict);
    this.FixedModAttr(attrs, modValDic, brandModDict, elementAttrDict, rivenDict);
    this.CorrectionModAttr(frameID, weaponID, modValDic);
    for (int index = 0; index < attrs.Count; ++index)
    {
      AttributeType attr = attrs[index];
      switch (attr)
      {
        case AttributeType.Null:
        case AttributeType.MaxCount:
          continue;
        default:
          float modAdd = 0.0f;
          float modMult = 0.0f;
          float modAddMult = 0.0f;
          float unitBaseAttr = charaStrategyByType.GetUnitBaseAttr(frameData, attr);
          float attrNum;
          AttributeCalculateUtility.GetWeaponBaseAttr(weaponID, attr, out attrNum);
          float frameBase;
          AttributeCalculateUtility.GetFrameShtAttr(frameID, attr, out frameBase);
          if (characterType == FriendCampUnitType.Pet)
            frameBase += AttributeCalculateUtility.GetPetRankAttr(frameData != null ? frameData.Rank : 1, attr);
          else
            frameBase = this.CorrectFrameRankAttr(frameID, frameData != null ? frameData.Rank : 1, frameBase, attr, characterType);
          Dictionary<Type, float> dictionary = (Dictionary<Type, float>) null;
          modValDic?.TryGetValue((int) attr, out dictionary);
          if (dictionary != null && dictionary.Count > 0)
          {
            dictionary.TryGetValue(typeof (ValueDesData.ModValueAddFormulate), out modAdd);
            dictionary.TryGetValue(typeof (ValueDesData.ModValueMultFormulate), out modMult);
            dictionary.TryGetValue(typeof (ValueDesData.ModValueAddMultFormulate), out modAddMult);
            float num;
            if (dictionary.TryGetValue(typeof (ValueDesData.ModBaseValueAddFormulate), out num))
              attrNum += num;
          }
          float num1;
          if (elementAttrDict != null && elementAttrDict.TryGetValue((int) attr, out num1))
            attrNum += num1;
          float finalOutAttributeNum = AttributeCalculateUtility.CalculateFinalOutAttributeNum(attr, unitBaseAttr, attrNum, frameBase, modMult, modAdd, modAddMult, weaponID);
          float otherModAdd;
          float otherModMult;
          float num2 = this.CorrectionFinalAttr(attr, characterType, finalOutAttributeNum, modValDic, out otherModAdd, out otherModMult);
          unitFinalOutAttrs[(int) attr] = new UnitFinalOutAttrResult()
          {
            finalNum = num2,
            finalNumExceptOther = finalOutAttributeNum,
            weaponBase = attrNum,
            frameBase = frameBase,
            modAdd = modAdd,
            modMult = modMult,
            attributeKey = (int) attr,
            otherModAdd = otherModAdd,
            otherModMult = otherModMult
          };
          continue;
      }
    }
    IDictionaryPool<int, float>.Release(elementAttrDict);
    IDictionaryPool<int, (Type, float)>.Release(rivenDict);
    return unitFinalOutAttrs;
  }

  private void FixedModAttr(
    List<AttributeType> attrs,
    Dictionary<int, Dictionary<Type, float>> modValDic,
    Dictionary<int, Dictionary<Type, float>> brandModDict,
    Dictionary<int, float> elementAttrDict,
    Dictionary<int, (Type, float)> rivenDict)
  {
    HashSet<int> intSet = new HashSet<int>();
    for (int index = 0; index < attrs.Count; ++index)
    {
      AttributeType attr = attrs[index];
      int key = (int) attr;
      if (attr != AttributeType.Null && attr != AttributeType.MaxCount && !intSet.Contains(key))
      {
        intSet.Add(key);
        float num1 = 0.0f;
        float num2 = 0.0f;
        float num3 = 0.0f;
        float num4 = 0.0f;
        Dictionary<Type, float> dictionary1 = (Dictionary<Type, float>) null;
        modValDic?.TryGetValue((int) attr, out dictionary1);
        bool flag = false;
        if (dictionary1 != null && dictionary1.Count > 0)
        {
          dictionary1.TryGetValue(typeof (ValueDesData.ModValueAddFormulate), out num1);
          dictionary1.TryGetValue(typeof (ValueDesData.ModValueMultFormulate), out num2);
          dictionary1.TryGetValue(typeof (ValueDesData.ModValueAddMultFormulate), out num3);
        }
        Dictionary<Type, float> dictionary2;
        if (brandModDict != null && brandModDict.Count > 0 && brandModDict.TryGetValue(key, out dictionary2))
        {
          float num5;
          dictionary2.TryGetValue(typeof (ValueDesData.ModValueAddFormulate), out num5);
          float num6;
          dictionary2.TryGetValue(typeof (ValueDesData.ModValueMultFormulate), out num6);
          float num7;
          dictionary2.TryGetValue(typeof (ValueDesData.ModValueAddMultFormulate), out num7);
          float num8;
          dictionary2.TryGetValue(typeof (ValueDesData.ModBaseValueAddFormulate), out num8);
          num1 += num5;
          num2 += num6;
          num3 = (double) num3 == 0.0 ? num7 : num3 * num7;
          num4 += num8;
          flag = true;
        }
        (Type, float) tuple;
        if ((elementAttrDict == null || !elementAttrDict.TryGetValue(key, out float _)) && rivenDict != null && rivenDict.TryGetValue(key, out tuple))
        {
          if (tuple.Item1 == typeof (ValueDesData.ModValueAddFormulate))
            num1 += tuple.Item2;
          else
            num2 += tuple.Item2;
          flag = true;
        }
        if (flag)
        {
          if (modValDic == null)
            modValDic = new Dictionary<int, Dictionary<Type, float>>();
          if (!modValDic.ContainsKey(key))
            modValDic[key] = new Dictionary<Type, float>(3);
          modValDic[key][typeof (ValueDesData.ModValueAddFormulate)] = num1;
          modValDic[key][typeof (ValueDesData.ModValueMultFormulate)] = num2;
          modValDic[key][typeof (ValueDesData.ModValueAddMultFormulate)] = num3;
          if ((double) num4 != 0.0)
            modValDic[(int) attr][typeof (ValueDesData.ModBaseValueAddFormulate)] = num4;
        }
      }
    }
  }

  private void CorrectionModAttr(
    int frameID,
    int weaponID,
    Dictionary<int, Dictionary<Type, float>> modValDic)
  {
    if (modValDic == null || modValDic.Count == 0)
      return;
    WeaponSht weaponSht = Singleton<ExcelDataLoader>.instance.Get<WeaponSht>(weaponID);
    if (weaponSht == null)
      return;
    Type key = typeof (ValueDesData.ModValueMultFormulate);
    if (weaponSht.WeaponAudioType == ModType.Bow)
    {
      Dictionary<Type, float> dictionary;
      float num;
      if (!modValDic.TryGetValue(30, out dictionary) || dictionary == null || dictionary.Count <= 0 || !dictionary.TryGetValue(key, out num))
        return;
      dictionary[key] = num * 2f;
    }
    else
    {
      Dictionary<Type, float> dictionary1;
      float num;
      Dictionary<Type, float> dictionary2;
      if (weaponSht.WeaponAudioType != ModType.LaserGun || !modValDic.TryGetValue(55, out dictionary1) || dictionary1 == null || dictionary1.Count <= 0 || !dictionary1.TryGetValue(key, out num) || !modValDic.TryGetValue(157, out dictionary2) || dictionary2 == null)
        return;
      dictionary2[key] = num;
    }
  }

  private float CorrectionFinalAttr(
    AttributeType attributeType,
    FriendCampUnitType campType,
    float finalVale,
    Dictionary<int, Dictionary<Type, float>> modAttrDict,
    out float otherModAdd,
    out float otherModMult)
  {
    otherModMult = otherModAdd = 0.0f;
    if (attributeType == AttributeType.ChargeTime)
    {
      Dictionary<Type, float> dictionary;
      float num;
      if (modAttrDict != null && modAttrDict.TryGetValue(30, out dictionary) && dictionary != null && dictionary.TryGetValue(typeof (ValueDesData.ModValueMultFormulate), out num))
      {
        otherModMult = num;
        finalVale *= (float) (1.0 / (1.0 + (double) num));
      }
      return finalVale;
    }
    bool flag1 = campType == FriendCampUnitType.MechaCharacter || campType == FriendCampUnitType.TempMechaCharacter || campType == FriendCampUnitType.TestMechaCharacter;
    bool flag2 = campType == FriendCampUnitType.Tower || campType == FriendCampUnitType.SharedTower;
    bool flag3 = campType == FriendCampUnitType.Allied || campType == FriendCampUnitType.TestAllied;
    if (!flag1 && !flag2 && !flag3 || attributeType != AttributeType.BattleSupStartTime && attributeType != AttributeType.BattleSupDuration && attributeType != AttributeType.BattleSupCoolDown)
      return finalVale;
    CampType alliedType = flag2 ? CampType.Tower : CampType.Servant;
    float num1 = flag1 ? Singleton<LevelManager>.instance.GetMechaUnitTechTreeAttribute(attributeType) : Singleton<LevelManager>.instance.GetAlliedUnitTechTreeAttribute(alliedType, attributeType);
    if (attributeType == AttributeType.BattleSupStartTime)
    {
      float[] startTimeLevelFix = Singleton<LevelManager>.instance.levelSht?.StartTimeLevelFix;
      int num2;
      switch (campType)
      {
        case FriendCampUnitType.MechaCharacter:
        case FriendCampUnitType.TempMechaCharacter:
          num2 = 0;
          break;
        case FriendCampUnitType.Allied:
        case FriendCampUnitType.TestAllied:
          num2 = 2;
          break;
        default:
          num2 = 1;
          break;
      }
      int index = num2;
      if (startTimeLevelFix != null && index >= 0 && index < startTimeLevelFix.Length && (double) startTimeLevelFix[index] != 0.0)
        finalVale = FormulaCalculate.GetFinalBattleSupStartTime(finalVale, startTimeLevelFix[index]);
    }
    finalVale *= 1f + num1;
    return finalVale;
  }

  private void GetCharacterRivenAttr(
    ItemData frameData,
    ItemData weaponData,
    IUnitAttrStrategyInterface stageData,
    AttributeType attrType,
    ref float modAdd,
    ref float modMult,
    ref float modAddMult)
  {
    var resultDict = IDictionaryPool<int, (Type, float)>.Get();
    stageData.GetWeaponRivenAttr(weaponData, ref resultDict);
    stageData.GetFrameRivenAttr(frameData, ref resultDict);
    (Type, float) valueTuple;
    if (resultDict.TryGetValue((int) attrType, out valueTuple))
    {
      Type type = valueTuple.Item1;
      if (type == typeof (ValueDesData.ModValueAddFormulate))
        modAdd += valueTuple.Item2;
      else if (type == typeof (ValueDesData.ModValueMultFormulate))
        modMult += valueTuple.Item2;
      else if (type == typeof (ValueDesData.ModValueAddMultFormulate))
        modAddMult += valueTuple.Item2;
    }
    IDictionaryPool<int, (Type, float)>.Release(resultDict);
  }

  private void GetRivenAllAttrs(
    ItemData frameData,
    ItemData weaponData,
    IUnitAttrStrategyInterface stagertData,
    ref Dictionary<int, (Type, float)> rivenDict)
  {
    stagertData.GetWeaponRivenAttr(weaponData, ref rivenDict);
    stagertData.GetFrameRivenAttr(frameData, ref rivenDict);
  }

  public FrameSuitSht GetUnitSkinPrefab(ItemData frameItemData, FriendCampUnitType characterType)
  {
    return this.GetCharaStrategyByType(characterType).GetUnitSkinPrefab(frameItemData);
  }

  public bool GetUnitFrameData(
    ItemData frameData,
    out int frameShtID,
    out int frameItemID,
    out int frameRank,
    out int frameExp,
    FriendCampUnitType characterType)
  {
    return this.GetCharaStrategyByType(characterType).GetUnitFrameData(frameData, out frameShtID, out frameItemID, out frameRank, out frameExp);
  }

  public void GetWeaponMod(
    ItemData frameData,
    List<Tuple<ModSht, int>> modList,
    FriendCampUnitType characterType)
  {
    this.GetCharaStrategyByType(characterType).GetWeaponMod(frameData, modList);
  }

  public void GetFrameMod(
    ItemData frameData,
    List<Tuple<ModSht, int>> modList,
    FriendCampUnitType characterType)
  {
    this.GetCharaStrategyByType(characterType).GetFrameMod(frameData, modList);
  }

  public Dictionary<int, int> GetBattleModBuffs(
    ItemData frameData,
    out Dictionary<int, int> modLvDict,
    FriendCampUnitType characterType)
  {
    return this.GetCharaStrategyByType(characterType).GetBattleModBuffs(frameData, out modLvDict);
  }
}
