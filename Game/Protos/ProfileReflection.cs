// Decompiled with JetBrains decompiler
// Type: Protos.ProfileReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class ProfileReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"Cg1Qcm9maWxlLnByb3RvEgZwcm90b3MaCkdhbWUucHJvdG8iYgoQUHJvZmlsZUNoYXJhY3RlchITCgtDaGFyYWN0ZXJJRBgBIAEoBRIOCgZTa2luSUQYAiABKAUSFAoMV2VhcG9uSXRlbUlEGAMgASgFEhMKC0ZyYW1lSXRlbUlEGAQgASgFIh0KDlByb2ZpbGVSZXF1ZXN0EgsKA1VJRBgBIAEoCSJ8Cg9Qcm9maWxlUmVzcG9uc2USCwoDVUlEGAEgASgJEi8KBERhdGEYAiADKAsyIS5wcm90b3MuUHJvZmlsZVJlc3BvbnNlLkRhdGFFbnRyeRorCglEYXRhRW50cnkSCwoDa2V5GAEgASgJEg0KBXZhbHVlGAIgASgJOgI4ASIgChFHZXRQcm9maWxlUmVxdWVzdBILCgNVSUQYASABKAkigAMKEkdldFByb2ZpbGVSZXNwb25zZRILCgNVSUQYASABKAkSCgoCTVIYAiABKAUSCwoDRXhwGAMgASgFEhAKCE5pY2tuYW1lGAQgASgJEhYKDkVxdWlwbWVudENvdW50GAUgASgFEhAKCE1vZENvdW50GAYgASgFEhAKCEF2YXRhcklEGAcgASgFEhUKDUF2YXRhckZyYW1lSUQYCCABKAUSMgoQUHJvZmlsZUNoYXJhY3RlchgJIAEoCzIYLnByb3Rvcy5Qcm9maWxlQ2hhcmFjdGVyEhEKCUludHJvZHVjZRgKIAEoCRIMCgRJY29uGAsgASgJEhEKCUljb25GcmFtZRgMIAEoCRINCgVUaGVtZRgNIAEoCRIKCgJSUhgOIAEoBRIPCgdHdWlsZElEGA8gASgFEhEKCUd1aWxkTmFtZRgQIAEoCRIXCg9UZWFtTWVtYmVyQ291bnQYESABKAUSEAoIUG9zaXRpb24YEiABKAUSDQoFVGl0bGUYEyABKAkiUAoaU2V0UHJvZmlsZUNoYXJhY3RlclJlcXVlc3QSMgoQUHJvZmlsZUNoYXJhY3RlchgBIAEoCzIYLnByb3Rvcy5Qcm9maWxlQ2hhcmFjdGVyIlEKG1NldFByb2ZpbGVDaGFyYWN0ZXJSZXNwb25zZRIyChBQcm9maWxlQ2hhcmFjdGVyGAEgASgLMhgucHJvdG9zLlByb2ZpbGVDaGFyYWN0ZXIiOwoQU2V0QXZhdGFyUmVxdWVzdBIQCghBdmF0YXJJRBgBIAEoBRIVCg1BdmF0YXJGcmFtZUlEGAIgASgFIjwKEVNldEF2YXRhclJlc3BvbnNlEhAKCEF2YXRhcklEGAEgASgFEhUKDUF2YXRhckZyYW1lSUQYAiABKAUiOAoSU2V0Tmlja25hbWVSZXF1ZXN0EhAKCE5pY2tuYW1lGAEgASgJEhAKCE5lZWRJdGVtGAIgASgIIksKE1NldE5pY2tuYW1lUmVzcG9uc2USEAoITmlja25hbWUYASABKAkSIgoESXRlbRgCIAEoCzIULnByb3Rvcy5CYWNrUGFja0l0ZW0iLAoXU2V0VXNlckljb25GcmFtZVJlcXVlc3QSEQoJSWNvbkZyYW1lGAEgASgJIi0KGFNldFVzZXJJY29uRnJhbWVSZXNwb25zZRIRCglJY29uRnJhbWUYASABKAkiJAoTU2V0VXNlclRoZW1lUmVxdWVzdBINCgVUaGVtZRgBIAEoCSIlChRTZXRVc2VyVGhlbWVSZXNwb25zZRINCgVUaGVtZRgBIAEoCSIoChNTZXRJbnRyb2R1Y2VSZXF1ZXN0EhEKCUludHJvZHVjZRgBIAEoCSIpChRTZXRJbnRyb2R1Y2VSZXNwb25zZRIRCglJbnRyb2R1Y2UYASABKAkiIgoSU2V0VXNlckljb25SZXF1ZXN0EgwKBEljb24YASABKAkiIwoTU2V0VXNlckljb25SZXNwb25zZRIMCgRJY29uGAEgASgJIiQKE1NldFVzZXJUaXRsZVJlcXVlc3QSDQoFVGl0bGUYASABKAUiJQoUU2V0VXNlclRpdGxlUmVzcG9uc2USDQoFVGl0bGUYASABKAViBnByb3RvMw=="), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo((Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[21]
  {
    new GeneratedClrTypeInfo(typeof (ProfileCharacter), (MessageParser) ProfileCharacter.Parser, new string[4]
    {
      "CharacterID",
      "SkinID",
      "WeaponItemID",
      "FrameItemID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ProfileRequest), (MessageParser) ProfileRequest.Parser, new string[1]
    {
      "UID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ProfileResponse), (MessageParser) ProfileResponse.Parser, new string[2]
    {
      "UID",
      "Data"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (GetProfileRequest), (MessageParser) GetProfileRequest.Parser, new string[1]
    {
      "UID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetProfileResponse), (MessageParser) GetProfileResponse.Parser, new string[19]
    {
      "UID",
      "MR",
      "Exp",
      "Nickname",
      "EquipmentCount",
      "ModCount",
      "AvatarID",
      "AvatarFrameID",
      "ProfileCharacter",
      "Introduce",
      "Icon",
      "IconFrame",
      "Theme",
      "RR",
      "GuildID",
      "GuildName",
      "TeamMemberCount",
      "Position",
      "Title"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SetProfileCharacterRequest), (MessageParser) SetProfileCharacterRequest.Parser, new string[1]
    {
      "ProfileCharacter"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SetProfileCharacterResponse), (MessageParser) SetProfileCharacterResponse.Parser, new string[1]
    {
      "ProfileCharacter"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SetAvatarRequest), (MessageParser) SetAvatarRequest.Parser, new string[2]
    {
      "AvatarID",
      "AvatarFrameID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SetAvatarResponse), (MessageParser) SetAvatarResponse.Parser, new string[2]
    {
      "AvatarID",
      "AvatarFrameID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SetNicknameRequest), (MessageParser) SetNicknameRequest.Parser, new string[2]
    {
      "Nickname",
      "NeedItem"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SetNicknameResponse), (MessageParser) SetNicknameResponse.Parser, new string[2]
    {
      "Nickname",
      "Item"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SetUserIconFrameRequest), (MessageParser) SetUserIconFrameRequest.Parser, new string[1]
    {
      "IconFrame"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SetUserIconFrameResponse), (MessageParser) SetUserIconFrameResponse.Parser, new string[1]
    {
      "IconFrame"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SetUserThemeRequest), (MessageParser) SetUserThemeRequest.Parser, new string[1]
    {
      "Theme"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SetUserThemeResponse), (MessageParser) SetUserThemeResponse.Parser, new string[1]
    {
      "Theme"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SetIntroduceRequest), (MessageParser) SetIntroduceRequest.Parser, new string[1]
    {
      "Introduce"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SetIntroduceResponse), (MessageParser) SetIntroduceResponse.Parser, new string[1]
    {
      "Introduce"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SetUserIconRequest), (MessageParser) SetUserIconRequest.Parser, new string[1]
    {
      "Icon"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SetUserIconResponse), (MessageParser) SetUserIconResponse.Parser, new string[1]
    {
      "Icon"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SetUserTitleRequest), (MessageParser) SetUserTitleRequest.Parser, new string[1]
    {
      "Title"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SetUserTitleResponse), (MessageParser) SetUserTitleResponse.Parser, new string[1]
    {
      "Title"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => ProfileReflection.descriptor;
}
