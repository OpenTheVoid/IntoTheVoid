// Decompiled with JetBrains decompiler
// Type: TPS.Net.ChatMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class ChatMsgProcessor
{
  [ResMethod]
  private void SendMessageResponseCB(SendMessageResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SendMessageResponse, (object) response);
  }

  [ResMethod]
  private void MessagePushResponseCB(MessagePushResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.MessagePushResponse, (object) response);
  }

  [ResMethod]
  private void GetHistoryMessageResponseCB(GetHistoryMessageResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetHistoryMessageResponse, (object) response);
  }

  [ResMethod]
  private void GetRecentChatPlayerResponseCB(GetRecentChatPlayerResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetRecentChatPlayerResponse, (object) response);
  }

  [ResMethod]
  private void ReportMessageResponseCB(ReportMessageResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ReportMessageResponse, (object) response);
  }

  [ResMethod]
  private void DeleteRecentChatPlayerResponseCB(DeleteRecentChatPlayerResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.DeleteRecentChatPlayerResponse, (object) response);
  }

  [ResMethod]
  private void ReportResponseCB(ReportResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ReportResponse, (object) response);
  }

  [ResMethod]
  private void GetChatExpressionFavoriteResponseCB(GetChatExpressionFavoriteResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetChatExpressionFavoriteResponse, (object) response);
  }

  [ResMethod]
  private void SetChatExpressionFavoriteResponseCB(SetChatExpressionFavoriteResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SetChatExpressionFavoriteResponse, (object) response);
  }
}
