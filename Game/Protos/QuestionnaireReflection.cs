// Decompiled with JetBrains decompiler
// Type: Protos.QuestionnaireReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class QuestionnaireReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"ChNRdWVzdGlvbm5haXJlLnByb3RvEgZwcm90b3MaCkdhbWUucHJvdG8iIgogUXVlc3Rpb25uYWlyZUdldENvbXBsZXRlZFJlcXVlc3QiPQohUXVlc3Rpb25uYWlyZUdldENvbXBsZXRlZFJlc3BvbnNlEhgKEFF1ZXN0aW9ubmFpcmVJRHMYASADKAUiXwoIUXVlc3Rpb24SEgoKUXVlc3Rpb25JRBgBIAEoBRIUCgxTaW5nbGVBbnN3ZXIYAiABKAUSFAoMTXVsdGlBbnN3ZXJzGAMgAygFEhMKC0lucHV0QW5zd2VyGAQgASgJIloKGlF1ZXN0aW9ubmFpcmVTdWJtaXRSZXF1ZXN0EhcKD1F1ZXN0aW9ubmFpcmVJRBgBIAEoBRIjCglRdWVzdGlvbnMYAiADKAsyEC5wcm90b3MuUXVlc3Rpb24iXgobUXVlc3Rpb25uYWlyZVN1Ym1pdFJlc3BvbnNlEhcKD1F1ZXN0aW9ubmFpcmVJRBgBIAEoBRImCgpVcGRhdGVJbmZvGAIgASgLMhIucHJvdG9zLlVwZGF0ZUluZm9iBnByb3RvMw=="), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo((Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[5]
  {
    new GeneratedClrTypeInfo(typeof (QuestionnaireGetCompletedRequest), (MessageParser) QuestionnaireGetCompletedRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (QuestionnaireGetCompletedResponse), (MessageParser) QuestionnaireGetCompletedResponse.Parser, new string[1]
    {
      "QuestionnaireIDs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (Question), (MessageParser) Question.Parser, new string[4]
    {
      "QuestionID",
      "SingleAnswer",
      "MultiAnswers",
      "InputAnswer"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (QuestionnaireSubmitRequest), (MessageParser) QuestionnaireSubmitRequest.Parser, new string[2]
    {
      "QuestionnaireID",
      "Questions"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (QuestionnaireSubmitResponse), (MessageParser) QuestionnaireSubmitResponse.Parser, new string[2]
    {
      "QuestionnaireID",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => QuestionnaireReflection.descriptor;
}
