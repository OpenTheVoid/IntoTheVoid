// Decompiled with JetBrains decompiler
// Type: TPS.Net.ReputationMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class ReputationMsgProcessor
{
  [ResMethod]
  private void ReputationRankUpResponseCB(ReputationRankUpResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ReputationRankUpResponse, (object) response);
  }

  [ResMethod]
  private void ReputationTaskInfoResponseCB(ReputationTaskInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ReputationTaskInfoResponse, (object) response);
  }

  [ResMethod]
  private void ReputationTaskRewardResponseCB(ReputationTaskRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ReputationTaskRewardResponse, (object) response);
  }

  [ResMethod]
  private void ReputationBindResponseCB(ReputationBindResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ReputationBindResponse, (object) response);
  }

  [ResMethod]
  private void ReputationTagPushResponseCB(ReputationTagPushResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ReputationTagPushResponse, (object) response);
  }
}
