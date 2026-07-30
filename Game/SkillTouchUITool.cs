// Decompiled with JetBrains decompiler
// Type: SkillTouchUITool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2;
using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (TouchButton))]
public class SkillTouchUITool : BtnUITool
{
  [SerializeField]
  private bool needListenerBuffEvent;
  [SerializeField]
  private SkillUIBuffConfig uiBuffConfig;

  protected override void Start()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.gameObject, "SkillBtnDown", new Action<bool>(this.ButtonDown));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.gameObject, "SkillBtnUp", new Action<bool>(this.BtnUp));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.gameObject, "SkillBtnLongPress", new Action<bool>(this.BtnLongPress));
    if (!this.needListenerBuffEvent)
      return;
    SkillUIBuffConfig uiBuffConfig = this.uiBuffConfig;
    if ((uiBuffConfig != null ? (uiBuffConfig.Valid ? 1 : 0) : 0) == 0)
      return;
    this.uiBuffConfig.StartListenerBuffEvent();
  }

  private void ButtonDown(bool isTrue)
  {
    this.Play(isTrue ? BtnUIState.TriggerBtnDownValid : BtnUIState.TriggerBtnDownUnvalid);
  }

  private void BtnUp(bool isTrue)
  {
  }

  private void BtnLongPress(bool isTrue)
  {
    this.Play(isTrue ? BtnUIState.TriggerBtnLongPressValid : BtnUIState.TriggerBtnLongPressUnvalid);
  }

  protected override void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.gameObject, "SkillBtnDown", new Action<bool>(this.ButtonDown));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.gameObject, "SkillBtnUp", new Action<bool>(this.BtnUp));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.gameObject, "SkillBtnLongPress", new Action<bool>(this.BtnLongPress));
    if (!this.needListenerBuffEvent)
      return;
    SkillUIBuffConfig uiBuffConfig = this.uiBuffConfig;
    if ((uiBuffConfig != null ? (uiBuffConfig.Valid ? 1 : 0) : 0) == 0)
      return;
    this.uiBuffConfig.OnDestroyComponent();
  }

  public void StateChange(int skillID, BeUnit beUnit)
  {
  }
}
