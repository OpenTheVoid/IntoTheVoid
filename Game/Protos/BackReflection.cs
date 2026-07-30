// Decompiled with JetBrains decompiler
// Type: Protos.BackReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class BackReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"CgpCYWNrLnByb3RvEgZwcm90b3MaCkdhbWUucHJvdG8iEQoPQmFja0luZm9SZXF1ZXN0It4BChBCYWNrSW5mb1Jlc3BvbnNlEg4KBkJhY2tJRBgBIAEoBRIqCgxCYWNrU2lnbkluZm8YAiABKAsyFC5wcm90b3MuQmFja1NpZ25JbmZvEjAKD0JhY2tNaXNzaW9uSW5mbxgDIAEoCzIXLnByb3Rvcy5CYWNrTWlzc2lvbkluZm8SFAoMU2hvcE9wZW5GbGFnGAQgASgFEjIKEEJhY2tSZWNoYXJnZUluZm8YBSABKAsyGC5wcm90b3MuQmFja1JlY2hhcmdlSW5mbxISCgpCYWNrTGVuZ3RoGAYgASgDIiMKEUJhY2tOZXdBY3RpdmVQdXNoEg4KBkJhY2tJRBgBIAEoBSI0CgxCYWNrU2lnbkluZm8SEAoIQ2hlY2tEYXkYASABKAUSEgoKUGlja2VkRGF5cxgCIAMoBSIvChpCYWNrU2lnbkNoZWNrUmV3YXJkUmVxdWVzdBIRCglSZXdhcmREYXkYASABKAUiWAobQmFja1NpZ25DaGVja1Jld2FyZFJlc3BvbnNlEhEKCVJld2FyZERheRgBIAEoBRImCgpVcGRhdGVJbmZvGAIgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8idwoPQmFja01pc3Npb25JbmZvEhIKCk1pc3Npb25JRHMYASADKAUSKAoLTWlzc2lvbkRhdGEYAiADKAsyEy5wcm90b3MuTWlzc2lvbkRhdGESFAoMUGlja2VkUmV3YXJkGAMgAygFEhAKCFByb2dyZXNzGAQgASgFIjAKGkJhY2tNaXNzaW9uQ29tcGxldGVSZXF1ZXN0EhIKCk1pc3Npb25JRHMYASADKAUiTwobQmFja01pc3Npb25Db21wbGV0ZVJlc3BvbnNlEjAKD0JhY2tNaXNzaW9uSW5mbxgBIAEoCzIXLnByb3Rvcy5CYWNrTWlzc2lvbkluZm8iMQocQmFja01pc3Npb25QaWNrUmV3YXJkUmVxdWVzdBIRCglSZXdhcmRJRHMYASADKAUiewodQmFja01pc3Npb25QaWNrUmV3YXJkUmVzcG9uc2USEQoJUmV3YXJkSURzGAEgAygFEh8KBUl0ZW1zGAIgASgLMhAucHJvdG9zLkl0ZW1MaXN0EiYKClVwZGF0ZUluZm8YAyABKAsyEi5wcm90b3MuVXBkYXRlSW5mbyI/ChNCYWNrTWlzc2lvbkRhdGFQdXNoEigKC01pc3Npb25EYXRhGAEgAygLMhMucHJvdG9zLk1pc3Npb25EYXRhIlMKEEJhY2tSZWNoYXJnZUluZm8SFAoMUmVhbFByb2dyZXNzGAEgASgFEhMKC01heFByb2dyZXNzGAIgASgFEhQKDFBpY2tlZFJld2FyZBgDIAMoBSJIChZCYWNrUmVjaGFyZ2VDaGFuZ2VQdXNoEi4KDFJlY2hhcmdlSW5mbxgBIAEoCzIYLnByb3Rvcy5CYWNrUmVjaGFyZ2VJbmZvIjEKHUJhY2tSZWNoYXJnZVJld2FyZFBpY2tSZXF1ZXN0EhAKCFJld2FyZElEGAEgAygFIooBCh5CYWNrUmVjaGFyZ2VSZXdhcmRQaWNrUmVzcG9uc2USEAoIUmV3YXJkSUQYASADKAUSLgoMUmVjaGFyZ2VJbmZvGAIgASgLMhgucHJvdG9zLkJhY2tSZWNoYXJnZUluZm8SJgoKVXBkYXRlSW5mbxgDIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvIhwKGkJhY2tOZXdBY3RpdmVSZXdhcmRSZXF1ZXN0IkUKG0JhY2tOZXdBY3RpdmVSZXdhcmRSZXNwb25zZRImCgpVcGRhdGVJbmZvGAEgASgLMhIucHJvdG9zLlVwZGF0ZUluZm9iBnByb3RvMw=="), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo((Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[18]
  {
    new GeneratedClrTypeInfo(typeof (BackInfoRequest), (MessageParser) BackInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BackInfoResponse), (MessageParser) BackInfoResponse.Parser, new string[6]
    {
      "BackID",
      "BackSignInfo",
      "BackMissionInfo",
      "ShopOpenFlag",
      "BackRechargeInfo",
      "BackLength"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BackNewActivePush), (MessageParser) BackNewActivePush.Parser, new string[1]
    {
      "BackID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BackSignInfo), (MessageParser) BackSignInfo.Parser, new string[2]
    {
      "CheckDay",
      "PickedDays"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BackSignCheckRewardRequest), (MessageParser) BackSignCheckRewardRequest.Parser, new string[1]
    {
      "RewardDay"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BackSignCheckRewardResponse), (MessageParser) BackSignCheckRewardResponse.Parser, new string[2]
    {
      "RewardDay",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BackMissionInfo), (MessageParser) BackMissionInfo.Parser, new string[4]
    {
      "MissionIDs",
      "MissionData",
      "PickedReward",
      "Progress"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BackMissionCompleteRequest), (MessageParser) BackMissionCompleteRequest.Parser, new string[1]
    {
      "MissionIDs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BackMissionCompleteResponse), (MessageParser) BackMissionCompleteResponse.Parser, new string[1]
    {
      "BackMissionInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BackMissionPickRewardRequest), (MessageParser) BackMissionPickRewardRequest.Parser, new string[1]
    {
      "RewardIDs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BackMissionPickRewardResponse), (MessageParser) BackMissionPickRewardResponse.Parser, new string[3]
    {
      "RewardIDs",
      "Items",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BackMissionDataPush), (MessageParser) BackMissionDataPush.Parser, new string[1]
    {
      "MissionData"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BackRechargeInfo), (MessageParser) BackRechargeInfo.Parser, new string[3]
    {
      "RealProgress",
      "MaxProgress",
      "PickedReward"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BackRechargeChangePush), (MessageParser) BackRechargeChangePush.Parser, new string[1]
    {
      "RechargeInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BackRechargeRewardPickRequest), (MessageParser) BackRechargeRewardPickRequest.Parser, new string[1]
    {
      "RewardID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BackRechargeRewardPickResponse), (MessageParser) BackRechargeRewardPickResponse.Parser, new string[3]
    {
      "RewardID",
      "RechargeInfo",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BackNewActiveRewardRequest), (MessageParser) BackNewActiveRewardRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BackNewActiveRewardResponse), (MessageParser) BackNewActiveRewardResponse.Parser, new string[1]
    {
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => BackReflection.descriptor;
}
