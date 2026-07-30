// Decompiled with JetBrains decompiler
// Type: Mobile4399SDKProvider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Mobile4399.GameSDK;
using System;
using TPS.Lua;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class Mobile4399SDKProvider : SDKBaseProvider
{
  private bool isInit;
  private bool isEnterLogin;

  public override void Init()
  {
    Singleton<Mobile4399SDKAndroid>.instance.Init();
    Singleton<Mobile4399SDKAndroid>.instance.OnInit((ISDKInitListener) new Mobile4399SDKProvider.MySDKInitCallback((Action<bool>) (state =>
    {
      if (!state)
        return;
      this.isInit = true;
      if (!this.isEnterLogin)
        return;
      this.Login();
    })));
  }

  public override void ClickReturn() => Singleton<Mobile4399SDKAndroid>.instance.Exit();

  public override void OnApplicationQuit() => Singleton<Mobile4399SDKAndroid>.instance.Destroy();

  public override void Login()
  {
    this.isEnterLogin = true;
    if (!this.isInit)
      return;
    Singleton<Mobile4399SDKAndroid>.instance.SignIn((ILoginListener) new Mobile4399SDKProvider.MyLoginCallback());
  }

  public override bool HasQuit() => true;

  public override void Quit() => Singleton<Mobile4399SDKAndroid>.instance.Exit();

  public override void LoginOut() => Singleton<Mobile4399SDKAndroid>.instance.LogOut();

  public override void SwitchAccount() => Singleton<Mobile4399SDKAndroid>.instance.SwitchAccount();

  public bool IsLogin() => Singleton<Mobile4399SDKAndroid>.instance.IsLogin();

  public override bool HasPay() => true;

  public void SdkPay(int money, string outOrderNo, string commodity, Action<bool, int> action)
  {
    Singleton<Mobile4399SDKAndroid>.instance.Recharge(money, outOrderNo, commodity, (IPurchaseListener) new Mobile4399SDKProvider.MyPayCallback(action));
  }

  public void SdkPayWithOrder(
    int money,
    string outOrderNo,
    string commodity,
    bool supportExcess,
    Action<bool, int> action)
  {
    Singleton<Mobile4399SDKAndroid>.instance.RechargeWithOrder(money, outOrderNo, commodity, supportExcess, (IPurchaseListener) new Mobile4399SDKProvider.MyPayCallback(action));
  }

  public override void SdkPay(string productId, string outOrderNo, Action<bool, int> action)
  {
    try
    {
      string[] strArray = productId.Split('_', StringSplitOptions.None);
      if (strArray.Length >= 2)
      {
        string s = strArray[1];
        ShopItemSht shopItemSht = Singleton<ExcelDataLoader>.instance.Get<ShopItemSht>(int.Parse(s));
        if (shopItemSht != null)
        {
          int price = shopItemSht.Price;
          string name = shopItemSht.NAME;
          this.SdkPay(price, outOrderNo, name, action);
        }
        else
        {
          Debug.LogError((object) ("找不到对应的商品信息: " + s));
          if (action == null)
            return;
          action(false, -1);
        }
      }
      else
      {
        Debug.LogError((object) ("无效的productId格式: " + productId));
        if (action == null)
          return;
        action(false, -1);
      }
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("解析productId失败: " + ex.Message));
      if (action == null)
        return;
      action(false, -1);
    }
  }

  private class MySDKInitCallback : ISDKInitListener
  {
    private Action<bool> action;

    public MySDKInitCallback(Action<bool> _action) => this.action = _action;

    public void onSuccess(bool isLogin, Mobile4399AccountInfo info)
    {
      Action<bool> action = this.action;
      if (action != null)
        action(true);
      Debug.Log((object) ("Mobile4399 SDK初始化成功: " + info?.ToString()));
    }

    public void onExit()
    {
      Debug.Log((object) "Mobile4399 调用退出后4399给的退出回调 ");
      Application.Quit();
    }
  }

  private class MyLoginCallback : ILoginListener
  {
    public void onSuccess(Mobile4399AccountInfo userInfo)
    {
      Debug.Log((object) $"Mobile4399登录成功: {userInfo}");
      Debug.Log((object) ("用户ID: " + userInfo.uid));
      Debug.Log((object) ("用户状态: " + userInfo.state));
      Debug.Log((object) ("用户名: " + userInfo.name));
      Debug.Log((object) ("昵称: " + userInfo.GetDisplayName()));
      Debug.Log((object) $"是否实名认证: {userInfo.idCheckedReal}");
      GlobalEvent.DispatchEvent("SdkGetTokenEvent", (object) 9, (object) userInfo.uid, (object) userInfo.state);
    }

    public void onLogout(bool fromUserCenter)
    {
      Debug.Log((object) $"Mobile4399退出登录，来自用户中心: {fromUserCenter}");
      if (fromUserCenter)
        LuaCSharpBridgeUtil.ShowTips("检测到账号退出登录,请重新登录", true, TipType.Tips, (Action) (() => Singleton<CharacterManager>.instance.ReLoginToLaunch()), (Action) null);
      else
        GlobalEvent.DispatchEvent("SdkCancelLoginEvent");
    }

    public void onSwitchUserAccount(bool fromUserCenter, Mobile4399AccountInfo userInfo)
    {
      Debug.Log((object) $"Mobile4399切换账号: {userInfo}");
      Debug.Log((object) $"来自用户中心: {fromUserCenter}");
      Debug.Log((object) ("新用户ID: " + userInfo.uid));
      Debug.Log((object) ("用户状态: " + userInfo.state));
      Debug.Log((object) ("新用户名: " + userInfo.GetDisplayName()));
      Debug.Log((object) $"是否实名认证: {userInfo.idCheckedReal}");
      if (fromUserCenter)
        LuaCSharpBridgeUtil.ShowTips("检测到账号切换,请重新登录", true, TipType.Tips, (Action) (() => Singleton<CharacterManager>.instance.ReLoginToLaunch()), (Action) null);
      else
        GlobalEvent.DispatchEvent("SdkGetTokenEvent", (object) 9, (object) userInfo.uid, (object) userInfo.state);
    }

    public void onSwitchUserAccountInGame(bool success, int code, Mobile4399AccountInfo userInfo)
    {
      if (success)
      {
        Debug.Log((object) $"Mobile4399游戏内切换账号成功: {userInfo}");
        Debug.Log((object) ("新用户ID: " + userInfo.uid));
        Debug.Log((object) ("用户状态: " + userInfo.state));
        Debug.Log((object) ("新用户名: " + userInfo.GetDisplayName()));
        Debug.Log((object) $"是否实名认证: {userInfo.idCheckedReal}");
        GlobalEvent.DispatchEvent("SdkGetTokenEvent", (object) 9, (object) userInfo.uid, (object) userInfo.state);
      }
      else
      {
        Debug.Log((object) $"Mobile4399游戏内切换账号失败: code={code}");
        GlobalEvent.DispatchEvent("SdkCancelLoginEvent");
      }
    }

    public void onFailure(int code, string message)
    {
      Debug.Log((object) $"Mobile4399登录失败: code={code}, message={message}");
      GlobalEvent.DispatchEvent("SdkCancelLoginEvent");
    }
  }

  public class MyPayCallback : IPurchaseListener
  {
    private Action<bool, int> action;
    public string orderId = "";

    public MyPayCallback(Action<bool, int> _action) => this.action = _action;

    public void onSuccess(string orderId, string result)
    {
      Debug.Log((object) $"Mobile4399支付成功: orderId={orderId}, result={result}");
      this.orderId = orderId;
      Action<bool, int> action = this.action;
      if (action == null)
        return;
      action(true, 0);
    }

    public void onFailure(int code, string message)
    {
      Debug.Log((object) $"Mobile4399支付失败: code={code}, message={message}");
      Action<bool, int> action = this.action;
      if (action == null)
        return;
      action(false, code);
    }
  }
}
