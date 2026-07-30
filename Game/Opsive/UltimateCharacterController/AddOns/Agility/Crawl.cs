// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.AddOns.Agility.Crawl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Objects;
using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.AddOns.Agility;

[DefaultStartType(Ability.AbilityStartType.Manual)]
[DefaultStopType(Ability.AbilityStopType.Manual)]
[DefaultAbilityIndex(103)]
[DefaultUseRootMotionPosition(Ability.AbilityBoolOverride.True)]
[DefaultEquippedSlots(0)]
[DefaultReequipSlots(true)]
public class Crawl : HeightChange
{
  [Tooltip("The name of the state that should activate when crawl is active. Crawl will not be active when the ability is playing the stop animation.")]
  [SerializeField]
  protected string m_CrawlActiveStateName = "CrawlActive";
  [Tooltip("The maximum number of valid triggers that the ability can detect. Set to 0 to prevent the ability from starting with a trigger.")]
  [SerializeField]
  protected int m_MaxTriggerObjectCount = 1;
  [Tooltip("The LayerMask of the trigger that should be detected.")]
  [SerializeField]
  protected LayerMask m_TriggerLayerMask = (LayerMask) ~(1 << LayerManager.UI | 1 << LayerManager.SubCharacter | 1 << LayerManager.Overlay | 1 << LayerManager.VisualEffect);
  [Tooltip("The unique ID value of the trigger's Object Identifier component. A value of -1 indicates that this ID should not be used.")]
  [SerializeField]
  protected int m_TriggerObjectID = -1;
  private Crawl.CrawlAbilityState m_CrawlState = Crawl.CrawlAbilityState.Complete;
  private GameObject[] m_DetectedTriggerObjects;
  private int m_DetectedTriggerObjectsCount;
  private bool m_TriggerStart;

  public string CrawlActiveStateName
  {
    get => this.m_CrawlActiveStateName;
    set => this.m_CrawlActiveStateName = value;
  }

  public LayerMask TriggerLayerMask
  {
    get => this.m_TriggerLayerMask;
    set => this.m_TriggerLayerMask = value;
  }

  public int TriggerObjectID
  {
    get => this.m_TriggerObjectID;
    set => this.m_TriggerObjectID = value;
  }

  private Crawl.CrawlAbilityState CrawlState
  {
    get => this.m_CrawlState;
    set
    {
      if (this.m_CrawlState == value)
        return;
      this.m_CrawlState = value;
      bool flag = false;
      if (this.m_CrawlState == Crawl.CrawlAbilityState.Active)
      {
        Opsive.Shared.Events.EventHandler.ExecuteEvent<float>((object) this.m_GameObject, "OnHeightChangeAdjustHeight", this.m_CapsuleColliderHeightAdjustment);
        flag = true;
      }
      else if (this.m_CrawlState == Crawl.CrawlAbilityState.Stopping)
      {
        Opsive.Shared.Events.EventHandler.ExecuteEvent<float>((object) this.m_GameObject, "OnHeightChangeAdjustHeight", -this.m_CapsuleColliderHeightAdjustment);
        flag = true;
      }
      if (!flag || string.IsNullOrEmpty(this.m_CrawlActiveStateName))
        return;
      StateManager.SetState(this.m_GameObject, this.m_CrawlActiveStateName, this.m_CrawlState == Crawl.CrawlAbilityState.Active);
    }
  }

  public override int AbilityIntData => this.m_CrawlState != Crawl.CrawlAbilityState.Active ? 1 : 0;

  public override bool IsConcurrent => false;

  public override void Awake()
  {
    base.Awake();
    if (this.m_MaxTriggerObjectCount > 0)
      this.m_DetectedTriggerObjects = new GameObject[this.m_MaxTriggerObjectCount];
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorCrawlComplete", new Action(this.OnCrawlComplete));
  }

  public override bool CanStartAbility()
  {
    return base.CanStartAbility() && this.m_CharacterLocomotion.Grounded;
  }

  public override bool AbilityWillStart()
  {
    return (this.m_MaxTriggerObjectCount <= 0 || this.m_DetectedTriggerObjectsCount != 0) && base.AbilityWillStart();
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    this.CrawlState = Crawl.CrawlAbilityState.Active;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<float>((object) this.m_GameObject, "OnHeightChangeAdjustHeight", this.m_CapsuleColliderHeightAdjustment);
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    return startingAbility is StoredInputAbilityBase || startingAbility is HeightChange;
  }

  public override bool ShouldStopActiveAbility(Ability activeAbility)
  {
    return activeAbility is StoredInputAbilityBase;
  }

  public override void WillTryStopAbility()
  {
    if (this.m_TriggerStart && (!this.m_TriggerStart || this.m_DetectedTriggerObjectsCount != 0) || this.CrawlState != Crawl.CrawlAbilityState.Active)
      return;
    this.CrawlState = Crawl.CrawlAbilityState.Stopping;
    this.m_CharacterLocomotion.UpdateAbilityAnimatorParameters();
  }

  private void OnCrawlComplete()
  {
    this.CrawlState = Crawl.CrawlAbilityState.Complete;
    this.StopAbility();
  }

  public override bool CanStopAbility() => this.CrawlState == Crawl.CrawlAbilityState.Complete;

  public override void OnTriggerEnter(Collider other)
  {
    if (this.m_MaxTriggerObjectCount == 0 || !MathUtility.InLayerMask(other.gameObject.layer, (int) this.m_TriggerLayerMask))
      return;
    if (this.m_TriggerObjectID != -1)
    {
      ObjectIdentifier cachedParentComponent = GameObjectExtensions.GetCachedParentComponent<ObjectIdentifier>(other.gameObject);
      if ((UnityEngine.Object) cachedParentComponent == (UnityEngine.Object) null || (long) cachedParentComponent.ID != (long) this.m_TriggerObjectID)
        return;
    }
    this.m_DetectedTriggerObjects[this.m_DetectedTriggerObjectsCount] = other.gameObject;
    ++this.m_DetectedTriggerObjectsCount;
    if (!this.IsActive)
    {
      this.m_TriggerStart = true;
      this.StartAbility();
    }
    else
    {
      if (this.CrawlState != Crawl.CrawlAbilityState.Stopping)
        return;
      this.CrawlState = Crawl.CrawlAbilityState.Active;
      this.m_CharacterLocomotion.UpdateAbilityAnimatorParameters();
    }
  }

  public override void OnTriggerExit(Collider other)
  {
    if (this.m_MaxTriggerObjectCount == 0 || !MathUtility.InLayerMask(other.gameObject.layer, (int) this.m_TriggerLayerMask))
      return;
    for (int index1 = 0; index1 < this.m_DetectedTriggerObjectsCount; ++index1)
    {
      if ((UnityEngine.Object) other.gameObject == (UnityEngine.Object) this.m_DetectedTriggerObjects[index1])
      {
        this.m_DetectedTriggerObjects[index1] = (GameObject) null;
        for (int index2 = index1; index2 < this.m_DetectedTriggerObjectsCount - 1; ++index2)
          this.m_DetectedTriggerObjects[index2] = this.m_DetectedTriggerObjects[index2 + 1];
        --this.m_DetectedTriggerObjectsCount;
      }
    }
    if (!this.m_TriggerStart || this.m_DetectedTriggerObjectsCount != 0)
      return;
    if (this.IsActive)
    {
      this.StopAbility();
    }
    else
    {
      if (!this.m_CharacterLocomotion.IsAbilityTypeActive<ItemEquipVerifier>())
        return;
      this.m_CharacterLocomotion.GetAbility<ItemEquipVerifier>().TryToggleItem((Ability) this, false);
    }
  }

  protected override void AbilityStopped(bool force)
  {
    this.m_TriggerStart = false;
    this.AbilityStopped(force, false);
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorCrawlComplete", new Action(this.OnCrawlComplete));
  }

  private enum CrawlAbilityState
  {
    Active,
    Stopping,
    Complete,
  }
}
