// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.SDKManager.Payment.PaymentInit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.SDKManager.Payment;

public class PaymentInit : MonoBehaviour
{
  public void Init() => Singleton<PaymentManager>.instance.InitPaySDK();

  public void PaymentResultCallback(string result)
  {
    if (Singleton<PaymentManager>.instance.PayChannelType == PaymentChannelType.AliPay)
    {
      this.ALiPayResult(result);
    }
    else
    {
      if (Singleton<PaymentManager>.instance.PayChannelType != PaymentChannelType.WechatPay)
        return;
      this.WeChatPayResult(result);
    }
  }

  public void ALiPayResult(string result) => PaymentManager.IsPaying = false;

  public void WeChatPayResult(string result)
  {
    PaymentManager.IsPaying = false;
    switch (int.Parse(result))
    {
    }
  }
}
