// Decompiled with JetBrains decompiler
// Type: TPS.Net.QuestMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;
using TPS.RunTime.Quest;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class QuestMsgProcessor
{
  [ResMethod]
  private void QuestListResponseCB(QuestListResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.QuestListResponse, (object) response);
  }

  [ResMethod]
  private void SetQuestStepsResponseCB(SetQuestStepsResponse response)
  {
    QuestReport.SetQuestStepsResponse(response);
    GlobalEvent.DispatchEvent((Enum) NetRspType.SetQuestStepsResponse, (object) response);
  }

  [ResMethod]
  private void AddQuestPoolResponseCB(AddQuestPoolResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.AddQuestPoolResponse, (object) response);
  }

  [ResMethod]
  private void TrackTaskResponseCB(TrackTaskResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.TrackTaskResponse, (object) response);
  }

  [ResMethod]
  private void CancelTrackTaskResponseCB(CancelTrackTaskResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CancelTrackTaskResponse, (object) response);
  }

  [ResMethod]
  private void QuestTagStatResponseCB(QuestTagStatResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.QuestTagStatResponse, (object) response);
  }

  [ResMethod]
  private void QuestStartResponseCB(QuestStartResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.QuestStartResponse, (object) response);
  }

  [ResMethod]
  private void QuestRewardResponseCB(QuestRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.QuestRewardResponse, (object) response);
  }

  [ResMethod]
  private void ChooseQuestRewardResponseCB(ChooseQuestRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ChooseQuestRewardResponse, (object) response);
  }

  [ResMethod]
  private void ReceiveQuestRewardResponseCB(ReceiveQuestRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ReceiveQuestRewardResponse, (object) response);
  }

  [ResMethod]
  private void BattleQuestRewardResponseCB(BattleQuestRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.BattleQuestRewardResponse, (object) response);
  }

  [ResMethod]
  private void QuestRefreshPushResponseCB(QuestRefreshPushResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.QuestRefreshPushResponse, (object) response);
  }

  [ResMethod]
  private void QuestPushResponseCB(QuestPushResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.QuestPushResponse, (object) response);
  }
}
