// Decompiled with JetBrains decompiler
// Type: Protos.ProductionReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class ProductionReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"ChBQcm9kdWN0aW9uLnByb3RvEgZwcm90b3MaCkdhbWUucHJvdG8iZAoQUHJvZHVjdGlvbkRldmljZRIKCgJJZBgBIAEoAxIQCghEZXZpY2VJZBgCIAEoBRINCgVMZXZlbBgDIAEoBRINCgVSZXNJZBgEIAEoBRIUCgxDYWxTdGFydFRpbWUYBiABKAMiGgoYR2V0UHJvZHVjdGlvbkluZm9SZXF1ZXN0IlgKGUdldFByb2R1Y3Rpb25JbmZvUmVzcG9uc2USDQoFTGV2ZWwYASABKAUSLAoKRGV2aWNlTGlzdBgCIAMoCzIYLnByb3Rvcy5Qcm9kdWN0aW9uRGV2aWNlIiEKH1Byb2R1Y3Rpb25GYWN0b3J5VXBncmFkZVJlcXVlc3QiWQogUHJvZHVjdGlvbkZhY3RvcnlVcGdyYWRlUmVzcG9uc2USDQoFTGV2ZWwYASABKAUSJgoKVXBkYXRlSW5mbxgCIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvIkEKHlByb2R1Y3Rpb25EZXZpY2VVcGdyYWRlUmVxdWVzdBIKCgJJZBgBIAEoAxITCgtVcGdyYWRlVHlwZRgCIAEoBSKGAQofUHJvZHVjdGlvbkRldmljZVVwZ3JhZGVSZXNwb25zZRITCgtVcGdyYWRlVHlwZRgCIAEoBRImCgRJbmZvGAMgASgLMhgucHJvdG9zLlByb2R1Y3Rpb25EZXZpY2USJgoKVXBkYXRlSW5mbxgEIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvIiQKFlByb2R1Y3Rpb25DbGFpbVJlcXVlc3QSCgoCSWQYASABKAMicwoXUHJvZHVjdGlvbkNsYWltUmVzcG9uc2USMAoORGV2aWNlSW5mb0xpc3QYASADKAsyGC5wcm90b3MuUHJvZHVjdGlvbkRldmljZRImCgpVcGRhdGVJbmZvGAIgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8iOAobUHJvZHVjdGlvbkl0ZW1DaGFuZ2VSZXF1ZXN0EgoKAklkGAEgASgDEg0KBVJlc0lkGAIgASgFInQKHFByb2R1Y3Rpb25JdGVtQ2hhbmdlUmVzcG9uc2USLAoKRGV2aWNlSW5mbxgBIAEoCzIYLnByb3Rvcy5Qcm9kdWN0aW9uRGV2aWNlEiYKClVwZGF0ZUluZm8YAiABKAsyEi5wcm90b3MuVXBkYXRlSW5mbyKCAQoVUHJvZHVjdGlvbkluZm9Nc2dQdXNoEg0KBUxldmVsGAEgASgFEjIKEFVwZGF0ZURldmljZUxpc3QYAiADKAsyGC5wcm90b3MuUHJvZHVjdGlvbkRldmljZRImCgpVcGRhdGVJbmZvGAMgASgLMhIucHJvdG9zLlVwZGF0ZUluZm9iBnByb3RvMw=="), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo((Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[12]
  {
    new GeneratedClrTypeInfo(typeof (ProductionDevice), (MessageParser) ProductionDevice.Parser, new string[5]
    {
      "Id",
      "DeviceId",
      "Level",
      "ResId",
      "CalStartTime"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetProductionInfoRequest), (MessageParser) GetProductionInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetProductionInfoResponse), (MessageParser) GetProductionInfoResponse.Parser, new string[2]
    {
      "Level",
      "DeviceList"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ProductionFactoryUpgradeRequest), (MessageParser) ProductionFactoryUpgradeRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ProductionFactoryUpgradeResponse), (MessageParser) ProductionFactoryUpgradeResponse.Parser, new string[2]
    {
      "Level",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ProductionDeviceUpgradeRequest), (MessageParser) ProductionDeviceUpgradeRequest.Parser, new string[2]
    {
      "Id",
      "UpgradeType"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ProductionDeviceUpgradeResponse), (MessageParser) ProductionDeviceUpgradeResponse.Parser, new string[3]
    {
      "UpgradeType",
      "Info",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ProductionClaimRequest), (MessageParser) ProductionClaimRequest.Parser, new string[1]
    {
      "Id"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ProductionClaimResponse), (MessageParser) ProductionClaimResponse.Parser, new string[2]
    {
      "DeviceInfoList",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ProductionItemChangeRequest), (MessageParser) ProductionItemChangeRequest.Parser, new string[2]
    {
      "Id",
      "ResId"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ProductionItemChangeResponse), (MessageParser) ProductionItemChangeResponse.Parser, new string[2]
    {
      "DeviceInfo",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ProductionInfoMsgPush), (MessageParser) ProductionInfoMsgPush.Parser, new string[3]
    {
      "Level",
      "UpdateDeviceList",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => ProductionReflection.descriptor;
}
