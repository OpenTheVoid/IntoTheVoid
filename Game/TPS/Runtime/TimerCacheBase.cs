// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TimerCacheBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime;

public class TimerCacheBase : ITimerCal, ILruRelease
{
  private DateTimeOffset lastExecuteTime;
  protected float MaxWaitMinutes = 5f;

  protected TimerCacheBase() => this.lastExecuteTime = DateTimeOffset.Now;

  protected virtual void UpdateAccessTime() => this.lastExecuteTime = DateTimeOffset.Now;

  public virtual bool IsTimeOut()
  {
    return DateTimeOffset.Now.Subtract(this.lastExecuteTime).TotalMinutes > (double) this.MaxWaitMinutes;
  }

  public virtual void Release()
  {
  }
}
