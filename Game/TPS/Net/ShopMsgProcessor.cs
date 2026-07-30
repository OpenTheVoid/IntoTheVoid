// Decompiled with JetBrains decompiler
// Type: TPS.Net.ShopMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class ShopMsgProcessor
{
  [ResMethod]
  private void ShopInfoResponseCB(ShopInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ShopInfoResponse, (object) response);
  }

  [ResMethod]
  private void BattlePassInfoResponseCB(BattlePassInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.BattlePassInfoResponse, (object) response);
  }

  [ResMethod]
  private void BattlePassRewardedInfoResponseCB(BattlePassRewardedInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.BattlePassRewardedInfoResponse, (object) response);
  }

  [ResMethod]
  private void BattlePassRewardResponseCB(BattlePassRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.BattlePassRewardResponse, (object) response);
  }

  [ResMethod]
  private void BattlePassTaskInfoResponseCB(BattlePassTaskInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.BattlePassTaskInfoResponse, (object) response);
  }

  [ResMethod]
  private void BattlePassTaskRewardResponseCB(BattlePassTaskRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.BattlePassTaskRewardResponse, (object) response);
  }

  [ResMethod]
  private void GrowthRebateGetResponseCB(GrowthRebateGetResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GrowthRebateGetResponse, (object) response);
  }

  [ResMethod]
  private void ShopBuyResponseCB(ShopBuyResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ShopBuyResponse, (object) response);
  }

  [ResMethod]
  private void ShopRefreshPushResponseCB(ShopRefreshPushResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ShopRefreshPushResponse, (object) response);
  }

  [ResMethod]
  private void WildOfferResponseCB(WildOfferResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.WildOfferResponse, (object) response);
  }

  [ResMethod]
  private void WildOfferPurchaseResponseCB(WildOfferPurchaseResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.WildOfferPurchaseResponse, (object) response);
  }

  [ResMethod]
  private void BattlePassTagPushResponseCB(BattlePassTagPushResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.BattlePassTagPushResponse, (object) response);
  }

  [ResMethod]
  private void LimitedShopInfoResponseCB(LimitedShopInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.LimitedShopInfoResponse, (object) response);
  }

  [ResMethod]
  private void V2BattlePassInfoResponseeCB(V2BattlePassInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.V2BattlePassInfoResponse, (object) response);
  }

  [ResMethod]
  private void V2BattlePassRewardResponseCB(V2BattlePassRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.V2BattlePassRewardResponse, (object) response);
  }

  [ResMethod]
  private void V2BattlePassTaskRewardResponseCB(V2BattlePassTaskRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.V2BattlePassTaskRewardResponse, (object) response);
  }

  [ResMethod]
  private void V2BattlePassTagPushResponseCB(V2BattlePassTagPushResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.V2BattlePassTagPushResponse, (object) response);
  }

  [ResMethod]
  private void LimitedShopBuyResponseCB(LimitedShopBuyResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.LimitedShopBuyResponse, (object) response);
  }

  [ResMethod]
  private void ShopBuyMultipleResponseCB(ShopBuyMultipleResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ShopBuyMultipleResponse, (object) response);
  }

  [ResMethod]
  private void PurchaseRivenModInfoResponseCB(PurchaseRivenModInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.PurchaseRivenModInfoResponse, (object) response);
  }

  [ResMethod]
  private void PurchaseModResponseCB(PurchaseModResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.PurchaseModResponse, (object) response);
  }

  [ResMethod]
  private void PurchaseInfoChangedPushCB(PurchaseInfoChangedPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.PurchaseInfoChangedPush, (object) response);
  }
}
