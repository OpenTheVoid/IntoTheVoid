// Decompiled with JetBrains decompiler
// Type: Protos.LevelReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class LevelReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"CgtMZXZlbC5wcm90bxIGcHJvdG9zIjIKD1N0ZXBQdXNoUmVxdWVzdBIPCgdMZXZlbElEGAEgASgFEg4KBlN0ZXBJRBgCIAEoBSISChBTdGVwUHVzaFJlc3BvbnNlYgZwcm90bzM="), new FileDescriptor[0], new GeneratedClrTypeInfo((Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[2]
  {
    new GeneratedClrTypeInfo(typeof (StepPushRequest), (MessageParser) StepPushRequest.Parser, new string[2]
    {
      "LevelID",
      "StepID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (StepPushResponse), (MessageParser) StepPushResponse.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => LevelReflection.descriptor;
}
