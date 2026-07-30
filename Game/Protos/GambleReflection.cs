// Decompiled with JetBrains decompiler
// Type: Protos.GambleReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class GambleReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"CgxHYW1ibGUucHJvdG8SBnByb3RvcxoKR2FtZS5wcm90byITChFHYW1ibGVJbmZvUmVxdWVzdCJ3ChJHYW1ibGVJbmZvUmVzcG9uc2USFAoMUmV3YXJkUG9vbElEGAEgASgFEhgKEFJlZnJlc2hUaW1lc3RhbXAYAiABKAMSHAoUTGFzdFJlZnJlc2hUaW1lc3RhbXAYAyABKAMSEwoLUGxheWVkVGltZXMYBCABKAUiJgoRR2FtYmxlUGxheVJlcXVlc3QSEQoJUGxheVRpbWVzGAEgASgFIjIKEEdhbWJsZVJld2FyZEl0ZW0SDgoGSXRlbUlEGAEgASgFEg4KBkFtb3VudBgCIAEoBSKhAQoSR2FtYmxlUGxheVJlc3BvbnNlEh8KBUl0ZW1zGAEgASgLMhAucHJvdG9zLkl0ZW1MaXN0EiYKClVwZGF0ZUluZm8YAiABKAsyEi5wcm90b3MuVXBkYXRlSW5mbxItCgtSZXdhcmRzU2hvdxgDIAMoCzIYLnByb3Rvcy5HYW1ibGVSZXdhcmRJdGVtEhMKC1BsYXllZFRpbWVzGAQgASgFIi4KHEdhbWJsZUd1YXJhbnRlZVJld2FyZFJlcXVlc3QSDgoGSXRlbUlEGAEgASgFImwKHUdhbWJsZUd1YXJhbnRlZVJld2FyZFJlc3BvbnNlEg4KBkl0ZW1JRBgBIAEoBRImCgpVcGRhdGVJbmZvGAIgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8SEwoLUGxheWVkVGltZXMYAyABKAUiFwoVRmFrZUdhbWJsZUluZm9SZXF1ZXN0Ii0KFkZha2VHYW1ibGVJbmZvUmVzcG9uc2USEwoLUGxheWVkVGltZXMYASABKAUiKgoVRmFrZUdhbWJsZVBsYXlSZXF1ZXN0EhEKCVBsYXlUaW1lcxgBIAEoBSKlAQoWRmFrZUdhbWJsZVBsYXlSZXNwb25zZRIfCgVJdGVtcxgBIAEoCzIQLnByb3Rvcy5JdGVtTGlzdBImCgpVcGRhdGVJbmZvGAIgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8SEwoLUGxheWVkVGltZXMYAyABKAUSLQoLUmV3YXJkc1Nob3cYBCADKAsyGC5wcm90b3MuR2FtYmxlUmV3YXJkSXRlbSJLChFHYW1ibGVSZWZyZXNoUHVzaBIYChBSZWZyZXNoVGltZXN0YW1wGAEgASgDEhwKFExhc3RSZWZyZXNoVGltZXN0YW1wGAIgASgDYgZwcm90bzM="), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo((Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[12]
  {
    new GeneratedClrTypeInfo(typeof (GambleInfoRequest), (MessageParser) GambleInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GambleInfoResponse), (MessageParser) GambleInfoResponse.Parser, new string[4]
    {
      "RewardPoolID",
      "RefreshTimestamp",
      "LastRefreshTimestamp",
      "PlayedTimes"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GamblePlayRequest), (MessageParser) GamblePlayRequest.Parser, new string[1]
    {
      "PlayTimes"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GambleRewardItem), (MessageParser) GambleRewardItem.Parser, new string[2]
    {
      "ItemID",
      "Amount"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GamblePlayResponse), (MessageParser) GamblePlayResponse.Parser, new string[4]
    {
      "Items",
      "UpdateInfo",
      "RewardsShow",
      "PlayedTimes"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GambleGuaranteeRewardRequest), (MessageParser) GambleGuaranteeRewardRequest.Parser, new string[1]
    {
      "ItemID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GambleGuaranteeRewardResponse), (MessageParser) GambleGuaranteeRewardResponse.Parser, new string[3]
    {
      "ItemID",
      "UpdateInfo",
      "PlayedTimes"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (FakeGambleInfoRequest), (MessageParser) FakeGambleInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (FakeGambleInfoResponse), (MessageParser) FakeGambleInfoResponse.Parser, new string[1]
    {
      "PlayedTimes"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (FakeGamblePlayRequest), (MessageParser) FakeGamblePlayRequest.Parser, new string[1]
    {
      "PlayTimes"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (FakeGamblePlayResponse), (MessageParser) FakeGamblePlayResponse.Parser, new string[4]
    {
      "Items",
      "UpdateInfo",
      "PlayedTimes",
      "RewardsShow"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GambleRefreshPush), (MessageParser) GambleRefreshPush.Parser, new string[2]
    {
      "RefreshTimestamp",
      "LastRefreshTimestamp"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => GambleReflection.descriptor;
}
