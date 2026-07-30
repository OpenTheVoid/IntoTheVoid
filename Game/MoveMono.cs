// Decompiled with JetBrains decompiler
// Type: MoveMono
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Opsive.Shared.Events;
using System;
using UnityEngine;

#nullable disable
public class MoveMono : MonoBehaviour
{
  public Transform StartPos;
  public Transform TargetPos;
  public Ease EaseType = Ease.Linear;
  public bool isLoop;
  public LoopType Loop;
  public float Speed = 1f;
  public int EventID;
  private Tweener tween;

  private void Start()
  {
    this.Speed = Mathf.Max(0.1f, this.Speed);
    this.RegisterEvent();
  }

  private void OnDestroy()
  {
    this.UnRegisterEvent();
    this.KillTween();
  }

  private void OnEnable() => this.RegisterEvent();

  private void OnDisable()
  {
    this.UnRegisterEvent();
    this.KillTween();
  }

  private void RegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("QuestGlobalLevelEvent", new Action<int>(this.Invoke));
  }

  private void UnRegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("QuestGlobalLevelEvent", new Action<int>(this.Invoke));
  }

  private void Invoke(int eventID)
  {
    if (this.EventID != eventID || (UnityEngine.Object) this.TargetPos == (UnityEngine.Object) null)
      return;
    Vector3 position1 = this.StartPos.position;
    Vector3 position2 = this.TargetPos.position;
    float duration = Vector3.Distance(position2, this.transform.position) / this.Speed;
    this.KillTween();
    this.tween = (Tweener) TweenSettingsExtensions.SetAutoKill<TweenerCore<Vector3, Vector3, VectorOptions>>(TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOMove(this.transform, position2, duration), this.EaseType), false);
    if (!this.isLoop)
      return;
    TweenSettingsExtensions.SetLoops<Tweener>(this.tween, -1, this.Loop);
  }

  private void KillTween()
  {
    if (this.tween != null && TweenExtensions.IsActive((Tween) this.tween))
      TweenExtensions.Kill((Tween) this.tween);
    this.tween = (Tweener) null;
  }
}
