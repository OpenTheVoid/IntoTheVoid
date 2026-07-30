// Decompiled with JetBrains decompiler
// Type: Honor.GameSDK.HonorSDKAndroid
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using UniRx;
using UnityEngine;

#nullable disable
namespace Honor.GameSDK;

public class HonorSDKAndroid : Singleton<HonorSDKAndroid>
{
  private AndroidJavaObject activity;
  private AndroidJavaObject sdk;

  public new void Init()
  {
    this.activity = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
    this.sdk = new AndroidJavaClass("com.jinzhangshu.honor.HonorSDKManager").CallStatic<AndroidJavaObject>("getInstance", Array.Empty<object>());
    this.sdk.Call("AppInit", new object[1]
    {
      (object) this.activity
    });
  }

  public void OnInit() => this.sdk.Call("init", Array.Empty<object>());

  public void SignIn(ILoginListener callback)
  {
    this.sdk.Call("signIn", new object[1]
    {
      (object) new HonorSDKAndroid.LoginListener(callback)
    });
  }

  public void Exit() => this.sdk.Call("exit", Array.Empty<object>());

  public void CheckUpdate(IUpdateListener callback)
  {
    this.sdk.Call("checkUpdata", new object[1]
    {
      (object) new HonorSDKAndroid.UpdateListener(callback)
    });
  }

  public void Buy(string productId, string productInfo, IPurchaseListener callback)
  {
    this.sdk.Call("buy", new object[3]
    {
      (object) productId,
      (object) productInfo,
      (object) new HonorSDKAndroid.PurchaseListener(callback)
    });
  }

  public void ConsumePurchase(string purchaseToken)
  {
    this.sdk.Call("consume", new object[1]
    {
      (object) purchaseToken
    });
  }

  public void ReportUserGameInfoData(string userInfo, IReportUserInfoListener callback)
  {
    this.sdk.Call("reportUserGameInfoData", new object[2]
    {
      (object) userInfo,
      (object) new HonorSDKAndroid.ReportUserInfoListener(callback)
    });
  }

  public void ObtainOwnedPurchases(IPurchaseListener callback)
  {
    this.sdk.Call("obtainOwnedPurchases", new object[1]
    {
      (object) new HonorSDKAndroid.PurchaseListener(callback)
    });
  }

  public class UpdateListener : AndroidJavaProxy
  {
    private IUpdateListener updateListener;

    public UpdateListener(IUpdateListener updateListener)
      : base("com.jinzhangshu.honor.IUpdateListener")
    {
      this.updateListener = updateListener;
    }

    private void onExit()
    {
      if (this.updateListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.updateListener.onExit()));
    }
  }

  public class LoginListener : AndroidJavaProxy
  {
    private ILoginListener iLoginListener;

    public LoginListener(ILoginListener iLoginListener)
      : base("com.jinzhangshu.honor.ILoginListener")
    {
      this.iLoginListener = iLoginListener;
    }

    private void onSuccess(string info)
    {
      if (this.iLoginListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iLoginListener.onSuccess(info)));
    }

    private void onFailure(int code, string message)
    {
      if (this.iLoginListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iLoginListener.onFailure(code, message)));
    }
  }

  public class ReportUserInfoListener : AndroidJavaProxy
  {
    private IReportUserInfoListener iReportUserInfoListener;

    public ReportUserInfoListener(IReportUserInfoListener iReportUserInfoListener)
      : base("com.jinzhangshu.honor.ICommonListener")
    {
      this.iReportUserInfoListener = iReportUserInfoListener;
    }

    private void onSuccess(string message)
    {
      if (this.iReportUserInfoListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iReportUserInfoListener.onSuccess(message)));
    }

    private void onFailure(int code, string message)
    {
      if (this.iReportUserInfoListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iReportUserInfoListener.onFailure(code, message)));
    }
  }

  public class PurchaseListener : AndroidJavaProxy
  {
    private IPurchaseListener iPurchaseListener;

    public PurchaseListener(IPurchaseListener iPurchaseListener)
      : base("com.jinzhangshu.honor.IPurchaseListener")
    {
      this.iPurchaseListener = iPurchaseListener;
    }

    private void onSuccess(
      string purchaseToken,
      string inAppPurchaseDataSignature,
      string inAppPurchaseData)
    {
      if (this.iPurchaseListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iPurchaseListener.onSuccess(purchaseToken, inAppPurchaseDataSignature, inAppPurchaseData)));
    }

    private void onCancel()
    {
      if (this.iPurchaseListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iPurchaseListener.onCancel()));
    }

    private void onFailure(int code)
    {
      if (this.iPurchaseListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iPurchaseListener.onFailure(code)));
    }
  }
}
