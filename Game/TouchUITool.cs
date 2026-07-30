// Decompiled with JetBrains decompiler
// Type: TouchUITool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2;
using MEC;
using Opsive.Shared.Events;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Input;
using System;
using System.Runtime.CompilerServices;

using TPS.RunTime;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (TouchButton))]
public class TouchUITool : BtnUITool
{
  [SerializeField]
  private string inputName;
  private ActiveInputEvent m_UpInput;
  private ActiveInputEvent m_DownInput;
  private ActiveInputEvent m_LongPressInput;
  private CoroutineHandle _timer;
  private bool isInit;
  [SerializeField]
  private bool upStopAni;

  protected override void Start()
  {
    if (string.IsNullOrEmpty(this.inputName))
      return;
    // ISSUE: method pointer
    this._timer = Timing.CallContinuously((float) int.MaxValue, new Action(this.\u003CStart\u003Eg__OnUpdate\u007C7_0));
  }

  [CompilerGenerated]
  private void \u003CStart\u003Eg__OnUpdate\u007C7_0()
  {
    if (this.isInit)
    {
      Timing.KillCoroutines(this._timer);
    }
    else
    {
      UltimateCharacterLocomotionHandler locomotionHandler = Singleton<CharacterManager>.instance.Character?.beObject?.CharacterLocomotionHandler;
      if (!((UnityEngine.Object) locomotionHandler))
        return;
      this.isInit      = true;
      this.m_DownInput = GenericObjectPool.Get<ActiveInputEvent>();
      this.m_DownInput.Initialize(ActiveInputEvent.Type.ButtonDown, this.inputName, this.inputName + "ButtonDown");
      locomotionHandler.RegisterInputEvent(this.m_DownInput);
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) locomotionHandler.gameObject, this.inputName + "ButtonDown", new Action(this.DownEvent));
      this.m_UpInput = GenericObjectPool.Get<ActiveInputEvent>();
      this.m_UpInput.Initialize(ActiveInputEvent.Type.ButtonUp, this.inputName, this.inputName + "ButtonUp");
      locomotionHandler.RegisterInputEvent(this.m_UpInput);
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) locomotionHandler.gameObject, this.inputName + "ButtonUp", new Action(this.UpEvent));
      this.m_LongPressInput = GenericObjectPool.Get<ActiveInputEvent>();
      this.m_LongPressInput.Initialize(ActiveInputEvent.Type.LongPress, this.inputName, 0.0f, false, this.inputName + "LongPress");
      locomotionHandler.RegisterInputEvent(this.m_LongPressInput);
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) locomotionHandler.gameObject, this.inputName + "LongPress", new Action(this.LongEvent));
    }
  }

  private void DownEvent() => this.Play(BtnUIState.TriggerBtnDownValid);

  private void UpEvent()
  {
    if (!this.upStopAni)
      return;
    this.StopAll();
  }

  private void LongEvent() => this.Play(BtnUIState.TriggerBtnLongPressValid);

  protected override void OnDestroy()
  {
    SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
    if (!(bool) (UnityEngine.Object) characterObj)
      return;
    UltimateCharacterLocomotionHandler locomotionHandler = characterObj.CharacterLocomotionHandler;
    if (this.m_UpInput != null)
    {
      locomotionHandler.UnregisterInputEvent(this.m_UpInput);
      GenericObjectPool.Return<ActiveInputEvent>(this.m_UpInput);
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) locomotionHandler.gameObject, this.inputName + "ButtonUp", new Action(this.UpEvent));
    }
    if (this.m_DownInput != null)
    {
      locomotionHandler.UnregisterInputEvent(this.m_DownInput);
      GenericObjectPool.Return<ActiveInputEvent>(this.m_DownInput);
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) locomotionHandler.gameObject, this.inputName + "ButtonDown", new Action(this.DownEvent));
    }
    if (this.m_LongPressInput == null)
      return;
    locomotionHandler.UnregisterInputEvent(this.m_LongPressInput);
    GenericObjectPool.Return<ActiveInputEvent>(this.m_LongPressInput);
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) locomotionHandler.gameObject, this.inputName + "LongPress", new Action(this.LongEvent));
  }
}
