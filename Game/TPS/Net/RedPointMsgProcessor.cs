// Decompiled with JetBrains decompiler
// Type: TPS.Net.RedPointMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class RedPointMsgProcessor
{
  [ResMethod]
  private void RedPointListResponseCB(RedPointListResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.RedPointListResponse, (object) response);
  }

  [ResMethod]
  private void RedPointPushCB(RedPointPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.RedPointPush, (object) response);
  }

  [ResMethod]
  private void ClearRedPointResponseCB(ClearRedPointResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ClearRedPointResponse, (object) response);
  }

  [ResMethod]
  private void RedPointCheckResponseCB(RedPointCheckResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.RedPointCheckResponse, (object) response);
  }

  [ResMethod]
  private void RedPointMapInfoResponseCB(RedPointMapInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.RedPointMapInfoResponse, (object) response);
  }

  [ResMethod]
  private void RedPointMailPushCB(RedPointMailPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.RedPointMailPush, (object) response);
  }
}
