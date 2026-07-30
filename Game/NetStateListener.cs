// Decompiled with JetBrains decompiler
// Type: NetStateListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Threading;
using System.Threading.Tasks;
using TPS.Net;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class NetStateListener : MonoBehaviour
{
  private string host = NetworkManager.LoginIP;
  private Ping pinger;
  private NetStateListener.Netstates currState;
  private Image showTag;
  private static string tagClr = "#5C7E46";
  private static float tagValue = 1f;
  private static bool isValueChanged = true;
  private int pingCount;
  private bool bValid = true;
  private static CancellationTokenSource source;

  private void Awake()
  {
    this.showTag = this.GetComponent<Image>();
    NetStateListener.source = new CancellationTokenSource();
  }

  private void Start()
  {
    this.pinger = new Ping();
    this.pinger.PingCompleted += (PingCompletedEventHandler) ((s, e) =>
    {
      --this.pingCount;
      if (e.Cancelled)
        UnityEngine.Debug.LogWarning((object) "Ping canceled.");
      else if (e.Error != null)
      {
        UnityEngine.Debug.LogWarning((object) ("Ping error: " + e.Error.ToString()));
      }
      else
      {
        PingReply reply = e.Reply;
        if (reply == null)
          return;
        if (reply.Status == IPStatus.Success)
        {
          UnityEngine.Debug.LogWarning((object) $"RoundTrip time: {reply.RoundtripTime} ms");
          this.CheckState((int) reply.RoundtripTime);
        }
        else
          UnityEngine.Debug.LogWarning((object) $"Ping failed. Status: {reply.Status} ---  {this.host}");
      }
    });
    new Task((Action) (() =>
    {
      while (this.bValid)
      {
        Stopwatch stopwatch = Stopwatch.StartNew();
        this.PingServer();
        stopwatch.Stop();
        long millisecondsTimeout = 1000L - stopwatch.ElapsedMilliseconds;
        if (millisecondsTimeout > 0L)
          Thread.Sleep((int) millisecondsTimeout);
      }
    })).Start();
  }

  private void PingServer() => this.pinger.SendAsync(this.host, 120, (object) null);

  private void CheckState(int roundtripTime)
  {
    NetStateListener.Netstates netstates = roundtripTime > 50 ? (roundtripTime > 100 ? NetStateListener.Netstates.Bad : NetStateListener.Netstates.Normal) : NetStateListener.Netstates.Good;
    if (this.currState == netstates)
      return;
    this.currState = netstates;
    switch (netstates)
    {
      case NetStateListener.Netstates.Bad:
        NetStateListener.tagValue = 0.33f;
        NetStateListener.tagClr = "#A60000";
        break;
      case NetStateListener.Netstates.Normal:
        NetStateListener.tagValue = 0.66f;
        NetStateListener.tagClr = "#A4883C";
        break;
      case NetStateListener.Netstates.Good:
        NetStateListener.tagValue = 1f;
        NetStateListener.tagClr = "#5C7E46";
        break;
    }
    NetStateListener.isValueChanged = true;
  }

  private void SetState()
  {
    if (NetStateListener.source.IsCancellationRequested || !this.bValid)
      return;
    this.showTag.fillAmount = NetStateListener.tagValue;
    Color color;
    ColorUtility.TryParseHtmlString(NetStateListener.tagClr, out color);
    this.showTag.color = color;
  }

  private void Update()
  {
    if (!NetStateListener.isValueChanged)
      return;
    this.SetState();
    NetStateListener.isValueChanged = false;
  }

  private void OnDestroy()
  {
    this.bValid = false;
    NetStateListener.source.SafeCancel();
  }

  private enum Netstates
  {
    Bad,
    Normal,
    Good,
  }
}
