// Decompiled with JetBrains decompiler
// Type: HonorSDKProvider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Honor.GameSDK;
using Protos;
using System;
using TPS.Net;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class HonorSDKProvider : SDKBaseProvider
{
  public override void Init()
  {
    Singleton<HonorSDKAndroid>.instance.Init();
    Singleton<HonorSDKAndroid>.instance.CheckUpdate((IUpdateListener) new HonorSDKProvider.MyUpdateCallback());
    Singleton<HonorSDKAndroid>.instance.OnInit();
  }

  public override void ClickReturn() => Singleton<HonorSDKAndroid>.instance.Exit();

  public override void OnApplicationQuit()
  {
  }

  public override void Login()
  {
    Singleton<HonorSDKAndroid>.instance.SignIn((ILoginListener) new HonorSDKProvider.MyLoginCallback());
  }

  public override bool HasQuit() => true;

  public override void Quit() => Singleton<HonorSDKAndroid>.instance.Exit();

  public override bool HasPay() => true;

  public override void SdkPay(string Id, string outOrderNo, Action<bool, int> action)
  {
    Singleton<HonorSDKAndroid>.instance.Buy(Id, nameof (Id), (IPurchaseListener) new HonorSDKProvider.MyPayCallback((Action<bool, int>) ((success, code) =>
    {
      if (!success && code == 10406)
      {
        Debug.Log((object) "Product already owned");
        this.ObtainOwnedPurchases();
      }
      Action<bool, int> action1 = action;
      if (action1 == null)
        return;
      action1(success, code);
    })));
  }

  public override void ObtainOwnedPurchases()
  {
    Debug.Log((object) "Honor ObtainOwnedPurchases:");
    Singleton<HonorSDKAndroid>.instance.ObtainOwnedPurchases((IPurchaseListener) new HonorSDKProvider.MyPayCallback((Action<bool, int>) null));
  }

  public void ConsumePurchase(string PurchaseToken)
  {
    Singleton<HonorSDKAndroid>.instance.ConsumePurchase(PurchaseToken);
  }

  public void ReportUserInfo(string userInfo)
  {
    Singleton<HonorSDKAndroid>.instance.ReportUserGameInfoData(userInfo, (IReportUserInfoListener) new HonorSDKProvider.MyReportUserInfoCallback());
  }

  private class MyUpdateCallback : IUpdateListener
  {
    public void onExit()
    {
      Debug.Log((object) "OnExit");
      Application.Quit();
    }
  }

  private class MyLoginCallback : ILoginListener
  {
    public void onSuccess(string info)
    {
      Debug.Log((object) (nameof (onSuccess) + info));
      try
      {
        GlobalEvent.DispatchEvent("SdkGetTokenEvent", (object) 10, (object) HonorAccountInfo.FromJson(info).token);
      }
      catch (Exception ex)
      {
        GlobalEvent.DispatchEvent("SdkCancelLoginEvent");
        Debug.LogError((object) ("处理登录成功回调时发生错误: " + ex.Message));
      }
    }

    public void onFailure(int code, string message)
    {
      GlobalEvent.DispatchEvent("SdkCancelLoginEvent");
      Debug.Log((object) $"onFailure{code.ToString()}_{message}");
    }
  }

  public class MyPayCallback : IPurchaseListener
  {
    private Action<bool, int> action;
    public string token = "";

    public MyPayCallback(Action<bool, int> _action) => this.action = _action;

    public void onSuccess(
      string purchaseToken,
      string inAppPurchaseDataSignature,
      string inAppPurchaseData)
    {
      Debug.Log((object) $"onSuccess inAppPurchaseDataSignature： {inAppPurchaseDataSignature} inAppPurchaseData{inAppPurchaseData}");
      NetworkManager.SendProtoMessage((IMessage) new HonorPaymentVerifyRequest()
      {
        PurchaseProductInfo = inAppPurchaseData,
        PurchaseProductInfoSignature = inAppPurchaseDataSignature
      });
      Action<bool, int> action = this.action;
      if (action != null)
        action(true, 0);
      this.token = purchaseToken;
    }

    public void onCancel()
    {
      Action<bool, int> action = this.action;
      if (action != null)
        action(false, 1);
      Debug.Log((object) nameof (onCancel));
    }

    public void onFailure(int Code)
    {
      Action<bool, int> action = this.action;
      if (action != null)
        action(false, Code);
      Debug.Log((object) (nameof (onFailure) + Code.ToString()));
    }
  }

  private class MyReportUserInfoCallback : IReportUserInfoListener
  {
    public void onSuccess(string message) => Debug.Log((object) (nameof (onSuccess) + message));

    public void onFailure(int code, string message)
    {
      Debug.Log((object) $"onFailure{code.ToString()}_{message}");
    }
  }
}
