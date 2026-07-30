// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.ChildAnimatorMonitor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character;

[RequireComponent(typeof (Animator))]
public class ChildAnimatorMonitor : MonoBehaviour
{
  private static int s_HorizontalMovementHash = Animator.StringToHash("HorizontalMovement");
  private static int s_ForwardMovementHash = Animator.StringToHash("ForwardMovement");
  private static int s_PitchHash = Animator.StringToHash("Pitch");
  private static int s_YawHash = Animator.StringToHash("Yaw");
  private static int s_SpeedHash = Animator.StringToHash("Speed");
  private static int s_HeightHash = Animator.StringToHash("Height");
  private static int s_MovingHash = Animator.StringToHash("Moving");
  private static int s_AimingHash = Animator.StringToHash("Aiming");
  private static int s_MovementSetIDHash = Animator.StringToHash("MovementSetID");
  private static int s_AbilityIndexHash = Animator.StringToHash("AbilityIndex");
  private static int s_AbilityChangeHash = Animator.StringToHash("AbilityChange");
  private static int s_AbilityIntDataHash = Animator.StringToHash("AbilityIntData");
  private static int s_AbilityFloatDataHash = Animator.StringToHash("AbilityFloatData");
  private static int[] s_ItemSlotIDHash;
  private static int[] s_ItemSlotStateIndexHash;
  private static int[] s_ItemSlotStateIndexChangeHash;
  private static int[] s_ItemSlotSubstateIndexHash;
  private GameObject m_GameObject;
  private Animator m_Animator;
  private GameObject m_Character;
  private UltimateCharacterLocomotion m_CharacterLocomotion;
  private AnimatorMonitor m_CharacterAnimatorMonitor;
  private float m_HorizontalMovement;
  private float m_ForwardMovement;
  private float m_Pitch;
  private float m_Yaw;
  private float m_Speed;
  private int m_Height;
  [SerializeField]
  private bool m_Moving;
  [SerializeField]
  private bool m_Aiming;
  private int m_MovementSetID;
  [SerializeField]
  private int m_AbilityIndex;
  private int m_AbilityIntData;
  private float m_AbilityFloatData;
  private int[] m_ItemSlotID;
  private int[] m_ItemSlotStateIndex;
  private int[] m_ItemSlotSubstateIndex;

  private void Awake()
  {
    this.m_GameObject = this.gameObject;
    this.m_Animator = this.GetComponent<Animator>();
    this.m_CharacterLocomotion = GameObjectExtensions.GetCachedParentComponent<UltimateCharacterLocomotion>(this.gameObject);
    this.m_Character = this.m_CharacterLocomotion.gameObject;
    this.m_CharacterAnimatorMonitor = GameObjectExtensions.GetCachedComponent<AnimatorMonitor>(this.m_Character);
    this.m_Animator.applyRootMotion = false;
    this.OnChangeUpdateLocation(this.m_CharacterLocomotion.UpdateLocation == KinematicObjectManager.UpdateLocation.FixedUpdate);
    this.OnChangeTimeScale(this.m_CharacterLocomotion.TimeScale);
    this.enabled = (UnityEngine.Object) this.m_CharacterAnimatorMonitor != (UnityEngine.Object) null;
    if (!this.enabled)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_Character, "OnCharacterChangeUpdateLocation", new Action<bool>(this.OnChangeUpdateLocation));
    Opsive.Shared.Events.EventHandler.RegisterEvent<float>((object) this.m_Character, "OnCharacterChangeTimeScale", new Action<float>(this.OnChangeTimeScale));
  }

  private bool IsInTrasition()
  {
    for (int layerIndex = 0; layerIndex < this.m_Animator.layerCount; ++layerIndex)
    {
      if (this.m_Animator.IsInTransition(layerIndex))
        return true;
    }
    return false;
  }

  public void SetHorizontalMovementParameter(float value, float timeScale, float dampingTime)
  {
    if ((double) this.m_HorizontalMovement == (double) value || !this.m_Animator.isActiveAndEnabled)
      return;
    this.m_Animator.SetFloat(ChildAnimatorMonitor.s_HorizontalMovementHash, value, dampingTime, TimeUtility.DeltaTimeScaled / timeScale);
    this.m_HorizontalMovement = this.m_Animator.GetFloat(ChildAnimatorMonitor.s_HorizontalMovementHash);
  }

  public void SetForwardMovementParameter(float value, float timeScale, float dampingTime)
  {
    if ((double) this.m_ForwardMovement == (double) value || !this.m_Animator.isActiveAndEnabled)
      return;
    this.m_Animator.SetFloat(ChildAnimatorMonitor.s_ForwardMovementHash, value, dampingTime, TimeUtility.DeltaTimeScaled / timeScale);
    this.m_ForwardMovement = this.m_Animator.GetFloat(ChildAnimatorMonitor.s_ForwardMovementHash);
  }

  public void SetPitchParameter(float value, float timeScale, float dampingTime)
  {
    if ((double) this.m_Pitch == (double) value || !this.m_Animator.isActiveAndEnabled)
      return;
    this.m_Animator.SetFloat(ChildAnimatorMonitor.s_PitchHash, value, dampingTime, TimeUtility.DeltaTimeScaled / timeScale);
    this.m_Pitch = this.m_Animator.GetFloat(ChildAnimatorMonitor.s_PitchHash);
  }

  public void SetYawParameter(float value, float timeScale, float dampingTime)
  {
    if ((double) this.m_Yaw == (double) value || !this.m_Animator.isActiveAndEnabled)
      return;
    this.m_Animator.SetFloat(ChildAnimatorMonitor.s_YawHash, value, dampingTime, TimeUtility.DeltaTimeScaled / timeScale);
    this.m_Yaw = this.m_Animator.GetFloat(ChildAnimatorMonitor.s_YawHash);
  }

  public void SetSpeedParameter(float value, float timeScale, float dampingTime)
  {
    if ((double) this.m_Speed == (double) value || !this.m_Animator.isActiveAndEnabled)
      return;
    this.m_Animator.SetFloat(ChildAnimatorMonitor.s_SpeedHash, value, dampingTime, TimeUtility.DeltaTimeScaled / timeScale);
    this.m_Speed = this.m_Animator.GetFloat(ChildAnimatorMonitor.s_SpeedHash);
  }

  public void SetHeightParameter(int value)
  {
    if (this.m_Height == value || !this.m_Animator.isActiveAndEnabled)
      return;
    this.m_Animator.SetFloat(ChildAnimatorMonitor.s_HeightHash, (float) value, 0.0f, 0.0f);
    this.m_Height = (int) this.m_Animator.GetFloat(ChildAnimatorMonitor.s_HeightHash);
  }

  public void SetMovingParameter(bool value)
  {
    if (this.m_Moving == value || !this.m_Animator.isActiveAndEnabled)
      return;
    this.m_Animator.SetBool(ChildAnimatorMonitor.s_MovingHash, value);
    this.m_Moving = value;
  }

  public void SetAimingParameter(bool value)
  {
    if (this.m_Aiming == value || !this.m_Animator.isActiveAndEnabled)
      return;
    this.m_Animator.SetBool(ChildAnimatorMonitor.s_AimingHash, value);
    this.m_Aiming = value;
  }

  public void SetMovementSetIDParameter(int value)
  {
    if (this.m_MovementSetID == value || !this.m_Animator.isActiveAndEnabled)
      return;
    this.m_Animator.SetInteger(ChildAnimatorMonitor.s_MovementSetIDHash, value);
    this.m_MovementSetID = value;
  }

  public void SetAbilityIndexParameter(int value)
  {
    if (this.m_AbilityIndex == value || !this.m_Animator.isActiveAndEnabled)
      return;
    this.m_Animator.SetInteger(ChildAnimatorMonitor.s_AbilityIndexHash, value);
    this.m_AbilityIndex = value;
    this.SetAbilityChangeParameter(true);
  }

  public void SetAbilityChangeParameter(bool value)
  {
    if (this.m_Animator.GetBool(ChildAnimatorMonitor.s_AbilityChangeHash) == value || !this.m_Animator.isActiveAndEnabled)
      return;
    if (value)
      this.m_Animator.SetTrigger(ChildAnimatorMonitor.s_AbilityChangeHash);
    else
      this.m_Animator.ResetTrigger(ChildAnimatorMonitor.s_AbilityChangeHash);
  }

  public void SetAbilityIntDataParameter(int value)
  {
    if (this.m_AbilityIntData == value)
      return;
    this.m_Animator.SetInteger(ChildAnimatorMonitor.s_AbilityIntDataHash, value);
    this.m_AbilityIntData = value;
  }

  public void SetAbilityFloatDataParameter(float value, float timeScale, float dampingTime)
  {
    if ((double) this.m_AbilityFloatData == (double) value)
      return;
    this.m_Animator.SetFloat(ChildAnimatorMonitor.s_AbilityFloatDataHash, value, dampingTime, TimeUtility.DeltaTimeScaled / timeScale);
    this.m_AbilityFloatData = MathUtility.Round(this.m_Animator.GetFloat(ChildAnimatorMonitor.s_AbilityFloatDataHash), 1000000);
  }

  public void SetItemIDParameter(int slotID, int value)
  {
    if (this.m_ItemSlotID[slotID] == value)
      return;
    this.m_Animator.SetInteger(ChildAnimatorMonitor.s_ItemSlotIDHash[slotID], value);
    this.m_ItemSlotID[slotID] = value;
    this.SetItemStateIndexChangeParameter(slotID, value != 0);
  }

  public void SetItemStateIndexParameter(int slotID, int value)
  {
    if (this.m_ItemSlotStateIndex[slotID] == value)
      return;
    this.m_Animator.SetInteger(ChildAnimatorMonitor.s_ItemSlotStateIndexHash[slotID], value);
    this.m_ItemSlotStateIndex[slotID] = value;
    this.SetItemStateIndexChangeParameter(slotID, value != 0);
  }

  public void SetItemStateIndexChangeParameter(int slotID, bool value)
  {
    if (this.m_Animator.GetBool(ChildAnimatorMonitor.s_ItemSlotStateIndexChangeHash[slotID]) == value)
      return;
    if (value)
      this.m_Animator.SetTrigger(ChildAnimatorMonitor.s_ItemSlotStateIndexChangeHash[slotID]);
    else
      this.m_Animator.ResetTrigger(ChildAnimatorMonitor.s_ItemSlotStateIndexChangeHash[slotID]);
  }

  public void SetItemSubstateIndexParameter(int slotID, int value)
  {
    if (this.m_ItemSlotSubstateIndex[slotID] == value)
      return;
    this.m_Animator.SetInteger(ChildAnimatorMonitor.s_ItemSlotSubstateIndexHash[slotID], value);
    this.m_ItemSlotSubstateIndex[slotID] = value;
  }

  public void ExecuteEvent(string eventName)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_Character, eventName);
  }

  private void OnChangeUpdateLocation(bool fixedUpdate)
  {
    this.m_Animator.updateMode = fixedUpdate ? AnimatorUpdateMode.AnimatePhysics : AnimatorUpdateMode.Normal;
  }

  private void OnChangeTimeScale(float timeScale) => this.m_Animator.speed = timeScale;

  private void OnDestroy()
  {
    if (!((UnityEngine.Object) this.m_CharacterAnimatorMonitor != (UnityEngine.Object) null))
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_Character, "OnCharacterChangeUpdateLocation", new Action<bool>(this.OnChangeUpdateLocation));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<float>((object) this.m_Character, "OnCharacterChangeTimeScale", new Action<float>(this.OnChangeTimeScale));
  }

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
  private static void DomainReset()
  {
    ChildAnimatorMonitor.s_ItemSlotIDHash = (int[]) null;
    ChildAnimatorMonitor.s_ItemSlotStateIndexHash = (int[]) null;
    ChildAnimatorMonitor.s_ItemSlotStateIndexChangeHash = (int[]) null;
    ChildAnimatorMonitor.s_ItemSlotSubstateIndexHash = (int[]) null;
  }
}
