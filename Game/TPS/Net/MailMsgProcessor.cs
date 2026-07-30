// Decompiled with JetBrains decompiler
// Type: TPS.Net.MailMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class MailMsgProcessor
{
  [ResMethod]
  private void MailFetchResponseCB(MailFetchResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.MailFetchResponse, (object) response);
  }

  [ResMethod]
  private void MailReadResponseCB(MailReadResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.MailReadResponse, (object) response);
  }

  [ResMethod]
  private void MailReceiveResponseCB(MailReceiveResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.MailReceiveResponse, (object) response);
  }

  [ResMethod]
  private void MailDeleteResponseCB(MailDeleteResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.MailDeleteResponse, (object) response);
  }
}
