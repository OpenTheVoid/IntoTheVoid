// Decompiled with JetBrains decompiler
// Type: Protos.FurnitureReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class FurnitureReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"Cg9GdXJuaXR1cmUucHJvdG8SBnByb3RvcxoKR2FtZS5wcm90byKeAQoNRnVybml0dXJlSXRlbRILCgNVSUQYASABKAkSDQoFU2VxSUQYAiABKAMSEwoLRnVybml0dXJlSUQYAyABKAUSGQoDUG9zGAQgASgLMgwucHJvdG9zLlZlYzMSGQoDUm90GAUgASgLMgwucHJvdG9zLlZlYzMSDQoFUGFyYW0YBiABKAMSFwoPRnVybml0dXJlUHJvcElkGAcgASgFIicKBFZlYzMSCQoBeBgBIAEoAhIJCgF5GAIgASgCEgkKAXoYAyABKAIiNAoXR2V0RnVybml0dXJlTGlzdFJlcXVlc3QSDAoEVHlwZRgBIAEoBRILCgNVSUQYAiABKAkiTAoYR2V0RnVybml0dXJlTGlzdFJlc3BvbnNlEjAKEUZ1cm5pdHVyZUl0ZW1MaXN0GAEgAygLMhUucHJvdG9zLkZ1cm5pdHVyZUl0ZW0iVQobUGxhY2VtZW50T2ZGdXJuaXR1cmVSZXF1ZXN0EgwKBFR5cGUYASABKAUSKAoJRnVybml0dXJlGAIgASgLMhUucHJvdG9zLkZ1cm5pdHVyZUl0ZW0iawocUGxhY2VtZW50T2ZGdXJuaXR1cmVSZXNwb25zZRImCgpVcGRhdGVJbmZvGAEgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8SIwoESXRlbRgCIAEoCzIVLnByb3Rvcy5GdXJuaXR1cmVJdGVtIjkKGlB1dEF3YXlUaGVGdXJuaXR1cmVSZXF1ZXN0EgwKBFR5cGUYASABKAUSDQoFU2VxSUQYAiABKAMiRQobUHV0QXdheVRoZUZ1cm5pdHVyZVJlc3BvbnNlEiYKClVwZGF0ZUluZm8YASABKAsyEi5wcm90b3MuVXBkYXRlSW5mb2IGcHJvdG8z"), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo((Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[8]
  {
    new GeneratedClrTypeInfo(typeof (FurnitureItem), (MessageParser) FurnitureItem.Parser, new string[7]
    {
      "UID",
      "SeqID",
      "FurnitureID",
      "Pos",
      "Rot",
      "Param",
      "FurniturePropId"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (Vec3), (MessageParser) Vec3.Parser, new string[3]
    {
      "X",
      "Y",
      "Z"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetFurnitureListRequest), (MessageParser) GetFurnitureListRequest.Parser, new string[2]
    {
      "Type",
      "UID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetFurnitureListResponse), (MessageParser) GetFurnitureListResponse.Parser, new string[1]
    {
      "FurnitureItemList"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PlacementOfFurnitureRequest), (MessageParser) PlacementOfFurnitureRequest.Parser, new string[2]
    {
      "Type",
      "Furniture"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PlacementOfFurnitureResponse), (MessageParser) PlacementOfFurnitureResponse.Parser, new string[2]
    {
      "UpdateInfo",
      "Item"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PutAwayTheFurnitureRequest), (MessageParser) PutAwayTheFurnitureRequest.Parser, new string[2]
    {
      "Type",
      "SeqID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PutAwayTheFurnitureResponse), (MessageParser) PutAwayTheFurnitureResponse.Parser, new string[1]
    {
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => FurnitureReflection.descriptor;
}
