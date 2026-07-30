// Decompiled with JetBrains decompiler
// Type: HuaWei.GameSDK.HuaWeiSDKAndroid
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using UniRx;
using UnityEngine;

#nullable disable
namespace HuaWei.GameSDK;

public class HuaWeiSDKAndroid : Singleton<HuaWeiSDKAndroid>
{
  private AndroidJavaObject activity;
  private AndroidJavaObject sdk;

  public new void Init()
  {
    this.activity = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
    AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.jinzhangshu.huawei.HuaWeiSDKManager");
    Debug.Log((object) ("sdkClass : " + androidJavaClass?.ToString()));
    this.sdk = androidJavaClass.CallStatic<AndroidJavaObject>("getInstance", Array.Empty<object>());
    Debug.Log((object) ("sdk : " + this.sdk?.ToString()));
    this.sdk.Call("appInit", new object[1]
    {
      (object) this.activity
    });
  }

  public void OnInit(ISDKInitListener callback)
  {
    this.sdk.Call("init", new object[1]
    {
      (object) new HuaWeiSDKAndroid.SDKInitListener(callback)
    });
  }

  public void CheckUpdate(IUpdateListener callback)
  {
    this.sdk.Call("checkUpdate", new object[1]
    {
      (object) new HuaWeiSDKAndroid.UpdateListener(callback)
    });
  }

  public void SignIn(ILoginListener callback)
  {
    this.sdk.Call("signIn", new object[1]
    {
      (object) new HuaWeiSDKAndroid.LoginListener(callback)
    });
  }

  public void ShowFloatWindow() => this.sdk.Call("showFloatWindow", Array.Empty<object>());

  public void HideFloatWindow() => this.sdk.Call("hideFloatWindow", Array.Empty<object>());

  public void IsEnvReady(ICommonListener callback)
  {
    this.sdk.Call("isEnvReady", new object[1]
    {
      (object) new HuaWeiSDKAndroid.CommonListener(callback)
    });
  }

  public void Buy(string productId, string productInfo, IPurchaseListener callback)
  {
    this.sdk.Call("buy", new object[3]
    {
      (object) productId,
      (object) productInfo,
      (object) new HuaWeiSDKAndroid.PurchaseListener(callback)
    });
  }

  public void ObtainOwnedPurchases(IPurchaseListener callback)
  {
    this.sdk.Call("obtainOwnedPurchases", new object[1]
    {
      (object) new HuaWeiSDKAndroid.PurchaseListener(callback)
    });
  }

  public void ConsumeOwnedPurchase(string inAppPurchaseData, ICommonListener callback)
  {
    this.sdk.Call("consumeOwnedPurchase", new object[2]
    {
      (object) inAppPurchaseData,
      (object) new HuaWeiSDKAndroid.CommonListener(callback)
    });
  }

  public class UpdateListener : AndroidJavaProxy
  {
    private IUpdateListener updateListener;

    public UpdateListener(IUpdateListener updateListener)
      : base("com.jinzhangshu.huawei.IUpdateListener")
    {
      this.updateListener = updateListener;
    }

    private void onExit()
    {
      if (this.updateListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.updateListener?.onExit()));
    }
  }

  public class SDKInitListener : AndroidJavaProxy
  {
    private ISDKInitListener initListener;

    public SDKInitListener(ISDKInitListener updateListener)
      : base("com.jinzhangshu.huawei.ISDKInitListener")
    {
      this.initListener = updateListener;
    }

    private void onExit()
    {
      if (this.initListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.initListener?.onExit()));
    }

    private void onSuccess()
    {
      if (this.initListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.initListener?.onSuccess()));
    }

    private void onFailure(int code, string message)
    {
      if (this.initListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.initListener?.onFailure(code, message)));
    }
  }

  public class LoginListener : AndroidJavaProxy
  {
    private ILoginListener iLoginListener;

    public LoginListener(ILoginListener iLoginListener)
      : base("com.jinzhangshu.huawei.ILoginListener")
    {
      this.iLoginListener = iLoginListener;
    }

    private void onSuccess(string authorizationCode)
    {
      if (this.iLoginListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iLoginListener?.onSuccess(authorizationCode)));
    }

    private void onFailure(int code, string message)
    {
      if (this.iLoginListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iLoginListener?.onFailure(code, message)));
    }
  }

  public class PurchaseListener : AndroidJavaProxy
  {
    private IPurchaseListener iPurchaseListener;

    public PurchaseListener(IPurchaseListener iPurchaseListener)
      : base("com.jinzhangshu.huawei.IPurchaseListener")
    {
      this.iPurchaseListener = iPurchaseListener;
    }

    private void onSuccess(string inAppPurchaseData, string inAppPurchaseDataSignature)
    {
      if (this.iPurchaseListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iPurchaseListener?.onSuccess(inAppPurchaseData, inAppPurchaseDataSignature)));
    }

    private void onCancel()
    {
      if (this.iPurchaseListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iPurchaseListener?.onCancel()));
    }

    private void onFailure(int code)
    {
      if (this.iPurchaseListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iPurchaseListener?.onFailure(code)));
    }
  }

  public class CommonListener : AndroidJavaProxy
  {
    private ICommonListener iPurchaseListener;

    public CommonListener(ICommonListener iPurchaseListener)
      : base("com.jinzhangshu.huawei.ICommonListener")
    {
      this.iPurchaseListener = iPurchaseListener;
    }

    private void onSuccess()
    {
      if (this.iPurchaseListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iPurchaseListener?.onSuccess()));
    }

    private void onFailure(int code)
    {
      if (this.iPurchaseListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iPurchaseListener?.onFailure(code)));
    }
  }
}
