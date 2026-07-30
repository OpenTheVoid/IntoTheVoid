// Decompiled with JetBrains decompiler
// Type: OPPO.GameSDK.OPPOSDKAndroid
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using UniRx;
using UnityEngine;

#nullable disable
namespace OPPO.GameSDK;

public class OPPOSDKAndroid : Singleton<OPPOSDKAndroid>
{
  private AndroidJavaObject activity;
  private AndroidJavaObject sdk;

  public new void Init()
  {
    this.activity = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
    AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.jinzhangshu.oppo.OppoSDKManager");
    Debug.Log((object) ("sdkClass : " + (androidJavaClass == null).ToString()));
    this.sdk = androidJavaClass.CallStatic<AndroidJavaObject>("getInstance", Array.Empty<object>());
    Debug.Log((object) ("sdk : " + (this.sdk == null).ToString()));
  }

  public void OnInit()
  {
    this.sdk.Call("init", new object[1]
    {
      (object) this.activity
    });
  }

  public void SignIn(ICommonListener callback)
  {
    this.sdk.Call("login", new object[1]
    {
      (object) new OPPOSDKAndroid.CommonListener(callback)
    });
  }

  public void GetTokenAndSsoid(ILoginListener callback)
  {
    this.sdk.Call("getTokenAndSsoid", new object[1]
    {
      (object) new OPPOSDKAndroid.LoginListener(callback)
    });
  }

  public void ReportUserGameInfo(
    string id,
    string name,
    int level,
    string area_id,
    string area_name,
    string chapter,
    ICommonListener callback)
  {
    this.sdk.Call("reportUserGameInfo", new object[7]
    {
      (object) id,
      (object) name,
      (object) level,
      (object) area_id,
      (object) area_name,
      (object) chapter,
      (object) new OPPOSDKAndroid.CommonListener(callback)
    });
  }

  public void Buy(
    string order,
    int amount,
    string productName,
    string productDesc,
    string callbackUrl,
    string attach,
    ICommonListener callback)
  {
    this.sdk.Call("doPay", new object[7]
    {
      (object) order,
      (object) amount,
      (object) productName,
      (object) productDesc,
      (object) callbackUrl,
      (object) attach,
      (object) new OPPOSDKAndroid.CommonListener(callback)
    });
  }

  public void Exit(ICommonListener callback)
  {
    this.sdk.Call("exit", new object[1]
    {
      (object) new OPPOSDKAndroid.CommonListener(callback)
    });
  }

  public class CommonListener : AndroidJavaProxy
  {
    private ICommonListener commonListener;

    public CommonListener(ICommonListener commonListener)
      : base("com.jinzhangshu.oppo.ICommonListener")
    {
      this.commonListener = commonListener;
    }

    private void onSuccess()
    {
      if (this.commonListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.commonListener?.onSuccess()));
    }

    private void onFailure(int code)
    {
      if (this.commonListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.commonListener?.onFailure(code)));
    }

    private void onExit()
    {
      if (this.commonListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.commonListener?.onExit()));
    }
  }

  public class LoginListener : AndroidJavaProxy
  {
    private ILoginListener iLoginListener;

    public LoginListener(ILoginListener iLoginListener)
      : base("com.jinzhangshu.oppo.ILoginListener")
    {
      this.iLoginListener = iLoginListener;
    }

    private void onSuccess(string token, string ssoid)
    {
      if (this.iLoginListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iLoginListener?.onSuccess(token, ssoid)));
    }

    private void onFailure(int code, string message)
    {
      if (this.iLoginListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iLoginListener?.onFailure(code, message)));
    }
  }
}
