// Decompiled with JetBrains decompiler
// Type: XiaomiSDKProvider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using UnityEngine;
using Xiaomi.GameSDK;

#nullable disable
public class XiaomiSDKProvider : SDKBaseProvider
{
  public override void Init()
  {
    Singleton<SDKAndroid>.instance.Init();
    Singleton<SDKAndroid>.instance.OnUserAgreed();
  }

  public override void Login()
  {
    Singleton<SDKAndroid>.instance.OnStartLogin((IMiSDKLoginCallback) new XiaomiSDKProvider.MyLoginCallback());
  }

  public override bool HasQuit() => true;

  public override void Quit()
  {
    Singleton<SDKAndroid>.instance.OnAppExit((IMiSDKExitCallback) new XiaomiSDKProvider.MyExitCallback());
  }

  public override void ClickReturn()
  {
    Singleton<SDKAndroid>.instance.OnAppExit((IMiSDKExitCallback) new XiaomiSDKProvider.MyExitCallback());
  }

  public override bool HasPay() => true;

  public override void SdkPay(string Id, string channelType, Action<bool, int> action)
  {
    Singleton<SDKAndroid>.instance.OnProduceCodePay(Id, 1, channelType, "", (IMiSDKPayCallback) new XiaomiSDKProvider.MyPayCallback(action));
  }

  private class MyLoginCallback : IMiSDKLoginCallback
  {
    public void FinishLoginProcess(int code, MiAccountInfo var2)
    {
      try
      {
        if (code == 0)
        {
          Debug.Log((object) $"login succeed: id={var2.uid.ToString()} session={var2.sessionId}");
          GlobalEvent.DispatchEvent("SdkGetTokenEvent", (object) 6, (object) var2.uid.ToString(), (object) var2.sessionId);
        }
        else
        {
          Debug.Log((object) ("login failed" + code.ToString()));
          GlobalEvent.DispatchEvent("SdkCancelLoginEvent");
        }
      }
      catch (Exception ex)
      {
        Debug.Log((object) ex.Message);
        GlobalEvent.DispatchEvent("SdkCancelLoginEvent");
      }
    }
  }

  private class MyExitCallback : IMiSDKExitCallback
  {
    public void OnExit(int code)
    {
      Debug.Log((object) ("OnExit:" + code.ToString()));
      if (code != 10001)
        return;
      Application.Quit();
    }
  }

  private class MyPayCallback : IMiSDKPayCallback
  {
    private Action<bool, int> action;

    public MyPayCallback(Action<bool, int> _action) => this.action = _action;

    public void FinishPayProcess(int code)
    {
      if (code == 0)
      {
        Action<bool, int> action = this.action;
        if (action != null)
          action(true, code);
        Debug.Log((object) "购买成功，可以发货");
      }
      else
      {
        Action<bool, int> action = this.action;
        if (action != null)
          action(false, code);
        Debug.Log((object) "购买失败，不要发货");
      }
    }
  }
}
