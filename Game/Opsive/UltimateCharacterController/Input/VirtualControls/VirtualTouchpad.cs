// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Input.VirtualControls.VirtualTouchpad
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Opsive.UltimateCharacterController.Input.VirtualControls;

public class VirtualTouchpad : VirtualAxis, IDragHandler, IEventSystemHandler
{
  [Tooltip("Should the input value be stopped if there is no movement on the touch pad?")]
  [SerializeField]
  protected bool m_RequireActiveDrag;
  [Tooltip("The value to dampen the drag value by when no longer dragging. The higher the value the quicker the drag value will decrease.")]
  [SerializeField]
  protected float m_ActiveDragDamping = 1f;
  private RectTransform m_RectTransform;
  private Vector2 m_LocalStartPosition;
  private Transform m_CanvasScalarTransform;
  private ScheduledEventBase m_ActiveDragScheduler;

  protected override void Awake()
  {
    base.Awake();
    this.m_RectTransform = this.GetComponent<RectTransform>();
    this.m_CanvasScalarTransform = this.GetComponentInParent<CanvasScaler>().transform;
  }

  public override void OnPointerDown(PointerEventData data)
  {
    base.OnPointerDown(data);
    RectTransformUtility.ScreenPointToLocalPointInRectangle(this.m_RectTransform, data.pressPosition, (UnityEngine.Camera) null, out this.m_LocalStartPosition);
  }

  public void OnDrag(PointerEventData data)
  {
    if (!RectTransformUtility.RectangleContainsScreenPoint(this.m_RectTransform, data.position, (UnityEngine.Camera) null))
      return;
    Vector3 vector3 = (UnityEngine.Object) this.m_CanvasScalarTransform == (UnityEngine.Object) null ? Vector3.one : this.m_CanvasScalarTransform.localScale;
    this.m_DeltaPosition.x += data.delta.x / vector3.x;
    this.m_DeltaPosition.y += data.delta.y / vector3.y;
    SchedulerBase.Cancel(this.m_ActiveDragScheduler);
    if (!this.m_RequireActiveDrag)
      return;
    this.m_ActiveDragScheduler = SchedulerBase.Schedule(Time.fixedDeltaTime, new Action(this.DampenDeltaPosition));
  }

  private void DampenDeltaPosition()
  {
    this.m_DeltaPosition = this.m_DeltaPosition / (1f + this.m_ActiveDragDamping);
    if ((double) this.m_DeltaPosition.sqrMagnitude <= 0.10000000149011612)
      return;
    this.m_ActiveDragScheduler = SchedulerBase.Schedule(Time.fixedDeltaTime, new Action(this.DampenDeltaPosition));
  }

  public override float GetAxis(string name)
  {
    if (!this.m_Pressed)
      return 0.0f;
    return name == this.m_HorizontalInputName ? this.m_DeltaPosition.x / (this.m_RectTransform.sizeDelta.x - this.m_LocalStartPosition.x) : this.m_DeltaPosition.y / (this.m_RectTransform.sizeDelta.y - this.m_LocalStartPosition.y);
  }
}
