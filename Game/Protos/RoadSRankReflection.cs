// Decompiled with JetBrains decompiler
// Type: Protos.RoadSRankReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class RoadSRankReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"Cg9Sb2FkU1JhbmsucHJvdG8SBnByb3RvcxoKR2FtZS5wcm90byIWChRSb2FkU1JhbmtJbmZvUmVxdWVzdCItChVSb2FkU1JhbmtJbmZvUmVzcG9uc2USFAoMUmV3YXJkZWRSYW5rGAEgAygFIisKFlJvYWRTUmFua1Jld2FyZFJlcXVlc3QSEQoJUm9hZFNSYW5rGAEgASgFIlQKF1JvYWRTUmFua1Jld2FyZFJlc3BvbnNlEhEKCVJvYWRTUmFuaxgBIAEoBRImCgpVcGRhdGVJbmZvGAIgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8iGwoZUm9hZFNSYW5rQWxsUmV3YXJkUmVxdWVzdCJaChpSb2FkU1JhbmtBbGxSZXdhcmRSZXNwb25zZRImCgpVcGRhdGVJbmZvGAEgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8SFAoMUmV3YXJkZWRSYW5rGAIgAygFIoYCChdSb2FkU1JhbmtVcFB1c2hSZXNwb25zZRIjCglOb2RlSW5mb3MYASADKAsyEC5wcm90b3MuTm9kZUluZm8SKAoJUXVlc3REYXRhGAIgAygLMhUucHJvdG9zLlNob3dRdWVzdERhdGESTQoPRmVhdHVyZVN0YXR1c2VzGAMgAygLMjQucHJvdG9zLlJvYWRTUmFua1VwUHVzaFJlc3BvbnNlLkZlYXR1cmVTdGF0dXNlc0VudHJ5Gk0KFEZlYXR1cmVTdGF0dXNlc0VudHJ5EgsKA2tleRgBIAEoBRIkCgV2YWx1ZRgCIAEoDjIVLnByb3Rvcy5GZWF0dXJlU3RhdHVzOgI4ASIqChVSb2FkU1JhbmtCcmVha1JlcXVlc3QSEQoJUm9hZFNSYW5rGAEgASgFIlMKFlJvYWRTUmFua0JyZWFrUmVzcG9uc2USEQoJUm9hZFNSYW5rGAEgASgFEiYKClVwZGF0ZUluZm8YAiABKAsyEi5wcm90b3MuVXBkYXRlSW5mbyJAChdSb2FkU1JhbmtCcmVha0NvbmRpdGlvbhITCgtDb25kaXRpb25JRBgBIAEoBRIQCghQcm9ncmVzcxgCIAEoBSIyCh1Sb2FkU1JhbmtCcmVha1Byb2dyZXNzUmVxdWVzdBIRCglSb2FkU1JhbmsYASABKAUiTwoYUm9hZFNSYW5rQnJlYWtDb25kaXRpb25zEjMKCkNvbmRpdGlvbnMYASADKAsyHy5wcm90b3MuUm9hZFNSYW5rQnJlYWtDb25kaXRpb24iwQEKHlJvYWRTUmFua0JyZWFrUHJvZ3Jlc3NSZXNwb25zZRJKCgpDb25kaXRpb25zGAEgAygLMjYucHJvdG9zLlJvYWRTUmFua0JyZWFrUHJvZ3Jlc3NSZXNwb25zZS5Db25kaXRpb25zRW50cnkaUwoPQ29uZGl0aW9uc0VudHJ5EgsKA2tleRgBIAEoBRIvCgV2YWx1ZRgCIAEoCzIgLnByb3Rvcy5Sb2FkU1JhbmtCcmVha0NvbmRpdGlvbnM6AjgBYgZwcm90bzM="), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo((Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[13]
  {
    new GeneratedClrTypeInfo(typeof (RoadSRankInfoRequest), (MessageParser) RoadSRankInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RoadSRankInfoResponse), (MessageParser) RoadSRankInfoResponse.Parser, new string[1]
    {
      "RewardedRank"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RoadSRankRewardRequest), (MessageParser) RoadSRankRewardRequest.Parser, new string[1]
    {
      "RoadSRank"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RoadSRankRewardResponse), (MessageParser) RoadSRankRewardResponse.Parser, new string[2]
    {
      "RoadSRank",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RoadSRankAllRewardRequest), (MessageParser) RoadSRankAllRewardRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RoadSRankAllRewardResponse), (MessageParser) RoadSRankAllRewardResponse.Parser, new string[2]
    {
      "UpdateInfo",
      "RewardedRank"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RoadSRankUpPushResponse), (MessageParser) RoadSRankUpPushResponse.Parser, new string[3]
    {
      "NodeInfos",
      "QuestData",
      "FeatureStatuses"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (RoadSRankBreakRequest), (MessageParser) RoadSRankBreakRequest.Parser, new string[1]
    {
      "RoadSRank"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RoadSRankBreakResponse), (MessageParser) RoadSRankBreakResponse.Parser, new string[2]
    {
      "RoadSRank",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RoadSRankBreakCondition), (MessageParser) RoadSRankBreakCondition.Parser, new string[2]
    {
      "ConditionID",
      "Progress"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RoadSRankBreakProgressRequest), (MessageParser) RoadSRankBreakProgressRequest.Parser, new string[1]
    {
      "RoadSRank"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RoadSRankBreakConditions), (MessageParser) RoadSRankBreakConditions.Parser, new string[1]
    {
      "Conditions"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RoadSRankBreakProgressResponse), (MessageParser) RoadSRankBreakProgressResponse.Parser, new string[1]
    {
      "Conditions"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1])
  }));

  public static FileDescriptor Descriptor => RoadSRankReflection.descriptor;
}
