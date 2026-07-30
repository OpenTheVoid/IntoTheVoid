// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Interact
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Input;
using Opsive.UltimateCharacterController.Objects.CharacterAssist;
using Opsive.UltimateCharacterController.Traits;
using Opsive.UltimateCharacterController.Utility;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultInputName("Action")]
[DefaultAbilityIndex(9)]
[DefaultAllowPositionalInput(false)]
[DefaultAllowRotationalInput(false)]
[AllowDuplicateTypes]
public class Interact : DetectObjectAbilityBase
{
  [Tooltip("The ID of the Interactable. A value of -1 indicates no ID.")]
  [SerializeField]
  protected int m_InteractableID = -1;
  [Tooltip("Can the Height Change ability stay active while interacting?")]
  [SerializeField]
  protected bool m_AllowActiveHeightChange;
  [Tooltip("The value of the AbilityIntData animator parameter.")]
  [SerializeField]
  protected int m_AbilityIntDataValue;
  [Tooltip("Specifies if the ability should wait for the OnAnimatorInteract animation event or wait for the specified duration before interacting with the item.")]
  [SerializeField]
  protected AnimationEventTrigger m_InteractEvent = new AnimationEventTrigger(false, 0.2f);
  [Tooltip("Specifies if the ability should wait for the OnAnimatorInteractComplete animation event or wait for the specified duration before stopping the ability.")]
  [SerializeField]
  protected AnimationEventTrigger m_InteractCompleteEvent = new AnimationEventTrigger(false, 0.2f);
  private CharacterIKBase m_CharacterIK;
  protected Interactable m_Interactable;
  private ScheduledEventBase[] m_DisableIKInteractionEvents;
  private bool m_HasInteracted;
  private bool m_ExitedTrigger;
  private List<CoroutineHandle> handles;

  public int InteractableID
  {
    get => this.m_InteractableID;
    set => this.m_InteractableID = value;
  }

  public bool AllowActiveHeightChange
  {
    get => this.m_AllowActiveHeightChange;
    set => this.m_AllowActiveHeightChange = value;
  }

  public int AbilityIntDataValue
  {
    get => this.m_AbilityIntDataValue;
    set => this.m_AbilityIntDataValue = value;
  }

  public AnimationEventTrigger InteractEvent
  {
    get => this.m_InteractEvent;
    set => this.m_InteractEvent = value;
  }

  public AnimationEventTrigger InteractCompleteEvent
  {
    get => this.m_InteractCompleteEvent;
    set => this.m_InteractCompleteEvent = value;
  }

  public override int AbilityIntData => this.m_AbilityIntDataValue;

  public override string AbilityMessageText
  {
    get
    {
      string format = this.m_AbilityMessageText;
      if ((UnityEngine.Object) this.m_Interactable != (UnityEngine.Object) null)
        format = string.Format(format, (object) this.m_Interactable.AbilityMessage());
      return format;
    }
    set => base.AbilityMessageText = value;
  }

  public override bool IsConcurrent => true;

  public override void Awake()
  {
    base.Awake();
    this.m_CharacterIK = GameObjectExtensions.GetCachedComponent<CharacterIKBase>(this.m_GameObject);
    Opsive.Shared.Events.EventHandler.RegisterEvent("UpdateBindButton", new Action(this.OnRefreshBindBtn));
    this.OnRefreshBindBtn();
    this.handles = IPool<CoroutineHandle>.Get();
  }

  public override bool CanStartAbility()
  {
    if (!base.CanStartAbility())
    {
      this.m_Interactable = (Interactable) null;
      return false;
    }
    return this.m_Interactable.CanInteract(this.m_GameObject) && !GameEntry.Lua.HasFullScreenWin();
  }

  public override MoveTowardsLocation[] GetMoveTowardsLocations()
  {
    return GameObjectExtensions.GetCachedComponents<MoveTowardsLocation>(this.m_Interactable.gameObject);
  }

  protected override bool ValidateObject(GameObject obj, RaycastHit? raycastHit)
  {
    if (!base.ValidateObject(obj, raycastHit))
      return false;
    if ((UnityEngine.Object) this.m_Interactable != (UnityEngine.Object) null && raycastHit.HasValue)
      return (UnityEngine.Object) obj == (UnityEngine.Object) this.m_Interactable.gameObject || obj.transform.IsChildOf(this.m_Interactable.transform);
    Interactable cachedParentComponent = GameObjectExtensions.GetCachedParentComponent<Interactable>(obj);
    if (!((UnityEngine.Object) cachedParentComponent != (UnityEngine.Object) null) || this.m_InteractableID != -1 && cachedParentComponent.ID != this.m_InteractableID)
      return false;
    this.m_Interactable = cachedParentComponent;
    return true;
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    switch (startingAbility)
    {
      case DialogState _:
      case BlockState _:
        return false;
      case ItemAbility _:
label_4:
        return true;
      default:
        if (startingAbility.Index <= this.Index)
          return startingAbility is StoredInputAbilityBase;
        goto label_4;
    }
  }

  public override bool ShouldStopActiveAbility(Ability activeAbility)
  {
    return !this.m_AllowActiveHeightChange && activeAbility is HeightChange || activeAbility is StoredInputAbilityBase;
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    this.m_HasInteracted = false;
    this.m_ExitedTrigger = false;
    Singleton<InteractButtonManager>.instance.DoInteract();
    int selectIndex = this.curSelectIndex;
    this.m_characterObject.AnimatorMonitor.SetForwardMovementParameter(0.0f, 1f, 0.0f);
    this.m_characterObject.AnimatorMonitor.SetHorizontalMovementParameter(0.0f, 1f, 0.0f);
    EntityObject entityObject = this.m_Interactable.EntityObject;
    if ((UnityEngine.Object) entityObject != (UnityEngine.Object) null && entityObject.beUnit != null && entityObject.beUnit.EntitySht.EntityType == EntityType.Npc)
      this.handles.Add(Timing.CallDelayed(0.21f, (Action) (() => this.DoInteract(selectIndex))));
    else
      this.DoInteract(selectIndex);
    if ((UnityEngine.Object) this.m_CharacterIK != (UnityEngine.Object) null)
    {
      for (int index = 0; index < this.m_Interactable.IKTargets.Length; ++index)
      {
        AbilityIKTarget ikTarget = this.m_Interactable.IKTargets[index];
        if (ikTarget.Goal != CharacterIKBase.IKGoal.Last)
        {
          if ((double) ikTarget.Delay > 0.0)
            this.handles.Add(Timing.CallDelayed(ikTarget.Delay, (Action) (() => this.SetIKTarget(ikTarget, ikTarget.Transform))));
          else
            this.SetIKTarget(ikTarget, ikTarget.Transform);
        }
      }
    }
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillIndex>("DispatchUICloseButtonMask", SkillIndex.Skill_Use);
  }

  private void SetIKTarget(AbilityIKTarget ikTarget, Transform targetTransform)
  {
    this.m_CharacterIK.SetAbilityIKTarget(targetTransform, ikTarget.Goal, ikTarget.InterpolationDuration);
    if (!((UnityEngine.Object) targetTransform != (UnityEngine.Object) null))
      return;
    if (this.m_DisableIKInteractionEvents == null)
      this.m_DisableIKInteractionEvents = new ScheduledEventBase[this.m_Interactable.IKTargets.Length];
    else if (this.m_DisableIKInteractionEvents.Length < this.m_Interactable.IKTargets.Length)
      Array.Resize<ScheduledEventBase>(ref this.m_DisableIKInteractionEvents, this.m_Interactable.IKTargets.Length);
    for (int i = 0; i < this.m_DisableIKInteractionEvents.Length; ++i)
    {
      if (this.m_DisableIKInteractionEvents[i] == null)
      {
        this.m_DisableIKInteractionEvents[i] = SchedulerBase.ScheduleFixed<AbilityIKTarget, Transform>(ikTarget.Duration, (Action<AbilityIKTarget, Transform>) ((abilityIKTarget, target) =>
        {
          this.SetIKTarget(ikTarget, target);
          this.m_DisableIKInteractionEvents[i] = (ScheduledEventBase) null;
        }), ikTarget, (Transform) null);
        break;
      }
    }
  }

  private void DoInteract(int selectIndex)
  {
    if (!this.IsActive || this.m_HasInteracted || !(bool) (UnityEngine.Object) this.m_Interactable)
      return;
    this.m_Interactable.Interact(this.m_GameObject, selectIndex);
    this.m_HasInteracted = true;
    if (!this.m_InteractCompleteEvent.WaitForAnimationEvent)
    {
      if ((double) this.m_InteractCompleteEvent.Duration > 0.0)
        this.handles.Add(Timing.CallDelayed(this.m_InteractCompleteEvent.Duration, new Action(this.InteractComplete)));
      else
        this.InteractComplete();
    }
    this.TriggerExit(this.m_Interactable.gameObject);
  }

  private void InteractComplete()
  {
    if (!this.IsActive)
      return;
    this.StopAbility();
  }

  public override void OnTriggerEnter(Collider other) => base.OnTriggerEnter(other);

  protected override bool TriggerExit(GameObject other)
  {
    if (this.IsActive)
    {
      this.m_ExitedTrigger = true;
      return false;
    }
    if (!base.TriggerExit(other))
      return false;
    this.m_Interactable = (UnityEngine.Object) this.m_DetectedObject == (UnityEngine.Object) null ? (Interactable) null : GameObjectExtensions.GetCachedParentComponent<Interactable>(this.m_DetectedObject);
    return true;
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    if (this.m_ExitedTrigger)
    {
      this.m_Interactable = (Interactable) null;
      this.m_DetectedTriggerObjectsCount = 0;
      this.m_DetectedObject = (GameObject) null;
      this.m_ExitedTrigger = false;
    }
    if (this.m_DisableIKInteractionEvents == null)
      return;
    for (int index = 0; index < this.m_DisableIKInteractionEvents.Length; ++index)
    {
      if (this.m_DisableIKInteractionEvents[index] != null)
      {
        this.m_DisableIKInteractionEvents[index].Invoke();
        SchedulerBase.Cancel(this.m_DisableIKInteractionEvents[index]);
        this.m_DisableIKInteractionEvents[index] = (ScheduledEventBase) null;
      }
    }
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent("UpdateBindButton", new Action(this.OnRefreshBindBtn));
    if (this.handles == null)
      return;
    foreach (CoroutineHandle handle in this.handles)
      Timing.KillCoroutines(handle);
    IPool<CoroutineHandle>.Release(this.handles);
    this.handles = (List<CoroutineHandle>) null;
  }

  public override bool CanInputStartAbility(PlayerInput playerInput)
  {
    return !LinqExtensions.IsNullOrEmpty<GameObject>((IList<GameObject>) this.m_DetectedTriggerObjects) && base.CanInputStartAbility(playerInput);
  }

  public void ClearDetectedTriggerObjects(BeUnit beUnit)
  {
    for (int index = 0; index < this.m_DetectedTriggerObjectsCount; ++index)
      this.m_DetectedTriggerObjects[index] = (GameObject) null;
    this.m_DetectedTriggerObjectsCount = 0;
    this.m_DetectedObject = (GameObject) null;
    this.m_WaitDetectedTriggerObjects.Clear();
    if (beUnit != null && beUnit.IsNetworkedPlayer())
      return;
    Singleton<InteractButtonManager>.instance.RemoveAllButton();
  }

  private void OnRefreshBindBtn() => this.RefreshBindBtn(SkillConfig.CustomKeyboardType.Interact);
}
