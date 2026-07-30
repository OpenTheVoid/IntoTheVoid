// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AimFocus
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character.Abilities;
using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class AimFocus : MonoBehaviour
{
  private BeUnit _aimTarget;
  private BeUnit _outOfRangeTarget;
  private ReloadUI m_ReloadUI;
  private HitCross m_HitCross;
  private OutOfRange m_OutOfRange;
  private FocusGearHint m_FocusGearHint;
  private AimFocus.UIState m_UIState;
  private float fireTimer;

  public void Awake()
  {
    Transform parent = this.transform.Find("Sights");
    if ((bool) (UnityEngine.Object) parent)
      Singleton<SightManager>.instance.SetSightParent(parent);
    Transform transform1 = this.transform.Find("Reload");
    if ((UnityEngine.Object) transform1 != (UnityEngine.Object) null)
    {
      this.m_ReloadUI = new ReloadUI();
      this.m_ReloadUI.Init(transform1);
    }
    Transform transform2 = this.transform.Find("OutDistanceUI");
    if ((UnityEngine.Object) transform2 != (UnityEngine.Object) null)
    {
      this.m_OutOfRange = new OutOfRange();
      this.m_OutOfRange.Init(transform2);
    }
    Transform transform3 = this.transform.Find("BeHitCross");
    if ((UnityEngine.Object) transform3 != (UnityEngine.Object) null)
    {
      this.m_HitCross = new HitCross();
      this.m_HitCross.Init(transform3);
    }
    Transform transform4 = this.transform.Find("SwitchFocusTips");
    if (!((UnityEngine.Object) transform4 != (UnityEngine.Object) null))
      return;
    this.m_FocusGearHint = new FocusGearHint();
    this.m_FocusGearHint.Init(transform4);
  }

  public void OnEnable() => this.RegisterEvent();

  public void OnDisable() => this.UnregisterEvent();

  private void OnDestroy()
  {
    Singleton<SightManager>.GetInstance().OnDestroy();
    this.m_ReloadUI?.UnInit();
    this.m_ReloadUI = (ReloadUI) null;
    this.m_HitCross?.UnInit();
    this.m_HitCross = (HitCross) null;
    this.m_OutOfRange?.UnInit();
    this.m_OutOfRange = (OutOfRange) null;
    this.m_FocusGearHint?.UnInit();
    this.m_FocusGearHint = (FocusGearHint) null;
  }

  private void RegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<SelfUnit>("OnLoadWeaponAsset", new Action<SelfUnit>(this.ReplaceData));
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit, BeUnit>("UIOnAimFocus", new Action<BeUnit, BeUnit>(this.SetTargets));
    this.m_ReloadUI?.RegisterEvent();
    this.m_HitCross?.RegisterEvent();
  }

  private void UnregisterEvent()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<SelfUnit>("OnLoadWeaponAsset", new Action<SelfUnit>(this.ReplaceData));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit, BeUnit>("UIOnAimFocus", new Action<BeUnit, BeUnit>(this.SetTargets));
    this.m_ReloadUI?.UnregisterEvent();
    this.m_HitCross?.UnregisterEvent();
  }

  private void ReplaceData(SelfUnit charaUnit)
  {
    if (charaUnit == null || charaUnit != Singleton<CharacterManager>.instance.Character)
      return;
    Singleton<SightManager>.instance?.SwitchSightForCharacter((CharacterUnit) charaUnit);
    this.m_ReloadUI?.ReplaceData((CharacterUnit) charaUnit);
    this.m_HitCross?.ReplaceData((CharacterUnit) charaUnit);
  }

  public float GetCrossHairAimRadius()
  {
    if (this.m_UIState.HasFlag((Enum) AimFocus.UIState.FocusState))
    {
      SightManager instance = Singleton<SightManager>.instance;
      return instance == null ? 0.0f : instance.GetCurrentFocusCrossHairAimRadius();
    }
    SightManager instance1 = Singleton<SightManager>.instance;
    return instance1 == null ? 0.0f : instance1.GetCurrentCrossHairAimRadius();
  }

  private void SetTargets(BeUnit target, BeUnit outOfRangeTarget)
  {
    this._aimTarget = target;
    this._outOfRangeTarget = outOfRangeTarget;
  }

  private void LateUpdate()
  {
    this.m_UIState = AimFocus.UIState.None;
    if ((UnityEngine.Object) this._aimTarget?.beObject != (UnityEngine.Object) null)
      this.m_UIState |= AimFocus.UIState.Focus;
    else if ((UnityEngine.Object) this._outOfRangeTarget?.beObject != (UnityEngine.Object) null)
      this.m_UIState |= AimFocus.UIState.OutOfRange;
    ReloadUI reloadUi = this.m_ReloadUI;
    if ((reloadUi != null ? (reloadUi.isReload ? 1 : 0) : 0) != 0)
      this.m_UIState |= AimFocus.UIState.Reload;
    SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
    if ((UnityEngine.Object) characterObj != (UnityEngine.Object) null)
    {
      FocusState focusStateAbility = characterObj.FocusStateAbility;
      if (focusStateAbility is { IsEffect: true } && Singleton<SightManager>.instance?.HasValidFocusSight() == true)
        this.m_UIState |= AimFocus.UIState.FocusState;
    }
    this.UpdateState(this.m_UIState);
  }

  private void UpdateState(AimFocus.UIState state)
  {
    Singleton<SightManager>.instance?.UpdateSightState(state);
    this.m_OutOfRange?.ChangeState(state);
  }

  [Flags]
  public enum UIState
  {
    None = 0,
    Focus = 1,
    Reload = 4,
    FocusState = 8,
    OutOfRange = 16, // 0x00000010
  }
}
