// Decompiled with JetBrains decompiler
// Type: TPS.Net.ActivityShootMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class ActivityShootMsgProcessor
{
  [ResMethod]
  private void ActivityChapterInfoResponseCB(ActivityChapterInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ActivityChapterInfoResponse, (object) response);
  }

  [ResMethod]
  private void ActivityPickRewardResponseCB(ActivityPickRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ActivityPickRewardResponse, (object) response);
  }

  [ResMethod]
  private void SettleActivityLevelResponseCB(SettleActivityLevelResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SettleActivityLevelResponse, (object) response);
  }
}
