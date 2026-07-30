// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SightManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SightManager : BattleSingletonBase<SightManager>
{
  [Header("准星配置")]
  [SerializeField]
  private Transform sightParent;
  [SerializeField]
  private int maxCacheSize = 10;
  private Dictionary<int, SightInstance> _sightCache = new Dictionary<int, SightInstance>();
  private SightInstance _currentNormalSight;
  private SightInstance _currentFocusSight;
  private bool _eventsRegistered;

  public override void Init()
  {
    base.Init();
    this.InitializeManager();
    Opsive.Shared.Events.EventHandler.RegisterEvent("OnCanvasRootRecycle", new Action(this.ClearAllCache));
  }

  public override void UnInit()
  {
    base.UnInit();
    this.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent("OnCanvasRootRecycle", new Action(this.ClearAllCache));
  }

  private void InitializeManager()
  {
    if (this._eventsRegistered)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<SelfUnit>("OnLoadWeaponAsset", new Action<SelfUnit>(this.OnCharacterChanged));
    this._eventsRegistered = true;
  }

  public void OnDestroy()
  {
    if (this._eventsRegistered)
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent<SelfUnit>("OnLoadWeaponAsset", new Action<SelfUnit>(this.OnCharacterChanged));
      this._eventsRegistered = false;
    }
    this.DeactivateAllSights();
    this.ClearAllCache();
  }

  private void OnCharacterChanged(SelfUnit newCharacter)
  {
    if (newCharacter == null || Singleton<CharacterManager>.instance != null && newCharacter != Singleton<CharacterManager>.instance.Character)
      this.DeactivateAllSights();
    else
      this.SwitchSightForCharacter((CharacterUnit) newCharacter);
  }

  public void SwitchSightForCharacter(CharacterUnit character)
  {
    if (character?.weaponSht == null)
    {
      this.DeactivateAllSights();
    }
    else
    {
      if (this._currentNormalSight != null)
        this._currentNormalSight.SetActive(false);
      if (this._currentFocusSight != null)
        this._currentFocusSight.SetActive(false);
      SightInstance sight1 = this.GetOrCreateSight(character.weaponSht.AimUI, SightType.Normal);
      if (sight1 != this._currentNormalSight)
        this._currentNormalSight = sight1;
      this._currentNormalSight?.UpdateCharacterData(character);
      int aimFocusUi = character.weaponSht.AimFocusUI;
      if (aimFocusUi > 0)
      {
        SightInstance sight2 = this.GetOrCreateSight(aimFocusUi, SightType.Focus);
        if (sight2 != this._currentFocusSight)
          this._currentFocusSight = sight2;
        this._currentFocusSight?.UpdateCharacterData(character);
        this._currentFocusSight?.SetActive(false);
      }
      else
        this._currentFocusSight = (SightInstance) null;
    }
  }

  private void Update()
  {
    if (this._currentNormalSight != null && this._currentNormalSight.IsValid && this._currentNormalSight.IsActive)
      this._currentNormalSight.UpdateCrossHairScale();
    if (this._currentFocusSight == null || !this._currentFocusSight.IsValid || !this._currentFocusSight.IsActive)
      return;
    this._currentFocusSight.UpdateCrossHairScale();
  }

  private SightInstance GetOrCreateSight(int resID, SightType sightType)
  {
    if (resID <= 0)
      return (SightInstance) null;
    SightInstance sight1;
    if (this._sightCache.TryGetValue(resID, out sight1))
      return sight1;
    if (this._sightCache.Count >= this.maxCacheSize)
      this.ClearOldestCache();
    SightInstance sight2 = this.CreateSight(resID, sightType);
    if (sight2 != null)
      this._sightCache[resID] = sight2;
    return sight2;
  }

  private SightInstance CreateSight(int resID, SightType sightType)
  {
    if ((UnityEngine.Object) this.sightParent == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "SightManager: sightParent is null!");
      return (SightInstance) null;
    }
    SightInstance sight = new SightInstance(resID, sightType, this.sightParent);
    sight.Initialize();
    if (sightType == SightType.Focus)
      sight.SetActive(false);
    return sight;
  }

  public void UpdateSightState(AimFocus.UIState state)
  {
    this.Update();
    this._currentNormalSight?.UpdateState(state);
    this._currentFocusSight?.UpdateState(state);
  }

  private void DeactivateAllSights()
  {
    this._currentNormalSight?.SetActive(false);
    this._currentFocusSight?.SetActive(false);
    this._currentNormalSight = (SightInstance) null;
    this._currentFocusSight = (SightInstance) null;
  }

  private void ClearOldestCache()
  {
    int key = -1;
    foreach (KeyValuePair<int, SightInstance> keyValuePair in this._sightCache)
    {
      if (!keyValuePair.Value.IsActive)
      {
        key = keyValuePair.Key;
        break;
      }
    }
    if (key == -1)
      return;
    this._sightCache[key].Dispose();
    this._sightCache.Remove(key);
  }

  private void ClearAllCache()
  {
    foreach (SightInstance sightInstance in this._sightCache.Values)
      sightInstance?.Dispose();
    this._sightCache.Clear();
  }

  public float GetCurrentCrossHairAimRadius()
  {
    SightInstance currentNormalSight = this._currentNormalSight;
    return currentNormalSight == null ? 0.0f : currentNormalSight.GetCrossHairAimRadius();
  }

  public float GetCurrentFocusCrossHairAimRadius()
  {
    SightInstance currentFocusSight = this._currentFocusSight;
    return currentFocusSight == null ? 0.0f : currentFocusSight.GetCrossHairAimRadius();
  }

  public bool HasValidFocusSight()
  {
    SightInstance currentFocusSight = this._currentFocusSight;
    return currentFocusSight != null && currentFocusSight.IsValid;
  }

  public void SetSightParent(Transform parent) => this.sightParent = parent;
}
