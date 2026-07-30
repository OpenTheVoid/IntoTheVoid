// Decompiled with JetBrains decompiler
// Type: Protos.RedPointReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class RedPointReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"Cg5SZWRQb2ludC5wcm90bxIGcHJvdG9zIhUKE1JlZFBvaW50TGlzdFJlcXVlc3QiIgoMUmVkUG9pbnRMaXN0EhIKCkl0ZW1JRExpc3QYASADKAUipAEKFFJlZFBvaW50TGlzdFJlc3BvbnNlEkIKC1JlZFBvaW50TWFwGAEgAygLMi0ucHJvdG9zLlJlZFBvaW50TGlzdFJlc3BvbnNlLlJlZFBvaW50TWFwRW50cnkaSAoQUmVkUG9pbnRNYXBFbnRyeRILCgNrZXkYASABKAUSIwoFdmFsdWUYAiABKAsyFC5wcm90b3MuUmVkUG9pbnRMaXN0OgI4ASKUAQoMUmVkUG9pbnRQdXNoEjoKC1JlZFBvaW50TWFwGAEgAygLMiUucHJvdG9zLlJlZFBvaW50UHVzaC5SZWRQb2ludE1hcEVudHJ5GkgKEFJlZFBvaW50TWFwRW50cnkSCwoDa2V5GAEgASgFEiMKBXZhbHVlGAIgASgLMhQucHJvdG9zLlJlZFBvaW50TGlzdDoCOAEiQgoUQ2xlYXJSZWRQb2ludFJlcXVlc3QSKgoIQ2F0ZWdvcnkYASABKA4yGC5wcm90b3MuUmVkUG9pbnRDYXRlZ29yeSJDChVDbGVhclJlZFBvaW50UmVzcG9uc2USKgoIQ2F0ZWdvcnkYASABKA4yGC5wcm90b3MuUmVkUG9pbnRDYXRlZ29yeSIrChRSZWRQb2ludENoZWNrUmVxdWVzdBITCgtSZWRQb2ludFRhZxgBIAEoCSIsChVSZWRQb2ludENoZWNrUmVzcG9uc2USEwoLUmVkUG9pbnRUYWcYASABKAkiGAoWUmVkUG9pbnRNYXBJbmZvUmVxdWVzdCKUAQoXUmVkUG9pbnRNYXBJbmZvUmVzcG9uc2USRQoLUmVkUG9pbnRNYXAYASADKAsyMC5wcm90b3MuUmVkUG9pbnRNYXBJbmZvUmVzcG9uc2UuUmVkUG9pbnRNYXBFbnRyeRoyChBSZWRQb2ludE1hcEVudHJ5EgsKA2tleRgBIAEoCRINCgV2YWx1ZRgCIAEoBToCOAEiEgoQUmVkUG9pbnRNYWlsUHVzaCrAAQoQUmVkUG9pbnRDYXRlZ29yeRITCg9JbnZhbGlkUmVkUG9pbnQQABISCg5XZWFwb25SZWRQb2ludBABEhEKDUZyYW1lUmVkUG9pbnQQAhIPCgtNb2RSZWRQb2ludBADEhcKE1Jld2FyZENoZXN0UmVkUG9pbnQQBBIUChBOb29iQm9va1JlZFBvaW50EAUSFAoQSGFuZEJvb2tSZWRQb2ludBAGEhoKFlJvYWRTUmFua0JyZWFrUmVkUG9pbnQQB2IGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(new Type[1]
  {
    typeof (RedPointCategory)
  }, (Extension[]) null, new GeneratedClrTypeInfo[11]
  {
    new GeneratedClrTypeInfo(typeof (RedPointListRequest), (MessageParser) RedPointListRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RedPointList), (MessageParser) RedPointList.Parser, new string[1]
    {
      "ItemIDList"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RedPointListResponse), (MessageParser) RedPointListResponse.Parser, new string[1]
    {
      "RedPointMap"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (RedPointPush), (MessageParser) RedPointPush.Parser, new string[1]
    {
      "RedPointMap"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (ClearRedPointRequest), (MessageParser) ClearRedPointRequest.Parser, new string[1]
    {
      "Category"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ClearRedPointResponse), (MessageParser) ClearRedPointResponse.Parser, new string[1]
    {
      "Category"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RedPointCheckRequest), (MessageParser) RedPointCheckRequest.Parser, new string[1]
    {
      "RedPointTag"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RedPointCheckResponse), (MessageParser) RedPointCheckResponse.Parser, new string[1]
    {
      "RedPointTag"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RedPointMapInfoRequest), (MessageParser) RedPointMapInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RedPointMapInfoResponse), (MessageParser) RedPointMapInfoResponse.Parser, new string[1]
    {
      "RedPointMap"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (RedPointMailPush), (MessageParser) RedPointMailPush.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => RedPointReflection.descriptor;
}
