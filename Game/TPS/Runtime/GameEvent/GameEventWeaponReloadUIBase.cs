// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventWeaponReloadUIBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using System;
using TPS.RunTime.Skill;
using TPSData;
using TPSFramework;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace TPS.RunTime.GameEvent;

public abstract class GameEventWeaponReloadUIBase : IGameEvent
{
  protected CharacterUnit characterUnit;
  private Transform parent;
  private int _resID;
  private ReloadType _oldReloadType;
  private CommonEntityData weaponReloadUI;
  protected Image image;
  private CoroutineHandle ammoEvent;
  protected bool isReload;
  private bool oldActive;
  protected int _curAmmo;
  protected int _maxAmmo;
  protected int _lastCurAmmo;
  protected int _lastMaxAmmo;
  private bool isUpdateAmmo;

  public override string GameEventTag => "GameEventWeaponReloadUI";

  public override bool AllowMultiple => false;

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this.characterUnit = baseUnit as CharacterUnit;
    if (this.characterUnit == null)
      return;
    Transform canvasRoot = Singleton<SkillUIManager>.instance.GetCanvasRoot();
    if ((UnityEngine.Object) canvasRoot == (UnityEngine.Object) null)
      return;
    this.parent = canvasRoot.Find("PlayerCanvas/AimFocus/Ammo")?.transform;
    if ((UnityEngine.Object) this.parent == (UnityEngine.Object) null)
      return;
    this.CreateWeaponReloadUI();
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int>((object) this.characterUnit, "UIReloadMagazine", new Action<int, int>(this.UpdateUIAmmo));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.characterUnit, "ReloadAbility", new Action<bool>(this.UIShowReload));
  }

  public override void UnInit()
  {
    if (this.characterUnit != null)
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>((object) this.characterUnit, "UIReloadMagazine", new Action<int, int>(this.UpdateUIAmmo));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.characterUnit, "ReloadAbility", new Action<bool>(this.UIShowReload));
    }
    this.DestroyWeaponReloadUI();
    this._resID = 0;
    this.image = (Image) null;
    this.parent = (Transform) null;
    this.characterUnit = (CharacterUnit) null;
    Timing.KillCoroutines(this.ammoEvent);
    GameGlobalManager.s_OnApplicationLateUpdate -= new Action<float>(this.LateUpdate);
  }

  protected void StartUpdate()
  {
    GameGlobalManager.s_OnApplicationLateUpdate += new Action<float>(this.LateUpdate);
  }

  protected virtual void LateUpdate(float deltaTime)
  {
    bool flag = Singleton<CharacterManager>.instance.Character == this.characterUnit;
    this.ShowHideWeaponReloadUI(((this.isReload ? 1 : (this.isUpdateAmmo ? 1 : 0)) & (flag ? 1 : 0)) != 0);
  }

  private void ShowHideWeaponReloadUI(bool active)
  {
    if (this.oldActive == active || (UnityEngine.Object) this.weaponReloadUI?.BeObject == (UnityEngine.Object) null)
      return;
    this.oldActive = active;
    this.weaponReloadUI.BeObject.gameObject.UICustomActive(this.oldActive);
  }

  private void CreateWeaponReloadUI()
  {
    this._oldReloadType = ((WeaponAsset) this.characterUnit.beObject.weaponObjectAsset).weaponReloadType;
    this._resID = this.characterUnit.weaponSht.ReloadUI;
    this.weaponReloadUI = EntityExtension.ShowCommonEntity(this._resID, (TPSFramework.CreateBeObjectSuccessCallback) (newReloadUI =>
    {
      RectTransform component = newReloadUI.gameObject.GetComponent<RectTransform>();
      component.SetParent(this.parent);
      component.localPosition = Vector3.zero;
      component.localScale = Vector3.one;
      newReloadUI.gameObject.UICustomActive(false);
      this.oldActive = false;
      Transform childByName = component.FindChildByName("AmmoBar");
      if ((bool) (UnityEngine.Object) childByName)
        this.image = childByName.GetComponent<Image>();
      this.OnLoadReloadUI();
    }));
  }

  protected virtual void OnLoadReloadUI()
  {
  }

  private void DestroyWeaponReloadUI()
  {
    if (this.weaponReloadUI == null)
      return;
    EntityExtension.HideEntityWithLoading(this.weaponReloadUI.Id);
  }

  private void UpdateUIAmmo(int curAmmo, int maxAmmo)
  {
    if (this.characterUnit != Singleton<CharacterManager>.instance.Character)
      return;
    this._curAmmo = curAmmo;
    this._maxAmmo = maxAmmo;
    this.isUpdateAmmo = true;
    Timing.KillCoroutines(this.ammoEvent);
    this.ammoEvent = Timing.CallDelayed(1f, (Action) (() => this.isUpdateAmmo = false));
  }

  protected virtual void UIShowReload(bool isStart) => this.isReload = isStart;

  public bool IsSame(int resID, ReloadType reloadType)
  {
    return this._resID == resID && this._oldReloadType == reloadType;
  }
}
