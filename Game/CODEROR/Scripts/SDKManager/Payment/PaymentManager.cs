// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.SDKManager.Payment.PaymentManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using AOTSDKManager;
using TPS.RunTime;

#nullable disable
namespace CODEROR.Scripts.SDKManager.Payment;

public class PaymentManager : Singleton<PaymentManager>
{
  public CODEROR.Scripts.SDKManager.Payment.Payment payment;
  public static bool IsPaying;
  public PaymentChannelType PayChannelType;

  public void InitPaySDK()
  {
    this.payment = (CODEROR.Scripts.SDKManager.Payment.Payment) new PCPay();
    this.payment.Init();
  }

  public void BuyProduct(string data, PaymentChannelType channelType)
  {
    if (this.payment == null)
      return;
    this.PayChannelType = channelType;
    this.payment.BuyProduct(data, channelType);
  }

  public void IOSRegisterReceiptCallback(IOSPurchaseResultCallback callback)
  {
  }

  public void FinishIOSPay(string transactionId)
  {
  }

  public void RemoveIOSRegisterReceiptCallback()
  {
  }

  public void SetAndroidCallBack(string callBackObjectName, string callBackObjectFunction)
  {
  }

  public bool IsAlipayInstalled() => this.payment == null || this.payment.IsAlipayInstalled();

  public bool IsWeChatInstalled() => this.payment == null || this.payment.IsWeChatInstalled();
}
