// Decompiled with JetBrains decompiler
// Type: Protos.PetReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class PetReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"CglQZXQucHJvdG8SBnByb3RvcxoKR2FtZS5wcm90byJBChRQZXRJbmN1YmF0aW9uUmVxdWVzdBIUCgxQZXRFZ2dJdGVtSUQYASABKAUSEwoLUGV0U2xpY2VJRHMYAiADKAUingEKFVBldEluY3ViYXRpb25SZXNwb25zZRIKCgJJZBgBIAEoBRIbChNJbmN1YmF0aW9uVGltZXN0YW1wGAIgASgDEhIKCkFjdGlvblR5cGUYAyABKAUSJgoKVXBkYXRlSW5mbxgEIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvEiAKGEluY3ViYXRpb25TdGFydFRpbWVzdGFtcBgFIAEoAyIgCh5QZXRJbmN1YmF0aW9uQWNjZWxlcmF0ZVJlcXVlc3QiZgofUGV0SW5jdWJhdGlvbkFjY2VsZXJhdGVSZXNwb25zZRImCgpVcGRhdGVJbmZvGAEgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8SGwoTSW5jdWJhdGlvblRpbWVzdGFtcBgCIAEoAyIsChlQZXRJbmN1YmF0aW9uQ2xhaW1SZXF1ZXN0Eg8KB1BldE5hbWUYASABKAkiRAoaUGV0SW5jdWJhdGlvbkNsYWltUmVzcG9uc2USJgoKVXBkYXRlSW5mbxgBIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvIigKFFBldFRyYW5zY3JpYmVSZXF1ZXN0EhAKCFBldFNlcUlEGAEgASgFIpABChVQZXRUcmFuc2NyaWJlUmVzcG9uc2USEAoIUGV0U2VxSUQYASABKAUSGwoTVHJhbnNjcmliZVRpbWVzdGFtcBgCIAEoAxImCgpVcGRhdGVJbmZvGAMgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8SIAoYVHJhbnNjcmliZVN0YXJ0VGltZXN0YW1wGAQgASgDIiAKHlBldFRyYW5zY3JpYmVBY2NlbGVyYXRlUmVxdWVzdCJmCh9QZXRUcmFuc2NyaWJlQWNjZWxlcmF0ZVJlc3BvbnNlEiYKClVwZGF0ZUluZm8YASABKAsyEi5wcm90b3MuVXBkYXRlSW5mbxIbChNUcmFuc2NyaWJlVGltZXN0YW1wGAIgASgDIhsKGVBldFRyYW5zY3JpYmVDbGFpbVJlcXVlc3QiPQoaUGV0VHJhbnNjcmliZUNsYWltUmVzcG9uc2USHwoFSXRlbXMYASABKAsyEC5wcm90b3MuSXRlbUxpc3QiIwoOUGV0RnJlZVJlcXVlc3QSEQoJUGV0U2VxSURzGAEgAygFIkwKD1BldEZyZWVSZXNwb25zZRIRCglQZXRTZXFJRHMYASADKAUSJgoKVXBkYXRlSW5mbxgCIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvIiQKIlBldEluY3ViYXRpb25UcmFuc2NyaWJlSW5mb1JlcXVlc3QiZgojUGV0SW5jdWJhdGlvblRyYW5zY3JpYmVJbmZvUmVzcG9uc2USCgoCSWQYASABKAUSEgoKQWN0aW9uVHlwZRgCIAEoBRIMCgRUaW1lGAMgASgDEhEKCVN0YXJ0VGltZRgEIAEoAyIwCg5QZXRMb2NrUmVxdWVzdBIQCghQZXRTZXFJRBgBIAEoBRIMCgRMb2NrGAIgASgIIjEKD1BldExvY2tSZXNwb25zZRIQCghQZXRTZXFJRBgBIAEoBRIMCgRMb2NrGAIgASgIIjMKDlBldE5hbWVSZXF1ZXN0EhAKCFBldFNlcUlEGAEgASgFEg8KB1BldE5hbWUYAiABKAkiXAoPUGV0TmFtZVJlc3BvbnNlEhAKCFBldFNlcUlEGAEgASgFEg8KB1BldE5hbWUYAiABKAkSJgoKVXBkYXRlSW5mbxgDIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvYgZwcm90bzM="), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo((Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[20]
  {
    new GeneratedClrTypeInfo(typeof (PetIncubationRequest), (MessageParser) PetIncubationRequest.Parser, new string[2]
    {
      "PetEggItemID",
      "PetSliceIDs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PetIncubationResponse), (MessageParser) PetIncubationResponse.Parser, new string[5]
    {
      "Id",
      "IncubationTimestamp",
      "ActionType",
      "UpdateInfo",
      "IncubationStartTimestamp"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PetIncubationAccelerateRequest), (MessageParser) PetIncubationAccelerateRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PetIncubationAccelerateResponse), (MessageParser) PetIncubationAccelerateResponse.Parser, new string[2]
    {
      "UpdateInfo",
      "IncubationTimestamp"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PetIncubationClaimRequest), (MessageParser) PetIncubationClaimRequest.Parser, new string[1]
    {
      "PetName"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PetIncubationClaimResponse), (MessageParser) PetIncubationClaimResponse.Parser, new string[1]
    {
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PetTranscribeRequest), (MessageParser) PetTranscribeRequest.Parser, new string[1]
    {
      "PetSeqID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PetTranscribeResponse), (MessageParser) PetTranscribeResponse.Parser, new string[4]
    {
      "PetSeqID",
      "TranscribeTimestamp",
      "UpdateInfo",
      "TranscribeStartTimestamp"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PetTranscribeAccelerateRequest), (MessageParser) PetTranscribeAccelerateRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PetTranscribeAccelerateResponse), (MessageParser) PetTranscribeAccelerateResponse.Parser, new string[2]
    {
      "UpdateInfo",
      "TranscribeTimestamp"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PetTranscribeClaimRequest), (MessageParser) PetTranscribeClaimRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PetTranscribeClaimResponse), (MessageParser) PetTranscribeClaimResponse.Parser, new string[1]
    {
      "Items"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PetFreeRequest), (MessageParser) PetFreeRequest.Parser, new string[1]
    {
      "PetSeqIDs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PetFreeResponse), (MessageParser) PetFreeResponse.Parser, new string[2]
    {
      "PetSeqIDs",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PetIncubationTranscribeInfoRequest), (MessageParser) PetIncubationTranscribeInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PetIncubationTranscribeInfoResponse), (MessageParser) PetIncubationTranscribeInfoResponse.Parser, new string[4]
    {
      "Id",
      "ActionType",
      "Time",
      "StartTime"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PetLockRequest), (MessageParser) PetLockRequest.Parser, new string[2]
    {
      "PetSeqID",
      "Lock"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PetLockResponse), (MessageParser) PetLockResponse.Parser, new string[2]
    {
      "PetSeqID",
      "Lock"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PetNameRequest), (MessageParser) PetNameRequest.Parser, new string[2]
    {
      "PetSeqID",
      "PetName"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PetNameResponse), (MessageParser) PetNameResponse.Parser, new string[3]
    {
      "PetSeqID",
      "PetName",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => PetReflection.descriptor;
}
