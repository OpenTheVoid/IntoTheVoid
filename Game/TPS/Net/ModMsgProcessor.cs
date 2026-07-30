// Decompiled with JetBrains decompiler
// Type: TPS.Net.ModMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class ModMsgProcessor
{
  [ResMethod]
  private void ModLvUpResponseCB(ModLvUpResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ModLvUpResponse, (object) response);
  }

  [ResMethod]
  private void ModUnloadResponseCB(ModUnloadResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ModUnloadResponse, (object) response);
  }

  [ResMethod]
  private void ModAllUnloadResponseCB(ModAllUnloadResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ModAllUnloadResponse, (object) response);
  }

  [ResMethod]
  private void ModChangeResponseCB(ModChangeResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ModChangeResponse, (object) response);
  }

  [ResMethod]
  private void ModRevealResponseCB(ModRevealResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ModRevealResponse, (object) response);
  }

  [ResMethod]
  private void ModRecastResponseCB(ModRecastResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ModRecastResponse, (object) response);
  }

  [ResMethod]
  private void ModCastResponseCB(ModCastResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ModCastResponse, (object) response);
  }

  [ResMethod]
  private void PolarizationResponseCB(PolarizationResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.PolarizationResponse, (object) response);
  }

  [ResMethod]
  private void ModSetLoadMapResponseCB(ModSetLoadMapResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ModSetLoadMapResponse, (object) response);
  }

  [ResMethod]
  private void ModFullRankWithCoreResponseCB(ModFullRankWithCoreResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ModFullRankWithCoreResponse, (object) response);
  }

  [ResMethod]
  private void SwitchModCarrierResponseCB(SwitchModCarrierResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SwitchModCarrierResponse, (object) response);
  }

  [ResMethod]
  private void ChangeCarrierNameResponseCB(ChangeCarrierNameResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ChangeCarrierNameResponse, (object) response);
  }

  [ResMethod]
  private void NormalModTransformResponseCB(NormalModTransformResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.NormalModTransformResponse, (object) response);
  }

  [ResMethod]
  private void RivenModTransformResponseCB(RivenModTransformResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.RivenModTransformResponse, (object) response);
  }
}
