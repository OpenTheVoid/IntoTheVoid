// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.SDKManager.Payment.AndroidPay
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.SDKManager.Payment;

public class AndroidPay : CODEROR.Scripts.SDKManager.Payment.Payment
{
  private AndroidJavaClass _androidJavaClass;
  private AndroidJavaObject _androidJavaObject;
  private AndroidJavaClass _androidPayManager;
  private AndroidJavaClass _androidDeviceInfoManager;

  public override void SetCallBack(string callBackObjectName, string callBackObjectFunction)
  {
    this.CallBackObjectFunction = callBackObjectFunction;
    this.CallBackObjectName = callBackObjectName;
  }

  public override void Init()
  {
  }

  public override void BuyProduct(string data, PaymentChannelType channelType)
  {
  }

  public override bool IsAlipayInstalled()
  {
    if (this._androidDeviceInfoManager == null)
      return true;
    return this._androidDeviceInfoManager.CallStatic<bool>("isAlipayInstalled", new object[1]
    {
      (object) this._androidJavaObject
    });
  }

  public override bool IsWeChatInstalled() => true;
}
