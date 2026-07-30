// Decompiled with JetBrains decompiler
// Type: TPS.Net.GlobalMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class GlobalMsgProcessor
{
  [ResMethod]
  [NotReflect]
  private void TimestampSyncPushCB(TimestampSyncPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.TimestampSyncPush, (object) response);
  }
}
