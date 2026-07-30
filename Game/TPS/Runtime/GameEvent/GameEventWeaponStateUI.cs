// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventWeaponStateUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Component;
using MEC;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime.Skill;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventWeaponStateUI : IGameEvent
{
  private CharacterUnit characterUnit;
  private Transform m_Parent;
  private int _resID;
  private CommonEntityData weaponStateUI;
  private IEditorControlChildBase[] m_WeaponStateUIControlArray;
  private CoroutineHandle updateEvent;

  public override string GameEventTag => nameof (GameEventWeaponStateUI);

  public override bool AllowMultiple => false;

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this.characterUnit = baseUnit as CharacterUnit;
    if ((UnityEngine.Object) this.characterUnit?.beObject == (UnityEngine.Object) null)
      return;
    Transform canvasRoot = Singleton<SkillUIManager>.instance.GetCanvasRoot();
    if ((UnityEngine.Object) canvasRoot == (UnityEngine.Object) null)
      return;
    this.m_Parent = canvasRoot.Find("PlayerCanvas/AimFocus")?.transform;
    this.TryCreateWeaponUI((WeaponAsset) this.characterUnit.beObject.weaponObjectAsset);
  }

  public override void UnInit()
  {
    this.DestroyWeaponUI();
    if (!LinqExtensions.IsNullOrEmpty<IEditorControlChildBase>((IList<IEditorControlChildBase>) this.m_WeaponStateUIControlArray))
    {
      foreach (IEditorControlChildBase weaponStateUiControl in this.m_WeaponStateUIControlArray)
        weaponStateUiControl?.UnInit();
      this.m_WeaponStateUIControlArray = (IEditorControlChildBase[]) null;
    }
    this._resID = 0;
    this.characterUnit = (CharacterUnit) null;
    this.m_Parent = (Transform) null;
    Timing.KillCoroutines(this.updateEvent);
  }

  private void TryCreateWeaponUI(WeaponAsset weaponAsset)
  {
    this._resID = weaponAsset.weaponStateUIID;
    this.weaponStateUI = EntityExtension.ShowCommonEntity(this._resID, (TPSFramework.CreateBeObjectSuccessCallback) (newStateUI =>
    {
      RectTransform component = newStateUI.gameObject.GetComponent<RectTransform>();
      component.SetParent(this.m_Parent);
      component.offsetMin = Vector2.zero;
      component.offsetMax = Vector2.zero;
      component.localScale = Vector3.one;
      this.InitWeaponStateUIControlArray((Transform) component, weaponAsset.weaponStateControlArray);
      this.updateEvent = Timing.CallContinuously((float) int.MaxValue, new Action(this.LateUpdate), MEC.Segment.LateUpdate);
    }));
  }

  private void DestroyWeaponUI()
  {
    if (this.weaponStateUI == null)
      return;
    EntityExtension.HideEntityWithLoading(this.weaponStateUI.Id);
    this.weaponStateUI = (CommonEntityData) null;
  }

  private void InitWeaponStateUIControlArray(
    Transform parent,
    IEditorControlChildBase[] weaponStateUIControlArray)
  {
    this.m_WeaponStateUIControlArray = weaponStateUIControlArray;
    foreach (IEditorControlChildBase weaponStateUiControl in this.m_WeaponStateUIControlArray)
      weaponStateUiControl?.Init(parent, this.characterUnit);
  }

  private void LateUpdate()
  {
    bool bActive = Singleton<CharacterManager>.instance.Character == this.characterUnit;
    if ((UnityEngine.Object) this.weaponStateUI.BeObject != (UnityEngine.Object) null)
      this.weaponStateUI.BeObject.gameObject.UICustomActive(bActive);
    if (!bActive)
      return;
    foreach (IEditorControlChildBase weaponStateUiControl in this.m_WeaponStateUIControlArray)
    {
      if (weaponStateUiControl.UpdateActive())
        weaponStateUiControl.Invoke();
    }
  }

  public bool IsSame(int resID) => this._resID == resID;
}
