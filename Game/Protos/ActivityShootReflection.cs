// Decompiled with JetBrains decompiler
// Type: Protos.ActivityShootReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class ActivityShootReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"ChNBY3Rpdml0eVNob290LnByb3RvEgZwcm90b3MaCkdhbWUucHJvdG8iHAoaQWN0aXZpdHlDaGFwdGVySW5mb1JlcXVlc3Qi3gEKDFNob290aW5nSW5mbxISCgpBY3Rpdml0eUlEGAEgASgFElQKGEFjdGl2aXR5Q2hhcHRlclRvcFBvaW50cxgCIAMoCzIyLnByb3Rvcy5TaG9vdGluZ0luZm8uQWN0aXZpdHlDaGFwdGVyVG9wUG9pbnRzRW50cnkSDgoGTGV2ZWxzGAMgAygFEhMKC1BpY2tSZXdhcmRzGAQgASgFGj8KHUFjdGl2aXR5Q2hhcHRlclRvcFBvaW50c0VudHJ5EgsKA2tleRgBIAEoBRINCgV2YWx1ZRgCIAEoBToCOAEiQgobQWN0aXZpdHlDaGFwdGVySW5mb1Jlc3BvbnNlEiMKBUluZm9zGAEgAygLMhQucHJvdG9zLlNob290aW5nSW5mbyIvChlBY3Rpdml0eVBpY2tSZXdhcmRSZXF1ZXN0EhIKCkFjdGl2aXR5SUQYASABKAUiWQoaQWN0aXZpdHlQaWNrUmV3YXJkUmVzcG9uc2USEwoLUGlja1Jld2FyZHMYASABKAUSJgoKVXBkYXRlSW5mbxgCIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvIlAKGlNldHRsZUFjdGl2aXR5TGV2ZWxSZXF1ZXN0Eg8KB0xldmVsSUQYASABKAUSDQoFUG9pbnQYAiABKAUSEgoKTGV2ZWxDbGVhchgDIAEoCCJkChtTZXR0bGVBY3Rpdml0eUxldmVsUmVzcG9uc2USDgoGTGV2ZWxzGAEgAygFEg0KBVBvaW50GAIgASgFEiYKClVwZGF0ZUluZm8YAyABKAsyEi5wcm90b3MuVXBkYXRlSW5mb2IGcHJvdG8z"), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo((Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[7]
  {
    new GeneratedClrTypeInfo(typeof (ActivityChapterInfoRequest), (MessageParser) ActivityChapterInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ShootingInfo), (MessageParser) ShootingInfo.Parser, new string[4]
    {
      "ActivityID",
      "ActivityChapterTopPoints",
      "Levels",
      "PickRewards"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (ActivityChapterInfoResponse), (MessageParser) ActivityChapterInfoResponse.Parser, new string[1]
    {
      "Infos"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ActivityPickRewardRequest), (MessageParser) ActivityPickRewardRequest.Parser, new string[1]
    {
      "ActivityID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ActivityPickRewardResponse), (MessageParser) ActivityPickRewardResponse.Parser, new string[2]
    {
      "PickRewards",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SettleActivityLevelRequest), (MessageParser) SettleActivityLevelRequest.Parser, new string[3]
    {
      "LevelID",
      "Point",
      "LevelClear"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SettleActivityLevelResponse), (MessageParser) SettleActivityLevelResponse.Parser, new string[3]
    {
      "Levels",
      "Point",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => ActivityShootReflection.descriptor;
}
