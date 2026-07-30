// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Camera.AimAssist
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.StateSystem;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPSData;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Camera;

public class AimAssist : StateBehavior
{
  [Tooltip("是否开启辅助瞄准")]
  protected bool m_AssistAim = true;
  [Tooltip("Does the Aim ability need to be active in order for the component to assist with aiming?")]
  [SerializeField]
  protected bool m_RequireActiveAim;
  [Tooltip("目标可以影响瞄准的最大距离")]
  protected float m_MaxDistance = 100f;
  [Tooltip("最近吸附距离")]
  protected float m_MinDistance = 2f;
  [Tooltip("吸附速度")]
  protected float m_RotateSpd = 1f;
  [Tooltip("指定应用到目标的偏移量")]
  [SerializeField]
  protected Vector3 m_TargetOffset;
  [Tooltip("解除当前目标锁定所需的幅度")]
  protected float m_BreakForce = 2f;
  [Tooltip("辅助瞄准生命周期")]
  protected float m_FollowTime = 1.5f;
  private float followTimer;
  private float cancelVerticalForceTime = 0.8f;
  private float cancelVerticalForceTimer;
  private Transform m_Transform;
  private Transform m_Target;
  private AimAssistOffset m_TargetAimAssistOffset;
  private GameObject m_Character;
  private Transform m_CharacterTransform;
  private CharacterObject m_CharacterObj;
  private bool m_Aiming;
  private float m_MaxDistanceSquared;
  private float m_MinDistanceSquared;
  private List<GameSettingManager.GameSettingFieldObserver> observers;
  private float m_RotateFactor;
  private bool m_BlockAimAssist;
  private bool m_AssistAimDamping;
  private float m_DampingFactor;
  private Transform m_AdsorbTarget;
  private bool m_FireAdsorb;
  private bool hasFire;
  private float m_AngularFactor;
  private Transform m_SmartAdsorbTarget;
  private bool m_SmartAimAssist;
  private bool m_BlockSmartAim;
  private float smartTimer;

  public float MaxDistance
  {
    get => this.m_MaxDistance;
    set
    {
      this.m_MaxDistance = value;
      if (!Application.isPlaying)
        return;
      this.m_MaxDistanceSquared = this.m_MaxDistance * this.m_MaxDistance;
    }
  }

  public float MinDistance
  {
    get => this.m_MinDistance;
    set
    {
      this.m_MinDistance = value;
      if (!Application.isPlaying)
        return;
      this.m_MinDistanceSquared = this.m_MinDistance * this.m_MinDistance;
    }
  }

  public float RotateSpd
  {
    get => this.m_RotateSpd;
    set => this.m_RotateSpd = value;
  }

  public float BreakForce
  {
    get => this.m_BreakForce;
    set => this.m_BreakForce = value;
  }

  public float FollowTime
  {
    get => this.m_FollowTime;
    set => this.m_FollowTime = value;
  }

  public Transform Target => this.m_Target;

  protected override void Awake()
  {
    base.Awake();
    this.m_Transform = this.transform;
    this.m_MaxDistanceSquared = this.m_MaxDistance * this.m_MaxDistance;
    this.m_MinDistanceSquared = this.m_MinDistance * this.m_MinDistance;
    this.m_SmartAimAssist = true;
    this.InitUseAimAssist();
    Opsive.Shared.Events.EventHandler.RegisterEvent<GameObject>((object) this.gameObject, "OnCameraAttachCharacter", new Action<GameObject>(this.OnAttachCharacter));
    Opsive.Shared.Events.EventHandler.RegisterEvent("OnFocusState", new Action(this.OnFocusState));
    Opsive.Shared.Events.EventHandler.RegisterEvent("OffFocusState", new Action(this.OffFocusState));
  }

  private void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<GameObject>((object) this.gameObject, "OnCameraAttachCharacter", new Action<GameObject>(this.OnAttachCharacter));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("OnFocusState", new Action(this.OnFocusState));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("OffFocusState", new Action(this.OffFocusState));
    if (this.observers == null)
      return;
    foreach (GameSettingManager.GameSettingFieldObserver observer in this.observers)
      observer?.Release();
    IPool<GameSettingManager.GameSettingFieldObserver>.Release(this.observers);
    this.observers = (List<GameSettingManager.GameSettingFieldObserver>) null;
  }

  private void InitUseAimAssist()
  {
    if (this.observers == null)
      this.observers = IPool<GameSettingManager.GameSettingFieldObserver>.Get();
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 44, (Action<object>) (value => this.SetUseAimAssist((AimAssistType) value))));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 45, (Action<object>) (value => this.SetUseAimAssistDamping((AimAssistDampType) value))));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 46, (Action<object>) (value => this.SetUseFireAdsorb((AimAssistFireAdsorbType) value))));
  }

  public void InitData(CharacterUnit characterUnit)
  {
    if (characterUnit == null || !((UnityEngine.Object) characterUnit.beObject != (UnityEngine.Object) null) || !((UnityEngine.Object) characterUnit.beObject.weaponObjectAsset != (UnityEngine.Object) null))
      return;
    WeaponAsset weaponObjectAsset = (WeaponAsset) characterUnit.beObject.weaponObjectAsset;
    this.MaxDistance = characterUnit.GetAttrValue(AttributeType.AutoFireDistance, AttributeStateType.Final, false);
    this.MinDistance = weaponObjectAsset.aimAssistData.minRange;
    this.RotateSpd = weaponObjectAsset.aimAssistData.rotateSpd;
    this.BreakForce = weaponObjectAsset.aimAssistData.breakForce;
    this.FollowTime = weaponObjectAsset.aimAssistData.followTime;
    this.m_Target = (Transform) null;
    this.m_AdsorbTarget = (Transform) null;
    this.followTimer = 0.0f;
  }

  protected virtual void OnAttachCharacter(GameObject character)
  {
    if ((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null)
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent<bool, bool>((object) this.m_Character, "OnAimAbilityStart", new Action<bool, bool>(this.OnAim));
      this.m_Character = (GameObject) null;
      this.m_CharacterTransform = (Transform) null;
    }
    if (!((UnityEngine.Object) character != (UnityEngine.Object) null))
      return;
    this.m_Character = character;
    this.m_CharacterTransform = this.m_Character.transform;
    this.m_CharacterObj = this.m_Character.transform.GetComponentInChildren<CharacterObject>();
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool, bool>((object) this.m_Character, "OnAimAbilityStart", new Action<bool, bool>(this.OnAim));
  }

  private void SetUseAimAssist(AimAssistType aimAssistType)
  {
    this.m_AssistAim = aimAssistType != 0;
    switch (aimAssistType)
    {
      case AimAssistType.Close:
        this.m_RotateFactor = 0.0f;
        break;
      case AimAssistType.Low:
        this.m_RotateFactor = 0.7f;
        break;
      case AimAssistType.Middle:
        this.m_RotateFactor = 1f;
        break;
      case AimAssistType.High:
        this.m_RotateFactor = 1.7f;
        break;
    }
  }

  public bool BlockAimAssist
  {
    get => this.m_BlockAimAssist;
    set => this.m_BlockAimAssist = value;
  }

  private void OnAim(bool aim, bool inputStart)
  {
    if (!inputStart)
      return;
    this.m_Aiming = aim;
    if (this.m_Aiming || !this.m_RequireActiveAim)
      return;
    this.UnLockTarget();
  }

  public void SetTarget(Transform target)
  {
    if (this.m_BlockAimAssist)
      this.UnLockTarget();
    else if (!this.m_AssistAim)
      this.UnLockTarget();
    else if ((bool) (UnityEngine.Object) this.m_CharacterObj && this.m_CharacterObj.lockRunning)
    {
      this.UnLockTarget();
    }
    else
    {
      if ((UnityEngine.Object) target != (UnityEngine.Object) null && (UnityEngine.Object) this.m_CharacterTransform != (UnityEngine.Object) null)
      {
        float sqrMagnitude = (target.position - this.m_CharacterTransform.position).sqrMagnitude;
        if ((double) sqrMagnitude > (double) this.m_MaxDistanceSquared || (double) sqrMagnitude < (double) this.m_MinDistanceSquared)
        {
          this.UnLockTarget();
          return;
        }
      }
      if (!this.m_AssistAim || (UnityEngine.Object) this.m_Target == (UnityEngine.Object) target || this.m_RequireActiveAim && !this.m_Aiming)
        return;
      this.m_Target = target;
      if (!((UnityEngine.Object) this.m_Target != (UnityEngine.Object) null))
        return;
      this.m_TargetAimAssistOffset = GameObjectExtensions.GetCachedComponent<AimAssistOffset>(this.m_Target.gameObject);
    }
  }

  public void LockTarget(Transform target)
  {
    if (!((UnityEngine.Object) target != (UnityEngine.Object) null))
      return;
    this.m_Target = target;
  }

  public void UnLockTarget() => this.m_Target = (Transform) null;

  public (bool, bool) UpdateBreakForce(float horizontalForce, float verticalForce)
  {
    return !this.HasTarget() ? (true, true) : ((double) horizontalForce > (double) this.m_BreakForce, (double) verticalForce > (double) this.m_BreakForce);
  }

  public bool HasTarget() => (UnityEngine.Object) this.m_Target != (UnityEngine.Object) null;

  public Quaternion TargetRotation(Quaternion cameraRotation)
  {
    float timeScale = Singleton<CharacterManager>.instance.Character.TimeScale;
    Quaternion quaternion = Quaternion.LookRotation(this.m_Target.TransformPoint(this.m_TargetOffset + ((UnityEngine.Object) this.m_TargetAimAssistOffset != (UnityEngine.Object) null ? this.m_TargetAimAssistOffset.Offset : Vector3.zero)) - this.m_Transform.position, cameraRotation * Vector3.up);
    if ((double) this.cancelVerticalForceTimer > 0.0)
    {
      quaternion.eulerAngles = new Vector3(cameraRotation.eulerAngles.x, quaternion.eulerAngles.y, quaternion.eulerAngles.z);
      this.cancelVerticalForceTimer -= Time.fixedDeltaTime * timeScale;
    }
    if ((double) this.followTimer <= 0.0)
      return cameraRotation;
    this.followTimer -= Time.fixedDeltaTime * timeScale;
    float num = Quaternion.Angle(cameraRotation, quaternion);
    if (!((UnityEngine.Object) Singleton<GameSettingManager>.instance.settingAsset != (UnityEngine.Object) null))
      return Quaternion.RotateTowards(cameraRotation, quaternion, (float) ((180.0 - (double) num) * 0.0099999997764825821) * this.m_RotateSpd * this.m_RotateFactor * Time.fixedDeltaTime * timeScale);
    float pcAimAbsorbFactor = Singleton<GameSettingManager>.GetInstance().settingAsset.PCAimAbsorbFactor;
    return Quaternion.RotateTowards(cameraRotation, quaternion, (float) ((180.0 - (double) num) * 0.0099999997764825821) * this.m_RotateSpd * pcAimAbsorbFactor * this.m_RotateFactor * Time.fixedDeltaTime * timeScale);
  }

  public void RefreshFollowTimer() => this.followTimer = this.m_FollowTime;

  public void RefreshCancelVerticalForceTimer()
  {
    this.cancelVerticalForceTimer = this.cancelVerticalForceTime;
  }

  private void OnFocusState()
  {
    this.FireAdsorb();
    this.OnSmartFireAdsorb();
  }

  private void OffFocusState() => this.OffSmartFireAdsorb();

  private void OnSmartFireAdsorb()
  {
    if ((UnityEngine.Object) this.m_SmartAdsorbTarget == (UnityEngine.Object) null || (double) this.m_AngularFactor == 0.0)
      return;
    this.smartTimer = 0.3f;
  }

  private void OffSmartFireAdsorb()
  {
    this.m_BlockSmartAim = false;
    this.smartTimer = 0.0f;
  }

  private void SetUseAimAssistDamping(AimAssistDampType aimAssistDampType)
  {
    this.m_AssistAimDamping = aimAssistDampType != 0;
    switch (aimAssistDampType)
    {
      case AimAssistDampType.Close:
        this.m_DampingFactor = 0.0f;
        break;
      case AimAssistDampType.Low:
        this.m_DampingFactor = 0.5f;
        break;
      case AimAssistDampType.Middle:
        this.m_DampingFactor = 0.8f;
        break;
      case AimAssistDampType.High:
        this.m_DampingFactor = 1f;
        break;
    }
  }

  public void SetAimAssistRatio(BeUnit target)
  {
    if (target == null || !this.m_AssistAimDamping)
    {
      Singleton<CameraManager>.instance.AimAssistRotateRatio = Vector2.one;
    }
    else
    {
      SelfUnit character = Singleton<CharacterManager>.GetInstance().Character;
      if (character == null || (UnityEngine.Object) character.beObject == (UnityEngine.Object) null || (UnityEngine.Object) character.beObject.weaponObjectAsset == (UnityEngine.Object) null)
      {
        Singleton<CameraManager>.instance.AimAssistRotateRatio = Vector2.one;
      }
      else
      {
        UnityEngine.Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
        float attrValue = character.GetAttrValue(AttributeType.AutoFireDistance, AttributeStateType.Final, false);
        float num = Vector3.Distance(target.beObject.transform.position, mainCamera.transform.position);
        WeaponAsset weaponObjectAsset = (WeaponAsset) character.beObject.weaponObjectAsset;
        Singleton<CameraManager>.instance.AimAssistRotateRatio = (new Vector2(weaponObjectAsset.aimAssistData.disDampingXCurve.Evaluate(num / attrValue), weaponObjectAsset.aimAssistData.disDampingYCurve.Evaluate(num / attrValue)) - Vector2.one) * this.m_DampingFactor + Vector2.one;
      }
    }
  }

  public void SetAdsorbTarget(Transform target)
  {
    if (!this.m_FireAdsorb)
    {
      this.m_AdsorbTarget = (Transform) null;
    }
    else
    {
      if ((UnityEngine.Object) target != (UnityEngine.Object) null && (UnityEngine.Object) this.m_CharacterTransform != (UnityEngine.Object) null)
      {
        float sqrMagnitude = (target.position - this.m_CharacterTransform.position).sqrMagnitude;
        if ((double) sqrMagnitude > (double) this.m_MaxDistanceSquared || (double) sqrMagnitude < (double) this.m_MinDistanceSquared)
        {
          this.m_AdsorbTarget = (Transform) null;
          return;
        }
      }
      if ((UnityEngine.Object) this.m_AdsorbTarget == (UnityEngine.Object) target)
        return;
      this.m_AdsorbTarget = target;
    }
  }

  public bool HasAdsorbTarget() => (UnityEngine.Object) this.m_AdsorbTarget != (UnityEngine.Object) null;

  private void FireAdsorb()
  {
    if ((UnityEngine.Object) this.m_AdsorbTarget == (UnityEngine.Object) null || (double) this.m_AngularFactor == 0.0)
      return;
    this.hasFire = true;
  }

  private void SetUseFireAdsorb(AimAssistFireAdsorbType fireAdsorbType)
  {
    this.m_FireAdsorb = fireAdsorbType != 0;
    switch (fireAdsorbType)
    {
      case AimAssistFireAdsorbType.Close:
        this.m_AngularFactor = 0.0f;
        break;
      case AimAssistFireAdsorbType.Low:
        this.m_AngularFactor = 0.5f;
        break;
      case AimAssistFireAdsorbType.Middle:
        this.m_AngularFactor = 1f;
        break;
      case AimAssistFireAdsorbType.High:
        this.m_AngularFactor = 1.5f;
        break;
    }
  }

  public Quaternion FireAdsorbTargetRotation(Quaternion cameraRotation)
  {
    if (!this.hasFire)
      return cameraRotation;
    this.hasFire = false;
    if ((double) this.m_AngularFactor == 0.0)
      return cameraRotation;
    Vector3 forward = this.m_AdsorbTarget.position - this.m_Transform.position;
    Quaternion to = Quaternion.LookRotation(forward);
    AnimationCurve disAngleCurve = Singleton<GameSettingManager>.GetInstance().settingAsset.DisAngleCurve;
    float attrValue = Singleton<CharacterManager>.instance.Character.GetAttrValue(AttributeType.AutoFireDistance, AttributeStateType.Final, false);
    double time = (double) forward.magnitude / (double) attrValue;
    float num = disAngleCurve.Evaluate((float) time);
    return Quaternion.RotateTowards(cameraRotation, to, num * this.m_AngularFactor);
  }

  public void SetUseSmartAimAssist(bool active) => this.m_SmartAimAssist = active;

  public bool SmartAimAssistEnable() => this.m_SmartAimAssist && !this.m_BlockSmartAim;

  public void SetSmartAdsorbTarget(Transform target)
  {
    if (this.m_BlockSmartAim)
      this.m_SmartAdsorbTarget = (Transform) null;
    else if (!this.m_SmartAimAssist)
    {
      this.m_SmartAdsorbTarget = (Transform) null;
    }
    else
    {
      if ((UnityEngine.Object) this.m_SmartAdsorbTarget == (UnityEngine.Object) target)
        return;
      this.m_SmartAdsorbTarget = target;
    }
  }

  public bool HasSmartAdsorbTarget() => (UnityEngine.Object) this.m_SmartAdsorbTarget != (UnityEngine.Object) null;

  public Transform GetSmartAdsorbTarget() => this.m_SmartAdsorbTarget;

  public Quaternion FireSmartAdsorbTargetRotation(Quaternion cameraRotation)
  {
    if ((double) this.m_AngularFactor == 0.0 || (double) this.smartTimer <= 0.0)
      return cameraRotation;
    this.smartTimer -= Time.deltaTime * Singleton<CharacterManager>.instance.Character.TimeScale;
    if ((double) this.smartTimer <= 0.0)
      this.m_BlockSmartAim = true;
    return Quaternion.LookRotation(this.m_SmartAdsorbTarget.position - this.m_Transform.position);
  }
}
