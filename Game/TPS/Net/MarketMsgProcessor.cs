// Decompiled with JetBrains decompiler
// Type: TPS.Net.MarketMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class MarketMsgProcessor
{
  [ResMethod]
  private void GetPersonalMarketHistoryResponseCB(GetPersonalMarketHistoryResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetPersonalMarketHistoryResponse, (object) response);
  }

  [ResMethod]
  private void GetPersonalMarketOrderResponseCB(GetPersonalMarketOrderResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetPersonalMarketOrderResponse, (object) response);
  }

  [ResMethod]
  private void PlaceMarketOrderResponseCB(PlaceMarketOrderResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.PlaceMarketOrderResponse, (object) response);
  }

  [ResMethod]
  private void CancelMarketOrderResponseCB(CancelMarketOrderResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CancelMarketOrderResponse, (object) response);
  }

  [ResMethod]
  private void PurchaseMarketOrderResponseCB(PurchaseMarketOrderResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.PurchaseMarketOrderResponse, (object) response);
  }

  [ResMethod]
  private void GetItemPriceLadderResponseCB(GetItemPriceLadderResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetItemPriceLadderResponse, (object) response);
  }

  [ResMethod]
  private void CreateMarketAuctionResponseCB(CreateMarketAuctionResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CreateMarketAuctionResponse, (object) response);
  }

  [ResMethod]
  private void CancelMarketAuctionResponseCB(CancelMarketAuctionResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CancelMarketAuctionResponse, (object) response);
  }

  [ResMethod]
  private void BidMarketAuctionResponseCB(BidMarketAuctionResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.BidMarketAuctionResponse, (object) response);
  }

  [ResMethod]
  private void GetPersonalMarketAuctionResponseCB(GetPersonalMarketAuctionResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetPersonalMarketAuctionResponse, (object) response);
  }

  [ResMethod]
  private void SearchModMarketAuctionResponseCB(SearchModMarketAuctionResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SearchModMarketAuctionResponse, (object) response);
  }

  [ResMethod]
  private void GetMarketAuctionInfoResponseCB(GetMarketAuctionInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetMarketAuctionInfoResponse, (object) response);
  }

  [ResMethod]
  private void SearchPetMarketAuctionResponseCB(SearchPetMarketAuctionResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SearchPetMarketAuctionResponse, (object) response);
  }

  [ResMethod]
  private void GetMarketOrderItemLockResponseCB(GetMarketOrderItemLockResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetMarketOrderItemLockResponse, (object) response);
  }

  [ResMethod]
  private void GetBiddenAuctionResponseCB(GetBiddenAuctionResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetBiddenAuctionResponse, (object) response);
  }

  [ResMethod]
  private void MarketOrderUpdatePushCB(MarketOrderUpdatePush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.MarketOrderUpdatePush, (object) response);
  }

  [ResMethod]
  private void MarketAuctionCompletePushCB(MarketAuctionCompletePush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.MarketAuctionCompletePush, (object) response);
  }

  [ResMethod]
  private void MarketAuctionUpdatePushCB(MarketAuctionUpdatePush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.MarketAuctionUpdatePush, (object) response);
  }

  [ResMethod]
  private void GetMarketStatusResponseCB(GetMarketStatusResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetMarketStatusResponse, (object) response);
  }

  [ResMethod]
  private void MarketDailyActionCountPushResponseCB(MarketDailyActionCountPushResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.MarketDailyActionCountPushResponse, (object) response);
  }

  [ResMethod]
  private void MarketDailyActionCountResponseCB(MarketDailyActionCountResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.MarketDailyActionCountResponse, (object) response);
  }

  [ResMethod]
  private void MarketBidPassPushResponseCB(MarketBidPassPushResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.MarketBidPassPushResponse, (object) response);
  }

  [ResMethod]
  private void SearchSliceMarketAuctionResponseCB(SearchSliceMarketAuctionResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SearchSliceMarketAuctionResponse, (object) response);
  }
}
