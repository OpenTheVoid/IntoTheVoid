// Decompiled with JetBrains decompiler
// Type: Protos.FriendReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class FriendReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"CgxGcmllbmQucHJvdG8SBnByb3RvcxoKR2FtZS5wcm90byKHAgoNQmFzaWNVc2VySW5mbxILCgNVSUQYASABKAkSEAoITmlja25hbWUYAiABKAkSEAoIQXZhdGFySUQYAyABKAUSFQoNQXZhdGFyRnJhbWVJRBgEIAEoBRIbChNMYXN0TG9nb3V0VGltZXN0YW1wGAUgASgDEhEKCVJvYWRzUmFuaxgGIAEoBRIMCgRJY29uGAcgASgJEhEKCUljb25GcmFtZRgIIAEoCRIRCglJc0luQmxhY2sYCSABKAgSDwoHTVJMZXZlbBgKIAEoBRITCgtJbkdhbWVMZXZlbBgLIAEoBRIVCg1UZWFtTWVtYmVyTnVtGAwgASgFEg0KBVRpdGxlGA0gASgJIiYKEVNlYXJjaFVzZXJSZXF1ZXN0EhEKCVNlYXJjaEtleRgBIAEoCSI9ChJTZWFyY2hVc2VyUmVzcG9uc2USJwoIVXNlckxpc3QYASADKAsyFS5wcm90b3MuQmFzaWNVc2VySW5mbyJGChRHZXRGcmllbmRMaXN0UmVxdWVzdBIuCg5GcmllbmRMaXN0VHlwZRgBIAEoDjIWLnByb3Rvcy5GcmllbmRMaXN0VHlwZSJwChVHZXRGcmllbmRMaXN0UmVzcG9uc2USLgoORnJpZW5kTGlzdFR5cGUYASABKA4yFi5wcm90b3MuRnJpZW5kTGlzdFR5cGUSJwoIVXNlckxpc3QYAiADKAsyFS5wcm90b3MuQmFzaWNVc2VySW5mbyIfChBBZGRGcmllbmRSZXF1ZXN0EgsKA1VJRBgBIAEoCSITChFBZGRGcmllbmRSZXNwb25zZSJLChlGcmllbmRSZXF1ZXN0UHVzaFJlc3BvbnNlEi4KD1JlcXVlc3RVc2VySW5mbxgBIAEoCzIVLnByb3Rvcy5CYXNpY1VzZXJJbmZvIiIKE0FjY2VwdEZyaWVuZFJlcXVlc3QSCwoDVUlEGAEgASgJIiMKFEFjY2VwdEZyaWVuZFJlc3BvbnNlEgsKA1VJRBgBIAEoCSJCChVOZXdGcmllbmRQdXNoUmVzcG9uc2USKQoKRnJpZW5kSW5mbxgBIAEoCzIVLnByb3Rvcy5CYXNpY1VzZXJJbmZvIlIKE1JlbW92ZUZyaWVuZFJlcXVlc3QSCwoDVUlEGAEgASgJEi4KDkZyaWVuZExpc3RUeXBlGAIgASgOMhYucHJvdG9zLkZyaWVuZExpc3RUeXBlIlMKFFJlbW92ZUZyaWVuZFJlc3BvbnNlEgsKA1VJRBgBIAEoCRIuCg5GcmllbmRMaXN0VHlwZRgCIAEoDjIWLnByb3Rvcy5GcmllbmRMaXN0VHlwZSIhChJCbG9ja0ZyaWVuZFJlcXVlc3QSCwoDVUlEGAEgASgJIiIKE0Jsb2NrRnJpZW5kUmVzcG9uc2USCwoDVUlEGAEgASgJIiMKFFVuYmxvY2tGcmllbmRSZXF1ZXN0EgsKA1VJRBgBIAEoCSIkChVVbmJsb2NrRnJpZW5kUmVzcG9uc2USCwoDVUlEGAEgASgJIh8KHUdldFJlY2VudGx5VGVhbVBsYXllcnNSZXF1ZXN0IkgKHkdldFJlY2VudGx5VGVhbVBsYXllcnNSZXNwb25zZRImCgdQbGF5ZXJzGAEgAygLMhUucHJvdG9zLkJhc2ljVXNlckluZm8iNgoVU2V0RnJpZW5kTm90ZXNSZXF1ZXN0Eg4KBlRhcmdldBgBIAEoCRINCgVOb3RlcxgCIAEoCSI3ChZTZXRGcmllbmROb3Rlc1Jlc3BvbnNlEg4KBlRhcmdldBgBIAEoCRINCgVOb3RlcxgCIAEoCSIXChVHZXRGcmllbmROb3Rlc1JlcXVlc3QikgEKFkdldEZyaWVuZE5vdGVzUmVzcG9uc2USRAoLRnJpZW5kTm90ZXMYASADKAsyLy5wcm90b3MuR2V0RnJpZW5kTm90ZXNSZXNwb25zZS5GcmllbmROb3Rlc0VudHJ5GjIKEEZyaWVuZE5vdGVzRW50cnkSCwoDa2V5GAEgASgJEg0KBXZhbHVlGAIgASgJOgI4ASo+Cg5GcmllbmRMaXN0VHlwZRIKCgZGcmllbmQQABIRCg1GcmllbmRSZXF1ZXN0EAESDQoJQmxhY2tsaXN0EAJiBnByb3RvMw=="), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo(new Type[1]
  {
    typeof (FriendListType)
  }, (Extension[]) null, new GeneratedClrTypeInfo[23]
  {
    new GeneratedClrTypeInfo(typeof (BasicUserInfo), (MessageParser) BasicUserInfo.Parser, new string[13]
    {
      "UID",
      "Nickname",
      "AvatarID",
      "AvatarFrameID",
      "LastLogoutTimestamp",
      "RoadsRank",
      "Icon",
      "IconFrame",
      "IsInBlack",
      "MRLevel",
      "InGameLevel",
      "TeamMemberNum",
      "Title"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SearchUserRequest), (MessageParser) SearchUserRequest.Parser, new string[1]
    {
      "SearchKey"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SearchUserResponse), (MessageParser) SearchUserResponse.Parser, new string[1]
    {
      "UserList"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetFriendListRequest), (MessageParser) GetFriendListRequest.Parser, new string[1]
    {
      "FriendListType"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetFriendListResponse), (MessageParser) GetFriendListResponse.Parser, new string[2]
    {
      "FriendListType",
      "UserList"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (AddFriendRequest), (MessageParser) AddFriendRequest.Parser, new string[1]
    {
      "UID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (AddFriendResponse), (MessageParser) AddFriendResponse.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (FriendRequestPushResponse), (MessageParser) FriendRequestPushResponse.Parser, new string[1]
    {
      "RequestUserInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (AcceptFriendRequest), (MessageParser) AcceptFriendRequest.Parser, new string[1]
    {
      "UID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (AcceptFriendResponse), (MessageParser) AcceptFriendResponse.Parser, new string[1]
    {
      "UID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (NewFriendPushResponse), (MessageParser) NewFriendPushResponse.Parser, new string[1]
    {
      "FriendInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RemoveFriendRequest), (MessageParser) RemoveFriendRequest.Parser, new string[2]
    {
      "UID",
      "FriendListType"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RemoveFriendResponse), (MessageParser) RemoveFriendResponse.Parser, new string[2]
    {
      "UID",
      "FriendListType"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BlockFriendRequest), (MessageParser) BlockFriendRequest.Parser, new string[1]
    {
      "UID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BlockFriendResponse), (MessageParser) BlockFriendResponse.Parser, new string[1]
    {
      "UID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (UnblockFriendRequest), (MessageParser) UnblockFriendRequest.Parser, new string[1]
    {
      "UID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (UnblockFriendResponse), (MessageParser) UnblockFriendResponse.Parser, new string[1]
    {
      "UID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetRecentlyTeamPlayersRequest), (MessageParser) GetRecentlyTeamPlayersRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetRecentlyTeamPlayersResponse), (MessageParser) GetRecentlyTeamPlayersResponse.Parser, new string[1]
    {
      "Players"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SetFriendNotesRequest), (MessageParser) SetFriendNotesRequest.Parser, new string[2]
    {
      "Target",
      "Notes"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SetFriendNotesResponse), (MessageParser) SetFriendNotesResponse.Parser, new string[2]
    {
      "Target",
      "Notes"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetFriendNotesRequest), (MessageParser) GetFriendNotesRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetFriendNotesResponse), (MessageParser) GetFriendNotesResponse.Parser, new string[1]
    {
      "FriendNotes"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1])
  }));

  public static FileDescriptor Descriptor => FriendReflection.descriptor;
}
