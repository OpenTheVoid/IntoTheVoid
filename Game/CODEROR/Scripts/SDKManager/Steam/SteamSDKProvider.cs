// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.SDKManager.Steam.SteamSDKProvider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using Steamworks;
using System;
using TPS.Net;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.SDKManager.Steam;

public class SteamSDKProvider : SDKBaseProvider
{
  private bool initialized_;
  private float lastInitAttemptTime_ = -999f;
  private string steamId_;
  private string ticket_;
  private HAuthTicket authTicketHandle_;
  private Callback<GetTicketForWebApiResponse_t> m_AuthTicketForWebApiResponseCallback;
  private string m_SessionTicket;
  private string m_Identity = "";
  private Action<bool, int> payAction_;
  private bool payInProgress_;
  private float payStartTime_;
  private string payOutOrderNo_;
  private ulong payOrderId_;
  private Callback<MicroTxnAuthorizationResponse_t> microTxnAuthorizationCallback_;

  private void InitPay()
  {
    if (this.microTxnAuthorizationCallback_ != null)
      return;
    this.microTxnAuthorizationCallback_ = Callback<MicroTxnAuthorizationResponse_t>.Create(new Callback<MicroTxnAuthorizationResponse_t>.DispatchDelegate(this.OnMicroTxnAuthorizationResponse));
  }

  private void RemovePay()
  {
    if (this.microTxnAuthorizationCallback_ == null)
      return;
    this.microTxnAuthorizationCallback_.Dispose();
    this.microTxnAuthorizationCallback_ = (Callback<MicroTxnAuthorizationResponse_t>) null;
  }

  public override void Init()
  {
    this.EnsureInit();
    this.InitPay();
  }

  public override void Update()
  {
    if (!this.initialized_)
      return;
    SteamAPI.RunCallbacks();
  }

  public override void OnApplicationQuit()
  {
    if (!this.initialized_)
      return;
    this.RemovePay();
    SteamAPI.Shutdown();
    this.initialized_ = false;
  }

  private void EnsureInit()
  {
    if (this.initialized_ || (double) Time.realtimeSinceStartup - (double) this.lastInitAttemptTime_ < 2.0)
      return;
    this.lastInitAttemptTime_ = Time.realtimeSinceStartup;
    try
    {
      this.initialized_ = SteamAPI.Init();
    }
    catch (Exception ex)
    {
      this.initialized_ = false;
    }
  }

  private void RequestWebApiTicket()
  {
    this.m_AuthTicketForWebApiResponseCallback = Callback<GetTicketForWebApiResponse_t>.Create(new Callback<GetTicketForWebApiResponse_t>.DispatchDelegate(this.OnAuthTicketResponse));
    SteamUser.GetAuthTicketForWebApi(this.m_Identity);
  }

  private void OnAuthTicketResponse(GetTicketForWebApiResponse_t callback)
  {
    if (callback.m_eResult == EResult.k_EResultOK)
    {
      this.m_SessionTicket = BitConverter.ToString(callback.m_rgubTicket).Replace("-", string.Empty);
      if (this.m_AuthTicketForWebApiResponseCallback != null)
      {
        this.m_AuthTicketForWebApiResponseCallback.Dispose();
        this.m_AuthTicketForWebApiResponseCallback = (Callback<GetTicketForWebApiResponse_t>) null;
      }
      this.steamId_ = SteamUser.GetSteamID().ToString();
      GlobalEvent.DispatchEvent("SdkGetTokenEvent", (object) 15, (object) this.steamId_, (object) this.m_SessionTicket);
    }
    else
      GlobalEvent.DispatchEvent("SdkCancelLoginEvent");
  }

  public override void Login()
  {
    if (!this.initialized_)
      GlobalEvent.DispatchEvent("SdkCancelLoginEvent");
    else
      this.RequestWebApiTicket();
  }

  public override void LoginOut()
  {
    if (this.initialized_ && this.authTicketHandle_.m_HAuthTicket != 0U)
    {
      SteamUser.CancelAuthTicket(this.authTicketHandle_);
      this.authTicketHandle_ = new HAuthTicket();
    }
    this.steamId_ = (string) null;
    this.ticket_ = (string) null;
  }

  public override string GetToken() => this.ticket_ ?? string.Empty;

  public override string GetPlayerName()
  {
    this.EnsureInit();
    if (!this.initialized_)
      return string.Empty;
    try
    {
      return SteamFriends.GetPersonaName() ?? string.Empty;
    }
    catch
    {
      return string.Empty;
    }
  }

  public override bool HasPay() => true;

  public override void SdkPayUrl(
    string Id,
    string outOrderNo,
    string url,
    string signature,
    Action<bool, int> action)
  {
    this.payAction_ = action;
  }

  private void OnMicroTxnAuthorizationResponse(MicroTxnAuthorizationResponse_t pCallback)
  {
    SteamUtils.GetAppID();
    if (pCallback.m_bAuthorized <= (byte) 0)
      this.FinishPay(false, 1);
    NetworkManager.SendProtoMessage((IMessage) new SteamPaymentVerifyRequest()
    {
      OutOrderNo = pCallback.m_ulOrderID.ToString(),
      ExtInfo = ""
    });
    this.FinishPay(true, 0);
  }

  private void FinishPay(bool ok, int code)
  {
    this.payInProgress_ = false;
    this.payStartTime_ = 0.0f;
    this.payOutOrderNo_ = (string) null;
    this.payOrderId_ = 0UL;
    Action<bool, int> payAction = this.payAction_;
    this.payAction_ = (Action<bool, int>) null;
    if (payAction == null)
      return;
    payAction(ok, code);
  }

  private static bool TryParseOrderId(string outOrderNo, out ulong orderId)
  {
    return ulong.TryParse(outOrderNo, out orderId);
  }
}
