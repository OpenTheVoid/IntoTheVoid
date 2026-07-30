// Decompiled with JetBrains decompiler
// Type: Protos.ScienceReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class ScienceReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"Cg1TY2llbmNlLnByb3RvEgZwcm90b3MaCkdhbWUucHJvdG8iUAoYRnJhbWVTa2lsbExldmVsVXBSZXF1ZXN0EhIKCkZyYW1lU2VxSUQYASABKAUSDwoHU2tpbGxJRBgCIAEoBRIPCgdUb0xldmVsGAMgASgFIlcKGUZyYW1lU2tpbGxMZXZlbFVwUmVzcG9uc2USJgoKVXBkYXRlSW5mbxgBIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvEhIKCkZyYW1lU2VxSUQYAiABKAUiPgoXRnJhbWVTa2lsbEFjdGl2ZVJlcXVlc3QSEgoKRnJhbWVTZXFJRBgBIAEoBRIPCgdTa2lsbElEGAIgASgFIlYKGEZyYW1lU2tpbGxBY3RpdmVSZXNwb25zZRImCgpVcGRhdGVJbmZvGAEgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8SEgoKRnJhbWVTZXFJRBgCIAEoBSJPChhGcmFtZVNldFNsb3RTa2lsbFJlcXVlc3QSEgoKRnJhbWVTZXFJRBgBIAEoBRIOCgZTbG90SUQYAiABKAUSDwoHU2tpbGxJRBgDIAEoBSJXChlGcmFtZVNldFNsb3RTa2lsbFJlc3BvbnNlEiYKClVwZGF0ZUluZm8YASABKAsyEi5wcm90b3MuVXBkYXRlSW5mbxISCgpGcmFtZVNlcUlEGAIgASgFIl8KGEZyYW1lU2tpbGxSZWZyZXNoUmVxdWVzdBISCgpGcmFtZVNlcUlEGAEgASgFEg0KBUlzQWxsGAIgASgIEg8KB1NraWxsSUQYAyABKAUSDwoHVG9MZXZlbBgEIAEoBSJXChlGcmFtZVNraWxsUmVmcmVzaFJlc3BvbnNlEiYKClVwZGF0ZUluZm8YASABKAsyEi5wcm90b3MuVXBkYXRlSW5mbxISCgpGcmFtZVNlcUlEGAIgASgFIj8KElNtZWx0T2JqZWN0UmVxdWVzdBITCgtGcmFtZVNlcUlEcxgBIAMoBRIUCgxXZWFwb25TZXFJRHMYAiADKAUiYQoTU21lbHRPYmplY3RSZXNwb25zZRIiCghEZWxJdGVtcxgBIAEoCzIQLnByb3Rvcy5JdGVtTGlzdBImCgpVcGRhdGVJbmZvGAIgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8iPAoXV2VhcG9uU2xvdEFjdGl2ZVJlcXVlc3QSDQoFU2VxSUQYASABKAUSEgoKQXR0YWNobWVudBgCIAEoBSJ5ChhXZWFwb25TbG90QWN0aXZlUmVzcG9uc2USJgoGV2VhcG9uGAEgASgLMhYucHJvdG9zLldlYXBvblBhY2tJdGVtEiYKClVwZGF0ZUluZm8YAiABKAsyEi5wcm90b3MuVXBkYXRlSW5mbxINCgVTZXFJRBgDIAEoBSJQCh1XZWFwb25Td2l0Y2hBdHRhY2htZW50UmVxdWVzdBINCgVTZXFJRBgBIAEoBRIMCgRTbG90GAIgASgFEhIKCkF0dGFjaG1lbnQYAyABKAUiVwoeV2VhcG9uU3dpdGNoQXR0YWNobWVudFJlc3BvbnNlEiYKBldlYXBvbhgBIAEoCzIWLnByb3Rvcy5XZWFwb25QYWNrSXRlbRINCgVTZXFJRBgCIAEoBSIYChZTY2llbmNlVHJlZUluZm9SZXF1ZXN0IlwKF1NjaWVuY2VUcmVlSW5mb1Jlc3BvbnNlEhMKC0FjdGl2ZU5vZGVzGAEgAygFEiwKC1VzZWZ1bE5vZGVzGAIgAygLMhcucHJvdG9zLlNjaWVuY2VUcmVlTm9kZSI2Cg1Ob2RlQ29uZGl0aW9uEhMKC0NvbmRpdGlvbklEGAEgASgFEhAKCFByb2dyZXNzGAIgASgFIksKD1NjaWVuY2VUcmVlTm9kZRIOCgZOb2RlSUQYASABKAUSKAoJQ29uZGl0aW9uGAIgAygLMhUucHJvdG9zLk5vZGVDb25kaXRpb24iRQoVU2NpZW5jZVRyZWVVc2VmdWxQdXNoEiwKC1VwZGF0ZU5vZGVzGAEgAygLMhcucHJvdG9zLlNjaWVuY2VUcmVlTm9kZSItChxTY2llbmNlVHJlZUFjdGl2ZU5vZGVSZXF1ZXN0Eg0KBVBvaW50GAEgASgFIoQBCh1TY2llbmNlVHJlZUFjdGl2ZU5vZGVSZXNwb25zZRINCgVQb2ludBgBIAEoBRImCgpVcGRhdGVJbmZvGAIgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8SLAoLVXBkYXRlTm9kZXMYAyADKAsyFy5wcm90b3MuU2NpZW5jZVRyZWVOb2RlYgZwcm90bzM="), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo((Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[21]
  {
    new GeneratedClrTypeInfo(typeof (FrameSkillLevelUpRequest), (MessageParser) FrameSkillLevelUpRequest.Parser, new string[3]
    {
      "FrameSeqID",
      "SkillID",
      "ToLevel"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (FrameSkillLevelUpResponse), (MessageParser) FrameSkillLevelUpResponse.Parser, new string[2]
    {
      "UpdateInfo",
      "FrameSeqID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (FrameSkillActiveRequest), (MessageParser) FrameSkillActiveRequest.Parser, new string[2]
    {
      "FrameSeqID",
      "SkillID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (FrameSkillActiveResponse), (MessageParser) FrameSkillActiveResponse.Parser, new string[2]
    {
      "UpdateInfo",
      "FrameSeqID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (FrameSetSlotSkillRequest), (MessageParser) FrameSetSlotSkillRequest.Parser, new string[3]
    {
      "FrameSeqID",
      "SlotID",
      "SkillID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (FrameSetSlotSkillResponse), (MessageParser) FrameSetSlotSkillResponse.Parser, new string[2]
    {
      "UpdateInfo",
      "FrameSeqID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (FrameSkillRefreshRequest), (MessageParser) FrameSkillRefreshRequest.Parser, new string[4]
    {
      "FrameSeqID",
      "IsAll",
      "SkillID",
      "ToLevel"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (FrameSkillRefreshResponse), (MessageParser) FrameSkillRefreshResponse.Parser, new string[2]
    {
      "UpdateInfo",
      "FrameSeqID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SmeltObjectRequest), (MessageParser) SmeltObjectRequest.Parser, new string[2]
    {
      "FrameSeqIDs",
      "WeaponSeqIDs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SmeltObjectResponse), (MessageParser) SmeltObjectResponse.Parser, new string[2]
    {
      "DelItems",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (WeaponSlotActiveRequest), (MessageParser) WeaponSlotActiveRequest.Parser, new string[2]
    {
      "SeqID",
      "Attachment"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (WeaponSlotActiveResponse), (MessageParser) WeaponSlotActiveResponse.Parser, new string[3]
    {
      "Weapon",
      "UpdateInfo",
      "SeqID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (WeaponSwitchAttachmentRequest), (MessageParser) WeaponSwitchAttachmentRequest.Parser, new string[3]
    {
      "SeqID",
      "Slot",
      "Attachment"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (WeaponSwitchAttachmentResponse), (MessageParser) WeaponSwitchAttachmentResponse.Parser, new string[2]
    {
      "Weapon",
      "SeqID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ScienceTreeInfoRequest), (MessageParser) ScienceTreeInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ScienceTreeInfoResponse), (MessageParser) ScienceTreeInfoResponse.Parser, new string[2]
    {
      "ActiveNodes",
      "UsefulNodes"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (NodeCondition), (MessageParser) NodeCondition.Parser, new string[2]
    {
      "ConditionID",
      "Progress"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ScienceTreeNode), (MessageParser) ScienceTreeNode.Parser, new string[2]
    {
      "NodeID",
      "Condition"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ScienceTreeUsefulPush), (MessageParser) ScienceTreeUsefulPush.Parser, new string[1]
    {
      "UpdateNodes"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ScienceTreeActiveNodeRequest), (MessageParser) ScienceTreeActiveNodeRequest.Parser, new string[1]
    {
      "Point"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ScienceTreeActiveNodeResponse), (MessageParser) ScienceTreeActiveNodeResponse.Parser, new string[3]
    {
      "Point",
      "UpdateInfo",
      "UpdateNodes"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => ScienceReflection.descriptor;
}
