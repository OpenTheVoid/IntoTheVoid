// Decompiled with JetBrains decompiler
// Type: TPS.Net.DecorateMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class DecorateMsgProcessor
{
  [ResMethod]
  private void GetDecorateInfoListResponseCB(GetDecorateInfoListResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetDecorateInfoListResponse, (object) response);
  }

  [ResMethod]
  private void ChangeDecorateResponseCB(ChangeDecorateResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ChangeDecorateResponse, (object) response);
  }
}
