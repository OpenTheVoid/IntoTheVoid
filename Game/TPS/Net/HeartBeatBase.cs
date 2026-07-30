// Decompiled with JetBrains decompiler
// Type: TPS.Net.HeartBeatBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Threading;
using UnityEngine;

#nullable disable
namespace TPS.Net;

public class HeartBeatBase
{
  public static int ReceiveThreadSleepTime = 250;
  public static int SendThreadSleepTime = 250;
  private float m_heatBeatReceiveSpaceTime = 1500f;
  private float m_receiveHeatBeatTimer;
  private Thread reciveHBThread;
  private bool isInit;

  public float HeatBeatReciveSpaceTime
  {
    get => this.m_heatBeatReceiveSpaceTime;
    set
    {
      this.m_heatBeatReceiveSpaceTime = value;
      if ((double) this.m_heatBeatReceiveSpaceTime < 0.0)
        this.m_heatBeatReceiveSpaceTime = 1500f;
      this.ResetReceviceTimer();
    }
  }

  public virtual void Init(int spaceTime)
  {
    this.isInit = true;
    this.HeatBeatReciveSpaceTime = (float) spaceTime;
    this.ResetReceviceTimer();
    this.reciveHBThread = new Thread(new ThreadStart(this.ReciveHBDealThread));
    this.reciveHBThread.Name = "HeartBeatThread";
    this.reciveHBThread.IsBackground = true;
    this.reciveHBThread.Start();
  }

  private void ReciveHBDealThread()
  {
    while (this.isInit)
    {
      try
      {
        if (NetworkManager.GetHeartBeatMessage())
        {
          this.ResetReceviceTimer();
          this.SendHeartBeatMessage();
        }
        else
          this.m_receiveHeatBeatTimer -= (float) HeartBeatBase.ReceiveThreadSleepTime;
        if ((double) this.m_receiveHeatBeatTimer <= 0.0)
        {
          NetworkManager.DisConnect();
          break;
        }
        Thread.Sleep(HeartBeatBase.ReceiveThreadSleepTime);
      }
      catch (ThreadInterruptedException ex)
      {
        break;
      }
      catch (ThreadAbortException ex)
      {
        Debug.LogError((object) ("心跳 Abrot" + ex.Message));
      }
      catch (Exception ex)
      {
        Debug.LogError((object) ("心跳线程异常" + ex.Message));
      }
    }
  }

  public virtual void Dispose()
  {
    this.isInit = false;
    if (this.reciveHBThread == null)
      return;
    this.reciveHBThread.Interrupt();
    this.reciveHBThread = (Thread) null;
  }

  public virtual bool IsHeartBeatMessage(NetWorkMessage msg) => msg.packType == 3;

  protected virtual void SendHeartBeatMessage()
  {
    NetworkManager.SendMessage((byte[]) null, PacketType.Heartbeat);
  }

  private void ResetReceviceTimer()
  {
    this.m_receiveHeatBeatTimer = this.m_heatBeatReceiveSpaceTime * 2f;
  }
}
