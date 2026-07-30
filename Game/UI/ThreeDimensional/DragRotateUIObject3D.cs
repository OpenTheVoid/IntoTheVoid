// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.DragRotateUIObject3D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
namespace UI.ThreeDimensional;

[RequireComponent(typeof (UI.ThreeDimensional.UIObject3D))]
[AddComponentMenu("UI/UIObject3D/Drag Rotate UIObject3D")]
public class DragRotateUIObject3D : MonoBehaviour
{
  [Header("旋转速度")]
  public float RotationSpeed = 5f;
  public float AutoRotationSpeed = 20f;
  public bool AutoRotate;
  [Header("是否绕着Container轴旋转")]
  public bool rotByContainer = true;
  [Header("Horizontal")]
  public bool RotateHorizontal = true;
  public bool InvertHorizontal;
  public float AngleRightLimit = 60f;
  public float AngleLeftLimit = -60f;
  [Header("Axial")]
  public bool RotateAxial = true;
  public bool InvertAxial;
  public float AngleClockwiseLimit = 60f;
  public float AngleAnticlockwiseLimit = -60f;
  [Header("Limits")]
  public float DragPosLimit = -0.3f;
  public float MinFov = 35f;
  public float MaxFov = 60f;
  [Header("Inertia")]
  public bool UseInertia;
  public float Acceleration = 5f;
  public float SlowSpeed = 1f;
  protected UIObject3DBase UIObject3D;
  protected bool beingDragged;
  protected bool StartAutoRotate;
  private Tween _Tween;
  protected Vector3 speed = Vector3.zero;
  protected Vector3 averageSpeed = Vector3.zero;
  protected Vector2 lastMousePosition = Vector2.zero;

  protected int _horizontalMultiplier => !this.InvertHorizontal ? 1 : -1;

  protected int _axialMultiplier => !this.InvertAxial ? 1 : -1;

  private void Awake()
  {
    this.UIObject3D = this.GetComponent<UIObject3DBase>();
    this.SetupEvents();
  }

  private Transform GetRotTarget()
  {
    if ((UnityEngine.Object) this.UIObject3D == (UnityEngine.Object) null || (UnityEngine.Object) this.UIObject3D.targetContainer == (UnityEngine.Object) null)
      return (Transform) null;
    if (!this.rotByContainer && this.UIObject3D.targetContainer.childCount <= 0)
      return (Transform) null;
    return !this.rotByContainer ? this.UIObject3D.targetContainer.GetChild(0) : this.UIObject3D.targetContainer;
  }

  protected virtual void Update()
  {
    Transform rotTarget = this.GetRotTarget();
    if (!(bool) (UnityEngine.Object) rotTarget)
      return;
    if (this.lastMousePosition == Vector2.zero)
      this.lastMousePosition = (Vector2) Input.mousePosition;
    Vector2 zero = Vector2.zero;
    if (Input.touchCount > 0)
    {
      Touch touch = Input.GetTouch(0);
      if (this.beingDragged)
      {
        Vector2 vector2 = (touch.position - this.lastMousePosition) * 100f;
        vector2.Set(vector2.x / (float) Screen.width, vector2.y / (float) Screen.height);
        this.speed = new Vector3(-vector2.x * (float) this._horizontalMultiplier, 0.0f, vector2.y * (float) this._axialMultiplier);
        this.averageSpeed = Vector3.Lerp(this.averageSpeed, this.speed, Time.deltaTime * this.Acceleration);
        this.speed = this.UseInertia ? this.averageSpeed : this.speed;
      }
      else
        this.speed = this.UseInertia ? Vector3.Lerp(this.speed, Vector3.zero, Time.deltaTime * this.SlowSpeed) : Vector3.zero;
    }
    else if (Input.GetMouseButton(0))
    {
      if (this.beingDragged)
      {
        Vector2 vector2 = ((Vector2) Input.mousePosition - this.lastMousePosition) * 100f;
        vector2.Set(vector2.x / (float) Screen.width, vector2.y / (float) Screen.height);
        this.speed = new Vector3(-vector2.x * (float) this._horizontalMultiplier, 0.0f, vector2.y * (float) this._axialMultiplier);
        this.averageSpeed = Vector3.Lerp(this.averageSpeed, this.speed, Time.deltaTime * this.Acceleration);
        this.speed = this.UseInertia ? this.averageSpeed : this.speed;
      }
      else
        this.speed = this.UseInertia ? Vector3.Lerp(this.speed, Vector3.zero, Time.deltaTime * this.SlowSpeed) : Vector3.zero;
    }
    else
    {
      if (this.beingDragged)
      {
        this.speed = this.averageSpeed;
        this.beingDragged = false;
      }
      this.speed = this.UseInertia ? Vector3.Lerp(this.speed, Vector3.zero, Time.deltaTime * this.SlowSpeed) : Vector3.zero;
    }
    if (this.speed != Vector3.zero)
    {
      if (this.RotateHorizontal)
        rotTarget.Rotate(this.RotationSpeed * this.speed.x * Vector3.up, Space.Self);
      if (this.RotateAxial)
        rotTarget.Rotate(-1f * this.speed.z * this.RotationSpeed * Vector3.right, Space.World);
      this.UpdateLocalEulerAngles(rotTarget);
      this.StartAutoRotate = true;
    }
    else if (this.AutoRotate)
    {
      if (this.StartAutoRotate)
      {
        this.StartAutoRotation(rotTarget);
        this.StartAutoRotate = false;
      }
      rotTarget.Rotate(this.AutoRotationSpeed * Vector3.up, Space.Self);
    }
    this.lastMousePosition = Input.touchCount > 0 ? Input.GetTouch(0).position : (Vector2) Input.mousePosition;
  }

  protected void StartAutoRotation(Transform rotTarget)
  {
    Vector3 endValue = new Vector3(0.0f, rotTarget.localEulerAngles.y + 36f * this.AutoRotationSpeed, 0.0f);
    if (this._Tween != null && TweenExtensions.IsActive(this._Tween))
      TweenExtensions.Kill(this._Tween);
    this._Tween = (Tween) DOTween.To((DOGetter<Quaternion>) (() => rotTarget.localRotation), (DOSetter<Quaternion>) (x =>
    {
      if (!(bool) (UnityEngine.Object) rotTarget)
        return;
      rotTarget.localRotation = x;
    }), endValue, 0.5f);
  }

  protected void UpdateLocalEulerAngles(Transform rotTarget)
  {
    Vector3 localEulerAngles = rotTarget.localEulerAngles;
    float angleRate = this.GetAngleRate(localEulerAngles.y);
    float rate = Mathf.Pow(angleRate, 2f);
    localEulerAngles.x = this.AdjustAngleX(localEulerAngles.x, this.AngleClockwiseLimit, this.AngleAnticlockwiseLimit, rate);
    localEulerAngles.z = this.AdjustAngleZ(localEulerAngles.z, this.AngleClockwiseLimit, this.AngleAnticlockwiseLimit, angleRate);
    rotTarget.localEulerAngles = new Vector3(localEulerAngles.x, localEulerAngles.y, localEulerAngles.z);
  }

  private float GetAngleRate(float angleY)
  {
    if ((double) angleY >= 90.0 && (double) angleY <= 270.0)
      return (float) ((double) Math.Abs(angleY - 180f) % 180.0 / 90.0);
    return (double) angleY <= 270.0 ? (float) ((double) angleY % 180.0 / 90.0) : (float) ((double) Math.Abs(angleY - 360f) % 180.0 / 90.0);
  }

  private float AdjustAngleX(
    float angle,
    float clockwiseLimit,
    float anticlockwiseLimit,
    float rate)
  {
    return (double) angle >= 180.0 ? Math.Max(angle, (float) (360.0 + (double) anticlockwiseLimit * (1.0 - (double) rate))) : Math.Min(angle, clockwiseLimit * (1f - rate));
  }

  private float AdjustAngleZ(
    float angle,
    float clockwiseLimit,
    float anticlockwiseLimit,
    float rate)
  {
    return (double) angle >= 180.0 ? Math.Max(angle, (float) (360.0 + (double) anticlockwiseLimit * (double) rate)) : Math.Min(angle, clockwiseLimit * rate);
  }

  private void SetupEvents()
  {
    EventTrigger eventTrigger = this.GetComponent<EventTrigger>() ?? this.gameObject.AddComponent<EventTrigger>();
    EventTrigger.Entry entry = new EventTrigger.Entry()
    {
      eventID = EventTriggerType.BeginDrag
    };
    entry.callback.AddListener((UnityAction<BaseEventData>) (e =>
    {
      this.beingDragged = true;
      this.speed = Vector3.zero;
      this.averageSpeed = Vector3.zero;
      this.lastMousePosition = Vector2.zero;
    }));
    eventTrigger.triggers.Add(entry);
  }

  public void ResetShopShowWeaponRotation(Vector3 targetRotation)
  {
    Transform rotTarget = this.GetRotTarget();
    if (!(bool) (UnityEngine.Object) rotTarget)
      return;
    this.KillRotateTween();
    this._Tween = (Tween) DOTween.To((DOGetter<Quaternion>) (() => rotTarget.localRotation), (DOSetter<Quaternion>) (x =>
    {
      if (!(bool) (UnityEngine.Object) rotTarget)
        return;
      rotTarget.localRotation = x;
    }), targetRotation, 0.5f);
  }

  public void KillRotateTween()
  {
    if (this._Tween == null || !TweenExtensions.IsActive(this._Tween))
      return;
    TweenExtensions.Kill(this._Tween);
  }
}
