// Decompiled with JetBrains decompiler
// Type: Protos.ExplorationReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class ExplorationReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"ChFFeHBsb3JhdGlvbi5wcm90bxIGcHJvdG9zGgpHYW1lLnByb3RvInUKE0NpdHlFeHBsb3JhdGlvbkluZm8SDgoGQ2l0eUlEGAEgASgFEhQKDFJld2FyZGVkUmFuaxgCIAEoBRI4ChNBcmVhRXhwbG9yYXRpb25JbmZvGAMgAygLMhsucHJvdG9zLkFyZWFFeHBsb3JhdGlvbkluZm8i5wEKE0FyZWFFeHBsb3JhdGlvbkluZm8SGQoRRXhwbG9yYXRpb25BcmVhSUQYASABKAUSJgoFU3RhdGUYAiABKA4yFy5wcm90b3MuUmV3YXJkU3RhdGVUeXBlElEKE0V4cGxvcmF0aW9uVGFza0luZm8YAyADKAsyNC5wcm90b3MuQXJlYUV4cGxvcmF0aW9uSW5mby5FeHBsb3JhdGlvblRhc2tJbmZvRW50cnkaOgoYRXhwbG9yYXRpb25UYXNrSW5mb0VudHJ5EgsKA2tleRgBIAEoBRINCgV2YWx1ZRgCIAEoBToCOAEiHAoaQ2l0eUV4cGxvcmF0aW9uSW5mb1JlcXVlc3QiWAobQ2l0eUV4cGxvcmF0aW9uSW5mb1Jlc3BvbnNlEjkKFENpdHlFeHBsb3JhdGlvbkluZm9zGAEgAygLMhsucHJvdG9zLkNpdHlFeHBsb3JhdGlvbkluZm8iOQocRXhwbG9yYXRpb25BcmVhUmV3YXJkUmVxdWVzdBIZChFFeHBsb3JhdGlvbkFyZWFJRBgBIAEoBSKKAQodRXhwbG9yYXRpb25BcmVhUmV3YXJkUmVzcG9uc2USGQoRRXhwbG9yYXRpb25BcmVhSUQYASABKAUSJgoFU3RhdGUYAiABKA4yFy5wcm90b3MuUmV3YXJkU3RhdGVUeXBlEiYKClVwZGF0ZUluZm8YAyABKAsyEi5wcm90b3MuVXBkYXRlSW5mbyIuChxFeHBsb3JhdGlvbkNpdHlSZXdhcmRSZXF1ZXN0Eg4KBkNpdHlJRBgBIAEoBSJtCh1FeHBsb3JhdGlvbkNpdHlSZXdhcmRSZXNwb25zZRIOCgZDaXR5SUQYASABKAUSFAoMUmV3YXJkZWRSYW5rGAIgASgFEiYKClVwZGF0ZUluZm8YAyABKAsyEi5wcm90b3MuVXBkYXRlSW5mb2IGcHJvdG8z"), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo((Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[8]
  {
    new GeneratedClrTypeInfo(typeof (CityExplorationInfo), (MessageParser) CityExplorationInfo.Parser, new string[3]
    {
      "CityID",
      "RewardedRank",
      "AreaExplorationInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (AreaExplorationInfo), (MessageParser) AreaExplorationInfo.Parser, new string[3]
    {
      "ExplorationAreaID",
      "State",
      "ExplorationTaskInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (CityExplorationInfoRequest), (MessageParser) CityExplorationInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CityExplorationInfoResponse), (MessageParser) CityExplorationInfoResponse.Parser, new string[1]
    {
      "CityExplorationInfos"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ExplorationAreaRewardRequest), (MessageParser) ExplorationAreaRewardRequest.Parser, new string[1]
    {
      "ExplorationAreaID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ExplorationAreaRewardResponse), (MessageParser) ExplorationAreaRewardResponse.Parser, new string[3]
    {
      "ExplorationAreaID",
      "State",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ExplorationCityRewardRequest), (MessageParser) ExplorationCityRewardRequest.Parser, new string[1]
    {
      "CityID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ExplorationCityRewardResponse), (MessageParser) ExplorationCityRewardResponse.Parser, new string[3]
    {
      "CityID",
      "RewardedRank",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => ExplorationReflection.descriptor;
}
