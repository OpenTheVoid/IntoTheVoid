// Decompiled with JetBrains decompiler
// Type: TapSDKProvider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TapSDK.Compliance;
using TapSDK.Core;
using TapSDK.Login;
using TapSDK.Update;
using TPS.Lua;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class TapSDKProvider : SDKBaseProvider
{
  public TapTapAccount userData;
  private string clientID = "mneptjo3alrzez1g09";
  private string clientToken = "vtLFai4Ush981lrGpjtiZMJsAb3gtNI11L4UnPAe";
  private int userAgeRange = -1;

  public override void Init()
  {
    TapTapSdkOptions tapTapSdkOptions = new TapTapSdkOptions();
    tapTapSdkOptions.clientId = this.clientID;
    tapTapSdkOptions.clientToken = this.clientToken;
    if (LuaCSharpBridgeUtil.GetIsTapTapPC())
      tapTapSdkOptions.clientPublicKey = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAoNMtUeRbtQnmNcti50nI/59XAZkrjTfe5+PKKSCJTDo90xg5szQcWlIWIutssXqGvE20+wEP25J39XkOCr1APtMdY2GJzDtpSeyLd7wNhet5AbwgD9PzqNaSaB0JC/SFWCFzfZ11hn+rjpr98aXeaSytCmrtURjgBklr17FORC24y8+pDHqb36B2Rs9Py/8qjCbCflk+UKdPHTdosu+LsuR7z6b+jhU/hEJ6oQVrBORlJEocMArziTQrD7ijnHkNcbV09PF4BUn3EWzp6MojIy0W3VxBW1Tj9m9MAdpkEHAPFX3sdZUDcxVyVXAPEhqky1EfPZB3slsqramX01e7PQIDAQAB";
    TapTapSdkBaseOptions[] tapSdkBaseOptionsArray = new TapTapSdkBaseOptions[1]
    {
      (TapTapSdkBaseOptions) new TapTapComplianceOption()
      {
        showSwitchAccount = true,
        useAgeRange = true
      }
    };
    try
    {
      TapTapSDK.Init(tapTapSdkOptions, tapSdkBaseOptionsArray);
      this.InitialAntiAddictionEvent();
      if (!LuaCSharpBridgeUtil.GetIsTapTapPC())
        return;
      this.IsTapPcLunch();
    }
    catch (Exception ex)
    {
      string[] strArray = new string[6]
      {
        "taptapsdk_accesstoken",
        "taptapsdk_profile",
        "taptapsdk_account",
        "taptapsdk_accesstoken_" + this.clientID,
        "taptapsdk_profile_" + this.clientID,
        "taptapsdk_account_" + this.clientID
      };
      foreach (string key in strArray)
        PlayerPrefs.DeleteKey(key);
      Debug.LogError((object) ex);
    }
  }

  private void InitialAntiAddictionEvent()
  {
    TapTapCompliance.RegisterComplianceCallback((Action<int, string>) ((code, errorMsg) =>
    {
      switch (code)
      {
        case 500:
          Debug.Log((object) "TapSDK 用户登录成功>>>>>>>>>>>>");
          GlobalEvent.DispatchEvent("SdkEnterGameEvent");
          break;
        case 1000:
          Debug.Log((object) "TapSDK 用户登出>>>>>>>>>>>>>>>");
          break;
        case 1001:
          Debug.Log((object) "TapSDK 用户切换账号>>>>>>>>>>>>");
          Singleton<CharacterManager>.instance.ReLoginToLaunch();
          break;
        case 1030:
          Debug.Log((object) "TapSDK 当前时间用户当前无法进行游戏>>>>>>>>>>>>");
          Application.Quit();
          break;
        case 1050:
          Debug.Log((object) "TapSDK 时长限制>>>>>>>>>>>>");
          break;
        case 1100:
          Debug.Log((object) "TapSDK 年龄限制>>>>>>>>>>>>");
          break;
        case 1200:
          Debug.Log((object) "TapSDK 数据请求失败>>>>>>>>>>>>");
          break;
        case 9002:
          Debug.Log((object) "TapSDK 实名过程中点击了关闭实名窗>>>>>>>>>>>>");
          break;
      }
      Debug.Log((object) $"获取sdk回调 >>>> {code}__{errorMsg}");
    }));
  }

  public override void Login() => this.TryGetLogin();

  public override void LoginOut() => TapTapLogin.Instance.Logout();

  public override void SwitchAccount() => TapTapLogin.Instance.Logout();

  public override void CheckPaymentLimit(long amount, Action<bool> action)
  {
    TapTapCompliance.CheckPaymentLimit(amount, (Action<CheckPayResult>) (checkResult =>
    {
      if (checkResult.status == 1)
      {
        Action<bool> action1 = action;
        if (action1 == null)
          return;
        action1(true);
      }
      else
      {
        Action<bool> action2 = action;
        if (action2 == null)
          return;
        action2(false);
      }
    }), (Action<string>) (errorMsg =>
    {
      Debug.LogError((object) errorMsg);
      Action<bool> action3 = action;
      if (action3 == null)
        return;
      action3(false);
    }));
  }

  public override void SubmitPayment(long amount)
  {
    TapTapCompliance.SubmitPayment(amount, (Action) (() => { }), (Action<string>) (exception => Debug.LogError((object) exception)));
  }

  private async Task TryGetLogin()
  {
    try
    {
      this.userData = await TapTapLogin.Instance.GetCurrentTapAccount();
      if (this.userData != null && this.userData.accessToken != null)
      {
        Debug.Log((object) "获取sdk缓存登录成功");
        GlobalEvent.DispatchEvent("SdkGetTokenEvent", (object) 3, (object) this.userData.accessToken.kid, (object) this.userData.accessToken.macKey);
      }
      else
      {
        Debug.Log((object) "获取sdk缓存登录失败,调用登录");
        await this.StartUpTapLogin();
      }
    }
    catch (Exception ex)
    {
      Debug.Log((object) ("获取用户信息失败 " + ex.Message));
      await this.StartUpTapLogin();
    }
    if (this.userData == null)
      return;
    await this._GetAgeRange();
  }

  private async Task StartUpTapLogin()
  {
    try
    {
      this.userData = await TapTapLogin.Instance.LoginWithScopes(new List<string>()
      {
        "basic_info"
      }.ToArray());
    }
    catch (TaskCanceledException ex)
    {
      Debug.Log((object) "sdk取消登录");
      GlobalEvent.DispatchEvent("SdkCancelLoginEvent");
    }
    catch (Exception ex)
    {
      Debug.Log((object) $"登录失败，出现异常：{ex}");
    }
    finally
    {
      if (this.userData != null)
      {
        Debug.Log((object) "sdk登录成功");
        GlobalEvent.DispatchEvent("SdkGetTokenEvent", (object) 3, (object) this.userData.accessToken.kid, (object) this.userData.accessToken.macKey);
        await this._GetAgeRange();
      }
    }
  }

  public override void SubmitRealNameUid(string uid)
  {
    if (uid == null)
      return;
    TapTapCompliance.Startup(uid);
  }

  private async void IsTapPcLunch()
  {
    if (await TapTapSDK.IsLaunchedFromTapTapPC())
      Debug.Log((object) " TapTap PC 端校验通过");
    else
      Debug.Log((object) " TapTap PC 端校验未通过");
  }

  private async Task _GetAgeRange() => this.userAgeRange = await TapTapCompliance.GetAgeRange();

  public override int GetAgeRange() => this.userAgeRange;

  public async Task GetRemainingTime()
  {
    Debug.Log((object) ("剩余时长:" + (await TapTapCompliance.GetRemainingTime()).ToString()));
  }

  public override void ForceUpdateGameVersion() => TapTapUpdate.UpdateGame((Action) (() => { }));
}
