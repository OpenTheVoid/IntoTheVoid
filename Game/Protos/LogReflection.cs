// Decompiled with JetBrains decompiler
// Type: Protos.LogReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class LogReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"CglMb2cucHJvdG8SBnByb3RvcyKxAQoQR2VuZXJpYzEwQXJnc0xvZxIQCghEYXRhVHlwZRgBIAEoBRIMCgRBcmcxGAIgASgJEgwKBEFyZzIYAyABKAkSDAoEQXJnMxgEIAEoCRIMCgRBcmc0GAUgASgJEgwKBEFyZzUYBiABKAkSDAoEQXJnNhgHIAEoCRIMCgRBcmc3GAggASgJEgwKBEFyZzgYCSABKAkSDAoEQXJnORgKIAEoCRINCgVBcmcxMBgLIAEoCSI3Cg5Mb2dQdXNoUmVxdWVzdBIlCgNMb2cYASADKAsyGC5wcm90b3MuR2VuZXJpYzEwQXJnc0xvZyIRCg9Mb2dQdXNoUmVzcG9uc2ViBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo((Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[3]
  {
    new GeneratedClrTypeInfo(typeof (Generic10ArgsLog), (MessageParser) Generic10ArgsLog.Parser, new string[11]
    {
      "DataType",
      "Arg1",
      "Arg2",
      "Arg3",
      "Arg4",
      "Arg5",
      "Arg6",
      "Arg7",
      "Arg8",
      "Arg9",
      "Arg10"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (LogPushRequest), (MessageParser) LogPushRequest.Parser, new string[1]
    {
      "Log"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (LogPushResponse), (MessageParser) LogPushResponse.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => LogReflection.descriptor;
}
