// Decompiled with JetBrains decompiler
// Type: TPS.Net.RoadSRankMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class RoadSRankMsgProcessor
{
  [ResMethod]
  private void RoadSRankInfoResponseCB(RoadSRankInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.RoadSRankInfoResponse, (object) response);
  }

  [ResMethod]
  private void RoadSRankRewardResponseCB(RoadSRankRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.RoadSRankRewardResponse, (object) response);
  }

  [ResMethod]
  private void RoadSRankAllRewardResponseCB(RoadSRankAllRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.RoadSRankAllRewardResponse, (object) response);
  }

  [ResMethod]
  private void RoadSRankUpPushResponseCB(RoadSRankUpPushResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.RoadSRankUpPushResponse, (object) response);
  }
}
