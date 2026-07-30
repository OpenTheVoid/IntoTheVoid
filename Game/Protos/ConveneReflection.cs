// Decompiled with JetBrains decompiler
// Type: Protos.ConveneReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class ConveneReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"Cg1Db252ZW5lLnByb3RvEgZwcm90b3MaCkdhbWUucHJvdG8iFAoSQ29udmVuZUluZm9SZXF1ZXN0ImkKDkNhbGxlZFVzZXJJbmZvEgsKA1VJRBgBIAEoCRIQCghOaWNrTmFtZRgCIAEoCRIMCgRJY29uGAMgASgJEhYKDkFjdGl2ZVByb2dyZXNzGAQgASgFEhIKClBpY2tSZXdhcmQYBSABKAUizgIKE0NvbnZlbmVJbmZvUmVzcG9uc2USFAoMTXlJbnZpdGVDb2RlGAEgASgJEkEKC0NhbGxlZFVzZXJzGAIgAygLMiwucHJvdG9zLkNvbnZlbmVJbmZvUmVzcG9uc2UuQ2FsbGVkVXNlcnNFbnRyeRISCgpNaXNzaW9uSURzGAMgAygFEigKC01pc3Npb25EYXRhGAQgAygLMhMucHJvdG9zLk1pc3Npb25EYXRhEhMKC0NvbnZlbmVGbGFnGAUgASgFEhMKC0NvbnZlbmVyVUlEGAYgASgJEhQKDENvbnZlbmVyTmFtZRgHIAEoCRIUCgxDb252ZW5lckljb24YCCABKAkaSgoQQ2FsbGVkVXNlcnNFbnRyeRILCgNrZXkYASABKAkSJQoFdmFsdWUYAiABKAsyFi5wcm90b3MuQ2FsbGVkVXNlckluZm86AjgBIhUKE0dlbmVyYXRlQ29kZVJlcXVlc3QiLAoUR2VuZXJhdGVDb2RlUmVzcG9uc2USFAoMTXlJbnZpdGVDb2RlGAEgASgJIioKFFVzZUludml0ZUNvZGVSZXF1ZXN0EhIKCkludml0ZUNvZGUYASABKAkiUQoVVXNlSW52aXRlQ29kZVJlc3BvbnNlEhAKCENvbnZlbmVyGAEgASgJEiYKClVwZGF0ZUluZm8YAiABKAsyEi5wcm90b3MuVXBkYXRlSW5mbyI+ChJDb252ZW5lTWlzc2lvblB1c2gSKAoLTWlzc2lvbkRhdGEYASADKAsyEy5wcm90b3MuTWlzc2lvbkRhdGEiNgoOQ2FsbGVkVXNlclB1c2gSEQoJQ2FsbGVkVUlEGAEgASgJEhEKCU5ld0Ftb3VudBgCIAEoBSIzCh1Db252ZW5lTWlzc2lvbkNvbXBsZXRlUmVxdWVzdBISCgpNaXNzaW9uSURzGAEgAygFIlwKHkNvbnZlbmVNaXNzaW9uQ29tcGxldGVSZXNwb25zZRISCgpNaXNzaW9uSURzGAEgAygFEiYKClVwZGF0ZUluZm8YAiABKAsyEi5wcm90b3MuVXBkYXRlSW5mbyIsCh1Db252ZW5lR2V0Q2FsbGVkUmV3YXJkUmVxdWVzdBILCgNVSUQYASABKAki2gEKHkNvbnZlbmVHZXRDYWxsZWRSZXdhcmRSZXNwb25zZRILCgNVSUQYASABKAkSTgoMQ2FsbGVkUmV3YXJkGAIgAygLMjgucHJvdG9zLkNvbnZlbmVHZXRDYWxsZWRSZXdhcmRSZXNwb25zZS5DYWxsZWRSZXdhcmRFbnRyeRImCgpVcGRhdGVJbmZvGAMgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8aMwoRQ2FsbGVkUmV3YXJkRW50cnkSCwoDa2V5GAEgASgJEg0KBXZhbHVlGAIgASgFOgI4AWIGcHJvdG8z"), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo((Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[13]
  {
    new GeneratedClrTypeInfo(typeof (ConveneInfoRequest), (MessageParser) ConveneInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CalledUserInfo), (MessageParser) CalledUserInfo.Parser, new string[5]
    {
      "UID",
      "NickName",
      "Icon",
      "ActiveProgress",
      "PickReward"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ConveneInfoResponse), (MessageParser) ConveneInfoResponse.Parser, new string[8]
    {
      "MyInviteCode",
      "CalledUsers",
      "MissionIDs",
      "MissionData",
      "ConveneFlag",
      "ConvenerUID",
      "ConvenerName",
      "ConvenerIcon"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (GenerateCodeRequest), (MessageParser) GenerateCodeRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GenerateCodeResponse), (MessageParser) GenerateCodeResponse.Parser, new string[1]
    {
      "MyInviteCode"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (UseInviteCodeRequest), (MessageParser) UseInviteCodeRequest.Parser, new string[1]
    {
      "InviteCode"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (UseInviteCodeResponse), (MessageParser) UseInviteCodeResponse.Parser, new string[2]
    {
      "Convener",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ConveneMissionPush), (MessageParser) ConveneMissionPush.Parser, new string[1]
    {
      "MissionData"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CalledUserPush), (MessageParser) CalledUserPush.Parser, new string[2]
    {
      "CalledUID",
      "NewAmount"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ConveneMissionCompleteRequest), (MessageParser) ConveneMissionCompleteRequest.Parser, new string[1]
    {
      "MissionIDs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ConveneMissionCompleteResponse), (MessageParser) ConveneMissionCompleteResponse.Parser, new string[2]
    {
      "MissionIDs",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ConveneGetCalledRewardRequest), (MessageParser) ConveneGetCalledRewardRequest.Parser, new string[1]
    {
      "UID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ConveneGetCalledRewardResponse), (MessageParser) ConveneGetCalledRewardResponse.Parser, new string[3]
    {
      "UID",
      "CalledReward",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1])
  }));

  public static FileDescriptor Descriptor => ConveneReflection.descriptor;
}
