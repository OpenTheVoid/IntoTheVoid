// Decompiled with JetBrains decompiler
// Type: Protos.ModReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class ModReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"CglNb2QucHJvdG8SBnByb3RvcxoKR2FtZS5wcm90byIiCg5Nb2RMdlVwUmVxdWVzdBIQCghNb2RTZXFJRBgBIAEoBSKJAQoPTW9kTHZVcFJlc3BvbnNlEhAKCE1vZFNlcUlEGAEgASgFEg0KBU1vZExWGAIgASgFEi0KDk1vZFVuTG9hZEluZm9zGAMgAygLMhUucHJvdG9zLk1vZENoYW5nZUluZm8SJgoKVXBkYXRlSW5mbxgEIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvInIKEE1vZFVubG9hZFJlcXVlc3QSFAoMQ2FycmllclNlcUlEGAEgASgFEiUKCE1vZEluZm9zGAIgAygLMhMucHJvdG9zLkxvYWRNb2RJbmZvEg8KB0dyb3VwSUQYAyABKAUSEAoISXRlbVR5cGUYBCABKAUiggEKEU1vZFVubG9hZFJlc3BvbnNlEhQKDENhcnJpZXJTZXFJRBgBIAEoBRIlCghNb2RJbmZvcxgCIAMoCzITLnByb3Rvcy5Mb2FkTW9kSW5mbxIPCgdHcm91cElEGAMgASgFEh8KBUl0ZW1zGAQgASgLMhAucHJvdG9zLkl0ZW1MaXN0IigKE01vZEFsbFVubG9hZFJlcXVlc3QSEQoJTW9kU2VxSURzGAEgAygFIkoKFE1vZEFsbFVubG9hZFJlc3BvbnNlEhEKCU1vZFNlcUlEcxgBIAMoBRIfCgVJdGVtcxgCIAEoCzIQLnByb3Rvcy5JdGVtTGlzdCJvCg1Nb2RDaGFuZ2VJbmZvEhQKDENhcnJpZXJTZXFJRBgBIAEoBRIQCghNb2RTZXFJRBgCIAEoBRIMCgRTbG90GAMgASgFEhYKDkNhcnJpZXJHcm91cElEGAQgASgFEhAKCEl0ZW1UeXBlGAUgASgFImgKEE1vZENoYW5nZVJlcXVlc3QSKgoLTW9kSW5mb0Zyb20YASABKAsyFS5wcm90b3MuTW9kQ2hhbmdlSW5mbxIoCglNb2RJbmZvVG8YAiABKAsyFS5wcm90b3MuTW9kQ2hhbmdlSW5mbyK1AQoRTW9kQ2hhbmdlUmVzcG9uc2USKgoLTW9kSW5mb0Zyb20YASABKAsyFS5wcm90b3MuTW9kQ2hhbmdlSW5mbxIoCglNb2RJbmZvVG8YAiABKAsyFS5wcm90b3MuTW9kQ2hhbmdlSW5mbxIpCgxNb2RQYWNrSXRlbXMYAyADKAsyEy5wcm90b3MuTW9kUGFja0l0ZW0SHwoFSXRlbXMYBCABKAsyEC5wcm90b3MuSXRlbUxpc3QiJAoQTW9kUmV2ZWFsUmVxdWVzdBIQCghNb2RTZXFJRBgBIAEoBSIzChFNb2RSZXZlYWxSZXNwb25zZRIeCgRMaXN0GAEgASgLMhAucHJvdG9zLkl0ZW1MaXN0IiQKEE1vZFJlY2FzdFJlcXVlc3QSEAoITW9kU2VxSUQYASABKAUiMwoRTW9kUmVjYXN0UmVzcG9uc2USHgoETGlzdBgBIAEoCzIQLnByb3Rvcy5JdGVtTGlzdCJGCg5Nb2RDYXN0UmVxdWVzdBIQCghNb2RTZXFJRBgBIAEoBRIiCgZBY3Rpb24YAiABKA4yEi5wcm90b3MuQ2FzdEFjdGlvbiIxCg9Nb2RDYXN0UmVzcG9uc2USHgoETGlzdBgBIAEoCzIQLnByb3Rvcy5JdGVtTGlzdCJ1ChNQb2xhcml6YXRpb25SZXF1ZXN0EhAKCEl0ZW1UeXBlGAEgASgFEhQKDENhcnJpZXJTZXFJRBgCIAEoBRIMCgRTbG90GAMgASgFEhQKDFBvbGFyaXR5VHlwZRgEIAEoBRISCgpJc1JhbmtIb2xkGAUgASgIImYKFFBvbGFyaXphdGlvblJlc3BvbnNlEh8KBUl0ZW1zGAEgASgLMhAucHJvdG9zLkl0ZW1MaXN0Ei0KDk1vZFVuTG9hZEluZm9zGAIgAygLMhUucHJvdG9zLk1vZENoYW5nZUluZm8iuwEKFE1vZFNldExvYWRNYXBSZXF1ZXN0EhQKDENhcnJpZXJTZXFJRBgBIAEoBRIQCghJdGVtVHlwZRgCIAEoBRI6CgdMb2FkTWFwGAMgAygLMikucHJvdG9zLk1vZFNldExvYWRNYXBSZXF1ZXN0LkxvYWRNYXBFbnRyeRIPCgdHcm91cElEGAQgASgFGi4KDExvYWRNYXBFbnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiABKAU6AjgBIoUCChVNb2RTZXRMb2FkTWFwUmVzcG9uc2USFAoMQ2FycmllclNlcUlEGAEgASgFEhAKCEl0ZW1UeXBlGAIgASgFEjsKB0xvYWRNYXAYAyADKAsyKi5wcm90b3MuTW9kU2V0TG9hZE1hcFJlc3BvbnNlLkxvYWRNYXBFbnRyeRIlCghNb2RJdGVtcxgEIAMoCzITLnByb3Rvcy5Nb2RQYWNrSXRlbRIPCgdHcm91cElEGAUgASgFEh8KBUl0ZW1zGAYgASgLMhAucHJvdG9zLkl0ZW1MaXN0Gi4KDExvYWRNYXBFbnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiABKAU6AjgBIi4KGk1vZEZ1bGxSYW5rV2l0aENvcmVSZXF1ZXN0EhAKCE1vZFNlcUlEGAEgASgFIpUBChtNb2RGdWxsUmFua1dpdGhDb3JlUmVzcG9uc2USEAoITW9kU2VxSUQYASABKAUSDQoFTW9kTFYYAiABKAUSLQoOTW9kVW5Mb2FkSW5mb3MYAyADKAsyFS5wcm90b3MuTW9kQ2hhbmdlSW5mbxImCgpVcGRhdGVJbmZvGAQgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8iUgoXU3dpdGNoTW9kQ2FycmllclJlcXVlc3QSFAoMQ2FycmllclNlcUlEGAEgASgFEhAKCEl0ZW1UeXBlGAIgASgFEg8KB0dyb3VwSUQYAyABKAUiUwoYU3dpdGNoTW9kQ2FycmllclJlc3BvbnNlEhQKDENhcnJpZXJTZXFJRBgBIAEoBRIQCghJdGVtVHlwZRgCIAEoBRIPCgdHcm91cElEGAMgASgFImEKGENoYW5nZUNhcnJpZXJOYW1lUmVxdWVzdBIUCgxDYXJyaWVyU2VxSUQYASABKAUSEAoISXRlbVR5cGUYAiABKAUSDwoHR3JvdXBJRBgDIAEoBRIMCgROYW1lGAQgASgJImIKGUNoYW5nZUNhcnJpZXJOYW1lUmVzcG9uc2USFAoMQ2FycmllclNlcUlEGAEgASgFEhAKCEl0ZW1UeXBlGAIgASgFEg8KB0dyb3VwSUQYAyABKAUSDAoETmFtZRgEIAEoCSIuChlOb3JtYWxNb2RUcmFuc2Zvcm1SZXF1ZXN0EhEKCU1vZFNlcUlEcxgBIAMoBSJsChpOb3JtYWxNb2RUcmFuc2Zvcm1SZXNwb25zZRImCgpVcGRhdGVJbmZvGAEgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8SJgoIRGVsSXRlbXMYAiADKAsyFC5wcm90b3MuQmFja1BhY2tJdGVtIi0KGFJpdmVuTW9kVHJhbnNmb3JtUmVxdWVzdBIRCglNb2RTZXFJRHMYASADKAUiawoZUml2ZW5Nb2RUcmFuc2Zvcm1SZXNwb25zZRImCgpVcGRhdGVJbmZvGAQgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8SJgoIRGVsSXRlbXMYAiADKAsyFC5wcm90b3MuQmFja1BhY2tJdGVtKjoKCkNhc3RBY3Rpb24SFQoRSW52YWxpZENhc3RBY3Rpb24QABILCgdDb25maXJtEAESCAoERGVueRACYgZwcm90bzM="), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo(new Type[1]
  {
    typeof (CastAction)
  }, (Extension[]) null, new GeneratedClrTypeInfo[29]
  {
    new GeneratedClrTypeInfo(typeof (ModLvUpRequest), (MessageParser) ModLvUpRequest.Parser, new string[1]
    {
      "ModSeqID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ModLvUpResponse), (MessageParser) ModLvUpResponse.Parser, new string[4]
    {
      "ModSeqID",
      "ModLV",
      "ModUnLoadInfos",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ModUnloadRequest), (MessageParser) ModUnloadRequest.Parser, new string[4]
    {
      "CarrierSeqID",
      "ModInfos",
      "GroupID",
      "ItemType"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ModUnloadResponse), (MessageParser) ModUnloadResponse.Parser, new string[4]
    {
      "CarrierSeqID",
      "ModInfos",
      "GroupID",
      "Items"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ModAllUnloadRequest), (MessageParser) ModAllUnloadRequest.Parser, new string[1]
    {
      "ModSeqIDs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ModAllUnloadResponse), (MessageParser) ModAllUnloadResponse.Parser, new string[2]
    {
      "ModSeqIDs",
      "Items"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ModChangeInfo), (MessageParser) ModChangeInfo.Parser, new string[5]
    {
      "CarrierSeqID",
      "ModSeqID",
      "Slot",
      "CarrierGroupID",
      "ItemType"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ModChangeRequest), (MessageParser) ModChangeRequest.Parser, new string[2]
    {
      "ModInfoFrom",
      "ModInfoTo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ModChangeResponse), (MessageParser) ModChangeResponse.Parser, new string[4]
    {
      "ModInfoFrom",
      "ModInfoTo",
      "ModPackItems",
      "Items"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ModRevealRequest), (MessageParser) ModRevealRequest.Parser, new string[1]
    {
      "ModSeqID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ModRevealResponse), (MessageParser) ModRevealResponse.Parser, new string[1]
    {
      "List"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ModRecastRequest), (MessageParser) ModRecastRequest.Parser, new string[1]
    {
      "ModSeqID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ModRecastResponse), (MessageParser) ModRecastResponse.Parser, new string[1]
    {
      "List"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ModCastRequest), (MessageParser) ModCastRequest.Parser, new string[2]
    {
      "ModSeqID",
      "Action"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ModCastResponse), (MessageParser) ModCastResponse.Parser, new string[1]
    {
      "List"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PolarizationRequest), (MessageParser) PolarizationRequest.Parser, new string[5]
    {
      "ItemType",
      "CarrierSeqID",
      "Slot",
      "PolarityType",
      "IsRankHold"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PolarizationResponse), (MessageParser) PolarizationResponse.Parser, new string[2]
    {
      "Items",
      "ModUnLoadInfos"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ModSetLoadMapRequest), (MessageParser) ModSetLoadMapRequest.Parser, new string[4]
    {
      "CarrierSeqID",
      "ItemType",
      "LoadMap",
      "GroupID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (ModSetLoadMapResponse), (MessageParser) ModSetLoadMapResponse.Parser, new string[6]
    {
      "CarrierSeqID",
      "ItemType",
      "LoadMap",
      "ModItems",
      "GroupID",
      "Items"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (ModFullRankWithCoreRequest), (MessageParser) ModFullRankWithCoreRequest.Parser, new string[1]
    {
      "ModSeqID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ModFullRankWithCoreResponse), (MessageParser) ModFullRankWithCoreResponse.Parser, new string[4]
    {
      "ModSeqID",
      "ModLV",
      "ModUnLoadInfos",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SwitchModCarrierRequest), (MessageParser) SwitchModCarrierRequest.Parser, new string[3]
    {
      "CarrierSeqID",
      "ItemType",
      "GroupID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SwitchModCarrierResponse), (MessageParser) SwitchModCarrierResponse.Parser, new string[3]
    {
      "CarrierSeqID",
      "ItemType",
      "GroupID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ChangeCarrierNameRequest), (MessageParser) ChangeCarrierNameRequest.Parser, new string[4]
    {
      "CarrierSeqID",
      "ItemType",
      "GroupID",
      "Name"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ChangeCarrierNameResponse), (MessageParser) ChangeCarrierNameResponse.Parser, new string[4]
    {
      "CarrierSeqID",
      "ItemType",
      "GroupID",
      "Name"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (NormalModTransformRequest), (MessageParser) NormalModTransformRequest.Parser, new string[1]
    {
      "ModSeqIDs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (NormalModTransformResponse), (MessageParser) NormalModTransformResponse.Parser, new string[2]
    {
      "UpdateInfo",
      "DelItems"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RivenModTransformRequest), (MessageParser) RivenModTransformRequest.Parser, new string[1]
    {
      "ModSeqIDs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RivenModTransformResponse), (MessageParser) RivenModTransformResponse.Parser, new string[2]
    {
      "UpdateInfo",
      "DelItems"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => ModReflection.descriptor;
}
