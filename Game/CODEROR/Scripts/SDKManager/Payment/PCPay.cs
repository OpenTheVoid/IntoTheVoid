// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.SDKManager.Payment.PCPay
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.SDKManager.Payment;

public class PCPay : CODEROR.Scripts.SDKManager.Payment.Payment
{
  public override void Init() => Debug.Log((object) "Init PCPay");

  public override void SetCallBack(string callBackObjectName, string callBackObjectFunction)
  {
  }

  public override void BuyProduct(string data, PaymentChannelType channelType)
  {
  }
}
