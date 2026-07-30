// Decompiled with JetBrains decompiler
// Type: Protos.ReactorReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class ReactorReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"Cg1SZWFjdG9yLnByb3RvEgZwcm90b3MaCkdhbWUucHJvdG8ibgoOUHJvZHVjdGlvbkluZm8SEwoLUmVhY3RvclNsb3QYASABKAUSEgoKTWF0ZXJpYWxJRBgCIAEoBRISCgpQcm9kdWN0aW9uGAMgASgCEh8KF1N0YXJ0Q2FsY3VsYXRlVGltZXN0YW1wGAQgASgDIhQKElJlYWN0b3JJbmZvUmVxdWVzdCJ6ChNSZWFjdG9ySW5mb1Jlc3BvbnNlEgwKBFJhbmsYASABKAUSKwoLUHJvZHVjdGlvbnMYAiADKAsyFi5wcm90b3MuUHJvZHVjdGlvbkluZm8SKAoLTG9hZE1vZEluZm8YAyADKAsyEy5wcm90b3MuTG9hZE1vZEluZm8iFwoVUmVhY3RvclVwZ3JhZGVSZXF1ZXN0InsKFlJlYWN0b3JVcGdyYWRlUmVzcG9uc2USDAoEUmFuaxgBIAEoBRIrCgtQcm9kdWN0aW9ucxgCIAMoCzIWLnByb3Rvcy5Qcm9kdWN0aW9uSW5mbxImCgpVcGRhdGVJbmZvGAMgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8iFQoTUmVhY3RvckNsYWltUmVxdWVzdCJrChRSZWFjdG9yQ2xhaW1SZXNwb25zZRIrCgtQcm9kdWN0aW9ucxgBIAMoCzIWLnByb3Rvcy5Qcm9kdWN0aW9uSW5mbxImCgpVcGRhdGVJbmZvGAIgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8iRwocUmVhY3Rvck1hdGVyaWFsQ2hhbmdlUmVxdWVzdBITCgtSZWFjdG9yU2xvdBgBIAEoBRISCgpNYXRlcmlhbElEGAIgASgFInMKHVJlYWN0b3JNYXRlcmlhbENoYW5nZVJlc3BvbnNlEioKClByb2R1Y3Rpb24YASABKAsyFi5wcm90b3MuUHJvZHVjdGlvbkluZm8SJgoKVXBkYXRlSW5mbxgCIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvIlgKGVJlYWN0b3JTdHVmZlJhbmtVcFJlcXVlc3QSFwoPQ29uc3VtZWRTdHVmZklEGAEgASgFEg4KBkFtb3VudBgCIAEoBRISCgpTeW50aGV0aXplGAMgASgIIkQKGlJlYWN0b3JTdHVmZlJhbmtVcFJlc3BvbnNlEiYKClVwZGF0ZUluZm8YASABKAsyEi5wcm90b3MuVXBkYXRlSW5mb2IGcHJvdG8z"), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo((Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[11]
  {
    new GeneratedClrTypeInfo(typeof (ProductionInfo), (MessageParser) ProductionInfo.Parser, new string[4]
    {
      "ReactorSlot",
      "MaterialID",
      "Production",
      "StartCalculateTimestamp"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReactorInfoRequest), (MessageParser) ReactorInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReactorInfoResponse), (MessageParser) ReactorInfoResponse.Parser, new string[3]
    {
      "Rank",
      "Productions",
      "LoadModInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReactorUpgradeRequest), (MessageParser) ReactorUpgradeRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReactorUpgradeResponse), (MessageParser) ReactorUpgradeResponse.Parser, new string[3]
    {
      "Rank",
      "Productions",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReactorClaimRequest), (MessageParser) ReactorClaimRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReactorClaimResponse), (MessageParser) ReactorClaimResponse.Parser, new string[2]
    {
      "Productions",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReactorMaterialChangeRequest), (MessageParser) ReactorMaterialChangeRequest.Parser, new string[2]
    {
      "ReactorSlot",
      "MaterialID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReactorMaterialChangeResponse), (MessageParser) ReactorMaterialChangeResponse.Parser, new string[2]
    {
      "Production",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReactorStuffRankUpRequest), (MessageParser) ReactorStuffRankUpRequest.Parser, new string[3]
    {
      "ConsumedStuffID",
      "Amount",
      "Synthetize"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReactorStuffRankUpResponse), (MessageParser) ReactorStuffRankUpResponse.Parser, new string[1]
    {
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => ReactorReflection.descriptor;
}
