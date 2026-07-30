// Decompiled with JetBrains decompiler
// Type: ChallengeCountdownComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using Opsive.Shared.Events;
using System;
using TMPro;
using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
public class ChallengeCountdownComponent : EntityComponentBase
{
  public SharedPInt UIPrefab;
  public SharedPInt R_RemainSeconds;
  private ChallengeCountdownComponent.TimerKeeper _timerKeep;

  public override void OnAwake(int uid)
  {
    this.R_RemainSeconds?.SafeSetReferenceID(uid);
    this.UIPrefab?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    ChallengeCountdownComponent countdownComponent = ReferencePool.Acquire<ChallengeCountdownComponent>();
    countdownComponent.R_RemainSeconds = this.R_RemainSeconds?.Copy();
    countdownComponent.UIPrefab = this.UIPrefab?.Copy();
    return (IComponent) countdownComponent;
  }

  public override void Clear()
  {
    SharedPInt rRemainSeconds = this.R_RemainSeconds;
    if (rRemainSeconds != null)
      ((IReference) rRemainSeconds).Release();
    SharedPInt uiPrefab = this.UIPrefab;
    if (uiPrefab == null)
      return;
    ((IReference) uiPrefab).Release();
  }

  public override bool OnEnter()
  {
    this.CountdownComponent_OnEnter(this);
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    this.CountdownComponent_OnOnExit();
    return base.OnExit();
  }

  private void CountdownComponent_OnEnter(ChallengeCountdownComponent com)
  {
  }

  private void DispatchTimerEvent(float remainTime)
  {
    this.R_RemainSeconds.Value = (int) remainTime;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<float>("OnChallengeTimer", remainTime);
  }

  private void CountdownComponent_OnOnExit()
  {
    if (this._timerKeep == null)
      return;
    this._timerKeep.Dispose();
    this._timerKeep = (ChallengeCountdownComponent.TimerKeeper) null;
  }

  public class TimerKeeper
  {
    private readonly Transform _entity;
    private float _remainMs;
    private readonly float _lifeTime;
    private readonly int _uiPrefab;
    private Action<float> _passAction;
    private CoroutineHandle _timer;
    private BaseObject _ui;

    public TimerKeeper(float liftTime, int uiPrefab, Transform entity, Action<float> passAction = null)
    {
      this._lifeTime = liftTime;
      this._uiPrefab = uiPrefab;
      this._entity = entity;
      this._passAction = passAction;
    }

    public void StartCalculateTime()
    {
      this._remainMs = this._lifeTime;
      EntityExtension.ShowCommonEntity(this._uiPrefab, (TPSFramework.CreateBeObjectSuccessCallback) (ui =>
      {
        this._ui = (BaseObject) ui;
        this._ui.transform.SetParent(this._entity);
        TextMeshPro text = this._ui.transform.GetComponent<TextMeshPro>();
        this._ui.transform.localPosition = new Vector3(0.0f, 3.5f, 0.0f);
        WorldUILookAtCamera component = this._ui.transform.GetComponent<WorldUILookAtCamera>();
        if ((UnityEngine.Object) component != (UnityEngine.Object) null)
          component.SetCamera(Singleton<CameraManager>.instance.MainCamera.transform);
        this._timer = Timing.CallPeriodically(this._lifeTime, 0.0f, new Action(ONUpdate));

        void ONUpdate()
        {
          this._remainMs -= Time.deltaTime * 1000f;
          this._remainMs = Mathf.Clamp(this._remainMs, 0.0f, this._lifeTime);
          if ((bool) (UnityEngine.Object) this._ui)
            text.text = TimeSpan.FromMilliseconds((double) this._remainMs).ToString("mm\\:ss\\:ff");
          Action<float> passAction = this._passAction;
          if (passAction == null)
            return;
          passAction(this._remainMs);
        }
      }));
    }

    public void Dispose()
    {
      if ((UnityEngine.Object) this._ui != (UnityEngine.Object) null)
        EntityExtension.HideCommonEntity(this._ui);
      Timing.KillCoroutines(this._timer);
      this._passAction = (Action<float>) null;
    }
  }
}
