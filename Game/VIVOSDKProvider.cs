// Decompiled with JetBrains decompiler
// Type: VIVOSDKProvider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using LitJson;
using Protos;
using System;
using TPS.Net;
using TPS.RunTime;
using TPSData;
using UnityEngine;
using VIVO.GameSDK;

#nullable disable
public class VIVOSDKProvider : SDKBaseProvider
{
  private string openId = "";

  public override void Init()
  {
    Singleton<VIVOSDKAndroid>.instance.Init();
    Singleton<VIVOSDKAndroid>.instance.OnInit();
  }

  public override bool HasQuit() => true;

  public override void Quit()
  {
    Singleton<VIVOSDKAndroid>.instance.Exit((ICommonListener) new VIVOSDKProvider.MyInitCallback());
  }

  public override void ClickReturn()
  {
    Singleton<VIVOSDKAndroid>.instance.Exit((ICommonListener) new VIVOSDKProvider.MyInitCallback());
  }

  public override void OnApplicationQuit()
  {
  }

  public override void ReportUserGameInfo(string id, string name, int level, string jsonData)
  {
    Singleton<VIVOSDKAndroid>.instance.ReportRoleInfo(id, name, level.ToString(), "", "");
  }

  public override void Login()
  {
    Singleton<VIVOSDKAndroid>.instance.SignIn((ILoginListener) new VIVOSDKProvider.MyLoginCallback((Action<string>) (id => this.openId = id)));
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
        Singleton<VIVOSDKAndroid>.instance.Buy(outOrderNo, price, name, name, url, signature, "", (IPurchaseListener) new VIVOSDKProvider.MyPayCallback(action));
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

  public override void ObtainOwnedPurchases()
  {
    Debug.Log((object) ("ObtainOwnedPurchases:" + this.openId));
    Singleton<VIVOSDKAndroid>.instance.RegisterMissOrder(this.openId, (IPurchaseListener) new VIVOSDKProvider.MyPayCallback((Action<bool, int>) null));
  }

  public override void ReportOrderComplete(string order)
  {
    Debug.Log((object) ("ReportOrderComplete:" + order));
    Singleton<VIVOSDKAndroid>.instance.ReportOrderComplete(order);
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

  private class MyLoginCallback : ILoginListener
  {
    private Action<string> action;

    public MyLoginCallback(Action<string> _action) => this.action = _action;

    public void onSuccess(string token, string openId)
    {
      Action<string> action = this.action;
      if (action != null)
        action(openId);
      GlobalEvent.DispatchEvent("SdkGetTokenEvent", (object) 12, (object) openId, (object) token);
    }

    public void onCancel() => GlobalEvent.DispatchEvent("SdkCancelLoginEvent");

    public void onExit() => GlobalEvent.DispatchEvent("SdkCancelLoginEvent");
  }

  private class MyPayCallback : IPurchaseListener
  {
    private Action<bool, int> action;

    public MyPayCallback(Action<bool, int> _action) => this.action = _action;

    public void onSuccess(string jsonstr)
    {
      Action<bool, int> action = this.action;
      if (action == null)
        return;
      action(true, 0);
    }

    public void onFailure()
    {
      Action<bool, int> action = this.action;
      if (action == null)
        return;
      action(false, 1);
    }

    public void onCancel()
    {
      Action<bool, int> action = this.action;
      if (action == null)
        return;
      action(false, 2);
    }

    public void onOther()
    {
      Action<bool, int> action = this.action;
      if (action == null)
        return;
      action(false, 3);
    }

    public void onMissOrder(string jsonstr)
    {
      if (string.IsNullOrEmpty(jsonstr))
        return;
      try
      {
        JsonData jsonData1 = JsonMapper.ToObject(jsonstr);
        if (jsonData1 == null || !jsonData1.IsArray || jsonData1.Count == 0)
          return;
        for (int index = 0; index < jsonData1.Count; ++index)
        {
          JsonData jsonData2 = jsonData1[index];
          string str1 = jsonData2["cpOrderNo"] != null ? jsonData2["cpOrderNo"].ToString() : "";
          string str2 = jsonData2["transNo"] != null ? jsonData2["transNo"].ToString() : "";
          if (!string.IsNullOrEmpty(str1))
            NetworkManager.SendProtoMessage((IMessage) new VivoPaymentVerifyRequest()
            {
              OutOrderNo = str1,
              ExtInfo = str2
            });
        }
        Action<bool, int> action = this.action;
        if (action == null)
          return;
        action(true, 0);
      }
      catch (Exception ex)
      {
        LogManager.LogError($"解析补单JSON失败: {ex.Message}\n堆栈: {ex.StackTrace}\nJSON内容: {jsonstr}");
      }
    }
  }
}
