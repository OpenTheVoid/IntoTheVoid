// Decompiled with JetBrains decompiler
// Type: TPS.Net.ProductionMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class ProductionMsgProcessor
{
  [ResMethod]
  private void GetProductionInfoResponseCB(GetProductionInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetProductionInfoResponse, (object) response);
  }

  [ResMethod]
  private void ProductionFactoryUpgradeResponseCB(ProductionFactoryUpgradeResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ProductionFactoryUpgradeResponse, (object) response);
  }

  [ResMethod]
  private void ProductionDeviceUpgradeResponseCB(ProductionDeviceUpgradeResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ProductionDeviceUpgradeResponse, (object) response);
  }

  [ResMethod]
  private void ProductionClaimResponseCB(ProductionClaimResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ProductionClaimResponse, (object) response);
  }

  [ResMethod]
  private void ProductionItemChangeResponseCB(ProductionItemChangeResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ProductionItemChangeResponse, (object) response);
  }

  [ResMethod]
  private void ProductionInfoMsgPushCB(ProductionInfoMsgPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ProductionInfoMsgPush, (object) response);
  }
}
