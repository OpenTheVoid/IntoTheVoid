// Decompiled with JetBrains decompiler
// Type: XLua.ObjectTranslator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BestHTTP;
using DG.Tweening;
using Frame.Render;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
using XLua.CSObjectWrap;
using XLuaBase;

#nullable disable
namespace XLua;

public class ObjectTranslator
{
  private static ObjectTranslator.IniterAdderUnityEngineVector2 s_IniterAdderUnityEngineVector2_dumb_obj = new ObjectTranslator.IniterAdderUnityEngineVector2();
  private int UnityEngineVector2_TypeID = -1;
  private int UnityEngineVector3_TypeID = -1;
  private int UnityEngineVector4_TypeID = -1;
  private int UnityEngineColor_TypeID = -1;
  private int UnityEngineQuaternion_TypeID = -1;
  private int UnityEngineRay_TypeID = -1;
  private int UnityEngineBounds_TypeID = -1;
  private int UnityEngineRay2D_TypeID = -1;
  private int UIThreeDimensionalCharaAccessoryData_TypeID = -1;
  private int TPSLuaCharaModData_TypeID = -1;
  private int TPSLuaRivenAttribute_TypeID = -1;
  private int TPSLuaBuildItemData_TypeID = -1;
  private int TPSLuaQuestData_TypeID = -1;
  private int TPSLuaSkillTreeData_TypeID = -1;
  private int TPSLuaSimpleItemData_TypeID = -1;
  private int TPSLuaUnitFinalOutAttrResult_TypeID = -1;
  private int KeywordBtnType_TypeID = -1;
  private int KeywordBtnType_EnumRef = -1;
  private int KeywordOperateType_TypeID = -1;
  private int KeywordOperateType_EnumRef = -1;
  private int GuideTipsType_TypeID = -1;
  private int GuideTipsType_EnumRef = -1;
  private int CursorFlag_TypeID = -1;
  private int CursorFlag_EnumRef = -1;
  private int AnimType_TypeID = -1;
  private int AnimType_EnumRef = -1;
  private int InterpType_TypeID = -1;
  private int InterpType_EnumRef = -1;
  private int InputUIEventType_TypeID = -1;
  private int InputUIEventType_EnumRef = -1;
  private int TutorialTestEnum_TypeID = -1;
  private int TutorialTestEnum_EnumRef = -1;
  private int UIThreeDimensionalAnimationMode_TypeID = -1;
  private int UIThreeDimensionalAnimationMode_EnumRef = -1;
  private int TPSDataDroneType_TypeID = -1;
  private int TPSDataDroneType_EnumRef = -1;
  private int TPSDataEnmType_TypeID = -1;
  private int TPSDataEnmType_EnumRef = -1;
  private int TPSDataCampEnmType_TypeID = -1;
  private int TPSDataCampEnmType_EnumRef = -1;
  private int TPSDataSkillTag_TypeID = -1;
  private int TPSDataSkillTag_EnumRef = -1;
  private int TPSDataInkTag_TypeID = -1;
  private int TPSDataInkTag_EnumRef = -1;
  private int TPSDataSceneCategory_TypeID = -1;
  private int TPSDataSceneCategory_EnumRef = -1;
  private int TPSDataSortKey_TypeID = -1;
  private int TPSDataSortKey_EnumRef = -1;
  private int TPSDataSceneType_TypeID = -1;
  private int TPSDataSceneType_EnumRef = -1;
  private int TPSDataSkillModule_TypeID = -1;
  private int TPSDataSkillModule_EnumRef = -1;
  private int TPSDataSkillInteractive_TypeID = -1;
  private int TPSDataSkillInteractive_EnumRef = -1;
  private int TPSDataSkillCost_TypeID = -1;
  private int TPSDataSkillCost_EnumRef = -1;
  private int TPSDataModCardTrait_TypeID = -1;
  private int TPSDataModCardTrait_EnumRef = -1;
  private int TPSDataBPQuestType_TypeID = -1;
  private int TPSDataBPQuestType_EnumRef = -1;
  private int TPSDataBountyType_TypeID = -1;
  private int TPSDataBountyType_EnumRef = -1;
  private int TPSDataLandMarkType_TypeID = -1;
  private int TPSDataLandMarkType_EnumRef = -1;
  private int TPSDataMarketShowCategory_TypeID = -1;
  private int TPSDataMarketShowCategory_EnumRef = -1;
  private int TPSDataFilterType_TypeID = -1;
  private int TPSDataFilterType_EnumRef = -1;
  private int TPSDataSupportGroup_TypeID = -1;
  private int TPSDataSupportGroup_EnumRef = -1;
  private int TPSDataEventTypeSystem_TypeID = -1;
  private int TPSDataEventTypeSystem_EnumRef = -1;
  private int TPSDataEventStyle_TypeID = -1;
  private int TPSDataEventStyle_EnumRef = -1;
  private int TPSDataEventInfiniteTimeType_TypeID = -1;
  private int TPSDataEventInfiniteTimeType_EnumRef = -1;
  private int TPSDataAfkTowerType_TypeID = -1;
  private int TPSDataAfkTowerType_EnumRef = -1;
  private int TPSDataAfkTowerGroupType_TypeID = -1;
  private int TPSDataAfkTowerGroupType_EnumRef = -1;
  private int TPSDataTechTreeBuffType_TypeID = -1;
  private int TPSDataTechTreeBuffType_EnumRef = -1;
  private int TPSDataModType_TypeID = -1;
  private int TPSDataModType_EnumRef = -1;
  private int TPSDataModCategory_TypeID = -1;
  private int TPSDataModCategory_EnumRef = -1;
  private int TPSDataModSlotType_TypeID = -1;
  private int TPSDataModSlotType_EnumRef = -1;
  private int TPSDataBuffType_TypeID = -1;
  private int TPSDataBuffType_EnumRef = -1;
  private int TPSDataBuffCategory_TypeID = -1;
  private int TPSDataBuffCategory_EnumRef = -1;
  private int TPSDataStateType_TypeID = -1;
  private int TPSDataStateType_EnumRef = -1;
  private int TPSDataBuffFlag_TypeID = -1;
  private int TPSDataBuffFlag_EnumRef = -1;
  private int TPSDataBuffTag_TypeID = -1;
  private int TPSDataBuffTag_EnumRef = -1;
  private int TPSDataSkillAnimationType_TypeID = -1;
  private int TPSDataSkillAnimationType_EnumRef = -1;
  private int TPSDataMaterialType_TypeID = -1;
  private int TPSDataMaterialType_EnumRef = -1;
  private int TPSDataStoryContinue_TypeID = -1;
  private int TPSDataStoryContinue_EnumRef = -1;
  private int TPSDataLevelContinue_TypeID = -1;
  private int TPSDataLevelContinue_EnumRef = -1;
  private int TPSDataCollectionType_TypeID = -1;
  private int TPSDataCollectionType_EnumRef = -1;
  private int TPSDataEntryType_TypeID = -1;
  private int TPSDataEntryType_EnumRef = -1;
  private int TPSDataEntrySubType_TypeID = -1;
  private int TPSDataEntrySubType_EnumRef = -1;
  private int TPSDataAttributeType_TypeID = -1;
  private int TPSDataAttributeType_EnumRef = -1;
  private int TPSDataTimeCostEnergy_TypeID = -1;
  private int TPSDataTimeCostEnergy_EnumRef = -1;
  private int TPSDataTimeEnterCD_TypeID = -1;
  private int TPSDataTimeEnterCD_EnumRef = -1;
  private int TPSDataCheatAddExpType_TypeID = -1;
  private int TPSDataCheatAddExpType_EnumRef = -1;
  private int TPSDataPlayerAttributeType_TypeID = -1;
  private int TPSDataPlayerAttributeType_EnumRef = -1;
  private int TPSDataCardgroup_TypeID = -1;
  private int TPSDataCardgroup_EnumRef = -1;
  private int TPSDataAchievementType_TypeID = -1;
  private int TPSDataAchievementType_EnumRef = -1;
  private int TPSDataQuestType_TypeID = -1;
  private int TPSDataQuestType_EnumRef = -1;
  private int TPSDataQuestCategory_TypeID = -1;
  private int TPSDataQuestCategory_EnumRef = -1;
  private int TPSDataConditionTag_TypeID = -1;
  private int TPSDataConditionTag_EnumRef = -1;
  private int TPSDataDungeonType_TypeID = -1;
  private int TPSDataDungeonType_EnumRef = -1;
  private int TPSDataDungeonStyle_TypeID = -1;
  private int TPSDataDungeonStyle_EnumRef = -1;
  private int TPSDataBrandType_TypeID = -1;
  private int TPSDataBrandType_EnumRef = -1;
  private int TPSDataActionTag_TypeID = -1;
  private int TPSDataActionTag_EnumRef = -1;
  private int TPSDataMonitorName_TypeID = -1;
  private int TPSDataMonitorName_EnumRef = -1;
  private int TPSDataAchieveCategory_TypeID = -1;
  private int TPSDataAchieveCategory_EnumRef = -1;
  private int TPSDataStatsCategory_TypeID = -1;
  private int TPSDataStatsCategory_EnumRef = -1;
  private int TPSDataShadowEffect_TypeID = -1;
  private int TPSDataShadowEffect_EnumRef = -1;
  private int TPSDataTutorialCondition_TypeID = -1;
  private int TPSDataTutorialCondition_EnumRef = -1;
  private int TPSDataRandomType_TypeID = -1;
  private int TPSDataRandomType_EnumRef = -1;
  private int TPSDataSizeType_TypeID = -1;
  private int TPSDataSizeType_EnumRef = -1;
  private int TPSDataRaceType_TypeID = -1;
  private int TPSDataRaceType_EnumRef = -1;
  private int TPSDataElementFlag_TypeID = -1;
  private int TPSDataElementFlag_EnumRef = -1;
  private int TPSDataElementType_TypeID = -1;
  private int TPSDataElementType_EnumRef = -1;
  private int TPSDataDmgTag_TypeID = -1;
  private int TPSDataDmgTag_EnumRef = -1;
  private int TPSDataCharLvType_TypeID = -1;
  private int TPSDataCharLvType_EnumRef = -1;
  private int TPSDataPoolType_TypeID = -1;
  private int TPSDataPoolType_EnumRef = -1;
  private int TPSDataPoolRule_TypeID = -1;
  private int TPSDataPoolRule_EnumRef = -1;
  private int TPSDataItemCategory_TypeID = -1;
  private int TPSDataItemCategory_EnumRef = -1;
  private int TPSDataChestFilter_TypeID = -1;
  private int TPSDataChestFilter_EnumRef = -1;
  private int TPSDataBoostSystem_TypeID = -1;
  private int TPSDataBoostSystem_EnumRef = -1;
  private int TPSDataResourceClass_TypeID = -1;
  private int TPSDataResourceClass_EnumRef = -1;
  private int TPSDataCampType_TypeID = -1;
  private int TPSDataCampType_EnumRef = -1;
  private int TPSDataItemType_TypeID = -1;
  private int TPSDataItemType_EnumRef = -1;
  private int TPSDataWildOfferCategory_TypeID = -1;
  private int TPSDataWildOfferCategory_EnumRef = -1;
  private int TPSDataWildOfferFilterAction_TypeID = -1;
  private int TPSDataWildOfferFilterAction_EnumRef = -1;
  private int TPSDataTipType_TypeID = -1;
  private int TPSDataTipType_EnumRef = -1;
  private int TPSDataScheduleType_TypeID = -1;
  private int TPSDataScheduleType_EnumRef = -1;
  private int TPSDataScheduleRunMode_TypeID = -1;
  private int TPSDataScheduleRunMode_EnumRef = -1;
  private int TPSDataReputationType_TypeID = -1;
  private int TPSDataReputationType_EnumRef = -1;
  private int TPSDataTimeType_TypeID = -1;
  private int TPSDataTimeType_EnumRef = -1;
  private int TPSDataReturnTimeType_TypeID = -1;
  private int TPSDataReturnTimeType_EnumRef = -1;
  private int TPSDataBuffValue_TypeID = -1;
  private int TPSDataBuffValue_EnumRef = -1;
  private int TPSDataStackMult_TypeID = -1;
  private int TPSDataStackMult_EnumRef = -1;
  private int TPSDataItemInteractive_TypeID = -1;
  private int TPSDataItemInteractive_EnumRef = -1;
  private int TPSDataCurrency_TypeID = -1;
  private int TPSDataCurrency_EnumRef = -1;
  private int TPSDataShopCategoryType_TypeID = -1;
  private int TPSDataShopCategoryType_EnumRef = -1;
  private int TPSDataShopItemType_TypeID = -1;
  private int TPSDataShopItemType_EnumRef = -1;
  private int TPSDataShopTabType_TypeID = -1;
  private int TPSDataShopTabType_EnumRef = -1;
  private int TPSDataDealStatus_TypeID = -1;
  private int TPSDataDealStatus_EnumRef = -1;
  private int TPSDataDealAction_TypeID = -1;
  private int TPSDataDealAction_EnumRef = -1;
  private int TPSDataBidStatus_TypeID = -1;
  private int TPSDataBidStatus_EnumRef = -1;
  private int TPSDataChooseTarget_TypeID = -1;
  private int TPSDataChooseTarget_EnumRef = -1;
  private int TPSDataChangeRule_TypeID = -1;
  private int TPSDataChangeRule_EnumRef = -1;
  private int TPSDataMoveDirection_TypeID = -1;
  private int TPSDataMoveDirection_EnumRef = -1;
  private int TPSDataPointType_TypeID = -1;
  private int TPSDataPointType_EnumRef = -1;
  private int TPSDataCardType_TypeID = -1;
  private int TPSDataCardType_EnumRef = -1;
  private int TPSDataEntityType_TypeID = -1;
  private int TPSDataEntityType_EnumRef = -1;
  private int TPSDataResourceType_TypeID = -1;
  private int TPSDataResourceType_EnumRef = -1;
  private int TPSDataTargetFlag_TypeID = -1;
  private int TPSDataTargetFlag_EnumRef = -1;
  private int TPSDataEntityFlag_TypeID = -1;
  private int TPSDataEntityFlag_EnumRef = -1;
  private int TPSDataEntityTag_TypeID = -1;
  private int TPSDataEntityTag_EnumRef = -1;
  private int TPSDataOperationType_TypeID = -1;
  private int TPSDataOperationType_EnumRef = -1;
  private int TPSDataDisableState_TypeID = -1;
  private int TPSDataDisableState_EnumRef = -1;
  private int TPSDataBodyTemplate_TypeID = -1;
  private int TPSDataBodyTemplate_EnumRef = -1;
  private int TPSDataChapterType_TypeID = -1;
  private int TPSDataChapterType_EnumRef = -1;
  private int TPSDataResourcesType_TypeID = -1;
  private int TPSDataResourcesType_EnumRef = -1;
  private int TPSDataLevelType_TypeID = -1;
  private int TPSDataLevelType_EnumRef = -1;
  private int TPSDataNodeType_TypeID = -1;
  private int TPSDataNodeType_EnumRef = -1;
  private int TPSDataSubBuffType_TypeID = -1;
  private int TPSDataSubBuffType_EnumRef = -1;
  private int TPSDataSpawnerFlag_TypeID = -1;
  private int TPSDataSpawnerFlag_EnumRef = -1;
  private int TPSDataRoomFlag_TypeID = -1;
  private int TPSDataRoomFlag_EnumRef = -1;
  private int TPSDataActivationType_TypeID = -1;
  private int TPSDataActivationType_EnumRef = -1;
  private int TPSDataCreditType_TypeID = -1;
  private int TPSDataCreditType_EnumRef = -1;
  private int TPSDataAreaType_TypeID = -1;
  private int TPSDataAreaType_EnumRef = -1;
  private int TPSDataEnemyGetGold_TypeID = -1;
  private int TPSDataEnemyGetGold_EnumRef = -1;
  private int TPSDataAnimationType_TypeID = -1;
  private int TPSDataAnimationType_EnumRef = -1;
  private int TPSDataAttachPointType_TypeID = -1;
  private int TPSDataAttachPointType_EnumRef = -1;
  private int TPSDataRewardType_TypeID = -1;
  private int TPSDataRewardType_EnumRef = -1;
  private int TPSDataAreaName_TypeID = -1;
  private int TPSDataAreaName_EnumRef = -1;
  private int TPSDatanRoomFlag_TypeID = -1;
  private int TPSDatanRoomFlag_EnumRef = -1;
  private int TPSDataSpawnerType_TypeID = -1;
  private int TPSDataSpawnerType_EnumRef = -1;
  private int TPSDataPointCost_TypeID = -1;
  private int TPSDataPointCost_EnumRef = -1;
  private int TPSDataLevelLootType_TypeID = -1;
  private int TPSDataLevelLootType_EnumRef = -1;
  private int TPSDataProcessType_TypeID = -1;
  private int TPSDataProcessType_EnumRef = -1;
  private int TPSDataDialogueType_TypeID = -1;
  private int TPSDataDialogueType_EnumRef = -1;
  private int TPSDataTimelineType_TypeID = -1;
  private int TPSDataTimelineType_EnumRef = -1;
  private int TPSDataLevelEventType_TypeID = -1;
  private int TPSDataLevelEventType_EnumRef = -1;
  private int TPSDataConditionPoints_TypeID = -1;
  private int TPSDataConditionPoints_EnumRef = -1;
  private int TPSDataEventCreditType_TypeID = -1;
  private int TPSDataEventCreditType_EnumRef = -1;
  private int TPSDataControllerArea_TypeID = -1;
  private int TPSDataControllerArea_EnumRef = -1;
  private int TPSDataRoomType_TypeID = -1;
  private int TPSDataRoomType_EnumRef = -1;
  private int TPSDataUnitConvert_TypeID = -1;
  private int TPSDataUnitConvert_EnumRef = -1;
  private int TPSDataEnemyArea_TypeID = -1;
  private int TPSDataEnemyArea_EnumRef = -1;
  private int TPSDataSpawnerIncident_TypeID = -1;
  private int TPSDataSpawnerIncident_EnumRef = -1;
  private int TPSDataSurfaceType_TypeID = -1;
  private int TPSDataSurfaceType_EnumRef = -1;
  private int TPSDataTokenType_TypeID = -1;
  private int TPSDataTokenType_EnumRef = -1;
  private int TPSDataBuffEffect_TypeID = -1;
  private int TPSDataBuffEffect_EnumRef = -1;
  private int TPSDataModSide_TypeID = -1;
  private int TPSDataModSide_EnumRef = -1;
  private int TPSDataDoorType_TypeID = -1;
  private int TPSDataDoorType_EnumRef = -1;
  private int TPSDataDialogueEvent_TypeID = -1;
  private int TPSDataDialogueEvent_EnumRef = -1;
  private int TPSDataSkillSpeedType_TypeID = -1;
  private int TPSDataSkillSpeedType_EnumRef = -1;
  private int TPSDataSkillType_TypeID = -1;
  private int TPSDataSkillType_EnumRef = -1;
  private int TPSDataAchieveCompleteType_TypeID = -1;
  private int TPSDataAchieveCompleteType_EnumRef = -1;
  private int TPSDataProgressType_TypeID = -1;
  private int TPSDataProgressType_EnumRef = -1;
  private int TPSDataLibraryType_TypeID = -1;
  private int TPSDataLibraryType_EnumRef = -1;
  private int TPSDataMailType_TypeID = -1;
  private int TPSDataMailType_EnumRef = -1;
  private int TPSDataMailTriggerEvent_TypeID = -1;
  private int TPSDataMailTriggerEvent_EnumRef = -1;
  private int TPSDataBoardType_TypeID = -1;
  private int TPSDataBoardType_EnumRef = -1;
  private int TPSDataBoardStyle_TypeID = -1;
  private int TPSDataBoardStyle_EnumRef = -1;
  private int TPSDataBlueprintCategory_TypeID = -1;
  private int TPSDataBlueprintCategory_EnumRef = -1;
  private int TPSDataGotoCategory_TypeID = -1;
  private int TPSDataGotoCategory_EnumRef = -1;
  private int TPSDataRuneType_TypeID = -1;
  private int TPSDataRuneType_EnumRef = -1;
  private int TPSDataHeadType_TypeID = -1;
  private int TPSDataHeadType_EnumRef = -1;
  private int TPSDataOnlyObjectType_TypeID = -1;
  private int TPSDataOnlyObjectType_EnumRef = -1;
  private int TPSDataInteractorType_TypeID = -1;
  private int TPSDataInteractorType_EnumRef = -1;
  private int TPSDataWaveType_TypeID = -1;
  private int TPSDataWaveType_EnumRef = -1;
  private int TPSDataWallaceType_TypeID = -1;
  private int TPSDataWallaceType_EnumRef = -1;
  private int TPSDataPuzzleType_TypeID = -1;
  private int TPSDataPuzzleType_EnumRef = -1;
  private int TPSDataRivenType_TypeID = -1;
  private int TPSDataRivenType_EnumRef = -1;
  private int TPSDataRivenEquipType_TypeID = -1;
  private int TPSDataRivenEquipType_EnumRef = -1;
  private int TPSDataModValueMultApply_TypeID = -1;
  private int TPSDataModValueMultApply_EnumRef = -1;
  private int TPSDataReloadType_TypeID = -1;
  private int TPSDataReloadType_EnumRef = -1;
  private int TPSDataNpcAreaName_TypeID = -1;
  private int TPSDataNpcAreaName_EnumRef = -1;
  private int TPSDataPolarityType_TypeID = -1;
  private int TPSDataPolarityType_EnumRef = -1;
  private int TPSDataThreatType_TypeID = -1;
  private int TPSDataThreatType_EnumRef = -1;
  private int TPSDataLevelMechanicType_TypeID = -1;
  private int TPSDataLevelMechanicType_EnumRef = -1;
  private int TPSDataDamageType_TypeID = -1;
  private int TPSDataDamageType_EnumRef = -1;
  private int TPSDataFixMode_TypeID = -1;
  private int TPSDataFixMode_EnumRef = -1;
  private int TPSDataDataType_TypeID = -1;
  private int TPSDataDataType_EnumRef = -1;
  private int TPSDataShdType_TypeID = -1;
  private int TPSDataShdType_EnumRef = -1;
  private int TPSDataUILevelMode_TypeID = -1;
  private int TPSDataUILevelMode_EnumRef = -1;
  private int TPSDataUILevelDrop_TypeID = -1;
  private int TPSDataUILevelDrop_EnumRef = -1;
  private int TPSDataCollectableType_TypeID = -1;
  private int TPSDataCollectableType_EnumRef = -1;
  private int TPSDataResourceTag_TypeID = -1;
  private int TPSDataResourceTag_EnumRef = -1;
  private int TPSDataExchangeTag_TypeID = -1;
  private int TPSDataExchangeTag_EnumRef = -1;
  private int TPSDataExplorationTaskType_TypeID = -1;
  private int TPSDataExplorationTaskType_EnumRef = -1;
  private int TPSDataInteractionInfoFlag_TypeID = -1;
  private int TPSDataInteractionInfoFlag_EnumRef = -1;
  private int TPSDataActivityType_TypeID = -1;
  private int TPSDataActivityType_EnumRef = -1;
  private int TPSDataLimitsType_TypeID = -1;
  private int TPSDataLimitsType_EnumRef = -1;
  private int TPSDataObjectType_TypeID = -1;
  private int TPSDataObjectType_EnumRef = -1;
  private int TPSDataTrailEffectType_TypeID = -1;
  private int TPSDataTrailEffectType_EnumRef = -1;
  private int TPSDataAppearType_TypeID = -1;
  private int TPSDataAppearType_EnumRef = -1;
  private int TPSDataFireMode_TypeID = -1;
  private int TPSDataFireMode_EnumRef = -1;
  private int TPSDataGObjectType_TypeID = -1;
  private int TPSDataGObjectType_EnumRef = -1;
  private int TPSDataPushpinType_TypeID = -1;
  private int TPSDataPushpinType_EnumRef = -1;
  private int TPSDataWeaponType_TypeID = -1;
  private int TPSDataWeaponType_EnumRef = -1;
  private int TPSDataRogueRoomType_TypeID = -1;
  private int TPSDataRogueRoomType_EnumRef = -1;
  private int TPSDataSystemAttributeType_TypeID = -1;
  private int TPSDataSystemAttributeType_EnumRef = -1;
  private int TPSDataSystemAttributeFixType_TypeID = -1;
  private int TPSDataSystemAttributeFixType_EnumRef = -1;
  private int TPSDataQTEType_TypeID = -1;
  private int TPSDataQTEType_EnumRef = -1;
  private int TPSDataRoundType_TypeID = -1;
  private int TPSDataRoundType_EnumRef = -1;
  private int TPSDataGuildRoomType_TypeID = -1;
  private int TPSDataGuildRoomType_EnumRef = -1;
  private int TPSDataCustomizeType_TypeID = -1;
  private int TPSDataCustomizeType_EnumRef = -1;
  private int TPSDataDialogueAnimType_TypeID = -1;
  private int TPSDataDialogueAnimType_EnumRef = -1;
  private int TPSDataGuildMissionTag_TypeID = -1;
  private int TPSDataGuildMissionTag_EnumRef = -1;
  private int TPSDataPdaSystemBtnType_TypeID = -1;
  private int TPSDataPdaSystemBtnType_EnumRef = -1;
  private int TPSDataVoicePlayType_TypeID = -1;
  private int TPSDataVoicePlayType_EnumRef = -1;
  private int TPSDataGetShadowWayType_TypeID = -1;
  private int TPSDataGetShadowWayType_EnumRef = -1;
  private int TPSDataFurCategory_TypeID = -1;
  private int TPSDataFurCategory_EnumRef = -1;
  private int TPSDataFurSubCategory_TypeID = -1;
  private int TPSDataFurSubCategory_EnumRef = -1;
  private int TPSDataMapType_TypeID = -1;
  private int TPSDataMapType_EnumRef = -1;
  private int TPSDataCommonAccessoryPartType_TypeID = -1;
  private int TPSDataCommonAccessoryPartType_EnumRef = -1;
  private int TPSDataCommonAccessoryType_TypeID = -1;
  private int TPSDataCommonAccessoryType_EnumRef = -1;
  private int TPSDataExpressionType_TypeID = -1;
  private int TPSDataExpressionType_EnumRef = -1;
  private int TPSDataProductionTag_TypeID = -1;
  private int TPSDataProductionTag_EnumRef = -1;
  private int TPSDataRogueItemType_TypeID = -1;
  private int TPSDataRogueItemType_EnumRef = -1;
  private int TPSDataFactionType_TypeID = -1;
  private int TPSDataFactionType_EnumRef = -1;
  private int TPSDataSpawnerEvent_TypeID = -1;
  private int TPSDataSpawnerEvent_EnumRef = -1;
  private int TPSDataQuestionType_TypeID = -1;
  private int TPSDataQuestionType_EnumRef = -1;
  private int TPSDataDirectorType_TypeID = -1;
  private int TPSDataDirectorType_EnumRef = -1;
  private int TPSDataSkillIsFather_TypeID = -1;
  private int TPSDataSkillIsFather_EnumRef = -1;
  private int TPSDataResearchTag_TypeID = -1;
  private int TPSDataResearchTag_EnumRef = -1;
  private int TPSDataDungeonAlternateType_TypeID = -1;
  private int TPSDataDungeonAlternateType_EnumRef = -1;
  private int TPSDataRogueRoomFlag_TypeID = -1;
  private int TPSDataRogueRoomFlag_EnumRef = -1;
  private int TPSDataFurBelong_TypeID = -1;
  private int TPSDataFurBelong_EnumRef = -1;
  private int TPSDataPetPartType_TypeID = -1;
  private int TPSDataPetPartType_EnumRef = -1;
  private int TPSDataBehaviorType_TypeID = -1;
  private int TPSDataBehaviorType_EnumRef = -1;
  private int TPSDataRGLCollectionType_TypeID = -1;
  private int TPSDataRGLCollectionType_EnumRef = -1;
  private int TPSDataRGLBehaviorLinkTag_TypeID = -1;
  private int TPSDataRGLBehaviorLinkTag_EnumRef = -1;
  private int TPSDataProSuitSourceType_TypeID = -1;
  private int TPSDataProSuitSourceType_EnumRef = -1;
  private int TPSLuaFrameworkGameSettingAttributeUIStyleEnum_TypeID = -1;
  private int TPSLuaFrameworkGameSettingAttributeUIStyleEnum_EnumRef = -1;
  private int FrameRenderRenderStateType_TypeID = -1;
  private int FrameRenderRenderStateType_EnumRef = -1;
  private int TPSNetNetRspType_TypeID = -1;
  private int TPSNetNetRspType_EnumRef = -1;
  private int TPSNetNetworkState_TypeID = -1;
  private int TPSNetNetworkState_EnumRef = -1;
  private int TPSLuaLuaDirty_TypeID = -1;
  private int TPSLuaLuaDirty_EnumRef = -1;
  private int TPSLuaLuaBattleTargetEnum_TypeID = -1;
  private int TPSLuaLuaBattleTargetEnum_EnumRef = -1;
  private int TPSLuaBuffFlagEnum_TypeID = -1;
  private int TPSLuaBuffFlagEnum_EnumRef = -1;
  private int TPSLuaRelicShopEnum_TypeID = -1;
  private int TPSLuaRelicShopEnum_EnumRef = -1;
  private int TPSLuaUseInterType_TypeID = -1;
  private int TPSLuaUseInterType_EnumRef = -1;
  private int TPSLuaUIEvent_TypeID = -1;
  private int TPSLuaUIEvent_EnumRef = -1;
  private int TPSLuaLayerType_TypeID = -1;
  private int TPSLuaLayerType_EnumRef = -1;
  private int TPSRunTimeAttributeStateType_TypeID = -1;
  private int TPSRunTimeAttributeStateType_EnumRef = -1;
  private int TPSRunTimeFireType_TypeID = -1;
  private int TPSRunTimeFireType_EnumRef = -1;
  private int TPSRunTimeAccessoryType_TypeID = -1;
  private int TPSRunTimeAccessoryType_EnumRef = -1;
  private int TPSRunTimeGameEventDamageSizeType_TypeID = -1;
  private int TPSRunTimeGameEventDamageSizeType_EnumRef = -1;
  private int TPSRunTimeGameEventDamageTextMergeType_TypeID = -1;
  private int TPSRunTimeGameEventDamageTextMergeType_EnumRef = -1;
  private int TPSRunTimeGameEventGameSettingTag_TypeID = -1;
  private int TPSRunTimeGameEventGameSettingTag_EnumRef = -1;
  private int TPSRunTimeGameEventAspectRatioType_TypeID = -1;
  private int TPSRunTimeGameEventAspectRatioType_EnumRef = -1;
  private int TPSRunTimeGameEventGlobalSensitiveType_TypeID = -1;
  private int TPSRunTimeGameEventGlobalSensitiveType_EnumRef = -1;
  private int TPSRunTimeQuestStageType_TypeID = -1;
  private int TPSRunTimeQuestStageType_EnumRef = -1;
  private int TPSRunTimeAttributesFriendCampUnitType_TypeID = -1;
  private int TPSRunTimeAttributesFriendCampUnitType_EnumRef = -1;
  private int TPSRunTimeBattleCalculateOperateType_TypeID = -1;
  private int TPSRunTimeBattleCalculateOperateType_EnumRef = -1;
  private int TPSRunTimeBattleExpType_TypeID = -1;
  private int TPSRunTimeBattleExpType_EnumRef = -1;
  private int TutorialDerivedClassTestEnumInner_TypeID = -1;
  private int TutorialDerivedClassTestEnumInner_EnumRef = -1;
  private int DGTweeningAutoPlay_TypeID = -1;
  private int DGTweeningAutoPlay_EnumRef = -1;
  private int DGTweeningAxisConstraint_TypeID = -1;
  private int DGTweeningAxisConstraint_EnumRef = -1;
  private int DGTweeningEase_TypeID = -1;
  private int DGTweeningEase_EnumRef = -1;
  private int DGTweeningLogBehaviour_TypeID = -1;
  private int DGTweeningLogBehaviour_EnumRef = -1;
  private int DGTweeningLoopType_TypeID = -1;
  private int DGTweeningLoopType_EnumRef = -1;
  private int DGTweeningPathMode_TypeID = -1;
  private int DGTweeningPathMode_EnumRef = -1;
  private int DGTweeningPathType_TypeID = -1;
  private int DGTweeningPathType_EnumRef = -1;
  private int DGTweeningRotateMode_TypeID = -1;
  private int DGTweeningRotateMode_EnumRef = -1;
  private int DGTweeningScrambleMode_TypeID = -1;
  private int DGTweeningScrambleMode_EnumRef = -1;
  private int DGTweeningTweenType_TypeID = -1;
  private int DGTweeningTweenType_EnumRef = -1;
  private int DGTweeningUpdateType_TypeID = -1;
  private int DGTweeningUpdateType_EnumRef = -1;
  private int RepeatType_TypeID = -1;
  private int RepeatType_EnumRef = -1;
  private int BestHTTPHTTPMethods_TypeID = -1;
  private int BestHTTPHTTPMethods_EnumRef = -1;
  private int BestHTTPHTTPRequestStates_TypeID = -1;
  private int BestHTTPHTTPRequestStates_EnumRef = -1;
  private int UnityEngineAnimatorControllerParameterType_TypeID = -1;
  private int UnityEngineAnimatorControllerParameterType_EnumRef = -1;
  private static XLua_Gen_Initer_Register__ s_gen_reg_dumb_obj = new XLua_Gen_Initer_Register__();
  internal MethodWrapsCache methodWrapsCache;
  internal ObjectCheckers objectCheckers;
  internal ObjectCasters objectCasters;
  internal readonly ObjectPool objects = new ObjectPool();
  internal readonly Dictionary<object, int> reverseMap = new Dictionary<object, int>((IEqualityComparer<object>) new ReferenceEqualsComparer());
  internal LuaEnv luaEnv;
  internal StaticLuaCallbacks metaFunctions;
  internal List<Assembly> assemblies;
  private lua_CSFunction importTypeFunction;
  private lua_CSFunction loadAssemblyFunction;
  private lua_CSFunction castFunction;
  private readonly Dictionary<System.Type, Action<IntPtr>> delayWrap = new Dictionary<System.Type, Action<IntPtr>>();
  private readonly Dictionary<System.Type, Func<int, LuaEnv, LuaBase>> interfaceBridgeCreators = new Dictionary<System.Type, Func<int, LuaEnv, LuaBase>>();
  private readonly Dictionary<System.Type, System.Type> aliasCfg = new Dictionary<System.Type, System.Type>();
  private Dictionary<System.Type, bool> loaded_types = new Dictionary<System.Type, bool>();
  public int cacheRef;
  private MethodInfo[] genericAction;
  private MethodInfo[] genericFunc;
  private Dictionary<System.Type, Func<DelegateBridgeBase, Delegate>> delegateCreatorCache = new Dictionary<System.Type, Func<DelegateBridgeBase, Delegate>>();
  private Dictionary<int, WeakReference> delegate_bridges = new Dictionary<int, WeakReference>();
  private int common_array_meta = -1;
  private int common_delegate_meta = -1;
  private int enumerable_pairs_func = -1;
  private Dictionary<System.Type, int> typeIdMap = new Dictionary<System.Type, int>();
  private Dictionary<int, System.Type> typeMap = new Dictionary<int, System.Type>();
  private HashSet<System.Type> privateAccessibleFlags = new HashSet<System.Type>();
  private Dictionary<object, int> enumMap = new Dictionary<object, int>();
  private List<lua_CSFunction> fix_cs_functions = new List<lua_CSFunction>();
  private Dictionary<System.Type, ObjectTranslator.PushCSObject> custom_push_funcs = new Dictionary<System.Type, ObjectTranslator.PushCSObject>();
  private Dictionary<System.Type, ObjectTranslator.GetCSObject> custom_get_funcs = new Dictionary<System.Type, ObjectTranslator.GetCSObject>();
  private Dictionary<System.Type, ObjectTranslator.UpdateCSObject> custom_update_funcs = new Dictionary<System.Type, ObjectTranslator.UpdateCSObject>();
  private Dictionary<System.Type, Delegate> push_func_with_type;
  private Dictionary<System.Type, Delegate> get_func_with_type;
  private int decimal_type_id = -1;

  private static ObjectTranslator.IniterAdderUnityEngineVector2 IniterAdderUnityEngineVector2_dumb_obj
  {
    get => ObjectTranslator.s_IniterAdderUnityEngineVector2_dumb_obj;
  }

  public void PushUnityEngineVector2(IntPtr L, Vector2 val)
  {
    if (this.UnityEngineVector2_TypeID == -1)
      this.UnityEngineVector2_TypeID = this.getTypeId(L, typeof (Vector2), out bool _);
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 8U, this.UnityEngineVector2_TypeID), 0, val))
      throw new Exception("pack fail fail for UnityEngine.Vector2 ,value=" + val.ToString());
  }

  public void Get(IntPtr L, int index, out Vector2 val)
  {
    switch (XLua.LuaDLL.Lua.lua_type(L, index))
    {
      case LuaTypes.LUA_TTABLE:
        CopyByValue.UnPack(this, L, index, out val);
        break;
      case LuaTypes.LUA_TUSERDATA:
        if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.UnityEngineVector2_TypeID)
          throw new Exception("invalid userdata for UnityEngine.Vector2");
        if (CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out val))
          break;
        throw new Exception("unpack fail for UnityEngine.Vector2");
      default:
        val = (Vector2) this.objectCasters.GetCaster(typeof (Vector2))(L, index, (object) null);
        break;
    }
  }

  public void UpdateUnityEngineVector2(IntPtr L, int index, Vector2 val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.UnityEngineVector2_TypeID)
      throw new Exception("invalid userdata for UnityEngine.Vector2");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, val))
      throw new Exception("pack fail for UnityEngine.Vector2 ,value=" + val.ToString());
  }

  public void PushUnityEngineVector3(IntPtr L, Vector3 val)
  {
    if (this.UnityEngineVector3_TypeID == -1)
      this.UnityEngineVector3_TypeID = this.getTypeId(L, typeof (Vector3), out bool _);
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 12U, this.UnityEngineVector3_TypeID), 0, val))
      throw new Exception("pack fail fail for UnityEngine.Vector3 ,value=" + val.ToString());
  }

  public void Get(IntPtr L, int index, out Vector3 val)
  {
    switch (XLua.LuaDLL.Lua.lua_type(L, index))
    {
      case LuaTypes.LUA_TTABLE:
        CopyByValue.UnPack(this, L, index, out val);
        break;
      case LuaTypes.LUA_TUSERDATA:
        if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.UnityEngineVector3_TypeID)
          throw new Exception("invalid userdata for UnityEngine.Vector3");
        if (CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out val))
          break;
        throw new Exception("unpack fail for UnityEngine.Vector3");
      default:
        val = (Vector3) this.objectCasters.GetCaster(typeof (Vector3))(L, index, (object) null);
        break;
    }
  }

  public void UpdateUnityEngineVector3(IntPtr L, int index, Vector3 val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.UnityEngineVector3_TypeID)
      throw new Exception("invalid userdata for UnityEngine.Vector3");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, val))
      throw new Exception("pack fail for UnityEngine.Vector3 ,value=" + val.ToString());
  }

  public void PushUnityEngineVector4(IntPtr L, Vector4 val)
  {
    if (this.UnityEngineVector4_TypeID == -1)
      this.UnityEngineVector4_TypeID = this.getTypeId(L, typeof (Vector4), out bool _);
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 16U /*0x10*/, this.UnityEngineVector4_TypeID), 0, val))
      throw new Exception("pack fail fail for UnityEngine.Vector4 ,value=" + val.ToString());
  }

  public void Get(IntPtr L, int index, out Vector4 val)
  {
    switch (XLua.LuaDLL.Lua.lua_type(L, index))
    {
      case LuaTypes.LUA_TTABLE:
        CopyByValue.UnPack(this, L, index, out val);
        break;
      case LuaTypes.LUA_TUSERDATA:
        if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.UnityEngineVector4_TypeID)
          throw new Exception("invalid userdata for UnityEngine.Vector4");
        if (CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out val))
          break;
        throw new Exception("unpack fail for UnityEngine.Vector4");
      default:
        val = (Vector4) this.objectCasters.GetCaster(typeof (Vector4))(L, index, (object) null);
        break;
    }
  }

  public void UpdateUnityEngineVector4(IntPtr L, int index, Vector4 val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.UnityEngineVector4_TypeID)
      throw new Exception("invalid userdata for UnityEngine.Vector4");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, val))
      throw new Exception("pack fail for UnityEngine.Vector4 ,value=" + val.ToString());
  }

  public void PushUnityEngineColor(IntPtr L, Color val)
  {
    if (this.UnityEngineColor_TypeID == -1)
      this.UnityEngineColor_TypeID = this.getTypeId(L, typeof (Color), out bool _);
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 16U /*0x10*/, this.UnityEngineColor_TypeID), 0, val))
      throw new Exception("pack fail fail for UnityEngine.Color ,value=" + val.ToString());
  }

  public void Get(IntPtr L, int index, out Color val)
  {
    switch (XLua.LuaDLL.Lua.lua_type(L, index))
    {
      case LuaTypes.LUA_TTABLE:
        CopyByValue.UnPack(this, L, index, out val);
        break;
      case LuaTypes.LUA_TUSERDATA:
        if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.UnityEngineColor_TypeID)
          throw new Exception("invalid userdata for UnityEngine.Color");
        if (CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out val))
          break;
        throw new Exception("unpack fail for UnityEngine.Color");
      default:
        val = (Color) this.objectCasters.GetCaster(typeof (Color))(L, index, (object) null);
        break;
    }
  }

  public void UpdateUnityEngineColor(IntPtr L, int index, Color val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.UnityEngineColor_TypeID)
      throw new Exception("invalid userdata for UnityEngine.Color");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, val))
      throw new Exception("pack fail for UnityEngine.Color ,value=" + val.ToString());
  }

  public void PushUnityEngineQuaternion(IntPtr L, Quaternion val)
  {
    if (this.UnityEngineQuaternion_TypeID == -1)
      this.UnityEngineQuaternion_TypeID = this.getTypeId(L, typeof (Quaternion), out bool _);
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 16U /*0x10*/, this.UnityEngineQuaternion_TypeID), 0, val))
      throw new Exception("pack fail fail for UnityEngine.Quaternion ,value=" + val.ToString());
  }

  public void Get(IntPtr L, int index, out Quaternion val)
  {
    switch (XLua.LuaDLL.Lua.lua_type(L, index))
    {
      case LuaTypes.LUA_TTABLE:
        CopyByValue.UnPack(this, L, index, out val);
        break;
      case LuaTypes.LUA_TUSERDATA:
        if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.UnityEngineQuaternion_TypeID)
          throw new Exception("invalid userdata for UnityEngine.Quaternion");
        if (CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out val))
          break;
        throw new Exception("unpack fail for UnityEngine.Quaternion");
      default:
        val = (Quaternion) this.objectCasters.GetCaster(typeof (Quaternion))(L, index, (object) null);
        break;
    }
  }

  public void UpdateUnityEngineQuaternion(IntPtr L, int index, Quaternion val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.UnityEngineQuaternion_TypeID)
      throw new Exception("invalid userdata for UnityEngine.Quaternion");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, val))
      throw new Exception("pack fail for UnityEngine.Quaternion ,value=" + val.ToString());
  }

  public void PushUnityEngineRay(IntPtr L, Ray val)
  {
    if (this.UnityEngineRay_TypeID == -1)
      this.UnityEngineRay_TypeID = this.getTypeId(L, typeof (Ray), out bool _);
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 24U, this.UnityEngineRay_TypeID), 0, val))
      throw new Exception("pack fail fail for UnityEngine.Ray ,value=" + val.ToString());
  }

  public void Get(IntPtr L, int index, out Ray val)
  {
    switch (XLua.LuaDLL.Lua.lua_type(L, index))
    {
      case LuaTypes.LUA_TTABLE:
        CopyByValue.UnPack(this, L, index, out val);
        break;
      case LuaTypes.LUA_TUSERDATA:
        if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.UnityEngineRay_TypeID)
          throw new Exception("invalid userdata for UnityEngine.Ray");
        if (CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out val))
          break;
        throw new Exception("unpack fail for UnityEngine.Ray");
      default:
        val = (Ray) this.objectCasters.GetCaster(typeof (Ray))(L, index, (object) null);
        break;
    }
  }

  public void UpdateUnityEngineRay(IntPtr L, int index, Ray val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.UnityEngineRay_TypeID)
      throw new Exception("invalid userdata for UnityEngine.Ray");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, val))
      throw new Exception("pack fail for UnityEngine.Ray ,value=" + val.ToString());
  }

  public void PushUnityEngineBounds(IntPtr L, Bounds val)
  {
    if (this.UnityEngineBounds_TypeID == -1)
      this.UnityEngineBounds_TypeID = this.getTypeId(L, typeof (Bounds), out bool _);
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 24U, this.UnityEngineBounds_TypeID), 0, val))
      throw new Exception("pack fail fail for UnityEngine.Bounds ,value=" + val.ToString());
  }

  public void Get(IntPtr L, int index, out Bounds val)
  {
    switch (XLua.LuaDLL.Lua.lua_type(L, index))
    {
      case LuaTypes.LUA_TTABLE:
        CopyByValue.UnPack(this, L, index, out val);
        break;
      case LuaTypes.LUA_TUSERDATA:
        if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.UnityEngineBounds_TypeID)
          throw new Exception("invalid userdata for UnityEngine.Bounds");
        if (CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out val))
          break;
        throw new Exception("unpack fail for UnityEngine.Bounds");
      default:
        val = (Bounds) this.objectCasters.GetCaster(typeof (Bounds))(L, index, (object) null);
        break;
    }
  }

  public void UpdateUnityEngineBounds(IntPtr L, int index, Bounds val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.UnityEngineBounds_TypeID)
      throw new Exception("invalid userdata for UnityEngine.Bounds");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, val))
      throw new Exception("pack fail for UnityEngine.Bounds ,value=" + val.ToString());
  }

  public void PushUnityEngineRay2D(IntPtr L, Ray2D val)
  {
    if (this.UnityEngineRay2D_TypeID == -1)
      this.UnityEngineRay2D_TypeID = this.getTypeId(L, typeof (Ray2D), out bool _);
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 16U /*0x10*/, this.UnityEngineRay2D_TypeID), 0, val))
      throw new Exception("pack fail fail for UnityEngine.Ray2D ,value=" + val.ToString());
  }

  public void Get(IntPtr L, int index, out Ray2D val)
  {
    switch (XLua.LuaDLL.Lua.lua_type(L, index))
    {
      case LuaTypes.LUA_TTABLE:
        CopyByValue.UnPack(this, L, index, out val);
        break;
      case LuaTypes.LUA_TUSERDATA:
        if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.UnityEngineRay2D_TypeID)
          throw new Exception("invalid userdata for UnityEngine.Ray2D");
        if (CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out val))
          break;
        throw new Exception("unpack fail for UnityEngine.Ray2D");
      default:
        val = (Ray2D) this.objectCasters.GetCaster(typeof (Ray2D))(L, index, (object) null);
        break;
    }
  }

  public void UpdateUnityEngineRay2D(IntPtr L, int index, Ray2D val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.UnityEngineRay2D_TypeID)
      throw new Exception("invalid userdata for UnityEngine.Ray2D");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, val))
      throw new Exception("pack fail for UnityEngine.Ray2D ,value=" + val.ToString());
  }

  public void PushUIThreeDimensionalCharaAccessoryData(IntPtr L, CharaAccessoryData val)
  {
    if (this.UIThreeDimensionalCharaAccessoryData_TypeID == -1)
      this.UIThreeDimensionalCharaAccessoryData_TypeID = this.getTypeId(L, typeof (CharaAccessoryData), out bool _);
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 64U /*0x40*/, this.UIThreeDimensionalCharaAccessoryData_TypeID), 0, val))
      throw new Exception("pack fail fail for UI.ThreeDimensional.CharaAccessoryData ,value=" + val.ToString());
  }

  public void Get(IntPtr L, int index, out CharaAccessoryData val)
  {
    switch (XLua.LuaDLL.Lua.lua_type(L, index))
    {
      case LuaTypes.LUA_TTABLE:
        CopyByValue.UnPack(this, L, index, out val);
        break;
      case LuaTypes.LUA_TUSERDATA:
        if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.UIThreeDimensionalCharaAccessoryData_TypeID)
          throw new Exception("invalid userdata for UI.ThreeDimensional.CharaAccessoryData");
        if (CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out val))
          break;
        throw new Exception("unpack fail for UI.ThreeDimensional.CharaAccessoryData");
      default:
        val = (CharaAccessoryData) this.objectCasters.GetCaster(typeof (CharaAccessoryData))(L, index, (object) null);
        break;
    }
  }

  public void UpdateUIThreeDimensionalCharaAccessoryData(
    IntPtr L,
    int index,
    CharaAccessoryData val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.UIThreeDimensionalCharaAccessoryData_TypeID)
      throw new Exception("invalid userdata for UI.ThreeDimensional.CharaAccessoryData");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, val))
      throw new Exception("pack fail for UI.ThreeDimensional.CharaAccessoryData ,value=" + val.ToString());
  }

  public void PushTPSLuaCharaModData(IntPtr L, CharaModData val)
  {
    if (this.TPSLuaCharaModData_TypeID == -1)
      this.TPSLuaCharaModData_TypeID = this.getTypeId(L, typeof (CharaModData), out bool _);
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 12U, this.TPSLuaCharaModData_TypeID), 0, val))
      throw new Exception("pack fail fail for TPS.Lua.CharaModData ,value=" + val.ToString());
  }

  public void Get(IntPtr L, int index, out CharaModData val)
  {
    switch (XLua.LuaDLL.Lua.lua_type(L, index))
    {
      case LuaTypes.LUA_TTABLE:
        CopyByValue.UnPack(this, L, index, out val);
        break;
      case LuaTypes.LUA_TUSERDATA:
        if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaCharaModData_TypeID)
          throw new Exception("invalid userdata for TPS.Lua.CharaModData");
        if (CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out val))
          break;
        throw new Exception("unpack fail for TPS.Lua.CharaModData");
      default:
        val = (CharaModData) this.objectCasters.GetCaster(typeof (CharaModData))(L, index, (object) null);
        break;
    }
  }

  public void UpdateTPSLuaCharaModData(IntPtr L, int index, CharaModData val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaCharaModData_TypeID)
      throw new Exception("invalid userdata for TPS.Lua.CharaModData");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, val))
      throw new Exception("pack fail for TPS.Lua.CharaModData ,value=" + val.ToString());
  }

  public void PushTPSLuaRivenAttribute(IntPtr L, RivenAttribute val)
  {
    if (this.TPSLuaRivenAttribute_TypeID == -1)
      this.TPSLuaRivenAttribute_TypeID = this.getTypeId(L, typeof (RivenAttribute), out bool _);
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 12U, this.TPSLuaRivenAttribute_TypeID), 0, val))
      throw new Exception("pack fail fail for TPS.Lua.RivenAttribute ,value=" + val.ToString());
  }

  public void Get(IntPtr L, int index, out RivenAttribute val)
  {
    switch (XLua.LuaDLL.Lua.lua_type(L, index))
    {
      case LuaTypes.LUA_TTABLE:
        CopyByValue.UnPack(this, L, index, out val);
        break;
      case LuaTypes.LUA_TUSERDATA:
        if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaRivenAttribute_TypeID)
          throw new Exception("invalid userdata for TPS.Lua.RivenAttribute");
        if (CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out val))
          break;
        throw new Exception("unpack fail for TPS.Lua.RivenAttribute");
      default:
        val = (RivenAttribute) this.objectCasters.GetCaster(typeof (RivenAttribute))(L, index, (object) null);
        break;
    }
  }

  public void UpdateTPSLuaRivenAttribute(IntPtr L, int index, RivenAttribute val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaRivenAttribute_TypeID)
      throw new Exception("invalid userdata for TPS.Lua.RivenAttribute");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, val))
      throw new Exception("pack fail for TPS.Lua.RivenAttribute ,value=" + val.ToString());
  }

  public void PushTPSLuaBuildItemData(IntPtr L, BuildItemData val)
  {
    if (this.TPSLuaBuildItemData_TypeID == -1)
      this.TPSLuaBuildItemData_TypeID = this.getTypeId(L, typeof (BuildItemData), out bool _);
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 8U, this.TPSLuaBuildItemData_TypeID), 0, val))
      throw new Exception("pack fail fail for TPS.Lua.BuildItemData ,value=" + val.ToString());
  }

  public void Get(IntPtr L, int index, out BuildItemData val)
  {
    switch (XLua.LuaDLL.Lua.lua_type(L, index))
    {
      case LuaTypes.LUA_TTABLE:
        CopyByValue.UnPack(this, L, index, out val);
        break;
      case LuaTypes.LUA_TUSERDATA:
        if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaBuildItemData_TypeID)
          throw new Exception("invalid userdata for TPS.Lua.BuildItemData");
        if (CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out val))
          break;
        throw new Exception("unpack fail for TPS.Lua.BuildItemData");
      default:
        val = (BuildItemData) this.objectCasters.GetCaster(typeof (BuildItemData))(L, index, (object) null);
        break;
    }
  }

  public void UpdateTPSLuaBuildItemData(IntPtr L, int index, BuildItemData val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaBuildItemData_TypeID)
      throw new Exception("invalid userdata for TPS.Lua.BuildItemData");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, val))
      throw new Exception("pack fail for TPS.Lua.BuildItemData ,value=" + val.ToString());
  }

  public void PushTPSLuaQuestData(IntPtr L, TPS.Lua.QuestData val)
  {
    if (this.TPSLuaQuestData_TypeID == -1)
      this.TPSLuaQuestData_TypeID = this.getTypeId(L, typeof (TPS.Lua.QuestData), out bool _);
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 8U, this.TPSLuaQuestData_TypeID), 0, val))
      throw new Exception("pack fail fail for TPS.Lua.QuestData ,value=" + val.ToString());
  }

  public void Get(IntPtr L, int index, out TPS.Lua.QuestData val)
  {
    switch (XLua.LuaDLL.Lua.lua_type(L, index))
    {
      case LuaTypes.LUA_TTABLE:
        CopyByValue.UnPack(this, L, index, out val);
        break;
      case LuaTypes.LUA_TUSERDATA:
        if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaQuestData_TypeID)
          throw new Exception("invalid userdata for TPS.Lua.QuestData");
        if (CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out val))
          break;
        throw new Exception("unpack fail for TPS.Lua.QuestData");
      default:
        val = (TPS.Lua.QuestData) this.objectCasters.GetCaster(typeof (TPS.Lua.QuestData))(L, index, (object) null);
        break;
    }
  }

  public void UpdateTPSLuaQuestData(IntPtr L, int index, TPS.Lua.QuestData val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaQuestData_TypeID)
      throw new Exception("invalid userdata for TPS.Lua.QuestData");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, val))
      throw new Exception("pack fail for TPS.Lua.QuestData ,value=" + val.ToString());
  }

  public void PushTPSLuaSkillTreeData(IntPtr L, SkillTreeData val)
  {
    if (this.TPSLuaSkillTreeData_TypeID == -1)
      this.TPSLuaSkillTreeData_TypeID = this.getTypeId(L, typeof (SkillTreeData), out bool _);
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 8U, this.TPSLuaSkillTreeData_TypeID), 0, val))
      throw new Exception("pack fail fail for TPS.Lua.SkillTreeData ,value=" + val.ToString());
  }

  public void Get(IntPtr L, int index, out SkillTreeData val)
  {
    switch (XLua.LuaDLL.Lua.lua_type(L, index))
    {
      case LuaTypes.LUA_TTABLE:
        CopyByValue.UnPack(this, L, index, out val);
        break;
      case LuaTypes.LUA_TUSERDATA:
        if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaSkillTreeData_TypeID)
          throw new Exception("invalid userdata for TPS.Lua.SkillTreeData");
        if (CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out val))
          break;
        throw new Exception("unpack fail for TPS.Lua.SkillTreeData");
      default:
        val = (SkillTreeData) this.objectCasters.GetCaster(typeof (SkillTreeData))(L, index, (object) null);
        break;
    }
  }

  public void UpdateTPSLuaSkillTreeData(IntPtr L, int index, SkillTreeData val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaSkillTreeData_TypeID)
      throw new Exception("invalid userdata for TPS.Lua.SkillTreeData");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, val))
      throw new Exception("pack fail for TPS.Lua.SkillTreeData ,value=" + val.ToString());
  }

  public void PushTPSLuaSimpleItemData(IntPtr L, SimpleItemData val)
  {
    if (this.TPSLuaSimpleItemData_TypeID == -1)
      this.TPSLuaSimpleItemData_TypeID = this.getTypeId(L, typeof (SimpleItemData), out bool _);
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 48U /*0x30*/, this.TPSLuaSimpleItemData_TypeID), 0, val))
      throw new Exception("pack fail fail for TPS.Lua.SimpleItemData ,value=" + val.ToString());
  }

  public void Get(IntPtr L, int index, out SimpleItemData val)
  {
    switch (XLua.LuaDLL.Lua.lua_type(L, index))
    {
      case LuaTypes.LUA_TTABLE:
        CopyByValue.UnPack(this, L, index, out val);
        break;
      case LuaTypes.LUA_TUSERDATA:
        if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaSimpleItemData_TypeID)
          throw new Exception("invalid userdata for TPS.Lua.SimpleItemData");
        if (CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out val))
          break;
        throw new Exception("unpack fail for TPS.Lua.SimpleItemData");
      default:
        val = (SimpleItemData) this.objectCasters.GetCaster(typeof (SimpleItemData))(L, index, (object) null);
        break;
    }
  }

  public void UpdateTPSLuaSimpleItemData(IntPtr L, int index, SimpleItemData val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaSimpleItemData_TypeID)
      throw new Exception("invalid userdata for TPS.Lua.SimpleItemData");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, val))
      throw new Exception("pack fail for TPS.Lua.SimpleItemData ,value=" + val.ToString());
  }

  public void PushTPSLuaUnitFinalOutAttrResult(IntPtr L, UnitFinalOutAttrResult val)
  {
    if (this.TPSLuaUnitFinalOutAttrResult_TypeID == -1)
      this.TPSLuaUnitFinalOutAttrResult_TypeID = this.getTypeId(L, typeof (UnitFinalOutAttrResult), out bool _);
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 40U, this.TPSLuaUnitFinalOutAttrResult_TypeID), 0, val))
      throw new Exception("pack fail fail for TPS.Lua.UnitFinalOutAttrResult ,value=" + val.ToString());
  }

  public void Get(IntPtr L, int index, out UnitFinalOutAttrResult val)
  {
    switch (XLua.LuaDLL.Lua.lua_type(L, index))
    {
      case LuaTypes.LUA_TTABLE:
        CopyByValue.UnPack(this, L, index, out val);
        break;
      case LuaTypes.LUA_TUSERDATA:
        if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaUnitFinalOutAttrResult_TypeID)
          throw new Exception("invalid userdata for TPS.Lua.UnitFinalOutAttrResult");
        if (CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out val))
          break;
        throw new Exception("unpack fail for TPS.Lua.UnitFinalOutAttrResult");
      default:
        val = (UnitFinalOutAttrResult) this.objectCasters.GetCaster(typeof (UnitFinalOutAttrResult))(L, index, (object) null);
        break;
    }
  }

  public void UpdateTPSLuaUnitFinalOutAttrResult(IntPtr L, int index, UnitFinalOutAttrResult val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaUnitFinalOutAttrResult_TypeID)
      throw new Exception("invalid userdata for TPS.Lua.UnitFinalOutAttrResult");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, val))
      throw new Exception("pack fail for TPS.Lua.UnitFinalOutAttrResult ,value=" + val.ToString());
  }

  public void PushKeywordBtnType(IntPtr L, KeywordBtnType val)
  {
    if (this.KeywordBtnType_TypeID == -1)
    {
      this.KeywordBtnType_TypeID = this.getTypeId(L, typeof (KeywordBtnType), out bool _);
      if (this.KeywordBtnType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (KeywordBtnType));
        this.KeywordBtnType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.KeywordBtnType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.KeywordBtnType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for KeywordBtnType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.KeywordBtnType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out KeywordBtnType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.KeywordBtnType_TypeID)
        throw new Exception("invalid userdata for KeywordBtnType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for KeywordBtnType");
      val = (KeywordBtnType) field;
    }
    else
      val = (KeywordBtnType) this.objectCasters.GetCaster(typeof (KeywordBtnType))(L, index, (object) null);
  }

  public void UpdateKeywordBtnType(IntPtr L, int index, KeywordBtnType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.KeywordBtnType_TypeID)
      throw new Exception("invalid userdata for KeywordBtnType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for KeywordBtnType ,value=" + val.ToString());
  }

  public void PushKeywordOperateType(IntPtr L, KeywordOperateType val)
  {
    if (this.KeywordOperateType_TypeID == -1)
    {
      this.KeywordOperateType_TypeID = this.getTypeId(L, typeof (KeywordOperateType), out bool _);
      if (this.KeywordOperateType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (KeywordOperateType));
        this.KeywordOperateType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.KeywordOperateType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.KeywordOperateType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for KeywordOperateType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.KeywordOperateType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out KeywordOperateType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.KeywordOperateType_TypeID)
        throw new Exception("invalid userdata for KeywordOperateType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for KeywordOperateType");
      val = (KeywordOperateType) field;
    }
    else
      val = (KeywordOperateType) this.objectCasters.GetCaster(typeof (KeywordOperateType))(L, index, (object) null);
  }

  public void UpdateKeywordOperateType(IntPtr L, int index, KeywordOperateType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.KeywordOperateType_TypeID)
      throw new Exception("invalid userdata for KeywordOperateType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for KeywordOperateType ,value=" + val.ToString());
  }

  public void PushGuideTipsType(IntPtr L, GuideTipsType val)
  {
    if (this.GuideTipsType_TypeID == -1)
    {
      this.GuideTipsType_TypeID = this.getTypeId(L, typeof (GuideTipsType), out bool _);
      if (this.GuideTipsType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (GuideTipsType));
        this.GuideTipsType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.GuideTipsType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.GuideTipsType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for GuideTipsType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.GuideTipsType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out GuideTipsType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.GuideTipsType_TypeID)
        throw new Exception("invalid userdata for GuideTipsType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for GuideTipsType");
      val = (GuideTipsType) field;
    }
    else
      val = (GuideTipsType) this.objectCasters.GetCaster(typeof (GuideTipsType))(L, index, (object) null);
  }

  public void UpdateGuideTipsType(IntPtr L, int index, GuideTipsType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.GuideTipsType_TypeID)
      throw new Exception("invalid userdata for GuideTipsType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for GuideTipsType ,value=" + val.ToString());
  }

  public void PushCursorFlag(IntPtr L, CursorFlag val)
  {
    if (this.CursorFlag_TypeID == -1)
    {
      this.CursorFlag_TypeID = this.getTypeId(L, typeof (CursorFlag), out bool _);
      if (this.CursorFlag_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (CursorFlag));
        this.CursorFlag_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.CursorFlag_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.CursorFlag_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for CursorFlag ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.CursorFlag_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out CursorFlag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.CursorFlag_TypeID)
        throw new Exception("invalid userdata for CursorFlag");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for CursorFlag");
      val = (CursorFlag) field;
    }
    else
      val = (CursorFlag) this.objectCasters.GetCaster(typeof (CursorFlag))(L, index, (object) null);
  }

  public void UpdateCursorFlag(IntPtr L, int index, CursorFlag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.CursorFlag_TypeID)
      throw new Exception("invalid userdata for CursorFlag");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for CursorFlag ,value=" + val.ToString());
  }

  public void PushAnimType(IntPtr L, AnimType val)
  {
    if (this.AnimType_TypeID == -1)
    {
      this.AnimType_TypeID = this.getTypeId(L, typeof (AnimType), out bool _);
      if (this.AnimType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (AnimType));
        this.AnimType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.AnimType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.AnimType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for AnimType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.AnimType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out AnimType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.AnimType_TypeID)
        throw new Exception("invalid userdata for AnimType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for AnimType");
      val = (AnimType) field;
    }
    else
      val = (AnimType) this.objectCasters.GetCaster(typeof (AnimType))(L, index, (object) null);
  }

  public void UpdateAnimType(IntPtr L, int index, AnimType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.AnimType_TypeID)
      throw new Exception("invalid userdata for AnimType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for AnimType ,value=" + val.ToString());
  }

  public void PushInterpType(IntPtr L, InterpType val)
  {
    if (this.InterpType_TypeID == -1)
    {
      this.InterpType_TypeID = this.getTypeId(L, typeof (InterpType), out bool _);
      if (this.InterpType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (InterpType));
        this.InterpType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.InterpType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.InterpType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for InterpType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.InterpType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out InterpType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.InterpType_TypeID)
        throw new Exception("invalid userdata for InterpType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for InterpType");
      val = (InterpType) field;
    }
    else
      val = (InterpType) this.objectCasters.GetCaster(typeof (InterpType))(L, index, (object) null);
  }

  public void UpdateInterpType(IntPtr L, int index, InterpType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.InterpType_TypeID)
      throw new Exception("invalid userdata for InterpType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for InterpType ,value=" + val.ToString());
  }

  public void PushInputUIEventType(IntPtr L, InputUIEventType val)
  {
    if (this.InputUIEventType_TypeID == -1)
    {
      this.InputUIEventType_TypeID = this.getTypeId(L, typeof (InputUIEventType), out bool _);
      if (this.InputUIEventType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (InputUIEventType));
        this.InputUIEventType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.InputUIEventType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.InputUIEventType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for InputUIEventType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.InputUIEventType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out InputUIEventType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.InputUIEventType_TypeID)
        throw new Exception("invalid userdata for InputUIEventType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for InputUIEventType");
      val = (InputUIEventType) field;
    }
    else
      val = (InputUIEventType) this.objectCasters.GetCaster(typeof (InputUIEventType))(L, index, (object) null);
  }

  public void UpdateInputUIEventType(IntPtr L, int index, InputUIEventType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.InputUIEventType_TypeID)
      throw new Exception("invalid userdata for InputUIEventType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for InputUIEventType ,value=" + val.ToString());
  }

  public void PushTutorialTestEnum(IntPtr L, TestEnum val)
  {
    if (this.TutorialTestEnum_TypeID == -1)
    {
      this.TutorialTestEnum_TypeID = this.getTypeId(L, typeof (TestEnum), out bool _);
      if (this.TutorialTestEnum_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (TestEnum));
        this.TutorialTestEnum_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TutorialTestEnum_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TutorialTestEnum_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for Tutorial.TestEnum ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TutorialTestEnum_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out TestEnum val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TutorialTestEnum_TypeID)
        throw new Exception("invalid userdata for Tutorial.TestEnum");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for Tutorial.TestEnum");
      val = (TestEnum) field;
    }
    else
      val = (TestEnum) this.objectCasters.GetCaster(typeof (TestEnum))(L, index, (object) null);
  }

  public void UpdateTutorialTestEnum(IntPtr L, int index, TestEnum val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TutorialTestEnum_TypeID)
      throw new Exception("invalid userdata for Tutorial.TestEnum");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for Tutorial.TestEnum ,value=" + val.ToString());
  }

  public void PushUIThreeDimensionalAnimationMode(IntPtr L, AnimationMode val)
  {
    if (this.UIThreeDimensionalAnimationMode_TypeID == -1)
    {
      this.UIThreeDimensionalAnimationMode_TypeID = this.getTypeId(L, typeof (AnimationMode), out bool _);
      if (this.UIThreeDimensionalAnimationMode_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (AnimationMode));
        this.UIThreeDimensionalAnimationMode_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.UIThreeDimensionalAnimationMode_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.UIThreeDimensionalAnimationMode_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for UI.ThreeDimensional.AnimationMode ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.UIThreeDimensionalAnimationMode_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out AnimationMode val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.UIThreeDimensionalAnimationMode_TypeID)
        throw new Exception("invalid userdata for UI.ThreeDimensional.AnimationMode");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for UI.ThreeDimensional.AnimationMode");
      val = (AnimationMode) field;
    }
    else
      val = (AnimationMode) this.objectCasters.GetCaster(typeof (AnimationMode))(L, index, (object) null);
  }

  public void UpdateUIThreeDimensionalAnimationMode(IntPtr L, int index, AnimationMode val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.UIThreeDimensionalAnimationMode_TypeID)
      throw new Exception("invalid userdata for UI.ThreeDimensional.AnimationMode");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for UI.ThreeDimensional.AnimationMode ,value=" + val.ToString());
  }

  public void PushTPSDataDroneType(IntPtr L, DroneType val)
  {
    if (this.TPSDataDroneType_TypeID == -1)
    {
      this.TPSDataDroneType_TypeID = this.getTypeId(L, typeof (DroneType), out bool _);
      if (this.TPSDataDroneType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (DroneType));
        this.TPSDataDroneType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataDroneType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataDroneType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.DroneType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataDroneType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out DroneType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDroneType_TypeID)
        throw new Exception("invalid userdata for TPSData.DroneType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.DroneType");
      val = (DroneType) field;
    }
    else
      val = (DroneType) this.objectCasters.GetCaster(typeof (DroneType))(L, index, (object) null);
  }

  public void UpdateTPSDataDroneType(IntPtr L, int index, DroneType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDroneType_TypeID)
      throw new Exception("invalid userdata for TPSData.DroneType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.DroneType ,value=" + val.ToString());
  }

  public void PushTPSDataEnmType(IntPtr L, EnmType val)
  {
    if (this.TPSDataEnmType_TypeID == -1)
    {
      this.TPSDataEnmType_TypeID = this.getTypeId(L, typeof (EnmType), out bool _);
      if (this.TPSDataEnmType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (EnmType));
        this.TPSDataEnmType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataEnmType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataEnmType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.EnmType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataEnmType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out EnmType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataEnmType_TypeID)
        throw new Exception("invalid userdata for TPSData.EnmType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.EnmType");
      val = (EnmType) field;
    }
    else
      val = (EnmType) this.objectCasters.GetCaster(typeof (EnmType))(L, index, (object) null);
  }

  public void UpdateTPSDataEnmType(IntPtr L, int index, EnmType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataEnmType_TypeID)
      throw new Exception("invalid userdata for TPSData.EnmType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.EnmType ,value=" + val.ToString());
  }

  public void PushTPSDataCampEnmType(IntPtr L, CampEnmType val)
  {
    if (this.TPSDataCampEnmType_TypeID == -1)
    {
      this.TPSDataCampEnmType_TypeID = this.getTypeId(L, typeof (CampEnmType), out bool _);
      if (this.TPSDataCampEnmType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (CampEnmType));
        this.TPSDataCampEnmType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataCampEnmType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataCampEnmType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.CampEnmType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataCampEnmType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out CampEnmType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataCampEnmType_TypeID)
        throw new Exception("invalid userdata for TPSData.CampEnmType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.CampEnmType");
      val = (CampEnmType) field;
    }
    else
      val = (CampEnmType) this.objectCasters.GetCaster(typeof (CampEnmType))(L, index, (object) null);
  }

  public void UpdateTPSDataCampEnmType(IntPtr L, int index, CampEnmType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataCampEnmType_TypeID)
      throw new Exception("invalid userdata for TPSData.CampEnmType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.CampEnmType ,value=" + val.ToString());
  }

  public void PushTPSDataSkillTag(IntPtr L, SkillTag val)
  {
    if (this.TPSDataSkillTag_TypeID == -1)
    {
      this.TPSDataSkillTag_TypeID = this.getTypeId(L, typeof (SkillTag), out bool _);
      if (this.TPSDataSkillTag_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (SkillTag));
        this.TPSDataSkillTag_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataSkillTag_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataSkillTag_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.SkillTag ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataSkillTag_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out SkillTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSkillTag_TypeID)
        throw new Exception("invalid userdata for TPSData.SkillTag");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.SkillTag");
      val = (SkillTag) field;
    }
    else
      val = (SkillTag) this.objectCasters.GetCaster(typeof (SkillTag))(L, index, (object) null);
  }

  public void UpdateTPSDataSkillTag(IntPtr L, int index, SkillTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSkillTag_TypeID)
      throw new Exception("invalid userdata for TPSData.SkillTag");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.SkillTag ,value=" + val.ToString());
  }

  public void PushTPSDataInkTag(IntPtr L, InkTag val)
  {
    if (this.TPSDataInkTag_TypeID == -1)
    {
      this.TPSDataInkTag_TypeID = this.getTypeId(L, typeof (InkTag), out bool _);
      if (this.TPSDataInkTag_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (InkTag));
        this.TPSDataInkTag_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataInkTag_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataInkTag_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.InkTag ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataInkTag_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out InkTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataInkTag_TypeID)
        throw new Exception("invalid userdata for TPSData.InkTag");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.InkTag");
      val = (InkTag) field;
    }
    else
      val = (InkTag) this.objectCasters.GetCaster(typeof (InkTag))(L, index, (object) null);
  }

  public void UpdateTPSDataInkTag(IntPtr L, int index, InkTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataInkTag_TypeID)
      throw new Exception("invalid userdata for TPSData.InkTag");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.InkTag ,value=" + val.ToString());
  }

  public void PushTPSDataSceneCategory(IntPtr L, SceneCategory val)
  {
    if (this.TPSDataSceneCategory_TypeID == -1)
    {
      this.TPSDataSceneCategory_TypeID = this.getTypeId(L, typeof (SceneCategory), out bool _);
      if (this.TPSDataSceneCategory_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (SceneCategory));
        this.TPSDataSceneCategory_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataSceneCategory_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataSceneCategory_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.SceneCategory ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataSceneCategory_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out SceneCategory val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSceneCategory_TypeID)
        throw new Exception("invalid userdata for TPSData.SceneCategory");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.SceneCategory");
      val = (SceneCategory) field;
    }
    else
      val = (SceneCategory) this.objectCasters.GetCaster(typeof (SceneCategory))(L, index, (object) null);
  }

  public void UpdateTPSDataSceneCategory(IntPtr L, int index, SceneCategory val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSceneCategory_TypeID)
      throw new Exception("invalid userdata for TPSData.SceneCategory");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.SceneCategory ,value=" + val.ToString());
  }

  public void PushTPSDataSortKey(IntPtr L, SortKey val)
  {
    if (this.TPSDataSortKey_TypeID == -1)
    {
      this.TPSDataSortKey_TypeID = this.getTypeId(L, typeof (SortKey), out bool _);
      if (this.TPSDataSortKey_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (SortKey));
        this.TPSDataSortKey_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataSortKey_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataSortKey_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.SortKey ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataSortKey_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out SortKey val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSortKey_TypeID)
        throw new Exception("invalid userdata for TPSData.SortKey");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.SortKey");
      val = (SortKey) field;
    }
    else
      val = (SortKey) this.objectCasters.GetCaster(typeof (SortKey))(L, index, (object) null);
  }

  public void UpdateTPSDataSortKey(IntPtr L, int index, SortKey val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSortKey_TypeID)
      throw new Exception("invalid userdata for TPSData.SortKey");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.SortKey ,value=" + val.ToString());
  }

  public void PushTPSDataSceneType(IntPtr L, SceneType val)
  {
    if (this.TPSDataSceneType_TypeID == -1)
    {
      this.TPSDataSceneType_TypeID = this.getTypeId(L, typeof (SceneType), out bool _);
      if (this.TPSDataSceneType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (SceneType));
        this.TPSDataSceneType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataSceneType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataSceneType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.SceneType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataSceneType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out SceneType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSceneType_TypeID)
        throw new Exception("invalid userdata for TPSData.SceneType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.SceneType");
      val = (SceneType) field;
    }
    else
      val = (SceneType) this.objectCasters.GetCaster(typeof (SceneType))(L, index, (object) null);
  }

  public void UpdateTPSDataSceneType(IntPtr L, int index, SceneType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSceneType_TypeID)
      throw new Exception("invalid userdata for TPSData.SceneType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.SceneType ,value=" + val.ToString());
  }

  public void PushTPSDataSkillModule(IntPtr L, SkillModule val)
  {
    if (this.TPSDataSkillModule_TypeID == -1)
    {
      this.TPSDataSkillModule_TypeID = this.getTypeId(L, typeof (SkillModule), out bool _);
      if (this.TPSDataSkillModule_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (SkillModule));
        this.TPSDataSkillModule_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataSkillModule_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataSkillModule_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.SkillModule ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataSkillModule_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out SkillModule val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSkillModule_TypeID)
        throw new Exception("invalid userdata for TPSData.SkillModule");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.SkillModule");
      val = (SkillModule) field;
    }
    else
      val = (SkillModule) this.objectCasters.GetCaster(typeof (SkillModule))(L, index, (object) null);
  }

  public void UpdateTPSDataSkillModule(IntPtr L, int index, SkillModule val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSkillModule_TypeID)
      throw new Exception("invalid userdata for TPSData.SkillModule");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.SkillModule ,value=" + val.ToString());
  }

  public void PushTPSDataSkillInteractive(IntPtr L, SkillInteractive val)
  {
    if (this.TPSDataSkillInteractive_TypeID == -1)
    {
      this.TPSDataSkillInteractive_TypeID = this.getTypeId(L, typeof (SkillInteractive), out bool _);
      if (this.TPSDataSkillInteractive_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (SkillInteractive));
        this.TPSDataSkillInteractive_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataSkillInteractive_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataSkillInteractive_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.SkillInteractive ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataSkillInteractive_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out SkillInteractive val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSkillInteractive_TypeID)
        throw new Exception("invalid userdata for TPSData.SkillInteractive");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.SkillInteractive");
      val = (SkillInteractive) field;
    }
    else
      val = (SkillInteractive) this.objectCasters.GetCaster(typeof (SkillInteractive))(L, index, (object) null);
  }

  public void UpdateTPSDataSkillInteractive(IntPtr L, int index, SkillInteractive val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSkillInteractive_TypeID)
      throw new Exception("invalid userdata for TPSData.SkillInteractive");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.SkillInteractive ,value=" + val.ToString());
  }

  public void PushTPSDataSkillCost(IntPtr L, SkillCost val)
  {
    if (this.TPSDataSkillCost_TypeID == -1)
    {
      this.TPSDataSkillCost_TypeID = this.getTypeId(L, typeof (SkillCost), out bool _);
      if (this.TPSDataSkillCost_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (SkillCost));
        this.TPSDataSkillCost_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataSkillCost_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataSkillCost_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.SkillCost ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataSkillCost_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out SkillCost val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSkillCost_TypeID)
        throw new Exception("invalid userdata for TPSData.SkillCost");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.SkillCost");
      val = (SkillCost) field;
    }
    else
      val = (SkillCost) this.objectCasters.GetCaster(typeof (SkillCost))(L, index, (object) null);
  }

  public void UpdateTPSDataSkillCost(IntPtr L, int index, SkillCost val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSkillCost_TypeID)
      throw new Exception("invalid userdata for TPSData.SkillCost");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.SkillCost ,value=" + val.ToString());
  }

  public void PushTPSDataModCardTrait(IntPtr L, ModCardTrait val)
  {
    if (this.TPSDataModCardTrait_TypeID == -1)
    {
      this.TPSDataModCardTrait_TypeID = this.getTypeId(L, typeof (ModCardTrait), out bool _);
      if (this.TPSDataModCardTrait_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ModCardTrait));
        this.TPSDataModCardTrait_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataModCardTrait_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataModCardTrait_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ModCardTrait ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataModCardTrait_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ModCardTrait val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataModCardTrait_TypeID)
        throw new Exception("invalid userdata for TPSData.ModCardTrait");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ModCardTrait");
      val = (ModCardTrait) field;
    }
    else
      val = (ModCardTrait) this.objectCasters.GetCaster(typeof (ModCardTrait))(L, index, (object) null);
  }

  public void UpdateTPSDataModCardTrait(IntPtr L, int index, ModCardTrait val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataModCardTrait_TypeID)
      throw new Exception("invalid userdata for TPSData.ModCardTrait");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ModCardTrait ,value=" + val.ToString());
  }

  public void PushTPSDataBPQuestType(IntPtr L, BPQuestType val)
  {
    if (this.TPSDataBPQuestType_TypeID == -1)
    {
      this.TPSDataBPQuestType_TypeID = this.getTypeId(L, typeof (BPQuestType), out bool _);
      if (this.TPSDataBPQuestType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (BPQuestType));
        this.TPSDataBPQuestType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataBPQuestType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataBPQuestType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.BPQuestType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataBPQuestType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out BPQuestType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBPQuestType_TypeID)
        throw new Exception("invalid userdata for TPSData.BPQuestType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.BPQuestType");
      val = (BPQuestType) field;
    }
    else
      val = (BPQuestType) this.objectCasters.GetCaster(typeof (BPQuestType))(L, index, (object) null);
  }

  public void UpdateTPSDataBPQuestType(IntPtr L, int index, BPQuestType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBPQuestType_TypeID)
      throw new Exception("invalid userdata for TPSData.BPQuestType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.BPQuestType ,value=" + val.ToString());
  }

  public void PushTPSDataBountyType(IntPtr L, BountyType val)
  {
    if (this.TPSDataBountyType_TypeID == -1)
    {
      this.TPSDataBountyType_TypeID = this.getTypeId(L, typeof (BountyType), out bool _);
      if (this.TPSDataBountyType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (BountyType));
        this.TPSDataBountyType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataBountyType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataBountyType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.BountyType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataBountyType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out BountyType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBountyType_TypeID)
        throw new Exception("invalid userdata for TPSData.BountyType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.BountyType");
      val = (BountyType) field;
    }
    else
      val = (BountyType) this.objectCasters.GetCaster(typeof (BountyType))(L, index, (object) null);
  }

  public void UpdateTPSDataBountyType(IntPtr L, int index, BountyType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBountyType_TypeID)
      throw new Exception("invalid userdata for TPSData.BountyType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.BountyType ,value=" + val.ToString());
  }

  public void PushTPSDataLandMarkType(IntPtr L, LandMarkType val)
  {
    if (this.TPSDataLandMarkType_TypeID == -1)
    {
      this.TPSDataLandMarkType_TypeID = this.getTypeId(L, typeof (LandMarkType), out bool _);
      if (this.TPSDataLandMarkType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (LandMarkType));
        this.TPSDataLandMarkType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataLandMarkType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataLandMarkType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.LandMarkType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataLandMarkType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out LandMarkType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataLandMarkType_TypeID)
        throw new Exception("invalid userdata for TPSData.LandMarkType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.LandMarkType");
      val = (LandMarkType) field;
    }
    else
      val = (LandMarkType) this.objectCasters.GetCaster(typeof (LandMarkType))(L, index, (object) null);
  }

  public void UpdateTPSDataLandMarkType(IntPtr L, int index, LandMarkType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataLandMarkType_TypeID)
      throw new Exception("invalid userdata for TPSData.LandMarkType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.LandMarkType ,value=" + val.ToString());
  }

  public void PushTPSDataMarketShowCategory(IntPtr L, MarketShowCategory val)
  {
    if (this.TPSDataMarketShowCategory_TypeID == -1)
    {
      this.TPSDataMarketShowCategory_TypeID = this.getTypeId(L, typeof (MarketShowCategory), out bool _);
      if (this.TPSDataMarketShowCategory_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (MarketShowCategory));
        this.TPSDataMarketShowCategory_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataMarketShowCategory_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataMarketShowCategory_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.MarketShowCategory ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataMarketShowCategory_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out MarketShowCategory val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataMarketShowCategory_TypeID)
        throw new Exception("invalid userdata for TPSData.MarketShowCategory");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.MarketShowCategory");
      val = (MarketShowCategory) field;
    }
    else
      val = (MarketShowCategory) this.objectCasters.GetCaster(typeof (MarketShowCategory))(L, index, (object) null);
  }

  public void UpdateTPSDataMarketShowCategory(IntPtr L, int index, MarketShowCategory val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataMarketShowCategory_TypeID)
      throw new Exception("invalid userdata for TPSData.MarketShowCategory");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.MarketShowCategory ,value=" + val.ToString());
  }

  public void PushTPSDataFilterType(IntPtr L, FilterType val)
  {
    if (this.TPSDataFilterType_TypeID == -1)
    {
      this.TPSDataFilterType_TypeID = this.getTypeId(L, typeof (FilterType), out bool _);
      if (this.TPSDataFilterType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (FilterType));
        this.TPSDataFilterType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataFilterType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataFilterType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.FilterType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataFilterType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out FilterType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataFilterType_TypeID)
        throw new Exception("invalid userdata for TPSData.FilterType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.FilterType");
      val = (FilterType) field;
    }
    else
      val = (FilterType) this.objectCasters.GetCaster(typeof (FilterType))(L, index, (object) null);
  }

  public void UpdateTPSDataFilterType(IntPtr L, int index, FilterType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataFilterType_TypeID)
      throw new Exception("invalid userdata for TPSData.FilterType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.FilterType ,value=" + val.ToString());
  }

  public void PushTPSDataSupportGroup(IntPtr L, SupportGroup val)
  {
    if (this.TPSDataSupportGroup_TypeID == -1)
    {
      this.TPSDataSupportGroup_TypeID = this.getTypeId(L, typeof (SupportGroup), out bool _);
      if (this.TPSDataSupportGroup_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (SupportGroup));
        this.TPSDataSupportGroup_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataSupportGroup_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataSupportGroup_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.SupportGroup ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataSupportGroup_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out SupportGroup val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSupportGroup_TypeID)
        throw new Exception("invalid userdata for TPSData.SupportGroup");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.SupportGroup");
      val = (SupportGroup) field;
    }
    else
      val = (SupportGroup) this.objectCasters.GetCaster(typeof (SupportGroup))(L, index, (object) null);
  }

  public void UpdateTPSDataSupportGroup(IntPtr L, int index, SupportGroup val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSupportGroup_TypeID)
      throw new Exception("invalid userdata for TPSData.SupportGroup");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.SupportGroup ,value=" + val.ToString());
  }

  public void PushTPSDataEventTypeSystem(IntPtr L, EventTypeSystem val)
  {
    if (this.TPSDataEventTypeSystem_TypeID == -1)
    {
      this.TPSDataEventTypeSystem_TypeID = this.getTypeId(L, typeof (EventTypeSystem), out bool _);
      if (this.TPSDataEventTypeSystem_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (EventTypeSystem));
        this.TPSDataEventTypeSystem_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataEventTypeSystem_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataEventTypeSystem_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.EventTypeSystem ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataEventTypeSystem_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out EventTypeSystem val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataEventTypeSystem_TypeID)
        throw new Exception("invalid userdata for TPSData.EventTypeSystem");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.EventTypeSystem");
      val = (EventTypeSystem) field;
    }
    else
      val = (EventTypeSystem) this.objectCasters.GetCaster(typeof (EventTypeSystem))(L, index, (object) null);
  }

  public void UpdateTPSDataEventTypeSystem(IntPtr L, int index, EventTypeSystem val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataEventTypeSystem_TypeID)
      throw new Exception("invalid userdata for TPSData.EventTypeSystem");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.EventTypeSystem ,value=" + val.ToString());
  }

  public void PushTPSDataEventStyle(IntPtr L, EventStyle val)
  {
    if (this.TPSDataEventStyle_TypeID == -1)
    {
      this.TPSDataEventStyle_TypeID = this.getTypeId(L, typeof (EventStyle), out bool _);
      if (this.TPSDataEventStyle_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (EventStyle));
        this.TPSDataEventStyle_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataEventStyle_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataEventStyle_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.EventStyle ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataEventStyle_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out EventStyle val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataEventStyle_TypeID)
        throw new Exception("invalid userdata for TPSData.EventStyle");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.EventStyle");
      val = (EventStyle) field;
    }
    else
      val = (EventStyle) this.objectCasters.GetCaster(typeof (EventStyle))(L, index, (object) null);
  }

  public void UpdateTPSDataEventStyle(IntPtr L, int index, EventStyle val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataEventStyle_TypeID)
      throw new Exception("invalid userdata for TPSData.EventStyle");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.EventStyle ,value=" + val.ToString());
  }

  public void PushTPSDataEventInfiniteTimeType(IntPtr L, EventInfiniteTimeType val)
  {
    if (this.TPSDataEventInfiniteTimeType_TypeID == -1)
    {
      this.TPSDataEventInfiniteTimeType_TypeID = this.getTypeId(L, typeof (EventInfiniteTimeType), out bool _);
      if (this.TPSDataEventInfiniteTimeType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (EventInfiniteTimeType));
        this.TPSDataEventInfiniteTimeType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataEventInfiniteTimeType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataEventInfiniteTimeType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.EventInfiniteTimeType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataEventInfiniteTimeType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out EventInfiniteTimeType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataEventInfiniteTimeType_TypeID)
        throw new Exception("invalid userdata for TPSData.EventInfiniteTimeType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.EventInfiniteTimeType");
      val = (EventInfiniteTimeType) field;
    }
    else
      val = (EventInfiniteTimeType) this.objectCasters.GetCaster(typeof (EventInfiniteTimeType))(L, index, (object) null);
  }

  public void UpdateTPSDataEventInfiniteTimeType(IntPtr L, int index, EventInfiniteTimeType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataEventInfiniteTimeType_TypeID)
      throw new Exception("invalid userdata for TPSData.EventInfiniteTimeType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.EventInfiniteTimeType ,value=" + val.ToString());
  }

  public void PushTPSDataAfkTowerType(IntPtr L, AfkTowerType val)
  {
    if (this.TPSDataAfkTowerType_TypeID == -1)
    {
      this.TPSDataAfkTowerType_TypeID = this.getTypeId(L, typeof (AfkTowerType), out bool _);
      if (this.TPSDataAfkTowerType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (AfkTowerType));
        this.TPSDataAfkTowerType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataAfkTowerType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataAfkTowerType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.AfkTowerType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataAfkTowerType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out AfkTowerType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataAfkTowerType_TypeID)
        throw new Exception("invalid userdata for TPSData.AfkTowerType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.AfkTowerType");
      val = (AfkTowerType) field;
    }
    else
      val = (AfkTowerType) this.objectCasters.GetCaster(typeof (AfkTowerType))(L, index, (object) null);
  }

  public void UpdateTPSDataAfkTowerType(IntPtr L, int index, AfkTowerType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataAfkTowerType_TypeID)
      throw new Exception("invalid userdata for TPSData.AfkTowerType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.AfkTowerType ,value=" + val.ToString());
  }

  public void PushTPSDataAfkTowerGroupType(IntPtr L, AfkTowerGroupType val)
  {
    if (this.TPSDataAfkTowerGroupType_TypeID == -1)
    {
      this.TPSDataAfkTowerGroupType_TypeID = this.getTypeId(L, typeof (AfkTowerGroupType), out bool _);
      if (this.TPSDataAfkTowerGroupType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (AfkTowerGroupType));
        this.TPSDataAfkTowerGroupType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataAfkTowerGroupType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataAfkTowerGroupType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.AfkTowerGroupType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataAfkTowerGroupType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out AfkTowerGroupType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataAfkTowerGroupType_TypeID)
        throw new Exception("invalid userdata for TPSData.AfkTowerGroupType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.AfkTowerGroupType");
      val = (AfkTowerGroupType) field;
    }
    else
      val = (AfkTowerGroupType) this.objectCasters.GetCaster(typeof (AfkTowerGroupType))(L, index, (object) null);
  }

  public void UpdateTPSDataAfkTowerGroupType(IntPtr L, int index, AfkTowerGroupType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataAfkTowerGroupType_TypeID)
      throw new Exception("invalid userdata for TPSData.AfkTowerGroupType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.AfkTowerGroupType ,value=" + val.ToString());
  }

  public void PushTPSDataTechTreeBuffType(IntPtr L, TechTreeBuffType val)
  {
    if (this.TPSDataTechTreeBuffType_TypeID == -1)
    {
      this.TPSDataTechTreeBuffType_TypeID = this.getTypeId(L, typeof (TechTreeBuffType), out bool _);
      if (this.TPSDataTechTreeBuffType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (TechTreeBuffType));
        this.TPSDataTechTreeBuffType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataTechTreeBuffType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataTechTreeBuffType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.TechTreeBuffType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataTechTreeBuffType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out TechTreeBuffType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataTechTreeBuffType_TypeID)
        throw new Exception("invalid userdata for TPSData.TechTreeBuffType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.TechTreeBuffType");
      val = (TechTreeBuffType) field;
    }
    else
      val = (TechTreeBuffType) this.objectCasters.GetCaster(typeof (TechTreeBuffType))(L, index, (object) null);
  }

  public void UpdateTPSDataTechTreeBuffType(IntPtr L, int index, TechTreeBuffType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataTechTreeBuffType_TypeID)
      throw new Exception("invalid userdata for TPSData.TechTreeBuffType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.TechTreeBuffType ,value=" + val.ToString());
  }

  public void PushTPSDataModType(IntPtr L, ModType val)
  {
    if (this.TPSDataModType_TypeID == -1)
    {
      this.TPSDataModType_TypeID = this.getTypeId(L, typeof (ModType), out bool _);
      if (this.TPSDataModType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ModType));
        this.TPSDataModType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataModType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataModType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ModType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataModType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ModType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataModType_TypeID)
        throw new Exception("invalid userdata for TPSData.ModType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ModType");
      val = (ModType) field;
    }
    else
      val = (ModType) this.objectCasters.GetCaster(typeof (ModType))(L, index, (object) null);
  }

  public void UpdateTPSDataModType(IntPtr L, int index, ModType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataModType_TypeID)
      throw new Exception("invalid userdata for TPSData.ModType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ModType ,value=" + val.ToString());
  }

  public void PushTPSDataModCategory(IntPtr L, ModCategory val)
  {
    if (this.TPSDataModCategory_TypeID == -1)
    {
      this.TPSDataModCategory_TypeID = this.getTypeId(L, typeof (ModCategory), out bool _);
      if (this.TPSDataModCategory_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ModCategory));
        this.TPSDataModCategory_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataModCategory_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataModCategory_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ModCategory ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataModCategory_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ModCategory val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataModCategory_TypeID)
        throw new Exception("invalid userdata for TPSData.ModCategory");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ModCategory");
      val = (ModCategory) field;
    }
    else
      val = (ModCategory) this.objectCasters.GetCaster(typeof (ModCategory))(L, index, (object) null);
  }

  public void UpdateTPSDataModCategory(IntPtr L, int index, ModCategory val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataModCategory_TypeID)
      throw new Exception("invalid userdata for TPSData.ModCategory");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ModCategory ,value=" + val.ToString());
  }

  public void PushTPSDataModSlotType(IntPtr L, ModSlotType val)
  {
    if (this.TPSDataModSlotType_TypeID == -1)
    {
      this.TPSDataModSlotType_TypeID = this.getTypeId(L, typeof (ModSlotType), out bool _);
      if (this.TPSDataModSlotType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ModSlotType));
        this.TPSDataModSlotType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataModSlotType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataModSlotType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ModSlotType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataModSlotType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ModSlotType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataModSlotType_TypeID)
        throw new Exception("invalid userdata for TPSData.ModSlotType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ModSlotType");
      val = (ModSlotType) field;
    }
    else
      val = (ModSlotType) this.objectCasters.GetCaster(typeof (ModSlotType))(L, index, (object) null);
  }

  public void UpdateTPSDataModSlotType(IntPtr L, int index, ModSlotType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataModSlotType_TypeID)
      throw new Exception("invalid userdata for TPSData.ModSlotType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ModSlotType ,value=" + val.ToString());
  }

  public void PushTPSDataBuffType(IntPtr L, BuffType val)
  {
    if (this.TPSDataBuffType_TypeID == -1)
    {
      this.TPSDataBuffType_TypeID = this.getTypeId(L, typeof (BuffType), out bool _);
      if (this.TPSDataBuffType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (BuffType));
        this.TPSDataBuffType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataBuffType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataBuffType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.BuffType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataBuffType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out BuffType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBuffType_TypeID)
        throw new Exception("invalid userdata for TPSData.BuffType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.BuffType");
      val = (BuffType) field;
    }
    else
      val = (BuffType) this.objectCasters.GetCaster(typeof (BuffType))(L, index, (object) null);
  }

  public void UpdateTPSDataBuffType(IntPtr L, int index, BuffType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBuffType_TypeID)
      throw new Exception("invalid userdata for TPSData.BuffType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.BuffType ,value=" + val.ToString());
  }

  public void PushTPSDataBuffCategory(IntPtr L, BuffCategory val)
  {
    if (this.TPSDataBuffCategory_TypeID == -1)
    {
      this.TPSDataBuffCategory_TypeID = this.getTypeId(L, typeof (BuffCategory), out bool _);
      if (this.TPSDataBuffCategory_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (BuffCategory));
        this.TPSDataBuffCategory_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataBuffCategory_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataBuffCategory_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.BuffCategory ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataBuffCategory_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out BuffCategory val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBuffCategory_TypeID)
        throw new Exception("invalid userdata for TPSData.BuffCategory");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.BuffCategory");
      val = (BuffCategory) field;
    }
    else
      val = (BuffCategory) this.objectCasters.GetCaster(typeof (BuffCategory))(L, index, (object) null);
  }

  public void UpdateTPSDataBuffCategory(IntPtr L, int index, BuffCategory val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBuffCategory_TypeID)
      throw new Exception("invalid userdata for TPSData.BuffCategory");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.BuffCategory ,value=" + val.ToString());
  }

  public void PushTPSDataStateType(IntPtr L, StateType val)
  {
    if (this.TPSDataStateType_TypeID == -1)
    {
      this.TPSDataStateType_TypeID = this.getTypeId(L, typeof (StateType), out bool _);
      if (this.TPSDataStateType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (StateType));
        this.TPSDataStateType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataStateType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataStateType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.StateType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataStateType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out StateType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataStateType_TypeID)
        throw new Exception("invalid userdata for TPSData.StateType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.StateType");
      val = (StateType) field;
    }
    else
      val = (StateType) this.objectCasters.GetCaster(typeof (StateType))(L, index, (object) null);
  }

  public void UpdateTPSDataStateType(IntPtr L, int index, StateType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataStateType_TypeID)
      throw new Exception("invalid userdata for TPSData.StateType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.StateType ,value=" + val.ToString());
  }

  public void PushTPSDataBuffFlag(IntPtr L, BuffFlag val)
  {
    if (this.TPSDataBuffFlag_TypeID == -1)
    {
      this.TPSDataBuffFlag_TypeID = this.getTypeId(L, typeof (BuffFlag), out bool _);
      if (this.TPSDataBuffFlag_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (BuffFlag));
        this.TPSDataBuffFlag_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataBuffFlag_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataBuffFlag_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.BuffFlag ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataBuffFlag_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out BuffFlag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBuffFlag_TypeID)
        throw new Exception("invalid userdata for TPSData.BuffFlag");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.BuffFlag");
      val = (BuffFlag) field;
    }
    else
      val = (BuffFlag) this.objectCasters.GetCaster(typeof (BuffFlag))(L, index, (object) null);
  }

  public void UpdateTPSDataBuffFlag(IntPtr L, int index, BuffFlag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBuffFlag_TypeID)
      throw new Exception("invalid userdata for TPSData.BuffFlag");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.BuffFlag ,value=" + val.ToString());
  }

  public void PushTPSDataBuffTag(IntPtr L, BuffTag val)
  {
    if (this.TPSDataBuffTag_TypeID == -1)
    {
      this.TPSDataBuffTag_TypeID = this.getTypeId(L, typeof (BuffTag), out bool _);
      if (this.TPSDataBuffTag_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (BuffTag));
        this.TPSDataBuffTag_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataBuffTag_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataBuffTag_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.BuffTag ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataBuffTag_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out BuffTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBuffTag_TypeID)
        throw new Exception("invalid userdata for TPSData.BuffTag");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.BuffTag");
      val = (BuffTag) field;
    }
    else
      val = (BuffTag) this.objectCasters.GetCaster(typeof (BuffTag))(L, index, (object) null);
  }

  public void UpdateTPSDataBuffTag(IntPtr L, int index, BuffTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBuffTag_TypeID)
      throw new Exception("invalid userdata for TPSData.BuffTag");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.BuffTag ,value=" + val.ToString());
  }

  public void PushTPSDataSkillAnimationType(IntPtr L, SkillAnimationType val)
  {
    if (this.TPSDataSkillAnimationType_TypeID == -1)
    {
      this.TPSDataSkillAnimationType_TypeID = this.getTypeId(L, typeof (SkillAnimationType), out bool _);
      if (this.TPSDataSkillAnimationType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (SkillAnimationType));
        this.TPSDataSkillAnimationType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataSkillAnimationType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataSkillAnimationType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.SkillAnimationType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataSkillAnimationType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out SkillAnimationType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSkillAnimationType_TypeID)
        throw new Exception("invalid userdata for TPSData.SkillAnimationType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.SkillAnimationType");
      val = (SkillAnimationType) field;
    }
    else
      val = (SkillAnimationType) this.objectCasters.GetCaster(typeof (SkillAnimationType))(L, index, (object) null);
  }

  public void UpdateTPSDataSkillAnimationType(IntPtr L, int index, SkillAnimationType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSkillAnimationType_TypeID)
      throw new Exception("invalid userdata for TPSData.SkillAnimationType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.SkillAnimationType ,value=" + val.ToString());
  }

  public void PushTPSDataMaterialType(IntPtr L, MaterialType val)
  {
    if (this.TPSDataMaterialType_TypeID == -1)
    {
      this.TPSDataMaterialType_TypeID = this.getTypeId(L, typeof (MaterialType), out bool _);
      if (this.TPSDataMaterialType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (MaterialType));
        this.TPSDataMaterialType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataMaterialType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataMaterialType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.MaterialType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataMaterialType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out MaterialType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataMaterialType_TypeID)
        throw new Exception("invalid userdata for TPSData.MaterialType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.MaterialType");
      val = (MaterialType) field;
    }
    else
      val = (MaterialType) this.objectCasters.GetCaster(typeof (MaterialType))(L, index, (object) null);
  }

  public void UpdateTPSDataMaterialType(IntPtr L, int index, MaterialType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataMaterialType_TypeID)
      throw new Exception("invalid userdata for TPSData.MaterialType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.MaterialType ,value=" + val.ToString());
  }

  public void PushTPSDataStoryContinue(IntPtr L, StoryContinue val)
  {
    if (this.TPSDataStoryContinue_TypeID == -1)
    {
      this.TPSDataStoryContinue_TypeID = this.getTypeId(L, typeof (StoryContinue), out bool _);
      if (this.TPSDataStoryContinue_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (StoryContinue));
        this.TPSDataStoryContinue_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataStoryContinue_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataStoryContinue_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.StoryContinue ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataStoryContinue_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out StoryContinue val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataStoryContinue_TypeID)
        throw new Exception("invalid userdata for TPSData.StoryContinue");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.StoryContinue");
      val = (StoryContinue) field;
    }
    else
      val = (StoryContinue) this.objectCasters.GetCaster(typeof (StoryContinue))(L, index, (object) null);
  }

  public void UpdateTPSDataStoryContinue(IntPtr L, int index, StoryContinue val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataStoryContinue_TypeID)
      throw new Exception("invalid userdata for TPSData.StoryContinue");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.StoryContinue ,value=" + val.ToString());
  }

  public void PushTPSDataLevelContinue(IntPtr L, LevelContinue val)
  {
    if (this.TPSDataLevelContinue_TypeID == -1)
    {
      this.TPSDataLevelContinue_TypeID = this.getTypeId(L, typeof (LevelContinue), out bool _);
      if (this.TPSDataLevelContinue_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (LevelContinue));
        this.TPSDataLevelContinue_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataLevelContinue_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataLevelContinue_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.LevelContinue ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataLevelContinue_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out LevelContinue val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataLevelContinue_TypeID)
        throw new Exception("invalid userdata for TPSData.LevelContinue");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.LevelContinue");
      val = (LevelContinue) field;
    }
    else
      val = (LevelContinue) this.objectCasters.GetCaster(typeof (LevelContinue))(L, index, (object) null);
  }

  public void UpdateTPSDataLevelContinue(IntPtr L, int index, LevelContinue val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataLevelContinue_TypeID)
      throw new Exception("invalid userdata for TPSData.LevelContinue");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.LevelContinue ,value=" + val.ToString());
  }

  public void PushTPSDataCollectionType(IntPtr L, CollectionType val)
  {
    if (this.TPSDataCollectionType_TypeID == -1)
    {
      this.TPSDataCollectionType_TypeID = this.getTypeId(L, typeof (CollectionType), out bool _);
      if (this.TPSDataCollectionType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (CollectionType));
        this.TPSDataCollectionType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataCollectionType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataCollectionType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.CollectionType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataCollectionType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out CollectionType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataCollectionType_TypeID)
        throw new Exception("invalid userdata for TPSData.CollectionType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.CollectionType");
      val = (CollectionType) field;
    }
    else
      val = (CollectionType) this.objectCasters.GetCaster(typeof (CollectionType))(L, index, (object) null);
  }

  public void UpdateTPSDataCollectionType(IntPtr L, int index, CollectionType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataCollectionType_TypeID)
      throw new Exception("invalid userdata for TPSData.CollectionType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.CollectionType ,value=" + val.ToString());
  }

  public void PushTPSDataEntryType(IntPtr L, EntryType val)
  {
    if (this.TPSDataEntryType_TypeID == -1)
    {
      this.TPSDataEntryType_TypeID = this.getTypeId(L, typeof (EntryType), out bool _);
      if (this.TPSDataEntryType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (EntryType));
        this.TPSDataEntryType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataEntryType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataEntryType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.EntryType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataEntryType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out EntryType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataEntryType_TypeID)
        throw new Exception("invalid userdata for TPSData.EntryType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.EntryType");
      val = (EntryType) field;
    }
    else
      val = (EntryType) this.objectCasters.GetCaster(typeof (EntryType))(L, index, (object) null);
  }

  public void UpdateTPSDataEntryType(IntPtr L, int index, EntryType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataEntryType_TypeID)
      throw new Exception("invalid userdata for TPSData.EntryType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.EntryType ,value=" + val.ToString());
  }

  public void PushTPSDataEntrySubType(IntPtr L, EntrySubType val)
  {
    if (this.TPSDataEntrySubType_TypeID == -1)
    {
      this.TPSDataEntrySubType_TypeID = this.getTypeId(L, typeof (EntrySubType), out bool _);
      if (this.TPSDataEntrySubType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (EntrySubType));
        this.TPSDataEntrySubType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataEntrySubType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataEntrySubType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.EntrySubType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataEntrySubType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out EntrySubType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataEntrySubType_TypeID)
        throw new Exception("invalid userdata for TPSData.EntrySubType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.EntrySubType");
      val = (EntrySubType) field;
    }
    else
      val = (EntrySubType) this.objectCasters.GetCaster(typeof (EntrySubType))(L, index, (object) null);
  }

  public void UpdateTPSDataEntrySubType(IntPtr L, int index, EntrySubType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataEntrySubType_TypeID)
      throw new Exception("invalid userdata for TPSData.EntrySubType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.EntrySubType ,value=" + val.ToString());
  }

  public void PushTPSDataAttributeType(IntPtr L, AttributeType val)
  {
    if (this.TPSDataAttributeType_TypeID == -1)
    {
      this.TPSDataAttributeType_TypeID = this.getTypeId(L, typeof (AttributeType), out bool _);
      if (this.TPSDataAttributeType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (AttributeType));
        this.TPSDataAttributeType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataAttributeType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataAttributeType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.AttributeType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataAttributeType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out AttributeType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataAttributeType_TypeID)
        throw new Exception("invalid userdata for TPSData.AttributeType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.AttributeType");
      val = (AttributeType) field;
    }
    else
      val = (AttributeType) this.objectCasters.GetCaster(typeof (AttributeType))(L, index, (object) null);
  }

  public void UpdateTPSDataAttributeType(IntPtr L, int index, AttributeType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataAttributeType_TypeID)
      throw new Exception("invalid userdata for TPSData.AttributeType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.AttributeType ,value=" + val.ToString());
  }

  public void PushTPSDataTimeCostEnergy(IntPtr L, TimeCostEnergy val)
  {
    if (this.TPSDataTimeCostEnergy_TypeID == -1)
    {
      this.TPSDataTimeCostEnergy_TypeID = this.getTypeId(L, typeof (TimeCostEnergy), out bool _);
      if (this.TPSDataTimeCostEnergy_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (TimeCostEnergy));
        this.TPSDataTimeCostEnergy_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataTimeCostEnergy_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataTimeCostEnergy_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.TimeCostEnergy ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataTimeCostEnergy_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out TimeCostEnergy val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataTimeCostEnergy_TypeID)
        throw new Exception("invalid userdata for TPSData.TimeCostEnergy");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.TimeCostEnergy");
      val = (TimeCostEnergy) field;
    }
    else
      val = (TimeCostEnergy) this.objectCasters.GetCaster(typeof (TimeCostEnergy))(L, index, (object) null);
  }

  public void UpdateTPSDataTimeCostEnergy(IntPtr L, int index, TimeCostEnergy val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataTimeCostEnergy_TypeID)
      throw new Exception("invalid userdata for TPSData.TimeCostEnergy");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.TimeCostEnergy ,value=" + val.ToString());
  }

  public void PushTPSDataTimeEnterCD(IntPtr L, TimeEnterCD val)
  {
    if (this.TPSDataTimeEnterCD_TypeID == -1)
    {
      this.TPSDataTimeEnterCD_TypeID = this.getTypeId(L, typeof (TimeEnterCD), out bool _);
      if (this.TPSDataTimeEnterCD_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (TimeEnterCD));
        this.TPSDataTimeEnterCD_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataTimeEnterCD_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataTimeEnterCD_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.TimeEnterCD ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataTimeEnterCD_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out TimeEnterCD val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataTimeEnterCD_TypeID)
        throw new Exception("invalid userdata for TPSData.TimeEnterCD");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.TimeEnterCD");
      val = (TimeEnterCD) field;
    }
    else
      val = (TimeEnterCD) this.objectCasters.GetCaster(typeof (TimeEnterCD))(L, index, (object) null);
  }

  public void UpdateTPSDataTimeEnterCD(IntPtr L, int index, TimeEnterCD val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataTimeEnterCD_TypeID)
      throw new Exception("invalid userdata for TPSData.TimeEnterCD");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.TimeEnterCD ,value=" + val.ToString());
  }

  public void PushTPSDataCheatAddExpType(IntPtr L, CheatAddExpType val)
  {
    if (this.TPSDataCheatAddExpType_TypeID == -1)
    {
      this.TPSDataCheatAddExpType_TypeID = this.getTypeId(L, typeof (CheatAddExpType), out bool _);
      if (this.TPSDataCheatAddExpType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (CheatAddExpType));
        this.TPSDataCheatAddExpType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataCheatAddExpType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataCheatAddExpType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.CheatAddExpType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataCheatAddExpType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out CheatAddExpType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataCheatAddExpType_TypeID)
        throw new Exception("invalid userdata for TPSData.CheatAddExpType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.CheatAddExpType");
      val = (CheatAddExpType) field;
    }
    else
      val = (CheatAddExpType) this.objectCasters.GetCaster(typeof (CheatAddExpType))(L, index, (object) null);
  }

  public void UpdateTPSDataCheatAddExpType(IntPtr L, int index, CheatAddExpType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataCheatAddExpType_TypeID)
      throw new Exception("invalid userdata for TPSData.CheatAddExpType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.CheatAddExpType ,value=" + val.ToString());
  }

  public void PushTPSDataPlayerAttributeType(IntPtr L, PlayerAttributeType val)
  {
    if (this.TPSDataPlayerAttributeType_TypeID == -1)
    {
      this.TPSDataPlayerAttributeType_TypeID = this.getTypeId(L, typeof (PlayerAttributeType), out bool _);
      if (this.TPSDataPlayerAttributeType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (PlayerAttributeType));
        this.TPSDataPlayerAttributeType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataPlayerAttributeType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataPlayerAttributeType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.PlayerAttributeType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataPlayerAttributeType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out PlayerAttributeType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataPlayerAttributeType_TypeID)
        throw new Exception("invalid userdata for TPSData.PlayerAttributeType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.PlayerAttributeType");
      val = (PlayerAttributeType) field;
    }
    else
      val = (PlayerAttributeType) this.objectCasters.GetCaster(typeof (PlayerAttributeType))(L, index, (object) null);
  }

  public void UpdateTPSDataPlayerAttributeType(IntPtr L, int index, PlayerAttributeType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataPlayerAttributeType_TypeID)
      throw new Exception("invalid userdata for TPSData.PlayerAttributeType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.PlayerAttributeType ,value=" + val.ToString());
  }

  public void PushTPSDataCardgroup(IntPtr L, Cardgroup val)
  {
    if (this.TPSDataCardgroup_TypeID == -1)
    {
      this.TPSDataCardgroup_TypeID = this.getTypeId(L, typeof (Cardgroup), out bool _);
      if (this.TPSDataCardgroup_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (Cardgroup));
        this.TPSDataCardgroup_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataCardgroup_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataCardgroup_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.Cardgroup ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataCardgroup_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out Cardgroup val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataCardgroup_TypeID)
        throw new Exception("invalid userdata for TPSData.Cardgroup");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.Cardgroup");
      val = (Cardgroup) field;
    }
    else
      val = (Cardgroup) this.objectCasters.GetCaster(typeof (Cardgroup))(L, index, (object) null);
  }

  public void UpdateTPSDataCardgroup(IntPtr L, int index, Cardgroup val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataCardgroup_TypeID)
      throw new Exception("invalid userdata for TPSData.Cardgroup");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.Cardgroup ,value=" + val.ToString());
  }

  public void PushTPSDataAchievementType(IntPtr L, AchievementType val)
  {
    if (this.TPSDataAchievementType_TypeID == -1)
    {
      this.TPSDataAchievementType_TypeID = this.getTypeId(L, typeof (AchievementType), out bool _);
      if (this.TPSDataAchievementType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (AchievementType));
        this.TPSDataAchievementType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataAchievementType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataAchievementType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.AchievementType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataAchievementType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out AchievementType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataAchievementType_TypeID)
        throw new Exception("invalid userdata for TPSData.AchievementType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.AchievementType");
      val = (AchievementType) field;
    }
    else
      val = (AchievementType) this.objectCasters.GetCaster(typeof (AchievementType))(L, index, (object) null);
  }

  public void UpdateTPSDataAchievementType(IntPtr L, int index, AchievementType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataAchievementType_TypeID)
      throw new Exception("invalid userdata for TPSData.AchievementType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.AchievementType ,value=" + val.ToString());
  }

  public void PushTPSDataQuestType(IntPtr L, TPSData.QuestType val)
  {
    if (this.TPSDataQuestType_TypeID == -1)
    {
      this.TPSDataQuestType_TypeID = this.getTypeId(L, typeof (TPSData.QuestType), out bool _);
      if (this.TPSDataQuestType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (TPSData.QuestType));
        this.TPSDataQuestType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataQuestType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataQuestType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.QuestType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataQuestType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out TPSData.QuestType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataQuestType_TypeID)
        throw new Exception("invalid userdata for TPSData.QuestType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.QuestType");
      val = (TPSData.QuestType) field;
    }
    else
      val = (TPSData.QuestType) this.objectCasters.GetCaster(typeof (TPSData.QuestType))(L, index, (object) null);
  }

  public void UpdateTPSDataQuestType(IntPtr L, int index, TPSData.QuestType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataQuestType_TypeID)
      throw new Exception("invalid userdata for TPSData.QuestType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.QuestType ,value=" + val.ToString());
  }

  public void PushTPSDataQuestCategory(IntPtr L, QuestCategory val)
  {
    if (this.TPSDataQuestCategory_TypeID == -1)
    {
      this.TPSDataQuestCategory_TypeID = this.getTypeId(L, typeof (QuestCategory), out bool _);
      if (this.TPSDataQuestCategory_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (QuestCategory));
        this.TPSDataQuestCategory_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataQuestCategory_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataQuestCategory_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.QuestCategory ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataQuestCategory_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out QuestCategory val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataQuestCategory_TypeID)
        throw new Exception("invalid userdata for TPSData.QuestCategory");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.QuestCategory");
      val = (QuestCategory) field;
    }
    else
      val = (QuestCategory) this.objectCasters.GetCaster(typeof (QuestCategory))(L, index, (object) null);
  }

  public void UpdateTPSDataQuestCategory(IntPtr L, int index, QuestCategory val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataQuestCategory_TypeID)
      throw new Exception("invalid userdata for TPSData.QuestCategory");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.QuestCategory ,value=" + val.ToString());
  }

  public void PushTPSDataConditionTag(IntPtr L, ConditionTag val)
  {
    if (this.TPSDataConditionTag_TypeID == -1)
    {
      this.TPSDataConditionTag_TypeID = this.getTypeId(L, typeof (ConditionTag), out bool _);
      if (this.TPSDataConditionTag_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ConditionTag));
        this.TPSDataConditionTag_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataConditionTag_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataConditionTag_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ConditionTag ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataConditionTag_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ConditionTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataConditionTag_TypeID)
        throw new Exception("invalid userdata for TPSData.ConditionTag");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ConditionTag");
      val = (ConditionTag) field;
    }
    else
      val = (ConditionTag) this.objectCasters.GetCaster(typeof (ConditionTag))(L, index, (object) null);
  }

  public void UpdateTPSDataConditionTag(IntPtr L, int index, ConditionTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataConditionTag_TypeID)
      throw new Exception("invalid userdata for TPSData.ConditionTag");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ConditionTag ,value=" + val.ToString());
  }

  public void PushTPSDataDungeonType(IntPtr L, DungeonType val)
  {
    if (this.TPSDataDungeonType_TypeID == -1)
    {
      this.TPSDataDungeonType_TypeID = this.getTypeId(L, typeof (DungeonType), out bool _);
      if (this.TPSDataDungeonType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (DungeonType));
        this.TPSDataDungeonType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataDungeonType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataDungeonType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.DungeonType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataDungeonType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out DungeonType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDungeonType_TypeID)
        throw new Exception("invalid userdata for TPSData.DungeonType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.DungeonType");
      val = (DungeonType) field;
    }
    else
      val = (DungeonType) this.objectCasters.GetCaster(typeof (DungeonType))(L, index, (object) null);
  }

  public void UpdateTPSDataDungeonType(IntPtr L, int index, DungeonType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDungeonType_TypeID)
      throw new Exception("invalid userdata for TPSData.DungeonType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.DungeonType ,value=" + val.ToString());
  }

  public void PushTPSDataDungeonStyle(IntPtr L, DungeonStyle val)
  {
    if (this.TPSDataDungeonStyle_TypeID == -1)
    {
      this.TPSDataDungeonStyle_TypeID = this.getTypeId(L, typeof (DungeonStyle), out bool _);
      if (this.TPSDataDungeonStyle_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (DungeonStyle));
        this.TPSDataDungeonStyle_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataDungeonStyle_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataDungeonStyle_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.DungeonStyle ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataDungeonStyle_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out DungeonStyle val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDungeonStyle_TypeID)
        throw new Exception("invalid userdata for TPSData.DungeonStyle");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.DungeonStyle");
      val = (DungeonStyle) field;
    }
    else
      val = (DungeonStyle) this.objectCasters.GetCaster(typeof (DungeonStyle))(L, index, (object) null);
  }

  public void UpdateTPSDataDungeonStyle(IntPtr L, int index, DungeonStyle val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDungeonStyle_TypeID)
      throw new Exception("invalid userdata for TPSData.DungeonStyle");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.DungeonStyle ,value=" + val.ToString());
  }

  public void PushTPSDataBrandType(IntPtr L, BrandType val)
  {
    if (this.TPSDataBrandType_TypeID == -1)
    {
      this.TPSDataBrandType_TypeID = this.getTypeId(L, typeof (BrandType), out bool _);
      if (this.TPSDataBrandType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (BrandType));
        this.TPSDataBrandType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataBrandType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataBrandType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.BrandType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataBrandType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out BrandType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBrandType_TypeID)
        throw new Exception("invalid userdata for TPSData.BrandType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.BrandType");
      val = (BrandType) field;
    }
    else
      val = (BrandType) this.objectCasters.GetCaster(typeof (BrandType))(L, index, (object) null);
  }

  public void UpdateTPSDataBrandType(IntPtr L, int index, BrandType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBrandType_TypeID)
      throw new Exception("invalid userdata for TPSData.BrandType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.BrandType ,value=" + val.ToString());
  }

  public void PushTPSDataActionTag(IntPtr L, ActionTag val)
  {
    if (this.TPSDataActionTag_TypeID == -1)
    {
      this.TPSDataActionTag_TypeID = this.getTypeId(L, typeof (ActionTag), out bool _);
      if (this.TPSDataActionTag_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ActionTag));
        this.TPSDataActionTag_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataActionTag_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataActionTag_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ActionTag ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataActionTag_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ActionTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataActionTag_TypeID)
        throw new Exception("invalid userdata for TPSData.ActionTag");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ActionTag");
      val = (ActionTag) field;
    }
    else
      val = (ActionTag) this.objectCasters.GetCaster(typeof (ActionTag))(L, index, (object) null);
  }

  public void UpdateTPSDataActionTag(IntPtr L, int index, ActionTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataActionTag_TypeID)
      throw new Exception("invalid userdata for TPSData.ActionTag");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ActionTag ,value=" + val.ToString());
  }

  public void PushTPSDataMonitorName(IntPtr L, MonitorName val)
  {
    if (this.TPSDataMonitorName_TypeID == -1)
    {
      this.TPSDataMonitorName_TypeID = this.getTypeId(L, typeof (MonitorName), out bool _);
      if (this.TPSDataMonitorName_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (MonitorName));
        this.TPSDataMonitorName_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataMonitorName_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataMonitorName_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.MonitorName ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataMonitorName_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out MonitorName val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataMonitorName_TypeID)
        throw new Exception("invalid userdata for TPSData.MonitorName");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.MonitorName");
      val = (MonitorName) field;
    }
    else
      val = (MonitorName) this.objectCasters.GetCaster(typeof (MonitorName))(L, index, (object) null);
  }

  public void UpdateTPSDataMonitorName(IntPtr L, int index, MonitorName val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataMonitorName_TypeID)
      throw new Exception("invalid userdata for TPSData.MonitorName");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.MonitorName ,value=" + val.ToString());
  }

  public void PushTPSDataAchieveCategory(IntPtr L, AchieveCategory val)
  {
    if (this.TPSDataAchieveCategory_TypeID == -1)
    {
      this.TPSDataAchieveCategory_TypeID = this.getTypeId(L, typeof (AchieveCategory), out bool _);
      if (this.TPSDataAchieveCategory_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (AchieveCategory));
        this.TPSDataAchieveCategory_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataAchieveCategory_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataAchieveCategory_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.AchieveCategory ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataAchieveCategory_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out AchieveCategory val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataAchieveCategory_TypeID)
        throw new Exception("invalid userdata for TPSData.AchieveCategory");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.AchieveCategory");
      val = (AchieveCategory) field;
    }
    else
      val = (AchieveCategory) this.objectCasters.GetCaster(typeof (AchieveCategory))(L, index, (object) null);
  }

  public void UpdateTPSDataAchieveCategory(IntPtr L, int index, AchieveCategory val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataAchieveCategory_TypeID)
      throw new Exception("invalid userdata for TPSData.AchieveCategory");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.AchieveCategory ,value=" + val.ToString());
  }

  public void PushTPSDataStatsCategory(IntPtr L, StatsCategory val)
  {
    if (this.TPSDataStatsCategory_TypeID == -1)
    {
      this.TPSDataStatsCategory_TypeID = this.getTypeId(L, typeof (StatsCategory), out bool _);
      if (this.TPSDataStatsCategory_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (StatsCategory));
        this.TPSDataStatsCategory_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataStatsCategory_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataStatsCategory_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.StatsCategory ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataStatsCategory_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out StatsCategory val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataStatsCategory_TypeID)
        throw new Exception("invalid userdata for TPSData.StatsCategory");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.StatsCategory");
      val = (StatsCategory) field;
    }
    else
      val = (StatsCategory) this.objectCasters.GetCaster(typeof (StatsCategory))(L, index, (object) null);
  }

  public void UpdateTPSDataStatsCategory(IntPtr L, int index, StatsCategory val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataStatsCategory_TypeID)
      throw new Exception("invalid userdata for TPSData.StatsCategory");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.StatsCategory ,value=" + val.ToString());
  }

  public void PushTPSDataShadowEffect(IntPtr L, ShadowEffect val)
  {
    if (this.TPSDataShadowEffect_TypeID == -1)
    {
      this.TPSDataShadowEffect_TypeID = this.getTypeId(L, typeof (ShadowEffect), out bool _);
      if (this.TPSDataShadowEffect_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ShadowEffect));
        this.TPSDataShadowEffect_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataShadowEffect_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataShadowEffect_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ShadowEffect ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataShadowEffect_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ShadowEffect val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataShadowEffect_TypeID)
        throw new Exception("invalid userdata for TPSData.ShadowEffect");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ShadowEffect");
      val = (ShadowEffect) field;
    }
    else
      val = (ShadowEffect) this.objectCasters.GetCaster(typeof (ShadowEffect))(L, index, (object) null);
  }

  public void UpdateTPSDataShadowEffect(IntPtr L, int index, ShadowEffect val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataShadowEffect_TypeID)
      throw new Exception("invalid userdata for TPSData.ShadowEffect");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ShadowEffect ,value=" + val.ToString());
  }

  public void PushTPSDataTutorialCondition(IntPtr L, TutorialCondition val)
  {
    if (this.TPSDataTutorialCondition_TypeID == -1)
    {
      this.TPSDataTutorialCondition_TypeID = this.getTypeId(L, typeof (TutorialCondition), out bool _);
      if (this.TPSDataTutorialCondition_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (TutorialCondition));
        this.TPSDataTutorialCondition_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataTutorialCondition_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataTutorialCondition_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.TutorialCondition ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataTutorialCondition_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out TutorialCondition val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataTutorialCondition_TypeID)
        throw new Exception("invalid userdata for TPSData.TutorialCondition");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.TutorialCondition");
      val = (TutorialCondition) field;
    }
    else
      val = (TutorialCondition) this.objectCasters.GetCaster(typeof (TutorialCondition))(L, index, (object) null);
  }

  public void UpdateTPSDataTutorialCondition(IntPtr L, int index, TutorialCondition val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataTutorialCondition_TypeID)
      throw new Exception("invalid userdata for TPSData.TutorialCondition");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.TutorialCondition ,value=" + val.ToString());
  }

  public void PushTPSDataRandomType(IntPtr L, RandomType val)
  {
    if (this.TPSDataRandomType_TypeID == -1)
    {
      this.TPSDataRandomType_TypeID = this.getTypeId(L, typeof (RandomType), out bool _);
      if (this.TPSDataRandomType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (RandomType));
        this.TPSDataRandomType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataRandomType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataRandomType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.RandomType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataRandomType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out RandomType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRandomType_TypeID)
        throw new Exception("invalid userdata for TPSData.RandomType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.RandomType");
      val = (RandomType) field;
    }
    else
      val = (RandomType) this.objectCasters.GetCaster(typeof (RandomType))(L, index, (object) null);
  }

  public void UpdateTPSDataRandomType(IntPtr L, int index, RandomType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRandomType_TypeID)
      throw new Exception("invalid userdata for TPSData.RandomType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.RandomType ,value=" + val.ToString());
  }

  public void PushTPSDataSizeType(IntPtr L, SizeType val)
  {
    if (this.TPSDataSizeType_TypeID == -1)
    {
      this.TPSDataSizeType_TypeID = this.getTypeId(L, typeof (SizeType), out bool _);
      if (this.TPSDataSizeType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (SizeType));
        this.TPSDataSizeType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataSizeType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataSizeType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.SizeType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataSizeType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out SizeType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSizeType_TypeID)
        throw new Exception("invalid userdata for TPSData.SizeType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.SizeType");
      val = (SizeType) field;
    }
    else
      val = (SizeType) this.objectCasters.GetCaster(typeof (SizeType))(L, index, (object) null);
  }

  public void UpdateTPSDataSizeType(IntPtr L, int index, SizeType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSizeType_TypeID)
      throw new Exception("invalid userdata for TPSData.SizeType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.SizeType ,value=" + val.ToString());
  }

  public void PushTPSDataRaceType(IntPtr L, RaceType val)
  {
    if (this.TPSDataRaceType_TypeID == -1)
    {
      this.TPSDataRaceType_TypeID = this.getTypeId(L, typeof (RaceType), out bool _);
      if (this.TPSDataRaceType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (RaceType));
        this.TPSDataRaceType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataRaceType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataRaceType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.RaceType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataRaceType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out RaceType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRaceType_TypeID)
        throw new Exception("invalid userdata for TPSData.RaceType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.RaceType");
      val = (RaceType) field;
    }
    else
      val = (RaceType) this.objectCasters.GetCaster(typeof (RaceType))(L, index, (object) null);
  }

  public void UpdateTPSDataRaceType(IntPtr L, int index, RaceType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRaceType_TypeID)
      throw new Exception("invalid userdata for TPSData.RaceType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.RaceType ,value=" + val.ToString());
  }

  public void PushTPSDataElementFlag(IntPtr L, ElementFlag val)
  {
    if (this.TPSDataElementFlag_TypeID == -1)
    {
      this.TPSDataElementFlag_TypeID = this.getTypeId(L, typeof (ElementFlag), out bool _);
      if (this.TPSDataElementFlag_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ElementFlag));
        this.TPSDataElementFlag_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataElementFlag_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataElementFlag_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ElementFlag ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataElementFlag_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ElementFlag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataElementFlag_TypeID)
        throw new Exception("invalid userdata for TPSData.ElementFlag");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ElementFlag");
      val = (ElementFlag) field;
    }
    else
      val = (ElementFlag) this.objectCasters.GetCaster(typeof (ElementFlag))(L, index, (object) null);
  }

  public void UpdateTPSDataElementFlag(IntPtr L, int index, ElementFlag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataElementFlag_TypeID)
      throw new Exception("invalid userdata for TPSData.ElementFlag");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ElementFlag ,value=" + val.ToString());
  }

  public void PushTPSDataElementType(IntPtr L, ElementType val)
  {
    if (this.TPSDataElementType_TypeID == -1)
    {
      this.TPSDataElementType_TypeID = this.getTypeId(L, typeof (ElementType), out bool _);
      if (this.TPSDataElementType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ElementType));
        this.TPSDataElementType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataElementType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataElementType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ElementType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataElementType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ElementType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataElementType_TypeID)
        throw new Exception("invalid userdata for TPSData.ElementType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ElementType");
      val = (ElementType) field;
    }
    else
      val = (ElementType) this.objectCasters.GetCaster(typeof (ElementType))(L, index, (object) null);
  }

  public void UpdateTPSDataElementType(IntPtr L, int index, ElementType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataElementType_TypeID)
      throw new Exception("invalid userdata for TPSData.ElementType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ElementType ,value=" + val.ToString());
  }

  public void PushTPSDataDmgTag(IntPtr L, DmgTag val)
  {
    if (this.TPSDataDmgTag_TypeID == -1)
    {
      this.TPSDataDmgTag_TypeID = this.getTypeId(L, typeof (DmgTag), out bool _);
      if (this.TPSDataDmgTag_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (DmgTag));
        this.TPSDataDmgTag_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataDmgTag_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataDmgTag_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.DmgTag ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataDmgTag_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out DmgTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDmgTag_TypeID)
        throw new Exception("invalid userdata for TPSData.DmgTag");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.DmgTag");
      val = (DmgTag) field;
    }
    else
      val = (DmgTag) this.objectCasters.GetCaster(typeof (DmgTag))(L, index, (object) null);
  }

  public void UpdateTPSDataDmgTag(IntPtr L, int index, DmgTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDmgTag_TypeID)
      throw new Exception("invalid userdata for TPSData.DmgTag");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.DmgTag ,value=" + val.ToString());
  }

  public void PushTPSDataCharLvType(IntPtr L, CharLvType val)
  {
    if (this.TPSDataCharLvType_TypeID == -1)
    {
      this.TPSDataCharLvType_TypeID = this.getTypeId(L, typeof (CharLvType), out bool _);
      if (this.TPSDataCharLvType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (CharLvType));
        this.TPSDataCharLvType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataCharLvType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataCharLvType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.CharLvType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataCharLvType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out CharLvType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataCharLvType_TypeID)
        throw new Exception("invalid userdata for TPSData.CharLvType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.CharLvType");
      val = (CharLvType) field;
    }
    else
      val = (CharLvType) this.objectCasters.GetCaster(typeof (CharLvType))(L, index, (object) null);
  }

  public void UpdateTPSDataCharLvType(IntPtr L, int index, CharLvType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataCharLvType_TypeID)
      throw new Exception("invalid userdata for TPSData.CharLvType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.CharLvType ,value=" + val.ToString());
  }

  public void PushTPSDataPoolType(IntPtr L, PoolType val)
  {
    if (this.TPSDataPoolType_TypeID == -1)
    {
      this.TPSDataPoolType_TypeID = this.getTypeId(L, typeof (PoolType), out bool _);
      if (this.TPSDataPoolType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (PoolType));
        this.TPSDataPoolType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataPoolType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataPoolType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.PoolType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataPoolType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out PoolType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataPoolType_TypeID)
        throw new Exception("invalid userdata for TPSData.PoolType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.PoolType");
      val = (PoolType) field;
    }
    else
      val = (PoolType) this.objectCasters.GetCaster(typeof (PoolType))(L, index, (object) null);
  }

  public void UpdateTPSDataPoolType(IntPtr L, int index, PoolType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataPoolType_TypeID)
      throw new Exception("invalid userdata for TPSData.PoolType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.PoolType ,value=" + val.ToString());
  }

  public void PushTPSDataPoolRule(IntPtr L, PoolRule val)
  {
    if (this.TPSDataPoolRule_TypeID == -1)
    {
      this.TPSDataPoolRule_TypeID = this.getTypeId(L, typeof (PoolRule), out bool _);
      if (this.TPSDataPoolRule_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (PoolRule));
        this.TPSDataPoolRule_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataPoolRule_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataPoolRule_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.PoolRule ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataPoolRule_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out PoolRule val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataPoolRule_TypeID)
        throw new Exception("invalid userdata for TPSData.PoolRule");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.PoolRule");
      val = (PoolRule) field;
    }
    else
      val = (PoolRule) this.objectCasters.GetCaster(typeof (PoolRule))(L, index, (object) null);
  }

  public void UpdateTPSDataPoolRule(IntPtr L, int index, PoolRule val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataPoolRule_TypeID)
      throw new Exception("invalid userdata for TPSData.PoolRule");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.PoolRule ,value=" + val.ToString());
  }

  public void PushTPSDataItemCategory(IntPtr L, ItemCategory val)
  {
    if (this.TPSDataItemCategory_TypeID == -1)
    {
      this.TPSDataItemCategory_TypeID = this.getTypeId(L, typeof (ItemCategory), out bool _);
      if (this.TPSDataItemCategory_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ItemCategory));
        this.TPSDataItemCategory_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataItemCategory_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataItemCategory_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ItemCategory ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataItemCategory_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ItemCategory val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataItemCategory_TypeID)
        throw new Exception("invalid userdata for TPSData.ItemCategory");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ItemCategory");
      val = (ItemCategory) field;
    }
    else
      val = (ItemCategory) this.objectCasters.GetCaster(typeof (ItemCategory))(L, index, (object) null);
  }

  public void UpdateTPSDataItemCategory(IntPtr L, int index, ItemCategory val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataItemCategory_TypeID)
      throw new Exception("invalid userdata for TPSData.ItemCategory");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ItemCategory ,value=" + val.ToString());
  }

  public void PushTPSDataChestFilter(IntPtr L, ChestFilter val)
  {
    if (this.TPSDataChestFilter_TypeID == -1)
    {
      this.TPSDataChestFilter_TypeID = this.getTypeId(L, typeof (ChestFilter), out bool _);
      if (this.TPSDataChestFilter_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ChestFilter));
        this.TPSDataChestFilter_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataChestFilter_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataChestFilter_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ChestFilter ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataChestFilter_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ChestFilter val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataChestFilter_TypeID)
        throw new Exception("invalid userdata for TPSData.ChestFilter");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ChestFilter");
      val = (ChestFilter) field;
    }
    else
      val = (ChestFilter) this.objectCasters.GetCaster(typeof (ChestFilter))(L, index, (object) null);
  }

  public void UpdateTPSDataChestFilter(IntPtr L, int index, ChestFilter val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataChestFilter_TypeID)
      throw new Exception("invalid userdata for TPSData.ChestFilter");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ChestFilter ,value=" + val.ToString());
  }

  public void PushTPSDataBoostSystem(IntPtr L, BoostSystem val)
  {
    if (this.TPSDataBoostSystem_TypeID == -1)
    {
      this.TPSDataBoostSystem_TypeID = this.getTypeId(L, typeof (BoostSystem), out bool _);
      if (this.TPSDataBoostSystem_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (BoostSystem));
        this.TPSDataBoostSystem_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataBoostSystem_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataBoostSystem_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.BoostSystem ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataBoostSystem_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out BoostSystem val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBoostSystem_TypeID)
        throw new Exception("invalid userdata for TPSData.BoostSystem");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.BoostSystem");
      val = (BoostSystem) field;
    }
    else
      val = (BoostSystem) this.objectCasters.GetCaster(typeof (BoostSystem))(L, index, (object) null);
  }

  public void UpdateTPSDataBoostSystem(IntPtr L, int index, BoostSystem val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBoostSystem_TypeID)
      throw new Exception("invalid userdata for TPSData.BoostSystem");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.BoostSystem ,value=" + val.ToString());
  }

  public void PushTPSDataResourceClass(IntPtr L, ResourceClass val)
  {
    if (this.TPSDataResourceClass_TypeID == -1)
    {
      this.TPSDataResourceClass_TypeID = this.getTypeId(L, typeof (ResourceClass), out bool _);
      if (this.TPSDataResourceClass_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ResourceClass));
        this.TPSDataResourceClass_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataResourceClass_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataResourceClass_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ResourceClass ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataResourceClass_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ResourceClass val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataResourceClass_TypeID)
        throw new Exception("invalid userdata for TPSData.ResourceClass");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ResourceClass");
      val = (ResourceClass) field;
    }
    else
      val = (ResourceClass) this.objectCasters.GetCaster(typeof (ResourceClass))(L, index, (object) null);
  }

  public void UpdateTPSDataResourceClass(IntPtr L, int index, ResourceClass val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataResourceClass_TypeID)
      throw new Exception("invalid userdata for TPSData.ResourceClass");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ResourceClass ,value=" + val.ToString());
  }

  public void PushTPSDataCampType(IntPtr L, CampType val)
  {
    if (this.TPSDataCampType_TypeID == -1)
    {
      this.TPSDataCampType_TypeID = this.getTypeId(L, typeof (CampType), out bool _);
      if (this.TPSDataCampType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (CampType));
        this.TPSDataCampType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataCampType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataCampType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.CampType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataCampType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out CampType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataCampType_TypeID)
        throw new Exception("invalid userdata for TPSData.CampType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.CampType");
      val = (CampType) field;
    }
    else
      val = (CampType) this.objectCasters.GetCaster(typeof (CampType))(L, index, (object) null);
  }

  public void UpdateTPSDataCampType(IntPtr L, int index, CampType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataCampType_TypeID)
      throw new Exception("invalid userdata for TPSData.CampType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.CampType ,value=" + val.ToString());
  }

  public void PushTPSDataItemType(IntPtr L, ItemType val)
  {
    if (this.TPSDataItemType_TypeID == -1)
    {
      this.TPSDataItemType_TypeID = this.getTypeId(L, typeof (ItemType), out bool _);
      if (this.TPSDataItemType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ItemType));
        this.TPSDataItemType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataItemType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataItemType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ItemType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataItemType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ItemType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataItemType_TypeID)
        throw new Exception("invalid userdata for TPSData.ItemType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ItemType");
      val = (ItemType) field;
    }
    else
      val = (ItemType) this.objectCasters.GetCaster(typeof (ItemType))(L, index, (object) null);
  }

  public void UpdateTPSDataItemType(IntPtr L, int index, ItemType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataItemType_TypeID)
      throw new Exception("invalid userdata for TPSData.ItemType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ItemType ,value=" + val.ToString());
  }

  public void PushTPSDataWildOfferCategory(IntPtr L, WildOfferCategory val)
  {
    if (this.TPSDataWildOfferCategory_TypeID == -1)
    {
      this.TPSDataWildOfferCategory_TypeID = this.getTypeId(L, typeof (WildOfferCategory), out bool _);
      if (this.TPSDataWildOfferCategory_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (WildOfferCategory));
        this.TPSDataWildOfferCategory_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataWildOfferCategory_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataWildOfferCategory_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.WildOfferCategory ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataWildOfferCategory_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out WildOfferCategory val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataWildOfferCategory_TypeID)
        throw new Exception("invalid userdata for TPSData.WildOfferCategory");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.WildOfferCategory");
      val = (WildOfferCategory) field;
    }
    else
      val = (WildOfferCategory) this.objectCasters.GetCaster(typeof (WildOfferCategory))(L, index, (object) null);
  }

  public void UpdateTPSDataWildOfferCategory(IntPtr L, int index, WildOfferCategory val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataWildOfferCategory_TypeID)
      throw new Exception("invalid userdata for TPSData.WildOfferCategory");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.WildOfferCategory ,value=" + val.ToString());
  }

  public void PushTPSDataWildOfferFilterAction(IntPtr L, WildOfferFilterAction val)
  {
    if (this.TPSDataWildOfferFilterAction_TypeID == -1)
    {
      this.TPSDataWildOfferFilterAction_TypeID = this.getTypeId(L, typeof (WildOfferFilterAction), out bool _);
      if (this.TPSDataWildOfferFilterAction_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (WildOfferFilterAction));
        this.TPSDataWildOfferFilterAction_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataWildOfferFilterAction_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataWildOfferFilterAction_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.WildOfferFilterAction ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataWildOfferFilterAction_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out WildOfferFilterAction val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataWildOfferFilterAction_TypeID)
        throw new Exception("invalid userdata for TPSData.WildOfferFilterAction");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.WildOfferFilterAction");
      val = (WildOfferFilterAction) field;
    }
    else
      val = (WildOfferFilterAction) this.objectCasters.GetCaster(typeof (WildOfferFilterAction))(L, index, (object) null);
  }

  public void UpdateTPSDataWildOfferFilterAction(IntPtr L, int index, WildOfferFilterAction val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataWildOfferFilterAction_TypeID)
      throw new Exception("invalid userdata for TPSData.WildOfferFilterAction");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.WildOfferFilterAction ,value=" + val.ToString());
  }

  public void PushTPSDataTipType(IntPtr L, TipType val)
  {
    if (this.TPSDataTipType_TypeID == -1)
    {
      this.TPSDataTipType_TypeID = this.getTypeId(L, typeof (TipType), out bool _);
      if (this.TPSDataTipType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (TipType));
        this.TPSDataTipType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataTipType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataTipType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.TipType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataTipType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out TipType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataTipType_TypeID)
        throw new Exception("invalid userdata for TPSData.TipType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.TipType");
      val = (TipType) field;
    }
    else
      val = (TipType) this.objectCasters.GetCaster(typeof (TipType))(L, index, (object) null);
  }

  public void UpdateTPSDataTipType(IntPtr L, int index, TipType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataTipType_TypeID)
      throw new Exception("invalid userdata for TPSData.TipType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.TipType ,value=" + val.ToString());
  }

  public void PushTPSDataScheduleType(IntPtr L, ScheduleType val)
  {
    if (this.TPSDataScheduleType_TypeID == -1)
    {
      this.TPSDataScheduleType_TypeID = this.getTypeId(L, typeof (ScheduleType), out bool _);
      if (this.TPSDataScheduleType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ScheduleType));
        this.TPSDataScheduleType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataScheduleType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataScheduleType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ScheduleType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataScheduleType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ScheduleType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataScheduleType_TypeID)
        throw new Exception("invalid userdata for TPSData.ScheduleType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ScheduleType");
      val = (ScheduleType) field;
    }
    else
      val = (ScheduleType) this.objectCasters.GetCaster(typeof (ScheduleType))(L, index, (object) null);
  }

  public void UpdateTPSDataScheduleType(IntPtr L, int index, ScheduleType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataScheduleType_TypeID)
      throw new Exception("invalid userdata for TPSData.ScheduleType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ScheduleType ,value=" + val.ToString());
  }

  public void PushTPSDataScheduleRunMode(IntPtr L, ScheduleRunMode val)
  {
    if (this.TPSDataScheduleRunMode_TypeID == -1)
    {
      this.TPSDataScheduleRunMode_TypeID = this.getTypeId(L, typeof (ScheduleRunMode), out bool _);
      if (this.TPSDataScheduleRunMode_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ScheduleRunMode));
        this.TPSDataScheduleRunMode_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataScheduleRunMode_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataScheduleRunMode_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ScheduleRunMode ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataScheduleRunMode_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ScheduleRunMode val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataScheduleRunMode_TypeID)
        throw new Exception("invalid userdata for TPSData.ScheduleRunMode");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ScheduleRunMode");
      val = (ScheduleRunMode) field;
    }
    else
      val = (ScheduleRunMode) this.objectCasters.GetCaster(typeof (ScheduleRunMode))(L, index, (object) null);
  }

  public void UpdateTPSDataScheduleRunMode(IntPtr L, int index, ScheduleRunMode val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataScheduleRunMode_TypeID)
      throw new Exception("invalid userdata for TPSData.ScheduleRunMode");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ScheduleRunMode ,value=" + val.ToString());
  }

  public void PushTPSDataReputationType(IntPtr L, ReputationType val)
  {
    if (this.TPSDataReputationType_TypeID == -1)
    {
      this.TPSDataReputationType_TypeID = this.getTypeId(L, typeof (ReputationType), out bool _);
      if (this.TPSDataReputationType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ReputationType));
        this.TPSDataReputationType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataReputationType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataReputationType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ReputationType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataReputationType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ReputationType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataReputationType_TypeID)
        throw new Exception("invalid userdata for TPSData.ReputationType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ReputationType");
      val = (ReputationType) field;
    }
    else
      val = (ReputationType) this.objectCasters.GetCaster(typeof (ReputationType))(L, index, (object) null);
  }

  public void UpdateTPSDataReputationType(IntPtr L, int index, ReputationType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataReputationType_TypeID)
      throw new Exception("invalid userdata for TPSData.ReputationType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ReputationType ,value=" + val.ToString());
  }

  public void PushTPSDataTimeType(IntPtr L, TimeType val)
  {
    if (this.TPSDataTimeType_TypeID == -1)
    {
      this.TPSDataTimeType_TypeID = this.getTypeId(L, typeof (TimeType), out bool _);
      if (this.TPSDataTimeType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (TimeType));
        this.TPSDataTimeType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataTimeType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataTimeType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.TimeType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataTimeType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out TimeType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataTimeType_TypeID)
        throw new Exception("invalid userdata for TPSData.TimeType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.TimeType");
      val = (TimeType) field;
    }
    else
      val = (TimeType) this.objectCasters.GetCaster(typeof (TimeType))(L, index, (object) null);
  }

  public void UpdateTPSDataTimeType(IntPtr L, int index, TimeType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataTimeType_TypeID)
      throw new Exception("invalid userdata for TPSData.TimeType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.TimeType ,value=" + val.ToString());
  }

  public void PushTPSDataReturnTimeType(IntPtr L, ReturnTimeType val)
  {
    if (this.TPSDataReturnTimeType_TypeID == -1)
    {
      this.TPSDataReturnTimeType_TypeID = this.getTypeId(L, typeof (ReturnTimeType), out bool _);
      if (this.TPSDataReturnTimeType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ReturnTimeType));
        this.TPSDataReturnTimeType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataReturnTimeType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataReturnTimeType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ReturnTimeType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataReturnTimeType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ReturnTimeType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataReturnTimeType_TypeID)
        throw new Exception("invalid userdata for TPSData.ReturnTimeType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ReturnTimeType");
      val = (ReturnTimeType) field;
    }
    else
      val = (ReturnTimeType) this.objectCasters.GetCaster(typeof (ReturnTimeType))(L, index, (object) null);
  }

  public void UpdateTPSDataReturnTimeType(IntPtr L, int index, ReturnTimeType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataReturnTimeType_TypeID)
      throw new Exception("invalid userdata for TPSData.ReturnTimeType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ReturnTimeType ,value=" + val.ToString());
  }

  public void PushTPSDataBuffValue(IntPtr L, BuffValue val)
  {
    if (this.TPSDataBuffValue_TypeID == -1)
    {
      this.TPSDataBuffValue_TypeID = this.getTypeId(L, typeof (BuffValue), out bool _);
      if (this.TPSDataBuffValue_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (BuffValue));
        this.TPSDataBuffValue_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataBuffValue_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataBuffValue_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.BuffValue ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataBuffValue_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out BuffValue val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBuffValue_TypeID)
        throw new Exception("invalid userdata for TPSData.BuffValue");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.BuffValue");
      val = (BuffValue) field;
    }
    else
      val = (BuffValue) this.objectCasters.GetCaster(typeof (BuffValue))(L, index, (object) null);
  }

  public void UpdateTPSDataBuffValue(IntPtr L, int index, BuffValue val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBuffValue_TypeID)
      throw new Exception("invalid userdata for TPSData.BuffValue");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.BuffValue ,value=" + val.ToString());
  }

  public void PushTPSDataStackMult(IntPtr L, StackMult val)
  {
    if (this.TPSDataStackMult_TypeID == -1)
    {
      this.TPSDataStackMult_TypeID = this.getTypeId(L, typeof (StackMult), out bool _);
      if (this.TPSDataStackMult_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (StackMult));
        this.TPSDataStackMult_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataStackMult_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataStackMult_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.StackMult ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataStackMult_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out StackMult val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataStackMult_TypeID)
        throw new Exception("invalid userdata for TPSData.StackMult");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.StackMult");
      val = (StackMult) field;
    }
    else
      val = (StackMult) this.objectCasters.GetCaster(typeof (StackMult))(L, index, (object) null);
  }

  public void UpdateTPSDataStackMult(IntPtr L, int index, StackMult val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataStackMult_TypeID)
      throw new Exception("invalid userdata for TPSData.StackMult");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.StackMult ,value=" + val.ToString());
  }

  public void PushTPSDataItemInteractive(IntPtr L, ItemInteractive val)
  {
    if (this.TPSDataItemInteractive_TypeID == -1)
    {
      this.TPSDataItemInteractive_TypeID = this.getTypeId(L, typeof (ItemInteractive), out bool _);
      if (this.TPSDataItemInteractive_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ItemInteractive));
        this.TPSDataItemInteractive_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataItemInteractive_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataItemInteractive_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ItemInteractive ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataItemInteractive_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ItemInteractive val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataItemInteractive_TypeID)
        throw new Exception("invalid userdata for TPSData.ItemInteractive");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ItemInteractive");
      val = (ItemInteractive) field;
    }
    else
      val = (ItemInteractive) this.objectCasters.GetCaster(typeof (ItemInteractive))(L, index, (object) null);
  }

  public void UpdateTPSDataItemInteractive(IntPtr L, int index, ItemInteractive val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataItemInteractive_TypeID)
      throw new Exception("invalid userdata for TPSData.ItemInteractive");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ItemInteractive ,value=" + val.ToString());
  }

  public void PushTPSDataCurrency(IntPtr L, TPSData.Currency val)
  {
    if (this.TPSDataCurrency_TypeID == -1)
    {
      this.TPSDataCurrency_TypeID = this.getTypeId(L, typeof (TPSData.Currency), out bool _);
      if (this.TPSDataCurrency_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (TPSData.Currency));
        this.TPSDataCurrency_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataCurrency_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataCurrency_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.Currency ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataCurrency_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out TPSData.Currency val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataCurrency_TypeID)
        throw new Exception("invalid userdata for TPSData.Currency");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.Currency");
      val = (TPSData.Currency) field;
    }
    else
      val = (TPSData.Currency) this.objectCasters.GetCaster(typeof (TPSData.Currency))(L, index, (object) null);
  }

  public void UpdateTPSDataCurrency(IntPtr L, int index, TPSData.Currency val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataCurrency_TypeID)
      throw new Exception("invalid userdata for TPSData.Currency");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.Currency ,value=" + val.ToString());
  }

  public void PushTPSDataShopCategoryType(IntPtr L, ShopCategoryType val)
  {
    if (this.TPSDataShopCategoryType_TypeID == -1)
    {
      this.TPSDataShopCategoryType_TypeID = this.getTypeId(L, typeof (ShopCategoryType), out bool _);
      if (this.TPSDataShopCategoryType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ShopCategoryType));
        this.TPSDataShopCategoryType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataShopCategoryType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataShopCategoryType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ShopCategoryType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataShopCategoryType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ShopCategoryType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataShopCategoryType_TypeID)
        throw new Exception("invalid userdata for TPSData.ShopCategoryType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ShopCategoryType");
      val = (ShopCategoryType) field;
    }
    else
      val = (ShopCategoryType) this.objectCasters.GetCaster(typeof (ShopCategoryType))(L, index, (object) null);
  }

  public void UpdateTPSDataShopCategoryType(IntPtr L, int index, ShopCategoryType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataShopCategoryType_TypeID)
      throw new Exception("invalid userdata for TPSData.ShopCategoryType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ShopCategoryType ,value=" + val.ToString());
  }

  public void PushTPSDataShopItemType(IntPtr L, ShopItemType val)
  {
    if (this.TPSDataShopItemType_TypeID == -1)
    {
      this.TPSDataShopItemType_TypeID = this.getTypeId(L, typeof (ShopItemType), out bool _);
      if (this.TPSDataShopItemType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ShopItemType));
        this.TPSDataShopItemType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataShopItemType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataShopItemType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ShopItemType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataShopItemType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ShopItemType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataShopItemType_TypeID)
        throw new Exception("invalid userdata for TPSData.ShopItemType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ShopItemType");
      val = (ShopItemType) field;
    }
    else
      val = (ShopItemType) this.objectCasters.GetCaster(typeof (ShopItemType))(L, index, (object) null);
  }

  public void UpdateTPSDataShopItemType(IntPtr L, int index, ShopItemType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataShopItemType_TypeID)
      throw new Exception("invalid userdata for TPSData.ShopItemType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ShopItemType ,value=" + val.ToString());
  }

  public void PushTPSDataShopTabType(IntPtr L, ShopTabType val)
  {
    if (this.TPSDataShopTabType_TypeID == -1)
    {
      this.TPSDataShopTabType_TypeID = this.getTypeId(L, typeof (ShopTabType), out bool _);
      if (this.TPSDataShopTabType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ShopTabType));
        this.TPSDataShopTabType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataShopTabType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataShopTabType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ShopTabType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataShopTabType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ShopTabType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataShopTabType_TypeID)
        throw new Exception("invalid userdata for TPSData.ShopTabType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ShopTabType");
      val = (ShopTabType) field;
    }
    else
      val = (ShopTabType) this.objectCasters.GetCaster(typeof (ShopTabType))(L, index, (object) null);
  }

  public void UpdateTPSDataShopTabType(IntPtr L, int index, ShopTabType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataShopTabType_TypeID)
      throw new Exception("invalid userdata for TPSData.ShopTabType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ShopTabType ,value=" + val.ToString());
  }

  public void PushTPSDataDealStatus(IntPtr L, DealStatus val)
  {
    if (this.TPSDataDealStatus_TypeID == -1)
    {
      this.TPSDataDealStatus_TypeID = this.getTypeId(L, typeof (DealStatus), out bool _);
      if (this.TPSDataDealStatus_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (DealStatus));
        this.TPSDataDealStatus_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataDealStatus_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataDealStatus_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.DealStatus ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataDealStatus_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out DealStatus val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDealStatus_TypeID)
        throw new Exception("invalid userdata for TPSData.DealStatus");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.DealStatus");
      val = (DealStatus) field;
    }
    else
      val = (DealStatus) this.objectCasters.GetCaster(typeof (DealStatus))(L, index, (object) null);
  }

  public void UpdateTPSDataDealStatus(IntPtr L, int index, DealStatus val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDealStatus_TypeID)
      throw new Exception("invalid userdata for TPSData.DealStatus");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.DealStatus ,value=" + val.ToString());
  }

  public void PushTPSDataDealAction(IntPtr L, DealAction val)
  {
    if (this.TPSDataDealAction_TypeID == -1)
    {
      this.TPSDataDealAction_TypeID = this.getTypeId(L, typeof (DealAction), out bool _);
      if (this.TPSDataDealAction_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (DealAction));
        this.TPSDataDealAction_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataDealAction_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataDealAction_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.DealAction ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataDealAction_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out DealAction val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDealAction_TypeID)
        throw new Exception("invalid userdata for TPSData.DealAction");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.DealAction");
      val = (DealAction) field;
    }
    else
      val = (DealAction) this.objectCasters.GetCaster(typeof (DealAction))(L, index, (object) null);
  }

  public void UpdateTPSDataDealAction(IntPtr L, int index, DealAction val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDealAction_TypeID)
      throw new Exception("invalid userdata for TPSData.DealAction");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.DealAction ,value=" + val.ToString());
  }

  public void PushTPSDataBidStatus(IntPtr L, BidStatus val)
  {
    if (this.TPSDataBidStatus_TypeID == -1)
    {
      this.TPSDataBidStatus_TypeID = this.getTypeId(L, typeof (BidStatus), out bool _);
      if (this.TPSDataBidStatus_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (BidStatus));
        this.TPSDataBidStatus_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataBidStatus_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataBidStatus_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.BidStatus ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataBidStatus_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out BidStatus val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBidStatus_TypeID)
        throw new Exception("invalid userdata for TPSData.BidStatus");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.BidStatus");
      val = (BidStatus) field;
    }
    else
      val = (BidStatus) this.objectCasters.GetCaster(typeof (BidStatus))(L, index, (object) null);
  }

  public void UpdateTPSDataBidStatus(IntPtr L, int index, BidStatus val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBidStatus_TypeID)
      throw new Exception("invalid userdata for TPSData.BidStatus");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.BidStatus ,value=" + val.ToString());
  }

  public void PushTPSDataChooseTarget(IntPtr L, ChooseTarget val)
  {
    if (this.TPSDataChooseTarget_TypeID == -1)
    {
      this.TPSDataChooseTarget_TypeID = this.getTypeId(L, typeof (ChooseTarget), out bool _);
      if (this.TPSDataChooseTarget_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ChooseTarget));
        this.TPSDataChooseTarget_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataChooseTarget_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataChooseTarget_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ChooseTarget ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataChooseTarget_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ChooseTarget val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataChooseTarget_TypeID)
        throw new Exception("invalid userdata for TPSData.ChooseTarget");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ChooseTarget");
      val = (ChooseTarget) field;
    }
    else
      val = (ChooseTarget) this.objectCasters.GetCaster(typeof (ChooseTarget))(L, index, (object) null);
  }

  public void UpdateTPSDataChooseTarget(IntPtr L, int index, ChooseTarget val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataChooseTarget_TypeID)
      throw new Exception("invalid userdata for TPSData.ChooseTarget");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ChooseTarget ,value=" + val.ToString());
  }

  public void PushTPSDataChangeRule(IntPtr L, ChangeRule val)
  {
    if (this.TPSDataChangeRule_TypeID == -1)
    {
      this.TPSDataChangeRule_TypeID = this.getTypeId(L, typeof (ChangeRule), out bool _);
      if (this.TPSDataChangeRule_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ChangeRule));
        this.TPSDataChangeRule_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataChangeRule_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataChangeRule_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ChangeRule ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataChangeRule_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ChangeRule val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataChangeRule_TypeID)
        throw new Exception("invalid userdata for TPSData.ChangeRule");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ChangeRule");
      val = (ChangeRule) field;
    }
    else
      val = (ChangeRule) this.objectCasters.GetCaster(typeof (ChangeRule))(L, index, (object) null);
  }

  public void UpdateTPSDataChangeRule(IntPtr L, int index, ChangeRule val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataChangeRule_TypeID)
      throw new Exception("invalid userdata for TPSData.ChangeRule");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ChangeRule ,value=" + val.ToString());
  }

  public void PushTPSDataMoveDirection(IntPtr L, MoveDirection val)
  {
    if (this.TPSDataMoveDirection_TypeID == -1)
    {
      this.TPSDataMoveDirection_TypeID = this.getTypeId(L, typeof (MoveDirection), out bool _);
      if (this.TPSDataMoveDirection_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (MoveDirection));
        this.TPSDataMoveDirection_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataMoveDirection_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataMoveDirection_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.MoveDirection ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataMoveDirection_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out MoveDirection val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataMoveDirection_TypeID)
        throw new Exception("invalid userdata for TPSData.MoveDirection");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.MoveDirection");
      val = (MoveDirection) field;
    }
    else
      val = (MoveDirection) this.objectCasters.GetCaster(typeof (MoveDirection))(L, index, (object) null);
  }

  public void UpdateTPSDataMoveDirection(IntPtr L, int index, MoveDirection val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataMoveDirection_TypeID)
      throw new Exception("invalid userdata for TPSData.MoveDirection");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.MoveDirection ,value=" + val.ToString());
  }

  public void PushTPSDataPointType(IntPtr L, TPSData.PointType val)
  {
    if (this.TPSDataPointType_TypeID == -1)
    {
      this.TPSDataPointType_TypeID = this.getTypeId(L, typeof (TPSData.PointType), out bool _);
      if (this.TPSDataPointType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (TPSData.PointType));
        this.TPSDataPointType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataPointType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataPointType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.PointType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataPointType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out TPSData.PointType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataPointType_TypeID)
        throw new Exception("invalid userdata for TPSData.PointType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.PointType");
      val = (TPSData.PointType) field;
    }
    else
      val = (TPSData.PointType) this.objectCasters.GetCaster(typeof (TPSData.PointType))(L, index, (object) null);
  }

  public void UpdateTPSDataPointType(IntPtr L, int index, TPSData.PointType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataPointType_TypeID)
      throw new Exception("invalid userdata for TPSData.PointType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.PointType ,value=" + val.ToString());
  }

  public void PushTPSDataCardType(IntPtr L, CardType val)
  {
    if (this.TPSDataCardType_TypeID == -1)
    {
      this.TPSDataCardType_TypeID = this.getTypeId(L, typeof (CardType), out bool _);
      if (this.TPSDataCardType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (CardType));
        this.TPSDataCardType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataCardType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataCardType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.CardType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataCardType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out CardType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataCardType_TypeID)
        throw new Exception("invalid userdata for TPSData.CardType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.CardType");
      val = (CardType) field;
    }
    else
      val = (CardType) this.objectCasters.GetCaster(typeof (CardType))(L, index, (object) null);
  }

  public void UpdateTPSDataCardType(IntPtr L, int index, CardType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataCardType_TypeID)
      throw new Exception("invalid userdata for TPSData.CardType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.CardType ,value=" + val.ToString());
  }

  public void PushTPSDataEntityType(IntPtr L, EntityType val)
  {
    if (this.TPSDataEntityType_TypeID == -1)
    {
      this.TPSDataEntityType_TypeID = this.getTypeId(L, typeof (EntityType), out bool _);
      if (this.TPSDataEntityType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (EntityType));
        this.TPSDataEntityType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataEntityType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataEntityType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.EntityType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataEntityType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out EntityType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataEntityType_TypeID)
        throw new Exception("invalid userdata for TPSData.EntityType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.EntityType");
      val = (EntityType) field;
    }
    else
      val = (EntityType) this.objectCasters.GetCaster(typeof (EntityType))(L, index, (object) null);
  }

  public void UpdateTPSDataEntityType(IntPtr L, int index, EntityType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataEntityType_TypeID)
      throw new Exception("invalid userdata for TPSData.EntityType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.EntityType ,value=" + val.ToString());
  }

  public void PushTPSDataResourceType(IntPtr L, ResourceType val)
  {
    if (this.TPSDataResourceType_TypeID == -1)
    {
      this.TPSDataResourceType_TypeID = this.getTypeId(L, typeof (ResourceType), out bool _);
      if (this.TPSDataResourceType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ResourceType));
        this.TPSDataResourceType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataResourceType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataResourceType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ResourceType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataResourceType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ResourceType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataResourceType_TypeID)
        throw new Exception("invalid userdata for TPSData.ResourceType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ResourceType");
      val = (ResourceType) field;
    }
    else
      val = (ResourceType) this.objectCasters.GetCaster(typeof (ResourceType))(L, index, (object) null);
  }

  public void UpdateTPSDataResourceType(IntPtr L, int index, ResourceType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataResourceType_TypeID)
      throw new Exception("invalid userdata for TPSData.ResourceType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ResourceType ,value=" + val.ToString());
  }

  public void PushTPSDataTargetFlag(IntPtr L, TargetFlag val)
  {
    if (this.TPSDataTargetFlag_TypeID == -1)
    {
      this.TPSDataTargetFlag_TypeID = this.getTypeId(L, typeof (TargetFlag), out bool _);
      if (this.TPSDataTargetFlag_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (TargetFlag));
        this.TPSDataTargetFlag_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataTargetFlag_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataTargetFlag_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.TargetFlag ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataTargetFlag_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out TargetFlag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataTargetFlag_TypeID)
        throw new Exception("invalid userdata for TPSData.TargetFlag");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.TargetFlag");
      val = (TargetFlag) field;
    }
    else
      val = (TargetFlag) this.objectCasters.GetCaster(typeof (TargetFlag))(L, index, (object) null);
  }

  public void UpdateTPSDataTargetFlag(IntPtr L, int index, TargetFlag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataTargetFlag_TypeID)
      throw new Exception("invalid userdata for TPSData.TargetFlag");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.TargetFlag ,value=" + val.ToString());
  }

  public void PushTPSDataEntityFlag(IntPtr L, EntityFlag val)
  {
    if (this.TPSDataEntityFlag_TypeID == -1)
    {
      this.TPSDataEntityFlag_TypeID = this.getTypeId(L, typeof (EntityFlag), out bool _);
      if (this.TPSDataEntityFlag_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (EntityFlag));
        this.TPSDataEntityFlag_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataEntityFlag_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataEntityFlag_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.EntityFlag ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataEntityFlag_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out EntityFlag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataEntityFlag_TypeID)
        throw new Exception("invalid userdata for TPSData.EntityFlag");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.EntityFlag");
      val = (EntityFlag) field;
    }
    else
      val = (EntityFlag) this.objectCasters.GetCaster(typeof (EntityFlag))(L, index, (object) null);
  }

  public void UpdateTPSDataEntityFlag(IntPtr L, int index, EntityFlag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataEntityFlag_TypeID)
      throw new Exception("invalid userdata for TPSData.EntityFlag");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.EntityFlag ,value=" + val.ToString());
  }

  public void PushTPSDataEntityTag(IntPtr L, EntityTag val)
  {
    if (this.TPSDataEntityTag_TypeID == -1)
    {
      this.TPSDataEntityTag_TypeID = this.getTypeId(L, typeof (EntityTag), out bool _);
      if (this.TPSDataEntityTag_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (EntityTag));
        this.TPSDataEntityTag_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataEntityTag_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataEntityTag_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.EntityTag ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataEntityTag_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out EntityTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataEntityTag_TypeID)
        throw new Exception("invalid userdata for TPSData.EntityTag");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.EntityTag");
      val = (EntityTag) field;
    }
    else
      val = (EntityTag) this.objectCasters.GetCaster(typeof (EntityTag))(L, index, (object) null);
  }

  public void UpdateTPSDataEntityTag(IntPtr L, int index, EntityTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataEntityTag_TypeID)
      throw new Exception("invalid userdata for TPSData.EntityTag");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.EntityTag ,value=" + val.ToString());
  }

  public void PushTPSDataOperationType(IntPtr L, OperationType val)
  {
    if (this.TPSDataOperationType_TypeID == -1)
    {
      this.TPSDataOperationType_TypeID = this.getTypeId(L, typeof (OperationType), out bool _);
      if (this.TPSDataOperationType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (OperationType));
        this.TPSDataOperationType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataOperationType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataOperationType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.OperationType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataOperationType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out OperationType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataOperationType_TypeID)
        throw new Exception("invalid userdata for TPSData.OperationType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.OperationType");
      val = (OperationType) field;
    }
    else
      val = (OperationType) this.objectCasters.GetCaster(typeof (OperationType))(L, index, (object) null);
  }

  public void UpdateTPSDataOperationType(IntPtr L, int index, OperationType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataOperationType_TypeID)
      throw new Exception("invalid userdata for TPSData.OperationType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.OperationType ,value=" + val.ToString());
  }

  public void PushTPSDataDisableState(IntPtr L, DisableState val)
  {
    if (this.TPSDataDisableState_TypeID == -1)
    {
      this.TPSDataDisableState_TypeID = this.getTypeId(L, typeof (DisableState), out bool _);
      if (this.TPSDataDisableState_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (DisableState));
        this.TPSDataDisableState_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataDisableState_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataDisableState_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.DisableState ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataDisableState_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out DisableState val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDisableState_TypeID)
        throw new Exception("invalid userdata for TPSData.DisableState");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.DisableState");
      val = (DisableState) field;
    }
    else
      val = (DisableState) this.objectCasters.GetCaster(typeof (DisableState))(L, index, (object) null);
  }

  public void UpdateTPSDataDisableState(IntPtr L, int index, DisableState val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDisableState_TypeID)
      throw new Exception("invalid userdata for TPSData.DisableState");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.DisableState ,value=" + val.ToString());
  }

  public void PushTPSDataBodyTemplate(IntPtr L, BodyTemplate val)
  {
    if (this.TPSDataBodyTemplate_TypeID == -1)
    {
      this.TPSDataBodyTemplate_TypeID = this.getTypeId(L, typeof (BodyTemplate), out bool _);
      if (this.TPSDataBodyTemplate_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (BodyTemplate));
        this.TPSDataBodyTemplate_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataBodyTemplate_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataBodyTemplate_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.BodyTemplate ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataBodyTemplate_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out BodyTemplate val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBodyTemplate_TypeID)
        throw new Exception("invalid userdata for TPSData.BodyTemplate");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.BodyTemplate");
      val = (BodyTemplate) field;
    }
    else
      val = (BodyTemplate) this.objectCasters.GetCaster(typeof (BodyTemplate))(L, index, (object) null);
  }

  public void UpdateTPSDataBodyTemplate(IntPtr L, int index, BodyTemplate val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBodyTemplate_TypeID)
      throw new Exception("invalid userdata for TPSData.BodyTemplate");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.BodyTemplate ,value=" + val.ToString());
  }

  public void PushTPSDataChapterType(IntPtr L, ChapterType val)
  {
    if (this.TPSDataChapterType_TypeID == -1)
    {
      this.TPSDataChapterType_TypeID = this.getTypeId(L, typeof (ChapterType), out bool _);
      if (this.TPSDataChapterType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ChapterType));
        this.TPSDataChapterType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataChapterType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataChapterType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ChapterType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataChapterType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ChapterType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataChapterType_TypeID)
        throw new Exception("invalid userdata for TPSData.ChapterType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ChapterType");
      val = (ChapterType) field;
    }
    else
      val = (ChapterType) this.objectCasters.GetCaster(typeof (ChapterType))(L, index, (object) null);
  }

  public void UpdateTPSDataChapterType(IntPtr L, int index, ChapterType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataChapterType_TypeID)
      throw new Exception("invalid userdata for TPSData.ChapterType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ChapterType ,value=" + val.ToString());
  }

  public void PushTPSDataResourcesType(IntPtr L, ResourcesType val)
  {
    if (this.TPSDataResourcesType_TypeID == -1)
    {
      this.TPSDataResourcesType_TypeID = this.getTypeId(L, typeof (ResourcesType), out bool _);
      if (this.TPSDataResourcesType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ResourcesType));
        this.TPSDataResourcesType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataResourcesType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataResourcesType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ResourcesType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataResourcesType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ResourcesType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataResourcesType_TypeID)
        throw new Exception("invalid userdata for TPSData.ResourcesType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ResourcesType");
      val = (ResourcesType) field;
    }
    else
      val = (ResourcesType) this.objectCasters.GetCaster(typeof (ResourcesType))(L, index, (object) null);
  }

  public void UpdateTPSDataResourcesType(IntPtr L, int index, ResourcesType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataResourcesType_TypeID)
      throw new Exception("invalid userdata for TPSData.ResourcesType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ResourcesType ,value=" + val.ToString());
  }

  public void PushTPSDataLevelType(IntPtr L, LevelType val)
  {
    if (this.TPSDataLevelType_TypeID == -1)
    {
      this.TPSDataLevelType_TypeID = this.getTypeId(L, typeof (LevelType), out bool _);
      if (this.TPSDataLevelType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (LevelType));
        this.TPSDataLevelType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataLevelType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataLevelType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.LevelType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataLevelType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out LevelType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataLevelType_TypeID)
        throw new Exception("invalid userdata for TPSData.LevelType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.LevelType");
      val = (LevelType) field;
    }
    else
      val = (LevelType) this.objectCasters.GetCaster(typeof (LevelType))(L, index, (object) null);
  }

  public void UpdateTPSDataLevelType(IntPtr L, int index, LevelType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataLevelType_TypeID)
      throw new Exception("invalid userdata for TPSData.LevelType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.LevelType ,value=" + val.ToString());
  }

  public void PushTPSDataNodeType(IntPtr L, TPSData.NodeType val)
  {
    if (this.TPSDataNodeType_TypeID == -1)
    {
      this.TPSDataNodeType_TypeID = this.getTypeId(L, typeof (TPSData.NodeType), out bool _);
      if (this.TPSDataNodeType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (TPSData.NodeType));
        this.TPSDataNodeType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataNodeType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataNodeType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.NodeType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataNodeType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out TPSData.NodeType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataNodeType_TypeID)
        throw new Exception("invalid userdata for TPSData.NodeType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.NodeType");
      val = (TPSData.NodeType) field;
    }
    else
      val = (TPSData.NodeType) this.objectCasters.GetCaster(typeof (TPSData.NodeType))(L, index, (object) null);
  }

  public void UpdateTPSDataNodeType(IntPtr L, int index, TPSData.NodeType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataNodeType_TypeID)
      throw new Exception("invalid userdata for TPSData.NodeType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.NodeType ,value=" + val.ToString());
  }

  public void PushTPSDataSubBuffType(IntPtr L, SubBuffType val)
  {
    if (this.TPSDataSubBuffType_TypeID == -1)
    {
      this.TPSDataSubBuffType_TypeID = this.getTypeId(L, typeof (SubBuffType), out bool _);
      if (this.TPSDataSubBuffType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (SubBuffType));
        this.TPSDataSubBuffType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataSubBuffType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataSubBuffType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.SubBuffType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataSubBuffType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out SubBuffType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSubBuffType_TypeID)
        throw new Exception("invalid userdata for TPSData.SubBuffType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.SubBuffType");
      val = (SubBuffType) field;
    }
    else
      val = (SubBuffType) this.objectCasters.GetCaster(typeof (SubBuffType))(L, index, (object) null);
  }

  public void UpdateTPSDataSubBuffType(IntPtr L, int index, SubBuffType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSubBuffType_TypeID)
      throw new Exception("invalid userdata for TPSData.SubBuffType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.SubBuffType ,value=" + val.ToString());
  }

  public void PushTPSDataSpawnerFlag(IntPtr L, SpawnerFlag val)
  {
    if (this.TPSDataSpawnerFlag_TypeID == -1)
    {
      this.TPSDataSpawnerFlag_TypeID = this.getTypeId(L, typeof (SpawnerFlag), out bool _);
      if (this.TPSDataSpawnerFlag_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (SpawnerFlag));
        this.TPSDataSpawnerFlag_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataSpawnerFlag_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataSpawnerFlag_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.SpawnerFlag ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataSpawnerFlag_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out SpawnerFlag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSpawnerFlag_TypeID)
        throw new Exception("invalid userdata for TPSData.SpawnerFlag");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.SpawnerFlag");
      val = (SpawnerFlag) field;
    }
    else
      val = (SpawnerFlag) this.objectCasters.GetCaster(typeof (SpawnerFlag))(L, index, (object) null);
  }

  public void UpdateTPSDataSpawnerFlag(IntPtr L, int index, SpawnerFlag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSpawnerFlag_TypeID)
      throw new Exception("invalid userdata for TPSData.SpawnerFlag");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.SpawnerFlag ,value=" + val.ToString());
  }

  public void PushTPSDataRoomFlag(IntPtr L, RoomFlag val)
  {
    if (this.TPSDataRoomFlag_TypeID == -1)
    {
      this.TPSDataRoomFlag_TypeID = this.getTypeId(L, typeof (RoomFlag), out bool _);
      if (this.TPSDataRoomFlag_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (RoomFlag));
        this.TPSDataRoomFlag_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataRoomFlag_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataRoomFlag_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.RoomFlag ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataRoomFlag_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out RoomFlag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRoomFlag_TypeID)
        throw new Exception("invalid userdata for TPSData.RoomFlag");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.RoomFlag");
      val = (RoomFlag) field;
    }
    else
      val = (RoomFlag) this.objectCasters.GetCaster(typeof (RoomFlag))(L, index, (object) null);
  }

  public void UpdateTPSDataRoomFlag(IntPtr L, int index, RoomFlag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRoomFlag_TypeID)
      throw new Exception("invalid userdata for TPSData.RoomFlag");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.RoomFlag ,value=" + val.ToString());
  }

  public void PushTPSDataActivationType(IntPtr L, ActivationType val)
  {
    if (this.TPSDataActivationType_TypeID == -1)
    {
      this.TPSDataActivationType_TypeID = this.getTypeId(L, typeof (ActivationType), out bool _);
      if (this.TPSDataActivationType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ActivationType));
        this.TPSDataActivationType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataActivationType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataActivationType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ActivationType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataActivationType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ActivationType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataActivationType_TypeID)
        throw new Exception("invalid userdata for TPSData.ActivationType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ActivationType");
      val = (ActivationType) field;
    }
    else
      val = (ActivationType) this.objectCasters.GetCaster(typeof (ActivationType))(L, index, (object) null);
  }

  public void UpdateTPSDataActivationType(IntPtr L, int index, ActivationType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataActivationType_TypeID)
      throw new Exception("invalid userdata for TPSData.ActivationType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ActivationType ,value=" + val.ToString());
  }

  public void PushTPSDataCreditType(IntPtr L, CreditType val)
  {
    if (this.TPSDataCreditType_TypeID == -1)
    {
      this.TPSDataCreditType_TypeID = this.getTypeId(L, typeof (CreditType), out bool _);
      if (this.TPSDataCreditType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (CreditType));
        this.TPSDataCreditType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataCreditType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataCreditType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.CreditType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataCreditType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out CreditType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataCreditType_TypeID)
        throw new Exception("invalid userdata for TPSData.CreditType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.CreditType");
      val = (CreditType) field;
    }
    else
      val = (CreditType) this.objectCasters.GetCaster(typeof (CreditType))(L, index, (object) null);
  }

  public void UpdateTPSDataCreditType(IntPtr L, int index, CreditType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataCreditType_TypeID)
      throw new Exception("invalid userdata for TPSData.CreditType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.CreditType ,value=" + val.ToString());
  }

  public void PushTPSDataAreaType(IntPtr L, TPSData.AreaType val)
  {
    if (this.TPSDataAreaType_TypeID == -1)
    {
      this.TPSDataAreaType_TypeID = this.getTypeId(L, typeof (TPSData.AreaType), out bool _);
      if (this.TPSDataAreaType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (TPSData.AreaType));
        this.TPSDataAreaType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataAreaType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataAreaType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.AreaType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataAreaType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out TPSData.AreaType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataAreaType_TypeID)
        throw new Exception("invalid userdata for TPSData.AreaType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.AreaType");
      val = (TPSData.AreaType) field;
    }
    else
      val = (TPSData.AreaType) this.objectCasters.GetCaster(typeof (TPSData.AreaType))(L, index, (object) null);
  }

  public void UpdateTPSDataAreaType(IntPtr L, int index, TPSData.AreaType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataAreaType_TypeID)
      throw new Exception("invalid userdata for TPSData.AreaType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.AreaType ,value=" + val.ToString());
  }

  public void PushTPSDataEnemyGetGold(IntPtr L, EnemyGetGold val)
  {
    if (this.TPSDataEnemyGetGold_TypeID == -1)
    {
      this.TPSDataEnemyGetGold_TypeID = this.getTypeId(L, typeof (EnemyGetGold), out bool _);
      if (this.TPSDataEnemyGetGold_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (EnemyGetGold));
        this.TPSDataEnemyGetGold_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataEnemyGetGold_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataEnemyGetGold_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.EnemyGetGold ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataEnemyGetGold_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out EnemyGetGold val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataEnemyGetGold_TypeID)
        throw new Exception("invalid userdata for TPSData.EnemyGetGold");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.EnemyGetGold");
      val = (EnemyGetGold) field;
    }
    else
      val = (EnemyGetGold) this.objectCasters.GetCaster(typeof (EnemyGetGold))(L, index, (object) null);
  }

  public void UpdateTPSDataEnemyGetGold(IntPtr L, int index, EnemyGetGold val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataEnemyGetGold_TypeID)
      throw new Exception("invalid userdata for TPSData.EnemyGetGold");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.EnemyGetGold ,value=" + val.ToString());
  }

  public void PushTPSDataAnimationType(IntPtr L, TPSData.AnimationType val)
  {
    if (this.TPSDataAnimationType_TypeID == -1)
    {
      this.TPSDataAnimationType_TypeID = this.getTypeId(L, typeof (TPSData.AnimationType), out bool _);
      if (this.TPSDataAnimationType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (TPSData.AnimationType));
        this.TPSDataAnimationType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataAnimationType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataAnimationType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.AnimationType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataAnimationType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out TPSData.AnimationType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataAnimationType_TypeID)
        throw new Exception("invalid userdata for TPSData.AnimationType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.AnimationType");
      val = (TPSData.AnimationType) field;
    }
    else
      val = (TPSData.AnimationType) this.objectCasters.GetCaster(typeof (TPSData.AnimationType))(L, index, (object) null);
  }

  public void UpdateTPSDataAnimationType(IntPtr L, int index, TPSData.AnimationType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataAnimationType_TypeID)
      throw new Exception("invalid userdata for TPSData.AnimationType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.AnimationType ,value=" + val.ToString());
  }

  public void PushTPSDataAttachPointType(IntPtr L, AttachPointType val)
  {
    if (this.TPSDataAttachPointType_TypeID == -1)
    {
      this.TPSDataAttachPointType_TypeID = this.getTypeId(L, typeof (AttachPointType), out bool _);
      if (this.TPSDataAttachPointType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (AttachPointType));
        this.TPSDataAttachPointType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataAttachPointType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataAttachPointType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.AttachPointType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataAttachPointType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out AttachPointType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataAttachPointType_TypeID)
        throw new Exception("invalid userdata for TPSData.AttachPointType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.AttachPointType");
      val = (AttachPointType) field;
    }
    else
      val = (AttachPointType) this.objectCasters.GetCaster(typeof (AttachPointType))(L, index, (object) null);
  }

  public void UpdateTPSDataAttachPointType(IntPtr L, int index, AttachPointType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataAttachPointType_TypeID)
      throw new Exception("invalid userdata for TPSData.AttachPointType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.AttachPointType ,value=" + val.ToString());
  }

  public void PushTPSDataRewardType(IntPtr L, RewardType val)
  {
    if (this.TPSDataRewardType_TypeID == -1)
    {
      this.TPSDataRewardType_TypeID = this.getTypeId(L, typeof (RewardType), out bool _);
      if (this.TPSDataRewardType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (RewardType));
        this.TPSDataRewardType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataRewardType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataRewardType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.RewardType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataRewardType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out RewardType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRewardType_TypeID)
        throw new Exception("invalid userdata for TPSData.RewardType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.RewardType");
      val = (RewardType) field;
    }
    else
      val = (RewardType) this.objectCasters.GetCaster(typeof (RewardType))(L, index, (object) null);
  }

  public void UpdateTPSDataRewardType(IntPtr L, int index, RewardType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRewardType_TypeID)
      throw new Exception("invalid userdata for TPSData.RewardType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.RewardType ,value=" + val.ToString());
  }

  public void PushTPSDataAreaName(IntPtr L, AreaName val)
  {
    if (this.TPSDataAreaName_TypeID == -1)
    {
      this.TPSDataAreaName_TypeID = this.getTypeId(L, typeof (AreaName), out bool _);
      if (this.TPSDataAreaName_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (AreaName));
        this.TPSDataAreaName_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataAreaName_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataAreaName_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.AreaName ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataAreaName_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out AreaName val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataAreaName_TypeID)
        throw new Exception("invalid userdata for TPSData.AreaName");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.AreaName");
      val = (AreaName) field;
    }
    else
      val = (AreaName) this.objectCasters.GetCaster(typeof (AreaName))(L, index, (object) null);
  }

  public void UpdateTPSDataAreaName(IntPtr L, int index, AreaName val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataAreaName_TypeID)
      throw new Exception("invalid userdata for TPSData.AreaName");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.AreaName ,value=" + val.ToString());
  }

  public void PushTPSDatanRoomFlag(IntPtr L, nRoomFlag val)
  {
    if (this.TPSDatanRoomFlag_TypeID == -1)
    {
      this.TPSDatanRoomFlag_TypeID = this.getTypeId(L, typeof (nRoomFlag), out bool _);
      if (this.TPSDatanRoomFlag_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (nRoomFlag));
        this.TPSDatanRoomFlag_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDatanRoomFlag_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDatanRoomFlag_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.nRoomFlag ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDatanRoomFlag_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out nRoomFlag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDatanRoomFlag_TypeID)
        throw new Exception("invalid userdata for TPSData.nRoomFlag");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.nRoomFlag");
      val = (nRoomFlag) field;
    }
    else
      val = (nRoomFlag) this.objectCasters.GetCaster(typeof (nRoomFlag))(L, index, (object) null);
  }

  public void UpdateTPSDatanRoomFlag(IntPtr L, int index, nRoomFlag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDatanRoomFlag_TypeID)
      throw new Exception("invalid userdata for TPSData.nRoomFlag");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.nRoomFlag ,value=" + val.ToString());
  }

  public void PushTPSDataSpawnerType(IntPtr L, SpawnerType val)
  {
    if (this.TPSDataSpawnerType_TypeID == -1)
    {
      this.TPSDataSpawnerType_TypeID = this.getTypeId(L, typeof (SpawnerType), out bool _);
      if (this.TPSDataSpawnerType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (SpawnerType));
        this.TPSDataSpawnerType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataSpawnerType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataSpawnerType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.SpawnerType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataSpawnerType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out SpawnerType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSpawnerType_TypeID)
        throw new Exception("invalid userdata for TPSData.SpawnerType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.SpawnerType");
      val = (SpawnerType) field;
    }
    else
      val = (SpawnerType) this.objectCasters.GetCaster(typeof (SpawnerType))(L, index, (object) null);
  }

  public void UpdateTPSDataSpawnerType(IntPtr L, int index, SpawnerType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSpawnerType_TypeID)
      throw new Exception("invalid userdata for TPSData.SpawnerType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.SpawnerType ,value=" + val.ToString());
  }

  public void PushTPSDataPointCost(IntPtr L, PointCost val)
  {
    if (this.TPSDataPointCost_TypeID == -1)
    {
      this.TPSDataPointCost_TypeID = this.getTypeId(L, typeof (PointCost), out bool _);
      if (this.TPSDataPointCost_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (PointCost));
        this.TPSDataPointCost_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataPointCost_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataPointCost_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.PointCost ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataPointCost_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out PointCost val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataPointCost_TypeID)
        throw new Exception("invalid userdata for TPSData.PointCost");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.PointCost");
      val = (PointCost) field;
    }
    else
      val = (PointCost) this.objectCasters.GetCaster(typeof (PointCost))(L, index, (object) null);
  }

  public void UpdateTPSDataPointCost(IntPtr L, int index, PointCost val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataPointCost_TypeID)
      throw new Exception("invalid userdata for TPSData.PointCost");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.PointCost ,value=" + val.ToString());
  }

  public void PushTPSDataLevelLootType(IntPtr L, LevelLootType val)
  {
    if (this.TPSDataLevelLootType_TypeID == -1)
    {
      this.TPSDataLevelLootType_TypeID = this.getTypeId(L, typeof (LevelLootType), out bool _);
      if (this.TPSDataLevelLootType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (LevelLootType));
        this.TPSDataLevelLootType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataLevelLootType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataLevelLootType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.LevelLootType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataLevelLootType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out LevelLootType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataLevelLootType_TypeID)
        throw new Exception("invalid userdata for TPSData.LevelLootType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.LevelLootType");
      val = (LevelLootType) field;
    }
    else
      val = (LevelLootType) this.objectCasters.GetCaster(typeof (LevelLootType))(L, index, (object) null);
  }

  public void UpdateTPSDataLevelLootType(IntPtr L, int index, LevelLootType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataLevelLootType_TypeID)
      throw new Exception("invalid userdata for TPSData.LevelLootType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.LevelLootType ,value=" + val.ToString());
  }

  public void PushTPSDataProcessType(IntPtr L, ProcessType val)
  {
    if (this.TPSDataProcessType_TypeID == -1)
    {
      this.TPSDataProcessType_TypeID = this.getTypeId(L, typeof (ProcessType), out bool _);
      if (this.TPSDataProcessType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ProcessType));
        this.TPSDataProcessType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataProcessType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataProcessType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ProcessType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataProcessType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ProcessType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataProcessType_TypeID)
        throw new Exception("invalid userdata for TPSData.ProcessType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ProcessType");
      val = (ProcessType) field;
    }
    else
      val = (ProcessType) this.objectCasters.GetCaster(typeof (ProcessType))(L, index, (object) null);
  }

  public void UpdateTPSDataProcessType(IntPtr L, int index, ProcessType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataProcessType_TypeID)
      throw new Exception("invalid userdata for TPSData.ProcessType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ProcessType ,value=" + val.ToString());
  }

  public void PushTPSDataDialogueType(IntPtr L, DialogueType val)
  {
    if (this.TPSDataDialogueType_TypeID == -1)
    {
      this.TPSDataDialogueType_TypeID = this.getTypeId(L, typeof (DialogueType), out bool _);
      if (this.TPSDataDialogueType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (DialogueType));
        this.TPSDataDialogueType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataDialogueType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataDialogueType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.DialogueType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataDialogueType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out DialogueType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDialogueType_TypeID)
        throw new Exception("invalid userdata for TPSData.DialogueType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.DialogueType");
      val = (DialogueType) field;
    }
    else
      val = (DialogueType) this.objectCasters.GetCaster(typeof (DialogueType))(L, index, (object) null);
  }

  public void UpdateTPSDataDialogueType(IntPtr L, int index, DialogueType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDialogueType_TypeID)
      throw new Exception("invalid userdata for TPSData.DialogueType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.DialogueType ,value=" + val.ToString());
  }

  public void PushTPSDataTimelineType(IntPtr L, TimelineType val)
  {
    if (this.TPSDataTimelineType_TypeID == -1)
    {
      this.TPSDataTimelineType_TypeID = this.getTypeId(L, typeof (TimelineType), out bool _);
      if (this.TPSDataTimelineType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (TimelineType));
        this.TPSDataTimelineType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataTimelineType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataTimelineType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.TimelineType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataTimelineType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out TimelineType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataTimelineType_TypeID)
        throw new Exception("invalid userdata for TPSData.TimelineType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.TimelineType");
      val = (TimelineType) field;
    }
    else
      val = (TimelineType) this.objectCasters.GetCaster(typeof (TimelineType))(L, index, (object) null);
  }

  public void UpdateTPSDataTimelineType(IntPtr L, int index, TimelineType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataTimelineType_TypeID)
      throw new Exception("invalid userdata for TPSData.TimelineType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.TimelineType ,value=" + val.ToString());
  }

  public void PushTPSDataLevelEventType(IntPtr L, LevelEventType val)
  {
    if (this.TPSDataLevelEventType_TypeID == -1)
    {
      this.TPSDataLevelEventType_TypeID = this.getTypeId(L, typeof (LevelEventType), out bool _);
      if (this.TPSDataLevelEventType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (LevelEventType));
        this.TPSDataLevelEventType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataLevelEventType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataLevelEventType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.LevelEventType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataLevelEventType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out LevelEventType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataLevelEventType_TypeID)
        throw new Exception("invalid userdata for TPSData.LevelEventType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.LevelEventType");
      val = (LevelEventType) field;
    }
    else
      val = (LevelEventType) this.objectCasters.GetCaster(typeof (LevelEventType))(L, index, (object) null);
  }

  public void UpdateTPSDataLevelEventType(IntPtr L, int index, LevelEventType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataLevelEventType_TypeID)
      throw new Exception("invalid userdata for TPSData.LevelEventType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.LevelEventType ,value=" + val.ToString());
  }

  public void PushTPSDataConditionPoints(IntPtr L, ConditionPoints val)
  {
    if (this.TPSDataConditionPoints_TypeID == -1)
    {
      this.TPSDataConditionPoints_TypeID = this.getTypeId(L, typeof (ConditionPoints), out bool _);
      if (this.TPSDataConditionPoints_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ConditionPoints));
        this.TPSDataConditionPoints_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataConditionPoints_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataConditionPoints_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ConditionPoints ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataConditionPoints_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ConditionPoints val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataConditionPoints_TypeID)
        throw new Exception("invalid userdata for TPSData.ConditionPoints");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ConditionPoints");
      val = (ConditionPoints) field;
    }
    else
      val = (ConditionPoints) this.objectCasters.GetCaster(typeof (ConditionPoints))(L, index, (object) null);
  }

  public void UpdateTPSDataConditionPoints(IntPtr L, int index, ConditionPoints val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataConditionPoints_TypeID)
      throw new Exception("invalid userdata for TPSData.ConditionPoints");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ConditionPoints ,value=" + val.ToString());
  }

  public void PushTPSDataEventCreditType(IntPtr L, EventCreditType val)
  {
    if (this.TPSDataEventCreditType_TypeID == -1)
    {
      this.TPSDataEventCreditType_TypeID = this.getTypeId(L, typeof (EventCreditType), out bool _);
      if (this.TPSDataEventCreditType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (EventCreditType));
        this.TPSDataEventCreditType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataEventCreditType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataEventCreditType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.EventCreditType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataEventCreditType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out EventCreditType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataEventCreditType_TypeID)
        throw new Exception("invalid userdata for TPSData.EventCreditType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.EventCreditType");
      val = (EventCreditType) field;
    }
    else
      val = (EventCreditType) this.objectCasters.GetCaster(typeof (EventCreditType))(L, index, (object) null);
  }

  public void UpdateTPSDataEventCreditType(IntPtr L, int index, EventCreditType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataEventCreditType_TypeID)
      throw new Exception("invalid userdata for TPSData.EventCreditType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.EventCreditType ,value=" + val.ToString());
  }

  public void PushTPSDataControllerArea(IntPtr L, ControllerArea val)
  {
    if (this.TPSDataControllerArea_TypeID == -1)
    {
      this.TPSDataControllerArea_TypeID = this.getTypeId(L, typeof (ControllerArea), out bool _);
      if (this.TPSDataControllerArea_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ControllerArea));
        this.TPSDataControllerArea_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataControllerArea_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataControllerArea_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ControllerArea ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataControllerArea_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ControllerArea val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataControllerArea_TypeID)
        throw new Exception("invalid userdata for TPSData.ControllerArea");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ControllerArea");
      val = (ControllerArea) field;
    }
    else
      val = (ControllerArea) this.objectCasters.GetCaster(typeof (ControllerArea))(L, index, (object) null);
  }

  public void UpdateTPSDataControllerArea(IntPtr L, int index, ControllerArea val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataControllerArea_TypeID)
      throw new Exception("invalid userdata for TPSData.ControllerArea");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ControllerArea ,value=" + val.ToString());
  }

  public void PushTPSDataRoomType(IntPtr L, RoomType val)
  {
    if (this.TPSDataRoomType_TypeID == -1)
    {
      this.TPSDataRoomType_TypeID = this.getTypeId(L, typeof (RoomType), out bool _);
      if (this.TPSDataRoomType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (RoomType));
        this.TPSDataRoomType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataRoomType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataRoomType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.RoomType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataRoomType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out RoomType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRoomType_TypeID)
        throw new Exception("invalid userdata for TPSData.RoomType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.RoomType");
      val = (RoomType) field;
    }
    else
      val = (RoomType) this.objectCasters.GetCaster(typeof (RoomType))(L, index, (object) null);
  }

  public void UpdateTPSDataRoomType(IntPtr L, int index, RoomType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRoomType_TypeID)
      throw new Exception("invalid userdata for TPSData.RoomType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.RoomType ,value=" + val.ToString());
  }

  public void PushTPSDataUnitConvert(IntPtr L, UnitConvert val)
  {
    if (this.TPSDataUnitConvert_TypeID == -1)
    {
      this.TPSDataUnitConvert_TypeID = this.getTypeId(L, typeof (UnitConvert), out bool _);
      if (this.TPSDataUnitConvert_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (UnitConvert));
        this.TPSDataUnitConvert_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataUnitConvert_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataUnitConvert_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.UnitConvert ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataUnitConvert_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out UnitConvert val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataUnitConvert_TypeID)
        throw new Exception("invalid userdata for TPSData.UnitConvert");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.UnitConvert");
      val = (UnitConvert) field;
    }
    else
      val = (UnitConvert) this.objectCasters.GetCaster(typeof (UnitConvert))(L, index, (object) null);
  }

  public void UpdateTPSDataUnitConvert(IntPtr L, int index, UnitConvert val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataUnitConvert_TypeID)
      throw new Exception("invalid userdata for TPSData.UnitConvert");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.UnitConvert ,value=" + val.ToString());
  }

  public void PushTPSDataEnemyArea(IntPtr L, EnemyArea val)
  {
    if (this.TPSDataEnemyArea_TypeID == -1)
    {
      this.TPSDataEnemyArea_TypeID = this.getTypeId(L, typeof (EnemyArea), out bool _);
      if (this.TPSDataEnemyArea_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (EnemyArea));
        this.TPSDataEnemyArea_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataEnemyArea_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataEnemyArea_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.EnemyArea ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataEnemyArea_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out EnemyArea val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataEnemyArea_TypeID)
        throw new Exception("invalid userdata for TPSData.EnemyArea");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.EnemyArea");
      val = (EnemyArea) field;
    }
    else
      val = (EnemyArea) this.objectCasters.GetCaster(typeof (EnemyArea))(L, index, (object) null);
  }

  public void UpdateTPSDataEnemyArea(IntPtr L, int index, EnemyArea val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataEnemyArea_TypeID)
      throw new Exception("invalid userdata for TPSData.EnemyArea");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.EnemyArea ,value=" + val.ToString());
  }

  public void PushTPSDataSpawnerIncident(IntPtr L, SpawnerIncident val)
  {
    if (this.TPSDataSpawnerIncident_TypeID == -1)
    {
      this.TPSDataSpawnerIncident_TypeID = this.getTypeId(L, typeof (SpawnerIncident), out bool _);
      if (this.TPSDataSpawnerIncident_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (SpawnerIncident));
        this.TPSDataSpawnerIncident_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataSpawnerIncident_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataSpawnerIncident_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.SpawnerIncident ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataSpawnerIncident_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out SpawnerIncident val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSpawnerIncident_TypeID)
        throw new Exception("invalid userdata for TPSData.SpawnerIncident");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.SpawnerIncident");
      val = (SpawnerIncident) field;
    }
    else
      val = (SpawnerIncident) this.objectCasters.GetCaster(typeof (SpawnerIncident))(L, index, (object) null);
  }

  public void UpdateTPSDataSpawnerIncident(IntPtr L, int index, SpawnerIncident val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSpawnerIncident_TypeID)
      throw new Exception("invalid userdata for TPSData.SpawnerIncident");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.SpawnerIncident ,value=" + val.ToString());
  }

  public void PushTPSDataSurfaceType(IntPtr L, SurfaceType val)
  {
    if (this.TPSDataSurfaceType_TypeID == -1)
    {
      this.TPSDataSurfaceType_TypeID = this.getTypeId(L, typeof (SurfaceType), out bool _);
      if (this.TPSDataSurfaceType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (SurfaceType));
        this.TPSDataSurfaceType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataSurfaceType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataSurfaceType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.SurfaceType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataSurfaceType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out SurfaceType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSurfaceType_TypeID)
        throw new Exception("invalid userdata for TPSData.SurfaceType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.SurfaceType");
      val = (SurfaceType) field;
    }
    else
      val = (SurfaceType) this.objectCasters.GetCaster(typeof (SurfaceType))(L, index, (object) null);
  }

  public void UpdateTPSDataSurfaceType(IntPtr L, int index, SurfaceType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSurfaceType_TypeID)
      throw new Exception("invalid userdata for TPSData.SurfaceType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.SurfaceType ,value=" + val.ToString());
  }

  public void PushTPSDataTokenType(IntPtr L, TPSData.TokenType val)
  {
    if (this.TPSDataTokenType_TypeID == -1)
    {
      this.TPSDataTokenType_TypeID = this.getTypeId(L, typeof (TPSData.TokenType), out bool _);
      if (this.TPSDataTokenType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (TPSData.TokenType));
        this.TPSDataTokenType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataTokenType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataTokenType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.TokenType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataTokenType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out TPSData.TokenType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataTokenType_TypeID)
        throw new Exception("invalid userdata for TPSData.TokenType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.TokenType");
      val = (TPSData.TokenType) field;
    }
    else
      val = (TPSData.TokenType) this.objectCasters.GetCaster(typeof (TPSData.TokenType))(L, index, (object) null);
  }

  public void UpdateTPSDataTokenType(IntPtr L, int index, TPSData.TokenType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataTokenType_TypeID)
      throw new Exception("invalid userdata for TPSData.TokenType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.TokenType ,value=" + val.ToString());
  }

  public void PushTPSDataBuffEffect(IntPtr L, BuffEffect val)
  {
    if (this.TPSDataBuffEffect_TypeID == -1)
    {
      this.TPSDataBuffEffect_TypeID = this.getTypeId(L, typeof (BuffEffect), out bool _);
      if (this.TPSDataBuffEffect_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (BuffEffect));
        this.TPSDataBuffEffect_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataBuffEffect_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataBuffEffect_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.BuffEffect ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataBuffEffect_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out BuffEffect val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBuffEffect_TypeID)
        throw new Exception("invalid userdata for TPSData.BuffEffect");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.BuffEffect");
      val = (BuffEffect) field;
    }
    else
      val = (BuffEffect) this.objectCasters.GetCaster(typeof (BuffEffect))(L, index, (object) null);
  }

  public void UpdateTPSDataBuffEffect(IntPtr L, int index, BuffEffect val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBuffEffect_TypeID)
      throw new Exception("invalid userdata for TPSData.BuffEffect");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.BuffEffect ,value=" + val.ToString());
  }

  public void PushTPSDataModSide(IntPtr L, ModSide val)
  {
    if (this.TPSDataModSide_TypeID == -1)
    {
      this.TPSDataModSide_TypeID = this.getTypeId(L, typeof (ModSide), out bool _);
      if (this.TPSDataModSide_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ModSide));
        this.TPSDataModSide_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataModSide_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataModSide_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ModSide ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataModSide_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ModSide val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataModSide_TypeID)
        throw new Exception("invalid userdata for TPSData.ModSide");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ModSide");
      val = (ModSide) field;
    }
    else
      val = (ModSide) this.objectCasters.GetCaster(typeof (ModSide))(L, index, (object) null);
  }

  public void UpdateTPSDataModSide(IntPtr L, int index, ModSide val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataModSide_TypeID)
      throw new Exception("invalid userdata for TPSData.ModSide");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ModSide ,value=" + val.ToString());
  }

  public void PushTPSDataDoorType(IntPtr L, DoorType val)
  {
    if (this.TPSDataDoorType_TypeID == -1)
    {
      this.TPSDataDoorType_TypeID = this.getTypeId(L, typeof (DoorType), out bool _);
      if (this.TPSDataDoorType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (DoorType));
        this.TPSDataDoorType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataDoorType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataDoorType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.DoorType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataDoorType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out DoorType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDoorType_TypeID)
        throw new Exception("invalid userdata for TPSData.DoorType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.DoorType");
      val = (DoorType) field;
    }
    else
      val = (DoorType) this.objectCasters.GetCaster(typeof (DoorType))(L, index, (object) null);
  }

  public void UpdateTPSDataDoorType(IntPtr L, int index, DoorType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDoorType_TypeID)
      throw new Exception("invalid userdata for TPSData.DoorType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.DoorType ,value=" + val.ToString());
  }

  public void PushTPSDataDialogueEvent(IntPtr L, DialogueEvent val)
  {
    if (this.TPSDataDialogueEvent_TypeID == -1)
    {
      this.TPSDataDialogueEvent_TypeID = this.getTypeId(L, typeof (DialogueEvent), out bool _);
      if (this.TPSDataDialogueEvent_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (DialogueEvent));
        this.TPSDataDialogueEvent_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataDialogueEvent_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataDialogueEvent_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.DialogueEvent ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataDialogueEvent_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out DialogueEvent val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDialogueEvent_TypeID)
        throw new Exception("invalid userdata for TPSData.DialogueEvent");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.DialogueEvent");
      val = (DialogueEvent) field;
    }
    else
      val = (DialogueEvent) this.objectCasters.GetCaster(typeof (DialogueEvent))(L, index, (object) null);
  }

  public void UpdateTPSDataDialogueEvent(IntPtr L, int index, DialogueEvent val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDialogueEvent_TypeID)
      throw new Exception("invalid userdata for TPSData.DialogueEvent");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.DialogueEvent ,value=" + val.ToString());
  }

  public void PushTPSDataSkillSpeedType(IntPtr L, SkillSpeedType val)
  {
    if (this.TPSDataSkillSpeedType_TypeID == -1)
    {
      this.TPSDataSkillSpeedType_TypeID = this.getTypeId(L, typeof (SkillSpeedType), out bool _);
      if (this.TPSDataSkillSpeedType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (SkillSpeedType));
        this.TPSDataSkillSpeedType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataSkillSpeedType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataSkillSpeedType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.SkillSpeedType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataSkillSpeedType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out SkillSpeedType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSkillSpeedType_TypeID)
        throw new Exception("invalid userdata for TPSData.SkillSpeedType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.SkillSpeedType");
      val = (SkillSpeedType) field;
    }
    else
      val = (SkillSpeedType) this.objectCasters.GetCaster(typeof (SkillSpeedType))(L, index, (object) null);
  }

  public void UpdateTPSDataSkillSpeedType(IntPtr L, int index, SkillSpeedType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSkillSpeedType_TypeID)
      throw new Exception("invalid userdata for TPSData.SkillSpeedType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.SkillSpeedType ,value=" + val.ToString());
  }

  public void PushTPSDataSkillType(IntPtr L, SkillType val)
  {
    if (this.TPSDataSkillType_TypeID == -1)
    {
      this.TPSDataSkillType_TypeID = this.getTypeId(L, typeof (SkillType), out bool _);
      if (this.TPSDataSkillType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (SkillType));
        this.TPSDataSkillType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataSkillType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataSkillType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.SkillType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataSkillType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out SkillType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSkillType_TypeID)
        throw new Exception("invalid userdata for TPSData.SkillType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.SkillType");
      val = (SkillType) field;
    }
    else
      val = (SkillType) this.objectCasters.GetCaster(typeof (SkillType))(L, index, (object) null);
  }

  public void UpdateTPSDataSkillType(IntPtr L, int index, SkillType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSkillType_TypeID)
      throw new Exception("invalid userdata for TPSData.SkillType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.SkillType ,value=" + val.ToString());
  }

  public void PushTPSDataAchieveCompleteType(IntPtr L, AchieveCompleteType val)
  {
    if (this.TPSDataAchieveCompleteType_TypeID == -1)
    {
      this.TPSDataAchieveCompleteType_TypeID = this.getTypeId(L, typeof (AchieveCompleteType), out bool _);
      if (this.TPSDataAchieveCompleteType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (AchieveCompleteType));
        this.TPSDataAchieveCompleteType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataAchieveCompleteType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataAchieveCompleteType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.AchieveCompleteType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataAchieveCompleteType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out AchieveCompleteType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataAchieveCompleteType_TypeID)
        throw new Exception("invalid userdata for TPSData.AchieveCompleteType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.AchieveCompleteType");
      val = (AchieveCompleteType) field;
    }
    else
      val = (AchieveCompleteType) this.objectCasters.GetCaster(typeof (AchieveCompleteType))(L, index, (object) null);
  }

  public void UpdateTPSDataAchieveCompleteType(IntPtr L, int index, AchieveCompleteType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataAchieveCompleteType_TypeID)
      throw new Exception("invalid userdata for TPSData.AchieveCompleteType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.AchieveCompleteType ,value=" + val.ToString());
  }

  public void PushTPSDataProgressType(IntPtr L, ProgressType val)
  {
    if (this.TPSDataProgressType_TypeID == -1)
    {
      this.TPSDataProgressType_TypeID = this.getTypeId(L, typeof (ProgressType), out bool _);
      if (this.TPSDataProgressType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ProgressType));
        this.TPSDataProgressType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataProgressType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataProgressType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ProgressType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataProgressType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ProgressType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataProgressType_TypeID)
        throw new Exception("invalid userdata for TPSData.ProgressType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ProgressType");
      val = (ProgressType) field;
    }
    else
      val = (ProgressType) this.objectCasters.GetCaster(typeof (ProgressType))(L, index, (object) null);
  }

  public void UpdateTPSDataProgressType(IntPtr L, int index, ProgressType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataProgressType_TypeID)
      throw new Exception("invalid userdata for TPSData.ProgressType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ProgressType ,value=" + val.ToString());
  }

  public void PushTPSDataLibraryType(IntPtr L, LibraryType val)
  {
    if (this.TPSDataLibraryType_TypeID == -1)
    {
      this.TPSDataLibraryType_TypeID = this.getTypeId(L, typeof (LibraryType), out bool _);
      if (this.TPSDataLibraryType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (LibraryType));
        this.TPSDataLibraryType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataLibraryType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataLibraryType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.LibraryType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataLibraryType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out LibraryType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataLibraryType_TypeID)
        throw new Exception("invalid userdata for TPSData.LibraryType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.LibraryType");
      val = (LibraryType) field;
    }
    else
      val = (LibraryType) this.objectCasters.GetCaster(typeof (LibraryType))(L, index, (object) null);
  }

  public void UpdateTPSDataLibraryType(IntPtr L, int index, LibraryType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataLibraryType_TypeID)
      throw new Exception("invalid userdata for TPSData.LibraryType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.LibraryType ,value=" + val.ToString());
  }

  public void PushTPSDataMailType(IntPtr L, MailType val)
  {
    if (this.TPSDataMailType_TypeID == -1)
    {
      this.TPSDataMailType_TypeID = this.getTypeId(L, typeof (MailType), out bool _);
      if (this.TPSDataMailType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (MailType));
        this.TPSDataMailType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataMailType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataMailType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.MailType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataMailType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out MailType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataMailType_TypeID)
        throw new Exception("invalid userdata for TPSData.MailType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.MailType");
      val = (MailType) field;
    }
    else
      val = (MailType) this.objectCasters.GetCaster(typeof (MailType))(L, index, (object) null);
  }

  public void UpdateTPSDataMailType(IntPtr L, int index, MailType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataMailType_TypeID)
      throw new Exception("invalid userdata for TPSData.MailType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.MailType ,value=" + val.ToString());
  }

  public void PushTPSDataMailTriggerEvent(IntPtr L, MailTriggerEvent val)
  {
    if (this.TPSDataMailTriggerEvent_TypeID == -1)
    {
      this.TPSDataMailTriggerEvent_TypeID = this.getTypeId(L, typeof (MailTriggerEvent), out bool _);
      if (this.TPSDataMailTriggerEvent_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (MailTriggerEvent));
        this.TPSDataMailTriggerEvent_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataMailTriggerEvent_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataMailTriggerEvent_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.MailTriggerEvent ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataMailTriggerEvent_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out MailTriggerEvent val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataMailTriggerEvent_TypeID)
        throw new Exception("invalid userdata for TPSData.MailTriggerEvent");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.MailTriggerEvent");
      val = (MailTriggerEvent) field;
    }
    else
      val = (MailTriggerEvent) this.objectCasters.GetCaster(typeof (MailTriggerEvent))(L, index, (object) null);
  }

  public void UpdateTPSDataMailTriggerEvent(IntPtr L, int index, MailTriggerEvent val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataMailTriggerEvent_TypeID)
      throw new Exception("invalid userdata for TPSData.MailTriggerEvent");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.MailTriggerEvent ,value=" + val.ToString());
  }

  public void PushTPSDataBoardType(IntPtr L, BoardType val)
  {
    if (this.TPSDataBoardType_TypeID == -1)
    {
      this.TPSDataBoardType_TypeID = this.getTypeId(L, typeof (BoardType), out bool _);
      if (this.TPSDataBoardType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (BoardType));
        this.TPSDataBoardType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataBoardType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataBoardType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.BoardType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataBoardType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out BoardType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBoardType_TypeID)
        throw new Exception("invalid userdata for TPSData.BoardType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.BoardType");
      val = (BoardType) field;
    }
    else
      val = (BoardType) this.objectCasters.GetCaster(typeof (BoardType))(L, index, (object) null);
  }

  public void UpdateTPSDataBoardType(IntPtr L, int index, BoardType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBoardType_TypeID)
      throw new Exception("invalid userdata for TPSData.BoardType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.BoardType ,value=" + val.ToString());
  }

  public void PushTPSDataBoardStyle(IntPtr L, BoardStyle val)
  {
    if (this.TPSDataBoardStyle_TypeID == -1)
    {
      this.TPSDataBoardStyle_TypeID = this.getTypeId(L, typeof (BoardStyle), out bool _);
      if (this.TPSDataBoardStyle_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (BoardStyle));
        this.TPSDataBoardStyle_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataBoardStyle_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataBoardStyle_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.BoardStyle ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataBoardStyle_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out BoardStyle val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBoardStyle_TypeID)
        throw new Exception("invalid userdata for TPSData.BoardStyle");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.BoardStyle");
      val = (BoardStyle) field;
    }
    else
      val = (BoardStyle) this.objectCasters.GetCaster(typeof (BoardStyle))(L, index, (object) null);
  }

  public void UpdateTPSDataBoardStyle(IntPtr L, int index, BoardStyle val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBoardStyle_TypeID)
      throw new Exception("invalid userdata for TPSData.BoardStyle");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.BoardStyle ,value=" + val.ToString());
  }

  public void PushTPSDataBlueprintCategory(IntPtr L, BlueprintCategory val)
  {
    if (this.TPSDataBlueprintCategory_TypeID == -1)
    {
      this.TPSDataBlueprintCategory_TypeID = this.getTypeId(L, typeof (BlueprintCategory), out bool _);
      if (this.TPSDataBlueprintCategory_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (BlueprintCategory));
        this.TPSDataBlueprintCategory_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataBlueprintCategory_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataBlueprintCategory_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.BlueprintCategory ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataBlueprintCategory_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out BlueprintCategory val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBlueprintCategory_TypeID)
        throw new Exception("invalid userdata for TPSData.BlueprintCategory");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.BlueprintCategory");
      val = (BlueprintCategory) field;
    }
    else
      val = (BlueprintCategory) this.objectCasters.GetCaster(typeof (BlueprintCategory))(L, index, (object) null);
  }

  public void UpdateTPSDataBlueprintCategory(IntPtr L, int index, BlueprintCategory val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBlueprintCategory_TypeID)
      throw new Exception("invalid userdata for TPSData.BlueprintCategory");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.BlueprintCategory ,value=" + val.ToString());
  }

  public void PushTPSDataGotoCategory(IntPtr L, GotoCategory val)
  {
    if (this.TPSDataGotoCategory_TypeID == -1)
    {
      this.TPSDataGotoCategory_TypeID = this.getTypeId(L, typeof (GotoCategory), out bool _);
      if (this.TPSDataGotoCategory_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (GotoCategory));
        this.TPSDataGotoCategory_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataGotoCategory_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataGotoCategory_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.GotoCategory ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataGotoCategory_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out GotoCategory val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataGotoCategory_TypeID)
        throw new Exception("invalid userdata for TPSData.GotoCategory");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.GotoCategory");
      val = (GotoCategory) field;
    }
    else
      val = (GotoCategory) this.objectCasters.GetCaster(typeof (GotoCategory))(L, index, (object) null);
  }

  public void UpdateTPSDataGotoCategory(IntPtr L, int index, GotoCategory val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataGotoCategory_TypeID)
      throw new Exception("invalid userdata for TPSData.GotoCategory");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.GotoCategory ,value=" + val.ToString());
  }

  public void PushTPSDataRuneType(IntPtr L, RuneType val)
  {
    if (this.TPSDataRuneType_TypeID == -1)
    {
      this.TPSDataRuneType_TypeID = this.getTypeId(L, typeof (RuneType), out bool _);
      if (this.TPSDataRuneType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (RuneType));
        this.TPSDataRuneType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataRuneType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataRuneType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.RuneType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataRuneType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out RuneType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRuneType_TypeID)
        throw new Exception("invalid userdata for TPSData.RuneType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.RuneType");
      val = (RuneType) field;
    }
    else
      val = (RuneType) this.objectCasters.GetCaster(typeof (RuneType))(L, index, (object) null);
  }

  public void UpdateTPSDataRuneType(IntPtr L, int index, RuneType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRuneType_TypeID)
      throw new Exception("invalid userdata for TPSData.RuneType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.RuneType ,value=" + val.ToString());
  }

  public void PushTPSDataHeadType(IntPtr L, HeadType val)
  {
    if (this.TPSDataHeadType_TypeID == -1)
    {
      this.TPSDataHeadType_TypeID = this.getTypeId(L, typeof (HeadType), out bool _);
      if (this.TPSDataHeadType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (HeadType));
        this.TPSDataHeadType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataHeadType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataHeadType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.HeadType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataHeadType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out HeadType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataHeadType_TypeID)
        throw new Exception("invalid userdata for TPSData.HeadType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.HeadType");
      val = (HeadType) field;
    }
    else
      val = (HeadType) this.objectCasters.GetCaster(typeof (HeadType))(L, index, (object) null);
  }

  public void UpdateTPSDataHeadType(IntPtr L, int index, HeadType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataHeadType_TypeID)
      throw new Exception("invalid userdata for TPSData.HeadType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.HeadType ,value=" + val.ToString());
  }

  public void PushTPSDataOnlyObjectType(IntPtr L, OnlyObjectType val)
  {
    if (this.TPSDataOnlyObjectType_TypeID == -1)
    {
      this.TPSDataOnlyObjectType_TypeID = this.getTypeId(L, typeof (OnlyObjectType), out bool _);
      if (this.TPSDataOnlyObjectType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (OnlyObjectType));
        this.TPSDataOnlyObjectType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataOnlyObjectType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataOnlyObjectType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.OnlyObjectType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataOnlyObjectType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out OnlyObjectType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataOnlyObjectType_TypeID)
        throw new Exception("invalid userdata for TPSData.OnlyObjectType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.OnlyObjectType");
      val = (OnlyObjectType) field;
    }
    else
      val = (OnlyObjectType) this.objectCasters.GetCaster(typeof (OnlyObjectType))(L, index, (object) null);
  }

  public void UpdateTPSDataOnlyObjectType(IntPtr L, int index, OnlyObjectType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataOnlyObjectType_TypeID)
      throw new Exception("invalid userdata for TPSData.OnlyObjectType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.OnlyObjectType ,value=" + val.ToString());
  }

  public void PushTPSDataInteractorType(IntPtr L, InteractorType val)
  {
    if (this.TPSDataInteractorType_TypeID == -1)
    {
      this.TPSDataInteractorType_TypeID = this.getTypeId(L, typeof (InteractorType), out bool _);
      if (this.TPSDataInteractorType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (InteractorType));
        this.TPSDataInteractorType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataInteractorType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataInteractorType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.InteractorType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataInteractorType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out InteractorType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataInteractorType_TypeID)
        throw new Exception("invalid userdata for TPSData.InteractorType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.InteractorType");
      val = (InteractorType) field;
    }
    else
      val = (InteractorType) this.objectCasters.GetCaster(typeof (InteractorType))(L, index, (object) null);
  }

  public void UpdateTPSDataInteractorType(IntPtr L, int index, InteractorType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataInteractorType_TypeID)
      throw new Exception("invalid userdata for TPSData.InteractorType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.InteractorType ,value=" + val.ToString());
  }

  public void PushTPSDataWaveType(IntPtr L, WaveType val)
  {
    if (this.TPSDataWaveType_TypeID == -1)
    {
      this.TPSDataWaveType_TypeID = this.getTypeId(L, typeof (WaveType), out bool _);
      if (this.TPSDataWaveType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (WaveType));
        this.TPSDataWaveType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataWaveType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataWaveType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.WaveType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataWaveType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out WaveType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataWaveType_TypeID)
        throw new Exception("invalid userdata for TPSData.WaveType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.WaveType");
      val = (WaveType) field;
    }
    else
      val = (WaveType) this.objectCasters.GetCaster(typeof (WaveType))(L, index, (object) null);
  }

  public void UpdateTPSDataWaveType(IntPtr L, int index, WaveType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataWaveType_TypeID)
      throw new Exception("invalid userdata for TPSData.WaveType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.WaveType ,value=" + val.ToString());
  }

  public void PushTPSDataWallaceType(IntPtr L, WallaceType val)
  {
    if (this.TPSDataWallaceType_TypeID == -1)
    {
      this.TPSDataWallaceType_TypeID = this.getTypeId(L, typeof (WallaceType), out bool _);
      if (this.TPSDataWallaceType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (WallaceType));
        this.TPSDataWallaceType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataWallaceType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataWallaceType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.WallaceType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataWallaceType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out WallaceType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataWallaceType_TypeID)
        throw new Exception("invalid userdata for TPSData.WallaceType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.WallaceType");
      val = (WallaceType) field;
    }
    else
      val = (WallaceType) this.objectCasters.GetCaster(typeof (WallaceType))(L, index, (object) null);
  }

  public void UpdateTPSDataWallaceType(IntPtr L, int index, WallaceType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataWallaceType_TypeID)
      throw new Exception("invalid userdata for TPSData.WallaceType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.WallaceType ,value=" + val.ToString());
  }

  public void PushTPSDataPuzzleType(IntPtr L, PuzzleType val)
  {
    if (this.TPSDataPuzzleType_TypeID == -1)
    {
      this.TPSDataPuzzleType_TypeID = this.getTypeId(L, typeof (PuzzleType), out bool _);
      if (this.TPSDataPuzzleType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (PuzzleType));
        this.TPSDataPuzzleType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataPuzzleType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataPuzzleType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.PuzzleType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataPuzzleType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out PuzzleType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataPuzzleType_TypeID)
        throw new Exception("invalid userdata for TPSData.PuzzleType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.PuzzleType");
      val = (PuzzleType) field;
    }
    else
      val = (PuzzleType) this.objectCasters.GetCaster(typeof (PuzzleType))(L, index, (object) null);
  }

  public void UpdateTPSDataPuzzleType(IntPtr L, int index, PuzzleType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataPuzzleType_TypeID)
      throw new Exception("invalid userdata for TPSData.PuzzleType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.PuzzleType ,value=" + val.ToString());
  }

  public void PushTPSDataRivenType(IntPtr L, RivenType val)
  {
    if (this.TPSDataRivenType_TypeID == -1)
    {
      this.TPSDataRivenType_TypeID = this.getTypeId(L, typeof (RivenType), out bool _);
      if (this.TPSDataRivenType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (RivenType));
        this.TPSDataRivenType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataRivenType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataRivenType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.RivenType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataRivenType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out RivenType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRivenType_TypeID)
        throw new Exception("invalid userdata for TPSData.RivenType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.RivenType");
      val = (RivenType) field;
    }
    else
      val = (RivenType) this.objectCasters.GetCaster(typeof (RivenType))(L, index, (object) null);
  }

  public void UpdateTPSDataRivenType(IntPtr L, int index, RivenType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRivenType_TypeID)
      throw new Exception("invalid userdata for TPSData.RivenType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.RivenType ,value=" + val.ToString());
  }

  public void PushTPSDataRivenEquipType(IntPtr L, RivenEquipType val)
  {
    if (this.TPSDataRivenEquipType_TypeID == -1)
    {
      this.TPSDataRivenEquipType_TypeID = this.getTypeId(L, typeof (RivenEquipType), out bool _);
      if (this.TPSDataRivenEquipType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (RivenEquipType));
        this.TPSDataRivenEquipType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataRivenEquipType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataRivenEquipType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.RivenEquipType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataRivenEquipType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out RivenEquipType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRivenEquipType_TypeID)
        throw new Exception("invalid userdata for TPSData.RivenEquipType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.RivenEquipType");
      val = (RivenEquipType) field;
    }
    else
      val = (RivenEquipType) this.objectCasters.GetCaster(typeof (RivenEquipType))(L, index, (object) null);
  }

  public void UpdateTPSDataRivenEquipType(IntPtr L, int index, RivenEquipType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRivenEquipType_TypeID)
      throw new Exception("invalid userdata for TPSData.RivenEquipType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.RivenEquipType ,value=" + val.ToString());
  }

  public void PushTPSDataModValueMultApply(IntPtr L, ModValueMultApply val)
  {
    if (this.TPSDataModValueMultApply_TypeID == -1)
    {
      this.TPSDataModValueMultApply_TypeID = this.getTypeId(L, typeof (ModValueMultApply), out bool _);
      if (this.TPSDataModValueMultApply_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ModValueMultApply));
        this.TPSDataModValueMultApply_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataModValueMultApply_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataModValueMultApply_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ModValueMultApply ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataModValueMultApply_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ModValueMultApply val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataModValueMultApply_TypeID)
        throw new Exception("invalid userdata for TPSData.ModValueMultApply");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ModValueMultApply");
      val = (ModValueMultApply) field;
    }
    else
      val = (ModValueMultApply) this.objectCasters.GetCaster(typeof (ModValueMultApply))(L, index, (object) null);
  }

  public void UpdateTPSDataModValueMultApply(IntPtr L, int index, ModValueMultApply val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataModValueMultApply_TypeID)
      throw new Exception("invalid userdata for TPSData.ModValueMultApply");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ModValueMultApply ,value=" + val.ToString());
  }

  public void PushTPSDataReloadType(IntPtr L, ReloadType val)
  {
    if (this.TPSDataReloadType_TypeID == -1)
    {
      this.TPSDataReloadType_TypeID = this.getTypeId(L, typeof (ReloadType), out bool _);
      if (this.TPSDataReloadType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ReloadType));
        this.TPSDataReloadType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataReloadType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataReloadType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ReloadType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataReloadType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ReloadType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataReloadType_TypeID)
        throw new Exception("invalid userdata for TPSData.ReloadType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ReloadType");
      val = (ReloadType) field;
    }
    else
      val = (ReloadType) this.objectCasters.GetCaster(typeof (ReloadType))(L, index, (object) null);
  }

  public void UpdateTPSDataReloadType(IntPtr L, int index, ReloadType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataReloadType_TypeID)
      throw new Exception("invalid userdata for TPSData.ReloadType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ReloadType ,value=" + val.ToString());
  }

  public void PushTPSDataNpcAreaName(IntPtr L, NpcAreaName val)
  {
    if (this.TPSDataNpcAreaName_TypeID == -1)
    {
      this.TPSDataNpcAreaName_TypeID = this.getTypeId(L, typeof (NpcAreaName), out bool _);
      if (this.TPSDataNpcAreaName_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (NpcAreaName));
        this.TPSDataNpcAreaName_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataNpcAreaName_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataNpcAreaName_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.NpcAreaName ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataNpcAreaName_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out NpcAreaName val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataNpcAreaName_TypeID)
        throw new Exception("invalid userdata for TPSData.NpcAreaName");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.NpcAreaName");
      val = (NpcAreaName) field;
    }
    else
      val = (NpcAreaName) this.objectCasters.GetCaster(typeof (NpcAreaName))(L, index, (object) null);
  }

  public void UpdateTPSDataNpcAreaName(IntPtr L, int index, NpcAreaName val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataNpcAreaName_TypeID)
      throw new Exception("invalid userdata for TPSData.NpcAreaName");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.NpcAreaName ,value=" + val.ToString());
  }

  public void PushTPSDataPolarityType(IntPtr L, PolarityType val)
  {
    if (this.TPSDataPolarityType_TypeID == -1)
    {
      this.TPSDataPolarityType_TypeID = this.getTypeId(L, typeof (PolarityType), out bool _);
      if (this.TPSDataPolarityType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (PolarityType));
        this.TPSDataPolarityType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataPolarityType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataPolarityType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.PolarityType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataPolarityType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out PolarityType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataPolarityType_TypeID)
        throw new Exception("invalid userdata for TPSData.PolarityType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.PolarityType");
      val = (PolarityType) field;
    }
    else
      val = (PolarityType) this.objectCasters.GetCaster(typeof (PolarityType))(L, index, (object) null);
  }

  public void UpdateTPSDataPolarityType(IntPtr L, int index, PolarityType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataPolarityType_TypeID)
      throw new Exception("invalid userdata for TPSData.PolarityType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.PolarityType ,value=" + val.ToString());
  }

  public void PushTPSDataThreatType(IntPtr L, ThreatType val)
  {
    if (this.TPSDataThreatType_TypeID == -1)
    {
      this.TPSDataThreatType_TypeID = this.getTypeId(L, typeof (ThreatType), out bool _);
      if (this.TPSDataThreatType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ThreatType));
        this.TPSDataThreatType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataThreatType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataThreatType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ThreatType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataThreatType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ThreatType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataThreatType_TypeID)
        throw new Exception("invalid userdata for TPSData.ThreatType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ThreatType");
      val = (ThreatType) field;
    }
    else
      val = (ThreatType) this.objectCasters.GetCaster(typeof (ThreatType))(L, index, (object) null);
  }

  public void UpdateTPSDataThreatType(IntPtr L, int index, ThreatType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataThreatType_TypeID)
      throw new Exception("invalid userdata for TPSData.ThreatType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ThreatType ,value=" + val.ToString());
  }

  public void PushTPSDataLevelMechanicType(IntPtr L, LevelMechanicType val)
  {
    if (this.TPSDataLevelMechanicType_TypeID == -1)
    {
      this.TPSDataLevelMechanicType_TypeID = this.getTypeId(L, typeof (LevelMechanicType), out bool _);
      if (this.TPSDataLevelMechanicType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (LevelMechanicType));
        this.TPSDataLevelMechanicType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataLevelMechanicType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataLevelMechanicType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.LevelMechanicType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataLevelMechanicType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out LevelMechanicType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataLevelMechanicType_TypeID)
        throw new Exception("invalid userdata for TPSData.LevelMechanicType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.LevelMechanicType");
      val = (LevelMechanicType) field;
    }
    else
      val = (LevelMechanicType) this.objectCasters.GetCaster(typeof (LevelMechanicType))(L, index, (object) null);
  }

  public void UpdateTPSDataLevelMechanicType(IntPtr L, int index, LevelMechanicType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataLevelMechanicType_TypeID)
      throw new Exception("invalid userdata for TPSData.LevelMechanicType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.LevelMechanicType ,value=" + val.ToString());
  }

  public void PushTPSDataDamageType(IntPtr L, DamageType val)
  {
    if (this.TPSDataDamageType_TypeID == -1)
    {
      this.TPSDataDamageType_TypeID = this.getTypeId(L, typeof (DamageType), out bool _);
      if (this.TPSDataDamageType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (DamageType));
        this.TPSDataDamageType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataDamageType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataDamageType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.DamageType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataDamageType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out DamageType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDamageType_TypeID)
        throw new Exception("invalid userdata for TPSData.DamageType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.DamageType");
      val = (DamageType) field;
    }
    else
      val = (DamageType) this.objectCasters.GetCaster(typeof (DamageType))(L, index, (object) null);
  }

  public void UpdateTPSDataDamageType(IntPtr L, int index, DamageType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDamageType_TypeID)
      throw new Exception("invalid userdata for TPSData.DamageType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.DamageType ,value=" + val.ToString());
  }

  public void PushTPSDataFixMode(IntPtr L, FixMode val)
  {
    if (this.TPSDataFixMode_TypeID == -1)
    {
      this.TPSDataFixMode_TypeID = this.getTypeId(L, typeof (FixMode), out bool _);
      if (this.TPSDataFixMode_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (FixMode));
        this.TPSDataFixMode_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataFixMode_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataFixMode_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.FixMode ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataFixMode_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out FixMode val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataFixMode_TypeID)
        throw new Exception("invalid userdata for TPSData.FixMode");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.FixMode");
      val = (FixMode) field;
    }
    else
      val = (FixMode) this.objectCasters.GetCaster(typeof (FixMode))(L, index, (object) null);
  }

  public void UpdateTPSDataFixMode(IntPtr L, int index, FixMode val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataFixMode_TypeID)
      throw new Exception("invalid userdata for TPSData.FixMode");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.FixMode ,value=" + val.ToString());
  }

  public void PushTPSDataDataType(IntPtr L, DataType val)
  {
    if (this.TPSDataDataType_TypeID == -1)
    {
      this.TPSDataDataType_TypeID = this.getTypeId(L, typeof (DataType), out bool _);
      if (this.TPSDataDataType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (DataType));
        this.TPSDataDataType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataDataType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataDataType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.DataType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataDataType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out DataType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDataType_TypeID)
        throw new Exception("invalid userdata for TPSData.DataType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.DataType");
      val = (DataType) field;
    }
    else
      val = (DataType) this.objectCasters.GetCaster(typeof (DataType))(L, index, (object) null);
  }

  public void UpdateTPSDataDataType(IntPtr L, int index, DataType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDataType_TypeID)
      throw new Exception("invalid userdata for TPSData.DataType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.DataType ,value=" + val.ToString());
  }

  public void PushTPSDataShdType(IntPtr L, ShdType val)
  {
    if (this.TPSDataShdType_TypeID == -1)
    {
      this.TPSDataShdType_TypeID = this.getTypeId(L, typeof (ShdType), out bool _);
      if (this.TPSDataShdType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ShdType));
        this.TPSDataShdType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataShdType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataShdType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ShdType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataShdType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ShdType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataShdType_TypeID)
        throw new Exception("invalid userdata for TPSData.ShdType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ShdType");
      val = (ShdType) field;
    }
    else
      val = (ShdType) this.objectCasters.GetCaster(typeof (ShdType))(L, index, (object) null);
  }

  public void UpdateTPSDataShdType(IntPtr L, int index, ShdType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataShdType_TypeID)
      throw new Exception("invalid userdata for TPSData.ShdType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ShdType ,value=" + val.ToString());
  }

  public void PushTPSDataUILevelMode(IntPtr L, UILevelMode val)
  {
    if (this.TPSDataUILevelMode_TypeID == -1)
    {
      this.TPSDataUILevelMode_TypeID = this.getTypeId(L, typeof (UILevelMode), out bool _);
      if (this.TPSDataUILevelMode_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (UILevelMode));
        this.TPSDataUILevelMode_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataUILevelMode_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataUILevelMode_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.UILevelMode ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataUILevelMode_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out UILevelMode val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataUILevelMode_TypeID)
        throw new Exception("invalid userdata for TPSData.UILevelMode");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.UILevelMode");
      val = (UILevelMode) field;
    }
    else
      val = (UILevelMode) this.objectCasters.GetCaster(typeof (UILevelMode))(L, index, (object) null);
  }

  public void UpdateTPSDataUILevelMode(IntPtr L, int index, UILevelMode val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataUILevelMode_TypeID)
      throw new Exception("invalid userdata for TPSData.UILevelMode");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.UILevelMode ,value=" + val.ToString());
  }

  public void PushTPSDataUILevelDrop(IntPtr L, UILevelDrop val)
  {
    if (this.TPSDataUILevelDrop_TypeID == -1)
    {
      this.TPSDataUILevelDrop_TypeID = this.getTypeId(L, typeof (UILevelDrop), out bool _);
      if (this.TPSDataUILevelDrop_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (UILevelDrop));
        this.TPSDataUILevelDrop_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataUILevelDrop_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataUILevelDrop_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.UILevelDrop ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataUILevelDrop_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out UILevelDrop val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataUILevelDrop_TypeID)
        throw new Exception("invalid userdata for TPSData.UILevelDrop");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.UILevelDrop");
      val = (UILevelDrop) field;
    }
    else
      val = (UILevelDrop) this.objectCasters.GetCaster(typeof (UILevelDrop))(L, index, (object) null);
  }

  public void UpdateTPSDataUILevelDrop(IntPtr L, int index, UILevelDrop val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataUILevelDrop_TypeID)
      throw new Exception("invalid userdata for TPSData.UILevelDrop");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.UILevelDrop ,value=" + val.ToString());
  }

  public void PushTPSDataCollectableType(IntPtr L, CollectableType val)
  {
    if (this.TPSDataCollectableType_TypeID == -1)
    {
      this.TPSDataCollectableType_TypeID = this.getTypeId(L, typeof (CollectableType), out bool _);
      if (this.TPSDataCollectableType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (CollectableType));
        this.TPSDataCollectableType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataCollectableType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataCollectableType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.CollectableType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataCollectableType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out CollectableType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataCollectableType_TypeID)
        throw new Exception("invalid userdata for TPSData.CollectableType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.CollectableType");
      val = (CollectableType) field;
    }
    else
      val = (CollectableType) this.objectCasters.GetCaster(typeof (CollectableType))(L, index, (object) null);
  }

  public void UpdateTPSDataCollectableType(IntPtr L, int index, CollectableType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataCollectableType_TypeID)
      throw new Exception("invalid userdata for TPSData.CollectableType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.CollectableType ,value=" + val.ToString());
  }

  public void PushTPSDataResourceTag(IntPtr L, ResourceTag val)
  {
    if (this.TPSDataResourceTag_TypeID == -1)
    {
      this.TPSDataResourceTag_TypeID = this.getTypeId(L, typeof (ResourceTag), out bool _);
      if (this.TPSDataResourceTag_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ResourceTag));
        this.TPSDataResourceTag_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataResourceTag_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataResourceTag_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ResourceTag ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataResourceTag_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ResourceTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataResourceTag_TypeID)
        throw new Exception("invalid userdata for TPSData.ResourceTag");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ResourceTag");
      val = (ResourceTag) field;
    }
    else
      val = (ResourceTag) this.objectCasters.GetCaster(typeof (ResourceTag))(L, index, (object) null);
  }

  public void UpdateTPSDataResourceTag(IntPtr L, int index, ResourceTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataResourceTag_TypeID)
      throw new Exception("invalid userdata for TPSData.ResourceTag");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ResourceTag ,value=" + val.ToString());
  }

  public void PushTPSDataExchangeTag(IntPtr L, ExchangeTag val)
  {
    if (this.TPSDataExchangeTag_TypeID == -1)
    {
      this.TPSDataExchangeTag_TypeID = this.getTypeId(L, typeof (ExchangeTag), out bool _);
      if (this.TPSDataExchangeTag_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ExchangeTag));
        this.TPSDataExchangeTag_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataExchangeTag_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataExchangeTag_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ExchangeTag ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataExchangeTag_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ExchangeTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataExchangeTag_TypeID)
        throw new Exception("invalid userdata for TPSData.ExchangeTag");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ExchangeTag");
      val = (ExchangeTag) field;
    }
    else
      val = (ExchangeTag) this.objectCasters.GetCaster(typeof (ExchangeTag))(L, index, (object) null);
  }

  public void UpdateTPSDataExchangeTag(IntPtr L, int index, ExchangeTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataExchangeTag_TypeID)
      throw new Exception("invalid userdata for TPSData.ExchangeTag");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ExchangeTag ,value=" + val.ToString());
  }

  public void PushTPSDataExplorationTaskType(IntPtr L, ExplorationTaskType val)
  {
    if (this.TPSDataExplorationTaskType_TypeID == -1)
    {
      this.TPSDataExplorationTaskType_TypeID = this.getTypeId(L, typeof (ExplorationTaskType), out bool _);
      if (this.TPSDataExplorationTaskType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ExplorationTaskType));
        this.TPSDataExplorationTaskType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataExplorationTaskType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataExplorationTaskType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ExplorationTaskType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataExplorationTaskType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ExplorationTaskType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataExplorationTaskType_TypeID)
        throw new Exception("invalid userdata for TPSData.ExplorationTaskType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ExplorationTaskType");
      val = (ExplorationTaskType) field;
    }
    else
      val = (ExplorationTaskType) this.objectCasters.GetCaster(typeof (ExplorationTaskType))(L, index, (object) null);
  }

  public void UpdateTPSDataExplorationTaskType(IntPtr L, int index, ExplorationTaskType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataExplorationTaskType_TypeID)
      throw new Exception("invalid userdata for TPSData.ExplorationTaskType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ExplorationTaskType ,value=" + val.ToString());
  }

  public void PushTPSDataInteractionInfoFlag(IntPtr L, InteractionInfoFlag val)
  {
    if (this.TPSDataInteractionInfoFlag_TypeID == -1)
    {
      this.TPSDataInteractionInfoFlag_TypeID = this.getTypeId(L, typeof (InteractionInfoFlag), out bool _);
      if (this.TPSDataInteractionInfoFlag_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (InteractionInfoFlag));
        this.TPSDataInteractionInfoFlag_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataInteractionInfoFlag_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataInteractionInfoFlag_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.InteractionInfoFlag ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataInteractionInfoFlag_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out InteractionInfoFlag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataInteractionInfoFlag_TypeID)
        throw new Exception("invalid userdata for TPSData.InteractionInfoFlag");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.InteractionInfoFlag");
      val = (InteractionInfoFlag) field;
    }
    else
      val = (InteractionInfoFlag) this.objectCasters.GetCaster(typeof (InteractionInfoFlag))(L, index, (object) null);
  }

  public void UpdateTPSDataInteractionInfoFlag(IntPtr L, int index, InteractionInfoFlag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataInteractionInfoFlag_TypeID)
      throw new Exception("invalid userdata for TPSData.InteractionInfoFlag");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.InteractionInfoFlag ,value=" + val.ToString());
  }

  public void PushTPSDataActivityType(IntPtr L, ActivityType val)
  {
    if (this.TPSDataActivityType_TypeID == -1)
    {
      this.TPSDataActivityType_TypeID = this.getTypeId(L, typeof (ActivityType), out bool _);
      if (this.TPSDataActivityType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ActivityType));
        this.TPSDataActivityType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataActivityType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataActivityType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ActivityType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataActivityType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ActivityType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataActivityType_TypeID)
        throw new Exception("invalid userdata for TPSData.ActivityType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ActivityType");
      val = (ActivityType) field;
    }
    else
      val = (ActivityType) this.objectCasters.GetCaster(typeof (ActivityType))(L, index, (object) null);
  }

  public void UpdateTPSDataActivityType(IntPtr L, int index, ActivityType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataActivityType_TypeID)
      throw new Exception("invalid userdata for TPSData.ActivityType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ActivityType ,value=" + val.ToString());
  }

  public void PushTPSDataLimitsType(IntPtr L, LimitsType val)
  {
    if (this.TPSDataLimitsType_TypeID == -1)
    {
      this.TPSDataLimitsType_TypeID = this.getTypeId(L, typeof (LimitsType), out bool _);
      if (this.TPSDataLimitsType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (LimitsType));
        this.TPSDataLimitsType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataLimitsType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataLimitsType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.LimitsType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataLimitsType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out LimitsType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataLimitsType_TypeID)
        throw new Exception("invalid userdata for TPSData.LimitsType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.LimitsType");
      val = (LimitsType) field;
    }
    else
      val = (LimitsType) this.objectCasters.GetCaster(typeof (LimitsType))(L, index, (object) null);
  }

  public void UpdateTPSDataLimitsType(IntPtr L, int index, LimitsType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataLimitsType_TypeID)
      throw new Exception("invalid userdata for TPSData.LimitsType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.LimitsType ,value=" + val.ToString());
  }

  public void PushTPSDataObjectType(IntPtr L, ObjectType val)
  {
    if (this.TPSDataObjectType_TypeID == -1)
    {
      this.TPSDataObjectType_TypeID = this.getTypeId(L, typeof (ObjectType), out bool _);
      if (this.TPSDataObjectType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ObjectType));
        this.TPSDataObjectType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataObjectType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataObjectType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ObjectType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataObjectType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ObjectType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataObjectType_TypeID)
        throw new Exception("invalid userdata for TPSData.ObjectType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ObjectType");
      val = (ObjectType) field;
    }
    else
      val = (ObjectType) this.objectCasters.GetCaster(typeof (ObjectType))(L, index, (object) null);
  }

  public void UpdateTPSDataObjectType(IntPtr L, int index, ObjectType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataObjectType_TypeID)
      throw new Exception("invalid userdata for TPSData.ObjectType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ObjectType ,value=" + val.ToString());
  }

  public void PushTPSDataTrailEffectType(IntPtr L, TrailEffectType val)
  {
    if (this.TPSDataTrailEffectType_TypeID == -1)
    {
      this.TPSDataTrailEffectType_TypeID = this.getTypeId(L, typeof (TrailEffectType), out bool _);
      if (this.TPSDataTrailEffectType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (TrailEffectType));
        this.TPSDataTrailEffectType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataTrailEffectType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataTrailEffectType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.TrailEffectType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataTrailEffectType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out TrailEffectType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataTrailEffectType_TypeID)
        throw new Exception("invalid userdata for TPSData.TrailEffectType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.TrailEffectType");
      val = (TrailEffectType) field;
    }
    else
      val = (TrailEffectType) this.objectCasters.GetCaster(typeof (TrailEffectType))(L, index, (object) null);
  }

  public void UpdateTPSDataTrailEffectType(IntPtr L, int index, TrailEffectType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataTrailEffectType_TypeID)
      throw new Exception("invalid userdata for TPSData.TrailEffectType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.TrailEffectType ,value=" + val.ToString());
  }

  public void PushTPSDataAppearType(IntPtr L, AppearType val)
  {
    if (this.TPSDataAppearType_TypeID == -1)
    {
      this.TPSDataAppearType_TypeID = this.getTypeId(L, typeof (AppearType), out bool _);
      if (this.TPSDataAppearType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (AppearType));
        this.TPSDataAppearType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataAppearType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataAppearType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.AppearType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataAppearType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out AppearType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataAppearType_TypeID)
        throw new Exception("invalid userdata for TPSData.AppearType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.AppearType");
      val = (AppearType) field;
    }
    else
      val = (AppearType) this.objectCasters.GetCaster(typeof (AppearType))(L, index, (object) null);
  }

  public void UpdateTPSDataAppearType(IntPtr L, int index, AppearType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataAppearType_TypeID)
      throw new Exception("invalid userdata for TPSData.AppearType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.AppearType ,value=" + val.ToString());
  }

  public void PushTPSDataFireMode(IntPtr L, FireMode val)
  {
    if (this.TPSDataFireMode_TypeID == -1)
    {
      this.TPSDataFireMode_TypeID = this.getTypeId(L, typeof (FireMode), out bool _);
      if (this.TPSDataFireMode_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (FireMode));
        this.TPSDataFireMode_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataFireMode_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataFireMode_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.FireMode ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataFireMode_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out FireMode val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataFireMode_TypeID)
        throw new Exception("invalid userdata for TPSData.FireMode");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.FireMode");
      val = (FireMode) field;
    }
    else
      val = (FireMode) this.objectCasters.GetCaster(typeof (FireMode))(L, index, (object) null);
  }

  public void UpdateTPSDataFireMode(IntPtr L, int index, FireMode val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataFireMode_TypeID)
      throw new Exception("invalid userdata for TPSData.FireMode");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.FireMode ,value=" + val.ToString());
  }

  public void PushTPSDataGObjectType(IntPtr L, GObjectType val)
  {
    if (this.TPSDataGObjectType_TypeID == -1)
    {
      this.TPSDataGObjectType_TypeID = this.getTypeId(L, typeof (GObjectType), out bool _);
      if (this.TPSDataGObjectType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (GObjectType));
        this.TPSDataGObjectType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataGObjectType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataGObjectType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.GObjectType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataGObjectType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out GObjectType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataGObjectType_TypeID)
        throw new Exception("invalid userdata for TPSData.GObjectType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.GObjectType");
      val = (GObjectType) field;
    }
    else
      val = (GObjectType) this.objectCasters.GetCaster(typeof (GObjectType))(L, index, (object) null);
  }

  public void UpdateTPSDataGObjectType(IntPtr L, int index, GObjectType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataGObjectType_TypeID)
      throw new Exception("invalid userdata for TPSData.GObjectType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.GObjectType ,value=" + val.ToString());
  }

  public void PushTPSDataPushpinType(IntPtr L, PushpinType val)
  {
    if (this.TPSDataPushpinType_TypeID == -1)
    {
      this.TPSDataPushpinType_TypeID = this.getTypeId(L, typeof (PushpinType), out bool _);
      if (this.TPSDataPushpinType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (PushpinType));
        this.TPSDataPushpinType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataPushpinType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataPushpinType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.PushpinType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataPushpinType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out PushpinType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataPushpinType_TypeID)
        throw new Exception("invalid userdata for TPSData.PushpinType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.PushpinType");
      val = (PushpinType) field;
    }
    else
      val = (PushpinType) this.objectCasters.GetCaster(typeof (PushpinType))(L, index, (object) null);
  }

  public void UpdateTPSDataPushpinType(IntPtr L, int index, PushpinType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataPushpinType_TypeID)
      throw new Exception("invalid userdata for TPSData.PushpinType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.PushpinType ,value=" + val.ToString());
  }

  public void PushTPSDataWeaponType(IntPtr L, WeaponType val)
  {
    if (this.TPSDataWeaponType_TypeID == -1)
    {
      this.TPSDataWeaponType_TypeID = this.getTypeId(L, typeof (WeaponType), out bool _);
      if (this.TPSDataWeaponType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (WeaponType));
        this.TPSDataWeaponType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataWeaponType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataWeaponType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.WeaponType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataWeaponType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out WeaponType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataWeaponType_TypeID)
        throw new Exception("invalid userdata for TPSData.WeaponType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.WeaponType");
      val = (WeaponType) field;
    }
    else
      val = (WeaponType) this.objectCasters.GetCaster(typeof (WeaponType))(L, index, (object) null);
  }

  public void UpdateTPSDataWeaponType(IntPtr L, int index, WeaponType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataWeaponType_TypeID)
      throw new Exception("invalid userdata for TPSData.WeaponType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.WeaponType ,value=" + val.ToString());
  }

  public void PushTPSDataRogueRoomType(IntPtr L, RogueRoomType val)
  {
    if (this.TPSDataRogueRoomType_TypeID == -1)
    {
      this.TPSDataRogueRoomType_TypeID = this.getTypeId(L, typeof (RogueRoomType), out bool _);
      if (this.TPSDataRogueRoomType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (RogueRoomType));
        this.TPSDataRogueRoomType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataRogueRoomType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataRogueRoomType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.RogueRoomType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataRogueRoomType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out RogueRoomType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRogueRoomType_TypeID)
        throw new Exception("invalid userdata for TPSData.RogueRoomType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.RogueRoomType");
      val = (RogueRoomType) field;
    }
    else
      val = (RogueRoomType) this.objectCasters.GetCaster(typeof (RogueRoomType))(L, index, (object) null);
  }

  public void UpdateTPSDataRogueRoomType(IntPtr L, int index, RogueRoomType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRogueRoomType_TypeID)
      throw new Exception("invalid userdata for TPSData.RogueRoomType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.RogueRoomType ,value=" + val.ToString());
  }

  public void PushTPSDataSystemAttributeType(IntPtr L, SystemAttributeType val)
  {
    if (this.TPSDataSystemAttributeType_TypeID == -1)
    {
      this.TPSDataSystemAttributeType_TypeID = this.getTypeId(L, typeof (SystemAttributeType), out bool _);
      if (this.TPSDataSystemAttributeType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (SystemAttributeType));
        this.TPSDataSystemAttributeType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataSystemAttributeType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataSystemAttributeType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.SystemAttributeType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataSystemAttributeType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out SystemAttributeType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSystemAttributeType_TypeID)
        throw new Exception("invalid userdata for TPSData.SystemAttributeType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.SystemAttributeType");
      val = (SystemAttributeType) field;
    }
    else
      val = (SystemAttributeType) this.objectCasters.GetCaster(typeof (SystemAttributeType))(L, index, (object) null);
  }

  public void UpdateTPSDataSystemAttributeType(IntPtr L, int index, SystemAttributeType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSystemAttributeType_TypeID)
      throw new Exception("invalid userdata for TPSData.SystemAttributeType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.SystemAttributeType ,value=" + val.ToString());
  }

  public void PushTPSDataSystemAttributeFixType(IntPtr L, SystemAttributeFixType val)
  {
    if (this.TPSDataSystemAttributeFixType_TypeID == -1)
    {
      this.TPSDataSystemAttributeFixType_TypeID = this.getTypeId(L, typeof (SystemAttributeFixType), out bool _);
      if (this.TPSDataSystemAttributeFixType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (SystemAttributeFixType));
        this.TPSDataSystemAttributeFixType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataSystemAttributeFixType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataSystemAttributeFixType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.SystemAttributeFixType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataSystemAttributeFixType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out SystemAttributeFixType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSystemAttributeFixType_TypeID)
        throw new Exception("invalid userdata for TPSData.SystemAttributeFixType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.SystemAttributeFixType");
      val = (SystemAttributeFixType) field;
    }
    else
      val = (SystemAttributeFixType) this.objectCasters.GetCaster(typeof (SystemAttributeFixType))(L, index, (object) null);
  }

  public void UpdateTPSDataSystemAttributeFixType(IntPtr L, int index, SystemAttributeFixType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSystemAttributeFixType_TypeID)
      throw new Exception("invalid userdata for TPSData.SystemAttributeFixType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.SystemAttributeFixType ,value=" + val.ToString());
  }

  public void PushTPSDataQTEType(IntPtr L, QTEType val)
  {
    if (this.TPSDataQTEType_TypeID == -1)
    {
      this.TPSDataQTEType_TypeID = this.getTypeId(L, typeof (QTEType), out bool _);
      if (this.TPSDataQTEType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (QTEType));
        this.TPSDataQTEType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataQTEType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataQTEType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.QTEType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataQTEType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out QTEType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataQTEType_TypeID)
        throw new Exception("invalid userdata for TPSData.QTEType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.QTEType");
      val = (QTEType) field;
    }
    else
      val = (QTEType) this.objectCasters.GetCaster(typeof (QTEType))(L, index, (object) null);
  }

  public void UpdateTPSDataQTEType(IntPtr L, int index, QTEType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataQTEType_TypeID)
      throw new Exception("invalid userdata for TPSData.QTEType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.QTEType ,value=" + val.ToString());
  }

  public void PushTPSDataRoundType(IntPtr L, RoundType val)
  {
    if (this.TPSDataRoundType_TypeID == -1)
    {
      this.TPSDataRoundType_TypeID = this.getTypeId(L, typeof (RoundType), out bool _);
      if (this.TPSDataRoundType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (RoundType));
        this.TPSDataRoundType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataRoundType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataRoundType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.RoundType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataRoundType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out RoundType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRoundType_TypeID)
        throw new Exception("invalid userdata for TPSData.RoundType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.RoundType");
      val = (RoundType) field;
    }
    else
      val = (RoundType) this.objectCasters.GetCaster(typeof (RoundType))(L, index, (object) null);
  }

  public void UpdateTPSDataRoundType(IntPtr L, int index, RoundType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRoundType_TypeID)
      throw new Exception("invalid userdata for TPSData.RoundType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.RoundType ,value=" + val.ToString());
  }

  public void PushTPSDataGuildRoomType(IntPtr L, GuildRoomType val)
  {
    if (this.TPSDataGuildRoomType_TypeID == -1)
    {
      this.TPSDataGuildRoomType_TypeID = this.getTypeId(L, typeof (GuildRoomType), out bool _);
      if (this.TPSDataGuildRoomType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (GuildRoomType));
        this.TPSDataGuildRoomType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataGuildRoomType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataGuildRoomType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.GuildRoomType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataGuildRoomType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out GuildRoomType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataGuildRoomType_TypeID)
        throw new Exception("invalid userdata for TPSData.GuildRoomType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.GuildRoomType");
      val = (GuildRoomType) field;
    }
    else
      val = (GuildRoomType) this.objectCasters.GetCaster(typeof (GuildRoomType))(L, index, (object) null);
  }

  public void UpdateTPSDataGuildRoomType(IntPtr L, int index, GuildRoomType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataGuildRoomType_TypeID)
      throw new Exception("invalid userdata for TPSData.GuildRoomType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.GuildRoomType ,value=" + val.ToString());
  }

  public void PushTPSDataCustomizeType(IntPtr L, CustomizeType val)
  {
    if (this.TPSDataCustomizeType_TypeID == -1)
    {
      this.TPSDataCustomizeType_TypeID = this.getTypeId(L, typeof (CustomizeType), out bool _);
      if (this.TPSDataCustomizeType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (CustomizeType));
        this.TPSDataCustomizeType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataCustomizeType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataCustomizeType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.CustomizeType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataCustomizeType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out CustomizeType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataCustomizeType_TypeID)
        throw new Exception("invalid userdata for TPSData.CustomizeType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.CustomizeType");
      val = (CustomizeType) field;
    }
    else
      val = (CustomizeType) this.objectCasters.GetCaster(typeof (CustomizeType))(L, index, (object) null);
  }

  public void UpdateTPSDataCustomizeType(IntPtr L, int index, CustomizeType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataCustomizeType_TypeID)
      throw new Exception("invalid userdata for TPSData.CustomizeType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.CustomizeType ,value=" + val.ToString());
  }

  public void PushTPSDataDialogueAnimType(IntPtr L, DialogueAnimType val)
  {
    if (this.TPSDataDialogueAnimType_TypeID == -1)
    {
      this.TPSDataDialogueAnimType_TypeID = this.getTypeId(L, typeof (DialogueAnimType), out bool _);
      if (this.TPSDataDialogueAnimType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (DialogueAnimType));
        this.TPSDataDialogueAnimType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataDialogueAnimType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataDialogueAnimType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.DialogueAnimType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataDialogueAnimType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out DialogueAnimType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDialogueAnimType_TypeID)
        throw new Exception("invalid userdata for TPSData.DialogueAnimType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.DialogueAnimType");
      val = (DialogueAnimType) field;
    }
    else
      val = (DialogueAnimType) this.objectCasters.GetCaster(typeof (DialogueAnimType))(L, index, (object) null);
  }

  public void UpdateTPSDataDialogueAnimType(IntPtr L, int index, DialogueAnimType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDialogueAnimType_TypeID)
      throw new Exception("invalid userdata for TPSData.DialogueAnimType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.DialogueAnimType ,value=" + val.ToString());
  }

  public void PushTPSDataGuildMissionTag(IntPtr L, GuildMissionTag val)
  {
    if (this.TPSDataGuildMissionTag_TypeID == -1)
    {
      this.TPSDataGuildMissionTag_TypeID = this.getTypeId(L, typeof (GuildMissionTag), out bool _);
      if (this.TPSDataGuildMissionTag_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (GuildMissionTag));
        this.TPSDataGuildMissionTag_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataGuildMissionTag_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataGuildMissionTag_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.GuildMissionTag ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataGuildMissionTag_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out GuildMissionTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataGuildMissionTag_TypeID)
        throw new Exception("invalid userdata for TPSData.GuildMissionTag");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.GuildMissionTag");
      val = (GuildMissionTag) field;
    }
    else
      val = (GuildMissionTag) this.objectCasters.GetCaster(typeof (GuildMissionTag))(L, index, (object) null);
  }

  public void UpdateTPSDataGuildMissionTag(IntPtr L, int index, GuildMissionTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataGuildMissionTag_TypeID)
      throw new Exception("invalid userdata for TPSData.GuildMissionTag");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.GuildMissionTag ,value=" + val.ToString());
  }

  public void PushTPSDataPdaSystemBtnType(IntPtr L, PdaSystemBtnType val)
  {
    if (this.TPSDataPdaSystemBtnType_TypeID == -1)
    {
      this.TPSDataPdaSystemBtnType_TypeID = this.getTypeId(L, typeof (PdaSystemBtnType), out bool _);
      if (this.TPSDataPdaSystemBtnType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (PdaSystemBtnType));
        this.TPSDataPdaSystemBtnType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataPdaSystemBtnType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataPdaSystemBtnType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.PdaSystemBtnType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataPdaSystemBtnType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out PdaSystemBtnType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataPdaSystemBtnType_TypeID)
        throw new Exception("invalid userdata for TPSData.PdaSystemBtnType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.PdaSystemBtnType");
      val = (PdaSystemBtnType) field;
    }
    else
      val = (PdaSystemBtnType) this.objectCasters.GetCaster(typeof (PdaSystemBtnType))(L, index, (object) null);
  }

  public void UpdateTPSDataPdaSystemBtnType(IntPtr L, int index, PdaSystemBtnType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataPdaSystemBtnType_TypeID)
      throw new Exception("invalid userdata for TPSData.PdaSystemBtnType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.PdaSystemBtnType ,value=" + val.ToString());
  }

  public void PushTPSDataVoicePlayType(IntPtr L, VoicePlayType val)
  {
    if (this.TPSDataVoicePlayType_TypeID == -1)
    {
      this.TPSDataVoicePlayType_TypeID = this.getTypeId(L, typeof (VoicePlayType), out bool _);
      if (this.TPSDataVoicePlayType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (VoicePlayType));
        this.TPSDataVoicePlayType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataVoicePlayType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataVoicePlayType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.VoicePlayType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataVoicePlayType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out VoicePlayType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataVoicePlayType_TypeID)
        throw new Exception("invalid userdata for TPSData.VoicePlayType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.VoicePlayType");
      val = (VoicePlayType) field;
    }
    else
      val = (VoicePlayType) this.objectCasters.GetCaster(typeof (VoicePlayType))(L, index, (object) null);
  }

  public void UpdateTPSDataVoicePlayType(IntPtr L, int index, VoicePlayType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataVoicePlayType_TypeID)
      throw new Exception("invalid userdata for TPSData.VoicePlayType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.VoicePlayType ,value=" + val.ToString());
  }

  public void PushTPSDataGetShadowWayType(IntPtr L, GetShadowWayType val)
  {
    if (this.TPSDataGetShadowWayType_TypeID == -1)
    {
      this.TPSDataGetShadowWayType_TypeID = this.getTypeId(L, typeof (GetShadowWayType), out bool _);
      if (this.TPSDataGetShadowWayType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (GetShadowWayType));
        this.TPSDataGetShadowWayType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataGetShadowWayType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataGetShadowWayType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.GetShadowWayType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataGetShadowWayType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out GetShadowWayType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataGetShadowWayType_TypeID)
        throw new Exception("invalid userdata for TPSData.GetShadowWayType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.GetShadowWayType");
      val = (GetShadowWayType) field;
    }
    else
      val = (GetShadowWayType) this.objectCasters.GetCaster(typeof (GetShadowWayType))(L, index, (object) null);
  }

  public void UpdateTPSDataGetShadowWayType(IntPtr L, int index, GetShadowWayType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataGetShadowWayType_TypeID)
      throw new Exception("invalid userdata for TPSData.GetShadowWayType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.GetShadowWayType ,value=" + val.ToString());
  }

  public void PushTPSDataFurCategory(IntPtr L, FurCategory val)
  {
    if (this.TPSDataFurCategory_TypeID == -1)
    {
      this.TPSDataFurCategory_TypeID = this.getTypeId(L, typeof (FurCategory), out bool _);
      if (this.TPSDataFurCategory_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (FurCategory));
        this.TPSDataFurCategory_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataFurCategory_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataFurCategory_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.FurCategory ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataFurCategory_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out FurCategory val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataFurCategory_TypeID)
        throw new Exception("invalid userdata for TPSData.FurCategory");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.FurCategory");
      val = (FurCategory) field;
    }
    else
      val = (FurCategory) this.objectCasters.GetCaster(typeof (FurCategory))(L, index, (object) null);
  }

  public void UpdateTPSDataFurCategory(IntPtr L, int index, FurCategory val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataFurCategory_TypeID)
      throw new Exception("invalid userdata for TPSData.FurCategory");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.FurCategory ,value=" + val.ToString());
  }

  public void PushTPSDataFurSubCategory(IntPtr L, FurSubCategory val)
  {
    if (this.TPSDataFurSubCategory_TypeID == -1)
    {
      this.TPSDataFurSubCategory_TypeID = this.getTypeId(L, typeof (FurSubCategory), out bool _);
      if (this.TPSDataFurSubCategory_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (FurSubCategory));
        this.TPSDataFurSubCategory_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataFurSubCategory_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataFurSubCategory_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.FurSubCategory ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataFurSubCategory_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out FurSubCategory val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataFurSubCategory_TypeID)
        throw new Exception("invalid userdata for TPSData.FurSubCategory");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.FurSubCategory");
      val = (FurSubCategory) field;
    }
    else
      val = (FurSubCategory) this.objectCasters.GetCaster(typeof (FurSubCategory))(L, index, (object) null);
  }

  public void UpdateTPSDataFurSubCategory(IntPtr L, int index, FurSubCategory val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataFurSubCategory_TypeID)
      throw new Exception("invalid userdata for TPSData.FurSubCategory");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.FurSubCategory ,value=" + val.ToString());
  }

  public void PushTPSDataMapType(IntPtr L, MapType val)
  {
    if (this.TPSDataMapType_TypeID == -1)
    {
      this.TPSDataMapType_TypeID = this.getTypeId(L, typeof (MapType), out bool _);
      if (this.TPSDataMapType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (MapType));
        this.TPSDataMapType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataMapType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataMapType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.MapType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataMapType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out MapType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataMapType_TypeID)
        throw new Exception("invalid userdata for TPSData.MapType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.MapType");
      val = (MapType) field;
    }
    else
      val = (MapType) this.objectCasters.GetCaster(typeof (MapType))(L, index, (object) null);
  }

  public void UpdateTPSDataMapType(IntPtr L, int index, MapType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataMapType_TypeID)
      throw new Exception("invalid userdata for TPSData.MapType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.MapType ,value=" + val.ToString());
  }

  public void PushTPSDataCommonAccessoryPartType(IntPtr L, CommonAccessoryPartType val)
  {
    if (this.TPSDataCommonAccessoryPartType_TypeID == -1)
    {
      this.TPSDataCommonAccessoryPartType_TypeID = this.getTypeId(L, typeof (CommonAccessoryPartType), out bool _);
      if (this.TPSDataCommonAccessoryPartType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (CommonAccessoryPartType));
        this.TPSDataCommonAccessoryPartType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataCommonAccessoryPartType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataCommonAccessoryPartType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.CommonAccessoryPartType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataCommonAccessoryPartType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out CommonAccessoryPartType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataCommonAccessoryPartType_TypeID)
        throw new Exception("invalid userdata for TPSData.CommonAccessoryPartType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.CommonAccessoryPartType");
      val = (CommonAccessoryPartType) field;
    }
    else
      val = (CommonAccessoryPartType) this.objectCasters.GetCaster(typeof (CommonAccessoryPartType))(L, index, (object) null);
  }

  public void UpdateTPSDataCommonAccessoryPartType(
    IntPtr L,
    int index,
    CommonAccessoryPartType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataCommonAccessoryPartType_TypeID)
      throw new Exception("invalid userdata for TPSData.CommonAccessoryPartType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.CommonAccessoryPartType ,value=" + val.ToString());
  }

  public void PushTPSDataCommonAccessoryType(IntPtr L, CommonAccessoryType val)
  {
    if (this.TPSDataCommonAccessoryType_TypeID == -1)
    {
      this.TPSDataCommonAccessoryType_TypeID = this.getTypeId(L, typeof (CommonAccessoryType), out bool _);
      if (this.TPSDataCommonAccessoryType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (CommonAccessoryType));
        this.TPSDataCommonAccessoryType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataCommonAccessoryType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataCommonAccessoryType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.CommonAccessoryType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataCommonAccessoryType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out CommonAccessoryType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataCommonAccessoryType_TypeID)
        throw new Exception("invalid userdata for TPSData.CommonAccessoryType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.CommonAccessoryType");
      val = (CommonAccessoryType) field;
    }
    else
      val = (CommonAccessoryType) this.objectCasters.GetCaster(typeof (CommonAccessoryType))(L, index, (object) null);
  }

  public void UpdateTPSDataCommonAccessoryType(IntPtr L, int index, CommonAccessoryType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataCommonAccessoryType_TypeID)
      throw new Exception("invalid userdata for TPSData.CommonAccessoryType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.CommonAccessoryType ,value=" + val.ToString());
  }

  public void PushTPSDataExpressionType(IntPtr L, ExpressionType val)
  {
    if (this.TPSDataExpressionType_TypeID == -1)
    {
      this.TPSDataExpressionType_TypeID = this.getTypeId(L, typeof (ExpressionType), out bool _);
      if (this.TPSDataExpressionType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ExpressionType));
        this.TPSDataExpressionType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataExpressionType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataExpressionType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ExpressionType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataExpressionType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ExpressionType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataExpressionType_TypeID)
        throw new Exception("invalid userdata for TPSData.ExpressionType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ExpressionType");
      val = (ExpressionType) field;
    }
    else
      val = (ExpressionType) this.objectCasters.GetCaster(typeof (ExpressionType))(L, index, (object) null);
  }

  public void UpdateTPSDataExpressionType(IntPtr L, int index, ExpressionType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataExpressionType_TypeID)
      throw new Exception("invalid userdata for TPSData.ExpressionType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ExpressionType ,value=" + val.ToString());
  }

  public void PushTPSDataProductionTag(IntPtr L, ProductionTag val)
  {
    if (this.TPSDataProductionTag_TypeID == -1)
    {
      this.TPSDataProductionTag_TypeID = this.getTypeId(L, typeof (ProductionTag), out bool _);
      if (this.TPSDataProductionTag_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ProductionTag));
        this.TPSDataProductionTag_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataProductionTag_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataProductionTag_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ProductionTag ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataProductionTag_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ProductionTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataProductionTag_TypeID)
        throw new Exception("invalid userdata for TPSData.ProductionTag");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ProductionTag");
      val = (ProductionTag) field;
    }
    else
      val = (ProductionTag) this.objectCasters.GetCaster(typeof (ProductionTag))(L, index, (object) null);
  }

  public void UpdateTPSDataProductionTag(IntPtr L, int index, ProductionTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataProductionTag_TypeID)
      throw new Exception("invalid userdata for TPSData.ProductionTag");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ProductionTag ,value=" + val.ToString());
  }

  public void PushTPSDataRogueItemType(IntPtr L, RogueItemType val)
  {
    if (this.TPSDataRogueItemType_TypeID == -1)
    {
      this.TPSDataRogueItemType_TypeID = this.getTypeId(L, typeof (RogueItemType), out bool _);
      if (this.TPSDataRogueItemType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (RogueItemType));
        this.TPSDataRogueItemType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataRogueItemType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataRogueItemType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.RogueItemType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataRogueItemType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out RogueItemType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRogueItemType_TypeID)
        throw new Exception("invalid userdata for TPSData.RogueItemType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.RogueItemType");
      val = (RogueItemType) field;
    }
    else
      val = (RogueItemType) this.objectCasters.GetCaster(typeof (RogueItemType))(L, index, (object) null);
  }

  public void UpdateTPSDataRogueItemType(IntPtr L, int index, RogueItemType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRogueItemType_TypeID)
      throw new Exception("invalid userdata for TPSData.RogueItemType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.RogueItemType ,value=" + val.ToString());
  }

  public void PushTPSDataFactionType(IntPtr L, FactionType val)
  {
    if (this.TPSDataFactionType_TypeID == -1)
    {
      this.TPSDataFactionType_TypeID = this.getTypeId(L, typeof (FactionType), out bool _);
      if (this.TPSDataFactionType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (FactionType));
        this.TPSDataFactionType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataFactionType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataFactionType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.FactionType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataFactionType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out FactionType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataFactionType_TypeID)
        throw new Exception("invalid userdata for TPSData.FactionType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.FactionType");
      val = (FactionType) field;
    }
    else
      val = (FactionType) this.objectCasters.GetCaster(typeof (FactionType))(L, index, (object) null);
  }

  public void UpdateTPSDataFactionType(IntPtr L, int index, FactionType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataFactionType_TypeID)
      throw new Exception("invalid userdata for TPSData.FactionType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.FactionType ,value=" + val.ToString());
  }

  public void PushTPSDataSpawnerEvent(IntPtr L, SpawnerEvent val)
  {
    if (this.TPSDataSpawnerEvent_TypeID == -1)
    {
      this.TPSDataSpawnerEvent_TypeID = this.getTypeId(L, typeof (SpawnerEvent), out bool _);
      if (this.TPSDataSpawnerEvent_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (SpawnerEvent));
        this.TPSDataSpawnerEvent_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataSpawnerEvent_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataSpawnerEvent_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.SpawnerEvent ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataSpawnerEvent_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out SpawnerEvent val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSpawnerEvent_TypeID)
        throw new Exception("invalid userdata for TPSData.SpawnerEvent");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.SpawnerEvent");
      val = (SpawnerEvent) field;
    }
    else
      val = (SpawnerEvent) this.objectCasters.GetCaster(typeof (SpawnerEvent))(L, index, (object) null);
  }

  public void UpdateTPSDataSpawnerEvent(IntPtr L, int index, SpawnerEvent val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSpawnerEvent_TypeID)
      throw new Exception("invalid userdata for TPSData.SpawnerEvent");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.SpawnerEvent ,value=" + val.ToString());
  }

  public void PushTPSDataQuestionType(IntPtr L, QuestionType val)
  {
    if (this.TPSDataQuestionType_TypeID == -1)
    {
      this.TPSDataQuestionType_TypeID = this.getTypeId(L, typeof (QuestionType), out bool _);
      if (this.TPSDataQuestionType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (QuestionType));
        this.TPSDataQuestionType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataQuestionType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataQuestionType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.QuestionType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataQuestionType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out QuestionType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataQuestionType_TypeID)
        throw new Exception("invalid userdata for TPSData.QuestionType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.QuestionType");
      val = (QuestionType) field;
    }
    else
      val = (QuestionType) this.objectCasters.GetCaster(typeof (QuestionType))(L, index, (object) null);
  }

  public void UpdateTPSDataQuestionType(IntPtr L, int index, QuestionType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataQuestionType_TypeID)
      throw new Exception("invalid userdata for TPSData.QuestionType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.QuestionType ,value=" + val.ToString());
  }

  public void PushTPSDataDirectorType(IntPtr L, DirectorType val)
  {
    if (this.TPSDataDirectorType_TypeID == -1)
    {
      this.TPSDataDirectorType_TypeID = this.getTypeId(L, typeof (DirectorType), out bool _);
      if (this.TPSDataDirectorType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (DirectorType));
        this.TPSDataDirectorType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataDirectorType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataDirectorType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.DirectorType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataDirectorType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out DirectorType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDirectorType_TypeID)
        throw new Exception("invalid userdata for TPSData.DirectorType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.DirectorType");
      val = (DirectorType) field;
    }
    else
      val = (DirectorType) this.objectCasters.GetCaster(typeof (DirectorType))(L, index, (object) null);
  }

  public void UpdateTPSDataDirectorType(IntPtr L, int index, DirectorType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDirectorType_TypeID)
      throw new Exception("invalid userdata for TPSData.DirectorType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.DirectorType ,value=" + val.ToString());
  }

  public void PushTPSDataSkillIsFather(IntPtr L, SkillIsFather val)
  {
    if (this.TPSDataSkillIsFather_TypeID == -1)
    {
      this.TPSDataSkillIsFather_TypeID = this.getTypeId(L, typeof (SkillIsFather), out bool _);
      if (this.TPSDataSkillIsFather_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (SkillIsFather));
        this.TPSDataSkillIsFather_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataSkillIsFather_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataSkillIsFather_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.SkillIsFather ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataSkillIsFather_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out SkillIsFather val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSkillIsFather_TypeID)
        throw new Exception("invalid userdata for TPSData.SkillIsFather");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.SkillIsFather");
      val = (SkillIsFather) field;
    }
    else
      val = (SkillIsFather) this.objectCasters.GetCaster(typeof (SkillIsFather))(L, index, (object) null);
  }

  public void UpdateTPSDataSkillIsFather(IntPtr L, int index, SkillIsFather val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataSkillIsFather_TypeID)
      throw new Exception("invalid userdata for TPSData.SkillIsFather");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.SkillIsFather ,value=" + val.ToString());
  }

  public void PushTPSDataResearchTag(IntPtr L, ResearchTag val)
  {
    if (this.TPSDataResearchTag_TypeID == -1)
    {
      this.TPSDataResearchTag_TypeID = this.getTypeId(L, typeof (ResearchTag), out bool _);
      if (this.TPSDataResearchTag_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ResearchTag));
        this.TPSDataResearchTag_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataResearchTag_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataResearchTag_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ResearchTag ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataResearchTag_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ResearchTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataResearchTag_TypeID)
        throw new Exception("invalid userdata for TPSData.ResearchTag");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ResearchTag");
      val = (ResearchTag) field;
    }
    else
      val = (ResearchTag) this.objectCasters.GetCaster(typeof (ResearchTag))(L, index, (object) null);
  }

  public void UpdateTPSDataResearchTag(IntPtr L, int index, ResearchTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataResearchTag_TypeID)
      throw new Exception("invalid userdata for TPSData.ResearchTag");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ResearchTag ,value=" + val.ToString());
  }

  public void PushTPSDataDungeonAlternateType(IntPtr L, DungeonAlternateType val)
  {
    if (this.TPSDataDungeonAlternateType_TypeID == -1)
    {
      this.TPSDataDungeonAlternateType_TypeID = this.getTypeId(L, typeof (DungeonAlternateType), out bool _);
      if (this.TPSDataDungeonAlternateType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (DungeonAlternateType));
        this.TPSDataDungeonAlternateType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataDungeonAlternateType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataDungeonAlternateType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.DungeonAlternateType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataDungeonAlternateType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out DungeonAlternateType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDungeonAlternateType_TypeID)
        throw new Exception("invalid userdata for TPSData.DungeonAlternateType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.DungeonAlternateType");
      val = (DungeonAlternateType) field;
    }
    else
      val = (DungeonAlternateType) this.objectCasters.GetCaster(typeof (DungeonAlternateType))(L, index, (object) null);
  }

  public void UpdateTPSDataDungeonAlternateType(IntPtr L, int index, DungeonAlternateType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataDungeonAlternateType_TypeID)
      throw new Exception("invalid userdata for TPSData.DungeonAlternateType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.DungeonAlternateType ,value=" + val.ToString());
  }

  public void PushTPSDataRogueRoomFlag(IntPtr L, RogueRoomFlag val)
  {
    if (this.TPSDataRogueRoomFlag_TypeID == -1)
    {
      this.TPSDataRogueRoomFlag_TypeID = this.getTypeId(L, typeof (RogueRoomFlag), out bool _);
      if (this.TPSDataRogueRoomFlag_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (RogueRoomFlag));
        this.TPSDataRogueRoomFlag_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataRogueRoomFlag_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataRogueRoomFlag_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.RogueRoomFlag ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataRogueRoomFlag_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out RogueRoomFlag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRogueRoomFlag_TypeID)
        throw new Exception("invalid userdata for TPSData.RogueRoomFlag");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.RogueRoomFlag");
      val = (RogueRoomFlag) field;
    }
    else
      val = (RogueRoomFlag) this.objectCasters.GetCaster(typeof (RogueRoomFlag))(L, index, (object) null);
  }

  public void UpdateTPSDataRogueRoomFlag(IntPtr L, int index, RogueRoomFlag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRogueRoomFlag_TypeID)
      throw new Exception("invalid userdata for TPSData.RogueRoomFlag");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.RogueRoomFlag ,value=" + val.ToString());
  }

  public void PushTPSDataFurBelong(IntPtr L, FurBelong val)
  {
    if (this.TPSDataFurBelong_TypeID == -1)
    {
      this.TPSDataFurBelong_TypeID = this.getTypeId(L, typeof (FurBelong), out bool _);
      if (this.TPSDataFurBelong_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (FurBelong));
        this.TPSDataFurBelong_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataFurBelong_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataFurBelong_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.FurBelong ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataFurBelong_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out FurBelong val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataFurBelong_TypeID)
        throw new Exception("invalid userdata for TPSData.FurBelong");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.FurBelong");
      val = (FurBelong) field;
    }
    else
      val = (FurBelong) this.objectCasters.GetCaster(typeof (FurBelong))(L, index, (object) null);
  }

  public void UpdateTPSDataFurBelong(IntPtr L, int index, FurBelong val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataFurBelong_TypeID)
      throw new Exception("invalid userdata for TPSData.FurBelong");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.FurBelong ,value=" + val.ToString());
  }

  public void PushTPSDataPetPartType(IntPtr L, PetPartType val)
  {
    if (this.TPSDataPetPartType_TypeID == -1)
    {
      this.TPSDataPetPartType_TypeID = this.getTypeId(L, typeof (PetPartType), out bool _);
      if (this.TPSDataPetPartType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (PetPartType));
        this.TPSDataPetPartType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataPetPartType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataPetPartType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.PetPartType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataPetPartType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out PetPartType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataPetPartType_TypeID)
        throw new Exception("invalid userdata for TPSData.PetPartType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.PetPartType");
      val = (PetPartType) field;
    }
    else
      val = (PetPartType) this.objectCasters.GetCaster(typeof (PetPartType))(L, index, (object) null);
  }

  public void UpdateTPSDataPetPartType(IntPtr L, int index, PetPartType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataPetPartType_TypeID)
      throw new Exception("invalid userdata for TPSData.PetPartType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.PetPartType ,value=" + val.ToString());
  }

  public void PushTPSDataBehaviorType(IntPtr L, BehaviorType val)
  {
    if (this.TPSDataBehaviorType_TypeID == -1)
    {
      this.TPSDataBehaviorType_TypeID = this.getTypeId(L, typeof (BehaviorType), out bool _);
      if (this.TPSDataBehaviorType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (BehaviorType));
        this.TPSDataBehaviorType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataBehaviorType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataBehaviorType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.BehaviorType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataBehaviorType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out BehaviorType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBehaviorType_TypeID)
        throw new Exception("invalid userdata for TPSData.BehaviorType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.BehaviorType");
      val = (BehaviorType) field;
    }
    else
      val = (BehaviorType) this.objectCasters.GetCaster(typeof (BehaviorType))(L, index, (object) null);
  }

  public void UpdateTPSDataBehaviorType(IntPtr L, int index, BehaviorType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataBehaviorType_TypeID)
      throw new Exception("invalid userdata for TPSData.BehaviorType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.BehaviorType ,value=" + val.ToString());
  }

  public void PushTPSDataRGLCollectionType(IntPtr L, RGLCollectionType val)
  {
    if (this.TPSDataRGLCollectionType_TypeID == -1)
    {
      this.TPSDataRGLCollectionType_TypeID = this.getTypeId(L, typeof (RGLCollectionType), out bool _);
      if (this.TPSDataRGLCollectionType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (RGLCollectionType));
        this.TPSDataRGLCollectionType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataRGLCollectionType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataRGLCollectionType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.RGLCollectionType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataRGLCollectionType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out RGLCollectionType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRGLCollectionType_TypeID)
        throw new Exception("invalid userdata for TPSData.RGLCollectionType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.RGLCollectionType");
      val = (RGLCollectionType) field;
    }
    else
      val = (RGLCollectionType) this.objectCasters.GetCaster(typeof (RGLCollectionType))(L, index, (object) null);
  }

  public void UpdateTPSDataRGLCollectionType(IntPtr L, int index, RGLCollectionType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRGLCollectionType_TypeID)
      throw new Exception("invalid userdata for TPSData.RGLCollectionType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.RGLCollectionType ,value=" + val.ToString());
  }

  public void PushTPSDataRGLBehaviorLinkTag(IntPtr L, RGLBehaviorLinkTag val)
  {
    if (this.TPSDataRGLBehaviorLinkTag_TypeID == -1)
    {
      this.TPSDataRGLBehaviorLinkTag_TypeID = this.getTypeId(L, typeof (RGLBehaviorLinkTag), out bool _);
      if (this.TPSDataRGLBehaviorLinkTag_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (RGLBehaviorLinkTag));
        this.TPSDataRGLBehaviorLinkTag_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataRGLBehaviorLinkTag_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataRGLBehaviorLinkTag_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.RGLBehaviorLinkTag ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataRGLBehaviorLinkTag_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out RGLBehaviorLinkTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRGLBehaviorLinkTag_TypeID)
        throw new Exception("invalid userdata for TPSData.RGLBehaviorLinkTag");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.RGLBehaviorLinkTag");
      val = (RGLBehaviorLinkTag) field;
    }
    else
      val = (RGLBehaviorLinkTag) this.objectCasters.GetCaster(typeof (RGLBehaviorLinkTag))(L, index, (object) null);
  }

  public void UpdateTPSDataRGLBehaviorLinkTag(IntPtr L, int index, RGLBehaviorLinkTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataRGLBehaviorLinkTag_TypeID)
      throw new Exception("invalid userdata for TPSData.RGLBehaviorLinkTag");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.RGLBehaviorLinkTag ,value=" + val.ToString());
  }

  public void PushTPSDataProSuitSourceType(IntPtr L, ProSuitSourceType val)
  {
    if (this.TPSDataProSuitSourceType_TypeID == -1)
    {
      this.TPSDataProSuitSourceType_TypeID = this.getTypeId(L, typeof (ProSuitSourceType), out bool _);
      if (this.TPSDataProSuitSourceType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ProSuitSourceType));
        this.TPSDataProSuitSourceType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSDataProSuitSourceType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSDataProSuitSourceType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSData.ProSuitSourceType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSDataProSuitSourceType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ProSuitSourceType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataProSuitSourceType_TypeID)
        throw new Exception("invalid userdata for TPSData.ProSuitSourceType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSData.ProSuitSourceType");
      val = (ProSuitSourceType) field;
    }
    else
      val = (ProSuitSourceType) this.objectCasters.GetCaster(typeof (ProSuitSourceType))(L, index, (object) null);
  }

  public void UpdateTPSDataProSuitSourceType(IntPtr L, int index, ProSuitSourceType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSDataProSuitSourceType_TypeID)
      throw new Exception("invalid userdata for TPSData.ProSuitSourceType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSData.ProSuitSourceType ,value=" + val.ToString());
  }

  public void PushTPSLuaFrameworkGameSettingAttributeUIStyleEnum(IntPtr L, UIStyleEnum val)
  {
    if (this.TPSLuaFrameworkGameSettingAttributeUIStyleEnum_TypeID == -1)
    {
      this.TPSLuaFrameworkGameSettingAttributeUIStyleEnum_TypeID = this.getTypeId(L, typeof (UIStyleEnum), out bool _);
      if (this.TPSLuaFrameworkGameSettingAttributeUIStyleEnum_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (UIStyleEnum));
        this.TPSLuaFrameworkGameSettingAttributeUIStyleEnum_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSLuaFrameworkGameSettingAttributeUIStyleEnum_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSLuaFrameworkGameSettingAttributeUIStyleEnum_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPSLuaFramework.GameSettingAttribute.UIStyleEnum ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSLuaFrameworkGameSettingAttributeUIStyleEnum_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out UIStyleEnum val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaFrameworkGameSettingAttributeUIStyleEnum_TypeID)
        throw new Exception("invalid userdata for TPSLuaFramework.GameSettingAttribute.UIStyleEnum");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPSLuaFramework.GameSettingAttribute.UIStyleEnum");
      val = (UIStyleEnum) field;
    }
    else
      val = (UIStyleEnum) this.objectCasters.GetCaster(typeof (UIStyleEnum))(L, index, (object) null);
  }

  public void UpdateTPSLuaFrameworkGameSettingAttributeUIStyleEnum(
    IntPtr L,
    int index,
    UIStyleEnum val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaFrameworkGameSettingAttributeUIStyleEnum_TypeID)
      throw new Exception("invalid userdata for TPSLuaFramework.GameSettingAttribute.UIStyleEnum");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPSLuaFramework.GameSettingAttribute.UIStyleEnum ,value=" + val.ToString());
  }

  public void PushFrameRenderRenderStateType(IntPtr L, RenderStateType val)
  {
    if (this.FrameRenderRenderStateType_TypeID == -1)
    {
      this.FrameRenderRenderStateType_TypeID = this.getTypeId(L, typeof (RenderStateType), out bool _);
      if (this.FrameRenderRenderStateType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (RenderStateType));
        this.FrameRenderRenderStateType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.FrameRenderRenderStateType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.FrameRenderRenderStateType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for Frame.Render.RenderStateType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.FrameRenderRenderStateType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out RenderStateType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.FrameRenderRenderStateType_TypeID)
        throw new Exception("invalid userdata for Frame.Render.RenderStateType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for Frame.Render.RenderStateType");
      val = (RenderStateType) field;
    }
    else
      val = (RenderStateType) this.objectCasters.GetCaster(typeof (RenderStateType))(L, index, (object) null);
  }

  public void UpdateFrameRenderRenderStateType(IntPtr L, int index, RenderStateType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.FrameRenderRenderStateType_TypeID)
      throw new Exception("invalid userdata for Frame.Render.RenderStateType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for Frame.Render.RenderStateType ,value=" + val.ToString());
  }

  public void PushTPSNetNetRspType(IntPtr L, NetRspType val)
  {
    if (this.TPSNetNetRspType_TypeID == -1)
    {
      this.TPSNetNetRspType_TypeID = this.getTypeId(L, typeof (NetRspType), out bool _);
      if (this.TPSNetNetRspType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (NetRspType));
        this.TPSNetNetRspType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSNetNetRspType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSNetNetRspType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPS.Net.NetRspType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSNetNetRspType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out NetRspType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSNetNetRspType_TypeID)
        throw new Exception("invalid userdata for TPS.Net.NetRspType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPS.Net.NetRspType");
      val = (NetRspType) field;
    }
    else
      val = (NetRspType) this.objectCasters.GetCaster(typeof (NetRspType))(L, index, (object) null);
  }

  public void UpdateTPSNetNetRspType(IntPtr L, int index, NetRspType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSNetNetRspType_TypeID)
      throw new Exception("invalid userdata for TPS.Net.NetRspType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPS.Net.NetRspType ,value=" + val.ToString());
  }

  public void PushTPSNetNetworkState(IntPtr L, NetworkState val)
  {
    if (this.TPSNetNetworkState_TypeID == -1)
    {
      this.TPSNetNetworkState_TypeID = this.getTypeId(L, typeof (NetworkState), out bool _);
      if (this.TPSNetNetworkState_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (NetworkState));
        this.TPSNetNetworkState_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSNetNetworkState_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSNetNetworkState_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPS.Net.NetworkState ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSNetNetworkState_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out NetworkState val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSNetNetworkState_TypeID)
        throw new Exception("invalid userdata for TPS.Net.NetworkState");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPS.Net.NetworkState");
      val = (NetworkState) field;
    }
    else
      val = (NetworkState) this.objectCasters.GetCaster(typeof (NetworkState))(L, index, (object) null);
  }

  public void UpdateTPSNetNetworkState(IntPtr L, int index, NetworkState val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSNetNetworkState_TypeID)
      throw new Exception("invalid userdata for TPS.Net.NetworkState");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPS.Net.NetworkState ,value=" + val.ToString());
  }

  public void PushTPSLuaLuaDirty(IntPtr L, LuaDirty val)
  {
    if (this.TPSLuaLuaDirty_TypeID == -1)
    {
      this.TPSLuaLuaDirty_TypeID = this.getTypeId(L, typeof (LuaDirty), out bool _);
      if (this.TPSLuaLuaDirty_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (LuaDirty));
        this.TPSLuaLuaDirty_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSLuaLuaDirty_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSLuaLuaDirty_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPS.Lua.LuaDirty ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSLuaLuaDirty_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out LuaDirty val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaLuaDirty_TypeID)
        throw new Exception("invalid userdata for TPS.Lua.LuaDirty");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPS.Lua.LuaDirty");
      val = (LuaDirty) field;
    }
    else
      val = (LuaDirty) this.objectCasters.GetCaster(typeof (LuaDirty))(L, index, (object) null);
  }

  public void UpdateTPSLuaLuaDirty(IntPtr L, int index, LuaDirty val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaLuaDirty_TypeID)
      throw new Exception("invalid userdata for TPS.Lua.LuaDirty");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPS.Lua.LuaDirty ,value=" + val.ToString());
  }

  public void PushTPSLuaLuaBattleTargetEnum(IntPtr L, LuaBattleTargetEnum val)
  {
    if (this.TPSLuaLuaBattleTargetEnum_TypeID == -1)
    {
      this.TPSLuaLuaBattleTargetEnum_TypeID = this.getTypeId(L, typeof (LuaBattleTargetEnum), out bool _);
      if (this.TPSLuaLuaBattleTargetEnum_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (LuaBattleTargetEnum));
        this.TPSLuaLuaBattleTargetEnum_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSLuaLuaBattleTargetEnum_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSLuaLuaBattleTargetEnum_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPS.Lua.LuaBattleTargetEnum ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSLuaLuaBattleTargetEnum_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out LuaBattleTargetEnum val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaLuaBattleTargetEnum_TypeID)
        throw new Exception("invalid userdata for TPS.Lua.LuaBattleTargetEnum");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPS.Lua.LuaBattleTargetEnum");
      val = (LuaBattleTargetEnum) field;
    }
    else
      val = (LuaBattleTargetEnum) this.objectCasters.GetCaster(typeof (LuaBattleTargetEnum))(L, index, (object) null);
  }

  public void UpdateTPSLuaLuaBattleTargetEnum(IntPtr L, int index, LuaBattleTargetEnum val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaLuaBattleTargetEnum_TypeID)
      throw new Exception("invalid userdata for TPS.Lua.LuaBattleTargetEnum");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPS.Lua.LuaBattleTargetEnum ,value=" + val.ToString());
  }

  public void PushTPSLuaBuffFlagEnum(IntPtr L, BuffFlagEnum val)
  {
    if (this.TPSLuaBuffFlagEnum_TypeID == -1)
    {
      this.TPSLuaBuffFlagEnum_TypeID = this.getTypeId(L, typeof (BuffFlagEnum), out bool _);
      if (this.TPSLuaBuffFlagEnum_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (BuffFlagEnum));
        this.TPSLuaBuffFlagEnum_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSLuaBuffFlagEnum_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSLuaBuffFlagEnum_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPS.Lua.BuffFlagEnum ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSLuaBuffFlagEnum_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out BuffFlagEnum val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaBuffFlagEnum_TypeID)
        throw new Exception("invalid userdata for TPS.Lua.BuffFlagEnum");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPS.Lua.BuffFlagEnum");
      val = (BuffFlagEnum) field;
    }
    else
      val = (BuffFlagEnum) this.objectCasters.GetCaster(typeof (BuffFlagEnum))(L, index, (object) null);
  }

  public void UpdateTPSLuaBuffFlagEnum(IntPtr L, int index, BuffFlagEnum val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaBuffFlagEnum_TypeID)
      throw new Exception("invalid userdata for TPS.Lua.BuffFlagEnum");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPS.Lua.BuffFlagEnum ,value=" + val.ToString());
  }

  public void PushTPSLuaRelicShopEnum(IntPtr L, RelicShopEnum val)
  {
    if (this.TPSLuaRelicShopEnum_TypeID == -1)
    {
      this.TPSLuaRelicShopEnum_TypeID = this.getTypeId(L, typeof (RelicShopEnum), out bool _);
      if (this.TPSLuaRelicShopEnum_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (RelicShopEnum));
        this.TPSLuaRelicShopEnum_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSLuaRelicShopEnum_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSLuaRelicShopEnum_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPS.Lua.RelicShopEnum ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSLuaRelicShopEnum_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out RelicShopEnum val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaRelicShopEnum_TypeID)
        throw new Exception("invalid userdata for TPS.Lua.RelicShopEnum");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPS.Lua.RelicShopEnum");
      val = (RelicShopEnum) field;
    }
    else
      val = (RelicShopEnum) this.objectCasters.GetCaster(typeof (RelicShopEnum))(L, index, (object) null);
  }

  public void UpdateTPSLuaRelicShopEnum(IntPtr L, int index, RelicShopEnum val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaRelicShopEnum_TypeID)
      throw new Exception("invalid userdata for TPS.Lua.RelicShopEnum");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPS.Lua.RelicShopEnum ,value=" + val.ToString());
  }

  public void PushTPSLuaUseInterType(IntPtr L, UseInterType val)
  {
    if (this.TPSLuaUseInterType_TypeID == -1)
    {
      this.TPSLuaUseInterType_TypeID = this.getTypeId(L, typeof (UseInterType), out bool _);
      if (this.TPSLuaUseInterType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (UseInterType));
        this.TPSLuaUseInterType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSLuaUseInterType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSLuaUseInterType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPS.Lua.UseInterType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSLuaUseInterType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out UseInterType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaUseInterType_TypeID)
        throw new Exception("invalid userdata for TPS.Lua.UseInterType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPS.Lua.UseInterType");
      val = (UseInterType) field;
    }
    else
      val = (UseInterType) this.objectCasters.GetCaster(typeof (UseInterType))(L, index, (object) null);
  }

  public void UpdateTPSLuaUseInterType(IntPtr L, int index, UseInterType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaUseInterType_TypeID)
      throw new Exception("invalid userdata for TPS.Lua.UseInterType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPS.Lua.UseInterType ,value=" + val.ToString());
  }

  public void PushTPSLuaUIEvent(IntPtr L, UIEvent val)
  {
    if (this.TPSLuaUIEvent_TypeID == -1)
    {
      this.TPSLuaUIEvent_TypeID = this.getTypeId(L, typeof (UIEvent), out bool _);
      if (this.TPSLuaUIEvent_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (UIEvent));
        this.TPSLuaUIEvent_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSLuaUIEvent_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSLuaUIEvent_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPS.Lua.UIEvent ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSLuaUIEvent_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out UIEvent val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaUIEvent_TypeID)
        throw new Exception("invalid userdata for TPS.Lua.UIEvent");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPS.Lua.UIEvent");
      val = (UIEvent) field;
    }
    else
      val = (UIEvent) this.objectCasters.GetCaster(typeof (UIEvent))(L, index, (object) null);
  }

  public void UpdateTPSLuaUIEvent(IntPtr L, int index, UIEvent val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaUIEvent_TypeID)
      throw new Exception("invalid userdata for TPS.Lua.UIEvent");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPS.Lua.UIEvent ,value=" + val.ToString());
  }

  public void PushTPSLuaLayerType(IntPtr L, LayerType val)
  {
    if (this.TPSLuaLayerType_TypeID == -1)
    {
      this.TPSLuaLayerType_TypeID = this.getTypeId(L, typeof (LayerType), out bool _);
      if (this.TPSLuaLayerType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (LayerType));
        this.TPSLuaLayerType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSLuaLayerType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSLuaLayerType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPS.Lua.LayerType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSLuaLayerType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out LayerType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaLayerType_TypeID)
        throw new Exception("invalid userdata for TPS.Lua.LayerType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPS.Lua.LayerType");
      val = (LayerType) field;
    }
    else
      val = (LayerType) this.objectCasters.GetCaster(typeof (LayerType))(L, index, (object) null);
  }

  public void UpdateTPSLuaLayerType(IntPtr L, int index, LayerType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSLuaLayerType_TypeID)
      throw new Exception("invalid userdata for TPS.Lua.LayerType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPS.Lua.LayerType ,value=" + val.ToString());
  }

  public void PushTPSRunTimeAttributeStateType(IntPtr L, AttributeStateType val)
  {
    if (this.TPSRunTimeAttributeStateType_TypeID == -1)
    {
      this.TPSRunTimeAttributeStateType_TypeID = this.getTypeId(L, typeof (AttributeStateType), out bool _);
      if (this.TPSRunTimeAttributeStateType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (AttributeStateType));
        this.TPSRunTimeAttributeStateType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSRunTimeAttributeStateType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSRunTimeAttributeStateType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPS.RunTime.AttributeStateType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSRunTimeAttributeStateType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out AttributeStateType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSRunTimeAttributeStateType_TypeID)
        throw new Exception("invalid userdata for TPS.RunTime.AttributeStateType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPS.RunTime.AttributeStateType");
      val = (AttributeStateType) field;
    }
    else
      val = (AttributeStateType) this.objectCasters.GetCaster(typeof (AttributeStateType))(L, index, (object) null);
  }

  public void UpdateTPSRunTimeAttributeStateType(IntPtr L, int index, AttributeStateType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSRunTimeAttributeStateType_TypeID)
      throw new Exception("invalid userdata for TPS.RunTime.AttributeStateType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPS.RunTime.AttributeStateType ,value=" + val.ToString());
  }

  public void PushTPSRunTimeFireType(IntPtr L, FireType val)
  {
    if (this.TPSRunTimeFireType_TypeID == -1)
    {
      this.TPSRunTimeFireType_TypeID = this.getTypeId(L, typeof (FireType), out bool _);
      if (this.TPSRunTimeFireType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (FireType));
        this.TPSRunTimeFireType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSRunTimeFireType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSRunTimeFireType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPS.RunTime.FireType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSRunTimeFireType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out FireType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSRunTimeFireType_TypeID)
        throw new Exception("invalid userdata for TPS.RunTime.FireType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPS.RunTime.FireType");
      val = (FireType) field;
    }
    else
      val = (FireType) this.objectCasters.GetCaster(typeof (FireType))(L, index, (object) null);
  }

  public void UpdateTPSRunTimeFireType(IntPtr L, int index, FireType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSRunTimeFireType_TypeID)
      throw new Exception("invalid userdata for TPS.RunTime.FireType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPS.RunTime.FireType ,value=" + val.ToString());
  }

  public void PushTPSRunTimeAccessoryType(IntPtr L, AccessoryType val)
  {
    if (this.TPSRunTimeAccessoryType_TypeID == -1)
    {
      this.TPSRunTimeAccessoryType_TypeID = this.getTypeId(L, typeof (AccessoryType), out bool _);
      if (this.TPSRunTimeAccessoryType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (AccessoryType));
        this.TPSRunTimeAccessoryType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSRunTimeAccessoryType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSRunTimeAccessoryType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPS.RunTime.AccessoryType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSRunTimeAccessoryType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out AccessoryType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSRunTimeAccessoryType_TypeID)
        throw new Exception("invalid userdata for TPS.RunTime.AccessoryType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPS.RunTime.AccessoryType");
      val = (AccessoryType) field;
    }
    else
      val = (AccessoryType) this.objectCasters.GetCaster(typeof (AccessoryType))(L, index, (object) null);
  }

  public void UpdateTPSRunTimeAccessoryType(IntPtr L, int index, AccessoryType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSRunTimeAccessoryType_TypeID)
      throw new Exception("invalid userdata for TPS.RunTime.AccessoryType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPS.RunTime.AccessoryType ,value=" + val.ToString());
  }

  public void PushTPSRunTimeGameEventDamageSizeType(IntPtr L, DamageSizeType val)
  {
    if (this.TPSRunTimeGameEventDamageSizeType_TypeID == -1)
    {
      this.TPSRunTimeGameEventDamageSizeType_TypeID = this.getTypeId(L, typeof (DamageSizeType), out bool _);
      if (this.TPSRunTimeGameEventDamageSizeType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (DamageSizeType));
        this.TPSRunTimeGameEventDamageSizeType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSRunTimeGameEventDamageSizeType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSRunTimeGameEventDamageSizeType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPS.RunTime.GameEvent.DamageSizeType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSRunTimeGameEventDamageSizeType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out DamageSizeType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSRunTimeGameEventDamageSizeType_TypeID)
        throw new Exception("invalid userdata for TPS.RunTime.GameEvent.DamageSizeType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPS.RunTime.GameEvent.DamageSizeType");
      val = (DamageSizeType) field;
    }
    else
      val = (DamageSizeType) this.objectCasters.GetCaster(typeof (DamageSizeType))(L, index, (object) null);
  }

  public void UpdateTPSRunTimeGameEventDamageSizeType(IntPtr L, int index, DamageSizeType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSRunTimeGameEventDamageSizeType_TypeID)
      throw new Exception("invalid userdata for TPS.RunTime.GameEvent.DamageSizeType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPS.RunTime.GameEvent.DamageSizeType ,value=" + val.ToString());
  }

  public void PushTPSRunTimeGameEventDamageTextMergeType(IntPtr L, DamageTextMergeType val)
  {
    if (this.TPSRunTimeGameEventDamageTextMergeType_TypeID == -1)
    {
      this.TPSRunTimeGameEventDamageTextMergeType_TypeID = this.getTypeId(L, typeof (DamageTextMergeType), out bool _);
      if (this.TPSRunTimeGameEventDamageTextMergeType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (DamageTextMergeType));
        this.TPSRunTimeGameEventDamageTextMergeType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSRunTimeGameEventDamageTextMergeType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSRunTimeGameEventDamageTextMergeType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPS.RunTime.GameEvent.DamageTextMergeType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSRunTimeGameEventDamageTextMergeType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out DamageTextMergeType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSRunTimeGameEventDamageTextMergeType_TypeID)
        throw new Exception("invalid userdata for TPS.RunTime.GameEvent.DamageTextMergeType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPS.RunTime.GameEvent.DamageTextMergeType");
      val = (DamageTextMergeType) field;
    }
    else
      val = (DamageTextMergeType) this.objectCasters.GetCaster(typeof (DamageTextMergeType))(L, index, (object) null);
  }

  public void UpdateTPSRunTimeGameEventDamageTextMergeType(
    IntPtr L,
    int index,
    DamageTextMergeType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSRunTimeGameEventDamageTextMergeType_TypeID)
      throw new Exception("invalid userdata for TPS.RunTime.GameEvent.DamageTextMergeType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPS.RunTime.GameEvent.DamageTextMergeType ,value=" + val.ToString());
  }

  public void PushTPSRunTimeGameEventGameSettingTag(IntPtr L, GameSettingTag val)
  {
    if (this.TPSRunTimeGameEventGameSettingTag_TypeID == -1)
    {
      this.TPSRunTimeGameEventGameSettingTag_TypeID = this.getTypeId(L, typeof (GameSettingTag), out bool _);
      if (this.TPSRunTimeGameEventGameSettingTag_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (GameSettingTag));
        this.TPSRunTimeGameEventGameSettingTag_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSRunTimeGameEventGameSettingTag_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSRunTimeGameEventGameSettingTag_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPS.RunTime.GameEvent.GameSettingTag ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSRunTimeGameEventGameSettingTag_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out GameSettingTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSRunTimeGameEventGameSettingTag_TypeID)
        throw new Exception("invalid userdata for TPS.RunTime.GameEvent.GameSettingTag");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPS.RunTime.GameEvent.GameSettingTag");
      val = (GameSettingTag) field;
    }
    else
      val = (GameSettingTag) this.objectCasters.GetCaster(typeof (GameSettingTag))(L, index, (object) null);
  }

  public void UpdateTPSRunTimeGameEventGameSettingTag(IntPtr L, int index, GameSettingTag val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSRunTimeGameEventGameSettingTag_TypeID)
      throw new Exception("invalid userdata for TPS.RunTime.GameEvent.GameSettingTag");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPS.RunTime.GameEvent.GameSettingTag ,value=" + val.ToString());
  }

  public void PushTPSRunTimeGameEventAspectRatioType(IntPtr L, AspectRatioType val)
  {
    if (this.TPSRunTimeGameEventAspectRatioType_TypeID == -1)
    {
      this.TPSRunTimeGameEventAspectRatioType_TypeID = this.getTypeId(L, typeof (AspectRatioType), out bool _);
      if (this.TPSRunTimeGameEventAspectRatioType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (AspectRatioType));
        this.TPSRunTimeGameEventAspectRatioType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSRunTimeGameEventAspectRatioType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSRunTimeGameEventAspectRatioType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPS.RunTime.GameEvent.AspectRatioType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSRunTimeGameEventAspectRatioType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out AspectRatioType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSRunTimeGameEventAspectRatioType_TypeID)
        throw new Exception("invalid userdata for TPS.RunTime.GameEvent.AspectRatioType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPS.RunTime.GameEvent.AspectRatioType");
      val = (AspectRatioType) field;
    }
    else
      val = (AspectRatioType) this.objectCasters.GetCaster(typeof (AspectRatioType))(L, index, (object) null);
  }

  public void UpdateTPSRunTimeGameEventAspectRatioType(IntPtr L, int index, AspectRatioType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSRunTimeGameEventAspectRatioType_TypeID)
      throw new Exception("invalid userdata for TPS.RunTime.GameEvent.AspectRatioType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPS.RunTime.GameEvent.AspectRatioType ,value=" + val.ToString());
  }

  public void PushTPSRunTimeGameEventGlobalSensitiveType(IntPtr L, GlobalSensitiveType val)
  {
    if (this.TPSRunTimeGameEventGlobalSensitiveType_TypeID == -1)
    {
      this.TPSRunTimeGameEventGlobalSensitiveType_TypeID = this.getTypeId(L, typeof (GlobalSensitiveType), out bool _);
      if (this.TPSRunTimeGameEventGlobalSensitiveType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (GlobalSensitiveType));
        this.TPSRunTimeGameEventGlobalSensitiveType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSRunTimeGameEventGlobalSensitiveType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSRunTimeGameEventGlobalSensitiveType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPS.RunTime.GameEvent.GlobalSensitiveType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSRunTimeGameEventGlobalSensitiveType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out GlobalSensitiveType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSRunTimeGameEventGlobalSensitiveType_TypeID)
        throw new Exception("invalid userdata for TPS.RunTime.GameEvent.GlobalSensitiveType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPS.RunTime.GameEvent.GlobalSensitiveType");
      val = (GlobalSensitiveType) field;
    }
    else
      val = (GlobalSensitiveType) this.objectCasters.GetCaster(typeof (GlobalSensitiveType))(L, index, (object) null);
  }

  public void UpdateTPSRunTimeGameEventGlobalSensitiveType(
    IntPtr L,
    int index,
    GlobalSensitiveType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSRunTimeGameEventGlobalSensitiveType_TypeID)
      throw new Exception("invalid userdata for TPS.RunTime.GameEvent.GlobalSensitiveType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPS.RunTime.GameEvent.GlobalSensitiveType ,value=" + val.ToString());
  }

  public void PushTPSRunTimeQuestStageType(IntPtr L, StageType val)
  {
    if (this.TPSRunTimeQuestStageType_TypeID == -1)
    {
      this.TPSRunTimeQuestStageType_TypeID = this.getTypeId(L, typeof (StageType), out bool _);
      if (this.TPSRunTimeQuestStageType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (StageType));
        this.TPSRunTimeQuestStageType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSRunTimeQuestStageType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSRunTimeQuestStageType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPS.RunTime.Quest.StageType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSRunTimeQuestStageType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out StageType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSRunTimeQuestStageType_TypeID)
        throw new Exception("invalid userdata for TPS.RunTime.Quest.StageType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPS.RunTime.Quest.StageType");
      val = (StageType) field;
    }
    else
      val = (StageType) this.objectCasters.GetCaster(typeof (StageType))(L, index, (object) null);
  }

  public void UpdateTPSRunTimeQuestStageType(IntPtr L, int index, StageType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSRunTimeQuestStageType_TypeID)
      throw new Exception("invalid userdata for TPS.RunTime.Quest.StageType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPS.RunTime.Quest.StageType ,value=" + val.ToString());
  }

  public void PushTPSRunTimeAttributesFriendCampUnitType(IntPtr L, FriendCampUnitType val)
  {
    if (this.TPSRunTimeAttributesFriendCampUnitType_TypeID == -1)
    {
      this.TPSRunTimeAttributesFriendCampUnitType_TypeID = this.getTypeId(L, typeof (FriendCampUnitType), out bool _);
      if (this.TPSRunTimeAttributesFriendCampUnitType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (FriendCampUnitType));
        this.TPSRunTimeAttributesFriendCampUnitType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSRunTimeAttributesFriendCampUnitType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSRunTimeAttributesFriendCampUnitType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPS.RunTime.Attributes.FriendCampUnitType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSRunTimeAttributesFriendCampUnitType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out FriendCampUnitType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSRunTimeAttributesFriendCampUnitType_TypeID)
        throw new Exception("invalid userdata for TPS.RunTime.Attributes.FriendCampUnitType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPS.RunTime.Attributes.FriendCampUnitType");
      val = (FriendCampUnitType) field;
    }
    else
      val = (FriendCampUnitType) this.objectCasters.GetCaster(typeof (FriendCampUnitType))(L, index, (object) null);
  }

  public void UpdateTPSRunTimeAttributesFriendCampUnitType(
    IntPtr L,
    int index,
    FriendCampUnitType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSRunTimeAttributesFriendCampUnitType_TypeID)
      throw new Exception("invalid userdata for TPS.RunTime.Attributes.FriendCampUnitType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPS.RunTime.Attributes.FriendCampUnitType ,value=" + val.ToString());
  }

  public void PushTPSRunTimeBattleCalculateOperateType(IntPtr L, CalculateOperateType val)
  {
    if (this.TPSRunTimeBattleCalculateOperateType_TypeID == -1)
    {
      this.TPSRunTimeBattleCalculateOperateType_TypeID = this.getTypeId(L, typeof (CalculateOperateType), out bool _);
      if (this.TPSRunTimeBattleCalculateOperateType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (CalculateOperateType));
        this.TPSRunTimeBattleCalculateOperateType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSRunTimeBattleCalculateOperateType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSRunTimeBattleCalculateOperateType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPS.RunTime.Battle.CalculateOperateType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSRunTimeBattleCalculateOperateType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out CalculateOperateType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSRunTimeBattleCalculateOperateType_TypeID)
        throw new Exception("invalid userdata for TPS.RunTime.Battle.CalculateOperateType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPS.RunTime.Battle.CalculateOperateType");
      val = (CalculateOperateType) field;
    }
    else
      val = (CalculateOperateType) this.objectCasters.GetCaster(typeof (CalculateOperateType))(L, index, (object) null);
  }

  public void UpdateTPSRunTimeBattleCalculateOperateType(
    IntPtr L,
    int index,
    CalculateOperateType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSRunTimeBattleCalculateOperateType_TypeID)
      throw new Exception("invalid userdata for TPS.RunTime.Battle.CalculateOperateType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPS.RunTime.Battle.CalculateOperateType ,value=" + val.ToString());
  }

  public void PushTPSRunTimeBattleExpType(IntPtr L, ExpType val)
  {
    if (this.TPSRunTimeBattleExpType_TypeID == -1)
    {
      this.TPSRunTimeBattleExpType_TypeID = this.getTypeId(L, typeof (ExpType), out bool _);
      if (this.TPSRunTimeBattleExpType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ExpType));
        this.TPSRunTimeBattleExpType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TPSRunTimeBattleExpType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TPSRunTimeBattleExpType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for TPS.RunTime.Battle.ExpType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TPSRunTimeBattleExpType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ExpType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSRunTimeBattleExpType_TypeID)
        throw new Exception("invalid userdata for TPS.RunTime.Battle.ExpType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for TPS.RunTime.Battle.ExpType");
      val = (ExpType) field;
    }
    else
      val = (ExpType) this.objectCasters.GetCaster(typeof (ExpType))(L, index, (object) null);
  }

  public void UpdateTPSRunTimeBattleExpType(IntPtr L, int index, ExpType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TPSRunTimeBattleExpType_TypeID)
      throw new Exception("invalid userdata for TPS.RunTime.Battle.ExpType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for TPS.RunTime.Battle.ExpType ,value=" + val.ToString());
  }

  public void PushTutorialDerivedClassTestEnumInner(IntPtr L, DerivedClass.TestEnumInner val)
  {
    if (this.TutorialDerivedClassTestEnumInner_TypeID == -1)
    {
      this.TutorialDerivedClassTestEnumInner_TypeID = this.getTypeId(L, typeof (DerivedClass.TestEnumInner), out bool _);
      if (this.TutorialDerivedClassTestEnumInner_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (DerivedClass.TestEnumInner));
        this.TutorialDerivedClassTestEnumInner_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.TutorialDerivedClassTestEnumInner_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.TutorialDerivedClassTestEnumInner_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for Tutorial.DerivedClass.TestEnumInner ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.TutorialDerivedClassTestEnumInner_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out DerivedClass.TestEnumInner val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TutorialDerivedClassTestEnumInner_TypeID)
        throw new Exception("invalid userdata for Tutorial.DerivedClass.TestEnumInner");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for Tutorial.DerivedClass.TestEnumInner");
      val = (DerivedClass.TestEnumInner) field;
    }
    else
      val = (DerivedClass.TestEnumInner) this.objectCasters.GetCaster(typeof (DerivedClass.TestEnumInner))(L, index, (object) null);
  }

  public void UpdateTutorialDerivedClassTestEnumInner(
    IntPtr L,
    int index,
    DerivedClass.TestEnumInner val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.TutorialDerivedClassTestEnumInner_TypeID)
      throw new Exception("invalid userdata for Tutorial.DerivedClass.TestEnumInner");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for Tutorial.DerivedClass.TestEnumInner ,value=" + val.ToString());
  }

  public void PushDGTweeningAutoPlay(IntPtr L, AutoPlay val)
  {
    if (this.DGTweeningAutoPlay_TypeID == -1)
    {
      this.DGTweeningAutoPlay_TypeID = this.getTypeId(L, typeof (AutoPlay), out bool _);
      if (this.DGTweeningAutoPlay_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (AutoPlay));
        this.DGTweeningAutoPlay_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.DGTweeningAutoPlay_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.DGTweeningAutoPlay_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for DG.Tweening.AutoPlay ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.DGTweeningAutoPlay_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out AutoPlay val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.DGTweeningAutoPlay_TypeID)
        throw new Exception("invalid userdata for DG.Tweening.AutoPlay");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for DG.Tweening.AutoPlay");
      val = (AutoPlay) field;
    }
    else
      val = (AutoPlay) this.objectCasters.GetCaster(typeof (AutoPlay))(L, index, (object) null);
  }

  public void UpdateDGTweeningAutoPlay(IntPtr L, int index, AutoPlay val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.DGTweeningAutoPlay_TypeID)
      throw new Exception("invalid userdata for DG.Tweening.AutoPlay");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for DG.Tweening.AutoPlay ,value=" + val.ToString());
  }

  public void PushDGTweeningAxisConstraint(IntPtr L, AxisConstraint val)
  {
    if (this.DGTweeningAxisConstraint_TypeID == -1)
    {
      this.DGTweeningAxisConstraint_TypeID = this.getTypeId(L, typeof (AxisConstraint), out bool _);
      if (this.DGTweeningAxisConstraint_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (AxisConstraint));
        this.DGTweeningAxisConstraint_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.DGTweeningAxisConstraint_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.DGTweeningAxisConstraint_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for DG.Tweening.AxisConstraint ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.DGTweeningAxisConstraint_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out AxisConstraint val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.DGTweeningAxisConstraint_TypeID)
        throw new Exception("invalid userdata for DG.Tweening.AxisConstraint");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for DG.Tweening.AxisConstraint");
      val = (AxisConstraint) field;
    }
    else
      val = (AxisConstraint) this.objectCasters.GetCaster(typeof (AxisConstraint))(L, index, (object) null);
  }

  public void UpdateDGTweeningAxisConstraint(IntPtr L, int index, AxisConstraint val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.DGTweeningAxisConstraint_TypeID)
      throw new Exception("invalid userdata for DG.Tweening.AxisConstraint");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for DG.Tweening.AxisConstraint ,value=" + val.ToString());
  }

  public void PushDGTweeningEase(IntPtr L, Ease val)
  {
    if (this.DGTweeningEase_TypeID == -1)
    {
      this.DGTweeningEase_TypeID = this.getTypeId(L, typeof (Ease), out bool _);
      if (this.DGTweeningEase_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (Ease));
        this.DGTweeningEase_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.DGTweeningEase_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.DGTweeningEase_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for DG.Tweening.Ease ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.DGTweeningEase_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out Ease val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.DGTweeningEase_TypeID)
        throw new Exception("invalid userdata for DG.Tweening.Ease");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for DG.Tweening.Ease");
      val = (Ease) field;
    }
    else
      val = (Ease) this.objectCasters.GetCaster(typeof (Ease))(L, index, (object) null);
  }

  public void UpdateDGTweeningEase(IntPtr L, int index, Ease val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.DGTweeningEase_TypeID)
      throw new Exception("invalid userdata for DG.Tweening.Ease");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for DG.Tweening.Ease ,value=" + val.ToString());
  }

  public void PushDGTweeningLogBehaviour(IntPtr L, LogBehaviour val)
  {
    if (this.DGTweeningLogBehaviour_TypeID == -1)
    {
      this.DGTweeningLogBehaviour_TypeID = this.getTypeId(L, typeof (LogBehaviour), out bool _);
      if (this.DGTweeningLogBehaviour_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (LogBehaviour));
        this.DGTweeningLogBehaviour_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.DGTweeningLogBehaviour_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.DGTweeningLogBehaviour_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for DG.Tweening.LogBehaviour ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.DGTweeningLogBehaviour_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out LogBehaviour val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.DGTweeningLogBehaviour_TypeID)
        throw new Exception("invalid userdata for DG.Tweening.LogBehaviour");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for DG.Tweening.LogBehaviour");
      val = (LogBehaviour) field;
    }
    else
      val = (LogBehaviour) this.objectCasters.GetCaster(typeof (LogBehaviour))(L, index, (object) null);
  }

  public void UpdateDGTweeningLogBehaviour(IntPtr L, int index, LogBehaviour val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.DGTweeningLogBehaviour_TypeID)
      throw new Exception("invalid userdata for DG.Tweening.LogBehaviour");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for DG.Tweening.LogBehaviour ,value=" + val.ToString());
  }

  public void PushDGTweeningLoopType(IntPtr L, LoopType val)
  {
    if (this.DGTweeningLoopType_TypeID == -1)
    {
      this.DGTweeningLoopType_TypeID = this.getTypeId(L, typeof (LoopType), out bool _);
      if (this.DGTweeningLoopType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (LoopType));
        this.DGTweeningLoopType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.DGTweeningLoopType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.DGTweeningLoopType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for DG.Tweening.LoopType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.DGTweeningLoopType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out LoopType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.DGTweeningLoopType_TypeID)
        throw new Exception("invalid userdata for DG.Tweening.LoopType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for DG.Tweening.LoopType");
      val = (LoopType) field;
    }
    else
      val = (LoopType) this.objectCasters.GetCaster(typeof (LoopType))(L, index, (object) null);
  }

  public void UpdateDGTweeningLoopType(IntPtr L, int index, LoopType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.DGTweeningLoopType_TypeID)
      throw new Exception("invalid userdata for DG.Tweening.LoopType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for DG.Tweening.LoopType ,value=" + val.ToString());
  }

  public void PushDGTweeningPathMode(IntPtr L, PathMode val)
  {
    if (this.DGTweeningPathMode_TypeID == -1)
    {
      this.DGTweeningPathMode_TypeID = this.getTypeId(L, typeof (PathMode), out bool _);
      if (this.DGTweeningPathMode_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (PathMode));
        this.DGTweeningPathMode_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.DGTweeningPathMode_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.DGTweeningPathMode_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for DG.Tweening.PathMode ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.DGTweeningPathMode_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out PathMode val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.DGTweeningPathMode_TypeID)
        throw new Exception("invalid userdata for DG.Tweening.PathMode");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for DG.Tweening.PathMode");
      val = (PathMode) field;
    }
    else
      val = (PathMode) this.objectCasters.GetCaster(typeof (PathMode))(L, index, (object) null);
  }

  public void UpdateDGTweeningPathMode(IntPtr L, int index, PathMode val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.DGTweeningPathMode_TypeID)
      throw new Exception("invalid userdata for DG.Tweening.PathMode");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for DG.Tweening.PathMode ,value=" + val.ToString());
  }

  public void PushDGTweeningPathType(IntPtr L, DG.Tweening.PathType val)
  {
    if (this.DGTweeningPathType_TypeID == -1)
    {
      this.DGTweeningPathType_TypeID = this.getTypeId(L, typeof (DG.Tweening.PathType), out bool _);
      if (this.DGTweeningPathType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (DG.Tweening.PathType));
        this.DGTweeningPathType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.DGTweeningPathType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.DGTweeningPathType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for DG.Tweening.PathType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.DGTweeningPathType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out DG.Tweening.PathType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.DGTweeningPathType_TypeID)
        throw new Exception("invalid userdata for DG.Tweening.PathType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for DG.Tweening.PathType");
      val = (DG.Tweening.PathType) field;
    }
    else
      val = (DG.Tweening.PathType) this.objectCasters.GetCaster(typeof (DG.Tweening.PathType))(L, index, (object) null);
  }

  public void UpdateDGTweeningPathType(IntPtr L, int index, DG.Tweening.PathType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.DGTweeningPathType_TypeID)
      throw new Exception("invalid userdata for DG.Tweening.PathType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for DG.Tweening.PathType ,value=" + val.ToString());
  }

  public void PushDGTweeningRotateMode(IntPtr L, RotateMode val)
  {
    if (this.DGTweeningRotateMode_TypeID == -1)
    {
      this.DGTweeningRotateMode_TypeID = this.getTypeId(L, typeof (RotateMode), out bool _);
      if (this.DGTweeningRotateMode_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (RotateMode));
        this.DGTweeningRotateMode_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.DGTweeningRotateMode_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.DGTweeningRotateMode_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for DG.Tweening.RotateMode ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.DGTweeningRotateMode_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out RotateMode val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.DGTweeningRotateMode_TypeID)
        throw new Exception("invalid userdata for DG.Tweening.RotateMode");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for DG.Tweening.RotateMode");
      val = (RotateMode) field;
    }
    else
      val = (RotateMode) this.objectCasters.GetCaster(typeof (RotateMode))(L, index, (object) null);
  }

  public void UpdateDGTweeningRotateMode(IntPtr L, int index, RotateMode val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.DGTweeningRotateMode_TypeID)
      throw new Exception("invalid userdata for DG.Tweening.RotateMode");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for DG.Tweening.RotateMode ,value=" + val.ToString());
  }

  public void PushDGTweeningScrambleMode(IntPtr L, ScrambleMode val)
  {
    if (this.DGTweeningScrambleMode_TypeID == -1)
    {
      this.DGTweeningScrambleMode_TypeID = this.getTypeId(L, typeof (ScrambleMode), out bool _);
      if (this.DGTweeningScrambleMode_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (ScrambleMode));
        this.DGTweeningScrambleMode_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.DGTweeningScrambleMode_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.DGTweeningScrambleMode_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for DG.Tweening.ScrambleMode ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.DGTweeningScrambleMode_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out ScrambleMode val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.DGTweeningScrambleMode_TypeID)
        throw new Exception("invalid userdata for DG.Tweening.ScrambleMode");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for DG.Tweening.ScrambleMode");
      val = (ScrambleMode) field;
    }
    else
      val = (ScrambleMode) this.objectCasters.GetCaster(typeof (ScrambleMode))(L, index, (object) null);
  }

  public void UpdateDGTweeningScrambleMode(IntPtr L, int index, ScrambleMode val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.DGTweeningScrambleMode_TypeID)
      throw new Exception("invalid userdata for DG.Tweening.ScrambleMode");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for DG.Tweening.ScrambleMode ,value=" + val.ToString());
  }

  public void PushDGTweeningTweenType(IntPtr L, TweenType val)
  {
    if (this.DGTweeningTweenType_TypeID == -1)
    {
      this.DGTweeningTweenType_TypeID = this.getTypeId(L, typeof (TweenType), out bool _);
      if (this.DGTweeningTweenType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (TweenType));
        this.DGTweeningTweenType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.DGTweeningTweenType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.DGTweeningTweenType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for DG.Tweening.TweenType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.DGTweeningTweenType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out TweenType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.DGTweeningTweenType_TypeID)
        throw new Exception("invalid userdata for DG.Tweening.TweenType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for DG.Tweening.TweenType");
      val = (TweenType) field;
    }
    else
      val = (TweenType) this.objectCasters.GetCaster(typeof (TweenType))(L, index, (object) null);
  }

  public void UpdateDGTweeningTweenType(IntPtr L, int index, TweenType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.DGTweeningTweenType_TypeID)
      throw new Exception("invalid userdata for DG.Tweening.TweenType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for DG.Tweening.TweenType ,value=" + val.ToString());
  }

  public void PushDGTweeningUpdateType(IntPtr L, DG.Tweening.UpdateType val)
  {
    if (this.DGTweeningUpdateType_TypeID == -1)
    {
      this.DGTweeningUpdateType_TypeID = this.getTypeId(L, typeof (DG.Tweening.UpdateType), out bool _);
      if (this.DGTweeningUpdateType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (DG.Tweening.UpdateType));
        this.DGTweeningUpdateType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.DGTweeningUpdateType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.DGTweeningUpdateType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for DG.Tweening.UpdateType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.DGTweeningUpdateType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out DG.Tweening.UpdateType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.DGTweeningUpdateType_TypeID)
        throw new Exception("invalid userdata for DG.Tweening.UpdateType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for DG.Tweening.UpdateType");
      val = (DG.Tweening.UpdateType) field;
    }
    else
      val = (DG.Tweening.UpdateType) this.objectCasters.GetCaster(typeof (DG.Tweening.UpdateType))(L, index, (object) null);
  }

  public void UpdateDGTweeningUpdateType(IntPtr L, int index, DG.Tweening.UpdateType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.DGTweeningUpdateType_TypeID)
      throw new Exception("invalid userdata for DG.Tweening.UpdateType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for DG.Tweening.UpdateType ,value=" + val.ToString());
  }

  public void PushRepeatType(IntPtr L, RepeatType val)
  {
    if (this.RepeatType_TypeID == -1)
    {
      this.RepeatType_TypeID = this.getTypeId(L, typeof (RepeatType), out bool _);
      if (this.RepeatType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (RepeatType));
        this.RepeatType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.RepeatType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.RepeatType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for RepeatType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.RepeatType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out RepeatType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.RepeatType_TypeID)
        throw new Exception("invalid userdata for RepeatType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for RepeatType");
      val = (RepeatType) field;
    }
    else
      val = (RepeatType) this.objectCasters.GetCaster(typeof (RepeatType))(L, index, (object) null);
  }

  public void UpdateRepeatType(IntPtr L, int index, RepeatType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.RepeatType_TypeID)
      throw new Exception("invalid userdata for RepeatType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for RepeatType ,value=" + val.ToString());
  }

  public void PushBestHTTPHTTPMethods(IntPtr L, HTTPMethods val)
  {
    if (this.BestHTTPHTTPMethods_TypeID == -1)
    {
      this.BestHTTPHTTPMethods_TypeID = this.getTypeId(L, typeof (HTTPMethods), out bool _);
      if (this.BestHTTPHTTPMethods_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (HTTPMethods));
        this.BestHTTPHTTPMethods_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.BestHTTPHTTPMethods_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.BestHTTPHTTPMethods_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for BestHTTP.HTTPMethods ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.BestHTTPHTTPMethods_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out HTTPMethods val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.BestHTTPHTTPMethods_TypeID)
        throw new Exception("invalid userdata for BestHTTP.HTTPMethods");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for BestHTTP.HTTPMethods");
      val = (HTTPMethods) field;
    }
    else
      val = (HTTPMethods) this.objectCasters.GetCaster(typeof (HTTPMethods))(L, index, (object) null);
  }

  public void UpdateBestHTTPHTTPMethods(IntPtr L, int index, HTTPMethods val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.BestHTTPHTTPMethods_TypeID)
      throw new Exception("invalid userdata for BestHTTP.HTTPMethods");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for BestHTTP.HTTPMethods ,value=" + val.ToString());
  }

  public void PushBestHTTPHTTPRequestStates(IntPtr L, HTTPRequestStates val)
  {
    if (this.BestHTTPHTTPRequestStates_TypeID == -1)
    {
      this.BestHTTPHTTPRequestStates_TypeID = this.getTypeId(L, typeof (HTTPRequestStates), out bool _);
      if (this.BestHTTPHTTPRequestStates_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (HTTPRequestStates));
        this.BestHTTPHTTPRequestStates_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.BestHTTPHTTPRequestStates_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.BestHTTPHTTPRequestStates_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for BestHTTP.HTTPRequestStates ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.BestHTTPHTTPRequestStates_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out HTTPRequestStates val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.BestHTTPHTTPRequestStates_TypeID)
        throw new Exception("invalid userdata for BestHTTP.HTTPRequestStates");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for BestHTTP.HTTPRequestStates");
      val = (HTTPRequestStates) field;
    }
    else
      val = (HTTPRequestStates) this.objectCasters.GetCaster(typeof (HTTPRequestStates))(L, index, (object) null);
  }

  public void UpdateBestHTTPHTTPRequestStates(IntPtr L, int index, HTTPRequestStates val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.BestHTTPHTTPRequestStates_TypeID)
      throw new Exception("invalid userdata for BestHTTP.HTTPRequestStates");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for BestHTTP.HTTPRequestStates ,value=" + val.ToString());
  }

  public void PushUnityEngineAnimatorControllerParameterType(
    IntPtr L,
    AnimatorControllerParameterType val)
  {
    if (this.UnityEngineAnimatorControllerParameterType_TypeID == -1)
    {
      this.UnityEngineAnimatorControllerParameterType_TypeID = this.getTypeId(L, typeof (AnimatorControllerParameterType), out bool _);
      if (this.UnityEngineAnimatorControllerParameterType_EnumRef == -1)
      {
        Utils.LoadCSTable(L, typeof (AnimatorControllerParameterType));
        this.UnityEngineAnimatorControllerParameterType_EnumRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
      }
    }
    if (XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, (int) val, this.UnityEngineAnimatorControllerParameterType_EnumRef) == 1)
      return;
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 4U, this.UnityEngineAnimatorControllerParameterType_TypeID), 0, (int) val))
      throw new Exception("pack fail fail for UnityEngine.AnimatorControllerParameterType ,value=" + val.ToString());
    XLua.LuaDLL.Lua.lua_getref(L, this.UnityEngineAnimatorControllerParameterType_EnumRef);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, (long) val);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public void Get(IntPtr L, int index, out AnimatorControllerParameterType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.UnityEngineAnimatorControllerParameterType_TypeID)
        throw new Exception("invalid userdata for UnityEngine.AnimatorControllerParameterType");
      int field;
      if (!CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out field))
        throw new Exception("unpack fail for UnityEngine.AnimatorControllerParameterType");
      val = (AnimatorControllerParameterType) field;
    }
    else
      val = (AnimatorControllerParameterType) this.objectCasters.GetCaster(typeof (AnimatorControllerParameterType))(L, index, (object) null);
  }

  public void UpdateUnityEngineAnimatorControllerParameterType(
    IntPtr L,
    int index,
    AnimatorControllerParameterType val)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
      throw new Exception("try to update a data with lua type:" + XLua.LuaDLL.Lua.lua_type(L, index).ToString());
    if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.UnityEngineAnimatorControllerParameterType_TypeID)
      throw new Exception("invalid userdata for UnityEngine.AnimatorControllerParameterType");
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, (int) val))
      throw new Exception("pack fail for UnityEngine.AnimatorControllerParameterType ,value=" + val.ToString());
  }

  public void Get(IntPtr L, int index, out BattleModelLuaData val)
  {
    switch (XLua.LuaDLL.Lua.lua_type(L, index))
    {
      case LuaTypes.LUA_TTABLE:
        val = new BattleModelLuaData();
        int num = XLua.LuaDLL.Lua.lua_gettop(L);
        if (Utils.LoadField(L, index, "levelType"))
          this.Get(L, num + 1, out val.levelType);
        XLua.LuaDLL.Lua.lua_pop(L, 1);
        if (Utils.LoadField(L, index, "timer"))
          this.Get<int>(L, num + 1, out val.timer);
        XLua.LuaDLL.Lua.lua_pop(L, 1);
        if (Utils.LoadField(L, index, "emyCount"))
          this.Get<int>(L, num + 1, out val.emyCount);
        XLua.LuaDLL.Lua.lua_pop(L, 1);
        if (Utils.LoadField(L, index, "isShow"))
          this.Get<bool>(L, num + 1, out val.isShow);
        XLua.LuaDLL.Lua.lua_pop(L, 1);
        break;
      case LuaTypes.LUA_TUSERDATA:
        val = (BattleModelLuaData) this.FastGetCSObj(L, index);
        break;
      default:
        throw new Exception($"can not cast {XLua.LuaDLL.Lua.lua_type(L, index).ToString()} to {typeof (BattleModelLuaData)?.ToString()}");
    }
  }

  public void Get(IntPtr L, int index, out MilestoneInfo val)
  {
    switch (XLua.LuaDLL.Lua.lua_type(L, index))
    {
      case LuaTypes.LUA_TNONE:
      case LuaTypes.LUA_TNIL:
        val = (MilestoneInfo) null;
        break;
      case LuaTypes.LUA_TTABLE:
        val = new MilestoneInfo();
        int num = XLua.LuaDLL.Lua.lua_gettop(L);
        if (Utils.LoadField(L, index, "EventID"))
          this.Get<int>(L, num + 1, out val.EventID);
        XLua.LuaDLL.Lua.lua_pop(L, 1);
        if (Utils.LoadField(L, index, "MileType"))
          this.Get<int>(L, num + 1, out val.MileType);
        XLua.LuaDLL.Lua.lua_pop(L, 1);
        if (Utils.LoadField(L, index, "Progress"))
          this.Get<int>(L, num + 1, out val.Progress);
        XLua.LuaDLL.Lua.lua_pop(L, 1);
        if (Utils.LoadField(L, index, "ReceivedReward"))
          this.Get<List<int>>(L, num + 1, out val.ReceivedReward);
        XLua.LuaDLL.Lua.lua_pop(L, 1);
        if (Utils.LoadField(L, index, "SelfJoin"))
          this.Get<int>(L, num + 1, out val.SelfJoin);
        XLua.LuaDLL.Lua.lua_pop(L, 1);
        if (Utils.LoadField(L, index, "isMyCamp"))
          this.Get<bool>(L, num + 1, out val.isMyCamp);
        XLua.LuaDLL.Lua.lua_pop(L, 1);
        if (Utils.LoadField(L, index, "sht"))
          this.Get<EventCampSht>(L, num + 1, out val.sht);
        XLua.LuaDLL.Lua.lua_pop(L, 1);
        break;
      case LuaTypes.LUA_TUSERDATA:
        val = (MilestoneInfo) this.FastGetCSObj(L, index);
        break;
      default:
        throw new Exception($"can not cast {XLua.LuaDLL.Lua.lua_type(L, index).ToString()} to {typeof (MilestoneInfo)?.ToString()}");
    }
  }

  public void Get(IntPtr L, int index, out ContractQuestData val)
  {
    switch (XLua.LuaDLL.Lua.lua_type(L, index))
    {
      case LuaTypes.LUA_TNONE:
      case LuaTypes.LUA_TNIL:
        val = (ContractQuestData) null;
        break;
      case LuaTypes.LUA_TTABLE:
        val = new ContractQuestData();
        int num = XLua.LuaDLL.Lua.lua_gettop(L);
        if (Utils.LoadField(L, index, "questData"))
          this.Get<List<TPS.Lua.QuestData>>(L, num + 1, out val.questData);
        XLua.LuaDLL.Lua.lua_pop(L, 1);
        if (Utils.LoadField(L, index, "timestamp"))
          this.Get<int>(L, num + 1, out val.timestamp);
        XLua.LuaDLL.Lua.lua_pop(L, 1);
        if (Utils.LoadField(L, index, "refreshTimes"))
          this.Get<List<int>>(L, num + 1, out val.refreshTimes);
        XLua.LuaDLL.Lua.lua_pop(L, 1);
        break;
      case LuaTypes.LUA_TUSERDATA:
        val = (ContractQuestData) this.FastGetCSObj(L, index);
        break;
      default:
        throw new Exception($"can not cast {XLua.LuaDLL.Lua.lua_type(L, index).ToString()} to {typeof (ContractQuestData)?.ToString()}");
    }
  }

  public void Get(IntPtr L, int index, out TeamUnitData val)
  {
    switch (XLua.LuaDLL.Lua.lua_type(L, index))
    {
      case LuaTypes.LUA_TTABLE:
        val = new TeamUnitData();
        int num = XLua.LuaDLL.Lua.lua_gettop(L);
        if (Utils.LoadField(L, index, "resID"))
          this.Get<int>(L, num + 1, out val.resID);
        XLua.LuaDLL.Lua.lua_pop(L, 1);
        if (Utils.LoadField(L, index, "posIndex"))
          this.Get<int>(L, num + 1, out val.posIndex);
        XLua.LuaDLL.Lua.lua_pop(L, 1);
        if (Utils.LoadField(L, index, "animData"))
          this.Get<Object3DAniData>(L, num + 1, out val.animData);
        XLua.LuaDLL.Lua.lua_pop(L, 1);
        if (Utils.LoadField(L, index, "asyncData"))
          this.Get<I3DOtherLoadInfo>(L, num + 1, out val.asyncData);
        XLua.LuaDLL.Lua.lua_pop(L, 1);
        if (Utils.LoadField(L, index, "callBack"))
          this.Get<Action<GameObject>>(L, num + 1, out val.callBack);
        XLua.LuaDLL.Lua.lua_pop(L, 1);
        break;
      case LuaTypes.LUA_TUSERDATA:
        val = (TeamUnitData) this.FastGetCSObj(L, index);
        break;
      default:
        throw new Exception($"can not cast {XLua.LuaDLL.Lua.lua_type(L, index).ToString()} to {typeof (TeamUnitData)?.ToString()}");
    }
  }

  private static XLua_Gen_Initer_Register__ gen_reg_dumb_obj => ObjectTranslator.s_gen_reg_dumb_obj;

  public void DelayWrapLoader(System.Type type, Action<IntPtr> loader)
  {
    this.delayWrap[type] = loader;
  }

  public void AddInterfaceBridgeCreator(System.Type type, Func<int, LuaEnv, LuaBase> creator)
  {
    this.interfaceBridgeCreators.Add(type, creator);
  }

  public bool TryDelayWrapLoader(IntPtr L, System.Type type)
  {
    if (this.loaded_types.ContainsKey(type))
      return true;
    this.loaded_types.Add(type, true);
    XLua.LuaDLL.Lua.luaL_newmetatable(L, type.FullName);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    int num = XLua.LuaDLL.Lua.lua_gettop(L);
    Action<IntPtr> action;
    if (this.delayWrap.TryGetValue(type, out action))
    {
      this.delayWrap.Remove(type);
      action(L);
    }
    else
      Utils.ReflectionWrap(L, type, this.privateAccessibleFlags.Contains(type));
    if (num != XLua.LuaDLL.Lua.lua_gettop(L))
      throw new Exception($"top change, before:{num.ToString()}, after:{XLua.LuaDLL.Lua.lua_gettop(L).ToString()}");
    foreach (System.Type nestedType in type.GetNestedTypes(BindingFlags.Public))
    {
      if (!nestedType.IsGenericTypeDefinition())
        this.GetTypeId(L, nestedType);
    }
    return true;
  }

  public void Alias(System.Type type, string alias)
  {
    System.Type type1 = this.FindType(alias);
    if (type1 == (System.Type) null)
      throw new ArgumentException("Can not find " + alias);
    this.aliasCfg[type1] = type;
  }

  private void addAssemblieByName(IEnumerable<Assembly> assemblies_usorted, string name)
  {
    foreach (Assembly assembly in assemblies_usorted)
    {
      if (assembly.FullName.StartsWith(name) && !this.assemblies.Contains(assembly))
      {
        this.assemblies.Add(assembly);
        break;
      }
    }
  }

  public ObjectTranslator(LuaEnv luaenv, IntPtr L)
  {
    this.assemblies = new List<Assembly>();
    this.assemblies.Add(Assembly.GetExecutingAssembly());
    Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
    this.addAssemblieByName((IEnumerable<Assembly>) assemblies, "mscorlib,");
    this.addAssemblieByName((IEnumerable<Assembly>) assemblies, "System,");
    this.addAssemblieByName((IEnumerable<Assembly>) assemblies, "System.Core,");
    foreach (Assembly assembly in assemblies)
    {
      if (!this.assemblies.Contains(assembly))
        this.assemblies.Add(assembly);
    }
    this.luaEnv = luaenv;
    this.objectCasters = new ObjectCasters(this);
    this.objectCheckers = new ObjectCheckers(this);
    this.methodWrapsCache = new MethodWrapsCache(this, this.objectCheckers, this.objectCasters);
    this.metaFunctions = new StaticLuaCallbacks();
    this.importTypeFunction = new lua_CSFunction(StaticLuaCallbacks.ImportType);
    this.loadAssemblyFunction = new lua_CSFunction(StaticLuaCallbacks.LoadAssembly);
    this.castFunction = new lua_CSFunction(StaticLuaCallbacks.Cast);
    XLua.LuaDLL.Lua.lua_newtable(L);
    XLua.LuaDLL.Lua.lua_newtable(L);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__mode");
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "v");
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    XLua.LuaDLL.Lua.lua_setmetatable(L, -2);
    this.cacheRef = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
    this.initCSharpCallLua();
  }

  private void initCSharpCallLua()
  {
  }

  private Func<DelegateBridgeBase, Delegate> getCreatorUsingGeneric(
    DelegateBridgeBase bridge,
    System.Type delegateType,
    MethodInfo delegateMethod)
  {
    Func<DelegateBridgeBase, Delegate> creatorUsingGeneric = (Func<DelegateBridgeBase, Delegate>) null;
    if (this.genericAction == null)
    {
      MethodInfo[] methods = typeof (DelegateBridge).GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
      this.genericAction = ((IEnumerable<MethodInfo>) methods).Where<MethodInfo>((Func<MethodInfo, bool>) (m => m.Name == "Action")).OrderBy<MethodInfo, int>((Func<MethodInfo, int>) (m => m.GetParameters().Length)).ToArray<MethodInfo>();
      this.genericFunc = ((IEnumerable<MethodInfo>) methods).Where<MethodInfo>((Func<MethodInfo, bool>) (m => m.Name == "Func")).OrderBy<MethodInfo, int>((Func<MethodInfo, int>) (m => m.GetParameters().Length)).ToArray<MethodInfo>();
    }
    if (this.genericAction.Length != 5 || this.genericFunc.Length != 5)
      return (Func<DelegateBridgeBase, Delegate>) null;
    ParameterInfo[] parameters = delegateMethod.GetParameters();
    if (delegateMethod.ReturnType.IsValueType() && delegateMethod.ReturnType != typeof (void) || parameters.Length > 4)
    {
      creatorUsingGeneric = (Func<DelegateBridgeBase, Delegate>) (x => (Delegate) null);
    }
    else
    {
      foreach (ParameterInfo parameterInfo in parameters)
      {
        if (parameterInfo.ParameterType.IsValueType() || parameterInfo.IsOut || parameterInfo.ParameterType.IsByRef)
        {
          creatorUsingGeneric = (Func<DelegateBridgeBase, Delegate>) (x => (Delegate) null);
          break;
        }
      }
      if (creatorUsingGeneric == null)
      {
        IEnumerable<System.Type> types = ((IEnumerable<ParameterInfo>) parameters).Select<ParameterInfo, System.Type>((Func<ParameterInfo, System.Type>) (pinfo => pinfo.ParameterType));
        MethodInfo genericMethodInfo = (MethodInfo) null;
        if (delegateMethod.ReturnType == typeof (void))
        {
          genericMethodInfo = this.genericAction[parameters.Length];
        }
        else
        {
          genericMethodInfo = this.genericFunc[parameters.Length];
          types = types.Concat<System.Type>((IEnumerable<System.Type>) new System.Type[1]
          {
            delegateMethod.ReturnType
          });
        }
        if (genericMethodInfo.IsGenericMethodDefinition)
        {
          MethodInfo methodInfo = genericMethodInfo.MakeGenericMethod(types.ToArray<System.Type>());
          creatorUsingGeneric = (Func<DelegateBridgeBase, Delegate>) (o => Delegate.CreateDelegate(delegateType, (object) o, methodInfo));
        }
        else
          creatorUsingGeneric = (Func<DelegateBridgeBase, Delegate>) (o => Delegate.CreateDelegate(delegateType, (object) o, genericMethodInfo));
      }
    }
    return creatorUsingGeneric;
  }

  private Delegate getDelegate(DelegateBridgeBase bridge, System.Type delegateType)
  {
    Delegate delegateByType = bridge.GetDelegateByType(delegateType);
    if ((object) delegateByType != null)
      return delegateByType;
    if (delegateType == typeof (Delegate) || delegateType == typeof (MulticastDelegate))
      return (Delegate) null;
    Func<DelegateBridgeBase, Delegate> func;
    if (!this.delegateCreatorCache.TryGetValue(delegateType, out func))
    {
      MethodInfo method = delegateType.GetMethod("Invoke");
      MethodInfo[] array = ((IEnumerable<MethodInfo>) bridge.GetType().GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public)).Where<MethodInfo>((Func<MethodInfo, bool>) (m =>
      {
        if (m.IsGenericMethodDefinition)
          return false;
        return m.Name.StartsWith("__Gen_Delegate_Imp") || m.Name == "Action";
      })).ToArray<MethodInfo>();
      for (int index = 0; index < array.Length; ++index)
      {
        if (!array[index].IsConstructor && Utils.IsParamsMatch(method, array[index]))
        {
          MethodInfo foundMethod = array[index];
          func = (Func<DelegateBridgeBase, Delegate>) (o => Delegate.CreateDelegate(delegateType, (object) o, foundMethod));
          break;
        }
      }
      if (func == null)
        func = this.getCreatorUsingGeneric(bridge, delegateType, method);
      this.delegateCreatorCache.Add(delegateType, func);
    }
    return func(bridge) ?? throw new InvalidCastException("This type must add to CSharpCallLua: " + delegateType.GetFriendlyName());
  }

  public object CreateDelegateBridge(IntPtr L, System.Type delegateType, int idx)
  {
    XLua.LuaDLL.Lua.lua_pushvalue(L, idx);
    XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
    if (!XLua.LuaDLL.Lua.lua_isnil(L, -1))
    {
      int key = XLua.LuaDLL.Lua.xlua_tointeger(L, -1);
      XLua.LuaDLL.Lua.lua_pop(L, 1);
      if (this.delegate_bridges[key].IsAlive)
      {
        if (delegateType == (System.Type) null)
          return this.delegate_bridges[key].Target;
        DelegateBridgeBase target = this.delegate_bridges[key].Target as DelegateBridgeBase;
        Delegate delegateBridge1;
        if (target.TryGetDelegate(delegateType, out delegateBridge1))
          return (object) delegateBridge1;
        Delegate delegateBridge2 = this.getDelegate(target, delegateType);
        target.AddDelegate(delegateType, delegateBridge2);
        return (object) delegateBridge2;
      }
    }
    else
      XLua.LuaDLL.Lua.lua_pop(L, 1);
    XLua.LuaDLL.Lua.lua_pushvalue(L, idx);
    int num = XLua.LuaDLL.Lua.luaL_ref(L);
    XLua.LuaDLL.Lua.lua_pushvalue(L, idx);
    XLua.LuaDLL.Lua.lua_pushnumber(L, (double) num);
    XLua.LuaDLL.Lua.lua_rawset(L, LuaIndexes.LUA_REGISTRYINDEX);
    DelegateBridgeBase delegateBridge3;
    try
    {
      delegateBridge3 = (DelegateBridgeBase) new DelegateBridge(num, this.luaEnv);
    }
    catch (Exception ex)
    {
      XLua.LuaDLL.Lua.lua_pushvalue(L, idx);
      XLua.LuaDLL.Lua.lua_pushnil(L);
      XLua.LuaDLL.Lua.lua_rawset(L, LuaIndexes.LUA_REGISTRYINDEX);
      XLua.LuaDLL.Lua.lua_pushnil(L);
      XLua.LuaDLL.Lua.xlua_rawseti(L, LuaIndexes.LUA_REGISTRYINDEX, (long) num);
      throw ex;
    }
    if (delegateType == (System.Type) null)
    {
      this.delegate_bridges[num] = new WeakReference((object) delegateBridge3);
      return (object) delegateBridge3;
    }
    try
    {
      Delegate delegateBridge4 = this.getDelegate(delegateBridge3, delegateType);
      delegateBridge3.AddDelegate(delegateType, delegateBridge4);
      this.delegate_bridges[num] = new WeakReference((object) delegateBridge3);
      return (object) delegateBridge4;
    }
    catch (Exception ex)
    {
      delegateBridge3.Dispose();
      throw ex;
    }
  }

  public bool AllDelegateBridgeReleased()
  {
    foreach (KeyValuePair<int, WeakReference> delegateBridge in this.delegate_bridges)
    {
      if (delegateBridge.Value.IsAlive)
        return false;
    }
    return true;
  }

  public void ReleaseLuaBase(IntPtr L, int reference, bool is_delegate)
  {
    if (is_delegate)
    {
      XLua.LuaDLL.Lua.xlua_rawgeti(L, LuaIndexes.LUA_REGISTRYINDEX, (long) reference);
      if (XLua.LuaDLL.Lua.lua_isnil(L, -1))
      {
        XLua.LuaDLL.Lua.lua_pop(L, 1);
      }
      else
      {
        XLua.LuaDLL.Lua.lua_pushvalue(L, -1);
        XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
        if (XLua.LuaDLL.Lua.lua_type(L, -1) == LuaTypes.LUA_TNUMBER && XLua.LuaDLL.Lua.xlua_tointeger(L, -1) == reference)
        {
          XLua.LuaDLL.Lua.lua_pop(L, 1);
          XLua.LuaDLL.Lua.lua_pushnil(L);
          XLua.LuaDLL.Lua.lua_rawset(L, LuaIndexes.LUA_REGISTRYINDEX);
        }
        else
          XLua.LuaDLL.Lua.lua_pop(L, 2);
      }
      XLua.LuaDLL.Lua.lua_unref(L, reference);
      this.delegate_bridges.Remove(reference);
    }
    else
      XLua.LuaDLL.Lua.lua_unref(L, reference);
  }

  public object CreateInterfaceBridge(IntPtr L, System.Type interfaceType, int idx)
  {
    Func<int, LuaEnv, LuaBase> func;
    if (!this.interfaceBridgeCreators.TryGetValue(interfaceType, out func))
      throw new InvalidCastException("This type must add to CSharpCallLua: " + interfaceType?.ToString());
    XLua.LuaDLL.Lua.lua_pushvalue(L, idx);
    return (object) func(XLua.LuaDLL.Lua.luaL_ref(L), this.luaEnv);
  }

  public void CreateArrayMetatable(IntPtr L)
  {
    Utils.BeginObjectRegister((System.Type) null, L, this, 0, 0, 1, 0, this.common_array_meta);
    Utils.RegisterFunc(L, -2, "Length", new lua_CSFunction(StaticLuaCallbacks.ArrayLength));
    Utils.EndObjectRegister((System.Type) null, L, this, (lua_CSFunction) null, (lua_CSFunction) null, typeof (Array), new lua_CSFunction(StaticLuaCallbacks.ArrayIndexer), new lua_CSFunction(StaticLuaCallbacks.ArrayNewIndexer));
  }

  public void CreateDelegateMetatable(IntPtr L)
  {
    Utils.BeginObjectRegister((System.Type) null, L, this, 3, 0, 0, 0, this.common_delegate_meta);
    Utils.RegisterFunc(L, -4, "__call", new lua_CSFunction(StaticLuaCallbacks.DelegateCall));
    Utils.RegisterFunc(L, -4, "__add", new lua_CSFunction(StaticLuaCallbacks.DelegateCombine));
    Utils.RegisterFunc(L, -4, "__sub", new lua_CSFunction(StaticLuaCallbacks.DelegateRemove));
    Utils.EndObjectRegister((System.Type) null, L, this, (lua_CSFunction) null, (lua_CSFunction) null, typeof (MulticastDelegate), (lua_CSFunction) null, (lua_CSFunction) null);
  }

  internal void CreateEnumerablePairs(IntPtr L)
  {
    LuaFunction luaFunction = this.luaEnv.DoString("\r\n                return function(obj)\r\n                    local isKeyValuePair\r\n                    local function lua_iter(cs_iter, k)\r\n                        if cs_iter:MoveNext() then\r\n                            local current = cs_iter.Current\r\n                            if isKeyValuePair == nil then\r\n                                if type(current) == 'userdata' then\r\n                                    local t = current:GetType()\r\n                                    isKeyValuePair = t.Name == 'KeyValuePair`2' and t.Namespace == 'System.Collections.Generic'\r\n                                 else\r\n                                    isKeyValuePair = false\r\n                                 end\r\n                                 --print(current, isKeyValuePair)\r\n                            end\r\n                            if isKeyValuePair then\r\n                                return current.Key, current.Value\r\n                            else\r\n                                return k + 1, current\r\n                            end\r\n                        end\r\n                    end\r\n                    return lua_iter, obj:GetEnumerator(), -1\r\n                end\r\n            ")[0] as LuaFunction;
    luaFunction.push(L);
    this.enumerable_pairs_func = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
    luaFunction.Dispose();
  }

  public void OpenLib(IntPtr L)
  {
    if (XLua.LuaDLL.Lua.xlua_getglobal(L, "xlua") != 0)
      throw new Exception("call xlua_getglobal fail!" + XLua.LuaDLL.Lua.lua_tostring(L, -1));
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "import_type");
    XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, this.importTypeFunction);
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "import_generic_type");
    XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, new lua_CSFunction(StaticLuaCallbacks.ImportGenericType));
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "cast");
    XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, this.castFunction);
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "load_assembly");
    XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, this.loadAssemblyFunction);
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "access");
    XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, new lua_CSFunction(StaticLuaCallbacks.XLuaAccess));
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "private_accessible");
    XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, new lua_CSFunction(StaticLuaCallbacks.XLuaPrivateAccessible));
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "metatable_operation");
    XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, new lua_CSFunction(StaticLuaCallbacks.XLuaMetatableOperation));
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "tofunction");
    XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, new lua_CSFunction(StaticLuaCallbacks.ToFunction));
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "get_generic_method");
    XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, new lua_CSFunction(StaticLuaCallbacks.GetGenericMethod));
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "release");
    XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, new lua_CSFunction(StaticLuaCallbacks.ReleaseCsObject));
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    XLua.LuaDLL.Lua.lua_createtable(L, 1, 4);
    this.common_array_meta = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
    XLua.LuaDLL.Lua.lua_createtable(L, 1, 4);
    this.common_delegate_meta = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
  }

  internal void createFunctionMetatable(IntPtr L)
  {
    XLua.LuaDLL.Lua.lua_newtable(L);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__gc");
    XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, this.metaFunctions.GcMeta);
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    XLua.LuaDLL.Lua.lua_pushlightuserdata(L, XLua.LuaDLL.Lua.xlua_tag());
    XLua.LuaDLL.Lua.lua_pushnumber(L, 1.0);
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -1);
    int stackPos = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
    XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
    XLua.LuaDLL.Lua.xlua_rawseti(L, -2, 1L);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    this.typeIdMap.Add(typeof (lua_CSFunction), stackPos);
  }

  internal System.Type FindType(string className, bool isQualifiedName = false)
  {
    foreach (Assembly assembly in this.assemblies)
    {
      System.Type type = assembly.GetType(className);
      if (type != (System.Type) null)
        return type;
    }
    int num = className.IndexOf('[');
    if (num <= 0 || isQualifiedName)
      return (System.Type) null;
    string str = className.Substring(0, num + 1);
    string[] strArray = className.Substring(num + 1, className.Length - str.Length - 1).Split(',', StringSplitOptions.None);
    for (int index = 0; index < strArray.Length; ++index)
    {
      System.Type type = this.FindType(strArray[index].Trim());
      if (type == (System.Type) null)
        return (System.Type) null;
      if (index != 0)
        str += ", ";
      str = $"{str}[{type.AssemblyQualifiedName}]";
    }
    return this.FindType(str + "]", true);
  }

  private bool hasMethod(System.Type type, string methodName)
  {
    foreach (MemberInfo method in type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public))
    {
      if (method.Name == methodName)
        return true;
    }
    return false;
  }

  internal void collectObject(int obj_index_to_collect)
  {
    object key;
    if (!this.objects.TryGetValue(obj_index_to_collect, out key))
      return;
    this.objects.Remove(obj_index_to_collect);
    if (key == null)
      return;
    bool flag = key.GetType().IsEnum();
    int num;
    if ((flag ? (this.enumMap.TryGetValue(key, out num) ? 1 : 0) : (this.reverseMap.TryGetValue(key, out num) ? 1 : 0)) == 0 || num != obj_index_to_collect)
      return;
    if (flag)
      this.enumMap.Remove(key);
    else
      this.reverseMap.Remove(key);
  }

  private int addObject(object obj, bool is_valuetype, bool is_enum)
  {
    int num = this.objects.Add(obj);
    if (is_enum)
      this.enumMap[obj] = num;
    else if (!is_valuetype)
      this.reverseMap[obj] = num;
    return num;
  }

  internal object GetObject(IntPtr L, int index)
  {
    return this.objectCasters.GetCaster(typeof (object))(L, index, (object) null);
  }

  public System.Type GetTypeOf(IntPtr L, int idx)
  {
    System.Type type = (System.Type) null;
    int key = XLua.LuaDLL.Lua.xlua_gettypeid(L, idx);
    if (key != -1)
      this.typeMap.TryGetValue(key, out type);
    return type;
  }

  public bool Assignable<T>(IntPtr L, int index) => this.Assignable(L, index, typeof (T));

  public bool Assignable(IntPtr L, int index, System.Type type)
  {
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      int index1 = XLua.LuaDLL.Lua.xlua_tocsobj_safe(L, index);
      object target;
      if (index1 != -1 && this.objects.TryGetValue(index1, out target))
      {
        if (target is RawObject rawObject)
          target = rawObject.Target;
        return target == null ? !type.IsValueType() : type.IsAssignableFrom(target.GetType());
      }
      int key = XLua.LuaDLL.Lua.xlua_gettypeid(L, index);
      System.Type c;
      if (key != -1 && this.typeMap.TryGetValue(key, out c))
        return type.IsAssignableFrom(c);
    }
    return this.objectCheckers.GetChecker(type)(L, index);
  }

  public object GetObject(IntPtr L, int index, System.Type type)
  {
    int index1 = XLua.LuaDLL.Lua.xlua_tocsobj_safe(L, index);
    if (index1 != -1)
    {
      object obj = this.objects.Get(index1);
      return obj is RawObject rawObject ? rawObject.Target : obj;
    }
    if (XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
    {
      int key = XLua.LuaDLL.Lua.xlua_gettypeid(L, index);
      if (key != -1 && key == this.decimal_type_id)
      {
        Decimal val;
        this.Get(L, index, out val);
        return (object) val;
      }
      System.Type c;
      ObjectTranslator.GetCSObject getCsObject;
      if (key != -1 && this.typeMap.TryGetValue(key, out c) && type.IsAssignableFrom(c) && this.custom_get_funcs.TryGetValue(type, out getCsObject))
        return getCsObject(L, index);
    }
    return this.objectCasters.GetCaster(type)(L, index, (object) null);
  }

  public void Get<T>(IntPtr L, int index, out T v)
  {
    Func<IntPtr, int, T> func;
    if (this.tryGetGetFuncByType<Func<IntPtr, int, T>>(typeof (T), out func))
      v = func(L, index);
    else
      v = (T) this.GetObject(L, index, typeof (T));
  }

  public void PushByType<T>(IntPtr L, T v)
  {
    Action<IntPtr, T> func;
    if (this.tryGetPushFuncByType<Action<IntPtr, T>>(typeof (T), out func))
      func(L, v);
    else
      this.PushAny(L, (object) v);
  }

  public T[] GetParams<T>(IntPtr L, int index)
  {
    T[] objArray = new T[Math.Max(XLua.LuaDLL.Lua.lua_gettop(L) - index + 1, 0)];
    for (int index1 = 0; index1 < objArray.Length; ++index1)
      this.Get<T>(L, index + index1, out objArray[index1]);
    return objArray;
  }

  public Array GetParams(IntPtr L, int index, System.Type type)
  {
    Array instance = Array.CreateInstance(type, Math.Max(XLua.LuaDLL.Lua.lua_gettop(L) - index + 1, 0));
    for (int index1 = 0; index1 < instance.Length; ++index1)
      instance.SetValue(this.GetObject(L, index + index1, type), index1);
    return instance;
  }

  public T GetDelegate<T>(IntPtr L, int index) where T : class
  {
    if (XLua.LuaDLL.Lua.lua_isfunction(L, index))
      return this.CreateDelegateBridge(L, typeof (T), index) as T;
    return XLua.LuaDLL.Lua.lua_type(L, index) == LuaTypes.LUA_TUSERDATA ? (T) this.SafeGetCSObj(L, index) : default (T);
  }

  public int GetTypeId(IntPtr L, System.Type type) => this.getTypeId(L, type, out bool _);

  public void PrivateAccessible(IntPtr L, System.Type type)
  {
    if (this.privateAccessibleFlags.Contains(type))
      return;
    this.privateAccessibleFlags.Add(type);
    if (!this.typeIdMap.ContainsKey(type))
      return;
    Utils.MakePrivateAccessible(L, type);
  }

  internal int getTypeId(
    IntPtr L,
    System.Type type,
    out bool is_first,
    ObjectTranslator.LOGLEVEL log_level = ObjectTranslator.LOGLEVEL.WARN)
  {
    is_first = false;
    int typeId;
    if (!this.typeIdMap.TryGetValue(type, out typeId))
    {
      if (type.IsArray)
        return this.common_array_meta != -1 ? this.common_array_meta : throw new Exception("Fatal Exception! Array Metatable not inited!");
      if (typeof (MulticastDelegate).IsAssignableFrom(type))
      {
        if (this.common_delegate_meta == -1)
          throw new Exception("Fatal Exception! Delegate Metatable not inited!");
        this.TryDelayWrapLoader(L, type);
        return this.common_delegate_meta;
      }
      is_first = true;
      System.Type type1 = (System.Type) null;
      this.aliasCfg.TryGetValue(type, out type1);
      XLua.LuaDLL.Lua.luaL_getmetatable(L, type1 == (System.Type) null ? type.FullName : type1.FullName);
      if (XLua.LuaDLL.Lua.lua_isnil(L, -1))
      {
        XLua.LuaDLL.Lua.lua_pop(L, 1);
        if (!this.TryDelayWrapLoader(L, type1 == (System.Type) null ? type : type1))
          throw new Exception("Fatal: can not load metatable of type:" + type?.ToString());
        XLua.LuaDLL.Lua.luaL_getmetatable(L, type1 == (System.Type) null ? type.FullName : type1.FullName);
      }
      if (this.typeIdMap.TryGetValue(type, out typeId))
      {
        XLua.LuaDLL.Lua.lua_pop(L, 1);
      }
      else
      {
        if (type.IsEnum())
        {
          XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__band");
          XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, this.metaFunctions.EnumAndMeta);
          XLua.LuaDLL.Lua.lua_rawset(L, -3);
          XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__bor");
          XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, this.metaFunctions.EnumOrMeta);
          XLua.LuaDLL.Lua.lua_rawset(L, -3);
        }
        if (typeof (IEnumerable).IsAssignableFrom(type))
        {
          XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__pairs");
          XLua.LuaDLL.Lua.lua_getref(L, this.enumerable_pairs_func);
          XLua.LuaDLL.Lua.lua_rawset(L, -3);
        }
        XLua.LuaDLL.Lua.lua_pushvalue(L, -1);
        typeId = XLua.LuaDLL.Lua.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) typeId);
        XLua.LuaDLL.Lua.xlua_rawseti(L, -2, 1L);
        XLua.LuaDLL.Lua.lua_pop(L, 1);
        if (type.IsValueType())
          this.typeMap.Add(typeId, type);
        this.typeIdMap.Add(type, typeId);
      }
    }
    return typeId;
  }

  private void pushPrimitive(IntPtr L, object o)
  {
    switch (o)
    {
      case sbyte _:
      case byte _:
      case short _:
      case ushort _:
      case int _:
        int int32 = Convert.ToInt32(o);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, int32);
        break;
      case uint num:
        XLua.LuaDLL.Lua.xlua_pushuint(L, num);
        break;
      case float _:
      case double _:
        double stackPos1 = Convert.ToDouble(o);
        XLua.LuaDLL.Lua.lua_pushnumber(L, stackPos1);
        break;
      case IntPtr index:
        XLua.LuaDLL.Lua.lua_pushlightuserdata(L, index);
        break;
      case char ch:
        XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) ch);
        break;
      case long _:
        XLua.LuaDLL.Lua.lua_pushint64(L, Convert.ToInt64(o));
        break;
      case ulong _:
        XLua.LuaDLL.Lua.lua_pushuint64(L, Convert.ToUInt64(o));
        break;
      case bool stackPos2:
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos2);
        break;
      default:
        throw new Exception("No support type " + o.GetType()?.ToString());
    }
  }

  public void PushAny(IntPtr L, object o)
  {
    if (o == null)
    {
      XLua.LuaDLL.Lua.lua_pushnil(L);
    }
    else
    {
      System.Type type = o.GetType();
      if (type.IsPrimitive())
        this.pushPrimitive(L, o);
      else if (o is string)
        XLua.LuaDLL.Lua.lua_pushstring(L, o as string);
      else if (type == typeof (byte[]))
      {
        XLua.LuaDLL.Lua.lua_pushstring(L, o as byte[]);
      }
      else
      {
        switch (o)
        {
          case Decimal val:
            this.PushDecimal(L, val);
            break;
          case LuaBase _:
            ((LuaBase) o).push(L);
            break;
          case lua_CSFunction _:
            this.Push(L, o as lua_CSFunction);
            break;
          case ValueType _:
            ObjectTranslator.PushCSObject pushCsObject;
            if (this.custom_push_funcs.TryGetValue(o.GetType(), out pushCsObject))
            {
              pushCsObject(L, o);
              break;
            }
            this.Push(L, o);
            break;
          default:
            this.Push(L, o);
            break;
        }
      }
    }
  }

  public int TranslateToEnumToTop(IntPtr L, System.Type type, int idx)
  {
    object o;
    switch (XLua.LuaDLL.Lua.lua_type(L, idx))
    {
      case LuaTypes.LUA_TNUMBER:
        int num = (int) XLua.LuaDLL.Lua.lua_tonumber(L, idx);
        o = Enum.ToObject(type, num);
        break;
      case LuaTypes.LUA_TSTRING:
        string str = XLua.LuaDLL.Lua.lua_tostring(L, idx);
        o = Enum.Parse(type, str);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "#1 argument must be a integer or a string");
    }
    this.PushAny(L, o);
    return 1;
  }

  public void Push(IntPtr L, lua_CSFunction o)
  {
    if (Utils.IsStaticPInvokeCSFunction(o))
    {
      XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, o);
    }
    else
    {
      this.Push(L, (object) o);
      XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, this.metaFunctions.StaticCSFunctionWraper, 1);
    }
  }

  public void Push(IntPtr L, LuaBase o)
  {
    if (o == null)
      XLua.LuaDLL.Lua.lua_pushnil(L);
    else
      o.push(L);
  }

  public void Push(IntPtr L, object o)
  {
    if (o == null)
    {
      XLua.LuaDLL.Lua.lua_pushnil(L);
    }
    else
    {
      int key = -1;
      System.Type type = o.GetType();
      bool isEnum = type.IsEnum;
      bool isValueType = type.IsValueType;
      bool need_cache = !isValueType | isEnum;
      if (need_cache && (isEnum ? (this.enumMap.TryGetValue(o, out key) ? 1 : 0) : (this.reverseMap.TryGetValue(o, out key) ? 1 : 0)) != 0 && XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, key, this.cacheRef) == 1)
        return;
      bool is_first;
      int typeId = this.getTypeId(L, type, out is_first);
      if (is_first & need_cache && (isEnum ? (this.enumMap.TryGetValue(o, out key) ? 1 : 0) : (this.reverseMap.TryGetValue(o, out key) ? 1 : 0)) != 0 && XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, key, this.cacheRef) == 1)
        return;
      key = this.addObject(o, isValueType, isEnum);
      XLua.LuaDLL.Lua.xlua_pushcsobj(L, key, typeId, need_cache, this.cacheRef);
    }
  }

  public void PushObject(IntPtr L, object o, int type_id)
  {
    if (o == null)
    {
      XLua.LuaDLL.Lua.lua_pushnil(L);
    }
    else
    {
      int key1 = -1;
      if (this.reverseMap.TryGetValue(o, out key1) && XLua.LuaDLL.Lua.xlua_tryget_cachedud(L, key1, this.cacheRef) == 1)
        return;
      int key2 = this.addObject(o, false, false);
      XLua.LuaDLL.Lua.xlua_pushcsobj(L, key2, type_id, true, this.cacheRef);
    }
  }

  public void Update(IntPtr L, int index, object obj)
  {
    int index1 = XLua.LuaDLL.Lua.xlua_tocsobj_fast(L, index);
    if (index1 != -1)
    {
      this.objects.Replace(index1, obj);
    }
    else
    {
      ObjectTranslator.UpdateCSObject updateCsObject;
      if (!this.custom_update_funcs.TryGetValue(obj.GetType(), out updateCsObject))
        throw new Exception($"can not update [{obj?.ToString()}]");
      updateCsObject(L, index, obj);
    }
  }

  private object getCsObj(IntPtr L, int index, int udata)
  {
    if (udata == -1)
    {
      if (XLua.LuaDLL.Lua.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
        return (object) null;
      System.Type key = this.GetTypeOf(L, index);
      if (key == typeof (Decimal))
      {
        Decimal val;
        this.Get(L, index, out val);
        return (object) val;
      }
      ObjectTranslator.GetCSObject getCsObject;
      return key != (System.Type) null && this.custom_get_funcs.TryGetValue(key, out getCsObject) ? getCsObject(L, index) : (object) null;
    }
    object obj;
    return this.objects.TryGetValue(udata, out obj) ? obj : (object) null;
  }

  internal object SafeGetCSObj(IntPtr L, int index)
  {
    return this.getCsObj(L, index, XLua.LuaDLL.Lua.xlua_tocsobj_safe(L, index));
  }

  internal object FastGetCSObj(IntPtr L, int index)
  {
    return this.getCsObj(L, index, XLua.LuaDLL.Lua.xlua_tocsobj_fast(L, index));
  }

  internal void ReleaseCSObj(IntPtr L, int index)
  {
    int index1 = XLua.LuaDLL.Lua.xlua_tocsobj_safe(L, index);
    if (index1 == -1)
      return;
    object key = this.objects.Replace(index1, (object) null);
    if (key == null || !this.reverseMap.ContainsKey(key))
      return;
    this.reverseMap.Remove(key);
  }

  internal lua_CSFunction GetFixCSFunction(int index) => this.fix_cs_functions[index];

  internal void PushFixCSFunction(IntPtr L, lua_CSFunction func)
  {
    if (func == null)
    {
      XLua.LuaDLL.Lua.lua_pushnil(L);
    }
    else
    {
      XLua.LuaDLL.Lua.xlua_pushinteger(L, this.fix_cs_functions.Count);
      this.fix_cs_functions.Add(func);
      XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, this.metaFunctions.FixCSFunctionWraper, 1);
    }
  }

  internal object[] popValues(IntPtr L, int oldTop)
  {
    int num = XLua.LuaDLL.Lua.lua_gettop(L);
    if (oldTop == num)
      return (object[]) null;
    ArrayList arrayList = new ArrayList();
    for (int index = oldTop + 1; index <= num; ++index)
      arrayList.Add(this.GetObject(L, index));
    XLua.LuaDLL.Lua.lua_settop(L, oldTop);
    return arrayList.ToArray();
  }

  internal object[] popValues(IntPtr L, int oldTop, System.Type[] popTypes)
  {
    int num = XLua.LuaDLL.Lua.lua_gettop(L);
    if (oldTop == num)
      return (object[]) null;
    ArrayList arrayList = new ArrayList();
    int index1 = !(popTypes[0] == typeof (void)) ? 0 : 1;
    for (int index2 = oldTop + 1; index2 <= num; ++index2)
    {
      arrayList.Add(this.GetObject(L, index2, popTypes[index1]));
      ++index1;
    }
    XLua.LuaDLL.Lua.lua_settop(L, oldTop);
    return arrayList.ToArray();
  }

  private void registerCustomOp(
    System.Type type,
    ObjectTranslator.PushCSObject push,
    ObjectTranslator.GetCSObject get,
    ObjectTranslator.UpdateCSObject update)
  {
    if (push != null)
      this.custom_push_funcs.Add(type, push);
    if (get != null)
      this.custom_get_funcs.Add(type, get);
    if (update == null)
      return;
    this.custom_update_funcs.Add(type, update);
  }

  public bool HasCustomOp(System.Type type) => this.custom_push_funcs.ContainsKey(type);

  private bool tryGetPushFuncByType<T>(System.Type type, out T func) where T : class
  {
    if (this.push_func_with_type == null)
      this.push_func_with_type = new Dictionary<System.Type, Delegate>()
      {
        {
          typeof (int),
          (Delegate) new Action<IntPtr, int>(XLua.LuaDLL.Lua.xlua_pushinteger)
        },
        {
          typeof (double),
          (Delegate) new Action<IntPtr, double>(XLua.LuaDLL.Lua.lua_pushnumber)
        },
        {
          typeof (string),
          (Delegate) new Action<IntPtr, string>(XLua.LuaDLL.Lua.lua_pushstring)
        },
        {
          typeof (byte[]),
          (Delegate) new Action<IntPtr, byte[]>(XLua.LuaDLL.Lua.lua_pushstring)
        },
        {
          typeof (bool),
          (Delegate) new Action<IntPtr, bool>(XLua.LuaDLL.Lua.lua_pushboolean)
        },
        {
          typeof (long),
          (Delegate) new Action<IntPtr, long>(XLua.LuaDLL.Lua.lua_pushint64)
        },
        {
          typeof (ulong),
          (Delegate) new Action<IntPtr, ulong>(XLua.LuaDLL.Lua.lua_pushuint64)
        },
        {
          typeof (IntPtr),
          (Delegate) new Action<IntPtr, IntPtr>(XLua.LuaDLL.Lua.lua_pushlightuserdata)
        },
        {
          typeof (Decimal),
          (Delegate) new Action<IntPtr, Decimal>(this.PushDecimal)
        },
        {
          typeof (byte),
          (Delegate) ((L, v) => XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) v))
        },
        {
          typeof (sbyte),
          (Delegate) ((L, v) => XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) v))
        },
        {
          typeof (char),
          (Delegate) ((L, v) => XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) v))
        },
        {
          typeof (short),
          (Delegate) ((L, v) => XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) v))
        },
        {
          typeof (ushort),
          (Delegate) ((L, v) => XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) v))
        },
        {
          typeof (uint),
          (Delegate) new Action<IntPtr, uint>(XLua.LuaDLL.Lua.xlua_pushuint)
        },
        {
          typeof (float),
          (Delegate) ((L, v) => XLua.LuaDLL.Lua.lua_pushnumber(L, (double) v))
        }
      };
    Delegate @delegate;
    if (this.push_func_with_type.TryGetValue(type, out @delegate))
    {
      func = @delegate as T;
      return true;
    }
    func = default (T);
    return false;
  }

  private bool tryGetGetFuncByType<T>(System.Type type, out T func) where T : class
  {
    if (this.get_func_with_type == null)
      this.get_func_with_type = new Dictionary<System.Type, Delegate>()
      {
        {
          typeof (int),
          (Delegate) new Func<IntPtr, int, int>(XLua.LuaDLL.Lua.xlua_tointeger)
        },
        {
          typeof (double),
          (Delegate) new Func<IntPtr, int, double>(XLua.LuaDLL.Lua.lua_tonumber)
        },
        {
          typeof (string),
          (Delegate) new Func<IntPtr, int, string>(XLua.LuaDLL.Lua.lua_tostring)
        },
        {
          typeof (byte[]),
          (Delegate) new Func<IntPtr, int, byte[]>(XLua.LuaDLL.Lua.lua_tobytes)
        },
        {
          typeof (bool),
          (Delegate) new Func<IntPtr, int, bool>(XLua.LuaDLL.Lua.lua_toboolean)
        },
        {
          typeof (long),
          (Delegate) new Func<IntPtr, int, long>(XLua.LuaDLL.Lua.lua_toint64)
        },
        {
          typeof (ulong),
          (Delegate) new Func<IntPtr, int, ulong>(XLua.LuaDLL.Lua.lua_touint64)
        },
        {
          typeof (IntPtr),
          (Delegate) new Func<IntPtr, int, IntPtr>(XLua.LuaDLL.Lua.lua_touserdata)
        },
        {
          typeof (Decimal),
          (Delegate) ((L, idx) =>
          {
            Decimal val;
            this.Get(L, idx, out val);
            return val;
          })
        },
        {
          typeof (byte),
          (Delegate) ((L, idx) => (byte) XLua.LuaDLL.Lua.xlua_tointeger(L, idx))
        },
        {
          typeof (sbyte),
          (Delegate) ((L, idx) => (sbyte) XLua.LuaDLL.Lua.xlua_tointeger(L, idx))
        },
        {
          typeof (char),
          (Delegate) ((L, idx) => (char) XLua.LuaDLL.Lua.xlua_tointeger(L, idx))
        },
        {
          typeof (short),
          (Delegate) ((L, idx) => (short) XLua.LuaDLL.Lua.xlua_tointeger(L, idx))
        },
        {
          typeof (ushort),
          (Delegate) ((L, idx) => (ushort) XLua.LuaDLL.Lua.xlua_tointeger(L, idx))
        },
        {
          typeof (uint),
          (Delegate) new Func<IntPtr, int, uint>(XLua.LuaDLL.Lua.xlua_touint)
        },
        {
          typeof (float),
          (Delegate) ((L, idx) => (float) XLua.LuaDLL.Lua.lua_tonumber(L, idx))
        }
      };
    Delegate @delegate;
    if (this.get_func_with_type.TryGetValue(type, out @delegate))
    {
      func = @delegate as T;
      return true;
    }
    func = default (T);
    return false;
  }

  public void RegisterPushAndGetAndUpdate<T>(
    Action<IntPtr, T> push,
    ObjectTranslator.GetFunc<T> get,
    Action<IntPtr, int, T> update)
  {
    System.Type type = typeof (T);
    if (this.tryGetPushFuncByType<Action<IntPtr, T>>(type, out Action<IntPtr, T> _) || this.tryGetGetFuncByType<Func<IntPtr, int, T>>(type, out Func<IntPtr, int, T> _))
      throw new InvalidOperationException($"push or get of {type?.ToString()} has register!");
    this.push_func_with_type.Add(type, (Delegate) push);
    this.get_func_with_type.Add(type, (Delegate) ((L, idx) =>
    {
      T val;
      get(L, idx, out val);
      return val;
    }));
    this.registerCustomOp(type, (ObjectTranslator.PushCSObject) ((L, obj) => push(L, (T) obj)), (ObjectTranslator.GetCSObject) ((L, idx) =>
    {
      T val;
      get(L, idx, out val);
      return (object) val;
    }), (ObjectTranslator.UpdateCSObject) ((L, idx, obj) => update(L, idx, (T) obj)));
  }

  public void RegisterCaster<T>(ObjectTranslator.GetFunc<T> get)
  {
    this.objectCasters.AddCaster(typeof (T), (ObjectCast) ((L, idx, o) =>
    {
      T val;
      get(L, idx, out val);
      return (object) val;
    }));
  }

  public void PushDecimal(IntPtr L, Decimal val)
  {
    if (this.decimal_type_id == -1)
      this.decimal_type_id = this.getTypeId(L, typeof (Decimal), out bool _);
    if (!CopyByValue.Pack(XLua.LuaDLL.Lua.xlua_pushstruct(L, 16U /*0x10*/, this.decimal_type_id), 0, val))
      throw new Exception("pack fail for decimal ,value=" + val.ToString());
  }

  public bool IsDecimal(IntPtr L, int index)
  {
    return this.decimal_type_id != -1 && XLua.LuaDLL.Lua.xlua_gettypeid(L, index) == this.decimal_type_id;
  }

  public Decimal GetDecimal(IntPtr L, int index)
  {
    Decimal val;
    this.Get(L, index, out val);
    return val;
  }

  public void Get(IntPtr L, int index, out Decimal val)
  {
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, index);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        if (XLua.LuaDLL.Lua.lua_isint64(L, index))
        {
          val = (Decimal) XLua.LuaDLL.Lua.lua_toint64(L, index);
          break;
        }
        val = (Decimal) XLua.LuaDLL.Lua.lua_tonumber(L, index);
        break;
      case LuaTypes.LUA_TUSERDATA:
        if (XLua.LuaDLL.Lua.xlua_gettypeid(L, index) != this.decimal_type_id)
          throw new Exception("invalid userdata for decimal!");
        if (CopyByValue.UnPack(XLua.LuaDLL.Lua.lua_touserdata(L, index), 0, out val))
          break;
        throw new Exception("unpack decimal fail!");
      default:
        throw new Exception("invalid lua value for decimal, LuaType=" + luaTypes.ToString());
    }
  }

  private class IniterAdderUnityEngineVector2
  {
    static IniterAdderUnityEngineVector2()
    {
      LuaEnv.AddIniter(new Action<LuaEnv, ObjectTranslator>(ObjectTranslator.IniterAdderUnityEngineVector2.Init));
    }

    private static void Init(LuaEnv luaenv, ObjectTranslator translator)
    {
      translator.RegisterPushAndGetAndUpdate<Vector2>(new Action<IntPtr, Vector2>(translator.PushUnityEngineVector2), new ObjectTranslator.GetFunc<Vector2>(translator.Get), new Action<IntPtr, int, Vector2>(translator.UpdateUnityEngineVector2));
      translator.RegisterPushAndGetAndUpdate<Vector3>(new Action<IntPtr, Vector3>(translator.PushUnityEngineVector3), new ObjectTranslator.GetFunc<Vector3>(translator.Get), new Action<IntPtr, int, Vector3>(translator.UpdateUnityEngineVector3));
      translator.RegisterPushAndGetAndUpdate<Vector4>(new Action<IntPtr, Vector4>(translator.PushUnityEngineVector4), new ObjectTranslator.GetFunc<Vector4>(translator.Get), new Action<IntPtr, int, Vector4>(translator.UpdateUnityEngineVector4));
      translator.RegisterPushAndGetAndUpdate<Color>(new Action<IntPtr, Color>(translator.PushUnityEngineColor), new ObjectTranslator.GetFunc<Color>(translator.Get), new Action<IntPtr, int, Color>(translator.UpdateUnityEngineColor));
      translator.RegisterPushAndGetAndUpdate<Quaternion>(new Action<IntPtr, Quaternion>(translator.PushUnityEngineQuaternion), new ObjectTranslator.GetFunc<Quaternion>(translator.Get), new Action<IntPtr, int, Quaternion>(translator.UpdateUnityEngineQuaternion));
      translator.RegisterPushAndGetAndUpdate<Ray>(new Action<IntPtr, Ray>(translator.PushUnityEngineRay), new ObjectTranslator.GetFunc<Ray>(translator.Get), new Action<IntPtr, int, Ray>(translator.UpdateUnityEngineRay));
      translator.RegisterPushAndGetAndUpdate<Bounds>(new Action<IntPtr, Bounds>(translator.PushUnityEngineBounds), new ObjectTranslator.GetFunc<Bounds>(translator.Get), new Action<IntPtr, int, Bounds>(translator.UpdateUnityEngineBounds));
      translator.RegisterPushAndGetAndUpdate<Ray2D>(new Action<IntPtr, Ray2D>(translator.PushUnityEngineRay2D), new ObjectTranslator.GetFunc<Ray2D>(translator.Get), new Action<IntPtr, int, Ray2D>(translator.UpdateUnityEngineRay2D));
      translator.RegisterPushAndGetAndUpdate<CharaAccessoryData>(new Action<IntPtr, CharaAccessoryData>(translator.PushUIThreeDimensionalCharaAccessoryData), new ObjectTranslator.GetFunc<CharaAccessoryData>(translator.Get), new Action<IntPtr, int, CharaAccessoryData>(translator.UpdateUIThreeDimensionalCharaAccessoryData));
      translator.RegisterPushAndGetAndUpdate<CharaModData>(new Action<IntPtr, CharaModData>(translator.PushTPSLuaCharaModData), new ObjectTranslator.GetFunc<CharaModData>(translator.Get), new Action<IntPtr, int, CharaModData>(translator.UpdateTPSLuaCharaModData));
      translator.RegisterPushAndGetAndUpdate<RivenAttribute>(new Action<IntPtr, RivenAttribute>(translator.PushTPSLuaRivenAttribute), new ObjectTranslator.GetFunc<RivenAttribute>(translator.Get), new Action<IntPtr, int, RivenAttribute>(translator.UpdateTPSLuaRivenAttribute));
      translator.RegisterPushAndGetAndUpdate<BuildItemData>(new Action<IntPtr, BuildItemData>(translator.PushTPSLuaBuildItemData), new ObjectTranslator.GetFunc<BuildItemData>(translator.Get), new Action<IntPtr, int, BuildItemData>(translator.UpdateTPSLuaBuildItemData));
      translator.RegisterPushAndGetAndUpdate<TPS.Lua.QuestData>(new Action<IntPtr, TPS.Lua.QuestData>(translator.PushTPSLuaQuestData), new ObjectTranslator.GetFunc<TPS.Lua.QuestData>(translator.Get), new Action<IntPtr, int, TPS.Lua.QuestData>(translator.UpdateTPSLuaQuestData));
      translator.RegisterPushAndGetAndUpdate<SkillTreeData>(new Action<IntPtr, SkillTreeData>(translator.PushTPSLuaSkillTreeData), new ObjectTranslator.GetFunc<SkillTreeData>(translator.Get), new Action<IntPtr, int, SkillTreeData>(translator.UpdateTPSLuaSkillTreeData));
      translator.RegisterPushAndGetAndUpdate<SimpleItemData>(new Action<IntPtr, SimpleItemData>(translator.PushTPSLuaSimpleItemData), new ObjectTranslator.GetFunc<SimpleItemData>(translator.Get), new Action<IntPtr, int, SimpleItemData>(translator.UpdateTPSLuaSimpleItemData));
      translator.RegisterPushAndGetAndUpdate<UnitFinalOutAttrResult>(new Action<IntPtr, UnitFinalOutAttrResult>(translator.PushTPSLuaUnitFinalOutAttrResult), new ObjectTranslator.GetFunc<UnitFinalOutAttrResult>(translator.Get), new Action<IntPtr, int, UnitFinalOutAttrResult>(translator.UpdateTPSLuaUnitFinalOutAttrResult));
      translator.RegisterPushAndGetAndUpdate<KeywordBtnType>(new Action<IntPtr, KeywordBtnType>(translator.PushKeywordBtnType), new ObjectTranslator.GetFunc<KeywordBtnType>(translator.Get), new Action<IntPtr, int, KeywordBtnType>(translator.UpdateKeywordBtnType));
      translator.RegisterPushAndGetAndUpdate<KeywordOperateType>(new Action<IntPtr, KeywordOperateType>(translator.PushKeywordOperateType), new ObjectTranslator.GetFunc<KeywordOperateType>(translator.Get), new Action<IntPtr, int, KeywordOperateType>(translator.UpdateKeywordOperateType));
      translator.RegisterPushAndGetAndUpdate<GuideTipsType>(new Action<IntPtr, GuideTipsType>(translator.PushGuideTipsType), new ObjectTranslator.GetFunc<GuideTipsType>(translator.Get), new Action<IntPtr, int, GuideTipsType>(translator.UpdateGuideTipsType));
      translator.RegisterPushAndGetAndUpdate<CursorFlag>(new Action<IntPtr, CursorFlag>(translator.PushCursorFlag), new ObjectTranslator.GetFunc<CursorFlag>(translator.Get), new Action<IntPtr, int, CursorFlag>(translator.UpdateCursorFlag));
      translator.RegisterPushAndGetAndUpdate<AnimType>(new Action<IntPtr, AnimType>(translator.PushAnimType), new ObjectTranslator.GetFunc<AnimType>(translator.Get), new Action<IntPtr, int, AnimType>(translator.UpdateAnimType));
      translator.RegisterPushAndGetAndUpdate<InterpType>(new Action<IntPtr, InterpType>(translator.PushInterpType), new ObjectTranslator.GetFunc<InterpType>(translator.Get), new Action<IntPtr, int, InterpType>(translator.UpdateInterpType));
      translator.RegisterPushAndGetAndUpdate<InputUIEventType>(new Action<IntPtr, InputUIEventType>(translator.PushInputUIEventType), new ObjectTranslator.GetFunc<InputUIEventType>(translator.Get), new Action<IntPtr, int, InputUIEventType>(translator.UpdateInputUIEventType));
      translator.RegisterPushAndGetAndUpdate<TestEnum>(new Action<IntPtr, TestEnum>(translator.PushTutorialTestEnum), new ObjectTranslator.GetFunc<TestEnum>(translator.Get), new Action<IntPtr, int, TestEnum>(translator.UpdateTutorialTestEnum));
      translator.RegisterPushAndGetAndUpdate<AnimationMode>(new Action<IntPtr, AnimationMode>(translator.PushUIThreeDimensionalAnimationMode), new ObjectTranslator.GetFunc<AnimationMode>(translator.Get), new Action<IntPtr, int, AnimationMode>(translator.UpdateUIThreeDimensionalAnimationMode));
      translator.RegisterPushAndGetAndUpdate<DroneType>(new Action<IntPtr, DroneType>(translator.PushTPSDataDroneType), new ObjectTranslator.GetFunc<DroneType>(translator.Get), new Action<IntPtr, int, DroneType>(translator.UpdateTPSDataDroneType));
      translator.RegisterPushAndGetAndUpdate<EnmType>(new Action<IntPtr, EnmType>(translator.PushTPSDataEnmType), new ObjectTranslator.GetFunc<EnmType>(translator.Get), new Action<IntPtr, int, EnmType>(translator.UpdateTPSDataEnmType));
      translator.RegisterPushAndGetAndUpdate<CampEnmType>(new Action<IntPtr, CampEnmType>(translator.PushTPSDataCampEnmType), new ObjectTranslator.GetFunc<CampEnmType>(translator.Get), new Action<IntPtr, int, CampEnmType>(translator.UpdateTPSDataCampEnmType));
      translator.RegisterPushAndGetAndUpdate<SkillTag>(new Action<IntPtr, SkillTag>(translator.PushTPSDataSkillTag), new ObjectTranslator.GetFunc<SkillTag>(translator.Get), new Action<IntPtr, int, SkillTag>(translator.UpdateTPSDataSkillTag));
      translator.RegisterPushAndGetAndUpdate<InkTag>(new Action<IntPtr, InkTag>(translator.PushTPSDataInkTag), new ObjectTranslator.GetFunc<InkTag>(translator.Get), new Action<IntPtr, int, InkTag>(translator.UpdateTPSDataInkTag));
      translator.RegisterPushAndGetAndUpdate<SceneCategory>(new Action<IntPtr, SceneCategory>(translator.PushTPSDataSceneCategory), new ObjectTranslator.GetFunc<SceneCategory>(translator.Get), new Action<IntPtr, int, SceneCategory>(translator.UpdateTPSDataSceneCategory));
      translator.RegisterPushAndGetAndUpdate<SortKey>(new Action<IntPtr, SortKey>(translator.PushTPSDataSortKey), new ObjectTranslator.GetFunc<SortKey>(translator.Get), new Action<IntPtr, int, SortKey>(translator.UpdateTPSDataSortKey));
      translator.RegisterPushAndGetAndUpdate<SceneType>(new Action<IntPtr, SceneType>(translator.PushTPSDataSceneType), new ObjectTranslator.GetFunc<SceneType>(translator.Get), new Action<IntPtr, int, SceneType>(translator.UpdateTPSDataSceneType));
      translator.RegisterPushAndGetAndUpdate<SkillModule>(new Action<IntPtr, SkillModule>(translator.PushTPSDataSkillModule), new ObjectTranslator.GetFunc<SkillModule>(translator.Get), new Action<IntPtr, int, SkillModule>(translator.UpdateTPSDataSkillModule));
      translator.RegisterPushAndGetAndUpdate<SkillInteractive>(new Action<IntPtr, SkillInteractive>(translator.PushTPSDataSkillInteractive), new ObjectTranslator.GetFunc<SkillInteractive>(translator.Get), new Action<IntPtr, int, SkillInteractive>(translator.UpdateTPSDataSkillInteractive));
      translator.RegisterPushAndGetAndUpdate<SkillCost>(new Action<IntPtr, SkillCost>(translator.PushTPSDataSkillCost), new ObjectTranslator.GetFunc<SkillCost>(translator.Get), new Action<IntPtr, int, SkillCost>(translator.UpdateTPSDataSkillCost));
      translator.RegisterPushAndGetAndUpdate<ModCardTrait>(new Action<IntPtr, ModCardTrait>(translator.PushTPSDataModCardTrait), new ObjectTranslator.GetFunc<ModCardTrait>(translator.Get), new Action<IntPtr, int, ModCardTrait>(translator.UpdateTPSDataModCardTrait));
      translator.RegisterPushAndGetAndUpdate<BPQuestType>(new Action<IntPtr, BPQuestType>(translator.PushTPSDataBPQuestType), new ObjectTranslator.GetFunc<BPQuestType>(translator.Get), new Action<IntPtr, int, BPQuestType>(translator.UpdateTPSDataBPQuestType));
      translator.RegisterPushAndGetAndUpdate<BountyType>(new Action<IntPtr, BountyType>(translator.PushTPSDataBountyType), new ObjectTranslator.GetFunc<BountyType>(translator.Get), new Action<IntPtr, int, BountyType>(translator.UpdateTPSDataBountyType));
      translator.RegisterPushAndGetAndUpdate<LandMarkType>(new Action<IntPtr, LandMarkType>(translator.PushTPSDataLandMarkType), new ObjectTranslator.GetFunc<LandMarkType>(translator.Get), new Action<IntPtr, int, LandMarkType>(translator.UpdateTPSDataLandMarkType));
      translator.RegisterPushAndGetAndUpdate<MarketShowCategory>(new Action<IntPtr, MarketShowCategory>(translator.PushTPSDataMarketShowCategory), new ObjectTranslator.GetFunc<MarketShowCategory>(translator.Get), new Action<IntPtr, int, MarketShowCategory>(translator.UpdateTPSDataMarketShowCategory));
      translator.RegisterPushAndGetAndUpdate<FilterType>(new Action<IntPtr, FilterType>(translator.PushTPSDataFilterType), new ObjectTranslator.GetFunc<FilterType>(translator.Get), new Action<IntPtr, int, FilterType>(translator.UpdateTPSDataFilterType));
      translator.RegisterPushAndGetAndUpdate<SupportGroup>(new Action<IntPtr, SupportGroup>(translator.PushTPSDataSupportGroup), new ObjectTranslator.GetFunc<SupportGroup>(translator.Get), new Action<IntPtr, int, SupportGroup>(translator.UpdateTPSDataSupportGroup));
      translator.RegisterPushAndGetAndUpdate<EventTypeSystem>(new Action<IntPtr, EventTypeSystem>(translator.PushTPSDataEventTypeSystem), new ObjectTranslator.GetFunc<EventTypeSystem>(translator.Get), new Action<IntPtr, int, EventTypeSystem>(translator.UpdateTPSDataEventTypeSystem));
      translator.RegisterPushAndGetAndUpdate<EventStyle>(new Action<IntPtr, EventStyle>(translator.PushTPSDataEventStyle), new ObjectTranslator.GetFunc<EventStyle>(translator.Get), new Action<IntPtr, int, EventStyle>(translator.UpdateTPSDataEventStyle));
      translator.RegisterPushAndGetAndUpdate<EventInfiniteTimeType>(new Action<IntPtr, EventInfiniteTimeType>(translator.PushTPSDataEventInfiniteTimeType), new ObjectTranslator.GetFunc<EventInfiniteTimeType>(translator.Get), new Action<IntPtr, int, EventInfiniteTimeType>(translator.UpdateTPSDataEventInfiniteTimeType));
      translator.RegisterPushAndGetAndUpdate<AfkTowerType>(new Action<IntPtr, AfkTowerType>(translator.PushTPSDataAfkTowerType), new ObjectTranslator.GetFunc<AfkTowerType>(translator.Get), new Action<IntPtr, int, AfkTowerType>(translator.UpdateTPSDataAfkTowerType));
      translator.RegisterPushAndGetAndUpdate<AfkTowerGroupType>(new Action<IntPtr, AfkTowerGroupType>(translator.PushTPSDataAfkTowerGroupType), new ObjectTranslator.GetFunc<AfkTowerGroupType>(translator.Get), new Action<IntPtr, int, AfkTowerGroupType>(translator.UpdateTPSDataAfkTowerGroupType));
      translator.RegisterPushAndGetAndUpdate<TechTreeBuffType>(new Action<IntPtr, TechTreeBuffType>(translator.PushTPSDataTechTreeBuffType), new ObjectTranslator.GetFunc<TechTreeBuffType>(translator.Get), new Action<IntPtr, int, TechTreeBuffType>(translator.UpdateTPSDataTechTreeBuffType));
      translator.RegisterPushAndGetAndUpdate<ModType>(new Action<IntPtr, ModType>(translator.PushTPSDataModType), new ObjectTranslator.GetFunc<ModType>(translator.Get), new Action<IntPtr, int, ModType>(translator.UpdateTPSDataModType));
      translator.RegisterPushAndGetAndUpdate<ModCategory>(new Action<IntPtr, ModCategory>(translator.PushTPSDataModCategory), new ObjectTranslator.GetFunc<ModCategory>(translator.Get), new Action<IntPtr, int, ModCategory>(translator.UpdateTPSDataModCategory));
      translator.RegisterPushAndGetAndUpdate<ModSlotType>(new Action<IntPtr, ModSlotType>(translator.PushTPSDataModSlotType), new ObjectTranslator.GetFunc<ModSlotType>(translator.Get), new Action<IntPtr, int, ModSlotType>(translator.UpdateTPSDataModSlotType));
      translator.RegisterPushAndGetAndUpdate<BuffType>(new Action<IntPtr, BuffType>(translator.PushTPSDataBuffType), new ObjectTranslator.GetFunc<BuffType>(translator.Get), new Action<IntPtr, int, BuffType>(translator.UpdateTPSDataBuffType));
      translator.RegisterPushAndGetAndUpdate<BuffCategory>(new Action<IntPtr, BuffCategory>(translator.PushTPSDataBuffCategory), new ObjectTranslator.GetFunc<BuffCategory>(translator.Get), new Action<IntPtr, int, BuffCategory>(translator.UpdateTPSDataBuffCategory));
      translator.RegisterPushAndGetAndUpdate<StateType>(new Action<IntPtr, StateType>(translator.PushTPSDataStateType), new ObjectTranslator.GetFunc<StateType>(translator.Get), new Action<IntPtr, int, StateType>(translator.UpdateTPSDataStateType));
      translator.RegisterPushAndGetAndUpdate<BuffFlag>(new Action<IntPtr, BuffFlag>(translator.PushTPSDataBuffFlag), new ObjectTranslator.GetFunc<BuffFlag>(translator.Get), new Action<IntPtr, int, BuffFlag>(translator.UpdateTPSDataBuffFlag));
      translator.RegisterPushAndGetAndUpdate<BuffTag>(new Action<IntPtr, BuffTag>(translator.PushTPSDataBuffTag), new ObjectTranslator.GetFunc<BuffTag>(translator.Get), new Action<IntPtr, int, BuffTag>(translator.UpdateTPSDataBuffTag));
      translator.RegisterPushAndGetAndUpdate<SkillAnimationType>(new Action<IntPtr, SkillAnimationType>(translator.PushTPSDataSkillAnimationType), new ObjectTranslator.GetFunc<SkillAnimationType>(translator.Get), new Action<IntPtr, int, SkillAnimationType>(translator.UpdateTPSDataSkillAnimationType));
      translator.RegisterPushAndGetAndUpdate<MaterialType>(new Action<IntPtr, MaterialType>(translator.PushTPSDataMaterialType), new ObjectTranslator.GetFunc<MaterialType>(translator.Get), new Action<IntPtr, int, MaterialType>(translator.UpdateTPSDataMaterialType));
      translator.RegisterPushAndGetAndUpdate<StoryContinue>(new Action<IntPtr, StoryContinue>(translator.PushTPSDataStoryContinue), new ObjectTranslator.GetFunc<StoryContinue>(translator.Get), new Action<IntPtr, int, StoryContinue>(translator.UpdateTPSDataStoryContinue));
      translator.RegisterPushAndGetAndUpdate<LevelContinue>(new Action<IntPtr, LevelContinue>(translator.PushTPSDataLevelContinue), new ObjectTranslator.GetFunc<LevelContinue>(translator.Get), new Action<IntPtr, int, LevelContinue>(translator.UpdateTPSDataLevelContinue));
      translator.RegisterPushAndGetAndUpdate<CollectionType>(new Action<IntPtr, CollectionType>(translator.PushTPSDataCollectionType), new ObjectTranslator.GetFunc<CollectionType>(translator.Get), new Action<IntPtr, int, CollectionType>(translator.UpdateTPSDataCollectionType));
      translator.RegisterPushAndGetAndUpdate<EntryType>(new Action<IntPtr, EntryType>(translator.PushTPSDataEntryType), new ObjectTranslator.GetFunc<EntryType>(translator.Get), new Action<IntPtr, int, EntryType>(translator.UpdateTPSDataEntryType));
      translator.RegisterPushAndGetAndUpdate<EntrySubType>(new Action<IntPtr, EntrySubType>(translator.PushTPSDataEntrySubType), new ObjectTranslator.GetFunc<EntrySubType>(translator.Get), new Action<IntPtr, int, EntrySubType>(translator.UpdateTPSDataEntrySubType));
      translator.RegisterPushAndGetAndUpdate<AttributeType>(new Action<IntPtr, AttributeType>(translator.PushTPSDataAttributeType), new ObjectTranslator.GetFunc<AttributeType>(translator.Get), new Action<IntPtr, int, AttributeType>(translator.UpdateTPSDataAttributeType));
      translator.RegisterPushAndGetAndUpdate<TimeCostEnergy>(new Action<IntPtr, TimeCostEnergy>(translator.PushTPSDataTimeCostEnergy), new ObjectTranslator.GetFunc<TimeCostEnergy>(translator.Get), new Action<IntPtr, int, TimeCostEnergy>(translator.UpdateTPSDataTimeCostEnergy));
      translator.RegisterPushAndGetAndUpdate<TimeEnterCD>(new Action<IntPtr, TimeEnterCD>(translator.PushTPSDataTimeEnterCD), new ObjectTranslator.GetFunc<TimeEnterCD>(translator.Get), new Action<IntPtr, int, TimeEnterCD>(translator.UpdateTPSDataTimeEnterCD));
      translator.RegisterPushAndGetAndUpdate<CheatAddExpType>(new Action<IntPtr, CheatAddExpType>(translator.PushTPSDataCheatAddExpType), new ObjectTranslator.GetFunc<CheatAddExpType>(translator.Get), new Action<IntPtr, int, CheatAddExpType>(translator.UpdateTPSDataCheatAddExpType));
      translator.RegisterPushAndGetAndUpdate<PlayerAttributeType>(new Action<IntPtr, PlayerAttributeType>(translator.PushTPSDataPlayerAttributeType), new ObjectTranslator.GetFunc<PlayerAttributeType>(translator.Get), new Action<IntPtr, int, PlayerAttributeType>(translator.UpdateTPSDataPlayerAttributeType));
      translator.RegisterPushAndGetAndUpdate<Cardgroup>(new Action<IntPtr, Cardgroup>(translator.PushTPSDataCardgroup), new ObjectTranslator.GetFunc<Cardgroup>(translator.Get), new Action<IntPtr, int, Cardgroup>(translator.UpdateTPSDataCardgroup));
      translator.RegisterPushAndGetAndUpdate<AchievementType>(new Action<IntPtr, AchievementType>(translator.PushTPSDataAchievementType), new ObjectTranslator.GetFunc<AchievementType>(translator.Get), new Action<IntPtr, int, AchievementType>(translator.UpdateTPSDataAchievementType));
      translator.RegisterPushAndGetAndUpdate<TPSData.QuestType>(new Action<IntPtr, TPSData.QuestType>(translator.PushTPSDataQuestType), new ObjectTranslator.GetFunc<TPSData.QuestType>(translator.Get), new Action<IntPtr, int, TPSData.QuestType>(translator.UpdateTPSDataQuestType));
      translator.RegisterPushAndGetAndUpdate<QuestCategory>(new Action<IntPtr, QuestCategory>(translator.PushTPSDataQuestCategory), new ObjectTranslator.GetFunc<QuestCategory>(translator.Get), new Action<IntPtr, int, QuestCategory>(translator.UpdateTPSDataQuestCategory));
      translator.RegisterPushAndGetAndUpdate<ConditionTag>(new Action<IntPtr, ConditionTag>(translator.PushTPSDataConditionTag), new ObjectTranslator.GetFunc<ConditionTag>(translator.Get), new Action<IntPtr, int, ConditionTag>(translator.UpdateTPSDataConditionTag));
      translator.RegisterPushAndGetAndUpdate<DungeonType>(new Action<IntPtr, DungeonType>(translator.PushTPSDataDungeonType), new ObjectTranslator.GetFunc<DungeonType>(translator.Get), new Action<IntPtr, int, DungeonType>(translator.UpdateTPSDataDungeonType));
      translator.RegisterPushAndGetAndUpdate<DungeonStyle>(new Action<IntPtr, DungeonStyle>(translator.PushTPSDataDungeonStyle), new ObjectTranslator.GetFunc<DungeonStyle>(translator.Get), new Action<IntPtr, int, DungeonStyle>(translator.UpdateTPSDataDungeonStyle));
      translator.RegisterPushAndGetAndUpdate<BrandType>(new Action<IntPtr, BrandType>(translator.PushTPSDataBrandType), new ObjectTranslator.GetFunc<BrandType>(translator.Get), new Action<IntPtr, int, BrandType>(translator.UpdateTPSDataBrandType));
      translator.RegisterPushAndGetAndUpdate<ActionTag>(new Action<IntPtr, ActionTag>(translator.PushTPSDataActionTag), new ObjectTranslator.GetFunc<ActionTag>(translator.Get), new Action<IntPtr, int, ActionTag>(translator.UpdateTPSDataActionTag));
      translator.RegisterPushAndGetAndUpdate<MonitorName>(new Action<IntPtr, MonitorName>(translator.PushTPSDataMonitorName), new ObjectTranslator.GetFunc<MonitorName>(translator.Get), new Action<IntPtr, int, MonitorName>(translator.UpdateTPSDataMonitorName));
      translator.RegisterPushAndGetAndUpdate<AchieveCategory>(new Action<IntPtr, AchieveCategory>(translator.PushTPSDataAchieveCategory), new ObjectTranslator.GetFunc<AchieveCategory>(translator.Get), new Action<IntPtr, int, AchieveCategory>(translator.UpdateTPSDataAchieveCategory));
      translator.RegisterPushAndGetAndUpdate<StatsCategory>(new Action<IntPtr, StatsCategory>(translator.PushTPSDataStatsCategory), new ObjectTranslator.GetFunc<StatsCategory>(translator.Get), new Action<IntPtr, int, StatsCategory>(translator.UpdateTPSDataStatsCategory));
      translator.RegisterPushAndGetAndUpdate<ShadowEffect>(new Action<IntPtr, ShadowEffect>(translator.PushTPSDataShadowEffect), new ObjectTranslator.GetFunc<ShadowEffect>(translator.Get), new Action<IntPtr, int, ShadowEffect>(translator.UpdateTPSDataShadowEffect));
      translator.RegisterPushAndGetAndUpdate<TutorialCondition>(new Action<IntPtr, TutorialCondition>(translator.PushTPSDataTutorialCondition), new ObjectTranslator.GetFunc<TutorialCondition>(translator.Get), new Action<IntPtr, int, TutorialCondition>(translator.UpdateTPSDataTutorialCondition));
      translator.RegisterPushAndGetAndUpdate<RandomType>(new Action<IntPtr, RandomType>(translator.PushTPSDataRandomType), new ObjectTranslator.GetFunc<RandomType>(translator.Get), new Action<IntPtr, int, RandomType>(translator.UpdateTPSDataRandomType));
      translator.RegisterPushAndGetAndUpdate<SizeType>(new Action<IntPtr, SizeType>(translator.PushTPSDataSizeType), new ObjectTranslator.GetFunc<SizeType>(translator.Get), new Action<IntPtr, int, SizeType>(translator.UpdateTPSDataSizeType));
      translator.RegisterPushAndGetAndUpdate<RaceType>(new Action<IntPtr, RaceType>(translator.PushTPSDataRaceType), new ObjectTranslator.GetFunc<RaceType>(translator.Get), new Action<IntPtr, int, RaceType>(translator.UpdateTPSDataRaceType));
      translator.RegisterPushAndGetAndUpdate<ElementFlag>(new Action<IntPtr, ElementFlag>(translator.PushTPSDataElementFlag), new ObjectTranslator.GetFunc<ElementFlag>(translator.Get), new Action<IntPtr, int, ElementFlag>(translator.UpdateTPSDataElementFlag));
      translator.RegisterPushAndGetAndUpdate<ElementType>(new Action<IntPtr, ElementType>(translator.PushTPSDataElementType), new ObjectTranslator.GetFunc<ElementType>(translator.Get), new Action<IntPtr, int, ElementType>(translator.UpdateTPSDataElementType));
      translator.RegisterPushAndGetAndUpdate<DmgTag>(new Action<IntPtr, DmgTag>(translator.PushTPSDataDmgTag), new ObjectTranslator.GetFunc<DmgTag>(translator.Get), new Action<IntPtr, int, DmgTag>(translator.UpdateTPSDataDmgTag));
      translator.RegisterPushAndGetAndUpdate<CharLvType>(new Action<IntPtr, CharLvType>(translator.PushTPSDataCharLvType), new ObjectTranslator.GetFunc<CharLvType>(translator.Get), new Action<IntPtr, int, CharLvType>(translator.UpdateTPSDataCharLvType));
      translator.RegisterPushAndGetAndUpdate<PoolType>(new Action<IntPtr, PoolType>(translator.PushTPSDataPoolType), new ObjectTranslator.GetFunc<PoolType>(translator.Get), new Action<IntPtr, int, PoolType>(translator.UpdateTPSDataPoolType));
      translator.RegisterPushAndGetAndUpdate<PoolRule>(new Action<IntPtr, PoolRule>(translator.PushTPSDataPoolRule), new ObjectTranslator.GetFunc<PoolRule>(translator.Get), new Action<IntPtr, int, PoolRule>(translator.UpdateTPSDataPoolRule));
      translator.RegisterPushAndGetAndUpdate<ItemCategory>(new Action<IntPtr, ItemCategory>(translator.PushTPSDataItemCategory), new ObjectTranslator.GetFunc<ItemCategory>(translator.Get), new Action<IntPtr, int, ItemCategory>(translator.UpdateTPSDataItemCategory));
      translator.RegisterPushAndGetAndUpdate<ChestFilter>(new Action<IntPtr, ChestFilter>(translator.PushTPSDataChestFilter), new ObjectTranslator.GetFunc<ChestFilter>(translator.Get), new Action<IntPtr, int, ChestFilter>(translator.UpdateTPSDataChestFilter));
      translator.RegisterPushAndGetAndUpdate<BoostSystem>(new Action<IntPtr, BoostSystem>(translator.PushTPSDataBoostSystem), new ObjectTranslator.GetFunc<BoostSystem>(translator.Get), new Action<IntPtr, int, BoostSystem>(translator.UpdateTPSDataBoostSystem));
      translator.RegisterPushAndGetAndUpdate<ResourceClass>(new Action<IntPtr, ResourceClass>(translator.PushTPSDataResourceClass), new ObjectTranslator.GetFunc<ResourceClass>(translator.Get), new Action<IntPtr, int, ResourceClass>(translator.UpdateTPSDataResourceClass));
      translator.RegisterPushAndGetAndUpdate<CampType>(new Action<IntPtr, CampType>(translator.PushTPSDataCampType), new ObjectTranslator.GetFunc<CampType>(translator.Get), new Action<IntPtr, int, CampType>(translator.UpdateTPSDataCampType));
      translator.RegisterPushAndGetAndUpdate<ItemType>(new Action<IntPtr, ItemType>(translator.PushTPSDataItemType), new ObjectTranslator.GetFunc<ItemType>(translator.Get), new Action<IntPtr, int, ItemType>(translator.UpdateTPSDataItemType));
      translator.RegisterPushAndGetAndUpdate<WildOfferCategory>(new Action<IntPtr, WildOfferCategory>(translator.PushTPSDataWildOfferCategory), new ObjectTranslator.GetFunc<WildOfferCategory>(translator.Get), new Action<IntPtr, int, WildOfferCategory>(translator.UpdateTPSDataWildOfferCategory));
      translator.RegisterPushAndGetAndUpdate<WildOfferFilterAction>(new Action<IntPtr, WildOfferFilterAction>(translator.PushTPSDataWildOfferFilterAction), new ObjectTranslator.GetFunc<WildOfferFilterAction>(translator.Get), new Action<IntPtr, int, WildOfferFilterAction>(translator.UpdateTPSDataWildOfferFilterAction));
      translator.RegisterPushAndGetAndUpdate<TipType>(new Action<IntPtr, TipType>(translator.PushTPSDataTipType), new ObjectTranslator.GetFunc<TipType>(translator.Get), new Action<IntPtr, int, TipType>(translator.UpdateTPSDataTipType));
      translator.RegisterPushAndGetAndUpdate<ScheduleType>(new Action<IntPtr, ScheduleType>(translator.PushTPSDataScheduleType), new ObjectTranslator.GetFunc<ScheduleType>(translator.Get), new Action<IntPtr, int, ScheduleType>(translator.UpdateTPSDataScheduleType));
      translator.RegisterPushAndGetAndUpdate<ScheduleRunMode>(new Action<IntPtr, ScheduleRunMode>(translator.PushTPSDataScheduleRunMode), new ObjectTranslator.GetFunc<ScheduleRunMode>(translator.Get), new Action<IntPtr, int, ScheduleRunMode>(translator.UpdateTPSDataScheduleRunMode));
      translator.RegisterPushAndGetAndUpdate<ReputationType>(new Action<IntPtr, ReputationType>(translator.PushTPSDataReputationType), new ObjectTranslator.GetFunc<ReputationType>(translator.Get), new Action<IntPtr, int, ReputationType>(translator.UpdateTPSDataReputationType));
      translator.RegisterPushAndGetAndUpdate<TimeType>(new Action<IntPtr, TimeType>(translator.PushTPSDataTimeType), new ObjectTranslator.GetFunc<TimeType>(translator.Get), new Action<IntPtr, int, TimeType>(translator.UpdateTPSDataTimeType));
      translator.RegisterPushAndGetAndUpdate<ReturnTimeType>(new Action<IntPtr, ReturnTimeType>(translator.PushTPSDataReturnTimeType), new ObjectTranslator.GetFunc<ReturnTimeType>(translator.Get), new Action<IntPtr, int, ReturnTimeType>(translator.UpdateTPSDataReturnTimeType));
      translator.RegisterPushAndGetAndUpdate<BuffValue>(new Action<IntPtr, BuffValue>(translator.PushTPSDataBuffValue), new ObjectTranslator.GetFunc<BuffValue>(translator.Get), new Action<IntPtr, int, BuffValue>(translator.UpdateTPSDataBuffValue));
      translator.RegisterPushAndGetAndUpdate<StackMult>(new Action<IntPtr, StackMult>(translator.PushTPSDataStackMult), new ObjectTranslator.GetFunc<StackMult>(translator.Get), new Action<IntPtr, int, StackMult>(translator.UpdateTPSDataStackMult));
      translator.RegisterPushAndGetAndUpdate<ItemInteractive>(new Action<IntPtr, ItemInteractive>(translator.PushTPSDataItemInteractive), new ObjectTranslator.GetFunc<ItemInteractive>(translator.Get), new Action<IntPtr, int, ItemInteractive>(translator.UpdateTPSDataItemInteractive));
      translator.RegisterPushAndGetAndUpdate<TPSData.Currency>(new Action<IntPtr, TPSData.Currency>(translator.PushTPSDataCurrency), new ObjectTranslator.GetFunc<TPSData.Currency>(translator.Get), new Action<IntPtr, int, TPSData.Currency>(translator.UpdateTPSDataCurrency));
      translator.RegisterPushAndGetAndUpdate<ShopCategoryType>(new Action<IntPtr, ShopCategoryType>(translator.PushTPSDataShopCategoryType), new ObjectTranslator.GetFunc<ShopCategoryType>(translator.Get), new Action<IntPtr, int, ShopCategoryType>(translator.UpdateTPSDataShopCategoryType));
      translator.RegisterPushAndGetAndUpdate<ShopItemType>(new Action<IntPtr, ShopItemType>(translator.PushTPSDataShopItemType), new ObjectTranslator.GetFunc<ShopItemType>(translator.Get), new Action<IntPtr, int, ShopItemType>(translator.UpdateTPSDataShopItemType));
      translator.RegisterPushAndGetAndUpdate<ShopTabType>(new Action<IntPtr, ShopTabType>(translator.PushTPSDataShopTabType), new ObjectTranslator.GetFunc<ShopTabType>(translator.Get), new Action<IntPtr, int, ShopTabType>(translator.UpdateTPSDataShopTabType));
      translator.RegisterPushAndGetAndUpdate<DealStatus>(new Action<IntPtr, DealStatus>(translator.PushTPSDataDealStatus), new ObjectTranslator.GetFunc<DealStatus>(translator.Get), new Action<IntPtr, int, DealStatus>(translator.UpdateTPSDataDealStatus));
      translator.RegisterPushAndGetAndUpdate<DealAction>(new Action<IntPtr, DealAction>(translator.PushTPSDataDealAction), new ObjectTranslator.GetFunc<DealAction>(translator.Get), new Action<IntPtr, int, DealAction>(translator.UpdateTPSDataDealAction));
      translator.RegisterPushAndGetAndUpdate<BidStatus>(new Action<IntPtr, BidStatus>(translator.PushTPSDataBidStatus), new ObjectTranslator.GetFunc<BidStatus>(translator.Get), new Action<IntPtr, int, BidStatus>(translator.UpdateTPSDataBidStatus));
      translator.RegisterPushAndGetAndUpdate<ChooseTarget>(new Action<IntPtr, ChooseTarget>(translator.PushTPSDataChooseTarget), new ObjectTranslator.GetFunc<ChooseTarget>(translator.Get), new Action<IntPtr, int, ChooseTarget>(translator.UpdateTPSDataChooseTarget));
      translator.RegisterPushAndGetAndUpdate<ChangeRule>(new Action<IntPtr, ChangeRule>(translator.PushTPSDataChangeRule), new ObjectTranslator.GetFunc<ChangeRule>(translator.Get), new Action<IntPtr, int, ChangeRule>(translator.UpdateTPSDataChangeRule));
      translator.RegisterPushAndGetAndUpdate<MoveDirection>(new Action<IntPtr, MoveDirection>(translator.PushTPSDataMoveDirection), new ObjectTranslator.GetFunc<MoveDirection>(translator.Get), new Action<IntPtr, int, MoveDirection>(translator.UpdateTPSDataMoveDirection));
      translator.RegisterPushAndGetAndUpdate<TPSData.PointType>(new Action<IntPtr, TPSData.PointType>(translator.PushTPSDataPointType), new ObjectTranslator.GetFunc<TPSData.PointType>(translator.Get), new Action<IntPtr, int, TPSData.PointType>(translator.UpdateTPSDataPointType));
      translator.RegisterPushAndGetAndUpdate<CardType>(new Action<IntPtr, CardType>(translator.PushTPSDataCardType), new ObjectTranslator.GetFunc<CardType>(translator.Get), new Action<IntPtr, int, CardType>(translator.UpdateTPSDataCardType));
      translator.RegisterPushAndGetAndUpdate<EntityType>(new Action<IntPtr, EntityType>(translator.PushTPSDataEntityType), new ObjectTranslator.GetFunc<EntityType>(translator.Get), new Action<IntPtr, int, EntityType>(translator.UpdateTPSDataEntityType));
      translator.RegisterPushAndGetAndUpdate<ResourceType>(new Action<IntPtr, ResourceType>(translator.PushTPSDataResourceType), new ObjectTranslator.GetFunc<ResourceType>(translator.Get), new Action<IntPtr, int, ResourceType>(translator.UpdateTPSDataResourceType));
      translator.RegisterPushAndGetAndUpdate<TargetFlag>(new Action<IntPtr, TargetFlag>(translator.PushTPSDataTargetFlag), new ObjectTranslator.GetFunc<TargetFlag>(translator.Get), new Action<IntPtr, int, TargetFlag>(translator.UpdateTPSDataTargetFlag));
      translator.RegisterPushAndGetAndUpdate<EntityFlag>(new Action<IntPtr, EntityFlag>(translator.PushTPSDataEntityFlag), new ObjectTranslator.GetFunc<EntityFlag>(translator.Get), new Action<IntPtr, int, EntityFlag>(translator.UpdateTPSDataEntityFlag));
      translator.RegisterPushAndGetAndUpdate<EntityTag>(new Action<IntPtr, EntityTag>(translator.PushTPSDataEntityTag), new ObjectTranslator.GetFunc<EntityTag>(translator.Get), new Action<IntPtr, int, EntityTag>(translator.UpdateTPSDataEntityTag));
      translator.RegisterPushAndGetAndUpdate<OperationType>(new Action<IntPtr, OperationType>(translator.PushTPSDataOperationType), new ObjectTranslator.GetFunc<OperationType>(translator.Get), new Action<IntPtr, int, OperationType>(translator.UpdateTPSDataOperationType));
      translator.RegisterPushAndGetAndUpdate<DisableState>(new Action<IntPtr, DisableState>(translator.PushTPSDataDisableState), new ObjectTranslator.GetFunc<DisableState>(translator.Get), new Action<IntPtr, int, DisableState>(translator.UpdateTPSDataDisableState));
      translator.RegisterPushAndGetAndUpdate<BodyTemplate>(new Action<IntPtr, BodyTemplate>(translator.PushTPSDataBodyTemplate), new ObjectTranslator.GetFunc<BodyTemplate>(translator.Get), new Action<IntPtr, int, BodyTemplate>(translator.UpdateTPSDataBodyTemplate));
      translator.RegisterPushAndGetAndUpdate<ChapterType>(new Action<IntPtr, ChapterType>(translator.PushTPSDataChapterType), new ObjectTranslator.GetFunc<ChapterType>(translator.Get), new Action<IntPtr, int, ChapterType>(translator.UpdateTPSDataChapterType));
      translator.RegisterPushAndGetAndUpdate<ResourcesType>(new Action<IntPtr, ResourcesType>(translator.PushTPSDataResourcesType), new ObjectTranslator.GetFunc<ResourcesType>(translator.Get), new Action<IntPtr, int, ResourcesType>(translator.UpdateTPSDataResourcesType));
      translator.RegisterPushAndGetAndUpdate<LevelType>(new Action<IntPtr, LevelType>(translator.PushTPSDataLevelType), new ObjectTranslator.GetFunc<LevelType>(translator.Get), new Action<IntPtr, int, LevelType>(translator.UpdateTPSDataLevelType));
      translator.RegisterPushAndGetAndUpdate<TPSData.NodeType>(new Action<IntPtr, TPSData.NodeType>(translator.PushTPSDataNodeType), new ObjectTranslator.GetFunc<TPSData.NodeType>(translator.Get), new Action<IntPtr, int, TPSData.NodeType>(translator.UpdateTPSDataNodeType));
      translator.RegisterPushAndGetAndUpdate<SubBuffType>(new Action<IntPtr, SubBuffType>(translator.PushTPSDataSubBuffType), new ObjectTranslator.GetFunc<SubBuffType>(translator.Get), new Action<IntPtr, int, SubBuffType>(translator.UpdateTPSDataSubBuffType));
      translator.RegisterPushAndGetAndUpdate<SpawnerFlag>(new Action<IntPtr, SpawnerFlag>(translator.PushTPSDataSpawnerFlag), new ObjectTranslator.GetFunc<SpawnerFlag>(translator.Get), new Action<IntPtr, int, SpawnerFlag>(translator.UpdateTPSDataSpawnerFlag));
      translator.RegisterPushAndGetAndUpdate<RoomFlag>(new Action<IntPtr, RoomFlag>(translator.PushTPSDataRoomFlag), new ObjectTranslator.GetFunc<RoomFlag>(translator.Get), new Action<IntPtr, int, RoomFlag>(translator.UpdateTPSDataRoomFlag));
      translator.RegisterPushAndGetAndUpdate<ActivationType>(new Action<IntPtr, ActivationType>(translator.PushTPSDataActivationType), new ObjectTranslator.GetFunc<ActivationType>(translator.Get), new Action<IntPtr, int, ActivationType>(translator.UpdateTPSDataActivationType));
      translator.RegisterPushAndGetAndUpdate<CreditType>(new Action<IntPtr, CreditType>(translator.PushTPSDataCreditType), new ObjectTranslator.GetFunc<CreditType>(translator.Get), new Action<IntPtr, int, CreditType>(translator.UpdateTPSDataCreditType));
      translator.RegisterPushAndGetAndUpdate<TPSData.AreaType>(new Action<IntPtr, TPSData.AreaType>(translator.PushTPSDataAreaType), new ObjectTranslator.GetFunc<TPSData.AreaType>(translator.Get), new Action<IntPtr, int, TPSData.AreaType>(translator.UpdateTPSDataAreaType));
      translator.RegisterPushAndGetAndUpdate<EnemyGetGold>(new Action<IntPtr, EnemyGetGold>(translator.PushTPSDataEnemyGetGold), new ObjectTranslator.GetFunc<EnemyGetGold>(translator.Get), new Action<IntPtr, int, EnemyGetGold>(translator.UpdateTPSDataEnemyGetGold));
      translator.RegisterPushAndGetAndUpdate<TPSData.AnimationType>(new Action<IntPtr, TPSData.AnimationType>(translator.PushTPSDataAnimationType), new ObjectTranslator.GetFunc<TPSData.AnimationType>(translator.Get), new Action<IntPtr, int, TPSData.AnimationType>(translator.UpdateTPSDataAnimationType));
      translator.RegisterPushAndGetAndUpdate<AttachPointType>(new Action<IntPtr, AttachPointType>(translator.PushTPSDataAttachPointType), new ObjectTranslator.GetFunc<AttachPointType>(translator.Get), new Action<IntPtr, int, AttachPointType>(translator.UpdateTPSDataAttachPointType));
      translator.RegisterPushAndGetAndUpdate<RewardType>(new Action<IntPtr, RewardType>(translator.PushTPSDataRewardType), new ObjectTranslator.GetFunc<RewardType>(translator.Get), new Action<IntPtr, int, RewardType>(translator.UpdateTPSDataRewardType));
      translator.RegisterPushAndGetAndUpdate<AreaName>(new Action<IntPtr, AreaName>(translator.PushTPSDataAreaName), new ObjectTranslator.GetFunc<AreaName>(translator.Get), new Action<IntPtr, int, AreaName>(translator.UpdateTPSDataAreaName));
      translator.RegisterPushAndGetAndUpdate<nRoomFlag>(new Action<IntPtr, nRoomFlag>(translator.PushTPSDatanRoomFlag), new ObjectTranslator.GetFunc<nRoomFlag>(translator.Get), new Action<IntPtr, int, nRoomFlag>(translator.UpdateTPSDatanRoomFlag));
      translator.RegisterPushAndGetAndUpdate<SpawnerType>(new Action<IntPtr, SpawnerType>(translator.PushTPSDataSpawnerType), new ObjectTranslator.GetFunc<SpawnerType>(translator.Get), new Action<IntPtr, int, SpawnerType>(translator.UpdateTPSDataSpawnerType));
      translator.RegisterPushAndGetAndUpdate<PointCost>(new Action<IntPtr, PointCost>(translator.PushTPSDataPointCost), new ObjectTranslator.GetFunc<PointCost>(translator.Get), new Action<IntPtr, int, PointCost>(translator.UpdateTPSDataPointCost));
      translator.RegisterPushAndGetAndUpdate<LevelLootType>(new Action<IntPtr, LevelLootType>(translator.PushTPSDataLevelLootType), new ObjectTranslator.GetFunc<LevelLootType>(translator.Get), new Action<IntPtr, int, LevelLootType>(translator.UpdateTPSDataLevelLootType));
      translator.RegisterPushAndGetAndUpdate<ProcessType>(new Action<IntPtr, ProcessType>(translator.PushTPSDataProcessType), new ObjectTranslator.GetFunc<ProcessType>(translator.Get), new Action<IntPtr, int, ProcessType>(translator.UpdateTPSDataProcessType));
      translator.RegisterPushAndGetAndUpdate<DialogueType>(new Action<IntPtr, DialogueType>(translator.PushTPSDataDialogueType), new ObjectTranslator.GetFunc<DialogueType>(translator.Get), new Action<IntPtr, int, DialogueType>(translator.UpdateTPSDataDialogueType));
      translator.RegisterPushAndGetAndUpdate<TimelineType>(new Action<IntPtr, TimelineType>(translator.PushTPSDataTimelineType), new ObjectTranslator.GetFunc<TimelineType>(translator.Get), new Action<IntPtr, int, TimelineType>(translator.UpdateTPSDataTimelineType));
      translator.RegisterPushAndGetAndUpdate<LevelEventType>(new Action<IntPtr, LevelEventType>(translator.PushTPSDataLevelEventType), new ObjectTranslator.GetFunc<LevelEventType>(translator.Get), new Action<IntPtr, int, LevelEventType>(translator.UpdateTPSDataLevelEventType));
      translator.RegisterPushAndGetAndUpdate<ConditionPoints>(new Action<IntPtr, ConditionPoints>(translator.PushTPSDataConditionPoints), new ObjectTranslator.GetFunc<ConditionPoints>(translator.Get), new Action<IntPtr, int, ConditionPoints>(translator.UpdateTPSDataConditionPoints));
      translator.RegisterPushAndGetAndUpdate<EventCreditType>(new Action<IntPtr, EventCreditType>(translator.PushTPSDataEventCreditType), new ObjectTranslator.GetFunc<EventCreditType>(translator.Get), new Action<IntPtr, int, EventCreditType>(translator.UpdateTPSDataEventCreditType));
      translator.RegisterPushAndGetAndUpdate<ControllerArea>(new Action<IntPtr, ControllerArea>(translator.PushTPSDataControllerArea), new ObjectTranslator.GetFunc<ControllerArea>(translator.Get), new Action<IntPtr, int, ControllerArea>(translator.UpdateTPSDataControllerArea));
      translator.RegisterPushAndGetAndUpdate<RoomType>(new Action<IntPtr, RoomType>(translator.PushTPSDataRoomType), new ObjectTranslator.GetFunc<RoomType>(translator.Get), new Action<IntPtr, int, RoomType>(translator.UpdateTPSDataRoomType));
      translator.RegisterPushAndGetAndUpdate<UnitConvert>(new Action<IntPtr, UnitConvert>(translator.PushTPSDataUnitConvert), new ObjectTranslator.GetFunc<UnitConvert>(translator.Get), new Action<IntPtr, int, UnitConvert>(translator.UpdateTPSDataUnitConvert));
      translator.RegisterPushAndGetAndUpdate<EnemyArea>(new Action<IntPtr, EnemyArea>(translator.PushTPSDataEnemyArea), new ObjectTranslator.GetFunc<EnemyArea>(translator.Get), new Action<IntPtr, int, EnemyArea>(translator.UpdateTPSDataEnemyArea));
      translator.RegisterPushAndGetAndUpdate<SpawnerIncident>(new Action<IntPtr, SpawnerIncident>(translator.PushTPSDataSpawnerIncident), new ObjectTranslator.GetFunc<SpawnerIncident>(translator.Get), new Action<IntPtr, int, SpawnerIncident>(translator.UpdateTPSDataSpawnerIncident));
      translator.RegisterPushAndGetAndUpdate<SurfaceType>(new Action<IntPtr, SurfaceType>(translator.PushTPSDataSurfaceType), new ObjectTranslator.GetFunc<SurfaceType>(translator.Get), new Action<IntPtr, int, SurfaceType>(translator.UpdateTPSDataSurfaceType));
      translator.RegisterPushAndGetAndUpdate<TPSData.TokenType>(new Action<IntPtr, TPSData.TokenType>(translator.PushTPSDataTokenType), new ObjectTranslator.GetFunc<TPSData.TokenType>(translator.Get), new Action<IntPtr, int, TPSData.TokenType>(translator.UpdateTPSDataTokenType));
      translator.RegisterPushAndGetAndUpdate<BuffEffect>(new Action<IntPtr, BuffEffect>(translator.PushTPSDataBuffEffect), new ObjectTranslator.GetFunc<BuffEffect>(translator.Get), new Action<IntPtr, int, BuffEffect>(translator.UpdateTPSDataBuffEffect));
      translator.RegisterPushAndGetAndUpdate<ModSide>(new Action<IntPtr, ModSide>(translator.PushTPSDataModSide), new ObjectTranslator.GetFunc<ModSide>(translator.Get), new Action<IntPtr, int, ModSide>(translator.UpdateTPSDataModSide));
      translator.RegisterPushAndGetAndUpdate<DoorType>(new Action<IntPtr, DoorType>(translator.PushTPSDataDoorType), new ObjectTranslator.GetFunc<DoorType>(translator.Get), new Action<IntPtr, int, DoorType>(translator.UpdateTPSDataDoorType));
      translator.RegisterPushAndGetAndUpdate<DialogueEvent>(new Action<IntPtr, DialogueEvent>(translator.PushTPSDataDialogueEvent), new ObjectTranslator.GetFunc<DialogueEvent>(translator.Get), new Action<IntPtr, int, DialogueEvent>(translator.UpdateTPSDataDialogueEvent));
      translator.RegisterPushAndGetAndUpdate<SkillSpeedType>(new Action<IntPtr, SkillSpeedType>(translator.PushTPSDataSkillSpeedType), new ObjectTranslator.GetFunc<SkillSpeedType>(translator.Get), new Action<IntPtr, int, SkillSpeedType>(translator.UpdateTPSDataSkillSpeedType));
      translator.RegisterPushAndGetAndUpdate<SkillType>(new Action<IntPtr, SkillType>(translator.PushTPSDataSkillType), new ObjectTranslator.GetFunc<SkillType>(translator.Get), new Action<IntPtr, int, SkillType>(translator.UpdateTPSDataSkillType));
      translator.RegisterPushAndGetAndUpdate<AchieveCompleteType>(new Action<IntPtr, AchieveCompleteType>(translator.PushTPSDataAchieveCompleteType), new ObjectTranslator.GetFunc<AchieveCompleteType>(translator.Get), new Action<IntPtr, int, AchieveCompleteType>(translator.UpdateTPSDataAchieveCompleteType));
      translator.RegisterPushAndGetAndUpdate<ProgressType>(new Action<IntPtr, ProgressType>(translator.PushTPSDataProgressType), new ObjectTranslator.GetFunc<ProgressType>(translator.Get), new Action<IntPtr, int, ProgressType>(translator.UpdateTPSDataProgressType));
      translator.RegisterPushAndGetAndUpdate<LibraryType>(new Action<IntPtr, LibraryType>(translator.PushTPSDataLibraryType), new ObjectTranslator.GetFunc<LibraryType>(translator.Get), new Action<IntPtr, int, LibraryType>(translator.UpdateTPSDataLibraryType));
      translator.RegisterPushAndGetAndUpdate<MailType>(new Action<IntPtr, MailType>(translator.PushTPSDataMailType), new ObjectTranslator.GetFunc<MailType>(translator.Get), new Action<IntPtr, int, MailType>(translator.UpdateTPSDataMailType));
      translator.RegisterPushAndGetAndUpdate<MailTriggerEvent>(new Action<IntPtr, MailTriggerEvent>(translator.PushTPSDataMailTriggerEvent), new ObjectTranslator.GetFunc<MailTriggerEvent>(translator.Get), new Action<IntPtr, int, MailTriggerEvent>(translator.UpdateTPSDataMailTriggerEvent));
      translator.RegisterPushAndGetAndUpdate<BoardType>(new Action<IntPtr, BoardType>(translator.PushTPSDataBoardType), new ObjectTranslator.GetFunc<BoardType>(translator.Get), new Action<IntPtr, int, BoardType>(translator.UpdateTPSDataBoardType));
      translator.RegisterPushAndGetAndUpdate<BoardStyle>(new Action<IntPtr, BoardStyle>(translator.PushTPSDataBoardStyle), new ObjectTranslator.GetFunc<BoardStyle>(translator.Get), new Action<IntPtr, int, BoardStyle>(translator.UpdateTPSDataBoardStyle));
      translator.RegisterPushAndGetAndUpdate<BlueprintCategory>(new Action<IntPtr, BlueprintCategory>(translator.PushTPSDataBlueprintCategory), new ObjectTranslator.GetFunc<BlueprintCategory>(translator.Get), new Action<IntPtr, int, BlueprintCategory>(translator.UpdateTPSDataBlueprintCategory));
      translator.RegisterPushAndGetAndUpdate<GotoCategory>(new Action<IntPtr, GotoCategory>(translator.PushTPSDataGotoCategory), new ObjectTranslator.GetFunc<GotoCategory>(translator.Get), new Action<IntPtr, int, GotoCategory>(translator.UpdateTPSDataGotoCategory));
      translator.RegisterPushAndGetAndUpdate<RuneType>(new Action<IntPtr, RuneType>(translator.PushTPSDataRuneType), new ObjectTranslator.GetFunc<RuneType>(translator.Get), new Action<IntPtr, int, RuneType>(translator.UpdateTPSDataRuneType));
      translator.RegisterPushAndGetAndUpdate<HeadType>(new Action<IntPtr, HeadType>(translator.PushTPSDataHeadType), new ObjectTranslator.GetFunc<HeadType>(translator.Get), new Action<IntPtr, int, HeadType>(translator.UpdateTPSDataHeadType));
      translator.RegisterPushAndGetAndUpdate<OnlyObjectType>(new Action<IntPtr, OnlyObjectType>(translator.PushTPSDataOnlyObjectType), new ObjectTranslator.GetFunc<OnlyObjectType>(translator.Get), new Action<IntPtr, int, OnlyObjectType>(translator.UpdateTPSDataOnlyObjectType));
      translator.RegisterPushAndGetAndUpdate<InteractorType>(new Action<IntPtr, InteractorType>(translator.PushTPSDataInteractorType), new ObjectTranslator.GetFunc<InteractorType>(translator.Get), new Action<IntPtr, int, InteractorType>(translator.UpdateTPSDataInteractorType));
      translator.RegisterPushAndGetAndUpdate<WaveType>(new Action<IntPtr, WaveType>(translator.PushTPSDataWaveType), new ObjectTranslator.GetFunc<WaveType>(translator.Get), new Action<IntPtr, int, WaveType>(translator.UpdateTPSDataWaveType));
      translator.RegisterPushAndGetAndUpdate<WallaceType>(new Action<IntPtr, WallaceType>(translator.PushTPSDataWallaceType), new ObjectTranslator.GetFunc<WallaceType>(translator.Get), new Action<IntPtr, int, WallaceType>(translator.UpdateTPSDataWallaceType));
      translator.RegisterPushAndGetAndUpdate<PuzzleType>(new Action<IntPtr, PuzzleType>(translator.PushTPSDataPuzzleType), new ObjectTranslator.GetFunc<PuzzleType>(translator.Get), new Action<IntPtr, int, PuzzleType>(translator.UpdateTPSDataPuzzleType));
      translator.RegisterPushAndGetAndUpdate<RivenType>(new Action<IntPtr, RivenType>(translator.PushTPSDataRivenType), new ObjectTranslator.GetFunc<RivenType>(translator.Get), new Action<IntPtr, int, RivenType>(translator.UpdateTPSDataRivenType));
      translator.RegisterPushAndGetAndUpdate<RivenEquipType>(new Action<IntPtr, RivenEquipType>(translator.PushTPSDataRivenEquipType), new ObjectTranslator.GetFunc<RivenEquipType>(translator.Get), new Action<IntPtr, int, RivenEquipType>(translator.UpdateTPSDataRivenEquipType));
      translator.RegisterPushAndGetAndUpdate<ModValueMultApply>(new Action<IntPtr, ModValueMultApply>(translator.PushTPSDataModValueMultApply), new ObjectTranslator.GetFunc<ModValueMultApply>(translator.Get), new Action<IntPtr, int, ModValueMultApply>(translator.UpdateTPSDataModValueMultApply));
      translator.RegisterPushAndGetAndUpdate<ReloadType>(new Action<IntPtr, ReloadType>(translator.PushTPSDataReloadType), new ObjectTranslator.GetFunc<ReloadType>(translator.Get), new Action<IntPtr, int, ReloadType>(translator.UpdateTPSDataReloadType));
      translator.RegisterPushAndGetAndUpdate<NpcAreaName>(new Action<IntPtr, NpcAreaName>(translator.PushTPSDataNpcAreaName), new ObjectTranslator.GetFunc<NpcAreaName>(translator.Get), new Action<IntPtr, int, NpcAreaName>(translator.UpdateTPSDataNpcAreaName));
      translator.RegisterPushAndGetAndUpdate<PolarityType>(new Action<IntPtr, PolarityType>(translator.PushTPSDataPolarityType), new ObjectTranslator.GetFunc<PolarityType>(translator.Get), new Action<IntPtr, int, PolarityType>(translator.UpdateTPSDataPolarityType));
      translator.RegisterPushAndGetAndUpdate<ThreatType>(new Action<IntPtr, ThreatType>(translator.PushTPSDataThreatType), new ObjectTranslator.GetFunc<ThreatType>(translator.Get), new Action<IntPtr, int, ThreatType>(translator.UpdateTPSDataThreatType));
      translator.RegisterPushAndGetAndUpdate<LevelMechanicType>(new Action<IntPtr, LevelMechanicType>(translator.PushTPSDataLevelMechanicType), new ObjectTranslator.GetFunc<LevelMechanicType>(translator.Get), new Action<IntPtr, int, LevelMechanicType>(translator.UpdateTPSDataLevelMechanicType));
      translator.RegisterPushAndGetAndUpdate<DamageType>(new Action<IntPtr, DamageType>(translator.PushTPSDataDamageType), new ObjectTranslator.GetFunc<DamageType>(translator.Get), new Action<IntPtr, int, DamageType>(translator.UpdateTPSDataDamageType));
      translator.RegisterPushAndGetAndUpdate<FixMode>(new Action<IntPtr, FixMode>(translator.PushTPSDataFixMode), new ObjectTranslator.GetFunc<FixMode>(translator.Get), new Action<IntPtr, int, FixMode>(translator.UpdateTPSDataFixMode));
      translator.RegisterPushAndGetAndUpdate<DataType>(new Action<IntPtr, DataType>(translator.PushTPSDataDataType), new ObjectTranslator.GetFunc<DataType>(translator.Get), new Action<IntPtr, int, DataType>(translator.UpdateTPSDataDataType));
      translator.RegisterPushAndGetAndUpdate<ShdType>(new Action<IntPtr, ShdType>(translator.PushTPSDataShdType), new ObjectTranslator.GetFunc<ShdType>(translator.Get), new Action<IntPtr, int, ShdType>(translator.UpdateTPSDataShdType));
      translator.RegisterPushAndGetAndUpdate<UILevelMode>(new Action<IntPtr, UILevelMode>(translator.PushTPSDataUILevelMode), new ObjectTranslator.GetFunc<UILevelMode>(translator.Get), new Action<IntPtr, int, UILevelMode>(translator.UpdateTPSDataUILevelMode));
      translator.RegisterPushAndGetAndUpdate<UILevelDrop>(new Action<IntPtr, UILevelDrop>(translator.PushTPSDataUILevelDrop), new ObjectTranslator.GetFunc<UILevelDrop>(translator.Get), new Action<IntPtr, int, UILevelDrop>(translator.UpdateTPSDataUILevelDrop));
      translator.RegisterPushAndGetAndUpdate<CollectableType>(new Action<IntPtr, CollectableType>(translator.PushTPSDataCollectableType), new ObjectTranslator.GetFunc<CollectableType>(translator.Get), new Action<IntPtr, int, CollectableType>(translator.UpdateTPSDataCollectableType));
      translator.RegisterPushAndGetAndUpdate<ResourceTag>(new Action<IntPtr, ResourceTag>(translator.PushTPSDataResourceTag), new ObjectTranslator.GetFunc<ResourceTag>(translator.Get), new Action<IntPtr, int, ResourceTag>(translator.UpdateTPSDataResourceTag));
      translator.RegisterPushAndGetAndUpdate<ExchangeTag>(new Action<IntPtr, ExchangeTag>(translator.PushTPSDataExchangeTag), new ObjectTranslator.GetFunc<ExchangeTag>(translator.Get), new Action<IntPtr, int, ExchangeTag>(translator.UpdateTPSDataExchangeTag));
      translator.RegisterPushAndGetAndUpdate<ExplorationTaskType>(new Action<IntPtr, ExplorationTaskType>(translator.PushTPSDataExplorationTaskType), new ObjectTranslator.GetFunc<ExplorationTaskType>(translator.Get), new Action<IntPtr, int, ExplorationTaskType>(translator.UpdateTPSDataExplorationTaskType));
      translator.RegisterPushAndGetAndUpdate<InteractionInfoFlag>(new Action<IntPtr, InteractionInfoFlag>(translator.PushTPSDataInteractionInfoFlag), new ObjectTranslator.GetFunc<InteractionInfoFlag>(translator.Get), new Action<IntPtr, int, InteractionInfoFlag>(translator.UpdateTPSDataInteractionInfoFlag));
      translator.RegisterPushAndGetAndUpdate<ActivityType>(new Action<IntPtr, ActivityType>(translator.PushTPSDataActivityType), new ObjectTranslator.GetFunc<ActivityType>(translator.Get), new Action<IntPtr, int, ActivityType>(translator.UpdateTPSDataActivityType));
      translator.RegisterPushAndGetAndUpdate<LimitsType>(new Action<IntPtr, LimitsType>(translator.PushTPSDataLimitsType), new ObjectTranslator.GetFunc<LimitsType>(translator.Get), new Action<IntPtr, int, LimitsType>(translator.UpdateTPSDataLimitsType));
      translator.RegisterPushAndGetAndUpdate<ObjectType>(new Action<IntPtr, ObjectType>(translator.PushTPSDataObjectType), new ObjectTranslator.GetFunc<ObjectType>(translator.Get), new Action<IntPtr, int, ObjectType>(translator.UpdateTPSDataObjectType));
      translator.RegisterPushAndGetAndUpdate<TrailEffectType>(new Action<IntPtr, TrailEffectType>(translator.PushTPSDataTrailEffectType), new ObjectTranslator.GetFunc<TrailEffectType>(translator.Get), new Action<IntPtr, int, TrailEffectType>(translator.UpdateTPSDataTrailEffectType));
      translator.RegisterPushAndGetAndUpdate<AppearType>(new Action<IntPtr, AppearType>(translator.PushTPSDataAppearType), new ObjectTranslator.GetFunc<AppearType>(translator.Get), new Action<IntPtr, int, AppearType>(translator.UpdateTPSDataAppearType));
      translator.RegisterPushAndGetAndUpdate<FireMode>(new Action<IntPtr, FireMode>(translator.PushTPSDataFireMode), new ObjectTranslator.GetFunc<FireMode>(translator.Get), new Action<IntPtr, int, FireMode>(translator.UpdateTPSDataFireMode));
      translator.RegisterPushAndGetAndUpdate<GObjectType>(new Action<IntPtr, GObjectType>(translator.PushTPSDataGObjectType), new ObjectTranslator.GetFunc<GObjectType>(translator.Get), new Action<IntPtr, int, GObjectType>(translator.UpdateTPSDataGObjectType));
      translator.RegisterPushAndGetAndUpdate<PushpinType>(new Action<IntPtr, PushpinType>(translator.PushTPSDataPushpinType), new ObjectTranslator.GetFunc<PushpinType>(translator.Get), new Action<IntPtr, int, PushpinType>(translator.UpdateTPSDataPushpinType));
      translator.RegisterPushAndGetAndUpdate<WeaponType>(new Action<IntPtr, WeaponType>(translator.PushTPSDataWeaponType), new ObjectTranslator.GetFunc<WeaponType>(translator.Get), new Action<IntPtr, int, WeaponType>(translator.UpdateTPSDataWeaponType));
      translator.RegisterPushAndGetAndUpdate<RogueRoomType>(new Action<IntPtr, RogueRoomType>(translator.PushTPSDataRogueRoomType), new ObjectTranslator.GetFunc<RogueRoomType>(translator.Get), new Action<IntPtr, int, RogueRoomType>(translator.UpdateTPSDataRogueRoomType));
      translator.RegisterPushAndGetAndUpdate<SystemAttributeType>(new Action<IntPtr, SystemAttributeType>(translator.PushTPSDataSystemAttributeType), new ObjectTranslator.GetFunc<SystemAttributeType>(translator.Get), new Action<IntPtr, int, SystemAttributeType>(translator.UpdateTPSDataSystemAttributeType));
      translator.RegisterPushAndGetAndUpdate<SystemAttributeFixType>(new Action<IntPtr, SystemAttributeFixType>(translator.PushTPSDataSystemAttributeFixType), new ObjectTranslator.GetFunc<SystemAttributeFixType>(translator.Get), new Action<IntPtr, int, SystemAttributeFixType>(translator.UpdateTPSDataSystemAttributeFixType));
      translator.RegisterPushAndGetAndUpdate<QTEType>(new Action<IntPtr, QTEType>(translator.PushTPSDataQTEType), new ObjectTranslator.GetFunc<QTEType>(translator.Get), new Action<IntPtr, int, QTEType>(translator.UpdateTPSDataQTEType));
      translator.RegisterPushAndGetAndUpdate<RoundType>(new Action<IntPtr, RoundType>(translator.PushTPSDataRoundType), new ObjectTranslator.GetFunc<RoundType>(translator.Get), new Action<IntPtr, int, RoundType>(translator.UpdateTPSDataRoundType));
      translator.RegisterPushAndGetAndUpdate<GuildRoomType>(new Action<IntPtr, GuildRoomType>(translator.PushTPSDataGuildRoomType), new ObjectTranslator.GetFunc<GuildRoomType>(translator.Get), new Action<IntPtr, int, GuildRoomType>(translator.UpdateTPSDataGuildRoomType));
      translator.RegisterPushAndGetAndUpdate<CustomizeType>(new Action<IntPtr, CustomizeType>(translator.PushTPSDataCustomizeType), new ObjectTranslator.GetFunc<CustomizeType>(translator.Get), new Action<IntPtr, int, CustomizeType>(translator.UpdateTPSDataCustomizeType));
      translator.RegisterPushAndGetAndUpdate<DialogueAnimType>(new Action<IntPtr, DialogueAnimType>(translator.PushTPSDataDialogueAnimType), new ObjectTranslator.GetFunc<DialogueAnimType>(translator.Get), new Action<IntPtr, int, DialogueAnimType>(translator.UpdateTPSDataDialogueAnimType));
      translator.RegisterPushAndGetAndUpdate<GuildMissionTag>(new Action<IntPtr, GuildMissionTag>(translator.PushTPSDataGuildMissionTag), new ObjectTranslator.GetFunc<GuildMissionTag>(translator.Get), new Action<IntPtr, int, GuildMissionTag>(translator.UpdateTPSDataGuildMissionTag));
      translator.RegisterPushAndGetAndUpdate<PdaSystemBtnType>(new Action<IntPtr, PdaSystemBtnType>(translator.PushTPSDataPdaSystemBtnType), new ObjectTranslator.GetFunc<PdaSystemBtnType>(translator.Get), new Action<IntPtr, int, PdaSystemBtnType>(translator.UpdateTPSDataPdaSystemBtnType));
      translator.RegisterPushAndGetAndUpdate<VoicePlayType>(new Action<IntPtr, VoicePlayType>(translator.PushTPSDataVoicePlayType), new ObjectTranslator.GetFunc<VoicePlayType>(translator.Get), new Action<IntPtr, int, VoicePlayType>(translator.UpdateTPSDataVoicePlayType));
      translator.RegisterPushAndGetAndUpdate<GetShadowWayType>(new Action<IntPtr, GetShadowWayType>(translator.PushTPSDataGetShadowWayType), new ObjectTranslator.GetFunc<GetShadowWayType>(translator.Get), new Action<IntPtr, int, GetShadowWayType>(translator.UpdateTPSDataGetShadowWayType));
      translator.RegisterPushAndGetAndUpdate<FurCategory>(new Action<IntPtr, FurCategory>(translator.PushTPSDataFurCategory), new ObjectTranslator.GetFunc<FurCategory>(translator.Get), new Action<IntPtr, int, FurCategory>(translator.UpdateTPSDataFurCategory));
      translator.RegisterPushAndGetAndUpdate<FurSubCategory>(new Action<IntPtr, FurSubCategory>(translator.PushTPSDataFurSubCategory), new ObjectTranslator.GetFunc<FurSubCategory>(translator.Get), new Action<IntPtr, int, FurSubCategory>(translator.UpdateTPSDataFurSubCategory));
      translator.RegisterPushAndGetAndUpdate<MapType>(new Action<IntPtr, MapType>(translator.PushTPSDataMapType), new ObjectTranslator.GetFunc<MapType>(translator.Get), new Action<IntPtr, int, MapType>(translator.UpdateTPSDataMapType));
      translator.RegisterPushAndGetAndUpdate<CommonAccessoryPartType>(new Action<IntPtr, CommonAccessoryPartType>(translator.PushTPSDataCommonAccessoryPartType), new ObjectTranslator.GetFunc<CommonAccessoryPartType>(translator.Get), new Action<IntPtr, int, CommonAccessoryPartType>(translator.UpdateTPSDataCommonAccessoryPartType));
      translator.RegisterPushAndGetAndUpdate<CommonAccessoryType>(new Action<IntPtr, CommonAccessoryType>(translator.PushTPSDataCommonAccessoryType), new ObjectTranslator.GetFunc<CommonAccessoryType>(translator.Get), new Action<IntPtr, int, CommonAccessoryType>(translator.UpdateTPSDataCommonAccessoryType));
      translator.RegisterPushAndGetAndUpdate<ExpressionType>(new Action<IntPtr, ExpressionType>(translator.PushTPSDataExpressionType), new ObjectTranslator.GetFunc<ExpressionType>(translator.Get), new Action<IntPtr, int, ExpressionType>(translator.UpdateTPSDataExpressionType));
      translator.RegisterPushAndGetAndUpdate<ProductionTag>(new Action<IntPtr, ProductionTag>(translator.PushTPSDataProductionTag), new ObjectTranslator.GetFunc<ProductionTag>(translator.Get), new Action<IntPtr, int, ProductionTag>(translator.UpdateTPSDataProductionTag));
      translator.RegisterPushAndGetAndUpdate<RogueItemType>(new Action<IntPtr, RogueItemType>(translator.PushTPSDataRogueItemType), new ObjectTranslator.GetFunc<RogueItemType>(translator.Get), new Action<IntPtr, int, RogueItemType>(translator.UpdateTPSDataRogueItemType));
      translator.RegisterPushAndGetAndUpdate<FactionType>(new Action<IntPtr, FactionType>(translator.PushTPSDataFactionType), new ObjectTranslator.GetFunc<FactionType>(translator.Get), new Action<IntPtr, int, FactionType>(translator.UpdateTPSDataFactionType));
      translator.RegisterPushAndGetAndUpdate<SpawnerEvent>(new Action<IntPtr, SpawnerEvent>(translator.PushTPSDataSpawnerEvent), new ObjectTranslator.GetFunc<SpawnerEvent>(translator.Get), new Action<IntPtr, int, SpawnerEvent>(translator.UpdateTPSDataSpawnerEvent));
      translator.RegisterPushAndGetAndUpdate<QuestionType>(new Action<IntPtr, QuestionType>(translator.PushTPSDataQuestionType), new ObjectTranslator.GetFunc<QuestionType>(translator.Get), new Action<IntPtr, int, QuestionType>(translator.UpdateTPSDataQuestionType));
      translator.RegisterPushAndGetAndUpdate<DirectorType>(new Action<IntPtr, DirectorType>(translator.PushTPSDataDirectorType), new ObjectTranslator.GetFunc<DirectorType>(translator.Get), new Action<IntPtr, int, DirectorType>(translator.UpdateTPSDataDirectorType));
      translator.RegisterPushAndGetAndUpdate<SkillIsFather>(new Action<IntPtr, SkillIsFather>(translator.PushTPSDataSkillIsFather), new ObjectTranslator.GetFunc<SkillIsFather>(translator.Get), new Action<IntPtr, int, SkillIsFather>(translator.UpdateTPSDataSkillIsFather));
      translator.RegisterPushAndGetAndUpdate<ResearchTag>(new Action<IntPtr, ResearchTag>(translator.PushTPSDataResearchTag), new ObjectTranslator.GetFunc<ResearchTag>(translator.Get), new Action<IntPtr, int, ResearchTag>(translator.UpdateTPSDataResearchTag));
      translator.RegisterPushAndGetAndUpdate<DungeonAlternateType>(new Action<IntPtr, DungeonAlternateType>(translator.PushTPSDataDungeonAlternateType), new ObjectTranslator.GetFunc<DungeonAlternateType>(translator.Get), new Action<IntPtr, int, DungeonAlternateType>(translator.UpdateTPSDataDungeonAlternateType));
      translator.RegisterPushAndGetAndUpdate<RogueRoomFlag>(new Action<IntPtr, RogueRoomFlag>(translator.PushTPSDataRogueRoomFlag), new ObjectTranslator.GetFunc<RogueRoomFlag>(translator.Get), new Action<IntPtr, int, RogueRoomFlag>(translator.UpdateTPSDataRogueRoomFlag));
      translator.RegisterPushAndGetAndUpdate<FurBelong>(new Action<IntPtr, FurBelong>(translator.PushTPSDataFurBelong), new ObjectTranslator.GetFunc<FurBelong>(translator.Get), new Action<IntPtr, int, FurBelong>(translator.UpdateTPSDataFurBelong));
      translator.RegisterPushAndGetAndUpdate<PetPartType>(new Action<IntPtr, PetPartType>(translator.PushTPSDataPetPartType), new ObjectTranslator.GetFunc<PetPartType>(translator.Get), new Action<IntPtr, int, PetPartType>(translator.UpdateTPSDataPetPartType));
      translator.RegisterPushAndGetAndUpdate<BehaviorType>(new Action<IntPtr, BehaviorType>(translator.PushTPSDataBehaviorType), new ObjectTranslator.GetFunc<BehaviorType>(translator.Get), new Action<IntPtr, int, BehaviorType>(translator.UpdateTPSDataBehaviorType));
      translator.RegisterPushAndGetAndUpdate<RGLCollectionType>(new Action<IntPtr, RGLCollectionType>(translator.PushTPSDataRGLCollectionType), new ObjectTranslator.GetFunc<RGLCollectionType>(translator.Get), new Action<IntPtr, int, RGLCollectionType>(translator.UpdateTPSDataRGLCollectionType));
      translator.RegisterPushAndGetAndUpdate<RGLBehaviorLinkTag>(new Action<IntPtr, RGLBehaviorLinkTag>(translator.PushTPSDataRGLBehaviorLinkTag), new ObjectTranslator.GetFunc<RGLBehaviorLinkTag>(translator.Get), new Action<IntPtr, int, RGLBehaviorLinkTag>(translator.UpdateTPSDataRGLBehaviorLinkTag));
      translator.RegisterPushAndGetAndUpdate<ProSuitSourceType>(new Action<IntPtr, ProSuitSourceType>(translator.PushTPSDataProSuitSourceType), new ObjectTranslator.GetFunc<ProSuitSourceType>(translator.Get), new Action<IntPtr, int, ProSuitSourceType>(translator.UpdateTPSDataProSuitSourceType));
      translator.RegisterPushAndGetAndUpdate<UIStyleEnum>(new Action<IntPtr, UIStyleEnum>(translator.PushTPSLuaFrameworkGameSettingAttributeUIStyleEnum), new ObjectTranslator.GetFunc<UIStyleEnum>(translator.Get), new Action<IntPtr, int, UIStyleEnum>(translator.UpdateTPSLuaFrameworkGameSettingAttributeUIStyleEnum));
      translator.RegisterPushAndGetAndUpdate<RenderStateType>(new Action<IntPtr, RenderStateType>(translator.PushFrameRenderRenderStateType), new ObjectTranslator.GetFunc<RenderStateType>(translator.Get), new Action<IntPtr, int, RenderStateType>(translator.UpdateFrameRenderRenderStateType));
      translator.RegisterPushAndGetAndUpdate<NetRspType>(new Action<IntPtr, NetRspType>(translator.PushTPSNetNetRspType), new ObjectTranslator.GetFunc<NetRspType>(translator.Get), new Action<IntPtr, int, NetRspType>(translator.UpdateTPSNetNetRspType));
      translator.RegisterPushAndGetAndUpdate<NetworkState>(new Action<IntPtr, NetworkState>(translator.PushTPSNetNetworkState), new ObjectTranslator.GetFunc<NetworkState>(translator.Get), new Action<IntPtr, int, NetworkState>(translator.UpdateTPSNetNetworkState));
      translator.RegisterPushAndGetAndUpdate<LuaDirty>(new Action<IntPtr, LuaDirty>(translator.PushTPSLuaLuaDirty), new ObjectTranslator.GetFunc<LuaDirty>(translator.Get), new Action<IntPtr, int, LuaDirty>(translator.UpdateTPSLuaLuaDirty));
      translator.RegisterPushAndGetAndUpdate<LuaBattleTargetEnum>(new Action<IntPtr, LuaBattleTargetEnum>(translator.PushTPSLuaLuaBattleTargetEnum), new ObjectTranslator.GetFunc<LuaBattleTargetEnum>(translator.Get), new Action<IntPtr, int, LuaBattleTargetEnum>(translator.UpdateTPSLuaLuaBattleTargetEnum));
      translator.RegisterPushAndGetAndUpdate<BuffFlagEnum>(new Action<IntPtr, BuffFlagEnum>(translator.PushTPSLuaBuffFlagEnum), new ObjectTranslator.GetFunc<BuffFlagEnum>(translator.Get), new Action<IntPtr, int, BuffFlagEnum>(translator.UpdateTPSLuaBuffFlagEnum));
      translator.RegisterPushAndGetAndUpdate<RelicShopEnum>(new Action<IntPtr, RelicShopEnum>(translator.PushTPSLuaRelicShopEnum), new ObjectTranslator.GetFunc<RelicShopEnum>(translator.Get), new Action<IntPtr, int, RelicShopEnum>(translator.UpdateTPSLuaRelicShopEnum));
      translator.RegisterPushAndGetAndUpdate<UseInterType>(new Action<IntPtr, UseInterType>(translator.PushTPSLuaUseInterType), new ObjectTranslator.GetFunc<UseInterType>(translator.Get), new Action<IntPtr, int, UseInterType>(translator.UpdateTPSLuaUseInterType));
      translator.RegisterPushAndGetAndUpdate<UIEvent>(new Action<IntPtr, UIEvent>(translator.PushTPSLuaUIEvent), new ObjectTranslator.GetFunc<UIEvent>(translator.Get), new Action<IntPtr, int, UIEvent>(translator.UpdateTPSLuaUIEvent));
      translator.RegisterPushAndGetAndUpdate<LayerType>(new Action<IntPtr, LayerType>(translator.PushTPSLuaLayerType), new ObjectTranslator.GetFunc<LayerType>(translator.Get), new Action<IntPtr, int, LayerType>(translator.UpdateTPSLuaLayerType));
      translator.RegisterPushAndGetAndUpdate<AttributeStateType>(new Action<IntPtr, AttributeStateType>(translator.PushTPSRunTimeAttributeStateType), new ObjectTranslator.GetFunc<AttributeStateType>(translator.Get), new Action<IntPtr, int, AttributeStateType>(translator.UpdateTPSRunTimeAttributeStateType));
      translator.RegisterPushAndGetAndUpdate<FireType>(new Action<IntPtr, FireType>(translator.PushTPSRunTimeFireType), new ObjectTranslator.GetFunc<FireType>(translator.Get), new Action<IntPtr, int, FireType>(translator.UpdateTPSRunTimeFireType));
      translator.RegisterPushAndGetAndUpdate<AccessoryType>(new Action<IntPtr, AccessoryType>(translator.PushTPSRunTimeAccessoryType), new ObjectTranslator.GetFunc<AccessoryType>(translator.Get), new Action<IntPtr, int, AccessoryType>(translator.UpdateTPSRunTimeAccessoryType));
      translator.RegisterPushAndGetAndUpdate<DamageSizeType>(new Action<IntPtr, DamageSizeType>(translator.PushTPSRunTimeGameEventDamageSizeType), new ObjectTranslator.GetFunc<DamageSizeType>(translator.Get), new Action<IntPtr, int, DamageSizeType>(translator.UpdateTPSRunTimeGameEventDamageSizeType));
      translator.RegisterPushAndGetAndUpdate<DamageTextMergeType>(new Action<IntPtr, DamageTextMergeType>(translator.PushTPSRunTimeGameEventDamageTextMergeType), new ObjectTranslator.GetFunc<DamageTextMergeType>(translator.Get), new Action<IntPtr, int, DamageTextMergeType>(translator.UpdateTPSRunTimeGameEventDamageTextMergeType));
      translator.RegisterPushAndGetAndUpdate<GameSettingTag>(new Action<IntPtr, GameSettingTag>(translator.PushTPSRunTimeGameEventGameSettingTag), new ObjectTranslator.GetFunc<GameSettingTag>(translator.Get), new Action<IntPtr, int, GameSettingTag>(translator.UpdateTPSRunTimeGameEventGameSettingTag));
      translator.RegisterPushAndGetAndUpdate<AspectRatioType>(new Action<IntPtr, AspectRatioType>(translator.PushTPSRunTimeGameEventAspectRatioType), new ObjectTranslator.GetFunc<AspectRatioType>(translator.Get), new Action<IntPtr, int, AspectRatioType>(translator.UpdateTPSRunTimeGameEventAspectRatioType));
      translator.RegisterPushAndGetAndUpdate<GlobalSensitiveType>(new Action<IntPtr, GlobalSensitiveType>(translator.PushTPSRunTimeGameEventGlobalSensitiveType), new ObjectTranslator.GetFunc<GlobalSensitiveType>(translator.Get), new Action<IntPtr, int, GlobalSensitiveType>(translator.UpdateTPSRunTimeGameEventGlobalSensitiveType));
      translator.RegisterPushAndGetAndUpdate<StageType>(new Action<IntPtr, StageType>(translator.PushTPSRunTimeQuestStageType), new ObjectTranslator.GetFunc<StageType>(translator.Get), new Action<IntPtr, int, StageType>(translator.UpdateTPSRunTimeQuestStageType));
      translator.RegisterPushAndGetAndUpdate<FriendCampUnitType>(new Action<IntPtr, FriendCampUnitType>(translator.PushTPSRunTimeAttributesFriendCampUnitType), new ObjectTranslator.GetFunc<FriendCampUnitType>(translator.Get), new Action<IntPtr, int, FriendCampUnitType>(translator.UpdateTPSRunTimeAttributesFriendCampUnitType));
      translator.RegisterPushAndGetAndUpdate<CalculateOperateType>(new Action<IntPtr, CalculateOperateType>(translator.PushTPSRunTimeBattleCalculateOperateType), new ObjectTranslator.GetFunc<CalculateOperateType>(translator.Get), new Action<IntPtr, int, CalculateOperateType>(translator.UpdateTPSRunTimeBattleCalculateOperateType));
      translator.RegisterPushAndGetAndUpdate<ExpType>(new Action<IntPtr, ExpType>(translator.PushTPSRunTimeBattleExpType), new ObjectTranslator.GetFunc<ExpType>(translator.Get), new Action<IntPtr, int, ExpType>(translator.UpdateTPSRunTimeBattleExpType));
      translator.RegisterPushAndGetAndUpdate<DerivedClass.TestEnumInner>(new Action<IntPtr, DerivedClass.TestEnumInner>(translator.PushTutorialDerivedClassTestEnumInner), new ObjectTranslator.GetFunc<DerivedClass.TestEnumInner>(translator.Get), new Action<IntPtr, int, DerivedClass.TestEnumInner>(translator.UpdateTutorialDerivedClassTestEnumInner));
      translator.RegisterPushAndGetAndUpdate<AutoPlay>(new Action<IntPtr, AutoPlay>(translator.PushDGTweeningAutoPlay), new ObjectTranslator.GetFunc<AutoPlay>(translator.Get), new Action<IntPtr, int, AutoPlay>(translator.UpdateDGTweeningAutoPlay));
      translator.RegisterPushAndGetAndUpdate<AxisConstraint>(new Action<IntPtr, AxisConstraint>(translator.PushDGTweeningAxisConstraint), new ObjectTranslator.GetFunc<AxisConstraint>(translator.Get), new Action<IntPtr, int, AxisConstraint>(translator.UpdateDGTweeningAxisConstraint));
      translator.RegisterPushAndGetAndUpdate<Ease>(new Action<IntPtr, Ease>(translator.PushDGTweeningEase), new ObjectTranslator.GetFunc<Ease>(translator.Get), new Action<IntPtr, int, Ease>(translator.UpdateDGTweeningEase));
      translator.RegisterPushAndGetAndUpdate<LogBehaviour>(new Action<IntPtr, LogBehaviour>(translator.PushDGTweeningLogBehaviour), new ObjectTranslator.GetFunc<LogBehaviour>(translator.Get), new Action<IntPtr, int, LogBehaviour>(translator.UpdateDGTweeningLogBehaviour));
      translator.RegisterPushAndGetAndUpdate<LoopType>(new Action<IntPtr, LoopType>(translator.PushDGTweeningLoopType), new ObjectTranslator.GetFunc<LoopType>(translator.Get), new Action<IntPtr, int, LoopType>(translator.UpdateDGTweeningLoopType));
      translator.RegisterPushAndGetAndUpdate<PathMode>(new Action<IntPtr, PathMode>(translator.PushDGTweeningPathMode), new ObjectTranslator.GetFunc<PathMode>(translator.Get), new Action<IntPtr, int, PathMode>(translator.UpdateDGTweeningPathMode));
      translator.RegisterPushAndGetAndUpdate<DG.Tweening.PathType>(new Action<IntPtr, DG.Tweening.PathType>(translator.PushDGTweeningPathType), new ObjectTranslator.GetFunc<DG.Tweening.PathType>(translator.Get), new Action<IntPtr, int, DG.Tweening.PathType>(translator.UpdateDGTweeningPathType));
      translator.RegisterPushAndGetAndUpdate<RotateMode>(new Action<IntPtr, RotateMode>(translator.PushDGTweeningRotateMode), new ObjectTranslator.GetFunc<RotateMode>(translator.Get), new Action<IntPtr, int, RotateMode>(translator.UpdateDGTweeningRotateMode));
      translator.RegisterPushAndGetAndUpdate<ScrambleMode>(new Action<IntPtr, ScrambleMode>(translator.PushDGTweeningScrambleMode), new ObjectTranslator.GetFunc<ScrambleMode>(translator.Get), new Action<IntPtr, int, ScrambleMode>(translator.UpdateDGTweeningScrambleMode));
      translator.RegisterPushAndGetAndUpdate<TweenType>(new Action<IntPtr, TweenType>(translator.PushDGTweeningTweenType), new ObjectTranslator.GetFunc<TweenType>(translator.Get), new Action<IntPtr, int, TweenType>(translator.UpdateDGTweeningTweenType));
      translator.RegisterPushAndGetAndUpdate<DG.Tweening.UpdateType>(new Action<IntPtr, DG.Tweening.UpdateType>(translator.PushDGTweeningUpdateType), new ObjectTranslator.GetFunc<DG.Tweening.UpdateType>(translator.Get), new Action<IntPtr, int, DG.Tweening.UpdateType>(translator.UpdateDGTweeningUpdateType));
      translator.RegisterPushAndGetAndUpdate<RepeatType>(new Action<IntPtr, RepeatType>(translator.PushRepeatType), new ObjectTranslator.GetFunc<RepeatType>(translator.Get), new Action<IntPtr, int, RepeatType>(translator.UpdateRepeatType));
      translator.RegisterPushAndGetAndUpdate<HTTPMethods>(new Action<IntPtr, HTTPMethods>(translator.PushBestHTTPHTTPMethods), new ObjectTranslator.GetFunc<HTTPMethods>(translator.Get), new Action<IntPtr, int, HTTPMethods>(translator.UpdateBestHTTPHTTPMethods));
      translator.RegisterPushAndGetAndUpdate<HTTPRequestStates>(new Action<IntPtr, HTTPRequestStates>(translator.PushBestHTTPHTTPRequestStates), new ObjectTranslator.GetFunc<HTTPRequestStates>(translator.Get), new Action<IntPtr, int, HTTPRequestStates>(translator.UpdateBestHTTPHTTPRequestStates));
      translator.RegisterPushAndGetAndUpdate<AnimatorControllerParameterType>(new Action<IntPtr, AnimatorControllerParameterType>(translator.PushUnityEngineAnimatorControllerParameterType), new ObjectTranslator.GetFunc<AnimatorControllerParameterType>(translator.Get), new Action<IntPtr, int, AnimatorControllerParameterType>(translator.UpdateUnityEngineAnimatorControllerParameterType));
      translator.RegisterCaster<BattleModelLuaData>(new ObjectTranslator.GetFunc<BattleModelLuaData>(translator.Get));
      translator.RegisterCaster<MilestoneInfo>(new ObjectTranslator.GetFunc<MilestoneInfo>(translator.Get));
      translator.RegisterCaster<ContractQuestData>(new ObjectTranslator.GetFunc<ContractQuestData>(translator.Get));
      translator.RegisterCaster<TeamUnitData>(new ObjectTranslator.GetFunc<TeamUnitData>(translator.Get));
    }
  }

  internal enum LOGLEVEL
  {
    NO,
    INFO,
    WARN,
    ERROR,
  }

  public delegate void PushCSObject(IntPtr L, object obj);

  public delegate object GetCSObject(IntPtr L, int idx);

  public delegate void UpdateCSObject(IntPtr L, int idx, object obj);

  public delegate void GetFunc<T>(IntPtr L, int idx, out T val);
}
