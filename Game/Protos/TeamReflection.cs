// Decompiled with JetBrains decompiler
// Type: Protos.TeamReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class TeamReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"CgpUZWFtLnByb3RvEgZwcm90b3MaCkdhbWUucHJvdG8ilQIKDlRlYW1NZW1iZXJJbmZvEg4KBlRlYW1JZBgBIAEoAxILCgNVSUQYAiABKAkSEAoITmlja25hbWUYAyABKAkSDQoFTGV2ZWwYBCABKAUSEAoISm9pblRpbWUYBSABKAMSDAoESWNvbhgGIAEoCRIRCglJY29uRnJhbWUYByABKAkSDwoHTVJMZXZlbBgIIAEoBRIuCglDaGFyYWN0ZXIYCSABKAsyGy5wcm90b3MuVGVhbU1lbWJlckNoYXJhY3RlchIvCgpDaGFyYWN0ZXIyGAogASgLMhsucHJvdG9zLlRlYW1NZW1iZXJDaGFyYWN0ZXISDwoHUGV0TmFtZRgLIAEoCRIPCgdQZXRSYW5rGAwgASgFInwKE1RlYW1NZW1iZXJDaGFyYWN0ZXISEwoLQ2hhcmFjdGVySUQYASABKAUSEwoLRnJhbWVJdGVtSUQYAiABKAUSEQoJRnJhbWVSYW5rGAMgASgFEhQKDFdlYXBvbkl0ZW1JRBgEIAEoBRISCgpXZWFwb25SYW5rGAUgASgFIh8KEEdldFRlYW1JZFJlcXVlc3QSCwoDVUlEGAEgASgJIjAKEUdldFRlYW1JZFJlc3BvbnNlEg4KBlRlYW1JZBgBIAEoAxILCgNVSUQYAiABKAkiIwoRSW52aXRlVGVhbVJlcXVlc3QSDgoGVGFyZ2V0GAEgASgJIhQKEkludml0ZVRlYW1SZXNwb25zZSI/Cg5JbnZpdGVUZWFtUHVzaBIOCgZUZWFtSWQYASABKAMSCwoDVUlEGAIgASgJEhAKCE5pY2tuYW1lGAMgASgJIjcKFUludml0ZUJhY2tUZWFtUmVxdWVzdBIOCgZBY2NlcHQYASABKAgSDgoGVGVhbUlkGAIgASgDIhgKFkludml0ZUJhY2tUZWFtUmVzcG9uc2UiNgoMSm9pblRlYW1QdXNoEiYKBk1lbWJlchgBIAEoCzIWLnByb3Rvcy5UZWFtTWVtYmVySW5mbyIhCg9Kb2luVGVhbVJlcXVlc3QSDgoGVGVhbUlkGAEgASgDIhIKEEpvaW5UZWFtUmVzcG9uc2UiJwoVRW50ZXJPdGhlclRlYW1SZXF1ZXN0Eg4KBlRlYW1JZBgBIAEoAyIYChZFbnRlck90aGVyVGVhbVJlc3BvbnNlIlsKEk9wZXJhdGVUZWFtUmVxdWVzdBIlCgRUeXBlGAEgASgOMhcucHJvdG9zLlRlYW1PcGVyYXRlVHlwZRIOCgZUYXJnZXQYAiABKAkSDgoGUGFyYW0xGAMgASgFIlwKE09wZXJhdGVUZWFtUmVzcG9uc2USJQoEVHlwZRgBIAEoDjIXLnByb3Rvcy5UZWFtT3BlcmF0ZVR5cGUSDgoGVGFyZ2V0GAIgASgJEg4KBlBhcmFtMRgDIAEoBSKGAQoPT3BlcmF0ZVRlYW1QdXNoEiUKBFR5cGUYASABKA4yFy5wcm90b3MuVGVhbU9wZXJhdGVUeXBlEg4KBlRhcmdldBgCIAEoCRIOCgZQYXJhbTEYAyABKAUSLAoLbGV2ZWxTdGF0dXMYBCABKA4yFy5wcm90b3MuVGVhbUxldmVsU3RhdHVzIoEBCgxUZWFtSW5mb1B1c2gSDgoGVGVhbUlkGAEgASgDEg0KBUxldmVsGAIgASgFEhMKC0xldmVsU3RhdHVzGAMgASgFEhIKCkNvbmZpcm1BcnIYBCADKAkSKQoJTWVtYmVyQXJyGAUgAygLMhYucHJvdG9zLlRlYW1NZW1iZXJJbmZvIj0KGFNlbmRUZWFtTG9hZFNjZW5lUmVxdWVzdBILCgNVSUQYASABKAkSFAoMTG9hZFByb2dyZXNzGAIgASgFIhsKGVNlbmRUZWFtTG9hZFNjZW5lUmVzcG9uc2UiNgoRVGVhbUxvYWRTY2VuZVB1c2gSCwoDVUlEGAEgASgJEhQKDExvYWRQcm9ncmVzcxgCIAEoBSIoChdHTVRlYW1FbnRlckxldmVsUmVxdWVzdBINCgVMZXZlTBgBIAEoBSIpChhHTVRlYW1FbnRlckxldmVsUmVzcG9uc2USDQoFTGV2ZUwYASABKAUiowEKGFRlYW1NZW1iZXJJbmZvVXBkYXRlUHVzaBILCgNVSUQYASABKAkSKgoEVHlwZRgCIAEoDjIcLnByb3Rvcy5UZWFtTWVtYmVyVXBkYXRlVHlwZRINCgVQYXJhbRgDIAEoCRIOCgZQYXJhbTIYBCABKAUSLwoKQ2hhcmFjdGVycxgFIAMoCzIbLnByb3Rvcy5UZWFtTWVtYmVyQ2hhcmFjdGVyIiQKE01hdGNoVGVhbUFkZFJlcXVlc3QSDQoFTGV2ZWwYASABKAUiJQoUTWF0Y2hUZWFtQWRkUmVzcG9uc2USDQoFTGV2ZWwYASABKAUiGAoWTWF0Y2hUZWFtQ2FuY2VsUmVxdWVzdCIZChdNYXRjaFRlYW1DYW5jZWxSZXNwb25zZSIcChpNYXRjaFRlYW1FbnRlckxldmVsUmVxdWVzdCIsChtNYXRjaFRlYW1FbnRlckxldmVsUmVzcG9uc2USDQoFTGV2ZUwYASABKAUioQEKEVRlYW1NYXRjaEluZm9QdXNoEicKBFR5cGUYASABKA4yGS5wcm90b3MuVGVhbU1hdGNoSW5mb1R5cGUSDgoGVGVhbUlkGAIgASgDEg0KBUxldmVsGAMgASgFEiwKC2xldmVsU3RhdHVzGAQgASgOMhcucHJvdG9zLlRlYW1MZXZlbFN0YXR1cxIWCg5FbmRSZWFkU2NlVGltZRgFIAEoAyphCg9UZWFtT3BlcmF0ZVR5cGUSDAoIS2lja1RlYW0QABIMCghFeGl0VGVhbRABEg8KC0Rpc2JhbmRUZWFtEAISDwoLU2VsZWN0TGV2ZWwQAxIQCgxDb25maXJtTGV2ZWwQBCqYAQoPVGVhbUxldmVsU3RhdHVzEhQKEFRlYW1MZXZlbERlZmF1bHQQABIVChFUZWFtTGV2ZWxTZWxlY3RlZBABEhYKElRlYW1MZXZlbENvbmZpcm1lZBACEhMKD1RlYW1MZXZlbEluR2FtZRADEhUKEVRlYW1MZXZlbE1hdGNoaW5nEAQSFAoQVGVhbUxldmVsUmVhZFNlYxAFKvQBChRUZWFtTWVtYmVyVXBkYXRlVHlwZRIaChZUZWFtTWVtVXBkYXRlVHlwZV9OQU1FEAASGwoXVGVhbU1lbVVwZGF0ZVR5cGVfTEVWRUwQARIaChZUZWFtTWVtVXBkYXRlVHlwZV9JQ09OEAISIAocVGVhbU1lbVVwZGF0ZVR5cGVfSUNPTl9GUkFNRRADEh4KGlRlYW1NZW1VcGRhdGVUeXBlX01SX0xFVkVMEAQSJQohVGVhbU1lbVVwZGF0ZVR5cGVfU3F1YWRfQ2hhcmFjdGVyEAUSHgoaVGVhbU1lbVVwZGF0ZVR5cGVfUEVUX1JBTksQBipHChFUZWFtTWF0Y2hJbmZvVHlwZRIPCgtTZWxlY3RNYXRjaBAAEg8KC0NhbmNlbE1hdGNoEAESEAoMTGV2ZWxSZWFkU2NlEAJiBnByb3RvMw=="), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo(new Type[4]
  {
    typeof (TeamOperateType),
    typeof (TeamLevelStatus),
    typeof (TeamMemberUpdateType),
    typeof (TeamMatchInfoType)
  }, (Extension[]) null, new GeneratedClrTypeInfo[31 /*0x1F*/]
  {
    new GeneratedClrTypeInfo(typeof (TeamMemberInfo), (MessageParser) TeamMemberInfo.Parser, new string[12]
    {
      "TeamId",
      "UID",
      "Nickname",
      "Level",
      "JoinTime",
      "Icon",
      "IconFrame",
      "MRLevel",
      "Character",
      "Character2",
      "PetName",
      "PetRank"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (TeamMemberCharacter), (MessageParser) TeamMemberCharacter.Parser, new string[5]
    {
      "CharacterID",
      "FrameItemID",
      "FrameRank",
      "WeaponItemID",
      "WeaponRank"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetTeamIdRequest), (MessageParser) GetTeamIdRequest.Parser, new string[1]
    {
      "UID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetTeamIdResponse), (MessageParser) GetTeamIdResponse.Parser, new string[2]
    {
      "TeamId",
      "UID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (InviteTeamRequest), (MessageParser) InviteTeamRequest.Parser, new string[1]
    {
      "Target"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (InviteTeamResponse), (MessageParser) InviteTeamResponse.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (InviteTeamPush), (MessageParser) InviteTeamPush.Parser, new string[3]
    {
      "TeamId",
      "UID",
      "Nickname"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (InviteBackTeamRequest), (MessageParser) InviteBackTeamRequest.Parser, new string[2]
    {
      "Accept",
      "TeamId"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (InviteBackTeamResponse), (MessageParser) InviteBackTeamResponse.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (JoinTeamPush), (MessageParser) JoinTeamPush.Parser, new string[1]
    {
      "Member"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (JoinTeamRequest), (MessageParser) JoinTeamRequest.Parser, new string[1]
    {
      "TeamId"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (JoinTeamResponse), (MessageParser) JoinTeamResponse.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EnterOtherTeamRequest), (MessageParser) EnterOtherTeamRequest.Parser, new string[1]
    {
      "TeamId"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EnterOtherTeamResponse), (MessageParser) EnterOtherTeamResponse.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (OperateTeamRequest), (MessageParser) OperateTeamRequest.Parser, new string[3]
    {
      "Type",
      "Target",
      "Param1"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (OperateTeamResponse), (MessageParser) OperateTeamResponse.Parser, new string[3]
    {
      "Type",
      "Target",
      "Param1"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (OperateTeamPush), (MessageParser) OperateTeamPush.Parser, new string[4]
    {
      "Type",
      "Target",
      "Param1",
      "LevelStatus"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (TeamInfoPush), (MessageParser) TeamInfoPush.Parser, new string[5]
    {
      "TeamId",
      "Level",
      "LevelStatus",
      "ConfirmArr",
      "MemberArr"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SendTeamLoadSceneRequest), (MessageParser) SendTeamLoadSceneRequest.Parser, new string[2]
    {
      "UID",
      "LoadProgress"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SendTeamLoadSceneResponse), (MessageParser) SendTeamLoadSceneResponse.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (TeamLoadScenePush), (MessageParser) TeamLoadScenePush.Parser, new string[2]
    {
      "UID",
      "LoadProgress"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GMTeamEnterLevelRequest), (MessageParser) GMTeamEnterLevelRequest.Parser, new string[1]
    {
      "LeveL"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GMTeamEnterLevelResponse), (MessageParser) GMTeamEnterLevelResponse.Parser, new string[1]
    {
      "LeveL"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (TeamMemberInfoUpdatePush), (MessageParser) TeamMemberInfoUpdatePush.Parser, new string[5]
    {
      "UID",
      "Type",
      "Param",
      "Param2",
      "Characters"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MatchTeamAddRequest), (MessageParser) MatchTeamAddRequest.Parser, new string[1]
    {
      "Level"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MatchTeamAddResponse), (MessageParser) MatchTeamAddResponse.Parser, new string[1]
    {
      "Level"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MatchTeamCancelRequest), (MessageParser) MatchTeamCancelRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MatchTeamCancelResponse), (MessageParser) MatchTeamCancelResponse.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MatchTeamEnterLevelRequest), (MessageParser) MatchTeamEnterLevelRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MatchTeamEnterLevelResponse), (MessageParser) MatchTeamEnterLevelResponse.Parser, new string[1]
    {
      "LeveL"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (TeamMatchInfoPush), (MessageParser) TeamMatchInfoPush.Parser, new string[5]
    {
      "Type",
      "TeamId",
      "Level",
      "LevelStatus",
      "EndReadSceTime"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => TeamReflection.descriptor;
}
