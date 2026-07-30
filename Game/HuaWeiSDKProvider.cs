// Decompiled with JetBrains decompiler
// Type: HuaWeiSDKProvider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using HuaWei.GameSDK;
using Protos;
using System;
using TPS.Net;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class HuaWeiSDKProvider : SDKBaseProvider
{
  public override void Init()
  {
    Singleton<HuaWeiSDKAndroid>.instance.Init();
    Singleton<HuaWeiSDKAndroid>.instance.OnInit((ISDKInitListener) new HuaWeiSDKProvider.MyInitCallback());
    Singleton<HuaWeiSDKAndroid>.instance.CheckUpdate((IUpdateListener) new HuaWeiSDKProvider.MyUpdateCallback());
  }

  public override void Login()
  {
    Singleton<HuaWeiSDKAndroid>.instance.SignIn((ILoginListener) new HuaWeiSDKProvider.MyLoginCallback());
  }

  public override bool HasPay() => true;

  public override void SdkPay(string Id, string outOrderNo, Action<bool, int> action)
  {
    Debug.Log((object) ("SdkPay:" + Id));
    Singleton<HuaWeiSDKAndroid>.instance.Buy(Id, nameof (Id), (IPurchaseListener) new HuaWeiSDKProvider.MyPayCallback((Action<bool, int>) ((success, code) =>
    {
      if (!success)
      {
        if (code == -1)
        {
          Debug.Log((object) "Product already owned");
          this.ObtainOwnedPurchases();
        }
        else if (code == HuaWeiContants.ORDER_PRODUCT_OWNED)
        {
          Debug.Log((object) "Product already owned");
          this.ObtainOwnedPurchases();
        }
      }
      Action<bool, int> action1 = action;
      if (action1 == null)
        return;
      action1(success, code);
    })));
  }

  public override void ObtainOwnedPurchases()
  {
    Debug.Log((object) "ObtainOwnedPurchases:");
    Singleton<HuaWeiSDKAndroid>.instance.ObtainOwnedPurchases((IPurchaseListener) new HuaWeiSDKProvider.MyPayCallback((Action<bool, int>) null));
  }

  private class MyInitCallback : ISDKInitListener
  {
    public void onExit()
    {
      Debug.Log((object) "OnExit");
      Application.Quit();
    }

    public void onSuccess() => Debug.Log((object) nameof (onSuccess));

    public void onFailure(int code, string message)
    {
      Debug.Log((object) $"onFailure:{code.ToString()}_{message}");
      if (code == HuaWeiContants.HMS_CORE_CANCEL_ERROR)
        Singleton<HuaWeiSDKAndroid>.instance.OnInit((ISDKInitListener) new HuaWeiSDKProvider.MyInitCallback());
      else
        Singleton<SDKManager>.instance.SDkInitError();
    }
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
    public void onSuccess(string authorizationCode)
    {
      Debug.Log((object) ("onSuccess:" + authorizationCode));
      GlobalEvent.DispatchEvent("SdkGetTokenEvent", (object) 7, (object) authorizationCode);
    }

    public void onFailure(int code, string message)
    {
      Debug.Log((object) $"onFailure{code.ToString()}_{message}");
      GlobalEvent.DispatchEvent("SdkCancelLoginEvent");
    }
  }

  private class MyPayCallback : IPurchaseListener
  {
    private Action<bool, int> action;

    public MyPayCallback(Action<bool, int> _action) => this.action = _action;

    public void onSuccess(string inAppPurchaseData, string inAppPurchaseDataSignature)
    {
      Debug.Log((object) $"onSuccess{inAppPurchaseData}_{inAppPurchaseDataSignature}");
      NetworkManager.SendProtoMessage((IMessage) new HuaweiPaymentVerifyRequest()
      {
        InAppPurchaseData = inAppPurchaseData,
        InAppPurchaseDataSignature = inAppPurchaseDataSignature
      });
      Action<bool, int> action = this.action;
      if (action == null)
        return;
      action(true, 0);
    }

    public void onCancel()
    {
      Debug.Log((object) nameof (onCancel));
      Action<bool, int> action = this.action;
      if (action == null)
        return;
      action(false, 1);
    }

    public void onFailure(int Code)
    {
      Debug.Log((object) (nameof (onFailure) + Code.ToString()));
      Action<bool, int> action = this.action;
      if (action == null)
        return;
      action(false, Code);
    }
  }
}
