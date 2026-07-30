// Decompiled with JetBrains decompiler
// Type: UIProgressArrowGuid
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class UIProgressArrowGuid : IUIArrowGuidExt
{
  private Image progressBar;
  private Image targetIamge;
  private Animator animator;
  public float targetVal;
  public float currentVal;
  private EntityUnit entity;

  public UIProgressArrowGuid(EntityUnit entity) => this.entity = entity;

  public void OnProgressUpdate(float cur, int tar)
  {
    this.targetVal = (float) tar;
    this.currentVal = cur;
  }

  private void OnProgressColorUpdate(Color color)
  {
    if (!((UnityEngine.Object) this.targetIamge != (UnityEngine.Object) null))
      return;
    this.targetIamge.color = color;
  }

  private void OnCaptureFinish(bool isPlayerComplete)
  {
    if (!((UnityEngine.Object) this.animator != (UnityEngine.Object) null))
      return;
    if (isPlayerComplete)
      this.animator.Play("PlayerComplete");
    else
      this.animator.Play("EnemyComplete");
  }

  public void Init(Transform parent)
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<float, int>((object) this.entity, "MapGuidProgressUpdate", new Action<float, int>(this.OnProgressUpdate));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Color>((object) this.entity, "MapGuidDominatorChange", new Action<Color>(this.OnProgressColorUpdate));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.entity, "MapGuidCaptureFinish", new Action<bool>(this.OnCaptureFinish));
    this.progressBar = parent.Find("ProgressBar").GetComponent<Image>();
    this.targetIamge = parent.Find("Target/Target").GetComponent<Image>();
    this.animator = parent.GetComponent<Animator>();
  }

  public void Tick()
  {
    if ((double) this.targetVal == 0.0)
      this.progressBar.fillAmount = 0.0f;
    else
      this.progressBar.fillAmount = this.currentVal / this.targetVal;
  }

  public void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<float, int>((object) this.entity, "MapGuidProgressUpdate", new Action<float, int>(this.OnProgressUpdate));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Color>((object) this.entity, "MapGuidProgressColorUpdate", new Action<Color>(this.OnProgressColorUpdate));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.entity, "MapGuidCaptureFinish", new Action<bool>(this.OnCaptureFinish));
  }
}
