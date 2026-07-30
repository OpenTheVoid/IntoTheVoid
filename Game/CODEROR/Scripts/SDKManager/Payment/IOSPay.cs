// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.SDKManager.Payment.IOSPay
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using AOTSDKManager;
using System;
using TPS.RunTime;

#nullable disable
namespace CODEROR.Scripts.SDKManager.Payment;

public class IOSPay : CODEROR.Scripts.SDKManager.Payment.Payment
{
  public int Uid;

  public override void Init()
  {
  }

  public override void SetCallBack(string callBackObjectName, string callBackObjectFunction)
  {
    throw new NotImplementedException();
  }

  public void RegisterReceiptCallback(IOSPurchaseResultCallback callback)
  {
    AOTSDKManager.SDKManager.RegisterReceiptCallback(callback);
  }

  public void RemoveRegisterReceiptCallback() => AOTSDKManager.SDKManager.RemoveRegisterReceiptCallback();

  public override void BuyProduct(string productId, PaymentChannelType channelType)
  {
    if (string.IsNullOrEmpty(productId))
      return;
    string uid = Singleton<CharacterManager>.instance.accountData.uid;
  }

  public delegate void PurchaseSuccessCallback(string receiptBase64);

  public delegate void PurchaseFailureCallback(int errorCode, string errorMessage);
}
