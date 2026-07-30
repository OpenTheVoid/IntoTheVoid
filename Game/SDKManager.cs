// Decompiled with JetBrains decompiler
// Type: SDKManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.SDKManager.Payment;
using CODEROR.Scripts.SDKManager.Steam;
using CODEROR.Scripts.SDKManager.WeGame;
using Common.GameSDK;
using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class SDKManager : Singleton<global::SDKManager>
{
  private Dictionary<int, SDKBaseProvider> sdkDic = new Dictionary<int, SDKBaseProvider>();
  private SDKBaseProvider currentUseSdk;
  private MarkSdkInterface pkgUseSdk;
  private CommonSDKAndroid commonSDKAndroid;
  private string oaid;

  public override void Init() => base.Init();

  public void SDKInit()
  {
    List<int> loginTypes = Singleton<ChannelManager>.instance.GetLoginTypes();
    foreach (int key in loginTypes)
    {
      switch (key)
      {
        case 3:
          this.sdkDic.Add(key, (SDKBaseProvider) new TapSDKProvider());
          continue;
        case 5:
          this.sdkDic.Add(key, (SDKBaseProvider) new TapSDKProvider());
          continue;
        case 6:
          this.sdkDic.Add(key, (SDKBaseProvider) new XiaomiSDKProvider());
          continue;
        case 7:
          this.sdkDic.Add(key, (SDKBaseProvider) new HuaWeiSDKProvider());
          continue;
        case 8:
          this.sdkDic.Add(key, (SDKBaseProvider) new PC4399SDKProvider());
          continue;
        case 9:
          this.sdkDic.Add(key, (SDKBaseProvider) new Mobile4399SDKProvider());
          continue;
        case 10:
          this.sdkDic.Add(key, (SDKBaseProvider) new HonorSDKProvider());
          continue;
        case 11:
          this.sdkDic.Add(key, (SDKBaseProvider) new OPPOSDKProvider());
          continue;
        case 12:
          this.sdkDic.Add(key, (SDKBaseProvider) new VIVOSDKProvider());
          continue;
        case 13:
          this.sdkDic.Add(key, (SDKBaseProvider) new WeGameSDKProvider());
          continue;
        case 14:
          this.sdkDic.Add(key, (SDKBaseProvider) new CloudUpdateProvider());
          continue;
        case 15:
          this.sdkDic.Add(key, (SDKBaseProvider) new SteamSDKProvider());
          continue;
        default:
          continue;
      }
    }
    foreach (KeyValuePair<int, SDKBaseProvider> keyValuePair in this.sdkDic)
      keyValuePair.Value.Init();
    if (Singleton<ChannelManager>.instance.GetAppChannelType() == 17)
    {
      this.pkgUseSdk = (MarkSdkInterface) new BaiduMarkSDKProvider();
      this.pkgUseSdk.Init();
    }
    if (Singleton<ChannelManager>.instance.GetAppChannelType() == 14)
    {
      this.pkgUseSdk = (MarkSdkInterface) new DouYinADMarkSDKProvider();
      this.pkgUseSdk.Init();
    }
    if (Singleton<ChannelManager>.instance.GetAppChannelType() == 13)
    {
      this.pkgUseSdk = (MarkSdkInterface) new DouYinDataLinkSDKProvider();
      this.pkgUseSdk.Init();
    }
    bool flag1 = false;
    foreach (int num in loginTypes)
    {
      switch (num)
      {
        case 2:
        case 3:
        case 5:
          flag1 = true;
          goto label_35;
        default:
          continue;
      }
    }
label_35:
    if (flag1)
    {
      bool flag2 = true;
      if (Application.platform == RuntimePlatform.Android && !APPCofing.instance.isBuildAndroidSudio)
        flag2 = false;
      if (flag2)
      {
        GameAPP objectOfType = UnityEngine.Object.FindObjectOfType<GameAPP>();
        if ((UnityEngine.Object) objectOfType != (UnityEngine.Object) null)
        {
          PaymentInit paymentInit = objectOfType.GetComponent<PaymentInit>();
          if ((UnityEngine.Object) paymentInit == (UnityEngine.Object) null)
            paymentInit = objectOfType.gameObject.AddComponent<PaymentInit>();
          paymentInit.Init();
        }
      }
    }
    try
    {
      if (Application.platform != RuntimePlatform.Android || !APPCofing.instance.isBuildAndroidSudio)
        return;
      this.commonSDKAndroid = new CommonSDKAndroid();
      this.commonSDKAndroid.Init();
      this.commonSDKAndroid.GetOAID((IOAIDListener) new global::SDKManager.MyOAIDCallback());
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("GetSDKOaid:error:" + ex.ToString()));
    }
  }

  public void SDkInitError()
  {
    LuaCSharpBridgeUtil.ShowTips("游戏初始化失败,请重试", true, TipType.Tips, (Action) (() => LuaCSharpBridgeUtil.LuaExitToDesktop()), (Action) null);
  }

  public void SetUseSdk(int loginType)
  {
    Debug.Log((object) ("SetUseSdk:" + loginType.ToString()));
    if (this.sdkDic.ContainsKey(loginType))
      this.currentUseSdk = this.sdkDic[loginType];
    else
      this.currentUseSdk = (SDKBaseProvider) null;
  }

  public void Update(float elapseSeconds, float realElapseSeconds)
  {
    if (this.currentUseSdk == null)
      return;
    this.currentUseSdk?.Update();
  }

  public void OnClickReturn()
  {
    if (this.currentUseSdk == null)
      return;
    this.currentUseSdk?.ClickReturn();
  }

  public void OnApplicationQuit()
  {
    if (this.currentUseSdk == null)
      return;
    this.currentUseSdk?.OnApplicationQuit();
  }

  public bool HasQuit() => this.currentUseSdk != null && this.currentUseSdk.HasQuit();

  public void Quit()
  {
    if (this.currentUseSdk != null)
      this.currentUseSdk?.Quit();
    else
      Application.Quit();
  }

  public void Login() => this.currentUseSdk?.Login();

  public void LoginOut()
  {
    Debug.Log((object) nameof (LoginOut));
    this.currentUseSdk?.LoginOut();
  }

  public void SwitchAccount()
  {
    Debug.Log((object) nameof (SwitchAccount));
    this.currentUseSdk?.SwitchAccount();
  }

  public void EnterGame() => this.currentUseSdk?.EnterGame();

  public void SubmitRealNameUid(string uid = null)
  {
    if (string.IsNullOrEmpty(uid))
      return;
    this.currentUseSdk?.SubmitRealNameUid(uid);
  }

  public string GetToken() => this.currentUseSdk?.GetToken();

  public string GetPlayerName()
  {
    return this.currentUseSdk != null ? this.currentUseSdk.GetPlayerName() : string.Empty;
  }

  public void CreateRole(string userName, string uid)
  {
    this.currentUseSdk?.CreateRoleInfo(userName, uid);
  }

  public int GetAgeRange() => this.currentUseSdk != null ? this.currentUseSdk.GetAgeRange() : 0;

  public virtual string IllegalWordFilter(string str)
  {
    return this.currentUseSdk != null ? this.currentUseSdk.IllegalWordFilter(str) : IllegalWordManager.Filter(str);
  }

  public virtual bool IllegalWordsExist(string str)
  {
    return this.currentUseSdk != null ? this.currentUseSdk.IllegalWordsExist(str) : IllegalWordManager.IllegalWordsExistJudgement(str);
  }

  public bool HasPay() => this.currentUseSdk != null && this.currentUseSdk.HasPay();

  public void SdkPay(string shopId, string outOrderNo, Action<bool, int> action)
  {
    if (this.currentUseSdk == null)
      return;
    this.currentUseSdk.SdkPay(shopId, outOrderNo, action);
  }

  public void SdkPayUrl(
    string shopId,
    string outOrderNo,
    string url,
    string signature,
    Action<bool, int> action)
  {
    if (this.currentUseSdk == null)
      return;
    this.currentUseSdk.SdkPayUrl(shopId, outOrderNo, url, signature, action);
  }

  public void ObtainOwnedPurchases()
  {
    if (this.currentUseSdk == null)
      return;
    this.currentUseSdk.ObtainOwnedPurchases();
  }

  public void ReportOrderComplete(string order)
  {
    if (this.currentUseSdk == null)
      return;
    this.currentUseSdk.ReportOrderComplete(order);
  }

  public void CheckPaymentLimit(long amount, Action<bool> action)
  {
    if (this.currentUseSdk != null)
    {
      this.currentUseSdk?.CheckPaymentLimit(amount, action);
    }
    else
    {
      if (action == null)
        return;
      action(true);
    }
  }

  public void SubmitPayment(long amount) => this.currentUseSdk?.SubmitPayment(amount);

  public void ReportUserGameInfo(string id, string name, int level, string jsonData)
  {
    try
    {
      if (this.currentUseSdk == null)
        return;
      this.currentUseSdk?.ReportUserGameInfo(id, name, level, jsonData);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex.ToString());
    }
  }

  public string GetSDKOaid() => this.oaid;

  public void SetTrack(string name, string jsonData) => this.pkgUseSdk?.SetTrack(name, jsonData);

  public void SetLog(bool sign) => this.pkgUseSdk?.SetLog(sign);

  private class MyOAIDCallback : IOAIDListener
  {
    public void onSuccess(string _oaid)
    {
      Singleton<global::SDKManager>.instance.oaid = _oaid;
      Debug.Log((object) ("GetSDKOaid:success:" + _oaid));
    }

    public void onFail(string error) => Debug.Log((object) ("GetSDKOaid:error:" + error));
  }
}
