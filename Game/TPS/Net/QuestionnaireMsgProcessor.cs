// Decompiled with JetBrains decompiler
// Type: TPS.Net.QuestionnaireMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class QuestionnaireMsgProcessor
{
  [ResMethod]
  private void QuestionnaireGetCompletedResponseCB(QuestionnaireGetCompletedResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.QuestionnaireGetCompletedResponse, (object) response);
  }

  [ResMethod]
  private void QuestionnaireSubmitResponseCB(QuestionnaireSubmitResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.QuestionnaireSubmitResponse, (object) response);
  }
}
