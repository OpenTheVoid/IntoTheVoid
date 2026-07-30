// Decompiled with JetBrains decompiler
// Type: TPS.Net.ConveneMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class ConveneMsgProcessor
{
  [ResMethod]
  private void ConveneInfoResponseCB(ConveneInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ConveneInfoResponse, (object) response);
  }

  [ResMethod]
  private void GenerateCodeResponseCB(GenerateCodeResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GenerateCodeResponse, (object) response);
  }

  [ResMethod]
  private void UseInviteCodeResponseCB(UseInviteCodeResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.UseInviteCodeResponse, (object) response);
  }

  [ResMethod]
  private void ConveneMissionPushCB(ConveneMissionPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ConveneMissionPush, (object) response);
  }

  [ResMethod]
  private void CalledUserPushCB(CalledUserPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CalledUserPush, (object) response);
  }

  [ResMethod]
  private void ConveneMissionCompleteResponseCB(ConveneMissionCompleteResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ConveneMissionCompleteResponse, (object) response);
  }

  [ResMethod]
  private void ConveneGetCalledRewardResponseCB(ConveneGetCalledRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ConveneGetCalledRewardResponse, (object) response);
  }
}
