// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ReloadUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using Opsive.Shared.Events;
using System;
using TPSData;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace TPS.RunTime;

public class ReloadUI
{
  private CharacterUnit m_CharacterUnit;
  private WeaponSht m_WeaponSht;
  private GameObject reloadObj;
  private Image img_reload;
  private Tweener reloadTween;

  public bool isReload { get; private set; }

  public void Init(Transform transform)
  {
    this.reloadObj = transform.gameObject;
    this.SetActive(false);
    if (!(bool) (UnityEngine.Object) this.reloadObj)
      return;
    this.img_reload = this.reloadObj.transform.Find("Foreground")?.GetComponent<Image>();
  }

  public void UnInit()
  {
    if (this.reloadTween != null && TweenExtensions.IsActive((Tween) this.reloadTween))
      TweenExtensions.Kill((Tween) this.reloadTween);
    this.reloadTween = (Tweener) null;
  }

  public void RegisterEvent()
  {
  }

  public void UnregisterEvent()
  {
  }

  private void OnCharacterChange(CharacterUnit nextChara)
  {
    if (this.m_CharacterUnit == null)
    {
      this.m_CharacterUnit = nextChara;
      this.m_WeaponSht = nextChara.weaponSht;
      if (this.m_WeaponSht.ReloadUI == 0)
        return;
      Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) nextChara, "ReloadAbility", new Action<bool>(this.ReloadActive));
    }
    else
    {
      if (this.m_CharacterUnit == nextChara)
        return;
      Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_CharacterUnit, "ReloadAbility", new Action<bool>(this.ReloadActive));
      this.m_CharacterUnit = nextChara;
      this.m_WeaponSht = nextChara.weaponSht;
      if (this.m_WeaponSht.ReloadUI == 0)
        return;
      Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) nextChara, "ReloadAbility", new Action<bool>(this.ReloadActive));
    }
  }

  public void ReplaceData(CharacterUnit characterUnit)
  {
    this.OnCharacterChange(characterUnit);
    this.ReloadActive(false);
  }

  private void SetActive(bool active)
  {
    if (!(bool) (UnityEngine.Object) this.reloadObj)
      return;
    this.reloadObj.UICustomActive(active);
  }

  private void ReloadActive(bool active)
  {
    this.isReload = active;
    this.SetActive(active);
    if (this.reloadTween != null && TweenExtensions.IsActive((Tween) this.reloadTween))
      TweenExtensions.Kill((Tween) this.reloadTween);
    this.reloadTween = (Tweener) null;
    if (!active)
      return;
    this.ReloadTweenPlayOnce();
  }

  private void ReloadTweenPlayOnce()
  {
    float duration = (float) ((double) this.m_CharacterUnit.GetAttrValue(AttributeType.ReloadTime, AttributeStateType.Final, false) * (double) this.m_WeaponSht.RealReloadRatio / 1000.0);
    if ((double) duration > 0.0)
    {
      this.reloadTween = TweenSettingsExtensions.SetAutoKill<Tweener>(TweenSettingsExtensions.OnComplete<Tweener>(DOTween.To((DOSetter<float>) (x => this.img_reload.fillAmount = x), 0.0f, 1f, duration), (TweenCallback) (() =>
      {
        this.SetActive(false);
        this.isReload = false;
      })), false);
      TweenExtensions.Play<Tweener>(this.reloadTween);
    }
    else
    {
      this.SetActive(false);
      this.isReload = false;
    }
  }
}
