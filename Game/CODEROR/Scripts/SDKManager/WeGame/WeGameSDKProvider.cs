// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.SDKManager.WeGame.WeGameSDKProvider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using LitJson;
using rail;
using System;
using System.Diagnostics;
using System.Threading;
using TPS.Lua;
using TPSData;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.SDKManager.WeGame;

public class WeGameSDKProvider : SDKBaseProvider
{
  private bool initialized_;
  private bool AddictionTipsQuitGame;
  private bool AddictionTipsOpen;
  private float AddictionTipsOpenduration;
  private float AddictionTipsOpenTime;
  private RailDirtyWordsFilterResult lastResult_;
  private readonly object lockObj_ = new object();
  private string railID;
  private Action<bool, int> action;

  public override void Init()
  {
    if (rail_api.RailNeedRestartAppForCheckingEnvironment(new RailGameID(2002608UL), 1, new string[1]
    {
      ""
    }))
    {
      UnityEngine.Debug.LogError((object) "RailNeedRestartAppForCheckingEnvironment return true!");
      Application.Quit();
    }
    else
    {
      this.initialized_ = rail_api.RailInitialize();
      if (!this.initialized_)
      {
        UnityEngine.Debug.LogError((object) "RailInitialize failed!");
        Application.Quit();
      }
      else
        this.AddEvent();
    }
  }

  private void AddEvent()
  {
    RailCallBackHelper.Instance.RegisterCallback(RAILEventID.kRailEventSystemStateChanged, new RailEventCallBackHandler(this.OnRailEvent));
    RailCallBackHelper.Instance.RegisterCallback(RAILEventID.kRailEventSessionTicketGetSessionTicket, new RailEventCallBackHandler(this.OnTicketEvent));
    RailCallBackHelper.Instance.RegisterCallback(RAILEventID.kRailEventAntiAddictionCustomizeAntiAddictionActions, new RailEventCallBackHandler(this.OnAddictiontEvent));
    RailCallBackHelper.Instance.RegisterCallback(RAILEventID.kRailEventInGameStorePurchasePayWindowDisplayed, new RailEventCallBackHandler(this.OnPaymentWindowDisplayeEvent));
    RailCallBackHelper.Instance.RegisterCallback(RAILEventID.kRailEventInGameStorePurchasePayWindowClosed, new RailEventCallBackHandler(this.OnPaymentWindowColseEvent));
    RailCallBackHelper.Instance.RegisterCallback(RAILEventID.kRailEventInGameStorePurchasePaymentResult, new RailEventCallBackHandler(this.OnPaymentResultEvent));
    RailCallBackHelper.Instance.RegisterCallback(RAILEventID.kRailEventUtilsDirtyWordsFilterResult, new RailEventCallBackHandler(this.OnWordsFilterEvent));
  }

  private void RemoveEvent()
  {
    RailCallBackHelper.Instance.UnregisterCallback(RAILEventID.kRailEventSystemStateChanged, new RailEventCallBackHandler(this.OnRailEvent));
    RailCallBackHelper.Instance.UnregisterCallback(RAILEventID.kRailEventSessionTicketGetSessionTicket, new RailEventCallBackHandler(this.OnTicketEvent));
    RailCallBackHelper.Instance.UnregisterCallback(RAILEventID.kRailEventAntiAddictionCustomizeAntiAddictionActions, new RailEventCallBackHandler(this.OnAddictiontEvent));
    RailCallBackHelper.Instance.UnregisterCallback(RAILEventID.kRailEventInGameStorePurchasePayWindowDisplayed, new RailEventCallBackHandler(this.OnPaymentWindowDisplayeEvent));
    RailCallBackHelper.Instance.UnregisterCallback(RAILEventID.kRailEventInGameStorePurchasePaymentResult, new RailEventCallBackHandler(this.OnPaymentResultEvent));
    RailCallBackHelper.Instance.UnregisterCallback(RAILEventID.kRailEventUtilsDirtyWordsFilterResult, new RailEventCallBackHandler(this.OnWordsFilterEvent));
  }

  public override void OnApplicationQuit()
  {
    if (!this.initialized_)
      return;
    this.RemoveEvent();
    rail_api.RailFinalize();
  }

  public override void Update()
  {
    if (!this.initialized_)
      return;
    rail_api.RailFireEvents();
    if (!this.AddictionTipsOpen || !GameEntry.Lua.WindowIsOpen(LuaWindowConfig.PopTipWindow))
      return;
    this.AddictionTipsOpenTime += Time.deltaTime;
    if ((double) this.AddictionTipsOpenTime <= (double) this.AddictionTipsOpenduration)
      return;
    if (this.AddictionTipsQuitGame)
    {
      Application.Quit();
    }
    else
    {
      GameEntry.Lua.CloseUIWindow(LuaWindowConfig.PopTipWindow);
      this.AddictionTipsOpen = false;
    }
  }

  public override string IllegalWordFilter(string str)
  {
    this.DoFilterAsync(str);
    lock (this.lockObj_)
    {
      if (this.lastResult_ != null)
      {
        if (this.lastResult_.input_words == str)
          return this.lastResult_.output_words;
      }
    }
    return str;
  }

  public override bool IllegalWordsExist(string str)
  {
    this.DoFilterAsync(str);
    lock (this.lockObj_)
    {
      if (this.lastResult_ != null)
      {
        if (this.lastResult_.input_words == str)
          return this.lastResult_.has_dirty_words;
      }
    }
    return false;
  }

  private void DoFilterAsync(string str)
  {
    if (!this.initialized_)
      return;
    this.lastResult_ = (RailDirtyWordsFilterResult) null;
    int num = (int) rail_api.RailFactory().RailUtils().AsyncDirtyWordsFilter(new RailDirtyWordsFilterOption()
    {
      input_words = str,
      use_full_dirty_words = false
    }, "");
    Stopwatch stopwatch = Stopwatch.StartNew();
    while (stopwatch.ElapsedMilliseconds < 1000L)
    {
      rail_api.RailFireEvents();
      lock (this.lockObj_)
      {
        if (this.lastResult_ != null)
        {
          if (this.lastResult_.input_words == str)
            break;
        }
      }
      Thread.Sleep(1);
    }
  }

  private void OnWordsFilterEvent(RAILEventID event_id, EventBase data)
  {
    if (data.result != RailResult.kSuccess)
    {
      UnityEngine.Debug.LogError((object) ("OnWordsFilterEvent failed, event_id = " + event_id.ToString()));
    }
    else
    {
      if (event_id != RAILEventID.kRailEventUtilsDirtyWordsFilterResult)
        return;
      RailDirtyWordsFilterResult wordsFilterResult = (RailDirtyWordsFilterResult) data;
      if (wordsFilterResult == null)
        return;
      lock (this.lockObj_)
        this.lastResult_ = wordsFilterResult;
    }
  }

  private void OnRailEvent(RAILEventID event_id, EventBase data)
  {
    if (data.result != RailResult.kSuccess)
    {
      UnityEngine.Debug.LogError((object) ("OnRailEvent failed, event_id = " + event_id.ToString()));
    }
    else
    {
      if (event_id != RAILEventID.kRailEventSystemStateChanged)
        return;
      RailSystemStateChanged systemStateChanged = (RailSystemStateChanged) data;
      if (systemStateChanged.state != RailSystemState.kSystemStatePlatformOffline && systemStateChanged.state != RailSystemState.kSystemStatePlatformExit)
        return;
      Application.Quit();
    }
  }

  private void OnAddictiontEvent(RAILEventID event_id, EventBase data)
  {
    if (data.result != RailResult.kSuccess)
    {
      UnityEngine.Debug.LogError((object) ("OnAddictiontEvent failed, event_id = " + event_id.ToString()));
    }
    else
    {
      if (event_id != RAILEventID.kRailEventAntiAddictionCustomizeAntiAddictionActions)
        return;
      RailCustomizeAntiAddictionActions addictionActions = (RailCustomizeAntiAddictionActions) data;
      UnityEngine.Debug.Log((object) ("WeGame platform state = " + addictionActions.anti_addiction_actions));
      JsonData jsonData1 = JsonMapper.ToObject(addictionActions.anti_addiction_actions)["actions"];
      string message = "";
      this.AddictionTipsOpenduration = 0.0f;
      this.AddictionTipsQuitGame = false;
      for (int index = 0; index < jsonData1.Count; ++index)
      {
        JsonData jsonData2 = jsonData1[index]["action"];
        JsonData jsonData3 = jsonData2["type"];
        int num = (int) jsonData3["id"];
        string str1 = (string) jsonData3["name"];
        if (num == 1)
        {
          string str2 = (string) jsonData2["title"];
          message = (string) jsonData2["content"];
          this.AddictionTipsOpenduration = (float) (int) jsonData2["display_duration_seconds"];
          this.AddictionTipsOpenduration = 10f;
        }
        if (num == 2)
          this.AddictionTipsQuitGame = true;
      }
      this.AddictionTipsOpen = true;
      this.AddictionTipsOpenTime = 0.0f;
      LuaCSharpBridgeUtil.ShowTips(message, true, TipType.Tips, (Action) (() =>
      {
        this.AddictionTipsOpen = false;
        if (!this.AddictionTipsQuitGame)
          return;
        Application.Quit();
      }), (Action) null);
    }
  }

  public override void Login()
  {
    if (!this.initialized_)
      return;
    IRailPlayer railPlayer = rail_api.RailFactory().RailPlayer();
    this.railID = railPlayer.GetRailID().ToString();
    string user_data = "";
    if (railPlayer.AsyncAcquireSessionTicket(user_data) == RailResult.kSuccess)
      return;
    GlobalEvent.DispatchEvent("SdkCancelLoginEvent");
  }

  public override string GetPlayerName()
  {
    string name = string.Empty;
    int playerName = (int) rail_api.RailFactory().RailPlayer().GetPlayerName(out name);
    return name;
  }

  public void OnTicketEvent(RAILEventID event_id, EventBase data)
  {
    if (data.result != RailResult.kSuccess)
    {
      UnityEngine.Debug.LogError((object) ("OnTicketEvent failed, event_id = " + event_id.ToString()));
      GlobalEvent.DispatchEvent("SdkCancelLoginEvent");
    }
    else if (event_id == RAILEventID.kRailEventSessionTicketGetSessionTicket)
    {
      string ticket = ((AcquireSessionTicketResponse) data).session_ticket.ticket;
      UnityEngine.Debug.Log((object) $"railID={this.railID}=ticket={ticket}");
      if (!string.IsNullOrEmpty(this.railID) && !string.IsNullOrEmpty(ticket))
        GlobalEvent.DispatchEvent("SdkGetTokenEvent", (object) 13, (object) this.railID, (object) ticket);
      else
        GlobalEvent.DispatchEvent("SdkCancelLoginEvent");
    }
    else
      GlobalEvent.DispatchEvent("SdkCancelLoginEvent");
  }

  public override bool HasPay() => true;

  public override void SdkPay(string Id, string outOrderNo, Action<bool, int> _action)
  {
    if (!this.initialized_)
      return;
    this.action = _action;
    RailResult railResult = rail_api.RailFactory().RailInGameStorePurchaseHelper().AsyncShowPaymentWindow(outOrderNo, "");
    if (railResult == RailResult.kSuccess)
      return;
    this.action(false, (int) railResult);
  }

  public void OnPaymentWindowDisplayeEvent(RAILEventID event_id, EventBase data)
  {
  }

  public void OnPaymentWindowColseEvent(RAILEventID event_id, EventBase data)
  {
    this.action(false, (int) data.result);
  }

  public void OnPaymentResultEvent(RAILEventID event_id, EventBase data)
  {
    this.action(false, (int) data.result);
  }
}
