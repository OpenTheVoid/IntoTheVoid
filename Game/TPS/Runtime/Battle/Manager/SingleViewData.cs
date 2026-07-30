// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.Manager.SingleViewData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;

#nullable disable
namespace TPS.RunTime.Battle.Manager;

internal class SingleViewData : IReference
{
  private float calTime;
  private CoroutineHandle timeHandler;
  private CoroutineHandle handle;
  private Action<int> timerEvent;

  public int uid { get; private set; }

  public float angleNum { get; private set; }

  public void SetViewData(float angle, float time, int id, Action<int> timerEndEvent)
  {
    this.angleNum = angle;
    this.uid = id;
    this.timerEvent = timerEndEvent;
    this.ResetTimeCalculate(time);
  }

  public void ResetTimeCalculate(float time)
  {
    if (this.timeHandler.IsValid)
      Timing.KillCoroutines(this.timeHandler);
    this.calTime = time;
    this.timeHandler = Timing.CallDelayed(5f, (Action) (() =>
    {
      Action<int> timerEvent = this.timerEvent;
      if (timerEvent != null)
        timerEvent(this.uid);
      this.timerEvent = (Action<int>) null;
      this.Clear();
      ReferencePool.Release((IReference) this);
    }));
  }

  public void Clear()
  {
    this.angleNum = 0.0f;
    this.calTime = 0.0f;
    this.timerEvent = (Action<int>) null;
    Timing.KillCoroutines(this.timeHandler);
  }
}
