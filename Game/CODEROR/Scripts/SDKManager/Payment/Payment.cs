// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.SDKManager.Payment.Payment
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace CODEROR.Scripts.SDKManager.Payment;

public abstract class Payment
{
  public string CallBackObjectName = "";
  public string CallBackObjectFunction = "";

  public abstract void Init();

  public abstract void SetCallBack(string callBackObjectName, string callBackObjectFunction);

  public abstract void BuyProduct(string data, PaymentChannelType channelType);

  public virtual bool IsAlipayInstalled() => true;

  public virtual bool IsWeChatInstalled() => true;

  public enum PayResult
  {
    Succeed,
    Fail,
    Cancel,
    Unkown,
  }
}
