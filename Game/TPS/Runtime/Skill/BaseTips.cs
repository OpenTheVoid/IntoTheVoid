// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.BaseTips
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace TPS.RunTime.Skill;

public abstract class BaseTips : MonoBehaviour
{
  protected GameObject timerObj;
  protected Image rate;
  protected GameObject check;
  protected TextMeshProUGUI guideTipText;
  private float currentTime;
  private CoroutineHandle timer;
  private bool playing;
  private Action ExitCallBack;

  protected float maxShowTime { get; set; }

  protected float afterInputShowTime { get; set; }

  public virtual void Enter(EnterTipsData data)
  {
    this.ExitCallBack = data.action;
    this.SetActive(true);
    this.StartTimer();
    this.SetText(data.content);
    if (!this.playing)
      this.Register();
    this.playing = true;
  }

  private void Register()
  {
  }

  private void UnRegister()
  {
  }

  public void SetText(string content) => this.guideTipText.text = content;

  private void StartTimer()
  {
    this.timerObj.CustomActive(true);
    this.check.CustomActive(false);
    this.currentTime = this.maxShowTime;
    this.rate.fillAmount = 1f;
    Timing.KillCoroutines(this.timer);
    this.timer = Timing.CallPeriodically(this.maxShowTime, 0.0f, new Action(this.updateTime), new Action(this.updateTimeFinish));
  }

  private void updateTime()
  {
    this.currentTime -= Timing.DeltaTime;
    this.rate.fillAmount = this.currentTime / this.maxShowTime;
  }

  private void updateTimeFinish()
  {
    this.rate.fillAmount = 0.0f;
    Action exitCallBack = this.ExitCallBack;
    if (exitCallBack == null)
      return;
    exitCallBack();
  }

  public void InputComplete()
  {
    this.timerObj.CustomActive(false);
    this.check.CustomActive(true);
    Timing.KillCoroutines(this.timer);
    this.currentTime = this.afterInputShowTime;
    this.maxShowTime = this.afterInputShowTime;
    this.rate.fillAmount = this.currentTime / this.maxShowTime;
    this.timer = Timing.CallDelayed(this.afterInputShowTime, new Action(this.updateTimeFinish));
  }

  public void SetActive(bool show) => this.gameObject.CustomActive(show);

  public virtual void Exit()
  {
    Timing.KillCoroutines(this.timer);
    this.SetActive(false);
    this.UnRegister();
    this.playing = false;
  }
}
