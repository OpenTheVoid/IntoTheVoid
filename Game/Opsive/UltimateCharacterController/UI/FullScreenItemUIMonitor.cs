// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.UI.FullScreenItemUIMonitor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.UI;

public class FullScreenItemUIMonitor : CharacterMonitor
{
  [Tooltip("Should the crosshairs be shown?")]
  [SerializeField]
  protected int m_ID;
  private UltimateCharacterLocomotion m_CharacterController;
  private GameObject m_GameObject;
  private bool m_FullScreenUIShown;

  public int ID
  {
    get => this.m_ID;
    set => this.m_ID = value;
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_GameObject = this.gameObject;
    this.m_GameObject.SetActive(false);
  }

  protected override void OnAttachCharacter(GameObject character)
  {
    if ((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int, bool>((object) this.m_Character, "OnItemShowFullScreenUI", new Action<int, bool>(this.OnShowItemUI));
    base.OnAttachCharacter(character);
    if ((UnityEngine.Object) this.m_Character == (UnityEngine.Object) null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, bool>((object) this.m_Character, "OnItemShowFullScreenUI", new Action<int, bool>(this.OnShowItemUI));
    this.m_CharacterController = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(this.m_Character);
  }

  private void OnShowItemUI(int id, bool show)
  {
    if (id == -1 || id != this.m_ID)
      return;
    this.m_FullScreenUIShown = show;
    if (this.m_CharacterController.ActiveMovementType.UseIndependentLook(false))
      show = false;
    this.m_GameObject.SetActive(this.m_ShowUI & show);
  }

  protected override bool CanShowUI() => base.CanShowUI() && this.m_FullScreenUIShown;
}
