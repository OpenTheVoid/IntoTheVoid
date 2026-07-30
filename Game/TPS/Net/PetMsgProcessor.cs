// Decompiled with JetBrains decompiler
// Type: TPS.Net.PetMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class PetMsgProcessor
{
  [ResMethod]
  private void PetIncubationResponseCB(PetIncubationResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.PetIncubationResponse, (object) response);
  }

  [ResMethod]
  private void PetIncubationAccelerateResponseCB(PetIncubationAccelerateResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.PetIncubationAccelerateResponse, (object) response);
  }

  [ResMethod]
  private void PetIncubationClaimResponseCB(PetIncubationClaimResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.PetIncubationClaimResponse, (object) response);
  }

  [ResMethod]
  private void PetTranscribeResponseCB(PetTranscribeResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.PetTranscribeResponse, (object) response);
  }

  [ResMethod]
  private void PetTranscribeAccelerateResponseCB(PetTranscribeAccelerateResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.PetTranscribeAccelerateResponse, (object) response);
  }

  [ResMethod]
  private void PetTranscribeClaimResponseCB(PetTranscribeClaimResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.PetTranscribeClaimResponse, (object) response);
  }

  [ResMethod]
  private void PetFreeResponseCB(PetFreeResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.PetFreeResponse, (object) response);
  }

  [ResMethod]
  private void PetIncubationTranscribeInfoResponseCB(PetIncubationTranscribeInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.PetIncubationTranscribeInfoResponse, (object) response);
  }

  [ResMethod]
  private void PetLockResponseCB(PetLockResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.PetLockResponse, (object) response);
  }

  [ResMethod]
  private void PetNameResponseCB(PetNameResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.PetNameResponse, (object) response);
  }
}
