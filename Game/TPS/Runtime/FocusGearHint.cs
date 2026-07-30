// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.FocusGearHint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TMPro;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class FocusGearHint
{
  private GameObject focusGearHint;
  private TMP_Text text;
  private bool oldActive;

  public void Init(Transform transform)
  {
    this.focusGearHint = transform.gameObject;
    this.focusGearHint.UICustomActive(false);
    this.text = transform.Find("root/Text")?.GetComponent<TMP_Text>();
    this.OnRefreshBindBtn();
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>("ShowHideFocusGearHint", new Action<bool>(this.SetActive));
    Opsive.Shared.Events.EventHandler.RegisterEvent("UpdateBindButton", new Action(this.OnRefreshBindBtn));
  }

  public void UnInit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent("UpdateBindButton", new Action(this.OnRefreshBindBtn));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>("ShowHideFocusGearHint", new Action<bool>(this.SetActive));
  }

  private void SetActive(bool active)
  {
    if ((UnityEngine.Object) this.focusGearHint == (UnityEngine.Object) null || this.oldActive == active)
      return;
    this.oldActive = active;
    this.focusGearHint.UICustomActive(active);
  }

  private void OnRefreshBindBtn()
  {
    GameSettingKeyboard.KeyboardSetData data;
    if (!Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(SkillConfig.CustomKeyboardType.Skill_FocusGear, out data))
      return;
    this.text.text = ButtonMask.GetTextStr(43140667, ButtonMask.GetContent(SkillConfig.GetKeyboardMap(data.key1)));
  }
}
