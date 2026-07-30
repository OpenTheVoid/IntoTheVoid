// Decompiled with JetBrains decompiler
// Type: TPS.Net.AchievementMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class AchievementMsgProcessor
{
  [ResMethod]
  private void AchievementListResponseCB(AchievementListResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.AchievementListResponse, (object) response);
  }

  [ResMethod]
  private void AchievementRewardResponseCB(AchievementRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.AchievementRewardResponse, (object) response);
  }

  [ResMethod]
  private void QuestConditionAchievementPushResponseCB(
    QuestConditionAchievementPushResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.QuestConditionAchievementPushResponse, (object) response);
  }

  [ResMethod]
  private void AchievementPushResponseCB(AchievementPushResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.AchievementPushResponse, (object) response);
  }

  [ResMethod]
  private void ServerTagPushResponseCB(ServerTagPushResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ServerTagPushResponse, (object) response);
  }

  [ResMethod]
  private void ServerTagListResponseCB(ServerTagListResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ServerTagListResponse, (object) response);
  }
}
