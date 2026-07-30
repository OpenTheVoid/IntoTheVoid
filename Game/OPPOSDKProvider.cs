// Decompiled with JetBrains decompiler
// Type: OPPOSDKProvider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using OPPO.GameSDK;
using System;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class OPPOSDKProvider : SDKBaseProvider
{
  public override void Init()
  {
    Singleton<OPPOSDKAndroid>.instance.Init();
    Singleton<OPPOSDKAndroid>.instance.OnInit();
  }

  public override bool HasQuit() => true;

  public override void Quit()
  {
    Singleton<OPPOSDKAndroid>.instance.Exit((ICommonListener) new OPPOSDKProvider.MyInitCallback());
  }

  public override void ClickReturn()
  {
    Singleton<OPPOSDKAndroid>.instance.Exit((ICommonListener) new OPPOSDKProvider.MyInitCallback());
  }

  public override void OnApplicationQuit()
  {
  }

  public override void ReportUserGameInfo(string id, string name, int level, string jsonData)
  {
    Singleton<OPPOSDKAndroid>.instance.ReportUserGameInfo(id, name, level, "", "", "", (ICommonListener) new OPPOSDKProvider.MyInitCallback());
  }

  public override void Login()
  {
    Singleton<OPPOSDKAndroid>.instance.SignIn((ICommonListener) new OPPOSDKProvider.MyLoginCallback());
  }

  public override bool HasPay() => true;

  public override void SdkPayUrl(
    string productId,
    string outOrderNo,
    string url,
    string signature,
    Action<bool, int> action)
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
        Singleton<OPPOSDKAndroid>.instance.Buy(outOrderNo, price, name, name, url, "", (ICommonListener) new OPPOSDKProvider.MyPayCallback(action));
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

  private class MyInitCallback : ICommonListener
  {
    public void onSuccess()
    {
    }

    public void onFailure(int cde)
    {
    }

    public void onExit() => Application.Quit();
  }

  private class MyGetTokenCallback : ILoginListener
  {
    public void onSuccess(string token, string ssoid)
    {
      GlobalEvent.DispatchEvent("SdkGetTokenEvent", (object) 11, (object) ssoid, (object) token);
    }

    public void onFailure(int code, string message)
    {
      GlobalEvent.DispatchEvent("SdkCancelLoginEvent");
    }
  }

  private class MyLoginCallback : ICommonListener
  {
    public void onSuccess()
    {
      Singleton<OPPOSDKAndroid>.instance.GetTokenAndSsoid((ILoginListener) new OPPOSDKProvider.MyGetTokenCallback());
    }

    public void onFailure(int code) => GlobalEvent.DispatchEvent("SdkCancelLoginEvent");

    public void onExit() => Application.Quit();
  }

  private class MyPayCallback : ICommonListener
  {
    private Action<bool, int> action;

    public MyPayCallback(Action<bool, int> _action) => this.action = _action;

    public void onSuccess()
    {
      Action<bool, int> action = this.action;
      if (action == null)
        return;
      action(true, 0);
    }

    public void onFailure(int cde)
    {
      Action<bool, int> action = this.action;
      if (action == null)
        return;
      action(false, cde);
    }

    public void onExit() => Application.Quit();
  }
}
