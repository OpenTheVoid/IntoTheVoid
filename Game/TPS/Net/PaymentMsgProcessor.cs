// Decompiled with JetBrains decompiler
// Type: TPS.Net.PaymentMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class PaymentMsgProcessor
{
  [ResMethod]
  private void CreatePaymentResponseCB(CreatePaymentResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CreatePaymentResponse, (object) response);
  }

  [ResMethod]
  private void CreatePaymentTmpResponseCB(CreatePaymentTmpResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CreatePaymentTmpResponse, (object) response);
  }

  [ResMethod]
  private void VivoPaymentVerifyResponseCB(VivoPaymentVerifyResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.VivoPaymentVerifyResponse, (object) response);
  }

  [ResMethod]
  private void PaymentCompletePushCB(PaymentCompletePush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.PaymentCompletePush, (object) response);
  }

  [ResMethod]
  private void AppleReceiptVerifyResponseCB(AppleReceiptVerifyResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.AppleReceiptVerifyResponse, (object) response);
  }

  [ResMethod]
  private void GetRechargeInfoResponseCB(RechargeInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.RechargeInfoResponse, (object) response);
  }

  [ResMethod]
  private void RechargeChangePushCB(RechargeChangePush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.RechargeChangePush, (object) response);
  }

  [ResMethod]
  private void RechargeRewardPickResponseCB(RechargeRewardPickResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.RechargeRewardPickResponse, (object) response);
  }
}
