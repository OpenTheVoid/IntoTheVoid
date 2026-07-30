// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.UI.MessageMonitor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Objects.CharacterAssist;
using System;
using UnityEngine;
using UnityEngine.UI;



#nullable disable
namespace Opsive.UltimateCharacterController.UI;

public class MessageMonitor : CharacterMonitor
{
  [Tooltip("A reference to the object that will show the message icon.")]
  [SerializeField]
  protected Image m_Icon;
  [Tooltip("A reference to the object that will show the message text.")]
  [SerializeField]
  protected Text m_Text;
  [Tooltip("The length of time that the message should be visible for after picking up an object.")]
  [SerializeField]
  protected float m_ObjectVisiblityDuration = 1.5f;
  [Tooltip("The amount to fade the message after it should no longer be displayed.")]
  [SerializeField]
  protected float m_ObjectFadeSpeed = 0.05f;
  private GameObject m_GameObject;
  private Ability m_Ability;
  private ObjectPickup m_ObjectPickup;
  private bool m_ShouldFade;
  private float m_ObjectAlphaColor;
  private ScheduledEventBase m_ScheduledFade;

  protected override void Awake()
  {
    base.Awake();
    this.m_GameObject = this.gameObject;
    this.m_GameObject.SetActive(false);
  }

  protected override void OnAttachCharacter(GameObject character)
  {
    if ((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null)
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent<Ability, bool>((object) this.m_Character, "OnAbilityMessageCanStart", new Action<Ability, bool>(this.OnAbilityCanStart));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<ObjectPickup>((object) this.m_Character, "OnObjectPickedUp", new Action<ObjectPickup>(this.OnObjectPickedUp));
    }
    base.OnAttachCharacter(character);
    if ((UnityEngine.Object) this.m_Character == (UnityEngine.Object) null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<Ability, bool>((object) this.m_Character, "OnAbilityMessageCanStart", new Action<Ability, bool>(this.OnAbilityCanStart));
    Opsive.Shared.Events.EventHandler.RegisterEvent<ObjectPickup>((object) this.m_Character, "OnObjectPickedUp", new Action<ObjectPickup>(this.OnObjectPickedUp));
  }

  private void OnAbilityCanStart(Ability ability, bool canStart)
  {
    if (this.m_Ability != null && this.m_Ability != ability)
      return;
    if (canStart && (!string.IsNullOrEmpty(ability.AbilityMessageText) || (UnityEngine.Object) ability.AbilityMessageIcon != (UnityEngine.Object) null))
    {
      this.m_Ability = ability;
      this.m_ShouldFade = false;
      if (this.m_ScheduledFade != null)
      {
        SchedulerBase.Cancel(this.m_ScheduledFade);
        this.m_ScheduledFade = (ScheduledEventBase) null;
      }
    }
    else
      this.m_Ability = (Ability) null;
    this.UpdateMessage();
  }

  private void OnObjectPickedUp(ObjectPickup objectPickup)
  {
    if (!string.IsNullOrEmpty(objectPickup.PickupMessageText) || (UnityEngine.Object) objectPickup.PickupMessageIcon != (UnityEngine.Object) null)
    {
      this.m_ObjectPickup = objectPickup;
      this.m_ShouldFade = true;
      this.m_ObjectAlphaColor = 1f;
      if (this.m_ShouldFade)
        SchedulerBase.Cancel(this.m_ScheduledFade);
    }
    else
    {
      if ((UnityEngine.Object) this.m_ObjectPickup != (UnityEngine.Object) null && (UnityEngine.Object) this.m_ObjectPickup != (UnityEngine.Object) objectPickup)
        return;
      this.m_ObjectPickup = (ObjectPickup) null;
    }
    this.UpdateMessage();
  }

  private void UpdateMessage()
  {
    if ((UnityEngine.Object) this.m_Text != (UnityEngine.Object) null)
    {
      this.m_Text.text = this.m_Ability != null ? this.m_Ability.AbilityMessageText : ((UnityEngine.Object) this.m_ObjectPickup != (UnityEngine.Object) null ? this.m_ObjectPickup.PickupMessageText : string.Empty);
      this.m_Text.enabled = !string.IsNullOrEmpty(this.m_Text.text);
    }
    if ((UnityEngine.Object) this.m_Icon != (UnityEngine.Object) null)
    {
      this.m_Icon.sprite = this.m_Ability != null ? this.m_Ability.AbilityMessageIcon : ((UnityEngine.Object) this.m_ObjectPickup != (UnityEngine.Object) null ? this.m_ObjectPickup.PickupMessageIcon : (Sprite) null);
      this.m_Icon.enabled = (UnityEngine.Object) this.m_Icon.sprite != (UnityEngine.Object) null;
    }
    bool flag = this.m_Ability != null || (UnityEngine.Object) this.m_ObjectPickup != (UnityEngine.Object) null;
    if (flag)
    {
      if ((UnityEngine.Object) this.m_Text != (UnityEngine.Object) null)
        this.m_Text.color = this.m_Text.color with
        {
          a = 1f
        };
      if ((UnityEngine.Object) this.m_Icon != (UnityEngine.Object) null)
        this.m_Icon.color = this.m_Icon.color with
        {
          a = 1f
        };
      if (this.m_ShouldFade)
        this.m_ScheduledFade = SchedulerBase.Schedule(this.m_ObjectVisiblityDuration, new Action(this.FadeMessage));
    }
    this.m_GameObject.SetActive(this.m_ShowUI && (flag || this.m_ShouldFade));
  }

  private void FadeMessage()
  {
    this.m_ObjectAlphaColor = Mathf.Max(this.m_ObjectAlphaColor - this.m_ObjectFadeSpeed, 0.0f);
    if ((double) this.m_ObjectAlphaColor == 0.0)
    {
      this.m_GameObject.SetActive(false);
      this.m_ShouldFade = false;
      this.m_ScheduledFade = (ScheduledEventBase) null;
      this.m_ObjectPickup = (ObjectPickup) null;
    }
    else
    {
      if ((UnityEngine.Object) this.m_Text != (UnityEngine.Object) null)
        this.m_Text.color = this.m_Text.color with
        {
          a = this.m_ObjectAlphaColor
        };
      if ((bool) (UnityEngine.Object) this.m_Icon)
        this.m_Icon.color = this.m_Icon.color with
        {
          a = this.m_ObjectAlphaColor
        };
      this.m_ScheduledFade = SchedulerBase.Schedule(0.01f, new Action(this.FadeMessage));
    }
  }

  protected override bool CanShowUI()
  {
    if (!base.CanShowUI())
      return false;
    return this.m_Ability != null || (UnityEngine.Object) this.m_ObjectPickup != (UnityEngine.Object) null || this.m_ShouldFade;
  }
}
