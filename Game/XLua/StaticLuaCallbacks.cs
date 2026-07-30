// Decompiled with JetBrains decompiler
// Type: XLua.StaticLuaCallbacks
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BestHTTP;
using DG.Tweening;
using Frame.Render;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using TPS.Lua;
using TPS.Net;
using TPS.RunTime;
using TPS.RunTime.Attributes;
using TPS.RunTime.Battle;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Quest;
using TPSData;
using TPSLuaFramework.GameSettingAttribute;
using Tutorial;
using UI.ThreeDimensional;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua;

public class StaticLuaCallbacks
{
  internal lua_CSFunction GcMeta;
  internal lua_CSFunction ToStringMeta;
  internal lua_CSFunction EnumAndMeta;
  internal lua_CSFunction EnumOrMeta;
  internal lua_CSFunction StaticCSFunctionWraper;
  internal lua_CSFunction FixCSFunctionWraper;
  internal lua_CSFunction DelegateCtor;

  internal static bool __tryArrayGet(
    System.Type type,
    IntPtr L,
    ObjectTranslator translator,
    object obj,
    int index)
  {
    if (type == typeof (Vector2[]))
    {
      Vector2[] vector2Array = obj as Vector2[];
      translator.PushUnityEngineVector2(L, vector2Array[index]);
      return true;
    }
    if (type == typeof (Vector3[]))
    {
      Vector3[] vector3Array = obj as Vector3[];
      translator.PushUnityEngineVector3(L, vector3Array[index]);
      return true;
    }
    if (type == typeof (Vector4[]))
    {
      Vector4[] vector4Array = obj as Vector4[];
      translator.PushUnityEngineVector4(L, vector4Array[index]);
      return true;
    }
    if (type == typeof (Color[]))
    {
      Color[] colorArray = obj as Color[];
      translator.PushUnityEngineColor(L, colorArray[index]);
      return true;
    }
    if (type == typeof (Quaternion[]))
    {
      Quaternion[] quaternionArray = obj as Quaternion[];
      translator.PushUnityEngineQuaternion(L, quaternionArray[index]);
      return true;
    }
    if (type == typeof (Ray[]))
    {
      Ray[] rayArray = obj as Ray[];
      translator.PushUnityEngineRay(L, rayArray[index]);
      return true;
    }
    if (type == typeof (Bounds[]))
    {
      Bounds[] boundsArray = obj as Bounds[];
      translator.PushUnityEngineBounds(L, boundsArray[index]);
      return true;
    }
    if (type == typeof (Ray2D[]))
    {
      Ray2D[] ray2DArray = obj as Ray2D[];
      translator.PushUnityEngineRay2D(L, ray2DArray[index]);
      return true;
    }
    if (type == typeof (CharaAccessoryData[]))
    {
      CharaAccessoryData[] charaAccessoryDataArray = obj as CharaAccessoryData[];
      translator.PushUIThreeDimensionalCharaAccessoryData(L, charaAccessoryDataArray[index]);
      return true;
    }
    if (type == typeof (CharaModData[]))
    {
      CharaModData[] charaModDataArray = obj as CharaModData[];
      translator.PushTPSLuaCharaModData(L, charaModDataArray[index]);
      return true;
    }
    if (type == typeof (RivenAttribute[]))
    {
      RivenAttribute[] rivenAttributeArray = obj as RivenAttribute[];
      translator.PushTPSLuaRivenAttribute(L, rivenAttributeArray[index]);
      return true;
    }
    if (type == typeof (BuildItemData[]))
    {
      BuildItemData[] buildItemDataArray = obj as BuildItemData[];
      translator.PushTPSLuaBuildItemData(L, buildItemDataArray[index]);
      return true;
    }
    if (type == typeof (TPS.Lua.QuestData[]))
    {
      TPS.Lua.QuestData[] questDataArray = obj as TPS.Lua.QuestData[];
      translator.PushTPSLuaQuestData(L, questDataArray[index]);
      return true;
    }
    if (type == typeof (SkillTreeData[]))
    {
      SkillTreeData[] skillTreeDataArray = obj as SkillTreeData[];
      translator.PushTPSLuaSkillTreeData(L, skillTreeDataArray[index]);
      return true;
    }
    if (type == typeof (SimpleItemData[]))
    {
      SimpleItemData[] simpleItemDataArray = obj as SimpleItemData[];
      translator.PushTPSLuaSimpleItemData(L, simpleItemDataArray[index]);
      return true;
    }
    if (type == typeof (UnitFinalOutAttrResult[]))
    {
      UnitFinalOutAttrResult[] finalOutAttrResultArray = obj as UnitFinalOutAttrResult[];
      translator.PushTPSLuaUnitFinalOutAttrResult(L, finalOutAttrResultArray[index]);
      return true;
    }
    if (type == typeof (KeywordBtnType[]))
    {
      KeywordBtnType[] keywordBtnTypeArray = obj as KeywordBtnType[];
      translator.PushKeywordBtnType(L, keywordBtnTypeArray[index]);
      return true;
    }
    if (type == typeof (KeywordOperateType[]))
    {
      KeywordOperateType[] keywordOperateTypeArray = obj as KeywordOperateType[];
      translator.PushKeywordOperateType(L, keywordOperateTypeArray[index]);
      return true;
    }
    if (type == typeof (GuideTipsType[]))
    {
      GuideTipsType[] guideTipsTypeArray = obj as GuideTipsType[];
      translator.PushGuideTipsType(L, guideTipsTypeArray[index]);
      return true;
    }
    if (type == typeof (CursorFlag[]))
    {
      CursorFlag[] cursorFlagArray = obj as CursorFlag[];
      translator.PushCursorFlag(L, cursorFlagArray[index]);
      return true;
    }
    if (type == typeof (AnimType[]))
    {
      AnimType[] animTypeArray = obj as AnimType[];
      translator.PushAnimType(L, animTypeArray[index]);
      return true;
    }
    if (type == typeof (InterpType[]))
    {
      InterpType[] interpTypeArray = obj as InterpType[];
      translator.PushInterpType(L, interpTypeArray[index]);
      return true;
    }
    if (type == typeof (InputUIEventType[]))
    {
      InputUIEventType[] inputUiEventTypeArray = obj as InputUIEventType[];
      translator.PushInputUIEventType(L, inputUiEventTypeArray[index]);
      return true;
    }
    if (type == typeof (TestEnum[]))
    {
      TestEnum[] testEnumArray = obj as TestEnum[];
      translator.PushTutorialTestEnum(L, testEnumArray[index]);
      return true;
    }
    if (type == typeof (AnimationMode[]))
    {
      AnimationMode[] animationModeArray = obj as AnimationMode[];
      translator.PushUIThreeDimensionalAnimationMode(L, animationModeArray[index]);
      return true;
    }
    if (type == typeof (DroneType[]))
    {
      DroneType[] droneTypeArray = obj as DroneType[];
      translator.PushTPSDataDroneType(L, droneTypeArray[index]);
      return true;
    }
    if (type == typeof (EnmType[]))
    {
      EnmType[] enmTypeArray = obj as EnmType[];
      translator.PushTPSDataEnmType(L, enmTypeArray[index]);
      return true;
    }
    if (type == typeof (CampEnmType[]))
    {
      CampEnmType[] campEnmTypeArray = obj as CampEnmType[];
      translator.PushTPSDataCampEnmType(L, campEnmTypeArray[index]);
      return true;
    }
    if (type == typeof (SkillTag[]))
    {
      SkillTag[] skillTagArray = obj as SkillTag[];
      translator.PushTPSDataSkillTag(L, skillTagArray[index]);
      return true;
    }
    if (type == typeof (InkTag[]))
    {
      InkTag[] inkTagArray = obj as InkTag[];
      translator.PushTPSDataInkTag(L, inkTagArray[index]);
      return true;
    }
    if (type == typeof (SceneCategory[]))
    {
      SceneCategory[] sceneCategoryArray = obj as SceneCategory[];
      translator.PushTPSDataSceneCategory(L, sceneCategoryArray[index]);
      return true;
    }
    if (type == typeof (SortKey[]))
    {
      SortKey[] sortKeyArray = obj as SortKey[];
      translator.PushTPSDataSortKey(L, sortKeyArray[index]);
      return true;
    }
    if (type == typeof (SceneType[]))
    {
      SceneType[] sceneTypeArray = obj as SceneType[];
      translator.PushTPSDataSceneType(L, sceneTypeArray[index]);
      return true;
    }
    if (type == typeof (SkillModule[]))
    {
      SkillModule[] skillModuleArray = obj as SkillModule[];
      translator.PushTPSDataSkillModule(L, skillModuleArray[index]);
      return true;
    }
    if (type == typeof (SkillInteractive[]))
    {
      SkillInteractive[] skillInteractiveArray = obj as SkillInteractive[];
      translator.PushTPSDataSkillInteractive(L, skillInteractiveArray[index]);
      return true;
    }
    if (type == typeof (SkillCost[]))
    {
      SkillCost[] skillCostArray = obj as SkillCost[];
      translator.PushTPSDataSkillCost(L, skillCostArray[index]);
      return true;
    }
    if (type == typeof (ModCardTrait[]))
    {
      ModCardTrait[] modCardTraitArray = obj as ModCardTrait[];
      translator.PushTPSDataModCardTrait(L, modCardTraitArray[index]);
      return true;
    }
    if (type == typeof (BPQuestType[]))
    {
      BPQuestType[] bpQuestTypeArray = obj as BPQuestType[];
      translator.PushTPSDataBPQuestType(L, bpQuestTypeArray[index]);
      return true;
    }
    if (type == typeof (BountyType[]))
    {
      BountyType[] bountyTypeArray = obj as BountyType[];
      translator.PushTPSDataBountyType(L, bountyTypeArray[index]);
      return true;
    }
    if (type == typeof (LandMarkType[]))
    {
      LandMarkType[] landMarkTypeArray = obj as LandMarkType[];
      translator.PushTPSDataLandMarkType(L, landMarkTypeArray[index]);
      return true;
    }
    if (type == typeof (MarketShowCategory[]))
    {
      MarketShowCategory[] marketShowCategoryArray = obj as MarketShowCategory[];
      translator.PushTPSDataMarketShowCategory(L, marketShowCategoryArray[index]);
      return true;
    }
    if (type == typeof (FilterType[]))
    {
      FilterType[] filterTypeArray = obj as FilterType[];
      translator.PushTPSDataFilterType(L, filterTypeArray[index]);
      return true;
    }
    if (type == typeof (SupportGroup[]))
    {
      SupportGroup[] supportGroupArray = obj as SupportGroup[];
      translator.PushTPSDataSupportGroup(L, supportGroupArray[index]);
      return true;
    }
    if (type == typeof (EventTypeSystem[]))
    {
      EventTypeSystem[] eventTypeSystemArray = obj as EventTypeSystem[];
      translator.PushTPSDataEventTypeSystem(L, eventTypeSystemArray[index]);
      return true;
    }
    if (type == typeof (EventStyle[]))
    {
      EventStyle[] eventStyleArray = obj as EventStyle[];
      translator.PushTPSDataEventStyle(L, eventStyleArray[index]);
      return true;
    }
    if (type == typeof (EventInfiniteTimeType[]))
    {
      EventInfiniteTimeType[] infiniteTimeTypeArray = obj as EventInfiniteTimeType[];
      translator.PushTPSDataEventInfiniteTimeType(L, infiniteTimeTypeArray[index]);
      return true;
    }
    if (type == typeof (AfkTowerType[]))
    {
      AfkTowerType[] afkTowerTypeArray = obj as AfkTowerType[];
      translator.PushTPSDataAfkTowerType(L, afkTowerTypeArray[index]);
      return true;
    }
    if (type == typeof (AfkTowerGroupType[]))
    {
      AfkTowerGroupType[] afkTowerGroupTypeArray = obj as AfkTowerGroupType[];
      translator.PushTPSDataAfkTowerGroupType(L, afkTowerGroupTypeArray[index]);
      return true;
    }
    if (type == typeof (TechTreeBuffType[]))
    {
      TechTreeBuffType[] techTreeBuffTypeArray = obj as TechTreeBuffType[];
      translator.PushTPSDataTechTreeBuffType(L, techTreeBuffTypeArray[index]);
      return true;
    }
    if (type == typeof (ModType[]))
    {
      ModType[] modTypeArray = obj as ModType[];
      translator.PushTPSDataModType(L, modTypeArray[index]);
      return true;
    }
    if (type == typeof (ModCategory[]))
    {
      ModCategory[] modCategoryArray = obj as ModCategory[];
      translator.PushTPSDataModCategory(L, modCategoryArray[index]);
      return true;
    }
    if (type == typeof (ModSlotType[]))
    {
      ModSlotType[] modSlotTypeArray = obj as ModSlotType[];
      translator.PushTPSDataModSlotType(L, modSlotTypeArray[index]);
      return true;
    }
    if (type == typeof (BuffType[]))
    {
      BuffType[] buffTypeArray = obj as BuffType[];
      translator.PushTPSDataBuffType(L, buffTypeArray[index]);
      return true;
    }
    if (type == typeof (BuffCategory[]))
    {
      BuffCategory[] buffCategoryArray = obj as BuffCategory[];
      translator.PushTPSDataBuffCategory(L, buffCategoryArray[index]);
      return true;
    }
    if (type == typeof (StateType[]))
    {
      StateType[] stateTypeArray = obj as StateType[];
      translator.PushTPSDataStateType(L, stateTypeArray[index]);
      return true;
    }
    if (type == typeof (BuffFlag[]))
    {
      BuffFlag[] buffFlagArray = obj as BuffFlag[];
      translator.PushTPSDataBuffFlag(L, buffFlagArray[index]);
      return true;
    }
    if (type == typeof (BuffTag[]))
    {
      BuffTag[] buffTagArray = obj as BuffTag[];
      translator.PushTPSDataBuffTag(L, buffTagArray[index]);
      return true;
    }
    if (type == typeof (SkillAnimationType[]))
    {
      SkillAnimationType[] skillAnimationTypeArray = obj as SkillAnimationType[];
      translator.PushTPSDataSkillAnimationType(L, skillAnimationTypeArray[index]);
      return true;
    }
    if (type == typeof (MaterialType[]))
    {
      MaterialType[] materialTypeArray = obj as MaterialType[];
      translator.PushTPSDataMaterialType(L, materialTypeArray[index]);
      return true;
    }
    if (type == typeof (StoryContinue[]))
    {
      StoryContinue[] storyContinueArray = obj as StoryContinue[];
      translator.PushTPSDataStoryContinue(L, storyContinueArray[index]);
      return true;
    }
    if (type == typeof (LevelContinue[]))
    {
      LevelContinue[] levelContinueArray = obj as LevelContinue[];
      translator.PushTPSDataLevelContinue(L, levelContinueArray[index]);
      return true;
    }
    if (type == typeof (CollectionType[]))
    {
      CollectionType[] collectionTypeArray = obj as CollectionType[];
      translator.PushTPSDataCollectionType(L, collectionTypeArray[index]);
      return true;
    }
    if (type == typeof (EntryType[]))
    {
      EntryType[] entryTypeArray = obj as EntryType[];
      translator.PushTPSDataEntryType(L, entryTypeArray[index]);
      return true;
    }
    if (type == typeof (EntrySubType[]))
    {
      EntrySubType[] entrySubTypeArray = obj as EntrySubType[];
      translator.PushTPSDataEntrySubType(L, entrySubTypeArray[index]);
      return true;
    }
    if (type == typeof (AttributeType[]))
    {
      AttributeType[] attributeTypeArray = obj as AttributeType[];
      translator.PushTPSDataAttributeType(L, attributeTypeArray[index]);
      return true;
    }
    if (type == typeof (TimeCostEnergy[]))
    {
      TimeCostEnergy[] timeCostEnergyArray = obj as TimeCostEnergy[];
      translator.PushTPSDataTimeCostEnergy(L, timeCostEnergyArray[index]);
      return true;
    }
    if (type == typeof (TimeEnterCD[]))
    {
      TimeEnterCD[] timeEnterCdArray = obj as TimeEnterCD[];
      translator.PushTPSDataTimeEnterCD(L, timeEnterCdArray[index]);
      return true;
    }
    if (type == typeof (CheatAddExpType[]))
    {
      CheatAddExpType[] cheatAddExpTypeArray = obj as CheatAddExpType[];
      translator.PushTPSDataCheatAddExpType(L, cheatAddExpTypeArray[index]);
      return true;
    }
    if (type == typeof (PlayerAttributeType[]))
    {
      PlayerAttributeType[] playerAttributeTypeArray = obj as PlayerAttributeType[];
      translator.PushTPSDataPlayerAttributeType(L, playerAttributeTypeArray[index]);
      return true;
    }
    if (type == typeof (Cardgroup[]))
    {
      Cardgroup[] cardgroupArray = obj as Cardgroup[];
      translator.PushTPSDataCardgroup(L, cardgroupArray[index]);
      return true;
    }
    if (type == typeof (AchievementType[]))
    {
      AchievementType[] achievementTypeArray = obj as AchievementType[];
      translator.PushTPSDataAchievementType(L, achievementTypeArray[index]);
      return true;
    }
    if (type == typeof (TPSData.QuestType[]))
    {
      TPSData.QuestType[] questTypeArray = obj as TPSData.QuestType[];
      translator.PushTPSDataQuestType(L, questTypeArray[index]);
      return true;
    }
    if (type == typeof (QuestCategory[]))
    {
      QuestCategory[] questCategoryArray = obj as QuestCategory[];
      translator.PushTPSDataQuestCategory(L, questCategoryArray[index]);
      return true;
    }
    if (type == typeof (ConditionTag[]))
    {
      ConditionTag[] conditionTagArray = obj as ConditionTag[];
      translator.PushTPSDataConditionTag(L, conditionTagArray[index]);
      return true;
    }
    if (type == typeof (DungeonType[]))
    {
      DungeonType[] dungeonTypeArray = obj as DungeonType[];
      translator.PushTPSDataDungeonType(L, dungeonTypeArray[index]);
      return true;
    }
    if (type == typeof (DungeonStyle[]))
    {
      DungeonStyle[] dungeonStyleArray = obj as DungeonStyle[];
      translator.PushTPSDataDungeonStyle(L, dungeonStyleArray[index]);
      return true;
    }
    if (type == typeof (BrandType[]))
    {
      BrandType[] brandTypeArray = obj as BrandType[];
      translator.PushTPSDataBrandType(L, brandTypeArray[index]);
      return true;
    }
    if (type == typeof (ActionTag[]))
    {
      ActionTag[] actionTagArray = obj as ActionTag[];
      translator.PushTPSDataActionTag(L, actionTagArray[index]);
      return true;
    }
    if (type == typeof (MonitorName[]))
    {
      MonitorName[] monitorNameArray = obj as MonitorName[];
      translator.PushTPSDataMonitorName(L, monitorNameArray[index]);
      return true;
    }
    if (type == typeof (AchieveCategory[]))
    {
      AchieveCategory[] achieveCategoryArray = obj as AchieveCategory[];
      translator.PushTPSDataAchieveCategory(L, achieveCategoryArray[index]);
      return true;
    }
    if (type == typeof (StatsCategory[]))
    {
      StatsCategory[] statsCategoryArray = obj as StatsCategory[];
      translator.PushTPSDataStatsCategory(L, statsCategoryArray[index]);
      return true;
    }
    if (type == typeof (ShadowEffect[]))
    {
      ShadowEffect[] shadowEffectArray = obj as ShadowEffect[];
      translator.PushTPSDataShadowEffect(L, shadowEffectArray[index]);
      return true;
    }
    if (type == typeof (TutorialCondition[]))
    {
      TutorialCondition[] tutorialConditionArray = obj as TutorialCondition[];
      translator.PushTPSDataTutorialCondition(L, tutorialConditionArray[index]);
      return true;
    }
    if (type == typeof (RandomType[]))
    {
      RandomType[] randomTypeArray = obj as RandomType[];
      translator.PushTPSDataRandomType(L, randomTypeArray[index]);
      return true;
    }
    if (type == typeof (SizeType[]))
    {
      SizeType[] sizeTypeArray = obj as SizeType[];
      translator.PushTPSDataSizeType(L, sizeTypeArray[index]);
      return true;
    }
    if (type == typeof (RaceType[]))
    {
      RaceType[] raceTypeArray = obj as RaceType[];
      translator.PushTPSDataRaceType(L, raceTypeArray[index]);
      return true;
    }
    if (type == typeof (ElementFlag[]))
    {
      ElementFlag[] elementFlagArray = obj as ElementFlag[];
      translator.PushTPSDataElementFlag(L, elementFlagArray[index]);
      return true;
    }
    if (type == typeof (ElementType[]))
    {
      ElementType[] elementTypeArray = obj as ElementType[];
      translator.PushTPSDataElementType(L, elementTypeArray[index]);
      return true;
    }
    if (type == typeof (DmgTag[]))
    {
      DmgTag[] dmgTagArray = obj as DmgTag[];
      translator.PushTPSDataDmgTag(L, dmgTagArray[index]);
      return true;
    }
    if (type == typeof (CharLvType[]))
    {
      CharLvType[] charLvTypeArray = obj as CharLvType[];
      translator.PushTPSDataCharLvType(L, charLvTypeArray[index]);
      return true;
    }
    if (type == typeof (PoolType[]))
    {
      PoolType[] poolTypeArray = obj as PoolType[];
      translator.PushTPSDataPoolType(L, poolTypeArray[index]);
      return true;
    }
    if (type == typeof (PoolRule[]))
    {
      PoolRule[] poolRuleArray = obj as PoolRule[];
      translator.PushTPSDataPoolRule(L, poolRuleArray[index]);
      return true;
    }
    if (type == typeof (ItemCategory[]))
    {
      ItemCategory[] itemCategoryArray = obj as ItemCategory[];
      translator.PushTPSDataItemCategory(L, itemCategoryArray[index]);
      return true;
    }
    if (type == typeof (ChestFilter[]))
    {
      ChestFilter[] chestFilterArray = obj as ChestFilter[];
      translator.PushTPSDataChestFilter(L, chestFilterArray[index]);
      return true;
    }
    if (type == typeof (BoostSystem[]))
    {
      BoostSystem[] boostSystemArray = obj as BoostSystem[];
      translator.PushTPSDataBoostSystem(L, boostSystemArray[index]);
      return true;
    }
    if (type == typeof (ResourceClass[]))
    {
      ResourceClass[] resourceClassArray = obj as ResourceClass[];
      translator.PushTPSDataResourceClass(L, resourceClassArray[index]);
      return true;
    }
    if (type == typeof (CampType[]))
    {
      CampType[] campTypeArray = obj as CampType[];
      translator.PushTPSDataCampType(L, campTypeArray[index]);
      return true;
    }
    if (type == typeof (ItemType[]))
    {
      ItemType[] itemTypeArray = obj as ItemType[];
      translator.PushTPSDataItemType(L, itemTypeArray[index]);
      return true;
    }
    if (type == typeof (WildOfferCategory[]))
    {
      WildOfferCategory[] wildOfferCategoryArray = obj as WildOfferCategory[];
      translator.PushTPSDataWildOfferCategory(L, wildOfferCategoryArray[index]);
      return true;
    }
    if (type == typeof (WildOfferFilterAction[]))
    {
      WildOfferFilterAction[] offerFilterActionArray = obj as WildOfferFilterAction[];
      translator.PushTPSDataWildOfferFilterAction(L, offerFilterActionArray[index]);
      return true;
    }
    if (type == typeof (TipType[]))
    {
      TipType[] tipTypeArray = obj as TipType[];
      translator.PushTPSDataTipType(L, tipTypeArray[index]);
      return true;
    }
    if (type == typeof (ScheduleType[]))
    {
      ScheduleType[] scheduleTypeArray = obj as ScheduleType[];
      translator.PushTPSDataScheduleType(L, scheduleTypeArray[index]);
      return true;
    }
    if (type == typeof (ScheduleRunMode[]))
    {
      ScheduleRunMode[] scheduleRunModeArray = obj as ScheduleRunMode[];
      translator.PushTPSDataScheduleRunMode(L, scheduleRunModeArray[index]);
      return true;
    }
    if (type == typeof (ReputationType[]))
    {
      ReputationType[] reputationTypeArray = obj as ReputationType[];
      translator.PushTPSDataReputationType(L, reputationTypeArray[index]);
      return true;
    }
    if (type == typeof (TimeType[]))
    {
      TimeType[] timeTypeArray = obj as TimeType[];
      translator.PushTPSDataTimeType(L, timeTypeArray[index]);
      return true;
    }
    if (type == typeof (ReturnTimeType[]))
    {
      ReturnTimeType[] returnTimeTypeArray = obj as ReturnTimeType[];
      translator.PushTPSDataReturnTimeType(L, returnTimeTypeArray[index]);
      return true;
    }
    if (type == typeof (BuffValue[]))
    {
      BuffValue[] buffValueArray = obj as BuffValue[];
      translator.PushTPSDataBuffValue(L, buffValueArray[index]);
      return true;
    }
    if (type == typeof (StackMult[]))
    {
      StackMult[] stackMultArray = obj as StackMult[];
      translator.PushTPSDataStackMult(L, stackMultArray[index]);
      return true;
    }
    if (type == typeof (ItemInteractive[]))
    {
      ItemInteractive[] itemInteractiveArray = obj as ItemInteractive[];
      translator.PushTPSDataItemInteractive(L, itemInteractiveArray[index]);
      return true;
    }
    if (type == typeof (TPSData.Currency[]))
    {
      TPSData.Currency[] currencyArray = obj as TPSData.Currency[];
      translator.PushTPSDataCurrency(L, currencyArray[index]);
      return true;
    }
    if (type == typeof (ShopCategoryType[]))
    {
      ShopCategoryType[] shopCategoryTypeArray = obj as ShopCategoryType[];
      translator.PushTPSDataShopCategoryType(L, shopCategoryTypeArray[index]);
      return true;
    }
    if (type == typeof (ShopItemType[]))
    {
      ShopItemType[] shopItemTypeArray = obj as ShopItemType[];
      translator.PushTPSDataShopItemType(L, shopItemTypeArray[index]);
      return true;
    }
    if (type == typeof (ShopTabType[]))
    {
      ShopTabType[] shopTabTypeArray = obj as ShopTabType[];
      translator.PushTPSDataShopTabType(L, shopTabTypeArray[index]);
      return true;
    }
    if (type == typeof (DealStatus[]))
    {
      DealStatus[] dealStatusArray = obj as DealStatus[];
      translator.PushTPSDataDealStatus(L, dealStatusArray[index]);
      return true;
    }
    if (type == typeof (DealAction[]))
    {
      DealAction[] dealActionArray = obj as DealAction[];
      translator.PushTPSDataDealAction(L, dealActionArray[index]);
      return true;
    }
    if (type == typeof (BidStatus[]))
    {
      BidStatus[] bidStatusArray = obj as BidStatus[];
      translator.PushTPSDataBidStatus(L, bidStatusArray[index]);
      return true;
    }
    if (type == typeof (ChooseTarget[]))
    {
      ChooseTarget[] chooseTargetArray = obj as ChooseTarget[];
      translator.PushTPSDataChooseTarget(L, chooseTargetArray[index]);
      return true;
    }
    if (type == typeof (ChangeRule[]))
    {
      ChangeRule[] changeRuleArray = obj as ChangeRule[];
      translator.PushTPSDataChangeRule(L, changeRuleArray[index]);
      return true;
    }
    if (type == typeof (MoveDirection[]))
    {
      MoveDirection[] moveDirectionArray = obj as MoveDirection[];
      translator.PushTPSDataMoveDirection(L, moveDirectionArray[index]);
      return true;
    }
    if (type == typeof (TPSData.PointType[]))
    {
      TPSData.PointType[] pointTypeArray = obj as TPSData.PointType[];
      translator.PushTPSDataPointType(L, pointTypeArray[index]);
      return true;
    }
    if (type == typeof (CardType[]))
    {
      CardType[] cardTypeArray = obj as CardType[];
      translator.PushTPSDataCardType(L, cardTypeArray[index]);
      return true;
    }
    if (type == typeof (EntityType[]))
    {
      EntityType[] entityTypeArray = obj as EntityType[];
      translator.PushTPSDataEntityType(L, entityTypeArray[index]);
      return true;
    }
    if (type == typeof (ResourceType[]))
    {
      ResourceType[] resourceTypeArray = obj as ResourceType[];
      translator.PushTPSDataResourceType(L, resourceTypeArray[index]);
      return true;
    }
    if (type == typeof (TargetFlag[]))
    {
      TargetFlag[] targetFlagArray = obj as TargetFlag[];
      translator.PushTPSDataTargetFlag(L, targetFlagArray[index]);
      return true;
    }
    if (type == typeof (EntityFlag[]))
    {
      EntityFlag[] entityFlagArray = obj as EntityFlag[];
      translator.PushTPSDataEntityFlag(L, entityFlagArray[index]);
      return true;
    }
    if (type == typeof (EntityTag[]))
    {
      EntityTag[] entityTagArray = obj as EntityTag[];
      translator.PushTPSDataEntityTag(L, entityTagArray[index]);
      return true;
    }
    if (type == typeof (OperationType[]))
    {
      OperationType[] operationTypeArray = obj as OperationType[];
      translator.PushTPSDataOperationType(L, operationTypeArray[index]);
      return true;
    }
    if (type == typeof (DisableState[]))
    {
      DisableState[] disableStateArray = obj as DisableState[];
      translator.PushTPSDataDisableState(L, disableStateArray[index]);
      return true;
    }
    if (type == typeof (BodyTemplate[]))
    {
      BodyTemplate[] bodyTemplateArray = obj as BodyTemplate[];
      translator.PushTPSDataBodyTemplate(L, bodyTemplateArray[index]);
      return true;
    }
    if (type == typeof (ChapterType[]))
    {
      ChapterType[] chapterTypeArray = obj as ChapterType[];
      translator.PushTPSDataChapterType(L, chapterTypeArray[index]);
      return true;
    }
    if (type == typeof (ResourcesType[]))
    {
      ResourcesType[] resourcesTypeArray = obj as ResourcesType[];
      translator.PushTPSDataResourcesType(L, resourcesTypeArray[index]);
      return true;
    }
    if (type == typeof (LevelType[]))
    {
      LevelType[] levelTypeArray = obj as LevelType[];
      translator.PushTPSDataLevelType(L, levelTypeArray[index]);
      return true;
    }
    if (type == typeof (TPSData.NodeType[]))
    {
      TPSData.NodeType[] nodeTypeArray = obj as TPSData.NodeType[];
      translator.PushTPSDataNodeType(L, nodeTypeArray[index]);
      return true;
    }
    if (type == typeof (SubBuffType[]))
    {
      SubBuffType[] subBuffTypeArray = obj as SubBuffType[];
      translator.PushTPSDataSubBuffType(L, subBuffTypeArray[index]);
      return true;
    }
    if (type == typeof (SpawnerFlag[]))
    {
      SpawnerFlag[] spawnerFlagArray = obj as SpawnerFlag[];
      translator.PushTPSDataSpawnerFlag(L, spawnerFlagArray[index]);
      return true;
    }
    if (type == typeof (RoomFlag[]))
    {
      RoomFlag[] roomFlagArray = obj as RoomFlag[];
      translator.PushTPSDataRoomFlag(L, roomFlagArray[index]);
      return true;
    }
    if (type == typeof (ActivationType[]))
    {
      ActivationType[] activationTypeArray = obj as ActivationType[];
      translator.PushTPSDataActivationType(L, activationTypeArray[index]);
      return true;
    }
    if (type == typeof (CreditType[]))
    {
      CreditType[] creditTypeArray = obj as CreditType[];
      translator.PushTPSDataCreditType(L, creditTypeArray[index]);
      return true;
    }
    if (type == typeof (TPSData.AreaType[]))
    {
      TPSData.AreaType[] areaTypeArray = obj as TPSData.AreaType[];
      translator.PushTPSDataAreaType(L, areaTypeArray[index]);
      return true;
    }
    if (type == typeof (EnemyGetGold[]))
    {
      EnemyGetGold[] enemyGetGoldArray = obj as EnemyGetGold[];
      translator.PushTPSDataEnemyGetGold(L, enemyGetGoldArray[index]);
      return true;
    }
    if (type == typeof (TPSData.AnimationType[]))
    {
      TPSData.AnimationType[] animationTypeArray = obj as TPSData.AnimationType[];
      translator.PushTPSDataAnimationType(L, animationTypeArray[index]);
      return true;
    }
    if (type == typeof (AttachPointType[]))
    {
      AttachPointType[] attachPointTypeArray = obj as AttachPointType[];
      translator.PushTPSDataAttachPointType(L, attachPointTypeArray[index]);
      return true;
    }
    if (type == typeof (RewardType[]))
    {
      RewardType[] rewardTypeArray = obj as RewardType[];
      translator.PushTPSDataRewardType(L, rewardTypeArray[index]);
      return true;
    }
    if (type == typeof (AreaName[]))
    {
      AreaName[] areaNameArray = obj as AreaName[];
      translator.PushTPSDataAreaName(L, areaNameArray[index]);
      return true;
    }
    if (type == typeof (nRoomFlag[]))
    {
      nRoomFlag[] nRoomFlagArray = obj as nRoomFlag[];
      translator.PushTPSDatanRoomFlag(L, nRoomFlagArray[index]);
      return true;
    }
    if (type == typeof (SpawnerType[]))
    {
      SpawnerType[] spawnerTypeArray = obj as SpawnerType[];
      translator.PushTPSDataSpawnerType(L, spawnerTypeArray[index]);
      return true;
    }
    if (type == typeof (PointCost[]))
    {
      PointCost[] pointCostArray = obj as PointCost[];
      translator.PushTPSDataPointCost(L, pointCostArray[index]);
      return true;
    }
    if (type == typeof (LevelLootType[]))
    {
      LevelLootType[] levelLootTypeArray = obj as LevelLootType[];
      translator.PushTPSDataLevelLootType(L, levelLootTypeArray[index]);
      return true;
    }
    if (type == typeof (ProcessType[]))
    {
      ProcessType[] processTypeArray = obj as ProcessType[];
      translator.PushTPSDataProcessType(L, processTypeArray[index]);
      return true;
    }
    if (type == typeof (DialogueType[]))
    {
      DialogueType[] dialogueTypeArray = obj as DialogueType[];
      translator.PushTPSDataDialogueType(L, dialogueTypeArray[index]);
      return true;
    }
    if (type == typeof (TimelineType[]))
    {
      TimelineType[] timelineTypeArray = obj as TimelineType[];
      translator.PushTPSDataTimelineType(L, timelineTypeArray[index]);
      return true;
    }
    if (type == typeof (LevelEventType[]))
    {
      LevelEventType[] levelEventTypeArray = obj as LevelEventType[];
      translator.PushTPSDataLevelEventType(L, levelEventTypeArray[index]);
      return true;
    }
    if (type == typeof (ConditionPoints[]))
    {
      ConditionPoints[] conditionPointsArray = obj as ConditionPoints[];
      translator.PushTPSDataConditionPoints(L, conditionPointsArray[index]);
      return true;
    }
    if (type == typeof (EventCreditType[]))
    {
      EventCreditType[] eventCreditTypeArray = obj as EventCreditType[];
      translator.PushTPSDataEventCreditType(L, eventCreditTypeArray[index]);
      return true;
    }
    if (type == typeof (ControllerArea[]))
    {
      ControllerArea[] controllerAreaArray = obj as ControllerArea[];
      translator.PushTPSDataControllerArea(L, controllerAreaArray[index]);
      return true;
    }
    if (type == typeof (RoomType[]))
    {
      RoomType[] roomTypeArray = obj as RoomType[];
      translator.PushTPSDataRoomType(L, roomTypeArray[index]);
      return true;
    }
    if (type == typeof (UnitConvert[]))
    {
      UnitConvert[] unitConvertArray = obj as UnitConvert[];
      translator.PushTPSDataUnitConvert(L, unitConvertArray[index]);
      return true;
    }
    if (type == typeof (EnemyArea[]))
    {
      EnemyArea[] enemyAreaArray = obj as EnemyArea[];
      translator.PushTPSDataEnemyArea(L, enemyAreaArray[index]);
      return true;
    }
    if (type == typeof (SpawnerIncident[]))
    {
      SpawnerIncident[] spawnerIncidentArray = obj as SpawnerIncident[];
      translator.PushTPSDataSpawnerIncident(L, spawnerIncidentArray[index]);
      return true;
    }
    if (type == typeof (SurfaceType[]))
    {
      SurfaceType[] surfaceTypeArray = obj as SurfaceType[];
      translator.PushTPSDataSurfaceType(L, surfaceTypeArray[index]);
      return true;
    }
    if (type == typeof (TPSData.TokenType[]))
    {
      TPSData.TokenType[] tokenTypeArray = obj as TPSData.TokenType[];
      translator.PushTPSDataTokenType(L, tokenTypeArray[index]);
      return true;
    }
    if (type == typeof (BuffEffect[]))
    {
      BuffEffect[] buffEffectArray = obj as BuffEffect[];
      translator.PushTPSDataBuffEffect(L, buffEffectArray[index]);
      return true;
    }
    if (type == typeof (ModSide[]))
    {
      ModSide[] modSideArray = obj as ModSide[];
      translator.PushTPSDataModSide(L, modSideArray[index]);
      return true;
    }
    if (type == typeof (DoorType[]))
    {
      DoorType[] doorTypeArray = obj as DoorType[];
      translator.PushTPSDataDoorType(L, doorTypeArray[index]);
      return true;
    }
    if (type == typeof (DialogueEvent[]))
    {
      DialogueEvent[] dialogueEventArray = obj as DialogueEvent[];
      translator.PushTPSDataDialogueEvent(L, dialogueEventArray[index]);
      return true;
    }
    if (type == typeof (SkillSpeedType[]))
    {
      SkillSpeedType[] skillSpeedTypeArray = obj as SkillSpeedType[];
      translator.PushTPSDataSkillSpeedType(L, skillSpeedTypeArray[index]);
      return true;
    }
    if (type == typeof (SkillType[]))
    {
      SkillType[] skillTypeArray = obj as SkillType[];
      translator.PushTPSDataSkillType(L, skillTypeArray[index]);
      return true;
    }
    if (type == typeof (AchieveCompleteType[]))
    {
      AchieveCompleteType[] achieveCompleteTypeArray = obj as AchieveCompleteType[];
      translator.PushTPSDataAchieveCompleteType(L, achieveCompleteTypeArray[index]);
      return true;
    }
    if (type == typeof (ProgressType[]))
    {
      ProgressType[] progressTypeArray = obj as ProgressType[];
      translator.PushTPSDataProgressType(L, progressTypeArray[index]);
      return true;
    }
    if (type == typeof (LibraryType[]))
    {
      LibraryType[] libraryTypeArray = obj as LibraryType[];
      translator.PushTPSDataLibraryType(L, libraryTypeArray[index]);
      return true;
    }
    if (type == typeof (MailType[]))
    {
      MailType[] mailTypeArray = obj as MailType[];
      translator.PushTPSDataMailType(L, mailTypeArray[index]);
      return true;
    }
    if (type == typeof (MailTriggerEvent[]))
    {
      MailTriggerEvent[] mailTriggerEventArray = obj as MailTriggerEvent[];
      translator.PushTPSDataMailTriggerEvent(L, mailTriggerEventArray[index]);
      return true;
    }
    if (type == typeof (BoardType[]))
    {
      BoardType[] boardTypeArray = obj as BoardType[];
      translator.PushTPSDataBoardType(L, boardTypeArray[index]);
      return true;
    }
    if (type == typeof (BoardStyle[]))
    {
      BoardStyle[] boardStyleArray = obj as BoardStyle[];
      translator.PushTPSDataBoardStyle(L, boardStyleArray[index]);
      return true;
    }
    if (type == typeof (BlueprintCategory[]))
    {
      BlueprintCategory[] blueprintCategoryArray = obj as BlueprintCategory[];
      translator.PushTPSDataBlueprintCategory(L, blueprintCategoryArray[index]);
      return true;
    }
    if (type == typeof (GotoCategory[]))
    {
      GotoCategory[] gotoCategoryArray = obj as GotoCategory[];
      translator.PushTPSDataGotoCategory(L, gotoCategoryArray[index]);
      return true;
    }
    if (type == typeof (RuneType[]))
    {
      RuneType[] runeTypeArray = obj as RuneType[];
      translator.PushTPSDataRuneType(L, runeTypeArray[index]);
      return true;
    }
    if (type == typeof (HeadType[]))
    {
      HeadType[] headTypeArray = obj as HeadType[];
      translator.PushTPSDataHeadType(L, headTypeArray[index]);
      return true;
    }
    if (type == typeof (OnlyObjectType[]))
    {
      OnlyObjectType[] onlyObjectTypeArray = obj as OnlyObjectType[];
      translator.PushTPSDataOnlyObjectType(L, onlyObjectTypeArray[index]);
      return true;
    }
    if (type == typeof (InteractorType[]))
    {
      InteractorType[] interactorTypeArray = obj as InteractorType[];
      translator.PushTPSDataInteractorType(L, interactorTypeArray[index]);
      return true;
    }
    if (type == typeof (WaveType[]))
    {
      WaveType[] waveTypeArray = obj as WaveType[];
      translator.PushTPSDataWaveType(L, waveTypeArray[index]);
      return true;
    }
    if (type == typeof (WallaceType[]))
    {
      WallaceType[] wallaceTypeArray = obj as WallaceType[];
      translator.PushTPSDataWallaceType(L, wallaceTypeArray[index]);
      return true;
    }
    if (type == typeof (PuzzleType[]))
    {
      PuzzleType[] puzzleTypeArray = obj as PuzzleType[];
      translator.PushTPSDataPuzzleType(L, puzzleTypeArray[index]);
      return true;
    }
    if (type == typeof (RivenType[]))
    {
      RivenType[] rivenTypeArray = obj as RivenType[];
      translator.PushTPSDataRivenType(L, rivenTypeArray[index]);
      return true;
    }
    if (type == typeof (RivenEquipType[]))
    {
      RivenEquipType[] rivenEquipTypeArray = obj as RivenEquipType[];
      translator.PushTPSDataRivenEquipType(L, rivenEquipTypeArray[index]);
      return true;
    }
    if (type == typeof (ModValueMultApply[]))
    {
      ModValueMultApply[] modValueMultApplyArray = obj as ModValueMultApply[];
      translator.PushTPSDataModValueMultApply(L, modValueMultApplyArray[index]);
      return true;
    }
    if (type == typeof (ReloadType[]))
    {
      ReloadType[] reloadTypeArray = obj as ReloadType[];
      translator.PushTPSDataReloadType(L, reloadTypeArray[index]);
      return true;
    }
    if (type == typeof (NpcAreaName[]))
    {
      NpcAreaName[] npcAreaNameArray = obj as NpcAreaName[];
      translator.PushTPSDataNpcAreaName(L, npcAreaNameArray[index]);
      return true;
    }
    if (type == typeof (PolarityType[]))
    {
      PolarityType[] polarityTypeArray = obj as PolarityType[];
      translator.PushTPSDataPolarityType(L, polarityTypeArray[index]);
      return true;
    }
    if (type == typeof (ThreatType[]))
    {
      ThreatType[] threatTypeArray = obj as ThreatType[];
      translator.PushTPSDataThreatType(L, threatTypeArray[index]);
      return true;
    }
    if (type == typeof (LevelMechanicType[]))
    {
      LevelMechanicType[] levelMechanicTypeArray = obj as LevelMechanicType[];
      translator.PushTPSDataLevelMechanicType(L, levelMechanicTypeArray[index]);
      return true;
    }
    if (type == typeof (DamageType[]))
    {
      DamageType[] damageTypeArray = obj as DamageType[];
      translator.PushTPSDataDamageType(L, damageTypeArray[index]);
      return true;
    }
    if (type == typeof (FixMode[]))
    {
      FixMode[] fixModeArray = obj as FixMode[];
      translator.PushTPSDataFixMode(L, fixModeArray[index]);
      return true;
    }
    if (type == typeof (DataType[]))
    {
      DataType[] dataTypeArray = obj as DataType[];
      translator.PushTPSDataDataType(L, dataTypeArray[index]);
      return true;
    }
    if (type == typeof (ShdType[]))
    {
      ShdType[] shdTypeArray = obj as ShdType[];
      translator.PushTPSDataShdType(L, shdTypeArray[index]);
      return true;
    }
    if (type == typeof (UILevelMode[]))
    {
      UILevelMode[] uiLevelModeArray = obj as UILevelMode[];
      translator.PushTPSDataUILevelMode(L, uiLevelModeArray[index]);
      return true;
    }
    if (type == typeof (UILevelDrop[]))
    {
      UILevelDrop[] uiLevelDropArray = obj as UILevelDrop[];
      translator.PushTPSDataUILevelDrop(L, uiLevelDropArray[index]);
      return true;
    }
    if (type == typeof (CollectableType[]))
    {
      CollectableType[] collectableTypeArray = obj as CollectableType[];
      translator.PushTPSDataCollectableType(L, collectableTypeArray[index]);
      return true;
    }
    if (type == typeof (ResourceTag[]))
    {
      ResourceTag[] resourceTagArray = obj as ResourceTag[];
      translator.PushTPSDataResourceTag(L, resourceTagArray[index]);
      return true;
    }
    if (type == typeof (ExchangeTag[]))
    {
      ExchangeTag[] exchangeTagArray = obj as ExchangeTag[];
      translator.PushTPSDataExchangeTag(L, exchangeTagArray[index]);
      return true;
    }
    if (type == typeof (ExplorationTaskType[]))
    {
      ExplorationTaskType[] explorationTaskTypeArray = obj as ExplorationTaskType[];
      translator.PushTPSDataExplorationTaskType(L, explorationTaskTypeArray[index]);
      return true;
    }
    if (type == typeof (InteractionInfoFlag[]))
    {
      InteractionInfoFlag[] interactionInfoFlagArray = obj as InteractionInfoFlag[];
      translator.PushTPSDataInteractionInfoFlag(L, interactionInfoFlagArray[index]);
      return true;
    }
    if (type == typeof (ActivityType[]))
    {
      ActivityType[] activityTypeArray = obj as ActivityType[];
      translator.PushTPSDataActivityType(L, activityTypeArray[index]);
      return true;
    }
    if (type == typeof (LimitsType[]))
    {
      LimitsType[] limitsTypeArray = obj as LimitsType[];
      translator.PushTPSDataLimitsType(L, limitsTypeArray[index]);
      return true;
    }
    if (type == typeof (ObjectType[]))
    {
      ObjectType[] objectTypeArray = obj as ObjectType[];
      translator.PushTPSDataObjectType(L, objectTypeArray[index]);
      return true;
    }
    if (type == typeof (TrailEffectType[]))
    {
      TrailEffectType[] trailEffectTypeArray = obj as TrailEffectType[];
      translator.PushTPSDataTrailEffectType(L, trailEffectTypeArray[index]);
      return true;
    }
    if (type == typeof (AppearType[]))
    {
      AppearType[] appearTypeArray = obj as AppearType[];
      translator.PushTPSDataAppearType(L, appearTypeArray[index]);
      return true;
    }
    if (type == typeof (FireMode[]))
    {
      FireMode[] fireModeArray = obj as FireMode[];
      translator.PushTPSDataFireMode(L, fireModeArray[index]);
      return true;
    }
    if (type == typeof (GObjectType[]))
    {
      GObjectType[] gobjectTypeArray = obj as GObjectType[];
      translator.PushTPSDataGObjectType(L, gobjectTypeArray[index]);
      return true;
    }
    if (type == typeof (PushpinType[]))
    {
      PushpinType[] pushpinTypeArray = obj as PushpinType[];
      translator.PushTPSDataPushpinType(L, pushpinTypeArray[index]);
      return true;
    }
    if (type == typeof (WeaponType[]))
    {
      WeaponType[] weaponTypeArray = obj as WeaponType[];
      translator.PushTPSDataWeaponType(L, weaponTypeArray[index]);
      return true;
    }
    if (type == typeof (RogueRoomType[]))
    {
      RogueRoomType[] rogueRoomTypeArray = obj as RogueRoomType[];
      translator.PushTPSDataRogueRoomType(L, rogueRoomTypeArray[index]);
      return true;
    }
    if (type == typeof (SystemAttributeType[]))
    {
      SystemAttributeType[] systemAttributeTypeArray = obj as SystemAttributeType[];
      translator.PushTPSDataSystemAttributeType(L, systemAttributeTypeArray[index]);
      return true;
    }
    if (type == typeof (SystemAttributeFixType[]))
    {
      SystemAttributeFixType[] attributeFixTypeArray = obj as SystemAttributeFixType[];
      translator.PushTPSDataSystemAttributeFixType(L, attributeFixTypeArray[index]);
      return true;
    }
    if (type == typeof (QTEType[]))
    {
      QTEType[] qteTypeArray = obj as QTEType[];
      translator.PushTPSDataQTEType(L, qteTypeArray[index]);
      return true;
    }
    if (type == typeof (RoundType[]))
    {
      RoundType[] roundTypeArray = obj as RoundType[];
      translator.PushTPSDataRoundType(L, roundTypeArray[index]);
      return true;
    }
    if (type == typeof (GuildRoomType[]))
    {
      GuildRoomType[] guildRoomTypeArray = obj as GuildRoomType[];
      translator.PushTPSDataGuildRoomType(L, guildRoomTypeArray[index]);
      return true;
    }
    if (type == typeof (CustomizeType[]))
    {
      CustomizeType[] customizeTypeArray = obj as CustomizeType[];
      translator.PushTPSDataCustomizeType(L, customizeTypeArray[index]);
      return true;
    }
    if (type == typeof (DialogueAnimType[]))
    {
      DialogueAnimType[] dialogueAnimTypeArray = obj as DialogueAnimType[];
      translator.PushTPSDataDialogueAnimType(L, dialogueAnimTypeArray[index]);
      return true;
    }
    if (type == typeof (GuildMissionTag[]))
    {
      GuildMissionTag[] guildMissionTagArray = obj as GuildMissionTag[];
      translator.PushTPSDataGuildMissionTag(L, guildMissionTagArray[index]);
      return true;
    }
    if (type == typeof (PdaSystemBtnType[]))
    {
      PdaSystemBtnType[] pdaSystemBtnTypeArray = obj as PdaSystemBtnType[];
      translator.PushTPSDataPdaSystemBtnType(L, pdaSystemBtnTypeArray[index]);
      return true;
    }
    if (type == typeof (VoicePlayType[]))
    {
      VoicePlayType[] voicePlayTypeArray = obj as VoicePlayType[];
      translator.PushTPSDataVoicePlayType(L, voicePlayTypeArray[index]);
      return true;
    }
    if (type == typeof (GetShadowWayType[]))
    {
      GetShadowWayType[] getShadowWayTypeArray = obj as GetShadowWayType[];
      translator.PushTPSDataGetShadowWayType(L, getShadowWayTypeArray[index]);
      return true;
    }
    if (type == typeof (FurCategory[]))
    {
      FurCategory[] furCategoryArray = obj as FurCategory[];
      translator.PushTPSDataFurCategory(L, furCategoryArray[index]);
      return true;
    }
    if (type == typeof (FurSubCategory[]))
    {
      FurSubCategory[] furSubCategoryArray = obj as FurSubCategory[];
      translator.PushTPSDataFurSubCategory(L, furSubCategoryArray[index]);
      return true;
    }
    if (type == typeof (MapType[]))
    {
      MapType[] mapTypeArray = obj as MapType[];
      translator.PushTPSDataMapType(L, mapTypeArray[index]);
      return true;
    }
    if (type == typeof (CommonAccessoryPartType[]))
    {
      CommonAccessoryPartType[] accessoryPartTypeArray = obj as CommonAccessoryPartType[];
      translator.PushTPSDataCommonAccessoryPartType(L, accessoryPartTypeArray[index]);
      return true;
    }
    if (type == typeof (CommonAccessoryType[]))
    {
      CommonAccessoryType[] commonAccessoryTypeArray = obj as CommonAccessoryType[];
      translator.PushTPSDataCommonAccessoryType(L, commonAccessoryTypeArray[index]);
      return true;
    }
    if (type == typeof (ExpressionType[]))
    {
      ExpressionType[] expressionTypeArray = obj as ExpressionType[];
      translator.PushTPSDataExpressionType(L, expressionTypeArray[index]);
      return true;
    }
    if (type == typeof (ProductionTag[]))
    {
      ProductionTag[] productionTagArray = obj as ProductionTag[];
      translator.PushTPSDataProductionTag(L, productionTagArray[index]);
      return true;
    }
    if (type == typeof (RogueItemType[]))
    {
      RogueItemType[] rogueItemTypeArray = obj as RogueItemType[];
      translator.PushTPSDataRogueItemType(L, rogueItemTypeArray[index]);
      return true;
    }
    if (type == typeof (FactionType[]))
    {
      FactionType[] factionTypeArray = obj as FactionType[];
      translator.PushTPSDataFactionType(L, factionTypeArray[index]);
      return true;
    }
    if (type == typeof (SpawnerEvent[]))
    {
      SpawnerEvent[] spawnerEventArray = obj as SpawnerEvent[];
      translator.PushTPSDataSpawnerEvent(L, spawnerEventArray[index]);
      return true;
    }
    if (type == typeof (QuestionType[]))
    {
      QuestionType[] questionTypeArray = obj as QuestionType[];
      translator.PushTPSDataQuestionType(L, questionTypeArray[index]);
      return true;
    }
    if (type == typeof (DirectorType[]))
    {
      DirectorType[] directorTypeArray = obj as DirectorType[];
      translator.PushTPSDataDirectorType(L, directorTypeArray[index]);
      return true;
    }
    if (type == typeof (SkillIsFather[]))
    {
      SkillIsFather[] skillIsFatherArray = obj as SkillIsFather[];
      translator.PushTPSDataSkillIsFather(L, skillIsFatherArray[index]);
      return true;
    }
    if (type == typeof (ResearchTag[]))
    {
      ResearchTag[] researchTagArray = obj as ResearchTag[];
      translator.PushTPSDataResearchTag(L, researchTagArray[index]);
      return true;
    }
    if (type == typeof (DungeonAlternateType[]))
    {
      DungeonAlternateType[] dungeonAlternateTypeArray = obj as DungeonAlternateType[];
      translator.PushTPSDataDungeonAlternateType(L, dungeonAlternateTypeArray[index]);
      return true;
    }
    if (type == typeof (RogueRoomFlag[]))
    {
      RogueRoomFlag[] rogueRoomFlagArray = obj as RogueRoomFlag[];
      translator.PushTPSDataRogueRoomFlag(L, rogueRoomFlagArray[index]);
      return true;
    }
    if (type == typeof (FurBelong[]))
    {
      FurBelong[] furBelongArray = obj as FurBelong[];
      translator.PushTPSDataFurBelong(L, furBelongArray[index]);
      return true;
    }
    if (type == typeof (PetPartType[]))
    {
      PetPartType[] petPartTypeArray = obj as PetPartType[];
      translator.PushTPSDataPetPartType(L, petPartTypeArray[index]);
      return true;
    }
    if (type == typeof (BehaviorType[]))
    {
      BehaviorType[] behaviorTypeArray = obj as BehaviorType[];
      translator.PushTPSDataBehaviorType(L, behaviorTypeArray[index]);
      return true;
    }
    if (type == typeof (RGLCollectionType[]))
    {
      RGLCollectionType[] rglCollectionTypeArray = obj as RGLCollectionType[];
      translator.PushTPSDataRGLCollectionType(L, rglCollectionTypeArray[index]);
      return true;
    }
    if (type == typeof (RGLBehaviorLinkTag[]))
    {
      RGLBehaviorLinkTag[] rglBehaviorLinkTagArray = obj as RGLBehaviorLinkTag[];
      translator.PushTPSDataRGLBehaviorLinkTag(L, rglBehaviorLinkTagArray[index]);
      return true;
    }
    if (type == typeof (ProSuitSourceType[]))
    {
      ProSuitSourceType[] proSuitSourceTypeArray = obj as ProSuitSourceType[];
      translator.PushTPSDataProSuitSourceType(L, proSuitSourceTypeArray[index]);
      return true;
    }
    if (type == typeof (UIStyleEnum[]))
    {
      UIStyleEnum[] uiStyleEnumArray = obj as UIStyleEnum[];
      translator.PushTPSLuaFrameworkGameSettingAttributeUIStyleEnum(L, uiStyleEnumArray[index]);
      return true;
    }
    if (type == typeof (RenderStateType[]))
    {
      RenderStateType[] renderStateTypeArray = obj as RenderStateType[];
      translator.PushFrameRenderRenderStateType(L, renderStateTypeArray[index]);
      return true;
    }
    if (type == typeof (NetRspType[]))
    {
      NetRspType[] netRspTypeArray = obj as NetRspType[];
      translator.PushTPSNetNetRspType(L, netRspTypeArray[index]);
      return true;
    }
    if (type == typeof (NetworkState[]))
    {
      NetworkState[] networkStateArray = obj as NetworkState[];
      translator.PushTPSNetNetworkState(L, networkStateArray[index]);
      return true;
    }
    if (type == typeof (LuaDirty[]))
    {
      LuaDirty[] luaDirtyArray = obj as LuaDirty[];
      translator.PushTPSLuaLuaDirty(L, luaDirtyArray[index]);
      return true;
    }
    if (type == typeof (LuaBattleTargetEnum[]))
    {
      LuaBattleTargetEnum[] battleTargetEnumArray = obj as LuaBattleTargetEnum[];
      translator.PushTPSLuaLuaBattleTargetEnum(L, battleTargetEnumArray[index]);
      return true;
    }
    if (type == typeof (BuffFlagEnum[]))
    {
      BuffFlagEnum[] buffFlagEnumArray = obj as BuffFlagEnum[];
      translator.PushTPSLuaBuffFlagEnum(L, buffFlagEnumArray[index]);
      return true;
    }
    if (type == typeof (RelicShopEnum[]))
    {
      RelicShopEnum[] relicShopEnumArray = obj as RelicShopEnum[];
      translator.PushTPSLuaRelicShopEnum(L, relicShopEnumArray[index]);
      return true;
    }
    if (type == typeof (UseInterType[]))
    {
      UseInterType[] useInterTypeArray = obj as UseInterType[];
      translator.PushTPSLuaUseInterType(L, useInterTypeArray[index]);
      return true;
    }
    if (type == typeof (UIEvent[]))
    {
      UIEvent[] uiEventArray = obj as UIEvent[];
      translator.PushTPSLuaUIEvent(L, uiEventArray[index]);
      return true;
    }
    if (type == typeof (LayerType[]))
    {
      LayerType[] layerTypeArray = obj as LayerType[];
      translator.PushTPSLuaLayerType(L, layerTypeArray[index]);
      return true;
    }
    if (type == typeof (AttributeStateType[]))
    {
      AttributeStateType[] attributeStateTypeArray = obj as AttributeStateType[];
      translator.PushTPSRunTimeAttributeStateType(L, attributeStateTypeArray[index]);
      return true;
    }
    if (type == typeof (FireType[]))
    {
      FireType[] fireTypeArray = obj as FireType[];
      translator.PushTPSRunTimeFireType(L, fireTypeArray[index]);
      return true;
    }
    if (type == typeof (AccessoryType[]))
    {
      AccessoryType[] accessoryTypeArray = obj as AccessoryType[];
      translator.PushTPSRunTimeAccessoryType(L, accessoryTypeArray[index]);
      return true;
    }
    if (type == typeof (DamageSizeType[]))
    {
      DamageSizeType[] damageSizeTypeArray = obj as DamageSizeType[];
      translator.PushTPSRunTimeGameEventDamageSizeType(L, damageSizeTypeArray[index]);
      return true;
    }
    if (type == typeof (DamageTextMergeType[]))
    {
      DamageTextMergeType[] damageTextMergeTypeArray = obj as DamageTextMergeType[];
      translator.PushTPSRunTimeGameEventDamageTextMergeType(L, damageTextMergeTypeArray[index]);
      return true;
    }
    if (type == typeof (GameSettingTag[]))
    {
      GameSettingTag[] gameSettingTagArray = obj as GameSettingTag[];
      translator.PushTPSRunTimeGameEventGameSettingTag(L, gameSettingTagArray[index]);
      return true;
    }
    if (type == typeof (AspectRatioType[]))
    {
      AspectRatioType[] aspectRatioTypeArray = obj as AspectRatioType[];
      translator.PushTPSRunTimeGameEventAspectRatioType(L, aspectRatioTypeArray[index]);
      return true;
    }
    if (type == typeof (GlobalSensitiveType[]))
    {
      GlobalSensitiveType[] globalSensitiveTypeArray = obj as GlobalSensitiveType[];
      translator.PushTPSRunTimeGameEventGlobalSensitiveType(L, globalSensitiveTypeArray[index]);
      return true;
    }
    if (type == typeof (StageType[]))
    {
      StageType[] stageTypeArray = obj as StageType[];
      translator.PushTPSRunTimeQuestStageType(L, stageTypeArray[index]);
      return true;
    }
    if (type == typeof (FriendCampUnitType[]))
    {
      FriendCampUnitType[] friendCampUnitTypeArray = obj as FriendCampUnitType[];
      translator.PushTPSRunTimeAttributesFriendCampUnitType(L, friendCampUnitTypeArray[index]);
      return true;
    }
    if (type == typeof (CalculateOperateType[]))
    {
      CalculateOperateType[] calculateOperateTypeArray = obj as CalculateOperateType[];
      translator.PushTPSRunTimeBattleCalculateOperateType(L, calculateOperateTypeArray[index]);
      return true;
    }
    if (type == typeof (ExpType[]))
    {
      ExpType[] expTypeArray = obj as ExpType[];
      translator.PushTPSRunTimeBattleExpType(L, expTypeArray[index]);
      return true;
    }
    if (type == typeof (DerivedClass.TestEnumInner[]))
    {
      DerivedClass.TestEnumInner[] testEnumInnerArray = obj as DerivedClass.TestEnumInner[];
      translator.PushTutorialDerivedClassTestEnumInner(L, testEnumInnerArray[index]);
      return true;
    }
    if (type == typeof (AutoPlay[]))
    {
      AutoPlay[] autoPlayArray = obj as AutoPlay[];
      translator.PushDGTweeningAutoPlay(L, autoPlayArray[index]);
      return true;
    }
    if (type == typeof (AxisConstraint[]))
    {
      AxisConstraint[] axisConstraintArray = obj as AxisConstraint[];
      translator.PushDGTweeningAxisConstraint(L, axisConstraintArray[index]);
      return true;
    }
    if (type == typeof (Ease[]))
    {
      Ease[] easeArray = obj as Ease[];
      translator.PushDGTweeningEase(L, easeArray[index]);
      return true;
    }
    if (type == typeof (LogBehaviour[]))
    {
      LogBehaviour[] logBehaviourArray = obj as LogBehaviour[];
      translator.PushDGTweeningLogBehaviour(L, logBehaviourArray[index]);
      return true;
    }
    if (type == typeof (LoopType[]))
    {
      LoopType[] loopTypeArray = obj as LoopType[];
      translator.PushDGTweeningLoopType(L, loopTypeArray[index]);
      return true;
    }
    if (type == typeof (PathMode[]))
    {
      PathMode[] pathModeArray = obj as PathMode[];
      translator.PushDGTweeningPathMode(L, pathModeArray[index]);
      return true;
    }
    if (type == typeof (DG.Tweening.PathType[]))
    {
      DG.Tweening.PathType[] pathTypeArray = obj as DG.Tweening.PathType[];
      translator.PushDGTweeningPathType(L, pathTypeArray[index]);
      return true;
    }
    if (type == typeof (RotateMode[]))
    {
      RotateMode[] rotateModeArray = obj as RotateMode[];
      translator.PushDGTweeningRotateMode(L, rotateModeArray[index]);
      return true;
    }
    if (type == typeof (ScrambleMode[]))
    {
      ScrambleMode[] scrambleModeArray = obj as ScrambleMode[];
      translator.PushDGTweeningScrambleMode(L, scrambleModeArray[index]);
      return true;
    }
    if (type == typeof (TweenType[]))
    {
      TweenType[] tweenTypeArray = obj as TweenType[];
      translator.PushDGTweeningTweenType(L, tweenTypeArray[index]);
      return true;
    }
    if (type == typeof (DG.Tweening.UpdateType[]))
    {
      DG.Tweening.UpdateType[] updateTypeArray = obj as DG.Tweening.UpdateType[];
      translator.PushDGTweeningUpdateType(L, updateTypeArray[index]);
      return true;
    }
    if (type == typeof (RepeatType[]))
    {
      RepeatType[] repeatTypeArray = obj as RepeatType[];
      translator.PushRepeatType(L, repeatTypeArray[index]);
      return true;
    }
    if (type == typeof (HTTPMethods[]))
    {
      HTTPMethods[] httpMethodsArray = obj as HTTPMethods[];
      translator.PushBestHTTPHTTPMethods(L, httpMethodsArray[index]);
      return true;
    }
    if (type == typeof (HTTPRequestStates[]))
    {
      HTTPRequestStates[] httpRequestStatesArray = obj as HTTPRequestStates[];
      translator.PushBestHTTPHTTPRequestStates(L, httpRequestStatesArray[index]);
      return true;
    }
    if (!(type == typeof (AnimatorControllerParameterType[])))
      return false;
    AnimatorControllerParameterType[] controllerParameterTypeArray = obj as AnimatorControllerParameterType[];
    translator.PushUnityEngineAnimatorControllerParameterType(L, controllerParameterTypeArray[index]);
    return true;
  }

  internal static bool __tryArraySet(
    System.Type type,
    IntPtr L,
    ObjectTranslator translator,
    object obj,
    int array_idx,
    int obj_idx)
  {
    if (type == typeof (Vector2[]))
    {
      Vector2[] vector2Array = obj as Vector2[];
      translator.Get(L, obj_idx, out vector2Array[array_idx]);
      return true;
    }
    if (type == typeof (Vector3[]))
    {
      Vector3[] vector3Array = obj as Vector3[];
      translator.Get(L, obj_idx, out vector3Array[array_idx]);
      return true;
    }
    if (type == typeof (Vector4[]))
    {
      Vector4[] vector4Array = obj as Vector4[];
      translator.Get(L, obj_idx, out vector4Array[array_idx]);
      return true;
    }
    if (type == typeof (Color[]))
    {
      Color[] colorArray = obj as Color[];
      translator.Get(L, obj_idx, out colorArray[array_idx]);
      return true;
    }
    if (type == typeof (Quaternion[]))
    {
      Quaternion[] quaternionArray = obj as Quaternion[];
      translator.Get(L, obj_idx, out quaternionArray[array_idx]);
      return true;
    }
    if (type == typeof (Ray[]))
    {
      Ray[] rayArray = obj as Ray[];
      translator.Get(L, obj_idx, out rayArray[array_idx]);
      return true;
    }
    if (type == typeof (Bounds[]))
    {
      Bounds[] boundsArray = obj as Bounds[];
      translator.Get(L, obj_idx, out boundsArray[array_idx]);
      return true;
    }
    if (type == typeof (Ray2D[]))
    {
      Ray2D[] ray2DArray = obj as Ray2D[];
      translator.Get(L, obj_idx, out ray2DArray[array_idx]);
      return true;
    }
    if (type == typeof (CharaAccessoryData[]))
    {
      CharaAccessoryData[] charaAccessoryDataArray = obj as CharaAccessoryData[];
      translator.Get(L, obj_idx, out charaAccessoryDataArray[array_idx]);
      return true;
    }
    if (type == typeof (CharaModData[]))
    {
      CharaModData[] charaModDataArray = obj as CharaModData[];
      translator.Get(L, obj_idx, out charaModDataArray[array_idx]);
      return true;
    }
    if (type == typeof (RivenAttribute[]))
    {
      RivenAttribute[] rivenAttributeArray = obj as RivenAttribute[];
      translator.Get(L, obj_idx, out rivenAttributeArray[array_idx]);
      return true;
    }
    if (type == typeof (BuildItemData[]))
    {
      BuildItemData[] buildItemDataArray = obj as BuildItemData[];
      translator.Get(L, obj_idx, out buildItemDataArray[array_idx]);
      return true;
    }
    if (type == typeof (TPS.Lua.QuestData[]))
    {
      TPS.Lua.QuestData[] questDataArray = obj as TPS.Lua.QuestData[];
      translator.Get(L, obj_idx, out questDataArray[array_idx]);
      return true;
    }
    if (type == typeof (SkillTreeData[]))
    {
      SkillTreeData[] skillTreeDataArray = obj as SkillTreeData[];
      translator.Get(L, obj_idx, out skillTreeDataArray[array_idx]);
      return true;
    }
    if (type == typeof (SimpleItemData[]))
    {
      SimpleItemData[] simpleItemDataArray = obj as SimpleItemData[];
      translator.Get(L, obj_idx, out simpleItemDataArray[array_idx]);
      return true;
    }
    if (type == typeof (UnitFinalOutAttrResult[]))
    {
      UnitFinalOutAttrResult[] finalOutAttrResultArray = obj as UnitFinalOutAttrResult[];
      translator.Get(L, obj_idx, out finalOutAttrResultArray[array_idx]);
      return true;
    }
    if (type == typeof (KeywordBtnType[]))
    {
      KeywordBtnType[] keywordBtnTypeArray = obj as KeywordBtnType[];
      translator.Get(L, obj_idx, out keywordBtnTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (KeywordOperateType[]))
    {
      KeywordOperateType[] keywordOperateTypeArray = obj as KeywordOperateType[];
      translator.Get(L, obj_idx, out keywordOperateTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (GuideTipsType[]))
    {
      GuideTipsType[] guideTipsTypeArray = obj as GuideTipsType[];
      translator.Get(L, obj_idx, out guideTipsTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (CursorFlag[]))
    {
      CursorFlag[] cursorFlagArray = obj as CursorFlag[];
      translator.Get(L, obj_idx, out cursorFlagArray[array_idx]);
      return true;
    }
    if (type == typeof (AnimType[]))
    {
      AnimType[] animTypeArray = obj as AnimType[];
      translator.Get(L, obj_idx, out animTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (InterpType[]))
    {
      InterpType[] interpTypeArray = obj as InterpType[];
      translator.Get(L, obj_idx, out interpTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (InputUIEventType[]))
    {
      InputUIEventType[] inputUiEventTypeArray = obj as InputUIEventType[];
      translator.Get(L, obj_idx, out inputUiEventTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (TestEnum[]))
    {
      TestEnum[] testEnumArray = obj as TestEnum[];
      translator.Get(L, obj_idx, out testEnumArray[array_idx]);
      return true;
    }
    if (type == typeof (AnimationMode[]))
    {
      AnimationMode[] animationModeArray = obj as AnimationMode[];
      translator.Get(L, obj_idx, out animationModeArray[array_idx]);
      return true;
    }
    if (type == typeof (DroneType[]))
    {
      DroneType[] droneTypeArray = obj as DroneType[];
      translator.Get(L, obj_idx, out droneTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (EnmType[]))
    {
      EnmType[] enmTypeArray = obj as EnmType[];
      translator.Get(L, obj_idx, out enmTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (CampEnmType[]))
    {
      CampEnmType[] campEnmTypeArray = obj as CampEnmType[];
      translator.Get(L, obj_idx, out campEnmTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (SkillTag[]))
    {
      SkillTag[] skillTagArray = obj as SkillTag[];
      translator.Get(L, obj_idx, out skillTagArray[array_idx]);
      return true;
    }
    if (type == typeof (InkTag[]))
    {
      InkTag[] inkTagArray = obj as InkTag[];
      translator.Get(L, obj_idx, out inkTagArray[array_idx]);
      return true;
    }
    if (type == typeof (SceneCategory[]))
    {
      SceneCategory[] sceneCategoryArray = obj as SceneCategory[];
      translator.Get(L, obj_idx, out sceneCategoryArray[array_idx]);
      return true;
    }
    if (type == typeof (SortKey[]))
    {
      SortKey[] sortKeyArray = obj as SortKey[];
      translator.Get(L, obj_idx, out sortKeyArray[array_idx]);
      return true;
    }
    if (type == typeof (SceneType[]))
    {
      SceneType[] sceneTypeArray = obj as SceneType[];
      translator.Get(L, obj_idx, out sceneTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (SkillModule[]))
    {
      SkillModule[] skillModuleArray = obj as SkillModule[];
      translator.Get(L, obj_idx, out skillModuleArray[array_idx]);
      return true;
    }
    if (type == typeof (SkillInteractive[]))
    {
      SkillInteractive[] skillInteractiveArray = obj as SkillInteractive[];
      translator.Get(L, obj_idx, out skillInteractiveArray[array_idx]);
      return true;
    }
    if (type == typeof (SkillCost[]))
    {
      SkillCost[] skillCostArray = obj as SkillCost[];
      translator.Get(L, obj_idx, out skillCostArray[array_idx]);
      return true;
    }
    if (type == typeof (ModCardTrait[]))
    {
      ModCardTrait[] modCardTraitArray = obj as ModCardTrait[];
      translator.Get(L, obj_idx, out modCardTraitArray[array_idx]);
      return true;
    }
    if (type == typeof (BPQuestType[]))
    {
      BPQuestType[] bpQuestTypeArray = obj as BPQuestType[];
      translator.Get(L, obj_idx, out bpQuestTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (BountyType[]))
    {
      BountyType[] bountyTypeArray = obj as BountyType[];
      translator.Get(L, obj_idx, out bountyTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (LandMarkType[]))
    {
      LandMarkType[] landMarkTypeArray = obj as LandMarkType[];
      translator.Get(L, obj_idx, out landMarkTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (MarketShowCategory[]))
    {
      MarketShowCategory[] marketShowCategoryArray = obj as MarketShowCategory[];
      translator.Get(L, obj_idx, out marketShowCategoryArray[array_idx]);
      return true;
    }
    if (type == typeof (FilterType[]))
    {
      FilterType[] filterTypeArray = obj as FilterType[];
      translator.Get(L, obj_idx, out filterTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (SupportGroup[]))
    {
      SupportGroup[] supportGroupArray = obj as SupportGroup[];
      translator.Get(L, obj_idx, out supportGroupArray[array_idx]);
      return true;
    }
    if (type == typeof (EventTypeSystem[]))
    {
      EventTypeSystem[] eventTypeSystemArray = obj as EventTypeSystem[];
      translator.Get(L, obj_idx, out eventTypeSystemArray[array_idx]);
      return true;
    }
    if (type == typeof (EventStyle[]))
    {
      EventStyle[] eventStyleArray = obj as EventStyle[];
      translator.Get(L, obj_idx, out eventStyleArray[array_idx]);
      return true;
    }
    if (type == typeof (EventInfiniteTimeType[]))
    {
      EventInfiniteTimeType[] infiniteTimeTypeArray = obj as EventInfiniteTimeType[];
      translator.Get(L, obj_idx, out infiniteTimeTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (AfkTowerType[]))
    {
      AfkTowerType[] afkTowerTypeArray = obj as AfkTowerType[];
      translator.Get(L, obj_idx, out afkTowerTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (AfkTowerGroupType[]))
    {
      AfkTowerGroupType[] afkTowerGroupTypeArray = obj as AfkTowerGroupType[];
      translator.Get(L, obj_idx, out afkTowerGroupTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (TechTreeBuffType[]))
    {
      TechTreeBuffType[] techTreeBuffTypeArray = obj as TechTreeBuffType[];
      translator.Get(L, obj_idx, out techTreeBuffTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (ModType[]))
    {
      ModType[] modTypeArray = obj as ModType[];
      translator.Get(L, obj_idx, out modTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (ModCategory[]))
    {
      ModCategory[] modCategoryArray = obj as ModCategory[];
      translator.Get(L, obj_idx, out modCategoryArray[array_idx]);
      return true;
    }
    if (type == typeof (ModSlotType[]))
    {
      ModSlotType[] modSlotTypeArray = obj as ModSlotType[];
      translator.Get(L, obj_idx, out modSlotTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (BuffType[]))
    {
      BuffType[] buffTypeArray = obj as BuffType[];
      translator.Get(L, obj_idx, out buffTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (BuffCategory[]))
    {
      BuffCategory[] buffCategoryArray = obj as BuffCategory[];
      translator.Get(L, obj_idx, out buffCategoryArray[array_idx]);
      return true;
    }
    if (type == typeof (StateType[]))
    {
      StateType[] stateTypeArray = obj as StateType[];
      translator.Get(L, obj_idx, out stateTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (BuffFlag[]))
    {
      BuffFlag[] buffFlagArray = obj as BuffFlag[];
      translator.Get(L, obj_idx, out buffFlagArray[array_idx]);
      return true;
    }
    if (type == typeof (BuffTag[]))
    {
      BuffTag[] buffTagArray = obj as BuffTag[];
      translator.Get(L, obj_idx, out buffTagArray[array_idx]);
      return true;
    }
    if (type == typeof (SkillAnimationType[]))
    {
      SkillAnimationType[] skillAnimationTypeArray = obj as SkillAnimationType[];
      translator.Get(L, obj_idx, out skillAnimationTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (MaterialType[]))
    {
      MaterialType[] materialTypeArray = obj as MaterialType[];
      translator.Get(L, obj_idx, out materialTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (StoryContinue[]))
    {
      StoryContinue[] storyContinueArray = obj as StoryContinue[];
      translator.Get(L, obj_idx, out storyContinueArray[array_idx]);
      return true;
    }
    if (type == typeof (LevelContinue[]))
    {
      LevelContinue[] levelContinueArray = obj as LevelContinue[];
      translator.Get(L, obj_idx, out levelContinueArray[array_idx]);
      return true;
    }
    if (type == typeof (CollectionType[]))
    {
      CollectionType[] collectionTypeArray = obj as CollectionType[];
      translator.Get(L, obj_idx, out collectionTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (EntryType[]))
    {
      EntryType[] entryTypeArray = obj as EntryType[];
      translator.Get(L, obj_idx, out entryTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (EntrySubType[]))
    {
      EntrySubType[] entrySubTypeArray = obj as EntrySubType[];
      translator.Get(L, obj_idx, out entrySubTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (AttributeType[]))
    {
      AttributeType[] attributeTypeArray = obj as AttributeType[];
      translator.Get(L, obj_idx, out attributeTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (TimeCostEnergy[]))
    {
      TimeCostEnergy[] timeCostEnergyArray = obj as TimeCostEnergy[];
      translator.Get(L, obj_idx, out timeCostEnergyArray[array_idx]);
      return true;
    }
    if (type == typeof (TimeEnterCD[]))
    {
      TimeEnterCD[] timeEnterCdArray = obj as TimeEnterCD[];
      translator.Get(L, obj_idx, out timeEnterCdArray[array_idx]);
      return true;
    }
    if (type == typeof (CheatAddExpType[]))
    {
      CheatAddExpType[] cheatAddExpTypeArray = obj as CheatAddExpType[];
      translator.Get(L, obj_idx, out cheatAddExpTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (PlayerAttributeType[]))
    {
      PlayerAttributeType[] playerAttributeTypeArray = obj as PlayerAttributeType[];
      translator.Get(L, obj_idx, out playerAttributeTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (Cardgroup[]))
    {
      Cardgroup[] cardgroupArray = obj as Cardgroup[];
      translator.Get(L, obj_idx, out cardgroupArray[array_idx]);
      return true;
    }
    if (type == typeof (AchievementType[]))
    {
      AchievementType[] achievementTypeArray = obj as AchievementType[];
      translator.Get(L, obj_idx, out achievementTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (TPSData.QuestType[]))
    {
      TPSData.QuestType[] questTypeArray = obj as TPSData.QuestType[];
      translator.Get(L, obj_idx, out questTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (QuestCategory[]))
    {
      QuestCategory[] questCategoryArray = obj as QuestCategory[];
      translator.Get(L, obj_idx, out questCategoryArray[array_idx]);
      return true;
    }
    if (type == typeof (ConditionTag[]))
    {
      ConditionTag[] conditionTagArray = obj as ConditionTag[];
      translator.Get(L, obj_idx, out conditionTagArray[array_idx]);
      return true;
    }
    if (type == typeof (DungeonType[]))
    {
      DungeonType[] dungeonTypeArray = obj as DungeonType[];
      translator.Get(L, obj_idx, out dungeonTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (DungeonStyle[]))
    {
      DungeonStyle[] dungeonStyleArray = obj as DungeonStyle[];
      translator.Get(L, obj_idx, out dungeonStyleArray[array_idx]);
      return true;
    }
    if (type == typeof (BrandType[]))
    {
      BrandType[] brandTypeArray = obj as BrandType[];
      translator.Get(L, obj_idx, out brandTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (ActionTag[]))
    {
      ActionTag[] actionTagArray = obj as ActionTag[];
      translator.Get(L, obj_idx, out actionTagArray[array_idx]);
      return true;
    }
    if (type == typeof (MonitorName[]))
    {
      MonitorName[] monitorNameArray = obj as MonitorName[];
      translator.Get(L, obj_idx, out monitorNameArray[array_idx]);
      return true;
    }
    if (type == typeof (AchieveCategory[]))
    {
      AchieveCategory[] achieveCategoryArray = obj as AchieveCategory[];
      translator.Get(L, obj_idx, out achieveCategoryArray[array_idx]);
      return true;
    }
    if (type == typeof (StatsCategory[]))
    {
      StatsCategory[] statsCategoryArray = obj as StatsCategory[];
      translator.Get(L, obj_idx, out statsCategoryArray[array_idx]);
      return true;
    }
    if (type == typeof (ShadowEffect[]))
    {
      ShadowEffect[] shadowEffectArray = obj as ShadowEffect[];
      translator.Get(L, obj_idx, out shadowEffectArray[array_idx]);
      return true;
    }
    if (type == typeof (TutorialCondition[]))
    {
      TutorialCondition[] tutorialConditionArray = obj as TutorialCondition[];
      translator.Get(L, obj_idx, out tutorialConditionArray[array_idx]);
      return true;
    }
    if (type == typeof (RandomType[]))
    {
      RandomType[] randomTypeArray = obj as RandomType[];
      translator.Get(L, obj_idx, out randomTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (SizeType[]))
    {
      SizeType[] sizeTypeArray = obj as SizeType[];
      translator.Get(L, obj_idx, out sizeTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (RaceType[]))
    {
      RaceType[] raceTypeArray = obj as RaceType[];
      translator.Get(L, obj_idx, out raceTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (ElementFlag[]))
    {
      ElementFlag[] elementFlagArray = obj as ElementFlag[];
      translator.Get(L, obj_idx, out elementFlagArray[array_idx]);
      return true;
    }
    if (type == typeof (ElementType[]))
    {
      ElementType[] elementTypeArray = obj as ElementType[];
      translator.Get(L, obj_idx, out elementTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (DmgTag[]))
    {
      DmgTag[] dmgTagArray = obj as DmgTag[];
      translator.Get(L, obj_idx, out dmgTagArray[array_idx]);
      return true;
    }
    if (type == typeof (CharLvType[]))
    {
      CharLvType[] charLvTypeArray = obj as CharLvType[];
      translator.Get(L, obj_idx, out charLvTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (PoolType[]))
    {
      PoolType[] poolTypeArray = obj as PoolType[];
      translator.Get(L, obj_idx, out poolTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (PoolRule[]))
    {
      PoolRule[] poolRuleArray = obj as PoolRule[];
      translator.Get(L, obj_idx, out poolRuleArray[array_idx]);
      return true;
    }
    if (type == typeof (ItemCategory[]))
    {
      ItemCategory[] itemCategoryArray = obj as ItemCategory[];
      translator.Get(L, obj_idx, out itemCategoryArray[array_idx]);
      return true;
    }
    if (type == typeof (ChestFilter[]))
    {
      ChestFilter[] chestFilterArray = obj as ChestFilter[];
      translator.Get(L, obj_idx, out chestFilterArray[array_idx]);
      return true;
    }
    if (type == typeof (BoostSystem[]))
    {
      BoostSystem[] boostSystemArray = obj as BoostSystem[];
      translator.Get(L, obj_idx, out boostSystemArray[array_idx]);
      return true;
    }
    if (type == typeof (ResourceClass[]))
    {
      ResourceClass[] resourceClassArray = obj as ResourceClass[];
      translator.Get(L, obj_idx, out resourceClassArray[array_idx]);
      return true;
    }
    if (type == typeof (CampType[]))
    {
      CampType[] campTypeArray = obj as CampType[];
      translator.Get(L, obj_idx, out campTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (ItemType[]))
    {
      ItemType[] itemTypeArray = obj as ItemType[];
      translator.Get(L, obj_idx, out itemTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (WildOfferCategory[]))
    {
      WildOfferCategory[] wildOfferCategoryArray = obj as WildOfferCategory[];
      translator.Get(L, obj_idx, out wildOfferCategoryArray[array_idx]);
      return true;
    }
    if (type == typeof (WildOfferFilterAction[]))
    {
      WildOfferFilterAction[] offerFilterActionArray = obj as WildOfferFilterAction[];
      translator.Get(L, obj_idx, out offerFilterActionArray[array_idx]);
      return true;
    }
    if (type == typeof (TipType[]))
    {
      TipType[] tipTypeArray = obj as TipType[];
      translator.Get(L, obj_idx, out tipTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (ScheduleType[]))
    {
      ScheduleType[] scheduleTypeArray = obj as ScheduleType[];
      translator.Get(L, obj_idx, out scheduleTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (ScheduleRunMode[]))
    {
      ScheduleRunMode[] scheduleRunModeArray = obj as ScheduleRunMode[];
      translator.Get(L, obj_idx, out scheduleRunModeArray[array_idx]);
      return true;
    }
    if (type == typeof (ReputationType[]))
    {
      ReputationType[] reputationTypeArray = obj as ReputationType[];
      translator.Get(L, obj_idx, out reputationTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (TimeType[]))
    {
      TimeType[] timeTypeArray = obj as TimeType[];
      translator.Get(L, obj_idx, out timeTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (ReturnTimeType[]))
    {
      ReturnTimeType[] returnTimeTypeArray = obj as ReturnTimeType[];
      translator.Get(L, obj_idx, out returnTimeTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (BuffValue[]))
    {
      BuffValue[] buffValueArray = obj as BuffValue[];
      translator.Get(L, obj_idx, out buffValueArray[array_idx]);
      return true;
    }
    if (type == typeof (StackMult[]))
    {
      StackMult[] stackMultArray = obj as StackMult[];
      translator.Get(L, obj_idx, out stackMultArray[array_idx]);
      return true;
    }
    if (type == typeof (ItemInteractive[]))
    {
      ItemInteractive[] itemInteractiveArray = obj as ItemInteractive[];
      translator.Get(L, obj_idx, out itemInteractiveArray[array_idx]);
      return true;
    }
    if (type == typeof (TPSData.Currency[]))
    {
      TPSData.Currency[] currencyArray = obj as TPSData.Currency[];
      translator.Get(L, obj_idx, out currencyArray[array_idx]);
      return true;
    }
    if (type == typeof (ShopCategoryType[]))
    {
      ShopCategoryType[] shopCategoryTypeArray = obj as ShopCategoryType[];
      translator.Get(L, obj_idx, out shopCategoryTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (ShopItemType[]))
    {
      ShopItemType[] shopItemTypeArray = obj as ShopItemType[];
      translator.Get(L, obj_idx, out shopItemTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (ShopTabType[]))
    {
      ShopTabType[] shopTabTypeArray = obj as ShopTabType[];
      translator.Get(L, obj_idx, out shopTabTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (DealStatus[]))
    {
      DealStatus[] dealStatusArray = obj as DealStatus[];
      translator.Get(L, obj_idx, out dealStatusArray[array_idx]);
      return true;
    }
    if (type == typeof (DealAction[]))
    {
      DealAction[] dealActionArray = obj as DealAction[];
      translator.Get(L, obj_idx, out dealActionArray[array_idx]);
      return true;
    }
    if (type == typeof (BidStatus[]))
    {
      BidStatus[] bidStatusArray = obj as BidStatus[];
      translator.Get(L, obj_idx, out bidStatusArray[array_idx]);
      return true;
    }
    if (type == typeof (ChooseTarget[]))
    {
      ChooseTarget[] chooseTargetArray = obj as ChooseTarget[];
      translator.Get(L, obj_idx, out chooseTargetArray[array_idx]);
      return true;
    }
    if (type == typeof (ChangeRule[]))
    {
      ChangeRule[] changeRuleArray = obj as ChangeRule[];
      translator.Get(L, obj_idx, out changeRuleArray[array_idx]);
      return true;
    }
    if (type == typeof (MoveDirection[]))
    {
      MoveDirection[] moveDirectionArray = obj as MoveDirection[];
      translator.Get(L, obj_idx, out moveDirectionArray[array_idx]);
      return true;
    }
    if (type == typeof (TPSData.PointType[]))
    {
      TPSData.PointType[] pointTypeArray = obj as TPSData.PointType[];
      translator.Get(L, obj_idx, out pointTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (CardType[]))
    {
      CardType[] cardTypeArray = obj as CardType[];
      translator.Get(L, obj_idx, out cardTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (EntityType[]))
    {
      EntityType[] entityTypeArray = obj as EntityType[];
      translator.Get(L, obj_idx, out entityTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (ResourceType[]))
    {
      ResourceType[] resourceTypeArray = obj as ResourceType[];
      translator.Get(L, obj_idx, out resourceTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (TargetFlag[]))
    {
      TargetFlag[] targetFlagArray = obj as TargetFlag[];
      translator.Get(L, obj_idx, out targetFlagArray[array_idx]);
      return true;
    }
    if (type == typeof (EntityFlag[]))
    {
      EntityFlag[] entityFlagArray = obj as EntityFlag[];
      translator.Get(L, obj_idx, out entityFlagArray[array_idx]);
      return true;
    }
    if (type == typeof (EntityTag[]))
    {
      EntityTag[] entityTagArray = obj as EntityTag[];
      translator.Get(L, obj_idx, out entityTagArray[array_idx]);
      return true;
    }
    if (type == typeof (OperationType[]))
    {
      OperationType[] operationTypeArray = obj as OperationType[];
      translator.Get(L, obj_idx, out operationTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (DisableState[]))
    {
      DisableState[] disableStateArray = obj as DisableState[];
      translator.Get(L, obj_idx, out disableStateArray[array_idx]);
      return true;
    }
    if (type == typeof (BodyTemplate[]))
    {
      BodyTemplate[] bodyTemplateArray = obj as BodyTemplate[];
      translator.Get(L, obj_idx, out bodyTemplateArray[array_idx]);
      return true;
    }
    if (type == typeof (ChapterType[]))
    {
      ChapterType[] chapterTypeArray = obj as ChapterType[];
      translator.Get(L, obj_idx, out chapterTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (ResourcesType[]))
    {
      ResourcesType[] resourcesTypeArray = obj as ResourcesType[];
      translator.Get(L, obj_idx, out resourcesTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (LevelType[]))
    {
      LevelType[] levelTypeArray = obj as LevelType[];
      translator.Get(L, obj_idx, out levelTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (TPSData.NodeType[]))
    {
      TPSData.NodeType[] nodeTypeArray = obj as TPSData.NodeType[];
      translator.Get(L, obj_idx, out nodeTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (SubBuffType[]))
    {
      SubBuffType[] subBuffTypeArray = obj as SubBuffType[];
      translator.Get(L, obj_idx, out subBuffTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (SpawnerFlag[]))
    {
      SpawnerFlag[] spawnerFlagArray = obj as SpawnerFlag[];
      translator.Get(L, obj_idx, out spawnerFlagArray[array_idx]);
      return true;
    }
    if (type == typeof (RoomFlag[]))
    {
      RoomFlag[] roomFlagArray = obj as RoomFlag[];
      translator.Get(L, obj_idx, out roomFlagArray[array_idx]);
      return true;
    }
    if (type == typeof (ActivationType[]))
    {
      ActivationType[] activationTypeArray = obj as ActivationType[];
      translator.Get(L, obj_idx, out activationTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (CreditType[]))
    {
      CreditType[] creditTypeArray = obj as CreditType[];
      translator.Get(L, obj_idx, out creditTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (TPSData.AreaType[]))
    {
      TPSData.AreaType[] areaTypeArray = obj as TPSData.AreaType[];
      translator.Get(L, obj_idx, out areaTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (EnemyGetGold[]))
    {
      EnemyGetGold[] enemyGetGoldArray = obj as EnemyGetGold[];
      translator.Get(L, obj_idx, out enemyGetGoldArray[array_idx]);
      return true;
    }
    if (type == typeof (TPSData.AnimationType[]))
    {
      TPSData.AnimationType[] animationTypeArray = obj as TPSData.AnimationType[];
      translator.Get(L, obj_idx, out animationTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (AttachPointType[]))
    {
      AttachPointType[] attachPointTypeArray = obj as AttachPointType[];
      translator.Get(L, obj_idx, out attachPointTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (RewardType[]))
    {
      RewardType[] rewardTypeArray = obj as RewardType[];
      translator.Get(L, obj_idx, out rewardTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (AreaName[]))
    {
      AreaName[] areaNameArray = obj as AreaName[];
      translator.Get(L, obj_idx, out areaNameArray[array_idx]);
      return true;
    }
    if (type == typeof (nRoomFlag[]))
    {
      nRoomFlag[] nRoomFlagArray = obj as nRoomFlag[];
      translator.Get(L, obj_idx, out nRoomFlagArray[array_idx]);
      return true;
    }
    if (type == typeof (SpawnerType[]))
    {
      SpawnerType[] spawnerTypeArray = obj as SpawnerType[];
      translator.Get(L, obj_idx, out spawnerTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (PointCost[]))
    {
      PointCost[] pointCostArray = obj as PointCost[];
      translator.Get(L, obj_idx, out pointCostArray[array_idx]);
      return true;
    }
    if (type == typeof (LevelLootType[]))
    {
      LevelLootType[] levelLootTypeArray = obj as LevelLootType[];
      translator.Get(L, obj_idx, out levelLootTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (ProcessType[]))
    {
      ProcessType[] processTypeArray = obj as ProcessType[];
      translator.Get(L, obj_idx, out processTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (DialogueType[]))
    {
      DialogueType[] dialogueTypeArray = obj as DialogueType[];
      translator.Get(L, obj_idx, out dialogueTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (TimelineType[]))
    {
      TimelineType[] timelineTypeArray = obj as TimelineType[];
      translator.Get(L, obj_idx, out timelineTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (LevelEventType[]))
    {
      LevelEventType[] levelEventTypeArray = obj as LevelEventType[];
      translator.Get(L, obj_idx, out levelEventTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (ConditionPoints[]))
    {
      ConditionPoints[] conditionPointsArray = obj as ConditionPoints[];
      translator.Get(L, obj_idx, out conditionPointsArray[array_idx]);
      return true;
    }
    if (type == typeof (EventCreditType[]))
    {
      EventCreditType[] eventCreditTypeArray = obj as EventCreditType[];
      translator.Get(L, obj_idx, out eventCreditTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (ControllerArea[]))
    {
      ControllerArea[] controllerAreaArray = obj as ControllerArea[];
      translator.Get(L, obj_idx, out controllerAreaArray[array_idx]);
      return true;
    }
    if (type == typeof (RoomType[]))
    {
      RoomType[] roomTypeArray = obj as RoomType[];
      translator.Get(L, obj_idx, out roomTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (UnitConvert[]))
    {
      UnitConvert[] unitConvertArray = obj as UnitConvert[];
      translator.Get(L, obj_idx, out unitConvertArray[array_idx]);
      return true;
    }
    if (type == typeof (EnemyArea[]))
    {
      EnemyArea[] enemyAreaArray = obj as EnemyArea[];
      translator.Get(L, obj_idx, out enemyAreaArray[array_idx]);
      return true;
    }
    if (type == typeof (SpawnerIncident[]))
    {
      SpawnerIncident[] spawnerIncidentArray = obj as SpawnerIncident[];
      translator.Get(L, obj_idx, out spawnerIncidentArray[array_idx]);
      return true;
    }
    if (type == typeof (SurfaceType[]))
    {
      SurfaceType[] surfaceTypeArray = obj as SurfaceType[];
      translator.Get(L, obj_idx, out surfaceTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (TPSData.TokenType[]))
    {
      TPSData.TokenType[] tokenTypeArray = obj as TPSData.TokenType[];
      translator.Get(L, obj_idx, out tokenTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (BuffEffect[]))
    {
      BuffEffect[] buffEffectArray = obj as BuffEffect[];
      translator.Get(L, obj_idx, out buffEffectArray[array_idx]);
      return true;
    }
    if (type == typeof (ModSide[]))
    {
      ModSide[] modSideArray = obj as ModSide[];
      translator.Get(L, obj_idx, out modSideArray[array_idx]);
      return true;
    }
    if (type == typeof (DoorType[]))
    {
      DoorType[] doorTypeArray = obj as DoorType[];
      translator.Get(L, obj_idx, out doorTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (DialogueEvent[]))
    {
      DialogueEvent[] dialogueEventArray = obj as DialogueEvent[];
      translator.Get(L, obj_idx, out dialogueEventArray[array_idx]);
      return true;
    }
    if (type == typeof (SkillSpeedType[]))
    {
      SkillSpeedType[] skillSpeedTypeArray = obj as SkillSpeedType[];
      translator.Get(L, obj_idx, out skillSpeedTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (SkillType[]))
    {
      SkillType[] skillTypeArray = obj as SkillType[];
      translator.Get(L, obj_idx, out skillTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (AchieveCompleteType[]))
    {
      AchieveCompleteType[] achieveCompleteTypeArray = obj as AchieveCompleteType[];
      translator.Get(L, obj_idx, out achieveCompleteTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (ProgressType[]))
    {
      ProgressType[] progressTypeArray = obj as ProgressType[];
      translator.Get(L, obj_idx, out progressTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (LibraryType[]))
    {
      LibraryType[] libraryTypeArray = obj as LibraryType[];
      translator.Get(L, obj_idx, out libraryTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (MailType[]))
    {
      MailType[] mailTypeArray = obj as MailType[];
      translator.Get(L, obj_idx, out mailTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (MailTriggerEvent[]))
    {
      MailTriggerEvent[] mailTriggerEventArray = obj as MailTriggerEvent[];
      translator.Get(L, obj_idx, out mailTriggerEventArray[array_idx]);
      return true;
    }
    if (type == typeof (BoardType[]))
    {
      BoardType[] boardTypeArray = obj as BoardType[];
      translator.Get(L, obj_idx, out boardTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (BoardStyle[]))
    {
      BoardStyle[] boardStyleArray = obj as BoardStyle[];
      translator.Get(L, obj_idx, out boardStyleArray[array_idx]);
      return true;
    }
    if (type == typeof (BlueprintCategory[]))
    {
      BlueprintCategory[] blueprintCategoryArray = obj as BlueprintCategory[];
      translator.Get(L, obj_idx, out blueprintCategoryArray[array_idx]);
      return true;
    }
    if (type == typeof (GotoCategory[]))
    {
      GotoCategory[] gotoCategoryArray = obj as GotoCategory[];
      translator.Get(L, obj_idx, out gotoCategoryArray[array_idx]);
      return true;
    }
    if (type == typeof (RuneType[]))
    {
      RuneType[] runeTypeArray = obj as RuneType[];
      translator.Get(L, obj_idx, out runeTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (HeadType[]))
    {
      HeadType[] headTypeArray = obj as HeadType[];
      translator.Get(L, obj_idx, out headTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (OnlyObjectType[]))
    {
      OnlyObjectType[] onlyObjectTypeArray = obj as OnlyObjectType[];
      translator.Get(L, obj_idx, out onlyObjectTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (InteractorType[]))
    {
      InteractorType[] interactorTypeArray = obj as InteractorType[];
      translator.Get(L, obj_idx, out interactorTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (WaveType[]))
    {
      WaveType[] waveTypeArray = obj as WaveType[];
      translator.Get(L, obj_idx, out waveTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (WallaceType[]))
    {
      WallaceType[] wallaceTypeArray = obj as WallaceType[];
      translator.Get(L, obj_idx, out wallaceTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (PuzzleType[]))
    {
      PuzzleType[] puzzleTypeArray = obj as PuzzleType[];
      translator.Get(L, obj_idx, out puzzleTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (RivenType[]))
    {
      RivenType[] rivenTypeArray = obj as RivenType[];
      translator.Get(L, obj_idx, out rivenTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (RivenEquipType[]))
    {
      RivenEquipType[] rivenEquipTypeArray = obj as RivenEquipType[];
      translator.Get(L, obj_idx, out rivenEquipTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (ModValueMultApply[]))
    {
      ModValueMultApply[] modValueMultApplyArray = obj as ModValueMultApply[];
      translator.Get(L, obj_idx, out modValueMultApplyArray[array_idx]);
      return true;
    }
    if (type == typeof (ReloadType[]))
    {
      ReloadType[] reloadTypeArray = obj as ReloadType[];
      translator.Get(L, obj_idx, out reloadTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (NpcAreaName[]))
    {
      NpcAreaName[] npcAreaNameArray = obj as NpcAreaName[];
      translator.Get(L, obj_idx, out npcAreaNameArray[array_idx]);
      return true;
    }
    if (type == typeof (PolarityType[]))
    {
      PolarityType[] polarityTypeArray = obj as PolarityType[];
      translator.Get(L, obj_idx, out polarityTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (ThreatType[]))
    {
      ThreatType[] threatTypeArray = obj as ThreatType[];
      translator.Get(L, obj_idx, out threatTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (LevelMechanicType[]))
    {
      LevelMechanicType[] levelMechanicTypeArray = obj as LevelMechanicType[];
      translator.Get(L, obj_idx, out levelMechanicTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (DamageType[]))
    {
      DamageType[] damageTypeArray = obj as DamageType[];
      translator.Get(L, obj_idx, out damageTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (FixMode[]))
    {
      FixMode[] fixModeArray = obj as FixMode[];
      translator.Get(L, obj_idx, out fixModeArray[array_idx]);
      return true;
    }
    if (type == typeof (DataType[]))
    {
      DataType[] dataTypeArray = obj as DataType[];
      translator.Get(L, obj_idx, out dataTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (ShdType[]))
    {
      ShdType[] shdTypeArray = obj as ShdType[];
      translator.Get(L, obj_idx, out shdTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (UILevelMode[]))
    {
      UILevelMode[] uiLevelModeArray = obj as UILevelMode[];
      translator.Get(L, obj_idx, out uiLevelModeArray[array_idx]);
      return true;
    }
    if (type == typeof (UILevelDrop[]))
    {
      UILevelDrop[] uiLevelDropArray = obj as UILevelDrop[];
      translator.Get(L, obj_idx, out uiLevelDropArray[array_idx]);
      return true;
    }
    if (type == typeof (CollectableType[]))
    {
      CollectableType[] collectableTypeArray = obj as CollectableType[];
      translator.Get(L, obj_idx, out collectableTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (ResourceTag[]))
    {
      ResourceTag[] resourceTagArray = obj as ResourceTag[];
      translator.Get(L, obj_idx, out resourceTagArray[array_idx]);
      return true;
    }
    if (type == typeof (ExchangeTag[]))
    {
      ExchangeTag[] exchangeTagArray = obj as ExchangeTag[];
      translator.Get(L, obj_idx, out exchangeTagArray[array_idx]);
      return true;
    }
    if (type == typeof (ExplorationTaskType[]))
    {
      ExplorationTaskType[] explorationTaskTypeArray = obj as ExplorationTaskType[];
      translator.Get(L, obj_idx, out explorationTaskTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (InteractionInfoFlag[]))
    {
      InteractionInfoFlag[] interactionInfoFlagArray = obj as InteractionInfoFlag[];
      translator.Get(L, obj_idx, out interactionInfoFlagArray[array_idx]);
      return true;
    }
    if (type == typeof (ActivityType[]))
    {
      ActivityType[] activityTypeArray = obj as ActivityType[];
      translator.Get(L, obj_idx, out activityTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (LimitsType[]))
    {
      LimitsType[] limitsTypeArray = obj as LimitsType[];
      translator.Get(L, obj_idx, out limitsTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (ObjectType[]))
    {
      ObjectType[] objectTypeArray = obj as ObjectType[];
      translator.Get(L, obj_idx, out objectTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (TrailEffectType[]))
    {
      TrailEffectType[] trailEffectTypeArray = obj as TrailEffectType[];
      translator.Get(L, obj_idx, out trailEffectTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (AppearType[]))
    {
      AppearType[] appearTypeArray = obj as AppearType[];
      translator.Get(L, obj_idx, out appearTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (FireMode[]))
    {
      FireMode[] fireModeArray = obj as FireMode[];
      translator.Get(L, obj_idx, out fireModeArray[array_idx]);
      return true;
    }
    if (type == typeof (GObjectType[]))
    {
      GObjectType[] gobjectTypeArray = obj as GObjectType[];
      translator.Get(L, obj_idx, out gobjectTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (PushpinType[]))
    {
      PushpinType[] pushpinTypeArray = obj as PushpinType[];
      translator.Get(L, obj_idx, out pushpinTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (WeaponType[]))
    {
      WeaponType[] weaponTypeArray = obj as WeaponType[];
      translator.Get(L, obj_idx, out weaponTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (RogueRoomType[]))
    {
      RogueRoomType[] rogueRoomTypeArray = obj as RogueRoomType[];
      translator.Get(L, obj_idx, out rogueRoomTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (SystemAttributeType[]))
    {
      SystemAttributeType[] systemAttributeTypeArray = obj as SystemAttributeType[];
      translator.Get(L, obj_idx, out systemAttributeTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (SystemAttributeFixType[]))
    {
      SystemAttributeFixType[] attributeFixTypeArray = obj as SystemAttributeFixType[];
      translator.Get(L, obj_idx, out attributeFixTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (QTEType[]))
    {
      QTEType[] qteTypeArray = obj as QTEType[];
      translator.Get(L, obj_idx, out qteTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (RoundType[]))
    {
      RoundType[] roundTypeArray = obj as RoundType[];
      translator.Get(L, obj_idx, out roundTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (GuildRoomType[]))
    {
      GuildRoomType[] guildRoomTypeArray = obj as GuildRoomType[];
      translator.Get(L, obj_idx, out guildRoomTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (CustomizeType[]))
    {
      CustomizeType[] customizeTypeArray = obj as CustomizeType[];
      translator.Get(L, obj_idx, out customizeTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (DialogueAnimType[]))
    {
      DialogueAnimType[] dialogueAnimTypeArray = obj as DialogueAnimType[];
      translator.Get(L, obj_idx, out dialogueAnimTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (GuildMissionTag[]))
    {
      GuildMissionTag[] guildMissionTagArray = obj as GuildMissionTag[];
      translator.Get(L, obj_idx, out guildMissionTagArray[array_idx]);
      return true;
    }
    if (type == typeof (PdaSystemBtnType[]))
    {
      PdaSystemBtnType[] pdaSystemBtnTypeArray = obj as PdaSystemBtnType[];
      translator.Get(L, obj_idx, out pdaSystemBtnTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (VoicePlayType[]))
    {
      VoicePlayType[] voicePlayTypeArray = obj as VoicePlayType[];
      translator.Get(L, obj_idx, out voicePlayTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (GetShadowWayType[]))
    {
      GetShadowWayType[] getShadowWayTypeArray = obj as GetShadowWayType[];
      translator.Get(L, obj_idx, out getShadowWayTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (FurCategory[]))
    {
      FurCategory[] furCategoryArray = obj as FurCategory[];
      translator.Get(L, obj_idx, out furCategoryArray[array_idx]);
      return true;
    }
    if (type == typeof (FurSubCategory[]))
    {
      FurSubCategory[] furSubCategoryArray = obj as FurSubCategory[];
      translator.Get(L, obj_idx, out furSubCategoryArray[array_idx]);
      return true;
    }
    if (type == typeof (MapType[]))
    {
      MapType[] mapTypeArray = obj as MapType[];
      translator.Get(L, obj_idx, out mapTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (CommonAccessoryPartType[]))
    {
      CommonAccessoryPartType[] accessoryPartTypeArray = obj as CommonAccessoryPartType[];
      translator.Get(L, obj_idx, out accessoryPartTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (CommonAccessoryType[]))
    {
      CommonAccessoryType[] commonAccessoryTypeArray = obj as CommonAccessoryType[];
      translator.Get(L, obj_idx, out commonAccessoryTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (ExpressionType[]))
    {
      ExpressionType[] expressionTypeArray = obj as ExpressionType[];
      translator.Get(L, obj_idx, out expressionTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (ProductionTag[]))
    {
      ProductionTag[] productionTagArray = obj as ProductionTag[];
      translator.Get(L, obj_idx, out productionTagArray[array_idx]);
      return true;
    }
    if (type == typeof (RogueItemType[]))
    {
      RogueItemType[] rogueItemTypeArray = obj as RogueItemType[];
      translator.Get(L, obj_idx, out rogueItemTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (FactionType[]))
    {
      FactionType[] factionTypeArray = obj as FactionType[];
      translator.Get(L, obj_idx, out factionTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (SpawnerEvent[]))
    {
      SpawnerEvent[] spawnerEventArray = obj as SpawnerEvent[];
      translator.Get(L, obj_idx, out spawnerEventArray[array_idx]);
      return true;
    }
    if (type == typeof (QuestionType[]))
    {
      QuestionType[] questionTypeArray = obj as QuestionType[];
      translator.Get(L, obj_idx, out questionTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (DirectorType[]))
    {
      DirectorType[] directorTypeArray = obj as DirectorType[];
      translator.Get(L, obj_idx, out directorTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (SkillIsFather[]))
    {
      SkillIsFather[] skillIsFatherArray = obj as SkillIsFather[];
      translator.Get(L, obj_idx, out skillIsFatherArray[array_idx]);
      return true;
    }
    if (type == typeof (ResearchTag[]))
    {
      ResearchTag[] researchTagArray = obj as ResearchTag[];
      translator.Get(L, obj_idx, out researchTagArray[array_idx]);
      return true;
    }
    if (type == typeof (DungeonAlternateType[]))
    {
      DungeonAlternateType[] dungeonAlternateTypeArray = obj as DungeonAlternateType[];
      translator.Get(L, obj_idx, out dungeonAlternateTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (RogueRoomFlag[]))
    {
      RogueRoomFlag[] rogueRoomFlagArray = obj as RogueRoomFlag[];
      translator.Get(L, obj_idx, out rogueRoomFlagArray[array_idx]);
      return true;
    }
    if (type == typeof (FurBelong[]))
    {
      FurBelong[] furBelongArray = obj as FurBelong[];
      translator.Get(L, obj_idx, out furBelongArray[array_idx]);
      return true;
    }
    if (type == typeof (PetPartType[]))
    {
      PetPartType[] petPartTypeArray = obj as PetPartType[];
      translator.Get(L, obj_idx, out petPartTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (BehaviorType[]))
    {
      BehaviorType[] behaviorTypeArray = obj as BehaviorType[];
      translator.Get(L, obj_idx, out behaviorTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (RGLCollectionType[]))
    {
      RGLCollectionType[] rglCollectionTypeArray = obj as RGLCollectionType[];
      translator.Get(L, obj_idx, out rglCollectionTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (RGLBehaviorLinkTag[]))
    {
      RGLBehaviorLinkTag[] rglBehaviorLinkTagArray = obj as RGLBehaviorLinkTag[];
      translator.Get(L, obj_idx, out rglBehaviorLinkTagArray[array_idx]);
      return true;
    }
    if (type == typeof (ProSuitSourceType[]))
    {
      ProSuitSourceType[] proSuitSourceTypeArray = obj as ProSuitSourceType[];
      translator.Get(L, obj_idx, out proSuitSourceTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (UIStyleEnum[]))
    {
      UIStyleEnum[] uiStyleEnumArray = obj as UIStyleEnum[];
      translator.Get(L, obj_idx, out uiStyleEnumArray[array_idx]);
      return true;
    }
    if (type == typeof (RenderStateType[]))
    {
      RenderStateType[] renderStateTypeArray = obj as RenderStateType[];
      translator.Get(L, obj_idx, out renderStateTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (NetRspType[]))
    {
      NetRspType[] netRspTypeArray = obj as NetRspType[];
      translator.Get(L, obj_idx, out netRspTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (NetworkState[]))
    {
      NetworkState[] networkStateArray = obj as NetworkState[];
      translator.Get(L, obj_idx, out networkStateArray[array_idx]);
      return true;
    }
    if (type == typeof (LuaDirty[]))
    {
      LuaDirty[] luaDirtyArray = obj as LuaDirty[];
      translator.Get(L, obj_idx, out luaDirtyArray[array_idx]);
      return true;
    }
    if (type == typeof (LuaBattleTargetEnum[]))
    {
      LuaBattleTargetEnum[] battleTargetEnumArray = obj as LuaBattleTargetEnum[];
      translator.Get(L, obj_idx, out battleTargetEnumArray[array_idx]);
      return true;
    }
    if (type == typeof (BuffFlagEnum[]))
    {
      BuffFlagEnum[] buffFlagEnumArray = obj as BuffFlagEnum[];
      translator.Get(L, obj_idx, out buffFlagEnumArray[array_idx]);
      return true;
    }
    if (type == typeof (RelicShopEnum[]))
    {
      RelicShopEnum[] relicShopEnumArray = obj as RelicShopEnum[];
      translator.Get(L, obj_idx, out relicShopEnumArray[array_idx]);
      return true;
    }
    if (type == typeof (UseInterType[]))
    {
      UseInterType[] useInterTypeArray = obj as UseInterType[];
      translator.Get(L, obj_idx, out useInterTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (UIEvent[]))
    {
      UIEvent[] uiEventArray = obj as UIEvent[];
      translator.Get(L, obj_idx, out uiEventArray[array_idx]);
      return true;
    }
    if (type == typeof (LayerType[]))
    {
      LayerType[] layerTypeArray = obj as LayerType[];
      translator.Get(L, obj_idx, out layerTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (AttributeStateType[]))
    {
      AttributeStateType[] attributeStateTypeArray = obj as AttributeStateType[];
      translator.Get(L, obj_idx, out attributeStateTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (FireType[]))
    {
      FireType[] fireTypeArray = obj as FireType[];
      translator.Get(L, obj_idx, out fireTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (AccessoryType[]))
    {
      AccessoryType[] accessoryTypeArray = obj as AccessoryType[];
      translator.Get(L, obj_idx, out accessoryTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (DamageSizeType[]))
    {
      DamageSizeType[] damageSizeTypeArray = obj as DamageSizeType[];
      translator.Get(L, obj_idx, out damageSizeTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (DamageTextMergeType[]))
    {
      DamageTextMergeType[] damageTextMergeTypeArray = obj as DamageTextMergeType[];
      translator.Get(L, obj_idx, out damageTextMergeTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (GameSettingTag[]))
    {
      GameSettingTag[] gameSettingTagArray = obj as GameSettingTag[];
      translator.Get(L, obj_idx, out gameSettingTagArray[array_idx]);
      return true;
    }
    if (type == typeof (AspectRatioType[]))
    {
      AspectRatioType[] aspectRatioTypeArray = obj as AspectRatioType[];
      translator.Get(L, obj_idx, out aspectRatioTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (GlobalSensitiveType[]))
    {
      GlobalSensitiveType[] globalSensitiveTypeArray = obj as GlobalSensitiveType[];
      translator.Get(L, obj_idx, out globalSensitiveTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (StageType[]))
    {
      StageType[] stageTypeArray = obj as StageType[];
      translator.Get(L, obj_idx, out stageTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (FriendCampUnitType[]))
    {
      FriendCampUnitType[] friendCampUnitTypeArray = obj as FriendCampUnitType[];
      translator.Get(L, obj_idx, out friendCampUnitTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (CalculateOperateType[]))
    {
      CalculateOperateType[] calculateOperateTypeArray = obj as CalculateOperateType[];
      translator.Get(L, obj_idx, out calculateOperateTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (ExpType[]))
    {
      ExpType[] expTypeArray = obj as ExpType[];
      translator.Get(L, obj_idx, out expTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (DerivedClass.TestEnumInner[]))
    {
      DerivedClass.TestEnumInner[] testEnumInnerArray = obj as DerivedClass.TestEnumInner[];
      translator.Get(L, obj_idx, out testEnumInnerArray[array_idx]);
      return true;
    }
    if (type == typeof (AutoPlay[]))
    {
      AutoPlay[] autoPlayArray = obj as AutoPlay[];
      translator.Get(L, obj_idx, out autoPlayArray[array_idx]);
      return true;
    }
    if (type == typeof (AxisConstraint[]))
    {
      AxisConstraint[] axisConstraintArray = obj as AxisConstraint[];
      translator.Get(L, obj_idx, out axisConstraintArray[array_idx]);
      return true;
    }
    if (type == typeof (Ease[]))
    {
      Ease[] easeArray = obj as Ease[];
      translator.Get(L, obj_idx, out easeArray[array_idx]);
      return true;
    }
    if (type == typeof (LogBehaviour[]))
    {
      LogBehaviour[] logBehaviourArray = obj as LogBehaviour[];
      translator.Get(L, obj_idx, out logBehaviourArray[array_idx]);
      return true;
    }
    if (type == typeof (LoopType[]))
    {
      LoopType[] loopTypeArray = obj as LoopType[];
      translator.Get(L, obj_idx, out loopTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (PathMode[]))
    {
      PathMode[] pathModeArray = obj as PathMode[];
      translator.Get(L, obj_idx, out pathModeArray[array_idx]);
      return true;
    }
    if (type == typeof (DG.Tweening.PathType[]))
    {
      DG.Tweening.PathType[] pathTypeArray = obj as DG.Tweening.PathType[];
      translator.Get(L, obj_idx, out pathTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (RotateMode[]))
    {
      RotateMode[] rotateModeArray = obj as RotateMode[];
      translator.Get(L, obj_idx, out rotateModeArray[array_idx]);
      return true;
    }
    if (type == typeof (ScrambleMode[]))
    {
      ScrambleMode[] scrambleModeArray = obj as ScrambleMode[];
      translator.Get(L, obj_idx, out scrambleModeArray[array_idx]);
      return true;
    }
    if (type == typeof (TweenType[]))
    {
      TweenType[] tweenTypeArray = obj as TweenType[];
      translator.Get(L, obj_idx, out tweenTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (DG.Tweening.UpdateType[]))
    {
      DG.Tweening.UpdateType[] updateTypeArray = obj as DG.Tweening.UpdateType[];
      translator.Get(L, obj_idx, out updateTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (RepeatType[]))
    {
      RepeatType[] repeatTypeArray = obj as RepeatType[];
      translator.Get(L, obj_idx, out repeatTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (HTTPMethods[]))
    {
      HTTPMethods[] httpMethodsArray = obj as HTTPMethods[];
      translator.Get(L, obj_idx, out httpMethodsArray[array_idx]);
      return true;
    }
    if (type == typeof (HTTPRequestStates[]))
    {
      HTTPRequestStates[] httpRequestStatesArray = obj as HTTPRequestStates[];
      translator.Get(L, obj_idx, out httpRequestStatesArray[array_idx]);
      return true;
    }
    if (type == typeof (AnimatorControllerParameterType[]))
    {
      AnimatorControllerParameterType[] controllerParameterTypeArray = obj as AnimatorControllerParameterType[];
      translator.Get(L, obj_idx, out controllerParameterTypeArray[array_idx]);
      return true;
    }
    if (type == typeof (BattleModelLuaData[]))
    {
      BattleModelLuaData[] battleModelLuaDataArray = obj as BattleModelLuaData[];
      translator.Get(L, obj_idx, out battleModelLuaDataArray[array_idx]);
      return true;
    }
    if (type == typeof (MilestoneInfo[]))
    {
      MilestoneInfo[] milestoneInfoArray = obj as MilestoneInfo[];
      translator.Get(L, obj_idx, out milestoneInfoArray[array_idx]);
      return true;
    }
    if (type == typeof (ContractQuestData[]))
    {
      ContractQuestData[] contractQuestDataArray = obj as ContractQuestData[];
      translator.Get(L, obj_idx, out contractQuestDataArray[array_idx]);
      return true;
    }
    if (!(type == typeof (TeamUnitData[])))
      return false;
    TeamUnitData[] teamUnitDataArray = obj as TeamUnitData[];
    translator.Get(L, obj_idx, out teamUnitDataArray[array_idx]);
    return true;
  }

  public StaticLuaCallbacks()
  {
    this.GcMeta = new lua_CSFunction(StaticLuaCallbacks.LuaGC);
    this.ToStringMeta = new lua_CSFunction(StaticLuaCallbacks.ToString);
    this.EnumAndMeta = new lua_CSFunction(StaticLuaCallbacks.EnumAnd);
    this.EnumOrMeta = new lua_CSFunction(StaticLuaCallbacks.EnumOr);
    this.StaticCSFunctionWraper = new lua_CSFunction(StaticLuaCallbacks.StaticCSFunction);
    this.FixCSFunctionWraper = new lua_CSFunction(StaticLuaCallbacks.FixCSFunction);
    this.DelegateCtor = new lua_CSFunction(StaticLuaCallbacks.DelegateConstructor);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int EnumAnd(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      object csObj1 = objectTranslator.FastGetCSObj(L, 1);
      object csObj2 = objectTranslator.FastGetCSObj(L, 2);
      System.Type type = csObj1.GetType();
      if (!type.IsEnum() || type != csObj2.GetType())
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid argument for Enum BitwiseAnd");
      objectTranslator.PushAny(L, Enum.ToObject(type, Convert.ToInt64(csObj1) & Convert.ToInt64(csObj2)));
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in Enum BitwiseAnd:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int EnumOr(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      object csObj1 = objectTranslator.FastGetCSObj(L, 1);
      object csObj2 = objectTranslator.FastGetCSObj(L, 2);
      System.Type type = csObj1.GetType();
      if (!type.IsEnum() || type != csObj2.GetType())
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid argument for Enum BitwiseOr");
      objectTranslator.PushAny(L, Enum.ToObject(type, Convert.ToInt64(csObj1) | Convert.ToInt64(csObj2)));
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in Enum BitwiseOr:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int StaticCSFunction(IntPtr L)
  {
    try
    {
      return ((lua_CSFunction) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, XLua.LuaDLL.Lua.xlua_upvalueindex(1)))(L);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in StaticCSFunction:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int FixCSFunction(IntPtr L)
  {
    try
    {
      return ObjectTranslatorPool.Instance.Find(L).GetFixCSFunction(XLua.LuaDLL.Lua.xlua_tointeger(L, XLua.LuaDLL.Lua.xlua_upvalueindex(1)))(L);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in FixCSFunction:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int DelegateCall(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      object csObj = objectTranslator.FastGetCSObj(L, 1);
      return csObj == null || (object) (csObj as Delegate) == null ? XLua.LuaDLL.Lua.luaL_error(L, "trying to invoke a value that is not delegate nor callable") : objectTranslator.methodWrapsCache.GetDelegateWrap(csObj.GetType())(L);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in DelegateCall:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int LuaGC(IntPtr L)
  {
    try
    {
      int obj_index_to_collect = XLua.LuaDLL.Lua.xlua_tocsobj_safe(L, 1);
      if (obj_index_to_collect != -1)
        ObjectTranslatorPool.Instance.Find(L)?.collectObject(obj_index_to_collect);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in LuaGC:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int ToString(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      object csObj = objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushAny(L, csObj != null ? (object) $"{csObj.ToString()}: {csObj.GetHashCode().ToString()}" : (object) "<invalid c# object>");
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in ToString:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int DelegateCombine(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      System.Type type = objectTranslator.FastGetCSObj(L, XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TUSERDATA ? 1 : 2).GetType();
      Delegate a = objectTranslator.GetObject(L, 1, type) as Delegate;
      Delegate b = objectTranslator.GetObject(L, 2, type) as Delegate;
      if ((object) a == null || (object) b == null)
        return XLua.LuaDLL.Lua.luaL_error(L, "one parameter must be a delegate, other one must be delegate or function");
      objectTranslator.PushAny(L, (object) Delegate.Combine(a, b));
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in DelegateCombine:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int DelegateRemove(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Delegate csObj = objectTranslator.FastGetCSObj(L, 1) as Delegate;
      if ((object) csObj == null)
        return XLua.LuaDLL.Lua.luaL_error(L, "#1 parameter must be a delegate");
      Delegate @delegate = objectTranslator.GetObject(L, 2, csObj.GetType()) as Delegate;
      if ((object) @delegate == null)
        return XLua.LuaDLL.Lua.luaL_error(L, "#2 parameter must be a delegate or a function ");
      objectTranslator.PushAny(L, (object) Delegate.Remove(csObj, @delegate));
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in DelegateRemove:" + ex?.ToString());
    }
  }

  private static bool tryPrimitiveArrayGet(System.Type type, IntPtr L, object obj, int index)
  {
    bool flag = true;
    if (type == typeof (int[]))
    {
      int[] numArray = obj as int[];
      XLua.LuaDLL.Lua.xlua_pushinteger(L, numArray[index]);
    }
    else if (type == typeof (float[]))
    {
      float[] numArray = obj as float[];
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) numArray[index]);
    }
    else if (type == typeof (double[]))
    {
      double[] numArray = obj as double[];
      XLua.LuaDLL.Lua.lua_pushnumber(L, numArray[index]);
    }
    else if (type == typeof (bool[]))
    {
      bool[] flagArray = obj as bool[];
      XLua.LuaDLL.Lua.lua_pushboolean(L, flagArray[index]);
    }
    else if (type == typeof (long[]))
    {
      long[] numArray = obj as long[];
      XLua.LuaDLL.Lua.lua_pushint64(L, numArray[index]);
    }
    else if (type == typeof (ulong[]))
    {
      ulong[] numArray = obj as ulong[];
      XLua.LuaDLL.Lua.lua_pushuint64(L, numArray[index]);
    }
    else if (type == typeof (sbyte[]))
    {
      sbyte[] numArray = obj as sbyte[];
      XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) numArray[index]);
    }
    else if (type == typeof (short[]))
    {
      short[] numArray = obj as short[];
      XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) numArray[index]);
    }
    else if (type == typeof (ushort[]))
    {
      ushort[] numArray = obj as ushort[];
      XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) numArray[index]);
    }
    else if (type == typeof (char[]))
    {
      char[] chArray = obj as char[];
      XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) chArray[index]);
    }
    else if (type == typeof (uint[]))
    {
      uint[] numArray = obj as uint[];
      XLua.LuaDLL.Lua.xlua_pushuint(L, numArray[index]);
    }
    else if (type == typeof (IntPtr[]))
    {
      IntPtr[] numArray = obj as IntPtr[];
      XLua.LuaDLL.Lua.lua_pushlightuserdata(L, numArray[index]);
    }
    else if (type == typeof (Decimal[]))
    {
      Decimal[] numArray = obj as Decimal[];
      ObjectTranslatorPool.Instance.Find(L).PushDecimal(L, numArray[index]);
    }
    else if (type == typeof (string[]))
    {
      string[] strArray = obj as string[];
      XLua.LuaDLL.Lua.lua_pushstring(L, strArray[index]);
    }
    else
      flag = false;
    return flag;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int ArrayIndexer(IntPtr L)
  {
    try
    {
      ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
      Array csObj = (Array) translator.FastGetCSObj(L, 1);
      if (csObj == null)
        return XLua.LuaDLL.Lua.luaL_error(L, "#1 parameter is not a array!");
      int index = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      if (index >= csObj.Length)
        return XLua.LuaDLL.Lua.luaL_error(L, $"index out of range! i ={index.ToString()}, array.Length={csObj.Length.ToString()}");
      System.Type type = csObj.GetType();
      if (StaticLuaCallbacks.tryPrimitiveArrayGet(type, L, (object) csObj, index))
        return 1;
      if (InternalGlobals.genTryArrayGetPtr != null)
      {
        try
        {
          if (InternalGlobals.genTryArrayGetPtr(type, L, translator, (object) csObj, index))
            return 1;
        }
        catch (Exception ex)
        {
          return XLua.LuaDLL.Lua.luaL_error(L, $"c# exception:{ex.Message},stack:{ex.StackTrace}");
        }
      }
      object o = csObj.GetValue(index);
      translator.PushAny(L, o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in ArrayIndexer:" + ex?.ToString());
    }
  }

  public static bool TryPrimitiveArraySet(
    System.Type type,
    IntPtr L,
    object obj,
    int array_idx,
    int obj_idx)
  {
    bool flag = true;
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, obj_idx);
    if (type == typeof (int[]) && luaTypes == LuaTypes.LUA_TNUMBER)
      (obj as int[])[array_idx] = XLua.LuaDLL.Lua.xlua_tointeger(L, obj_idx);
    else if (type == typeof (float[]) && luaTypes == LuaTypes.LUA_TNUMBER)
      (obj as float[])[array_idx] = (float) XLua.LuaDLL.Lua.lua_tonumber(L, obj_idx);
    else if (type == typeof (double[]) && luaTypes == LuaTypes.LUA_TNUMBER)
      (obj as double[])[array_idx] = XLua.LuaDLL.Lua.lua_tonumber(L, obj_idx);
    else if (type == typeof (bool[]) && luaTypes == LuaTypes.LUA_TBOOLEAN)
      (obj as bool[])[array_idx] = XLua.LuaDLL.Lua.lua_toboolean(L, obj_idx);
    else if (type == typeof (long[]) && XLua.LuaDLL.Lua.lua_isint64(L, obj_idx))
      (obj as long[])[array_idx] = XLua.LuaDLL.Lua.lua_toint64(L, obj_idx);
    else if (type == typeof (ulong[]) && XLua.LuaDLL.Lua.lua_isuint64(L, obj_idx))
      (obj as ulong[])[array_idx] = XLua.LuaDLL.Lua.lua_touint64(L, obj_idx);
    else if (type == typeof (sbyte[]) && luaTypes == LuaTypes.LUA_TNUMBER)
      (obj as sbyte[])[array_idx] = (sbyte) XLua.LuaDLL.Lua.xlua_tointeger(L, obj_idx);
    else if (type == typeof (short[]) && luaTypes == LuaTypes.LUA_TNUMBER)
      (obj as short[])[array_idx] = (short) XLua.LuaDLL.Lua.xlua_tointeger(L, obj_idx);
    else if (type == typeof (ushort[]) && luaTypes == LuaTypes.LUA_TNUMBER)
      (obj as ushort[])[array_idx] = (ushort) XLua.LuaDLL.Lua.xlua_tointeger(L, obj_idx);
    else if (type == typeof (char[]) && luaTypes == LuaTypes.LUA_TNUMBER)
      (obj as char[])[array_idx] = (char) XLua.LuaDLL.Lua.xlua_tointeger(L, obj_idx);
    else if (type == typeof (uint[]) && luaTypes == LuaTypes.LUA_TNUMBER)
      (obj as uint[])[array_idx] = XLua.LuaDLL.Lua.xlua_touint(L, obj_idx);
    else if (type == typeof (IntPtr[]) && luaTypes == LuaTypes.LUA_TLIGHTUSERDATA)
      (obj as IntPtr[])[array_idx] = XLua.LuaDLL.Lua.lua_touserdata(L, obj_idx);
    else if (type == typeof (Decimal[]))
    {
      Decimal[] numArray = obj as Decimal[];
      if (luaTypes == LuaTypes.LUA_TNUMBER)
        numArray[array_idx] = (Decimal) XLua.LuaDLL.Lua.lua_tonumber(L, obj_idx);
      if (luaTypes == LuaTypes.LUA_TUSERDATA)
      {
        ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
        if (objectTranslator.IsDecimal(L, obj_idx))
          objectTranslator.Get(L, obj_idx, out numArray[array_idx]);
        else
          flag = false;
      }
      else
        flag = false;
    }
    else if (type == typeof (string[]) && luaTypes == LuaTypes.LUA_TSTRING)
      (obj as string[])[array_idx] = XLua.LuaDLL.Lua.lua_tostring(L, obj_idx);
    else
      flag = false;
    return flag;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int ArrayNewIndexer(IntPtr L)
  {
    try
    {
      ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
      Array csObj = (Array) translator.FastGetCSObj(L, 1);
      if (csObj == null)
        return XLua.LuaDLL.Lua.luaL_error(L, "#1 parameter is not a array!");
      int num = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      if (num >= csObj.Length)
        return XLua.LuaDLL.Lua.luaL_error(L, $"index out of range! i ={num.ToString()}, array.Length={csObj.Length.ToString()}");
      System.Type type = csObj.GetType();
      if (StaticLuaCallbacks.TryPrimitiveArraySet(type, L, (object) csObj, num, 3))
        return 0;
      if (InternalGlobals.genTryArraySetPtr != null)
      {
        try
        {
          if (InternalGlobals.genTryArraySetPtr(type, L, translator, (object) csObj, num, 3))
            return 0;
        }
        catch (Exception ex)
        {
          return XLua.LuaDLL.Lua.luaL_error(L, $"c# exception:{ex.Message},stack:{ex.StackTrace}");
        }
      }
      object obj = translator.GetObject(L, 3, type.GetElementType());
      csObj.SetValue(obj, num);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in ArrayNewIndexer:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int ArrayLength(IntPtr L)
  {
    try
    {
      Array csObj = (Array) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Length);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in ArrayLength:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int MetaFuncIndex(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      System.Type csObj = objectTranslator.FastGetCSObj(L, 2) as System.Type;
      if (csObj == (System.Type) null)
        return XLua.LuaDLL.Lua.luaL_error(L, "#2 param need a System.Type!");
      objectTranslator.GetTypeId(L, csObj);
      XLua.LuaDLL.Lua.lua_pushvalue(L, 2);
      XLua.LuaDLL.Lua.lua_rawget(L, 1);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in MetaFuncIndex:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  internal static int Panic(IntPtr L)
  {
    throw new LuaException($"unprotected error in call to Lua API ({XLua.LuaDLL.Lua.lua_tostring(L, -1)})");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  internal static int Print(IntPtr L)
  {
    try
    {
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      string empty = string.Empty;
      if (XLua.LuaDLL.Lua.xlua_getglobal(L, "tostring") != 0)
        return XLua.LuaDLL.Lua.luaL_error(L, "can not get tostring in print:");
      for (int stackPos = 1; stackPos <= num; ++stackPos)
      {
        XLua.LuaDLL.Lua.lua_pushvalue(L, -1);
        XLua.LuaDLL.Lua.lua_pushvalue(L, stackPos);
        if (XLua.LuaDLL.Lua.lua_pcall(L, 1, 1, 0) != 0)
          return XLua.LuaDLL.Lua.lua_error(L);
        empty += XLua.LuaDLL.Lua.lua_tostring(L, -1);
        if (stackPos != num)
          empty += "\t";
        XLua.LuaDLL.Lua.lua_pop(L, 1);
      }
      Debug.Log((object) ("LUA: " + empty));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in print:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  internal static int LoadSocketCore(IntPtr L) => XLua.LuaDLL.Lua.luaopen_socket_core(L);

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  internal static int LoadCS(IntPtr L)
  {
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "xlua_csharp_namespace");
    XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  internal static int LoadBuiltinLib(IntPtr L)
  {
    try
    {
      string key = XLua.LuaDLL.Lua.lua_tostring(L, 1);
      lua_CSFunction function;
      if (ObjectTranslatorPool.Instance.Find(L).luaEnv.buildin_initer.TryGetValue(key, out function))
        XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, function);
      else
        XLua.LuaDLL.Lua.lua_pushstring(L, $"\n\tno such builtin lib '{key}'");
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in LoadBuiltinLib:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  internal static int LoadFromResource(IntPtr L)
  {
    try
    {
      string path = XLua.LuaDLL.Lua.lua_tostring(L, 1).Replace('.', '/') + ".lua";
      TextAsset textAsset = (TextAsset) Resources.Load(path);
      if ((UnityEngine.Object) textAsset == (UnityEngine.Object) null)
        XLua.LuaDLL.Lua.lua_pushstring(L, $"\n\tno such resource '{path}'");
      else if (XLua.LuaDLL.Lua.xluaL_loadbuffer(L, textAsset.bytes, textAsset.bytes.Length, "@" + path) != 0)
        return XLua.LuaDLL.Lua.luaL_error(L, $"error loading module {XLua.LuaDLL.Lua.lua_tostring(L, 1)} from resource, {XLua.LuaDLL.Lua.lua_tostring(L, -1)}");
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in LoadFromResource:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  internal static int LoadFromStreamingAssetsPath(IntPtr L)
  {
    try
    {
      string str = XLua.LuaDLL.Lua.lua_tostring(L, 1).Replace('.', '/') + ".lua";
      string path = $"{Application.streamingAssetsPath}/{str}";
      if (File.Exists(path))
      {
        byte[] buff = File.ReadAllBytes(path);
        Debug.LogWarning((object) ("load lua file from StreamingAssets is obsolete, filename:" + str));
        if (XLua.LuaDLL.Lua.xluaL_loadbuffer(L, buff, buff.Length, "@" + str) != 0)
          return XLua.LuaDLL.Lua.luaL_error(L, $"error loading module {XLua.LuaDLL.Lua.lua_tostring(L, 1)} from streamingAssetsPath, {XLua.LuaDLL.Lua.lua_tostring(L, -1)}");
      }
      else
        XLua.LuaDLL.Lua.lua_pushstring(L, $"\n\tno such file '{str}' in streamingAssetsPath!");
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in LoadFromStreamingAssetsPath:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  internal static int LoadFromCustomLoaders(IntPtr L)
  {
    try
    {
      string str1 = XLua.LuaDLL.Lua.lua_tostring(L, 1);
      foreach (LuaEnv.CustomLoader customLoader in ObjectTranslatorPool.Instance.Find(L).luaEnv.customLoaders)
      {
        string str2 = str1;
        ref string local = ref str2;
        byte[] buff = customLoader(ref local);
        if (buff != null)
          return XLua.LuaDLL.Lua.xluaL_loadbuffer(L, buff, buff.Length, "@" + str2) != 0 ? XLua.LuaDLL.Lua.luaL_error(L, $"error loading module {XLua.LuaDLL.Lua.lua_tostring(L, 1)} from CustomLoader, {XLua.LuaDLL.Lua.lua_tostring(L, -1)}") : 1;
      }
      XLua.LuaDLL.Lua.lua_pushstring(L, $"\n\tno such file '{str1}' in CustomLoaders!");
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in LoadFromCustomLoaders:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int LoadAssembly(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string str = XLua.LuaDLL.Lua.lua_tostring(L, 1);
      Assembly assembly = (Assembly) null;
      try
      {
        assembly = Assembly.Load(str);
      }
      catch (BadImageFormatException ex)
      {
      }
      if (assembly == (Assembly) null)
        assembly = Assembly.Load(AssemblyName.GetAssemblyName(str));
      if (assembly != (Assembly) null && !objectTranslator.assemblies.Contains(assembly))
        objectTranslator.assemblies.Add(assembly);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in xlua.load_assembly:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int ImportType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string className = XLua.LuaDLL.Lua.lua_tostring(L, 1);
      System.Type type = objectTranslator.FindType(className);
      if (type != (System.Type) null)
      {
        if (objectTranslator.GetTypeId(L, type) < 0)
          return XLua.LuaDLL.Lua.luaL_error(L, "can not load type " + type?.ToString());
        XLua.LuaDLL.Lua.lua_pushboolean(L, true);
      }
      else
        XLua.LuaDLL.Lua.lua_pushnil(L);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in xlua.import_type:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int ImportGenericType(IntPtr L)
  {
    try
    {
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num < 2)
        return XLua.LuaDLL.Lua.luaL_error(L, "import generic type need at lease 2 arguments");
      ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
      string str = XLua.LuaDLL.Lua.lua_tostring(L, 1);
      if (str.EndsWith("<>"))
        str = str.Substring(0, str.Length - 2);
      System.Type type1 = translator.FindType($"{str}`{(num - 1).ToString()}");
      if (type1 == (System.Type) null || !type1.IsGenericTypeDefinition())
      {
        XLua.LuaDLL.Lua.lua_pushnil(L);
      }
      else
      {
        System.Type[] typeArray = new System.Type[num - 1];
        for (int idx = 2; idx <= num; ++idx)
        {
          typeArray[idx - 2] = StaticLuaCallbacks.getType(L, translator, idx);
          if (typeArray[idx - 2] == (System.Type) null)
            return XLua.LuaDLL.Lua.luaL_error(L, "param need a type");
        }
        System.Type type2 = type1.MakeGenericType(typeArray);
        translator.GetTypeId(L, type2);
        translator.PushAny(L, (object) type2);
      }
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in xlua.import_type:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int Cast(IntPtr L)
  {
    try
    {
      System.Type v;
      ObjectTranslatorPool.Instance.Find(L).Get<System.Type>(L, 2, out v);
      if (v == (System.Type) null)
        return XLua.LuaDLL.Lua.luaL_error(L, $"#2 param[{XLua.LuaDLL.Lua.lua_tostring(L, 2)}]is not valid type indicator");
      XLua.LuaDLL.Lua.luaL_getmetatable(L, v.FullName);
      if (XLua.LuaDLL.Lua.lua_isnil(L, -1))
        return XLua.LuaDLL.Lua.luaL_error(L, "no gen code for " + XLua.LuaDLL.Lua.lua_tostring(L, 2));
      XLua.LuaDLL.Lua.lua_setmetatable(L, 1);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in xlua.cast:" + ex?.ToString());
    }
  }

  private static System.Type getType(IntPtr L, ObjectTranslator translator, int idx)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, idx) == LuaTypes.LUA_TTABLE)
    {
      LuaTable v;
      translator.Get<LuaTable>(L, idx, out v);
      return v.Get<System.Type>("UnderlyingSystemType");
    }
    if (XLua.LuaDLL.Lua.lua_type(L, idx) == LuaTypes.LUA_TSTRING)
    {
      string className = XLua.LuaDLL.Lua.lua_tostring(L, idx);
      return translator.FindType(className);
    }
    return (object) (translator.GetObject(L, idx) as System.Type) != null ? translator.GetObject(L, idx) as System.Type : (System.Type) null;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int XLuaAccess(IntPtr L)
  {
    try
    {
      ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
      System.Type type = StaticLuaCallbacks.getType(L, translator, 1);
      object obj = (object) null;
      if (type == (System.Type) null && XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TUSERDATA)
      {
        obj = translator.SafeGetCSObj(L, 1);
        if (obj == null)
          return XLua.LuaDLL.Lua.luaL_error(L, "xlua.access, #1 parameter must a type/c# object/string");
        type = obj.GetType();
      }
      if (type == (System.Type) null)
        return XLua.LuaDLL.Lua.luaL_error(L, "xlua.access, can not find c# type");
      string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
      if (XLua.LuaDLL.Lua.lua_gettop(L) > 2)
      {
        FieldInfo field = type.GetField(name, bindingAttr);
        if (field != (FieldInfo) null)
        {
          field.SetValue(obj, translator.GetObject(L, 3, field.FieldType));
          return 0;
        }
        PropertyInfo property = type.GetProperty(name, bindingAttr);
        if (property != (PropertyInfo) null)
        {
          property.SetValue(obj, translator.GetObject(L, 3, property.PropertyType), (object[]) null);
          return 0;
        }
      }
      else
      {
        FieldInfo field = type.GetField(name, bindingAttr);
        if (field != (FieldInfo) null)
        {
          translator.PushAny(L, field.GetValue(obj));
          return 1;
        }
        PropertyInfo property = type.GetProperty(name, bindingAttr);
        if (property != (PropertyInfo) null)
        {
          translator.PushAny(L, property.GetValue(obj, (object[]) null));
          return 1;
        }
      }
      return XLua.LuaDLL.Lua.luaL_error(L, "xlua.access, no field " + name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in xlua.access: " + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int XLuaPrivateAccessible(IntPtr L)
  {
    try
    {
      ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
      System.Type type = StaticLuaCallbacks.getType(L, translator, 1);
      if (type == (System.Type) null)
        return XLua.LuaDLL.Lua.luaL_error(L, "xlua.private_accessible, can not find c# type");
      for (; type != (System.Type) null; type = type.BaseType())
        translator.PrivateAccessible(L, type);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in xlua.private_accessible: " + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int XLuaMetatableOperation(IntPtr L)
  {
    try
    {
      ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
      System.Type type = StaticLuaCallbacks.getType(L, translator, 1);
      if (type == (System.Type) null)
        return XLua.LuaDLL.Lua.luaL_error(L, "xlua.metatable_operation, can not find c# type");
      bool is_first = false;
      int typeId = translator.getTypeId(L, type, out is_first);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      switch (num)
      {
        case 1:
          XLua.LuaDLL.Lua.xlua_rawgeti(L, LuaIndexes.LUA_REGISTRYINDEX, (long) typeId);
          return 1;
        case 2:
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TTABLE)
            return XLua.LuaDLL.Lua.luaL_error(L, "argument #2 must be a table");
          XLua.LuaDLL.Lua.lua_pushnumber(L, (double) typeId);
          XLua.LuaDLL.Lua.xlua_rawseti(L, 2, 1L);
          XLua.LuaDLL.Lua.xlua_rawseti(L, LuaIndexes.LUA_REGISTRYINDEX, (long) typeId);
          return 0;
        default:
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid argument num for xlua.metatable_operation: " + num.ToString());
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in xlua.metatable_operation: " + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int DelegateConstructor(IntPtr L)
  {
    try
    {
      ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
      System.Type type = StaticLuaCallbacks.getType(L, translator, 1);
      if (type == (System.Type) null || !typeof (Delegate).IsAssignableFrom(type))
        return XLua.LuaDLL.Lua.luaL_error(L, "delegate constructor: #1 argument must be a Delegate's type");
      translator.PushAny(L, translator.GetObject(L, 2, type));
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in delegate constructor: " + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int ToFunction(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MethodBase v;
      objectTranslator.Get<MethodBase>(L, 1, out v);
      if (v == (MethodBase) null)
        return XLua.LuaDLL.Lua.luaL_error(L, "ToFunction: #1 argument must be a MethodBase");
      objectTranslator.PushFixCSFunction(L, new lua_CSFunction(objectTranslator.methodWrapsCache._GenMethodWrap(v.DeclaringType, v.Name, (IEnumerable<MemberInfo>) new MethodBase[1]
      {
        v
      }).Call));
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in ToFunction: " + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int GenericMethodWraper(IntPtr L)
  {
    try
    {
      ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
      MethodInfo v;
      translator.Get<MethodInfo>(L, XLua.LuaDLL.Lua.xlua_upvalueindex(1), out v);
      int length = XLua.LuaDLL.Lua.lua_gettop(L);
      System.Type[] typeArray = new System.Type[length];
      for (int index = 0; index < length; ++index)
      {
        System.Type type = StaticLuaCallbacks.getType(L, translator, index + 1);
        if (type == (System.Type) null)
          return XLua.LuaDLL.Lua.luaL_error(L, $"param #{(index + 1).ToString()} is not a type");
        typeArray[index] = type;
      }
      MethodInfo methodInfo = v.MakeGenericMethod(typeArray);
      translator.PushFixCSFunction(L, new lua_CSFunction(translator.methodWrapsCache._GenMethodWrap(methodInfo.DeclaringType, methodInfo.Name, (IEnumerable<MemberInfo>) new MethodBase[1]
      {
        (MethodBase) methodInfo
      }).Call));
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in GenericMethodWraper: " + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int GetGenericMethod(IntPtr L)
  {
    try
    {
      ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
      System.Type type = StaticLuaCallbacks.getType(L, translator, 1);
      if (type == (System.Type) null)
        return XLua.LuaDLL.Lua.luaL_error(L, "xlua.get_generic_method, can not find c# type");
      string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      if (string.IsNullOrEmpty(str))
        return XLua.LuaDLL.Lua.luaL_error(L, "xlua.get_generic_method, #2 param need a string");
      List<MethodInfo> methodInfoList = new List<MethodInfo>();
      foreach (MethodInfo method in type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
      {
        if (method.Name == str && method.IsGenericMethodDefinition)
          methodInfoList.Add(method);
      }
      int index = 0;
      if (methodInfoList.Count == 0)
      {
        XLua.LuaDLL.Lua.lua_pushnil(L);
      }
      else
      {
        if (XLua.LuaDLL.Lua.lua_isinteger(L, 3))
          index = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        translator.PushAny(L, (object) methodInfoList[index]);
        XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, new lua_CSFunction(StaticLuaCallbacks.GenericMethodWraper), 1);
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in xlua.get_generic_method: " + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int ReleaseCsObject(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).ReleaseCSObj(L, 1);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in ReleaseCsObject: " + ex?.ToString());
    }
  }
}
