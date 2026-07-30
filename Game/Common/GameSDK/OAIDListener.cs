// Decompiled with JetBrains decompiler
// Type: Common.GameSDK.OAIDListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UniRx;
using UnityEngine;

#nullable disable
namespace Common.GameSDK;

public class OAIDListener : AndroidJavaProxy
{
  private IOAIDListener initListener;

  public OAIDListener(IOAIDListener updateListener)
    : base("com.jinzhangshu.common.OAIDHelper")
  {
    this.initListener = updateListener;
  }

  private void onSuccess(string oaid)
  {
    if (this.initListener == null)
      return;
    Scheduler.MainThread.Schedule((Action) (() => this.initListener?.onSuccess(oaid)));
  }

  private void onFail(string message)
  {
    if (this.initListener == null)
      return;
    Scheduler.MainThread.Schedule((Action) (() => this.initListener?.onFail(message)));
  }
}
