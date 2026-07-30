// Decompiled with JetBrains decompiler
// Type: TPS.Net.ReactorMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class ReactorMsgProcessor
{
  [ResMethod]
  private void ReactorInfoResponseCB(ReactorInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ReactorInfoResponse, (object) response);
  }

  [ResMethod]
  private void ReactorUpgradeResponseCB(ReactorUpgradeResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ReactorUpgradeResponse, (object) response);
  }

  [ResMethod]
  private void ReactorClaimResponseCB(ReactorClaimResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ReactorClaimResponse, (object) response);
  }

  [ResMethod]
  private void ReactorMaterialChangeResponseCB(ReactorMaterialChangeResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ReactorMaterialChangeResponse, (object) response);
  }

  [ResMethod]
  private void ReactorStuffRankUpResponseCB(ReactorStuffRankUpResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ReactorStuffRankUpResponse, (object) response);
  }
}
