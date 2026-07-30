// Decompiled with JetBrains decompiler
// Type: PC4399SDKProvider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class PC4399SDKProvider : SDKBaseProvider
{
  private static Action<bool, int> payAction;

  public override void Init()
  {
    PC4399SDKManger.SetAction(new Action<string>(this.LoginCallback), new Action<int>(PC4399SDKProvider.payCallback));
    int num = PC4399SDK.InitZzMGSDK("500611");
    if (num == 1)
      return;
    Debug.Log((object) ("初始失败,code=" + num.ToString()));
    Singleton<SDKManager>.instance.SDkInitError();
  }

  public override void OnApplicationQuit() => PC4399SDK.ShutdownMGSDK();

  private void LoginCallback(string userInfo)
  {
    Debug.Log((object) ("登录信息 ：" + userInfo));
    if (!string.IsNullOrEmpty(userInfo))
      GlobalEvent.DispatchEvent("SdkGetTokenEvent", (object) 8, (object) userInfo);
    else
      GlobalEvent.DispatchEvent("SdkCancelLoginEvent");
  }

  public override void Login()
  {
    PC4399SDK.DoMGLogin(new MGLoginCallback(PC4399SDKManger.LoginCallback));
  }

  public override void LoginOut() => PC4399SDK.DoMGLogout();

  public override void SwitchAccount() => PC4399SDK.DoMGLogout();

  private static void payCallback(int code)
  {
    string str = "支付失败";
    switch (code)
    {
      case 90001:
        str = "支付失败";
        Action<bool, int> payAction1 = PC4399SDKProvider.payAction;
        if (payAction1 != null)
        {
          payAction1(false, code);
          break;
        }
        break;
      case 90002:
        str = "支付成功";
        Action<bool, int> payAction2 = PC4399SDKProvider.payAction;
        if (payAction2 != null)
        {
          payAction2(true, code);
          break;
        }
        break;
      case 90003:
        str = "unionId不存在或者已关闭";
        Action<bool, int> payAction3 = PC4399SDKProvider.payAction;
        if (payAction3 != null)
        {
          payAction3(false, code);
          break;
        }
        break;
      case 90004:
        str = "用户未登录,或已过期";
        Action<bool, int> payAction4 = PC4399SDKProvider.payAction;
        if (payAction4 != null)
        {
          payAction4(false, code);
          break;
        }
        break;
    }
    Debug.Log((object) ("支付结果：" + str));
  }

  public override bool HasPay() => true;

  public override void SdkPay(string Id, string outOrderNo, Action<bool, int> action)
  {
    PC4399SDKProvider.payAction = action;
    Debug.Log((object) "start pay...");
    try
    {
      string[] strArray = Id.Split('_', StringSplitOptions.None);
      if (strArray.Length >= 2)
      {
        string s = strArray[1];
        ShopItemSht shopItemSht = Singleton<ExcelDataLoader>.instance.Get<ShopItemSht>(int.Parse(s));
        if (shopItemSht != null)
        {
          int price = shopItemSht.Price;
          string name = shopItemSht.NAME;
          MGPayInfo payInfo = new MGPayInfo()
          {
            goodsName = shopItemSht.NAME,
            money = shopItemSht.Price,
            server = "1",
            mark = outOrderNo
          };
          PC4399SDK.DoMGPay(ref payInfo, new PayResultCallBack(PC4399SDKManger.payCallback));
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
        Debug.LogError((object) ("无效的Id格式: " + Id));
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
}
