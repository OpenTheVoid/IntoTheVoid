// Decompiled with JetBrains decompiler
// Type: Mobile4399.GameSDK.Mobile4399SDKAndroid
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using UniRx;
using UnityEngine;

#nullable disable
namespace Mobile4399.GameSDK;

public class Mobile4399SDKAndroid : Singleton<Mobile4399SDKAndroid>
{
  private AndroidJavaObject activity;
  private AndroidJavaObject sdk;

  public new void Init()
  {
    this.activity = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
    this.sdk = new AndroidJavaClass("com.jinzhangshu.a4399.A4399SDKManager").CallStatic<AndroidJavaObject>("getInstance", Array.Empty<object>());
    this.sdk.Call("AppInit", new object[1]
    {
      (object) this.activity
    });
  }

  public void OnInit(ISDKInitListener callback)
  {
    this.sdk.Call("init", new object[1]
    {
      (object) new Mobile4399SDKAndroid.SDKInitListener(callback)
    });
  }

  public void SignIn(ILoginListener callback)
  {
    this.sdk.Call("signIn", new object[1]
    {
      (object) new Mobile4399SDKAndroid.LoginListener(callback)
    });
  }

  public void Exit() => this.sdk.Call("exit", Array.Empty<object>());

  public void LogOut() => this.sdk.Call("logOut", Array.Empty<object>());

  public Mobile4399AccountInfo GetCurrentAccount()
  {
    try
    {
      AndroidJavaObject userObject = this.sdk.Call<AndroidJavaObject>("getCurrentAccount", Array.Empty<object>());
      if (userObject != null)
      {
        Mobile4399AccountInfo currentAccount = Mobile4399AccountInfo.FromAndroidJavaObject(userObject);
        Debug.Log((object) $"获取到4399账户信息: {currentAccount}");
        return currentAccount;
      }
      Debug.LogWarning((object) "getCurrentAccount返回null，用户可能未登录");
      return new Mobile4399AccountInfo();
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("获取4399账户信息失败: " + ex.Message));
      return new Mobile4399AccountInfo();
    }
  }

  public void SwitchAccount() => this.sdk.Call("switchAccount", Array.Empty<object>());

  public void Recharge(int money, string mark, string commodity, IPurchaseListener callback)
  {
    this.sdk.Call("recharge", new object[4]
    {
      (object) money,
      (object) mark,
      (object) commodity,
      (object) new Mobile4399SDKAndroid.PurchaseListener(callback)
    });
  }

  public void RechargeWithOrder(
    int money,
    string mark,
    string commodity,
    bool supportExcess,
    IPurchaseListener callback)
  {
    this.sdk.Call("rechargeWithOrder", new object[5]
    {
      (object) money,
      (object) mark,
      (object) commodity,
      (object) supportExcess,
      (object) new Mobile4399SDKAndroid.PurchaseListener(callback)
    });
  }

  public bool IsLogin() => this.sdk.Call<bool>("isLogin", Array.Empty<object>());

  public void Destroy() => this.sdk.Call("destroy", Array.Empty<object>());

  public class SDKInitListener : AndroidJavaProxy
  {
    private ISDKInitListener sdkInitListener;

    public SDKInitListener(ISDKInitListener sdkInitListener)
      : base("com.jinzhangshu.a4399.ISDKInitListener")
    {
      this.sdkInitListener = sdkInitListener;
    }

    private void onSuccess(bool isLogin, string info)
    {
      if (this.sdkInitListener == null)
        return;
      Mobile4399AccountInfo accountInfo = Mobile4399AccountInfo.FromJson(info);
      Scheduler.MainThread.Schedule((Action) (() => this.sdkInitListener.onSuccess(isLogin, accountInfo)));
    }

    private void onExit()
    {
      if (this.sdkInitListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.sdkInitListener.onExit()));
    }
  }

  public class LoginListener : AndroidJavaProxy
  {
    private ILoginListener iLoginListener;

    public LoginListener(ILoginListener iLoginListener)
      : base("com.jinzhangshu.a4399.ILoginListener")
    {
      this.iLoginListener = iLoginListener;
    }

    private void onSuccess(string userObject)
    {
      if (this.iLoginListener == null)
        return;
      try
      {
        Mobile4399AccountInfo accountInfo = Mobile4399AccountInfo.FromJson(userObject);
        Debug.Log((object) $"4399登录成功，解析用户信息: {accountInfo}");
        Scheduler.MainThread.Schedule((Action) (() => this.iLoginListener.onSuccess(accountInfo)));
      }
      catch (Exception ex)
      {
        Debug.LogError((object) ("解析4399登录用户信息失败: " + ex.Message));
        Scheduler.MainThread.Schedule((Action) (() => this.iLoginListener.onSuccess(new Mobile4399AccountInfo())));
      }
    }

    private void onFailure(int code, string message)
    {
      if (this.iLoginListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iLoginListener.onFailure(code, message)));
    }

    private void onLogout(bool fromUserCenter)
    {
      if (this.iLoginListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iLoginListener.onLogout(fromUserCenter)));
    }

    private void onSwitchUserAccount(bool fromUserCenter, string userObject)
    {
      if (this.iLoginListener == null)
        return;
      try
      {
        Mobile4399AccountInfo accountInfo = Mobile4399AccountInfo.FromJson(userObject);
        Debug.Log((object) $"4399切换账号成功，解析用户信息: {accountInfo}");
        Scheduler.MainThread.Schedule((Action) (() => this.iLoginListener.onSwitchUserAccount(fromUserCenter, accountInfo)));
      }
      catch (Exception ex)
      {
        Debug.LogError((object) ("解析4399切换账号用户信息失败: " + ex.Message));
        Scheduler.MainThread.Schedule((Action) (() => this.iLoginListener.onSwitchUserAccount(fromUserCenter, new Mobile4399AccountInfo())));
      }
    }

    private void onSwitchUserAccountInGame(bool success, int code, string userObject)
    {
      if (this.iLoginListener == null)
        return;
      try
      {
        Mobile4399AccountInfo accountInfo = Mobile4399AccountInfo.FromJson(userObject);
        Debug.Log((object) $"4399游戏内切换账号，解析用户信息: {accountInfo}");
        Scheduler.MainThread.Schedule((Action) (() => this.iLoginListener.onSwitchUserAccountInGame(success, code, accountInfo)));
      }
      catch (Exception ex)
      {
        Debug.LogError((object) ("解析4399游戏内切换账号用户信息失败: " + ex.Message));
        Scheduler.MainThread.Schedule((Action) (() => this.iLoginListener.onSwitchUserAccountInGame(success, code, new Mobile4399AccountInfo())));
      }
    }
  }

  public class PurchaseListener : AndroidJavaProxy
  {
    private IPurchaseListener iPurchaseListener;

    public PurchaseListener(IPurchaseListener iPurchaseListener)
      : base("com.jinzhangshu.a4399.IPurchaseListener")
    {
      this.iPurchaseListener = iPurchaseListener;
    }

    private void onSuccess(string orderId, string result)
    {
      if (this.iPurchaseListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iPurchaseListener.onSuccess(orderId, result)));
    }

    private void onFailure(int code, string message)
    {
      if (this.iPurchaseListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iPurchaseListener.onFailure(code, message)));
    }
  }
}
