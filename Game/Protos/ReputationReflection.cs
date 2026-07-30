// Decompiled with JetBrains decompiler
// Type: Protos.ReputationReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class ReputationReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"ChBSZXB1dGF0aW9uLnByb3RvEgZwcm90b3MaCkdhbWUucHJvdG8iMQoXUmVwdXRhdGlvblJhbmtVcFJlcXVlc3QSFgoOUmVwdXRhdGlvblR5cGUYASABKAUicAoYUmVwdXRhdGlvblJhbmtVcFJlc3BvbnNlEhYKDlJlcHV0YXRpb25UeXBlGAEgASgFEhQKDFJlcHV0YXRpb25MdhgCIAEoBRImCgpVcGRhdGVJbmZvGAMgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8iGwoZUmVwdXRhdGlvblRhc2tJbmZvUmVxdWVzdCLVAgoaUmVwdXRhdGlvblRhc2tJbmZvUmVzcG9uc2USGAoQUmVmcmVzaFRpbWVzdGFtcBgBIAEoAxJACgdUYWdJbmZvGAIgAygLMi8ucHJvdG9zLlJlcHV0YXRpb25UYXNrSW5mb1Jlc3BvbnNlLlRhZ0luZm9FbnRyeRIXCg9GaW5pc2hlZFRhc2tJRHMYAyADKAUSDwoHVGFza0lEcxgEIAMoBRIaChJCaW5kUmVwdXRhdGlvblR5cGUYBSABKAUSGgoSVGFza1JlcHV0YXRpb25HYWluGAYgASgFEhgKEE1SUmVwdXRhdGlvbkdhaW4YByABKAUSLwoPUmVwdXRhdGlvbkluZm9zGAggAygLMhYucHJvdG9zLlJlcHV0YXRpb25JbmZvGi4KDFRhZ0luZm9FbnRyeRILCgNrZXkYASABKAkSDQoFdmFsdWUYAiABKAU6AjgBIi0KG1JlcHV0YXRpb25UYXNrUmV3YXJkUmVxdWVzdBIOCgZUYXNrSUQYASABKAUihwEKHFJlcHV0YXRpb25UYXNrUmV3YXJkUmVzcG9uc2USDgoGVGFza0lEGAEgASgFEiYKClVwZGF0ZUluZm8YAiABKAsyEi5wcm90b3MuVXBkYXRlSW5mbxIvCg9SZXB1dGF0aW9uSW5mb3MYAyADKAsyFi5wcm90b3MuUmVwdXRhdGlvbkluZm8iLwoVUmVwdXRhdGlvbkJpbmRSZXF1ZXN0EhYKDlJlcHV0YXRpb25UeXBlGAEgASgFIjAKFlJlcHV0YXRpb25CaW5kUmVzcG9uc2USFgoOUmVwdXRhdGlvblR5cGUYASABKAUijAEKGVJlcHV0YXRpb25UYWdQdXNoUmVzcG9uc2USPwoHVGFnSW5mbxgBIAMoCzIuLnByb3Rvcy5SZXB1dGF0aW9uVGFnUHVzaFJlc3BvbnNlLlRhZ0luZm9FbnRyeRouCgxUYWdJbmZvRW50cnkSCwoDa2V5GAEgASgJEg0KBXZhbHVlGAIgASgFOgI4AWIGcHJvdG8z"), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo((Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[9]
  {
    new GeneratedClrTypeInfo(typeof (ReputationRankUpRequest), (MessageParser) ReputationRankUpRequest.Parser, new string[1]
    {
      "ReputationType"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReputationRankUpResponse), (MessageParser) ReputationRankUpResponse.Parser, new string[3]
    {
      "ReputationType",
      "ReputationLv",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReputationTaskInfoRequest), (MessageParser) ReputationTaskInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReputationTaskInfoResponse), (MessageParser) ReputationTaskInfoResponse.Parser, new string[8]
    {
      "RefreshTimestamp",
      "TagInfo",
      "FinishedTaskIDs",
      "TaskIDs",
      "BindReputationType",
      "TaskReputationGain",
      "MRReputationGain",
      "ReputationInfos"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (ReputationTaskRewardRequest), (MessageParser) ReputationTaskRewardRequest.Parser, new string[1]
    {
      "TaskID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReputationTaskRewardResponse), (MessageParser) ReputationTaskRewardResponse.Parser, new string[3]
    {
      "TaskID",
      "UpdateInfo",
      "ReputationInfos"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReputationBindRequest), (MessageParser) ReputationBindRequest.Parser, new string[1]
    {
      "ReputationType"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReputationBindResponse), (MessageParser) ReputationBindResponse.Parser, new string[1]
    {
      "ReputationType"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReputationTagPushResponse), (MessageParser) ReputationTagPushResponse.Parser, new string[1]
    {
      "TagInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1])
  }));

  public static FileDescriptor Descriptor => ReputationReflection.descriptor;
}
