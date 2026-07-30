// Decompiled with JetBrains decompiler
// Type: Protos.DecorateReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class DecorateReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"Cg5EZWNvcmF0ZS5wcm90bxIGcHJvdG9zGgpHYW1lLnByb3RvIjoKDERlY29yYXRlSW5mbxILCgNVSUQYASABKAkSCgoCSWQYAiABKAUSEQoJQmVsb25nVGFnGAMgASgFIikKGkdldERlY29yYXRlSW5mb0xpc3RSZXF1ZXN0EgsKA1VJRBgBIAEoCSJNChtHZXREZWNvcmF0ZUluZm9MaXN0UmVzcG9uc2USLgoQRGVjb3JhdGVJbmZvTGlzdBgBIAMoCzIULnByb3Rvcy5EZWNvcmF0ZUluZm8iNgoVQ2hhbmdlRGVjb3JhdGVSZXF1ZXN0EgoKAklkGAEgASgFEhEKCUJlbG9uZ1RhZxgCIAEoBSJkChZDaGFuZ2VEZWNvcmF0ZVJlc3BvbnNlEiIKBEluZm8YASABKAsyFC5wcm90b3MuRGVjb3JhdGVJbmZvEiYKClVwZGF0ZUluZm8YAiABKAsyEi5wcm90b3MuVXBkYXRlSW5mb2IGcHJvdG8z"), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo((Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[5]
  {
    new GeneratedClrTypeInfo(typeof (DecorateInfo), (MessageParser) DecorateInfo.Parser, new string[3]
    {
      "UID",
      "Id",
      "BelongTag"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetDecorateInfoListRequest), (MessageParser) GetDecorateInfoListRequest.Parser, new string[1]
    {
      "UID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetDecorateInfoListResponse), (MessageParser) GetDecorateInfoListResponse.Parser, new string[1]
    {
      "DecorateInfoList"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ChangeDecorateRequest), (MessageParser) ChangeDecorateRequest.Parser, new string[2]
    {
      "Id",
      "BelongTag"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ChangeDecorateResponse), (MessageParser) ChangeDecorateResponse.Parser, new string[2]
    {
      "Info",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => DecorateReflection.descriptor;
}
