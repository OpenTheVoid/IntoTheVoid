// Decompiled with JetBrains decompiler
// Type: Protos.GlobalReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class GlobalReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"CgxHbG9iYWwucHJvdG8SBnByb3RvcyIoChlSZW1vdGVTZXNzaW9uQ2xvc2VSZXF1ZXN0EgsKA1VJRBgBIAEoCSJaChVSZW1vdGVTZW5kUHVzaFJlcXVlc3QSEQoJR3JvdXBOYW1lGAEgASgJEhEKCVRhcmdldElEcxgCIAMoCRINCgVSb3V0ZRgDIAEoCRIMCgREYXRhGAQgASgMIikKF1JlbW90ZVJlbW92ZVJvb21SZXF1ZXN0Eg4KBlJvb21JRBgBIAEoCSIrCg5SZW1vdGVSZXNwb25zZRIMCgRDb2RlGAEgASgFEgsKA01zZxgCIAEoCSIlChdSZW1vdGVTZXJ2ZXJJbmZvUmVxdWVzdBIKCgJJRBgBIAEoCSJ1ChhSZW1vdGVTZXJ2ZXJJbmZvUmVzcG9uc2USCgoCSUQYASABKAkSCgoCSVAYAiABKAkSEAoISG9zdG5hbWUYAyABKAkSGgoST25saW5lUGxheWVyTnVtYmVyGAQgASgFEhMKC0dhbWVWZXJzaW9uGAUgASgJIjwKGlJlbW90ZVNlcnZlckNvbnRyb2xSZXF1ZXN0Eg4KBkFjdGlvbhgBIAEoBRIOCgZQYXJhbXMYAiABKAkiJgoRVGltZXN0YW1wU3luY1B1c2gSEQoJVGltZXN0YW1wGAEgASgDYgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo((Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[8]
  {
    new GeneratedClrTypeInfo(typeof (RemoteSessionCloseRequest), (MessageParser) RemoteSessionCloseRequest.Parser, new string[1]
    {
      "UID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RemoteSendPushRequest), (MessageParser) RemoteSendPushRequest.Parser, new string[4]
    {
      "GroupName",
      "TargetIDs",
      "Route",
      "Data"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RemoteRemoveRoomRequest), (MessageParser) RemoteRemoveRoomRequest.Parser, new string[1]
    {
      "RoomID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RemoteResponse), (MessageParser) RemoteResponse.Parser, new string[2]
    {
      "Code",
      "Msg"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RemoteServerInfoRequest), (MessageParser) RemoteServerInfoRequest.Parser, new string[1]
    {
      "ID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RemoteServerInfoResponse), (MessageParser) RemoteServerInfoResponse.Parser, new string[5]
    {
      "ID",
      "IP",
      "Hostname",
      "OnlinePlayerNumber",
      "GameVersion"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RemoteServerControlRequest), (MessageParser) RemoteServerControlRequest.Parser, new string[2]
    {
      "Action",
      "Params"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (TimestampSyncPush), (MessageParser) TimestampSyncPush.Parser, new string[1]
    {
      "Timestamp"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => GlobalReflection.descriptor;
}
