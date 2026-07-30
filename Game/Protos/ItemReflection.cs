// Decompiled with JetBrains decompiler
// Type: Protos.ItemReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class ItemReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"CgpJdGVtLnByb3RvEgZwcm90b3MaCkdhbWUucHJvdG8iYwocQ2hvb3NlT3B0aW9uYWxCb3hJdGVtUmVxdWVzdBIZChFPcHRpb25hbEJveEl0ZW1JRBgBIAEoBRIUCgxDaG9zZW5JdGVtSUQYAiABKAUSEgoKT3BlbkFtb3VudBgDIAEoBSJHCh1DaG9vc2VPcHRpb25hbEJveEl0ZW1SZXNwb25zZRImCgpVcGRhdGVJbmZvGAEgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8iFgoUSXRlbVRyYWNrTGlzdFJlcXVlc3QiLQoVSXRlbVRyYWNrTGlzdFJlc3BvbnNlEhQKDEl0ZW1UcmFja0lEcxgBIAMoBSItChVJdGVtVHJhY2tQdXNoUmVzcG9uc2USFAoMSXRlbVRyYWNrSURzGAEgAygFIiIKEFRyYWNrSXRlbVJlcXVlc3QSDgoGSXRlbUlEGAEgASgFIikKEVRyYWNrSXRlbVJlc3BvbnNlEhQKDEl0ZW1UcmFja0lEcxgBIAMoBSIoChZDYW5jZWxUcmFja0l0ZW1SZXF1ZXN0Eg4KBkl0ZW1JRBgBIAEoBSIvChdDYW5jZWxUcmFja0l0ZW1SZXNwb25zZRIUCgxJdGVtVHJhY2tJRHMYASADKAUiQAoZVXNlUmV3YXJkQ2hlc3RJdGVtUmVxdWVzdBIjCgVJdGVtcxgBIAMoCzIULnByb3Rvcy5CYWNrUGFja0l0ZW0iZAoaVXNlUmV3YXJkQ2hlc3RJdGVtUmVzcG9uc2USHgoETGlzdBgBIAEoCzIQLnByb3Rvcy5JdGVtTGlzdBImCgpVcGRhdGVJbmZvGAIgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8iGQoXTG9zdEl0ZW1QYWNrSW5mb1JlcXVlc3QiOwoYTG9zdEl0ZW1QYWNrSW5mb1Jlc3BvbnNlEh8KBUl0ZW1zGAEgAygLMhAucHJvdG9zLkl0ZW1JbmZvIjgKFkdldEl0ZW1Gcm9tTG9zdFJlcXVlc3QSDgoGSXRlbUlEGAEgASgFEg4KBkFtb3VudBgCIAEoBSJlChdHZXRJdGVtRnJvbUxvc3RSZXNwb25zZRImCgpVcGRhdGVJbmZvGAEgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8SDgoGSXRlbUlEGAIgASgFEhIKCkxhc3RBbW91bnQYAyABKAUiOgoYRGVzdHJveUl0ZW1Jbkxvc3RSZXF1ZXN0Eg4KBkl0ZW1JRBgBIAEoBRIOCgZBbW91bnQYAiABKAUiPwoZRGVzdHJveUl0ZW1Jbkxvc3RSZXNwb25zZRIOCgZJdGVtSUQYASABKAUSEgoKTGFzdEFtb3VudBgCIAEoBSIRCg9Mb3N0UGFja0FkZFB1c2hiBnByb3RvMw=="), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo((Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[18]
  {
    new GeneratedClrTypeInfo(typeof (ChooseOptionalBoxItemRequest), (MessageParser) ChooseOptionalBoxItemRequest.Parser, new string[3]
    {
      "OptionalBoxItemID",
      "ChosenItemID",
      "OpenAmount"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ChooseOptionalBoxItemResponse), (MessageParser) ChooseOptionalBoxItemResponse.Parser, new string[1]
    {
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ItemTrackListRequest), (MessageParser) ItemTrackListRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ItemTrackListResponse), (MessageParser) ItemTrackListResponse.Parser, new string[1]
    {
      "ItemTrackIDs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ItemTrackPushResponse), (MessageParser) ItemTrackPushResponse.Parser, new string[1]
    {
      "ItemTrackIDs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (TrackItemRequest), (MessageParser) TrackItemRequest.Parser, new string[1]
    {
      "ItemID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (TrackItemResponse), (MessageParser) TrackItemResponse.Parser, new string[1]
    {
      "ItemTrackIDs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CancelTrackItemRequest), (MessageParser) CancelTrackItemRequest.Parser, new string[1]
    {
      "ItemID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CancelTrackItemResponse), (MessageParser) CancelTrackItemResponse.Parser, new string[1]
    {
      "ItemTrackIDs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (UseRewardChestItemRequest), (MessageParser) UseRewardChestItemRequest.Parser, new string[1]
    {
      "Items"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (UseRewardChestItemResponse), (MessageParser) UseRewardChestItemResponse.Parser, new string[2]
    {
      "List",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (LostItemPackInfoRequest), (MessageParser) LostItemPackInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (LostItemPackInfoResponse), (MessageParser) LostItemPackInfoResponse.Parser, new string[1]
    {
      "Items"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetItemFromLostRequest), (MessageParser) GetItemFromLostRequest.Parser, new string[2]
    {
      "ItemID",
      "Amount"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetItemFromLostResponse), (MessageParser) GetItemFromLostResponse.Parser, new string[3]
    {
      "UpdateInfo",
      "ItemID",
      "LastAmount"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (DestroyItemInLostRequest), (MessageParser) DestroyItemInLostRequest.Parser, new string[2]
    {
      "ItemID",
      "Amount"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (DestroyItemInLostResponse), (MessageParser) DestroyItemInLostResponse.Parser, new string[2]
    {
      "ItemID",
      "LastAmount"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (LostPackAddPush), (MessageParser) LostPackAddPush.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => ItemReflection.descriptor;
}
