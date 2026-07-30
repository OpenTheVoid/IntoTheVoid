// Decompiled with JetBrains decompiler
// Type: TPS.Net.BackMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class BackMsgProcessor
{
  [ResMethod]
  private void CreateBackInfoResponseCB(BackInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.BackInfoResponse, (object) response);
  }

  [ResMethod]
  private void BackSignCheckRewardResponseCB(BackSignCheckRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.BackSignCheckRewardResponse, (object) response);
  }

  [ResMethod]
  private void BackMissionRewardResponseCB(BackMissionPickRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.BackMissionPickRewardResponse, (object) response);
  }

  [ResMethod]
  private void BackMissionRewardResponseCB(BackMissionCompleteResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.BackMissionCompleteResponse, (object) response);
  }

  [ResMethod]
  private void BackMissionDataPushCB(BackMissionDataPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.BackMissionDataPush, (object) response);
  }

  [ResMethod]
  private void BackRechargeChangePushCB(BackRechargeChangePush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.BackRechargeChangePush, (object) response);
  }

  [ResMethod]
  private void BackRechargeRewardPickResponseCB(BackRechargeRewardPickResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.BackRechargeRewardPickResponse, (object) response);
  }

  [ResMethod]
  private void BackNewActivePushCB(BackNewActivePush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.BackNewActivePush, (object) response);
  }

  [ResMethod]
  private void BackNewActiveRewardResponseCB(BackNewActiveRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.BackNewActiveRewardResponse, (object) response);
  }
}
