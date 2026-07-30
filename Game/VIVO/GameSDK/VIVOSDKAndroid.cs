// Decompiled with JetBrains decompiler
// Type: VIVO.GameSDK.VIVOSDKAndroid
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using UniRx;
using UnityEngine;

#nullable disable
namespace VIVO.GameSDK;

public class VIVOSDKAndroid : Singleton<VIVOSDKAndroid>
{
  private AndroidJavaObject activity;
  private AndroidJavaObject sdk;

  public new void Init()
  {
    this.activity = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
    this.sdk = new AndroidJavaClass("com.jinzhangshu.vivo.VivoSDKManager").CallStatic<AndroidJavaObject>("getInstance", Array.Empty<object>());
  }

  public void OnInit()
  {
    this.sdk.Call("init", new object[1]
    {
      (object) this.activity
    });
  }

  public void SignIn(ILoginListener callback)
  {
    this.sdk.Call("login", new object[1]
    {
      (object) new VIVOSDKAndroid.LoginListener(callback)
    });
  }

  public void ReportRoleInfo(
    string id,
    string name,
    string level,
    string area_id,
    string area_name)
  {
    this.sdk.Call("reportRoleInfo", new object[5]
    {
      (object) id,
      (object) name,
      (object) level,
      (object) area_id,
      (object) area_name
    });
  }

  public void GetRealNameInfo(IRealNameListener callback)
  {
    this.sdk.Call("getRealNameInfo", new object[1]
    {
      (object) new VIVOSDKAndroid.RealNameListener(callback)
    });
  }

  public void ReportUserGameInfo(
    string id,
    string name,
    int level,
    string area_id,
    string area_name,
    string chapter)
  {
    this.sdk.Call("reportUserGameInfo", new object[6]
    {
      (object) id,
      (object) name,
      (object) level,
      (object) area_id,
      (object) area_name,
      (object) chapter
    });
  }

  public void Buy(
    string order,
    int amount,
    string productName,
    string productDesc,
    string callbackUrl,
    string signature,
    string attach,
    IPurchaseListener callback)
  {
    this.sdk.Call("doPay", new object[8]
    {
      (object) order,
      (object) amount,
      (object) productName,
      (object) productDesc,
      (object) callbackUrl,
      (object) signature,
      (object) attach,
      (object) new VIVOSDKAndroid.PurchaseListener(callback)
    });
  }

  public void RegisterMissOrder(string openId, IPurchaseListener callback)
  {
    this.sdk.Call("registerMissOrder", new object[2]
    {
      (object) openId,
      (object) new VIVOSDKAndroid.PurchaseListener(callback)
    });
  }

  public void ReportOrderComplete(string transNo)
  {
    this.sdk.Call("reportOrderComplete", new object[1]
    {
      (object) transNo
    });
  }

  public void CloseDynamicshrtCut() => this.sdk.Call("closeDynamicshrtCut", Array.Empty<object>());

  public void OpenDynamicshrtCut() => this.sdk.Call("openDynamicshrtCut", Array.Empty<object>());

  public void Exit(ICommonListener callback)
  {
    this.sdk.Call("exit", new object[1]
    {
      (object) new VIVOSDKAndroid.CommonListener(callback)
    });
  }

  public class CommonListener : AndroidJavaProxy
  {
    private ICommonListener commonListener;

    public CommonListener(ICommonListener commonListener)
      : base("com.jinzhangshu.vivo.ICommonListener")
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
      : base("com.jinzhangshu.vivo.ILoginListener")
    {
      this.iLoginListener = iLoginListener;
    }

    private void onSuccess(string token, string openId)
    {
      if (this.iLoginListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iLoginListener?.onSuccess(token, openId)));
    }

    private void onCancel()
    {
      if (this.iLoginListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iLoginListener?.onCancel()));
    }

    private void onExit()
    {
      if (this.iLoginListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iLoginListener?.onExit()));
    }
  }

  public class PurchaseListener : AndroidJavaProxy
  {
    private IPurchaseListener iPurchaseListener;

    public PurchaseListener(IPurchaseListener iLoginListener)
      : base("com.jinzhangshu.vivo.IPurchaseListener")
    {
      this.iPurchaseListener = iLoginListener;
    }

    private void onSuccess(string transNumber)
    {
      if (this.iPurchaseListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iPurchaseListener?.onSuccess(transNumber)));
    }

    private void onFailure()
    {
      if (this.iPurchaseListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iPurchaseListener?.onFailure()));
    }

    private void onCancel()
    {
      if (this.iPurchaseListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iPurchaseListener?.onCancel()));
    }

    private void onOther()
    {
      if (this.iPurchaseListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iPurchaseListener?.onOther()));
    }

    private void onMissOrder(string transNumbers)
    {
      if (this.iPurchaseListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iPurchaseListener?.onMissOrder(transNumbers)));
    }
  }

  public class RealNameListener : AndroidJavaProxy
  {
    private IRealNameListener iRealNameListener;

    public RealNameListener(IRealNameListener commonListener)
      : base("com.jinzhangshu.vivo.IRealNameListener")
    {
      this.iRealNameListener = commonListener;
    }

    private void onSuccess(bool sign, int age)
    {
      if (this.iRealNameListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iRealNameListener?.onSuccess(sign, age)));
    }

    private void onFailure()
    {
      if (this.iRealNameListener == null)
        return;
      Scheduler.MainThread.Schedule((Action) (() => this.iRealNameListener?.onFailure()));
    }
  }
}
