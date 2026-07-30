// Decompiled with JetBrains decompiler
// Type: Protos.ChatReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class ChatReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"CgpDaGF0LnByb3RvEgZwcm90b3MidwoSU2VuZE1lc3NhZ2VSZXF1ZXN0Eg8KB0NvbnRlbnQYASABKAwSHgoEVHlwZRgCIAEoDjIQLnByb3Rvcy5Sb29tVHlwZRIQCghUYXJnZXRJRBgDIAEoCRIOCgZSb29tSUQYBCABKAkSDgoGVGVhbUlkGAUgASgDIhUKE1NlbmRNZXNzYWdlUmVzcG9uc2UiggIKC0NoYXRNZXNzYWdlEg4KBlJvb21JRBgBIAEoCRIPCgdDb250ZW50GAIgASgMEhEKCVRpbWVzdGFtcBgDIAEoAxILCgNVSUQYBCABKAkSFgoOU2VuZGVyTmlja25hbWUYBSABKAkSEAoIQXZhdGFySUQYBiABKAUSFQoNQXZhdGFyRnJhbWVJRBgHIAEoBRIRCglNZXNzYWdlSUQYCCABKAMSHgoEVHlwZRgJIAEoDjIQLnByb3Rvcy5Sb29tVHlwZRIMCgRJY29uGAogASgJEhEKCUljb25GcmFtZRgLIAEoCRIOCgZUZWFtSWQYDCABKAMSDQoFVGl0bGUYDSABKAkiOwoTTWVzc2FnZVB1c2hSZXNwb25zZRIkCgdNZXNzYWdlGAEgASgLMhMucHJvdG9zLkNoYXRNZXNzYWdlIkwKGEdldEhpc3RvcnlNZXNzYWdlUmVxdWVzdBIOCgZSb29tSUQYASABKAkSDQoFTGltaXQYAiABKAUSEQoJTWVzc2FnZUlEGAMgASgDIkIKGUdldEhpc3RvcnlNZXNzYWdlUmVzcG9uc2USJQoITWVzc2FnZXMYASADKAsyEy5wcm90b3MuQ2hhdE1lc3NhZ2UiHAoaR2V0UmVjZW50Q2hhdFBsYXllclJlcXVlc3QiMQobR2V0UmVjZW50Q2hhdFBsYXllclJlc3BvbnNlEhIKClBsYXllckxpc3QYASADKAUiNAoUUmVwb3J0TWVzc2FnZVJlcXVlc3QSCwoDVUlEGAEgASgJEg8KB0NvbnRlbnQYAiABKAkiNQoVUmVwb3J0TWVzc2FnZVJlc3BvbnNlEgsKA1VJRBgBIAEoCRIPCgdDb250ZW50GAIgASgJIjEKHURlbGV0ZVJlY2VudENoYXRQbGF5ZXJSZXF1ZXN0EhAKCFRhcmdldElEGAEgASgFIjQKHkRlbGV0ZVJlY2VudENoYXRQbGF5ZXJSZXNwb25zZRISCgpQbGF5ZXJMaXN0GAEgAygFImQKDVJlcG9ydFJlcXVlc3QSCwoDVUlEGAEgASgJEiAKBFR5cGUYAiABKA4yEi5wcm90b3MuUmVwb3J0VHlwZRIPCgdDb250ZW50GAMgASgJEhMKC0Rlc2NyaXB0aW9uGAQgASgJIj8KDlJlcG9ydFJlc3BvbnNlEgsKA1VJRBgBIAEoCRIgCgRUeXBlGAIgASgOMhIucHJvdG9zLlJlcG9ydFR5cGUiIgogR2V0Q2hhdEV4cHJlc3Npb25GYXZvcml0ZVJlcXVlc3QirgEKIUdldENoYXRFeHByZXNzaW9uRmF2b3JpdGVSZXNwb25zZRJTCg1FeHByZXNzaW9uTWFwGAEgAygLMjwucHJvdG9zLkdldENoYXRFeHByZXNzaW9uRmF2b3JpdGVSZXNwb25zZS5FeHByZXNzaW9uTWFwRW50cnkaNAoSRXhwcmVzc2lvbk1hcEVudHJ5EgsKA2tleRgBIAEoBRINCgV2YWx1ZRgCIAEoAzoCOAEiSAogU2V0Q2hhdEV4cHJlc3Npb25GYXZvcml0ZVJlcXVlc3QSFAoMRXhwcmVzc2lvbklkGAEgASgFEg4KBkNhbmNlbBgCIAEoCCJJCiFTZXRDaGF0RXhwcmVzc2lvbkZhdm9yaXRlUmVzcG9uc2USFAoMRXhwcmVzc2lvbklkGAEgASgFEg4KBkNhbmNlbBgCIAEoCCprCghSb29tVHlwZRIOCgpHbG9iYWxSb29tEAASDwoLUHJpdmF0ZVJvb20QARINCglHdWlsZFJvb20QAhIMCghUZWFtUm9vbRADEhAKDENpdHlDaGFuUm9vbRAEEg8KC1JlY3J1aXRSb29tEAUqugEKClJlcG9ydFR5cGUSEQoNSW52YWxpZFJlcG9ydBAAEhEKDU1lc3NhZ2VSZXBvcnQQARIPCgtCdWdGZWVkYmFjaxACEhIKDkZlZWRiYWNrUmVwb3J0EAMSEgoOTmlja25hbWVSZXBvcnQQBBINCglSTVRSZXBvcnQQBRIMCghBRFJlcG9ydBAGEg4KClNjYW1SZXBvcnQQBxIPCgtDaGVhdFJlcG9ydBAIEg8KC090aGVyUmVwb3J0EAliBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(new Type[2]
  {
    typeof (RoomType),
    typeof (ReportType)
  }, (Extension[]) null, new GeneratedClrTypeInfo[18]
  {
    new GeneratedClrTypeInfo(typeof (SendMessageRequest), (MessageParser) SendMessageRequest.Parser, new string[5]
    {
      "Content",
      "Type",
      "TargetID",
      "RoomID",
      "TeamId"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SendMessageResponse), (MessageParser) SendMessageResponse.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ChatMessage), (MessageParser) ChatMessage.Parser, new string[13]
    {
      "RoomID",
      "Content",
      "Timestamp",
      "UID",
      "SenderNickname",
      "AvatarID",
      "AvatarFrameID",
      "MessageID",
      "Type",
      "Icon",
      "IconFrame",
      "TeamId",
      "Title"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MessagePushResponse), (MessageParser) MessagePushResponse.Parser, new string[1]
    {
      "Message"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetHistoryMessageRequest), (MessageParser) GetHistoryMessageRequest.Parser, new string[3]
    {
      "RoomID",
      "Limit",
      "MessageID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetHistoryMessageResponse), (MessageParser) GetHistoryMessageResponse.Parser, new string[1]
    {
      "Messages"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetRecentChatPlayerRequest), (MessageParser) GetRecentChatPlayerRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetRecentChatPlayerResponse), (MessageParser) GetRecentChatPlayerResponse.Parser, new string[1]
    {
      "PlayerList"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReportMessageRequest), (MessageParser) ReportMessageRequest.Parser, new string[2]
    {
      "UID",
      "Content"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReportMessageResponse), (MessageParser) ReportMessageResponse.Parser, new string[2]
    {
      "UID",
      "Content"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (DeleteRecentChatPlayerRequest), (MessageParser) DeleteRecentChatPlayerRequest.Parser, new string[1]
    {
      "TargetID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (DeleteRecentChatPlayerResponse), (MessageParser) DeleteRecentChatPlayerResponse.Parser, new string[1]
    {
      "PlayerList"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReportRequest), (MessageParser) ReportRequest.Parser, new string[4]
    {
      "UID",
      "Type",
      "Content",
      "Description"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReportResponse), (MessageParser) ReportResponse.Parser, new string[2]
    {
      "UID",
      "Type"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetChatExpressionFavoriteRequest), (MessageParser) GetChatExpressionFavoriteRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetChatExpressionFavoriteResponse), (MessageParser) GetChatExpressionFavoriteResponse.Parser, new string[1]
    {
      "ExpressionMap"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (SetChatExpressionFavoriteRequest), (MessageParser) SetChatExpressionFavoriteRequest.Parser, new string[2]
    {
      "ExpressionId",
      "Cancel"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SetChatExpressionFavoriteResponse), (MessageParser) SetChatExpressionFavoriteResponse.Parser, new string[2]
    {
      "ExpressionId",
      "Cancel"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => ChatReflection.descriptor;
}
