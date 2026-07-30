// Decompiled with JetBrains decompiler
// Type: Protos.CityReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class CityReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"CgpDaXR5LnByb3RvEgZwcm90b3MaCkdhbWUucHJvdG8iFgoUQ2l0eU5vZGVJbmZvc1JlcXVlc3QieAoVQ2l0eU5vZGVJbmZvc1Jlc3BvbnNlEhEKCUN1ck5vZGVJRBgBIAEoBRIPCgdDaXR5SURzGAIgAygFEiMKCU5vZGVJbmZvcxgDIAMoCzIQLnByb3Rvcy5Ob2RlSW5mbxIWCg5DaGVzdGxpbmdDb3VudBgEIAEoBSI3ChRTZXROb2RlSGlkZGVuUmVxdWVzdBIPCgdOb2RlSURzGAEgAygFEg4KBkhpZGRlbhgCIAEoCCI8ChVTZXROb2RlSGlkZGVuUmVzcG9uc2USIwoJTm9kZUluZm9zGAEgAygLMhAucHJvdG9zLk5vZGVJbmZvItsDChFTZXR0bGVEYXRhUmVxdWVzdBISCgpMZXZlbENsZWFyGAEgASgIEg4KBkNpdHlJRBgCIAEoBRIPCgdMZXZlbElEGAMgASgFEhcKD0NoZXN0bGluZ1Bvb2xJRBgEIAEoBRIoCghTdGF0RGF0YRgFIAMoCzIWLnByb3Rvcy5TdGF0QWN0aW9uRGF0YRIzChFDaGFyYWN0ZXJFeHBJbmZvcxgGIAMoCzIYLnByb3Rvcy5DaGFyYWN0ZXJFeHBJbmZvEjMKEUFjY29tcGFueUV4cEluZm9zGAcgAygLMhgucHJvdG9zLkFjY29tcGFueUV4cEluZm8SJQoJRW5lbXlEYXRhGAggAygLMhIucHJvdG9zLkVuZW15Q291bnQSMQoETG9vdBgJIAMoCzIjLnByb3Rvcy5TZXR0bGVEYXRhUmVxdWVzdC5Mb290RW50cnkSFAoMQmF0dGxlUG9pbnRzGAogASgFEhcKD0ZpbmFsTW9uc3RlckV4cBgLIAEoBRIXCg9DYWxjdWxhdGVSZXN1bHQYDCABKAgSFQoNU3RhbGtlcldlaWdodBgNIAEoAhorCglMb290RW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgFOgI4ASLeBgoSU2V0dGxlRGF0YVJlc3BvbnNlEhIKCkxldmVsQ2xlYXIYASABKAgSFgoOQ2hlc3RsaW5nQ291bnQYAiABKAUSIwoJTm9kZUluZm9zGAMgAygLMhAucHJvdG9zLk5vZGVJbmZvEjMKEVNldHRsZVJld2FyZEluZm9zGAQgAygLMhgucHJvdG9zLlNldHRsZVJld2FyZEluZm8SLAoQQmF0dGxlVXBkYXRlSW5mbxgFIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvEisKD1F1ZXN0VXBkYXRlSW5mbxgGIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvEiwKEFNldHRsZVVwZGF0ZUluZm8YByABKAsyEi5wcm90b3MuVXBkYXRlSW5mbxIvChNDaGVzdGxpbmdVcGRhdGVJbmZvGAggASgLMhIucHJvdG9zLlVwZGF0ZUluZm8SKAoJUXVlc3REYXRhGAkgAygLMhUucHJvdG9zLlNob3dRdWVzdERhdGESMwoRQ2hhcmFjdGVyRXhwSW5mb3MYCiADKAsyGC5wcm90b3MuQ2hhcmFjdGVyRXhwSW5mbxIzChFBY2NvbXBhbnlFeHBJbmZvcxgLIAMoCzIYLnByb3Rvcy5BY2NvbXBhbnlFeHBJbmZvEhgKEEZpbmlzaGVkUXVlc3RJRHMYDCADKAUSSAoPRmVhdHVyZVN0YXR1c2VzGA0gAygLMi8ucHJvdG9zLlNldHRsZURhdGFSZXNwb25zZS5GZWF0dXJlU3RhdHVzZXNFbnRyeRIYChBOZXh0U3RvcnlMZXZlbElEGA4gAygFEhwKFEZpbmlzaGVkUXVlc3RQYWNrSURzGA8gAygFEi4KDlRyYWNrUXVlc3REYXRhGBAgAygLMhYucHJvdG9zLlRyYWNrUXVlc3REYXRhEg8KB0xldmVsSUQYESABKAUSIgoIU3RhdERhdGEYEiADKAsyEC5wcm90b3MuU3RhdERhdGESJAoJQm9vc3REYXRhGBMgAygLMhEucHJvdG9zLkJvb3N0VHlwZRpNChRGZWF0dXJlU3RhdHVzZXNFbnRyeRILCgNrZXkYASABKAUSJAoFdmFsdWUYAiABKA4yFS5wcm90b3MuRmVhdHVyZVN0YXR1czoCOAEi6AcKF1NjZW5lR2FtZVNldHRsZURhdGFQdXNoEhIKCkxldmVsQ2xlYXIYASABKAgSFgoOQ2hlc3RsaW5nQ291bnQYAiABKAUSIwoJTm9kZUluZm9zGAMgAygLMhAucHJvdG9zLk5vZGVJbmZvEiwKEEJhdHRsZVVwZGF0ZUluZm8YBSABKAsyEi5wcm90b3MuVXBkYXRlSW5mbxIrCg9RdWVzdFVwZGF0ZUluZm8YBiABKAsyEi5wcm90b3MuVXBkYXRlSW5mbxIsChBTZXR0bGVVcGRhdGVJbmZvGAcgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8SLwoTQ2hlc3RsaW5nVXBkYXRlSW5mbxgIIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvEigKCVF1ZXN0RGF0YRgJIAMoCzIVLnByb3Rvcy5TaG93UXVlc3REYXRhEjMKEUNoYXJhY3RlckV4cEluZm9zGAogAygLMhgucHJvdG9zLkNoYXJhY3RlckV4cEluZm8SMwoRQWNjb21wYW55RXhwSW5mb3MYCyADKAsyGC5wcm90b3MuQWNjb21wYW55RXhwSW5mbxIYChBGaW5pc2hlZFF1ZXN0SURzGAwgAygFEk0KD0ZlYXR1cmVTdGF0dXNlcxgNIAMoCzI0LnByb3Rvcy5TY2VuZUdhbWVTZXR0bGVEYXRhUHVzaC5GZWF0dXJlU3RhdHVzZXNFbnRyeRIYChBOZXh0U3RvcnlMZXZlbElEGA4gAygFEhwKFEZpbmlzaGVkUXVlc3RQYWNrSURzGA8gAygFEi4KDlRyYWNrUXVlc3REYXRhGBAgAygLMhYucHJvdG9zLlRyYWNrUXVlc3REYXRhEg8KB0xldmVsSUQYESABKAUSIgoIU3RhdERhdGEYEiADKAsyEC5wcm90b3MuU3RhdERhdGESRQoLUXVlc3RSZXdhcmQYEyADKAsyMC5wcm90b3MuU2NlbmVHYW1lU2V0dGxlRGF0YVB1c2guUXVlc3RSZXdhcmRFbnRyeRITCgtMZXZlbFNldHRsZRgUIAEoCBIRCglDbGVhclRpbWUYFSABKAUSEQoJTmV4dFJvdW5kGBYgASgFEiMKCFRtcEJvb3N0GBcgAygLMhEucHJvdG9zLkJvb3N0VHlwZRpNChRGZWF0dXJlU3RhdHVzZXNFbnRyeRILCgNrZXkYASABKAUSJAoFdmFsdWUYAiABKA4yFS5wcm90b3MuRmVhdHVyZVN0YXR1czoCOAEaMgoQUXVlc3RSZXdhcmRFbnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiABKAU6AjgBIjcKHkluZ2FtZUludGVyYWN0aW9uQ2hhbmdlUmVxdWVzdBIVCg1JbnRlcmFjdGlvbklEGAEgASgFInEKH0luZ2FtZUludGVyYWN0aW9uQ2hhbmdlUmVzcG9uc2USDgoGTm9kZUlEGAEgASgFEhYKDkludGVyYWN0aW9uSURzGAIgAygFEiYKClVwZGF0ZUluZm8YAyABKAsyEi5wcm90b3MuVXBkYXRlSW5mbyIyCg9TaW5nbGVFbmVteURyb3ASHwoFRHJvcHMYASADKAsyEC5wcm90b3MuSXRlbUluZm8iogEKDUVuZW15RHJvcEluZm8SQQoORHJvcEJ5UG9zaXRpb24YASADKAsyKS5wcm90b3MuRW5lbXlEcm9wSW5mby5Ecm9wQnlQb3NpdGlvbkVudHJ5Gk4KE0Ryb3BCeVBvc2l0aW9uRW50cnkSCwoDa2V5GAEgASgFEiYKBXZhbHVlGAIgASgLMhcucHJvdG9zLlNpbmdsZUVuZW15RHJvcDoCOAEiJAoRTGV2ZWxCZWdpblJlcXVlc3QSDwoHTGV2ZWxJRBgBIAEoBSKHAgoSTGV2ZWxCZWdpblJlc3BvbnNlEg8KB0xldmVsSUQYASABKAUSUAoTSW50ZXJhY3Rpb25Ecm9wTGlzdBgCIAMoCzIzLnByb3Rvcy5MZXZlbEJlZ2luUmVzcG9uc2UuSW50ZXJhY3Rpb25Ecm9wTGlzdEVudHJ5EiQKCUJvb3N0RGF0YRgDIAMoCzIRLnByb3Rvcy5Cb29zdFR5cGUSFQoNU3RhbGtlcldlaWdodBgEIAEoAhpRChhJbnRlcmFjdGlvbkRyb3BMaXN0RW50cnkSCwoDa2V5GAEgASgFEiQKBXZhbHVlGAIgASgLMhUucHJvdG9zLkVuZW15RHJvcEluZm86AjgBIkwKFUxldmVsRW5lbXlEcm9wUmVxdWVzdBINCgVTZXFJRBgBIAEoBRITCgtFbmVteUxvb3RJRBgCIAEoBRIPCgdMZXZlbElEGAMgASgFIooCChZMZXZlbEVuZW15RHJvcFJlc3BvbnNlEg0KBVNlcUlEGAEgASgFEg8KB1R1cm5OdW0YAiABKAUSEwoLRW5lbXlMb290SUQYAyABKAUSRgoMVHlwZURyb3BMaXN0GAQgAygLMjAucHJvdG9zLkxldmVsRW5lbXlEcm9wUmVzcG9uc2UuVHlwZURyb3BMaXN0RW50cnkSJwoIQm9zc0Ryb3AYBSABKAsyFS5wcm90b3MuRW5lbXlEcm9wSW5mbxpKChFUeXBlRHJvcExpc3RFbnRyeRILCgNrZXkYASABKAUSJAoFdmFsdWUYAiABKAsyFS5wcm90b3MuRW5lbXlEcm9wSW5mbzoCOAEiJwoUTGV2ZWxSZXNvdXJjZVJlcXVlc3QSDwoHTGV2ZWxJRBgBIAEoBSIzChJTaW5nbGVSb29tUmVzb3VyY2USDgoGUm9vbUlEGAEgASgFEg0KBVJlc0lEGAIgASgFIlsKFUxldmVsUmVzb3VyY2VSZXNwb25zZRIPCgdMZXZlbElEGAEgASgFEjEKDUxldmVsUmVzSW5mb3MYAiADKAsyGi5wcm90b3MuU2luZ2xlUm9vbVJlc291cmNlIisKElN0YWxrZXJEcm9wUmVxdWVzdBIVCg1TdGFsa2VyV2VpZ2h0GAEgASgCIlQKE1N0YWxrZXJEcm9wUmVzcG9uc2USDwoHRW5lbXlJRBgBIAEoBRIsCgtTdGFsa2VyRHJvcBgCIAEoCzIXLnByb3Rvcy5TaW5nbGVFbmVteURyb3AiLgocQ2hlYXRTdGFsa2VyV2VpZ2h0U2V0UmVxdWVzdBIOCgZXZWlnaHQYASABKAIiLwodQ2hlYXRTdGFsa2VyV2VpZ2h0U2V0UmVzcG9uc2USDgoGV2VpZ2h0GAEgASgCYgZwcm90bzM="), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo((Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[22]
  {
    new GeneratedClrTypeInfo(typeof (CityNodeInfosRequest), (MessageParser) CityNodeInfosRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CityNodeInfosResponse), (MessageParser) CityNodeInfosResponse.Parser, new string[4]
    {
      "CurNodeID",
      "CityIDs",
      "NodeInfos",
      "ChestlingCount"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SetNodeHiddenRequest), (MessageParser) SetNodeHiddenRequest.Parser, new string[2]
    {
      "NodeIDs",
      "Hidden"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SetNodeHiddenResponse), (MessageParser) SetNodeHiddenResponse.Parser, new string[1]
    {
      "NodeInfos"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SettleDataRequest), (MessageParser) SettleDataRequest.Parser, new string[13]
    {
      "LevelClear",
      "CityID",
      "LevelID",
      "ChestlingPoolID",
      "StatData",
      "CharacterExpInfos",
      "AccompanyExpInfos",
      "EnemyData",
      "Loot",
      "BattlePoints",
      "FinalMonsterExp",
      "CalculateResult",
      "StalkerWeight"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (SettleDataResponse), (MessageParser) SettleDataResponse.Parser, new string[19]
    {
      "LevelClear",
      "ChestlingCount",
      "NodeInfos",
      "SettleRewardInfos",
      "BattleUpdateInfo",
      "QuestUpdateInfo",
      "SettleUpdateInfo",
      "ChestlingUpdateInfo",
      "QuestData",
      "CharacterExpInfos",
      "AccompanyExpInfos",
      "FinishedQuestIDs",
      "FeatureStatuses",
      "NextStoryLevelID",
      "FinishedQuestPackIDs",
      "TrackQuestData",
      "LevelID",
      "StatData",
      "BoostData"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (SceneGameSettleDataPush), (MessageParser) SceneGameSettleDataPush.Parser, new string[22]
    {
      "LevelClear",
      "ChestlingCount",
      "NodeInfos",
      "BattleUpdateInfo",
      "QuestUpdateInfo",
      "SettleUpdateInfo",
      "ChestlingUpdateInfo",
      "QuestData",
      "CharacterExpInfos",
      "AccompanyExpInfos",
      "FinishedQuestIDs",
      "FeatureStatuses",
      "NextStoryLevelID",
      "FinishedQuestPackIDs",
      "TrackQuestData",
      "LevelID",
      "StatData",
      "QuestReward",
      "LevelSettle",
      "ClearTime",
      "NextRound",
      "TmpBoost"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[2]),
    new GeneratedClrTypeInfo(typeof (IngameInteractionChangeRequest), (MessageParser) IngameInteractionChangeRequest.Parser, new string[1]
    {
      "InteractionID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (IngameInteractionChangeResponse), (MessageParser) IngameInteractionChangeResponse.Parser, new string[3]
    {
      "NodeID",
      "InteractionIDs",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SingleEnemyDrop), (MessageParser) SingleEnemyDrop.Parser, new string[1]
    {
      "Drops"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EnemyDropInfo), (MessageParser) EnemyDropInfo.Parser, new string[1]
    {
      "DropByPosition"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (LevelBeginRequest), (MessageParser) LevelBeginRequest.Parser, new string[1]
    {
      "LevelID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (LevelBeginResponse), (MessageParser) LevelBeginResponse.Parser, new string[4]
    {
      "LevelID",
      "InteractionDropList",
      "BoostData",
      "StalkerWeight"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (LevelEnemyDropRequest), (MessageParser) LevelEnemyDropRequest.Parser, new string[3]
    {
      "SeqID",
      "EnemyLootID",
      "LevelID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (LevelEnemyDropResponse), (MessageParser) LevelEnemyDropResponse.Parser, new string[5]
    {
      "SeqID",
      "TurnNum",
      "EnemyLootID",
      "TypeDropList",
      "BossDrop"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (LevelResourceRequest), (MessageParser) LevelResourceRequest.Parser, new string[1]
    {
      "LevelID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SingleRoomResource), (MessageParser) SingleRoomResource.Parser, new string[2]
    {
      "RoomID",
      "ResID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (LevelResourceResponse), (MessageParser) LevelResourceResponse.Parser, new string[2]
    {
      "LevelID",
      "LevelResInfos"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (StalkerDropRequest), (MessageParser) StalkerDropRequest.Parser, new string[1]
    {
      "StalkerWeight"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (StalkerDropResponse), (MessageParser) StalkerDropResponse.Parser, new string[2]
    {
      "EnemyID",
      "StalkerDrop"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatStalkerWeightSetRequest), (MessageParser) CheatStalkerWeightSetRequest.Parser, new string[1]
    {
      "Weight"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatStalkerWeightSetResponse), (MessageParser) CheatStalkerWeightSetResponse.Parser, new string[1]
    {
      "Weight"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => CityReflection.descriptor;
}
