// Decompiled with JetBrains decompiler
// Type: Protos.AchievementReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class AchievementReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"ChFBY2hpZXZlbWVudC5wcm90bxIGcHJvdG9zGgpHYW1lLnByb3RvInEKElN1YkFjaGlldmVtZW50RGF0YRIVCg1BY2hpZXZlbWVudElEGAEgASgFEikKBlN0YXR1cxgCIAEoDjIZLnByb3Rvcy5BY2hpZXZlbWVudFN0YXR1cxIZChFBY2hpZXZlZFRpbWVzdGFtcBgDIAEoAyKMAQoPQWNoaWV2ZW1lbnREYXRhEhkKEU1haW5BY2hpZXZlbWVudElEGAEgASgFEikKBlN0YXR1cxgCIAEoDjIZLnByb3Rvcy5BY2hpZXZlbWVudFN0YXR1cxIzCg9TdWJBY2hpZXZlbWVudHMYAyADKAsyGi5wcm90b3MuU3ViQWNoaWV2ZW1lbnREYXRhIhgKFkFjaGlldmVtZW50TGlzdFJlcXVlc3QiSwoXQWNoaWV2ZW1lbnRMaXN0UmVzcG9uc2USMAoPQWNoaWV2ZW1lbnREYXRhGAEgAygLMhcucHJvdG9zLkFjaGlldmVtZW50RGF0YSIyChhBY2hpZXZlbWVudFJld2FyZFJlcXVlc3QSFgoOQWNoaWV2ZW1lbnRJRHMYASADKAUiWwoZQWNoaWV2ZW1lbnRSZXdhcmRSZXNwb25zZRIWCg5BY2hpZXZlbWVudElEcxgBIAMoBRImCgpVcGRhdGVJbmZvGAIgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8iZwokUXVlc3RDb25kaXRpb25BY2hpZXZlbWVudFB1c2hSZXF1ZXN0EhUKDUFjaGlldmVtZW50SUQYASABKAUSKAoIU3RhdERhdGEYAiADKAsyFi5wcm90b3MuU3RhdEFjdGlvbkRhdGEiWQolUXVlc3RDb25kaXRpb25BY2hpZXZlbWVudFB1c2hSZXNwb25zZRIVCg1BY2hpZXZlbWVudElEGAEgASgFEhkKEUFjaGlldmVkVGltZXN0YW1wGAIgASgDIksKF0FjaGlldmVtZW50UHVzaFJlc3BvbnNlEhUKDUFjaGlldmVtZW50SUQYASABKAUSGQoRQWNoaWV2ZWRUaW1lc3RhbXAYAiABKAMiOgoVU2VydmVyVGFnUHVzaFJlc3BvbnNlEhEKCVNlcnZlclRhZxgBIAEoCRIOCgZBbW91bnQYAiABKAUiFgoUU2VydmVyVGFnTGlzdFJlcXVlc3QijQEKFVNlcnZlclRhZ0xpc3RSZXNwb25zZRJBCgpTZXJ2ZXJUYWdzGAEgAygLMi0ucHJvdG9zLlNlcnZlclRhZ0xpc3RSZXNwb25zZS5TZXJ2ZXJUYWdzRW50cnkaMQoPU2VydmVyVGFnc0VudHJ5EgsKA2tleRgBIAEoCRINCgV2YWx1ZRgCIAEoBToCOAEqPwoRQWNoaWV2ZW1lbnRTdGF0dXMSDgoKVW5hY2hpZXZlZBAAEgwKCEFjaGlldmVkEAESDAoIUmV3YXJkZWQQAmIGcHJvdG8z"), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo(new Type[1]
  {
    typeof (AchievementStatus)
  }, (Extension[]) null, new GeneratedClrTypeInfo[12]
  {
    new GeneratedClrTypeInfo(typeof (SubAchievementData), (MessageParser) SubAchievementData.Parser, new string[3]
    {
      "AchievementID",
      "Status",
      "AchievedTimestamp"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (AchievementData), (MessageParser) AchievementData.Parser, new string[3]
    {
      "MainAchievementID",
      "Status",
      "SubAchievements"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (AchievementListRequest), (MessageParser) AchievementListRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (AchievementListResponse), (MessageParser) AchievementListResponse.Parser, new string[1]
    {
      "AchievementData"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (AchievementRewardRequest), (MessageParser) AchievementRewardRequest.Parser, new string[1]
    {
      "AchievementIDs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (AchievementRewardResponse), (MessageParser) AchievementRewardResponse.Parser, new string[2]
    {
      "AchievementIDs",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (QuestConditionAchievementPushRequest), (MessageParser) QuestConditionAchievementPushRequest.Parser, new string[2]
    {
      "AchievementID",
      "StatData"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (QuestConditionAchievementPushResponse), (MessageParser) QuestConditionAchievementPushResponse.Parser, new string[2]
    {
      "AchievementID",
      "AchievedTimestamp"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (AchievementPushResponse), (MessageParser) AchievementPushResponse.Parser, new string[2]
    {
      "AchievementID",
      "AchievedTimestamp"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ServerTagPushResponse), (MessageParser) ServerTagPushResponse.Parser, new string[2]
    {
      "ServerTag",
      "Amount"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ServerTagListRequest), (MessageParser) ServerTagListRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ServerTagListResponse), (MessageParser) ServerTagListResponse.Parser, new string[1]
    {
      "ServerTags"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1])
  }));

  public static FileDescriptor Descriptor => AchievementReflection.descriptor;
}
