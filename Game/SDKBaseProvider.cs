// Decompiled with JetBrains decompiler
// Type: SDKBaseProvider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
public abstract class SDKBaseProvider : SdkInterface
{
  public virtual void Init()
  {
  }

  public virtual void Update()
  {
  }

  public virtual void Quit() => Application.Quit();

  public virtual void ClickReturn()
  {
  }

  public virtual bool HasQuit() => false;

  public virtual void OnApplicationQuit()
  {
  }

  public virtual void Login()
  {
  }

  public virtual void LoginOut()
  {
  }

  public virtual void SwitchAccount()
  {
  }

  public virtual string IllegalWordFilter(string str) => IllegalWordManager.Filter(str);

  public virtual bool IllegalWordsExist(string str)
  {
    return IllegalWordManager.IllegalWordsExistJudgement(str);
  }

  public virtual bool HasPay() => false;

  public virtual void SdkPay(string Id, string outOrderNo, Action<bool, int> action)
  {
  }

  public virtual void SdkPayUrl(
    string Id,
    string outOrderNo,
    string url,
    string signature,
    Action<bool, int> action)
  {
  }

  public virtual void ReportOrderComplete(string order)
  {
  }

  public virtual void ObtainOwnedPurchases()
  {
  }

  public virtual void EnterGame()
  {
  }

  public virtual void SubmitRealNameUid(string uid)
  {
  }

  public virtual string GetToken() => string.Empty;

  public virtual string GetPlayerName() => string.Empty;

  public virtual void CreateRoleInfo(string userName, string uid)
  {
  }

  public virtual int GetAgeRange() => 0;

  public virtual void ForceUpdateGameVersion()
  {
  }

  public virtual void CheckPaymentLimit(long amount, Action<bool> action)
  {
    if (action == null)
      return;
    action(true);
  }

  public virtual void SubmitPayment(long amount)
  {
  }

  public virtual void ReportUserGameInfo(string id, string name, int level, string jsonData)
  {
  }

  public virtual string GetSDKOaid() => string.Empty;
}
