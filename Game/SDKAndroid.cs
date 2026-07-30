// Decompiled with JetBrains decompiler
// Type: SDKAndroid
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using UniRx;
using UnityEngine;
using Xiaomi.GameSDK;

#nullable disable
public class SDKAndroid : Singleton<SDKAndroid>
{
  private AndroidJavaObject activity;
  private AndroidJavaObject sdk;

  public new void Init()
  {
    AndroidJavaClass androidJavaClass1 = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
    Debug.Log((object) ("unityPlayerClass : " + androidJavaClass1?.ToString()));
    this.activity = androidJavaClass1.GetStatic<AndroidJavaObject>("currentActivity");
    Debug.Log((object) ("activity : " + this.activity?.ToString()));
    AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.xiaomi.gamecenter.sdk.MiCommplatform");
    Debug.Log((object) ("sdkClass : " + androidJavaClass2?.ToString()));
    this.sdk = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", Array.Empty<object>());
    Debug.Log((object) ("sdk : " + this.sdk?.ToString()));
  }

  public void OnUserAgreed()
  {
    this.sdk.Call("onUserAgreed", new object[1]
    {
      (object) this.activity
    });
  }

  public void OnStartLogin(IMiSDKLoginCallback callback)
  {
    this.sdk.Call("miLogin", new object[2]
    {
      (object) this.activity,
      (object) new SDKAndroid.SDKLoginCallback(callback)
    });
  }

  public void OnProduceCodePay(
    string productCode,
    int count,
    string cpOrderId,
    string cpUserInfo,
    IMiSDKPayCallback callback)
  {
    this.sdk.Call<int>("miUniPay", new object[3]
    {
      (object) this.activity,
      (object) this.createProductCodeBuyInfo(productCode, count, cpOrderId, cpUserInfo),
      (object) new SDKAndroid.SDKPayCallback(callback)
    });
  }

  public void OnAmountPay(
    int amount,
    string cpOrderId,
    string cpUserInfo,
    IMiSDKPayCallback callback)
  {
    this.sdk.Call<int>("miUniPay", new object[3]
    {
      (object) this.activity,
      (object) this.createAmountBuyInfo(amount, cpOrderId, cpUserInfo),
      (object) new SDKAndroid.SDKPayCallback(callback)
    });
  }

  public void OnReportOrder(string cpOrderId, bool isDelivery, string errMsg = null)
  {
    this.sdk.Call("miReportOrder", new object[1]
    {
      (object) this.createMiReportOrder(cpOrderId, isDelivery, errMsg)
    });
  }

  public void OnAppExit(IMiSDKExitCallback callback)
  {
    this.sdk.Call("miAppExit", new object[2]
    {
      (object) this.activity,
      (object) new SDKAndroid.SDKExitCallback(callback)
    });
  }

  public AndroidJavaObject createProductCodeBuyInfo(
    string productCode,
    int count,
    string cpOrderId,
    string cpUserInfo)
  {
    AndroidJavaObject productCodeBuyInfo = new AndroidJavaObject("com.xiaomi.gamecenter.sdk.entry.MiBuyInfo", Array.Empty<object>());
    productCodeBuyInfo.Call("setProductCode", new object[1]
    {
      (object) productCode
    });
    productCodeBuyInfo.Call("setCount", new object[1]
    {
      (object) count
    });
    productCodeBuyInfo.Call("setCpOrderId", new object[1]
    {
      (object) cpOrderId
    });
    productCodeBuyInfo.Call("setCpUserInfo", new object[1]
    {
      (object) cpUserInfo
    });
    return productCodeBuyInfo;
  }

  public AndroidJavaObject createAmountBuyInfo(int amount, string cpOrderId, string cpUserInfo)
  {
    AndroidJavaObject amountBuyInfo = new AndroidJavaObject("com.xiaomi.gamecenter.sdk.entry.MiBuyInfo", Array.Empty<object>());
    amountBuyInfo.Call("setAmount", new object[1]
    {
      (object) amount
    });
    amountBuyInfo.Call("setCpOrderId", new object[1]
    {
      (object) cpOrderId
    });
    amountBuyInfo.Call("setCpUserInfo", new object[1]
    {
      (object) cpUserInfo
    });
    return amountBuyInfo;
  }

  public AndroidJavaObject createMiReportOrder(string cpOrderId, bool isDelivery, string errMsg)
  {
    AndroidJavaObject miReportOrder = new AndroidJavaObject("com.xiaomi.gamecenter.sdk.entry.MiReportOrder", Array.Empty<object>());
    miReportOrder.Call("setCpOrderId", new object[1]
    {
      (object) cpOrderId
    });
    miReportOrder.Call("setDelivery", new object[1]
    {
      (object) isDelivery
    });
    miReportOrder.Call("setErrMsg", new object[1]
    {
      (object) errMsg
    });
    return miReportOrder;
  }

  public class SDKLoginCallback : AndroidJavaProxy
  {
    private IMiSDKLoginCallback loginCallback;

    public SDKLoginCallback(IMiSDKLoginCallback loginCallback)
      : base("com.xiaomi.gamecenter.sdk.OnLoginProcessListener")
    {
      this.loginCallback = loginCallback;
    }

    private void finishLoginProcess(int code, AndroidJavaObject var2)
    {
      if (this.loginCallback == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.loginCallback.FinishLoginProcess(code, MiAccountInfo.parse(var2))));
    }
  }

  public class SDKPayCallback : AndroidJavaProxy
  {
    private IMiSDKPayCallback callback;

    public SDKPayCallback(IMiSDKPayCallback callback)
      : base("com.xiaomi.gamecenter.sdk.OnPayProcessListener")
    {
      this.callback = callback;
    }

    private void finishPayProcess(int code)
    {
      if (this.callback == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.callback.FinishPayProcess(code)));
    }
  }

  public class SDKExitCallback : AndroidJavaProxy
  {
    private IMiSDKExitCallback callback;

    public SDKExitCallback(IMiSDKExitCallback callback)
      : base("com.xiaomi.gamecenter.sdk.OnExitListner")
    {
      this.callback = callback;
    }

    private void onExit(int code)
    {
      if (this.callback == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.callback.OnExit(code)));
    }
  }
}
