// Decompiled with JetBrains decompiler
// Type: TPS.Net.ExplorationMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class ExplorationMsgProcessor
{
  [ResMethod]
  private void CityExplorationInfoResponseCB(CityExplorationInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CityExplorationInfoResponse, (object) response);
  }

  [ResMethod]
  private void ExplorationAreaRewardResponseCB(ExplorationAreaRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ExplorationAreaRewardResponse, (object) response);
  }

  [ResMethod]
  private void ExplorationCityRewardResponseCB(ExplorationCityRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ExplorationCityRewardResponse, (object) response);
  }
}
