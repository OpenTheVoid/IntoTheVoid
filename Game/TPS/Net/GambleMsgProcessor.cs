// Decompiled with JetBrains decompiler
// Type: TPS.Net.GambleMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class GambleMsgProcessor
{
  [ResMethod]
  private void GambleInfoResponseCB(GambleInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GambleInfoResponse, (object) response);
  }

  [ResMethod]
  private void GamblePlayResponseCB(GamblePlayResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GamblePlayResponse, (object) response);
  }

  [ResMethod]
  private void GambleGuaranteeRewardResponseCB(GambleGuaranteeRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GambleGuaranteeRewardResponse, (object) response);
  }

  [ResMethod]
  private void FakeGambleInfoResponseCB(FakeGambleInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.FakeGambleInfoResponse, (object) response);
  }

  [ResMethod]
  private void FakeGamblePlayResponseCB(FakeGamblePlayResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.FakeGamblePlayResponse, (object) response);
  }

  [ResMethod]
  private void GambleRefreshPushCB(GambleRefreshPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GambleRefreshPush, (object) response);
  }
}
