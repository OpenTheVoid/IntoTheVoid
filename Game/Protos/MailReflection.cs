// Decompiled with JetBrains decompiler
// Type: Protos.MailReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class MailReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"CgpNYWlsLnByb3RvEgZwcm90b3MaCkdhbWUucHJvdG8iKQoQTWFpbEZldGNoUmVxdWVzdBIVCg1MYXN0UHVsbFNlcUlEGAEgASgFIj0KEU1haWxGZXRjaFJlc3BvbnNlEigKDE1haWxFbnRpdGllcxgBIAMoCzISLnByb3Rvcy5NYWlsRW50aXR5IowDCgpNYWlsRW50aXR5Eg0KBVNlcUlEGAEgASgFEhUKDVNlbmRUaW1lU3RhbXAYAiABKAMSGAoQSW52YWxpZFRpbWVTdGFtcBgDIAEoAxIOCgZNYWlsSUQYBCABKAUSEQoJTWFpbFRpdGxlGAUgASgJEhAKCE1haWxUZXh0GAYgASgJEiwKDU1haWxTdGF0ZVR5cGUYByABKA4yFS5wcm90b3MuTWFpbFN0YXRlVHlwZRIvCg9BdHRhY2htZW50SXRlbXMYCCADKAsyFi5wcm90b3MuQXR0YWNobWVudEl0ZW0SKgoMTWFya2V0RGV0YWlsGAkgASgLMhQucHJvdG9zLk1hcmtldERldGFpbBIqCgxSZXBvcnREZXRhaWwYCiABKAsyFC5wcm90b3MuUmVwb3J0RGV0YWlsEiIKCE1haWxUeXBlGAsgASgOMhAucHJvdG9zLk1haWxUeXBlEi4KDk1hcmtldFBldFNsaWNlGAwgASgLMhYucHJvdG9zLk1hcmtldFBldFNsaWNlImwKDk1hcmtldFBldFNsaWNlEg8KB09yZGVySUQYASABKAMSDQoFRWdnSUQYAiABKAUSDgoGSXRlbUlEGAMgASgFEg0KBVBldElEGAQgASgFEgwKBEdlbmUYBSADKAUSDQoFU2VxSUQYBiABKAUigQEKDFJlcG9ydERldGFpbBIQCghUYXJnZXRJRBgBIAEoCRIXCg9DcmVhdGVUaW1lc3RhbXAYAiABKAMSEgoKUmVwb3J0VHlwZRgDIAEoBRIWCg5QdW5pc2htZW50VHlwZRgEIAEoBRIaChJQdW5pc2htZW50RHVyYXRpb24YBSABKAUiigEKDE1hcmtldERldGFpbBIPCgdPcmRlcklEGAEgASgDEg4KBkl0ZW1JRBgCIAEoBRIpCgpBdHRyaWJ1dGVzGAMgASgLMhUucHJvdG9zLk1vZEF0dHJpYnV0ZXMSEAoIUG9sYXJpdHkYBCABKAUSDQoFTGV2ZWwYBSABKAUSDQoFU2VxSUQYBiABKAUiPwoOQXR0YWNobWVudEl0ZW0SDgoGSXRlbUlEGAEgASgFEg4KBkFtb3VudBgCIAEoBRINCgVTZXFJRBgDIAEoBSI0Cg9NYWlsUmVhZFJlcXVlc3QSEQoJSXNSZWFkQWxsGAEgASgIEg4KBlNlcUlEcxgCIAMoBSJEChBNYWlsUmVhZFJlc3BvbnNlEjAKD01haWxTdGF0ZUVudGl0eRgBIAMoCzIXLnByb3Rvcy5NYWlsU3RhdGVFbnRpdHkiOgoSTWFpbFJlY2VpdmVSZXF1ZXN0EhQKDElzUmVjZWl2ZUFsbBgBIAEoCBIOCgZTZXFJRHMYAiADKAUikAEKE01haWxSZWNlaXZlUmVzcG9uc2USHwoFSXRlbXMYASABKAsyEC5wcm90b3MuSXRlbUxpc3QSJgoKVXBkYXRlSW5mbxgCIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvEjAKD01haWxTdGF0ZUVudGl0eRgDIAMoCzIXLnByb3Rvcy5NYWlsU3RhdGVFbnRpdHkiTgoPTWFpbFN0YXRlRW50aXR5Eg0KBVNlcUlEGAEgASgFEiwKDU1haWxTdGF0ZVR5cGUYAiABKA4yFS5wcm90b3MuTWFpbFN0YXRlVHlwZSI4ChFNYWlsRGVsZXRlUmVxdWVzdBITCgtJc0RlbGV0ZUFsbBgBIAEoCBIOCgZTZXFJRHMYAiADKAUiJAoSTWFpbERlbGV0ZVJlc3BvbnNlEg4KBlNlcUlEcxgBIAMoBSo7Cg1NYWlsU3RhdGVUeXBlEgoKBlVuT3BlbhAAEg4KClJlYWROb3RHZXQQARIOCgpSZWFkQW5kR290EAIqLAoITWFpbFR5cGUSDgoKTm9ybWFsTWFpbBAAEhAKDExvc3RJdGVtTWFpbBABYgZwcm90bzM="), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo(new Type[2]
  {
    typeof (MailStateType),
    typeof (MailType)
  }, (Extension[]) null, new GeneratedClrTypeInfo[14]
  {
    new GeneratedClrTypeInfo(typeof (MailFetchRequest), (MessageParser) MailFetchRequest.Parser, new string[1]
    {
      "LastPullSeqID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MailFetchResponse), (MessageParser) MailFetchResponse.Parser, new string[1]
    {
      "MailEntities"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MailEntity), (MessageParser) MailEntity.Parser, new string[12]
    {
      "SeqID",
      "SendTimeStamp",
      "InvalidTimeStamp",
      "MailID",
      "MailTitle",
      "MailText",
      "MailStateType",
      "AttachmentItems",
      "MarketDetail",
      "ReportDetail",
      "MailType",
      "MarketPetSlice"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MarketPetSlice), (MessageParser) MarketPetSlice.Parser, new string[6]
    {
      "OrderID",
      "EggID",
      "ItemID",
      "PetID",
      "Gene",
      "SeqID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReportDetail), (MessageParser) ReportDetail.Parser, new string[5]
    {
      "TargetID",
      "CreateTimestamp",
      "ReportType",
      "PunishmentType",
      "PunishmentDuration"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MarketDetail), (MessageParser) MarketDetail.Parser, new string[6]
    {
      "OrderID",
      "ItemID",
      "Attributes",
      "Polarity",
      "Level",
      "SeqID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (AttachmentItem), (MessageParser) AttachmentItem.Parser, new string[3]
    {
      "ItemID",
      "Amount",
      "SeqID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MailReadRequest), (MessageParser) MailReadRequest.Parser, new string[2]
    {
      "IsReadAll",
      "SeqIDs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MailReadResponse), (MessageParser) MailReadResponse.Parser, new string[1]
    {
      "MailStateEntity"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MailReceiveRequest), (MessageParser) MailReceiveRequest.Parser, new string[2]
    {
      "IsReceiveAll",
      "SeqIDs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MailReceiveResponse), (MessageParser) MailReceiveResponse.Parser, new string[3]
    {
      "Items",
      "UpdateInfo",
      "MailStateEntity"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MailStateEntity), (MessageParser) MailStateEntity.Parser, new string[2]
    {
      "SeqID",
      "MailStateType"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MailDeleteRequest), (MessageParser) MailDeleteRequest.Parser, new string[2]
    {
      "IsDeleteAll",
      "SeqIDs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MailDeleteResponse), (MessageParser) MailDeleteResponse.Parser, new string[1]
    {
      "SeqIDs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => MailReflection.descriptor;
}
