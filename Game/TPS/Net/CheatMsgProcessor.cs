// Decompiled with JetBrains decompiler
// Type: TPS.Net.CheatMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class CheatMsgProcessor
{
  [ResMethod]
  private void CheatPlayerLvUpResponseCB(CheatPlayerLvUpResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CheatPlayerLvUpResponse, (object) response);
  }

  [ResMethod]
  private void CheatAddMRResponseCB(CheatAddMRResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CheatAddMRResponse, (object) response);
  }

  [ResMethod]
  private void CheatAddEquipmentExpResponseCB(CheatAddEquipmentExpResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CheatAddEquipmentExpResponse, (object) response);
  }

  [ResMethod]
  private void CheatGraduateResponseCB(CheatGraduateResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CheatGraduateResponse, (object) response);
  }

  [ResMethod]
  private void CheatAddRewardChestResponseCB(CheatAddRewardChestResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CheatAddRewardChestResponse, (object) response);
  }

  [ResMethod]
  private void CheatSetQuestResponseCB(CheatSetQuestResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CheatSetQuestResponse, (object) response);
  }

  [ResMethod]
  private void CheatUnlockCityResponseCB(CheatUnlockCityResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CheatUnlockCityResponse, (object) response);
  }

  [ResMethod]
  private void CheatSetSliceResponseCB(CheatSetSliceResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CheatSetSliceResponse, (object) response);
  }

  [ResMethod]
  private void CheatSignInResponseCB(CheatSignInResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CheatSignInResponse, (object) response);
  }

  [ResMethod]
  private void CheatAddWellingPointsResponseCB(CheatAddWellingPointsResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CheatAddWellingPointsResponse, (object) response);
  }

  [ResMethod]
  private void CheatFullRankAllModResponseCB(CheatFullRankAllModResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CheatFullRankAllModResponse, (object) response);
  }

  [ResMethod]
  private void CheatAllEquipmentLvUpToMaxResponseCB(CheatAllEquipmentLvUpToMaxResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CheatAllEquipmentLvUpToMaxResponse, (object) response);
  }

  [ResMethod]
  private void CheatWildOfferResponseCB(CheatWildOfferResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CheatWildOfferResponse, (object) response);
  }

  [ResMethod]
  private void CheatGetAllShownModResponseCB(CheatGetAllShownModResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CheatGetAllShownModResponse, (object) response);
  }

  [ResMethod]
  private void CheatCustomizeRivenModResponseCB(CheatCustomizeRivenModResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CheatCustomizeRivenModResponse, (object) response);
  }

  [ResMethod]
  private void CheatPolarizationResponseCB(CheatPolarizationResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CheatPolarizationResponse, (object) response);
  }

  [ResMethod]
  private void CheatFrameSkillAndWeaponSlotResponseCB(CheatFrameSkillAndWeaponSlotResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CheatFrameSkillAndWeaponSlotResponse, (object) response);
  }

  [ResMethod]
  private void CheatSearchPointResponseCB(CheatSearchPointResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CheatSearchPointResponse, (object) response);
  }

  [ResMethod]
  private void MsgShowPushCB(MsgShowPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.MsgShowPush, (object) response);
  }

  [ResMethod]
  private void CheatTransformNormalResponseCB(CheatTransformNormalResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CheatTransformNormalResponse, (object) response);
  }

  [ResMethod]
  private void CheatQuestShowMultiResponseCB(CheatQuestShowMultiResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CheatQuestShowMultiResponse, (object) response);
  }

  [ResMethod]
  private void GMPetUpRankResponseCB(GMPetUpRankResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GMPetUpRankResponse, (object) response);
  }

  [ResMethod]
  private void CheatRoadSRankBreakResponseCB(CheatRoadSRankBreakResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CheatRoadSRankBreakResponse, (object) response);
  }

  [ResMethod]
  private void CheatPaymentFinishResponseCB(CheatPaymentFinishResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CheatPaymentFinishResponse, (object) response);
  }

  [ResMethod]
  private void CheatClearShopBuyInfoResponseCB(CheatClearShopBuyInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ShopRefreshPushResponse, (object) response);
  }

  [ResMethod]
  private void CheatSetMileScoreResponseCB(CheatSetMileScoreResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CheatSetMileScoreResponse, (object) response);
  }

  [ResMethod]
  private void CheatChangeUserCampResponseCB(CheatChangeUserCampResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CheatChangeUserCampResponse, (object) response);
  }

  [ResMethod]
  private void CheatCompleteBountyResponseCB(CheatCompleteBountyResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CheatCompleteBountyResponse, (object) response);
  }
}
