// Decompiled with JetBrains decompiler
// Type: SdkInterface
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
public interface SdkInterface
{
  void Init();

  void Update();

  void Quit();

  void ClickReturn();

  bool HasQuit();

  void OnApplicationQuit();

  void Login();

  void LoginOut();

  void SwitchAccount();

  string IllegalWordFilter(string str);

  bool IllegalWordsExist(string str);

  bool HasPay();

  void SdkPay(string Id, string outOrderNo, Action<bool, int> action);

  void SdkPayUrl(
    string Id,
    string outOrderNo,
    string url,
    string signature,
    Action<bool, int> action);

  void ObtainOwnedPurchases();

  void ReportOrderComplete(string order);

  void EnterGame();

  void SubmitRealNameUid(string uid);

  string GetToken();

  string GetPlayerName();

  void CreateRoleInfo(string userName, string uid);

  int GetAgeRange();

  void ForceUpdateGameVersion();

  void CheckPaymentLimit(long amount, Action<bool> action);

  void SubmitPayment(long amount);

  void ReportUserGameInfo(string id, string name, int level, string jsonData);

  string GetSDKOaid();
}
