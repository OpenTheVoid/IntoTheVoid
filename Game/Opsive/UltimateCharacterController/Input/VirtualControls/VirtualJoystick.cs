// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Input.VirtualControls.VirtualJoystick
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Opsive.UltimateCharacterController.Input.VirtualControls;

public class VirtualJoystick : VirtualAxis, IDragHandler, IEventSystemHandler
{
  [Tooltip("A reference to the joystick that moves with the press position.")]
  [SerializeField]
  protected RectTransform m_Joystick;
  [Tooltip("The maximum number of pixels that the joystick can move.")]
  [SerializeField]
  protected float m_Radius = 100f;
  [Tooltip("The joystick will return a zero value when the radius is within the specified deadzone radius of the center.")]
  [SerializeField]
  protected float m_DeadzoneRadius = 5f;
  private Transform m_CanvasScalarTransform;
  private Vector2 m_JoystickStartPosition;

  protected override void Awake()
  {
    if ((Object) this.m_Joystick == (Object) null)
    {
      Debug.LogError((object) "Error: A joystick transform must be specified.");
      this.enabled = false;
    }
    else
    {
      this.m_CanvasScalarTransform = this.GetComponentInParent<CanvasScaler>().transform;
      this.m_JoystickStartPosition = this.m_Joystick.anchoredPosition;
      base.Awake();
    }
  }

  public void OnDrag(PointerEventData data)
  {
    Vector3 vector3 = (Object) this.m_CanvasScalarTransform == (Object) null ? Vector3.one : this.m_CanvasScalarTransform.localScale;
    this.m_DeltaPosition.x += data.delta.x / vector3.x;
    this.m_DeltaPosition.y += data.delta.y / vector3.y;
    this.m_DeltaPosition.x = Mathf.Clamp(this.m_DeltaPosition.x, -this.m_Radius, this.m_Radius);
    this.m_DeltaPosition.y = Mathf.Clamp(this.m_DeltaPosition.y, -this.m_Radius, this.m_Radius);
    if ((double) this.m_DeltaPosition.magnitude > (double) this.m_Radius)
      this.m_DeltaPosition = this.m_DeltaPosition.normalized * this.m_Radius;
    this.m_Joystick.anchoredPosition = this.m_JoystickStartPosition + this.m_DeltaPosition;
  }

  public override void OnPointerUp(PointerEventData data)
  {
    if (!this.m_Pressed)
      return;
    base.OnPointerUp(data);
    this.m_Joystick.anchoredPosition = this.m_JoystickStartPosition;
  }

  public override float GetAxis(string name)
  {
    if (!this.m_Pressed)
      return 0.0f;
    if (name == this.m_HorizontalInputName)
    {
      if ((double) Mathf.Abs(this.m_DeltaPosition.x) > (double) this.m_DeadzoneRadius)
        return this.m_DeltaPosition.x / this.m_Radius;
    }
    else if ((double) Mathf.Abs(this.m_DeltaPosition.y) > (double) this.m_DeadzoneRadius)
      return this.m_DeltaPosition.y / this.m_Radius;
    return 0.0f;
  }
}
