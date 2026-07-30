// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SightInstance
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime.Skill;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SightInstance
{
  private int _resID;
  private SightType _sightType;
  private Transform _parent;
  private SightComponentCache _componentCache;
  private CharacterUnit _characterUnit;
  private WeaponAsset _weaponAsset;
  private CommonEntityData _crossHairEntityData;
  private bool _isLoading;
  private int _pendingResID = -1;
  private bool _eventsRegistered;

  public bool IsValid { get; private set; }

  public bool IsActive { get; private set; }

  public SightInstance(int resID, SightType sightType, Transform parent)
  {
    this._resID = resID;
    this._sightType = sightType;
    this._parent = parent;
    this._componentCache = new SightComponentCache();
  }

  public void Initialize()
  {
    this.RegisterEvents();
    this.LoadSightEntity();
  }

  public void UpdateCharacterData(CharacterUnit characterUnit)
  {
    if (characterUnit == null || (UnityEngine.Object) characterUnit.beObject?.weaponObjectAsset == (UnityEngine.Object) null)
    {
      this.IsValid = false;
    }
    else
    {
      int num = this._sightType == SightType.Focus ? characterUnit.weaponSht.AimFocusUI : characterUnit.weaponSht.AimUI;
      if (num <= 0)
      {
        this.IsValid = false;
      }
      else
      {
        if (this._characterUnit != null)
          Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillUnitBase>((object) this._characterUnit, "OnSkillStart", new Action<SkillUnitBase>(this.OnSkillStart));
        this._characterUnit = characterUnit;
        this._weaponAsset = (WeaponAsset) characterUnit.beObject.weaponObjectAsset;
        Opsive.Shared.Events.EventHandler.RegisterEvent<SkillUnitBase>((object) characterUnit, "OnSkillStart", new Action<SkillUnitBase>(this.OnSkillStart));
        this._componentCache.UpdateConfiguration(this._weaponAsset, this._sightType, this._characterUnit);
        this._componentCache.SetFocusScale(this._sightType == SightType.Focus ? characterUnit.characterSht.FocusScale : 1f);
        if (this._resID != num)
        {
          this._resID = num;
          this.LoadSightEntity();
        }
        else if ((UnityEngine.Object) this._weaponAsset != (UnityEngine.Object) null && !this._weaponAsset.isCreateNew && this._componentCache != null)
          this._componentCache.InitializeWeaponStateUI(this._weaponAsset.weaponStateControlArray);
        this.IsValid = true;
      }
    }
  }

  public void UpdateCrossHairScale()
  {
    if (!this.IsValid || !this.IsActive)
      return;
    this._componentCache?.UpdateCrossHairScale();
  }

  private void LoadSightEntity()
  {
    if (this._isLoading)
    {
      this._pendingResID = this._resID;
    }
    else
    {
      this._isLoading = true;
      this._pendingResID = -1;
      this.CleanOldEntity();
      this._crossHairEntityData = EntityExtension.ShowCommonEntity(this._resID, new TPSFramework.CreateBeObjectSuccessCallback(this.OnEntityLoaded));
    }
  }

  private void OnEntityLoaded(CommonEntityObject entityGameObject)
  {
    if ((UnityEngine.Object) entityGameObject == (UnityEngine.Object) null)
    {
      this._isLoading = false;
    }
    else
    {
      this._componentCache.CacheComponents(entityGameObject, this._parent);
      this._componentCache.ResetTransformState();
      if ((UnityEngine.Object) this._weaponAsset != (UnityEngine.Object) null && !this._weaponAsset.isCreateNew)
        this._componentCache.InitializeWeaponStateUI(this._weaponAsset.weaponStateControlArray);
      this.OnSightLoaded();
      this._isLoading = false;
      if (this._pendingResID <= 0)
        return;
      int pendingResId = this._pendingResID;
      this._pendingResID = -1;
      this._resID = pendingResId;
      this.LoadSightEntity();
    }
  }

  private void OnSightLoaded()
  {
    if (this._sightType == SightType.Focus)
    {
      this._componentCache.PlayExitAnimation();
      this.SetActive(false);
    }
    else
      this.SetActive(true);
    this.IsValid = true;
  }

  public void UpdateState(AimFocus.UIState state)
  {
    if (!this.IsValid)
      return;
    if (this._sightType == SightType.Normal)
      this.UpdateNormalSightState(state);
    else if (this._sightType == SightType.Focus)
      this.UpdateFocusSightState(state);
    this._componentCache.UpdateCrossHairScale();
    this._componentCache.UpdateWeaponStateUI();
  }

  private void UpdateNormalSightState(AimFocus.UIState state)
  {
    if (state.HasFlag((Enum) AimFocus.UIState.FocusState))
      this.SetActive(false);
    else if (state.HasFlag((Enum) AimFocus.UIState.Reload) || state.HasFlag((Enum) AimFocus.UIState.OutOfRange))
    {
      this.SetActive(false);
    }
    else
    {
      this._componentCache.PlayFocusAnimation(state.HasFlag((Enum) AimFocus.UIState.Focus));
      this.SetActive(true);
    }
  }

  private void UpdateFocusSightState(AimFocus.UIState state)
  {
    if (!state.HasFlag((Enum) AimFocus.UIState.FocusState))
    {
      this.SetActive(false);
      this._componentCache.PlayFadeAnimation(false);
    }
    else if (state.HasFlag((Enum) AimFocus.UIState.Reload) || state.HasFlag((Enum) AimFocus.UIState.OutOfRange))
    {
      this.SetActive(false);
      this._componentCache.PlayFadeAnimation(false);
    }
    else
    {
      this._componentCache.PlayFocusAnimation(state.HasFlag((Enum) AimFocus.UIState.Focus));
      this.SetActive(true);
      this._componentCache.PlayFadeAnimation(true);
    }
  }

  public void SetActive(bool active)
  {
    if (this._componentCache == null)
      return;
    this.IsActive = active;
    this._componentCache.SetActive(active);
  }

  public float GetCrossHairAimRadius() => this._componentCache.GetCrossHairAimRadius();

  private void OnSkillStart(SkillUnitBase skill)
  {
    if (this._characterUnit == null || skill.ExcelID != this._characterUnit.GetSkillID(SkillIndex.Skill_N))
      return;
    this._componentCache.PlayFireAnimation();
  }

  private void RegisterEvents()
  {
    if (this._eventsRegistered)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<CrossHairScale_VFX>("UISetCrossHairsScale", new Action<CrossHairScale_VFX>(this.OnSetCrossHairsScale));
    Opsive.Shared.Events.EventHandler.RegisterEvent<CrossHairRotate_VFX>("UISetCrossHairsRotate", new Action<CrossHairRotate_VFX>(this.OnSetCrossHairsRotate));
    this._eventsRegistered = true;
  }

  private void UnregisterEvents()
  {
    if (!this._eventsRegistered)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CrossHairScale_VFX>("UISetCrossHairsScale", new Action<CrossHairScale_VFX>(this.OnSetCrossHairsScale));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CrossHairRotate_VFX>("UISetCrossHairsRotate", new Action<CrossHairRotate_VFX>(this.OnSetCrossHairsRotate));
    if (this._characterUnit != null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillUnitBase>((object) this._characterUnit, "OnSkillStart", new Action<SkillUnitBase>(this.OnSkillStart));
    this._eventsRegistered = false;
  }

  private void OnSetCrossHairsScale(CrossHairScale_VFX vfx)
  {
    if (!this.IsValid || !this.IsActive)
      return;
    this._componentCache.SetCrossHairsScale(vfx);
  }

  private void OnSetCrossHairsRotate(CrossHairRotate_VFX vfx)
  {
    if (!this.IsValid || !this.IsActive)
      return;
    this._componentCache.SetCrossHairsRotate(vfx);
  }

  private void CleanOldEntity()
  {
    if (this._crossHairEntityData != null)
    {
      EntityExtension.HideEntityWithLoading(this._crossHairEntityData.Id);
      this._crossHairEntityData = (CommonEntityData) null;
    }
    this._componentCache.Clean();
    this.IsValid = false;
  }

  public void Dispose()
  {
    this.UnregisterEvents();
    this.CleanOldEntity();
    this._componentCache?.Dispose();
    this._componentCache = (SightComponentCache) null;
  }
}
