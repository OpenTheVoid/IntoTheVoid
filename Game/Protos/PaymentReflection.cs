// Decompiled with JetBrains decompiler
// Type: Protos.PaymentReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class PaymentReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"Cg1QYXltZW50LnByb3RvEgZwcm90b3MaCkdhbWUucHJvdG8iUwoUQ3JlYXRlUGF5bWVudFJlcXVlc3QSEgoKU2hvcEl0ZW1JRBgBIAEoBRInCgdDaGFubmVsGAIgASgOMhYucHJvdG9zLlBheW1lbnRDaGFubmVsIlcKGENyZWF0ZVBheW1lbnRUbXBSZXNwb25zZRISCgpTaG9wSXRlbUlEGAEgASgFEicKB0NoYW5uZWwYAiABKA4yFi5wcm90b3MuUGF5bWVudENoYW5uZWwihgEKFUNyZWF0ZVBheW1lbnRSZXNwb25zZRILCgNVUkwYASABKAkSEgoKT3V0T3JkZXJObxgCIAEoCRISCgpTaG9wSXRlbUlEGAMgASgFEicKB0NoYW5uZWwYBCABKA4yFi5wcm90b3MuUGF5bWVudENoYW5uZWwSDwoHRXh0SW5mbxgFIAEoCSK0AQoZUmVtb3RlUGF5bWVudENvbXBsZXRlUHVzaBInCgdDaGFubmVsGAEgASgOMhYucHJvdG9zLlBheW1lbnRDaGFubmVsEhIKCk91dE9yZGVyTm8YAiABKAkSCwoDVUlEGAMgASgJEhIKClNob3BJdGVtSUQYBCABKAUSGQoRUHVyY2hhc2VUaW1lc3RhbXAYBSABKAMSDQoFUHJpY2UYBiABKAMSDwoHRXh0SW5mbxgHIAEoCSKtAQoTUGF5bWVudENvbXBsZXRlUHVzaBISCgpPdXRPcmRlck5vGAEgASgJEhIKClNob3BJdGVtSUQYAiABKAUSJgoKVXBkYXRlSW5mbxgDIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvEiYKCFByb2R1Y3RzGAQgASgLMhQucHJvdG9zLlByb2R1Y3RzSW5mbxINCgVQcmljZRgFIAEoBRIPCgdFeHRJbmZvGAYgASgJIiwKGUFwcGxlUmVjZWlwdFZlcmlmeVJlcXVlc3QSDwoHUmVjZWlwdBgBIAEoCSJ+ChpBcHBsZVJlY2VpcHRWZXJpZnlSZXNwb25zZRISCgpPdXRPcmRlck5vGAEgASgJEhIKClNob3BJdGVtSUQYAiABKAUSJgoKVXBkYXRlSW5mbxgDIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvEhAKCFJlcGVhdGVkGAQgASgIIlsKGkh1YXdlaVBheW1lbnRWZXJpZnlSZXF1ZXN0EhkKEUluQXBwUHVyY2hhc2VEYXRhGAEgASgJEiIKGkluQXBwUHVyY2hhc2VEYXRhU2lnbmF0dXJlGAIgASgJIh0KG0h1YXdlaVBheW1lbnRWZXJpZnlSZXNwb25zZSJeChlIb25vclBheW1lbnRWZXJpZnlSZXF1ZXN0EhsKE1B1cmNoYXNlUHJvZHVjdEluZm8YASABKAkSJAocUHVyY2hhc2VQcm9kdWN0SW5mb1NpZ25hdHVyZRgCIAEoCSIcChpIb25vclBheW1lbnRWZXJpZnlSZXNwb25zZSI/ChhWaXZvUGF5bWVudFZlcmlmeVJlcXVlc3QSEgoKT3V0T3JkZXJObxgBIAEoCRIPCgdFeHRJbmZvGAIgASgJIkAKGVZpdm9QYXltZW50VmVyaWZ5UmVzcG9uc2USEgoKT3V0T3JkZXJObxgBIAEoCRIPCgdFeHRJbmZvGAIgASgJIkAKGVN0ZWFtUGF5bWVudFZlcmlmeVJlcXVlc3QSEgoKT3V0T3JkZXJObxgBIAEoCRIPCgdFeHRJbmZvGAIgASgJIkEKGlN0ZWFtUGF5bWVudFZlcmlmeVJlc3BvbnNlEhIKCk91dE9yZGVyTm8YASABKAkSDwoHRXh0SW5mbxgCIAEoCSJPCgxSZWNoYXJnZUluZm8SFAoMUmVhbFByb2dyZXNzGAEgASgFEhMKC01heFByb2dyZXNzGAIgASgFEhQKDFBpY2tlZFJld2FyZBgDIAMoBSIVChNSZWNoYXJnZUluZm9SZXF1ZXN0IkIKFFJlY2hhcmdlSW5mb1Jlc3BvbnNlEioKDFJlY2hhcmdlSW5mbxgBIAEoCzIULnByb3Rvcy5SZWNoYXJnZUluZm8iQAoSUmVjaGFyZ2VDaGFuZ2VQdXNoEioKDFJlY2hhcmdlSW5mbxgBIAEoCzIULnByb3Rvcy5SZWNoYXJnZUluZm8iLQoZUmVjaGFyZ2VSZXdhcmRQaWNrUmVxdWVzdBIQCghSZXdhcmRJRBgBIAEoBSKCAQoaUmVjaGFyZ2VSZXdhcmRQaWNrUmVzcG9uc2USEAoIUmV3YXJkSUQYASABKAUSKgoMUmVjaGFyZ2VJbmZvGAIgASgLMhQucHJvdG9zLlJlY2hhcmdlSW5mbxImCgpVcGRhdGVJbmZvGAMgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8qoQIKDlBheW1lbnRDaGFubmVsEhkKFUludmFsaWRQYXltZW50Q2hhbm5lbBAAEg0KCUFsaXBheUFwcBABEg0KCUFsaXBheVdlYhACEg0KCVdlY2hhdEFwcBADEg0KCVdlY2hhdFdlYhAEEgwKCEFwcGxlUGF5EAUSCgoGWGlhb21pEAYSCgoGSHVhd2VpEAcSCQoFSG9ub3IQCBIPCgtBbmRyb2lkNDM5ORAJEgoKBlBDNDM5ORAKEgoKBldlZ2FtZRALEggKBE9wcG8QDBIICgRWaXZvEA0SDQoJQWxpcGF5V2FwEA4SDwoLRmVpaHVvV1hwYXkQDxIQCgxGZWlodW9BbGlwYXkQEBINCglBbGlwYXlQcmUQERIJCgVTdGVhbRASYgZwcm90bzM="), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo(new Type[1]
  {
    typeof (PaymentChannel)
  }, (Extension[]) null, new GeneratedClrTypeInfo[21]
  {
    new GeneratedClrTypeInfo(typeof (CreatePaymentRequest), (MessageParser) CreatePaymentRequest.Parser, new string[2]
    {
      "ShopItemID",
      "Channel"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CreatePaymentTmpResponse), (MessageParser) CreatePaymentTmpResponse.Parser, new string[2]
    {
      "ShopItemID",
      "Channel"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CreatePaymentResponse), (MessageParser) CreatePaymentResponse.Parser, new string[5]
    {
      "URL",
      "OutOrderNo",
      "ShopItemID",
      "Channel",
      "ExtInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RemotePaymentCompletePush), (MessageParser) RemotePaymentCompletePush.Parser, new string[7]
    {
      "Channel",
      "OutOrderNo",
      "UID",
      "ShopItemID",
      "PurchaseTimestamp",
      "Price",
      "ExtInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PaymentCompletePush), (MessageParser) PaymentCompletePush.Parser, new string[6]
    {
      "OutOrderNo",
      "ShopItemID",
      "UpdateInfo",
      "Products",
      "Price",
      "ExtInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (AppleReceiptVerifyRequest), (MessageParser) AppleReceiptVerifyRequest.Parser, new string[1]
    {
      "Receipt"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (AppleReceiptVerifyResponse), (MessageParser) AppleReceiptVerifyResponse.Parser, new string[4]
    {
      "OutOrderNo",
      "ShopItemID",
      "UpdateInfo",
      "Repeated"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (HuaweiPaymentVerifyRequest), (MessageParser) HuaweiPaymentVerifyRequest.Parser, new string[2]
    {
      "InAppPurchaseData",
      "InAppPurchaseDataSignature"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (HuaweiPaymentVerifyResponse), (MessageParser) HuaweiPaymentVerifyResponse.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (HonorPaymentVerifyRequest), (MessageParser) HonorPaymentVerifyRequest.Parser, new string[2]
    {
      "PurchaseProductInfo",
      "PurchaseProductInfoSignature"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (HonorPaymentVerifyResponse), (MessageParser) HonorPaymentVerifyResponse.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (VivoPaymentVerifyRequest), (MessageParser) VivoPaymentVerifyRequest.Parser, new string[2]
    {
      "OutOrderNo",
      "ExtInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (VivoPaymentVerifyResponse), (MessageParser) VivoPaymentVerifyResponse.Parser, new string[2]
    {
      "OutOrderNo",
      "ExtInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SteamPaymentVerifyRequest), (MessageParser) SteamPaymentVerifyRequest.Parser, new string[2]
    {
      "OutOrderNo",
      "ExtInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SteamPaymentVerifyResponse), (MessageParser) SteamPaymentVerifyResponse.Parser, new string[2]
    {
      "OutOrderNo",
      "ExtInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RechargeInfo), (MessageParser) RechargeInfo.Parser, new string[3]
    {
      "RealProgress",
      "MaxProgress",
      "PickedReward"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RechargeInfoRequest), (MessageParser) RechargeInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RechargeInfoResponse), (MessageParser) RechargeInfoResponse.Parser, new string[1]
    {
      "RechargeInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RechargeChangePush), (MessageParser) RechargeChangePush.Parser, new string[1]
    {
      "RechargeInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RechargeRewardPickRequest), (MessageParser) RechargeRewardPickRequest.Parser, new string[1]
    {
      "RewardID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RechargeRewardPickResponse), (MessageParser) RechargeRewardPickResponse.Parser, new string[3]
    {
      "RewardID",
      "RechargeInfo",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => PaymentReflection.descriptor;
}
