// Decompiled with JetBrains decompiler
// Type: TPS.Net.TeamMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class TeamMsgProcessor
{
  [ResMethod]
  private void GetTeamIdResponseCB(GetTeamIdResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetTeamIdResponse, (object) response);
  }

  [ResMethod]
  private void InviteTeamResponseCB(InviteTeamResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.InviteTeamResponse, (object) response);
  }

  [ResMethod]
  private void InviteTeamPushCB(InviteTeamPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.InviteTeamPush, (object) response);
  }

  [ResMethod]
  private void InviteBackTeamResponseCB(InviteBackTeamResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.InviteBackTeamResponse, (object) response);
  }

  [ResMethod]
  private void JoinTeamResponseCB(JoinTeamResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.JoinTeamResponse, (object) response);
  }

  [ResMethod]
  private void EnterOtherTeamResponseCB(EnterOtherTeamResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.EnterOtherTeamResponse, (object) response);
  }

  [ResMethod]
  private void OperateTeamResponseCB(OperateTeamResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.OperateTeamResponse, (object) response);
  }

  [ResMethod]
  private void OperateTeamPushCB(OperateTeamPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.OperateTeamPush, (object) response);
  }

  [ResMethod]
  private void TeamInfoPushCB(TeamInfoPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.TeamInfoPush, (object) response);
  }

  [ResMethod]
  private void TeamLoadScenePushCB(TeamLoadScenePush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.TeamLoadScenePush, (object) response);
  }

  [ResMethod]
  private void GMTeamEnterLevelResponseCB(GMTeamEnterLevelResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GMTeamEnterLevelResponse, (object) response);
  }

  [ResMethod]
  private void JoinTeamPushCB(JoinTeamPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.JoinTeamPush, (object) response);
  }

  [ResMethod]
  private void SendTeamLoadSceneResponseCB(SendTeamLoadSceneResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SendTeamLoadSceneResponse, (object) response);
  }

  [ResMethod]
  private void TeamMemberInfoUpdatePushCB(TeamMemberInfoUpdatePush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.TeamMemberInfoUpdatePush, (object) response);
  }

  [ResMethod]
  private void MatchTeamAddResponseCB(MatchTeamAddResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.MatchTeamAddResponse, (object) response);
  }

  [ResMethod]
  private void MatchTeamCancelResponseCB(MatchTeamCancelResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.MatchTeamCancelResponse, (object) response);
  }

  [ResMethod]
  private void MatchTeamEnterLevelResponseCB(MatchTeamEnterLevelResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.MatchTeamEnterLevelResponse, (object) response);
  }

  [ResMethod]
  private void TeamMatchInfoPushCB(TeamMatchInfoPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.TeamMatchInfoPush, (object) response);
  }
}
