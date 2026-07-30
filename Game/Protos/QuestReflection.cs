// Decompiled with JetBrains decompiler
// Type: Protos.QuestReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class QuestReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"CgtRdWVzdC5wcm90bxIGcHJvdG9zGgpHYW1lLnByb3RvIhIKEFF1ZXN0TGlzdFJlcXVlc3QixQEKEVF1ZXN0TGlzdFJlc3BvbnNlEiwKCVF1ZXN0RGF0YRgBIAMoCzIZLnByb3Rvcy5TaG93UXVlc3RTdGVwRGF0YRIuCg9CYXR0bGVRdWVzdERhdGEYAiADKAsyFS5wcm90b3MuU2hvd1F1ZXN0RGF0YRIiCghTdGF0RGF0YRgDIAMoCzIQLnByb3Rvcy5TdGF0RGF0YRIuCg5UcmFja1F1ZXN0RGF0YRgEIAMoCzIWLnByb3Rvcy5UcmFja1F1ZXN0RGF0YSJNChRTZXRRdWVzdFN0ZXBzUmVxdWVzdBI1ChFRdWVzdFBvb2xTdGVwRGF0YRgBIAMoCzIaLnByb3Rvcy5RdWVzdFBvb2xXaXRoU3RlcHMiyQEKFVNldFF1ZXN0U3RlcHNSZXNwb25zZRIyChBJbnRlcmFjdGlvblN0YXRlGAEgAygLMhgucHJvdG9zLkludGVyYWN0aW9uU3RhdGUSIwoJTm9kZUluZm9zGAIgAygLMhAucHJvdG9zLk5vZGVJbmZvEi8KCVNxdWFkSW5mbxgDIAEoCzIcLnByb3Rvcy5DaGFyYWN0ZXJTcXVhZEZvcm1hdBImCgpVcGRhdGVJbmZvGAQgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8iKgoTQWRkUXVlc3RQb29sUmVxdWVzdBITCgtRdWVzdFBvb2xJRBgBIAEoBSKVAQoUQWRkUXVlc3RQb29sUmVzcG9uc2USKAoJUXVlc3REYXRhGAEgAygLMhUucHJvdG9zLlNob3dRdWVzdERhdGESIwoJTm9kZUluZm9zGAIgAygLMhAucHJvdG9zLk5vZGVJbmZvEi4KDlRyYWNrUXVlc3REYXRhGAMgAygLMhYucHJvdG9zLlRyYWNrUXVlc3REYXRhIjwKEEFkZFF1ZXN0UG9vbFB1c2gSKAoJUXVlc3REYXRhGAEgAygLMhUucHJvdG9zLlNob3dRdWVzdERhdGEiOAoQVHJhY2tUYXNrUmVxdWVzdBITCgtRdWVzdFBvb2xJRBgBIAEoBRIPCgdRdWVzdElEGAIgASgFIkMKEVRyYWNrVGFza1Jlc3BvbnNlEi4KDlRyYWNrUXVlc3REYXRhGAEgAygLMhYucHJvdG9zLlRyYWNrUXVlc3REYXRhIj4KFkNhbmNlbFRyYWNrVGFza1JlcXVlc3QSEwoLUXVlc3RQb29sSUQYASABKAUSDwoHUXVlc3RJRBgCIAEoBSJJChdDYW5jZWxUcmFja1Rhc2tSZXNwb25zZRIuCg5UcmFja1F1ZXN0RGF0YRgBIAMoCzIWLnByb3Rvcy5UcmFja1F1ZXN0RGF0YSI/ChNRdWVzdFRhZ1N0YXRSZXF1ZXN0EigKCFN0YXREYXRhGAEgAygLMhYucHJvdG9zLlN0YXRBY3Rpb25EYXRhIjoKFFF1ZXN0VGFnU3RhdFJlc3BvbnNlEiIKCFN0YXREYXRhGAEgAygLMhAucHJvdG9zLlN0YXREYXRhIjcKEVF1ZXN0UHVzaFJlc3BvbnNlEiIKCFN0YXREYXRhGAEgAygLMhAucHJvdG9zLlN0YXREYXRhImkKEVF1ZXN0U3RhcnRSZXF1ZXN0EioKCVF1ZXN0RGF0YRgBIAMoCzIXLnByb3Rvcy5RdWVzdFJld2FyZERhdGESKAoIU3RhdERhdGEYAiADKAsyFi5wcm90b3MuU3RhdEFjdGlvbkRhdGEiYwoSUXVlc3RTdGFydFJlc3BvbnNlEigKCVF1ZXN0RGF0YRgBIAMoCzIVLnByb3Rvcy5TaG93UXVlc3REYXRhEiMKCU5vZGVJbmZvcxgCIAMoCzIQLnByb3Rvcy5Ob2RlSW5mbyJ5ChJRdWVzdFJld2FyZFJlcXVlc3QSKgoJUXVlc3REYXRhGAEgAygLMhcucHJvdG9zLlF1ZXN0UmV3YXJkRGF0YRIoCghTdGF0RGF0YRgCIAMoCzIWLnByb3Rvcy5TdGF0QWN0aW9uRGF0YRINCgVTZXFJRBgDIAEoBSIyCg9RdWVzdFJld2FyZERhdGESDwoHUXVlc3RJRBgBIAEoBRIOCgZMaW5lSUQYAiADKAUivgMKE1F1ZXN0UmV3YXJkUmVzcG9uc2USKAoJUXVlc3REYXRhGAEgAygLMhUucHJvdG9zLlNob3dRdWVzdERhdGESHwoFSXRlbXMYAiABKAsyEC5wcm90b3MuSXRlbUxpc3QSJgoKVXBkYXRlSW5mbxgDIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvEiMKCU5vZGVJbmZvcxgEIAMoCzIQLnByb3Rvcy5Ob2RlSW5mbxIYChBGaW5pc2hlZFF1ZXN0SURzGAUgAygFEhwKFEZpbmlzaGVkUXVlc3RQYWNrSURzGAYgAygFEi4KDlRyYWNrUXVlc3REYXRhGAcgAygLMhYucHJvdG9zLlRyYWNrUXVlc3REYXRhEkkKD0ZlYXR1cmVTdGF0dXNlcxgIIAMoCzIwLnByb3Rvcy5RdWVzdFJld2FyZFJlc3BvbnNlLkZlYXR1cmVTdGF0dXNlc0VudHJ5Eg0KBVNlcUlEGAkgASgFGk0KFEZlYXR1cmVTdGF0dXNlc0VudHJ5EgsKA2tleRgBIAEoBRIkCgV2YWx1ZRgCIAEoDjIVLnByb3Rvcy5GZWF0dXJlU3RhdHVzOgI4ASI9ChhDaG9vc2VRdWVzdFJld2FyZFJlcXVlc3QSDwoHUXVlc3RJRBgBIAEoBRIQCghSZXdhcmRJRBgCIAEoBSJIChlDaG9vc2VRdWVzdFJld2FyZFJlc3BvbnNlEisKDUJhY2tQYWNrSXRlbXMYASADKAsyFC5wcm90b3MuQmFja1BhY2tJdGVtIkkKGVJlY2VpdmVRdWVzdFJld2FyZFJlcXVlc3QSLAoNUXVlc3RQYWNrRGF0YRgBIAMoCzIVLnByb3Rvcy5RdWVzdFBhY2tEYXRhIjYKDVF1ZXN0UGFja0RhdGESEwoLUXVlc3RQb29sSUQYASABKAUSEAoIUXVlc3RJRHMYAiADKAUijwEKGlJlY2VpdmVRdWVzdFJld2FyZFJlc3BvbnNlEigKCVF1ZXN0RGF0YRgBIAMoCzIVLnByb3Rvcy5TaG93UXVlc3REYXRhEh8KBUl0ZW1zGAIgASgLMhAucHJvdG9zLkl0ZW1MaXN0EiYKClVwZGF0ZUluZm8YAyABKAsyEi5wcm90b3MuVXBkYXRlSW5mbyKUAQoYQmF0dGxlUXVlc3RSZXdhcmRSZXF1ZXN0EjAKCVF1ZXN0RGF0YRgBIAMoCzIdLnByb3Rvcy5CYXR0bGVRdWVzdFJld2FyZERhdGESKAoIU3RhdERhdGEYAiADKAsyFi5wcm90b3MuU3RhdEFjdGlvbkRhdGESDQoFUm91bmQYAyABKAUSDQoFU2VxSUQYBCABKAUilAEKFUJhdHRsZVF1ZXN0UmV3YXJkRGF0YRIPCgdRdWVzdElEGAEgASgFEiYKBVN0YXRlGAIgASgOMhcucHJvdG9zLlJld2FyZFN0YXRlVHlwZRItCghTdGVwRGF0YRgDIAMoCzIbLnByb3Rvcy5CYXR0bGVRdWVzdFN0ZXBEYXRhEhMKC1Jld2FyZEluZGV4GAQgASgFIk0KE0JhdHRsZVF1ZXN0U3RlcERhdGESDgoGU3RlcElEGAEgASgFEiYKBVN0YXRlGAIgASgOMhcucHJvdG9zLlJld2FyZFN0YXRlVHlwZSLZAQoZQmF0dGxlUXVlc3RSZXdhcmRSZXNwb25zZRIwCglRdWVzdERhdGEYASADKAsyHS5wcm90b3MuQmF0dGxlUXVlc3RSZXdhcmREYXRhEh8KBUl0ZW1zGAIgASgLMhAucHJvdG9zLkl0ZW1MaXN0EiYKClVwZGF0ZUluZm8YAyABKAsyEi5wcm90b3MuVXBkYXRlSW5mbxINCgVSb3VuZBgEIAEoBRINCgVTZXFJRBgFIAEoBRIjCghUbXBCb29zdBgGIAMoCzIRLnByb3Rvcy5Cb29zdFR5cGUiTQoSQmF0dGxlTmV3UXVlc3REYXRhEg8KB1F1ZXN0SUQYASABKAUSJgoFU3RhdGUYAiABKA4yFy5wcm90b3MuUmV3YXJkU3RhdGVUeXBlIhoKGFF1ZXN0UmVmcmVzaFB1c2hSZXNwb25zZWIGcHJvdG8z"), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo((Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[30]
  {
    new GeneratedClrTypeInfo(typeof (QuestListRequest), (MessageParser) QuestListRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (QuestListResponse), (MessageParser) QuestListResponse.Parser, new string[4]
    {
      "QuestData",
      "BattleQuestData",
      "StatData",
      "TrackQuestData"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SetQuestStepsRequest), (MessageParser) SetQuestStepsRequest.Parser, new string[1]
    {
      "QuestPoolStepData"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SetQuestStepsResponse), (MessageParser) SetQuestStepsResponse.Parser, new string[4]
    {
      "InteractionState",
      "NodeInfos",
      "SquadInfo",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (AddQuestPoolRequest), (MessageParser) AddQuestPoolRequest.Parser, new string[1]
    {
      "QuestPoolID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (AddQuestPoolResponse), (MessageParser) AddQuestPoolResponse.Parser, new string[3]
    {
      "QuestData",
      "NodeInfos",
      "TrackQuestData"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (AddQuestPoolPush), (MessageParser) AddQuestPoolPush.Parser, new string[1]
    {
      "QuestData"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (TrackTaskRequest), (MessageParser) TrackTaskRequest.Parser, new string[2]
    {
      "QuestPoolID",
      "QuestID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (TrackTaskResponse), (MessageParser) TrackTaskResponse.Parser, new string[1]
    {
      "TrackQuestData"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CancelTrackTaskRequest), (MessageParser) CancelTrackTaskRequest.Parser, new string[2]
    {
      "QuestPoolID",
      "QuestID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CancelTrackTaskResponse), (MessageParser) CancelTrackTaskResponse.Parser, new string[1]
    {
      "TrackQuestData"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (QuestTagStatRequest), (MessageParser) QuestTagStatRequest.Parser, new string[1]
    {
      "StatData"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (QuestTagStatResponse), (MessageParser) QuestTagStatResponse.Parser, new string[1]
    {
      "StatData"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (QuestPushResponse), (MessageParser) QuestPushResponse.Parser, new string[1]
    {
      "StatData"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (QuestStartRequest), (MessageParser) QuestStartRequest.Parser, new string[2]
    {
      "QuestData",
      "StatData"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (QuestStartResponse), (MessageParser) QuestStartResponse.Parser, new string[2]
    {
      "QuestData",
      "NodeInfos"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (QuestRewardRequest), (MessageParser) QuestRewardRequest.Parser, new string[3]
    {
      "QuestData",
      "StatData",
      "SeqID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (QuestRewardData), (MessageParser) QuestRewardData.Parser, new string[2]
    {
      "QuestID",
      "LineID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (QuestRewardResponse), (MessageParser) QuestRewardResponse.Parser, new string[9]
    {
      "QuestData",
      "Items",
      "UpdateInfo",
      "NodeInfos",
      "FinishedQuestIDs",
      "FinishedQuestPackIDs",
      "TrackQuestData",
      "FeatureStatuses",
      "SeqID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (ChooseQuestRewardRequest), (MessageParser) ChooseQuestRewardRequest.Parser, new string[2]
    {
      "QuestID",
      "RewardID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ChooseQuestRewardResponse), (MessageParser) ChooseQuestRewardResponse.Parser, new string[1]
    {
      "BackPackItems"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReceiveQuestRewardRequest), (MessageParser) ReceiveQuestRewardRequest.Parser, new string[1]
    {
      "QuestPackData"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (QuestPackData), (MessageParser) QuestPackData.Parser, new string[2]
    {
      "QuestPoolID",
      "QuestIDs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReceiveQuestRewardResponse), (MessageParser) ReceiveQuestRewardResponse.Parser, new string[3]
    {
      "QuestData",
      "Items",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BattleQuestRewardRequest), (MessageParser) BattleQuestRewardRequest.Parser, new string[4]
    {
      "QuestData",
      "StatData",
      "Round",
      "SeqID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BattleQuestRewardData), (MessageParser) BattleQuestRewardData.Parser, new string[4]
    {
      "QuestID",
      "State",
      "StepData",
      "RewardIndex"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BattleQuestStepData), (MessageParser) BattleQuestStepData.Parser, new string[2]
    {
      "StepID",
      "State"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BattleQuestRewardResponse), (MessageParser) BattleQuestRewardResponse.Parser, new string[6]
    {
      "QuestData",
      "Items",
      "UpdateInfo",
      "Round",
      "SeqID",
      "TmpBoost"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BattleNewQuestData), (MessageParser) BattleNewQuestData.Parser, new string[2]
    {
      "QuestID",
      "State"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (QuestRefreshPushResponse), (MessageParser) QuestRefreshPushResponse.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => QuestReflection.descriptor;
}
