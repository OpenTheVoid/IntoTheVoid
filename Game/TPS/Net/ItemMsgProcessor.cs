// Decompiled with JetBrains decompiler
// Type: TPS.Net.ItemMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class ItemMsgProcessor
{
  [ResMethod]
  private void ChooseOptionalBoxItemResponseCB(ChooseOptionalBoxItemResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ChooseOptionalBoxItemResponse, (object) response);
  }

  [ResMethod]
  private void ItemTrackListResponseCB(ItemTrackListResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ItemTrackListResponse, (object) response);
  }

  [ResMethod]
  private void ItemTrackPushResponseCB(ItemTrackPushResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ItemTrackPushResponse, (object) response);
  }

  [ResMethod]
  private void TrackItemResponseCB(TrackItemResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.TrackItemResponse, (object) response);
  }

  [ResMethod]
  private void CancelTrackItemResponseCB(CancelTrackItemResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CancelTrackItemResponse, (object) response);
  }

  [ResMethod]
  private void UseRewardChestItemResponseCB(UseRewardChestItemResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.UseRewardChestItemResponse, (object) response);
  }

  [ResMethod]
  private void LostItemPackInfoResponseCB(LostItemPackInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.LostItemPackInfoResponse, (object) response);
  }

  [ResMethod]
  private void GetItemFromLostResponseCB(GetItemFromLostResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetItemFromLostResponse, (object) response);
  }

  [ResMethod]
  private void DestroyItemInLostResponseCB(DestroyItemInLostResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.DestroyItemInLostResponse, (object) response);
  }

  [ResMethod]
  private void LostPackAddPushCB(LostPackAddPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.LostPackAddPush, (object) response);
  }
}
