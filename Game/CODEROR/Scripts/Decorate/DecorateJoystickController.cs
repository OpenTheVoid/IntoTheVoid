// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Decorate.DecorateJoystickController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace CODEROR.Scripts.Decorate;

public class DecorateJoystickController : 
  MonoBehaviour,
  IPointerDownHandler,
  IEventSystemHandler,
  IDragHandler,
  IPointerUpHandler
{
  private RectTransform _rectJoystickHat;
  private RectTransform _rectJoystickEffect;
  private Vector2 _startPos;
  private bool _isPressed;
  private readonly float _rotation = 30f;
  private Vector2 _lastPosition;

  private void Start()
  {
    this._rectJoystickHat = this.transform.Find("Move-Joystick-Hat").GetComponent<RectTransform>();
    this._rectJoystickEffect = this.transform.Find("Move-Joystick-Effect/Effect").GetComponent<RectTransform>();
    this._startPos = (Vector2) this._rectJoystickHat.localPosition;
    this._rectJoystickEffect.gameObject.CustomActive(false);
  }

  private void Update()
  {
  }

  public void OnPointerDown(PointerEventData eventData)
  {
    this._isPressed = true;
    this._lastPosition = eventData.position;
  }

  public void OnDrag(PointerEventData eventData)
  {
    if (!this._isPressed || (double) (eventData.position - this._lastPosition).sqrMagnitude <= 1.0 / 1000.0)
      return;
    Vector2 normalized = (eventData.position - this._lastPosition).normalized;
    this._rectJoystickHat.localPosition = (Vector3) (this._startPos + normalized * 50f);
    Singleton<DecorateManager>.instance.JoystickDir = normalized;
    this._rectJoystickEffect.rotation = Quaternion.Euler(0.0f, 0.0f, this.GetAngle360(this._lastPosition, eventData.position) - 90f + this._rotation);
    if (this._rectJoystickEffect.gameObject.activeSelf)
      return;
    this._rectJoystickEffect.gameObject.CustomActive(true);
  }

  public void OnPointerUp(PointerEventData eventData)
  {
    this._isPressed = false;
    this._rectJoystickHat.localPosition = (Vector3) this._startPos;
    this._rectJoystickEffect.gameObject.CustomActive(false);
    Singleton<DecorateManager>.instance.JoystickDir = Vector2.zero;
  }

  private float GetAngle360(Vector2 from, Vector2 to)
  {
    Vector2 vector2 = to - from;
    float num = Mathf.Atan2(vector2.y, vector2.x) * 57.29578f;
    return (double) num < 0.0 ? num + 360f : num;
  }
}
