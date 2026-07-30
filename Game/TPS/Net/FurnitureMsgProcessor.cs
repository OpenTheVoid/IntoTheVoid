// Decompiled with JetBrains decompiler
// Type: TPS.Net.FurnitureMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class FurnitureMsgProcessor
{
  [ResMethod]
  private void GetFurnitureListResponseCB(GetFurnitureListResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetFurnitureListResponse, (object) response);
  }

  [ResMethod]
  private void PlacementOfFurnitureResponseCB(PlacementOfFurnitureResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.PlacementOfFurnitureResponse, (object) response);
  }

  [ResMethod]
  private void PutAwayTheFurnitureResponseCB(PutAwayTheFurnitureResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.PutAwayTheFurnitureResponse, (object) response);
  }
}
