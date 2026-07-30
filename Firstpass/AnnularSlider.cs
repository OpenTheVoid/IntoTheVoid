// Decompiled with JetBrains decompiler
// Type: AnnularSlider
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (RectTransform))]
[ExecuteInEditMode]
public class AnnularSlider : Selectable, IDragHandler, IEventSystemHandler, ICanvasElement
{
  [SerializeField]
  private Image _fillImage;
  [SerializeField]
  private Image.Origin360 _fillOrigin;
  [SerializeField]
  private bool _clockwise;
  [SerializeField]
  private bool _wholeNumbers;
  [SerializeField]
  private float _minValue;
  [SerializeField]
  private float _maxValue = 1f;
  [SerializeField]
  private float _maxAngle = 360f;
  [SerializeField]
  private float _value;
  [SerializeField]
  private RectTransform _handleRect;
  [SerializeField]
  private float _radius = 10f;
  [SerializeField]
  private bool _towardCenter;
  [SerializeField]
  private AnnularSlider.DragValueEvent _onValueChanged = new AnnularSlider.DragValueEvent();
  [SerializeField]
  private AnnularSlider.DragEvent _onBeginDragged = new AnnularSlider.DragEvent();
  [SerializeField]
  private AnnularSlider.DragEvent _onDragging = new AnnularSlider.DragEvent();
  [SerializeField]
  private AnnularSlider.DragEvent _onEndDragged = new AnnularSlider.DragEvent();
  private bool _delayedUpdateVisuals;

  public Image FillImage
  {
    get => this._fillImage;
    set
    {
      if (!AnnularSlider.SetClass<Image>(ref this._fillImage, value))
        return;
      this.UpdateCachedReferences();
      this.UpdateVisuals();
    }
  }

  public Image.Origin360 FillOrigin
  {
    get => this._fillOrigin;
    set
    {
      if (!AnnularSlider.SetStruct<Image.Origin360>(ref this._fillOrigin, value))
        return;
      this.UpdateVisuals();
    }
  }

  public bool Clockwise
  {
    get => this._clockwise;
    set
    {
      if (!AnnularSlider.SetStruct<bool>(ref this._clockwise, value))
        return;
      this.UpdateVisuals();
    }
  }

  public bool WholeNumbers
  {
    get => this._wholeNumbers;
    set
    {
      if (!AnnularSlider.SetStruct<bool>(ref this._wholeNumbers, value))
        return;
      this.UpdateValue(this._value);
      this.UpdateVisuals();
    }
  }

  public float MinValue
  {
    get => this._minValue;
    set
    {
      if (!AnnularSlider.SetStruct<float>(ref this._minValue, value))
        return;
      this.UpdateValue(this._value);
      this.UpdateVisuals();
    }
  }

  public float MaxValue
  {
    get => this._maxValue;
    set
    {
      if (!AnnularSlider.SetStruct<float>(ref this._maxValue, value))
        return;
      this.UpdateValue(this._value);
      this.UpdateVisuals();
    }
  }

  public float MaxAngle
  {
    get => this._maxAngle;
    set
    {
      if (!AnnularSlider.SetStruct<float>(ref this._maxAngle, value))
        return;
      this.UpdateVisuals();
    }
  }

  public float Value
  {
    get => this._wholeNumbers ? Mathf.Round(this._value) : this._value;
    set => this.UpdateValue(value);
  }

  public RectTransform HandleRect
  {
    get => this._handleRect;
    set
    {
      if (!AnnularSlider.SetClass<RectTransform>(ref this._handleRect, value))
        return;
      this.UpdateVisuals();
    }
  }

  public float Radius
  {
    get => this._radius;
    set
    {
      if (!AnnularSlider.SetStruct<float>(ref this._radius, value))
        return;
      this.UpdateVisuals();
    }
  }

  public bool TowardCenter
  {
    get => this._towardCenter;
    set
    {
      if (!AnnularSlider.SetStruct<bool>(ref this._towardCenter, value))
        return;
      this.UpdateVisuals();
    }
  }

  public AnnularSlider.DragValueEvent OnValueChanged
  {
    get => this._onValueChanged;
    set => this._onValueChanged = value;
  }

  public AnnularSlider.DragEvent OnBeginDragged
  {
    get => this._onBeginDragged;
    set => this._onBeginDragged = value;
  }

  public AnnularSlider.DragEvent OnDragging
  {
    get => this._onDragging;
    set => this._onDragging = value;
  }

  public AnnularSlider.DragEvent OnEndDragged
  {
    get => this._onEndDragged;
    set => this._onEndDragged = value;
  }

  public float NormalizedValue
  {
    get
    {
      return Mathf.Approximately(this._minValue, this._maxValue) ? 0.0f : Mathf.InverseLerp(this._minValue, this._maxValue, this.Value);
    }
    set => this.Value = Mathf.Lerp(this._minValue, this._maxValue, value);
  }

  protected override void OnEnable()
  {
    base.OnEnable();
    this.UpdateCachedReferences();
    this.UpdateValue(this._value, false);
    this.UpdateVisuals();
  }

  protected virtual void Update()
  {
    if (!this._delayedUpdateVisuals)
      return;
    this._delayedUpdateVisuals = false;
    this.UpdateVisuals();
  }

  public override void OnPointerDown(PointerEventData eventData)
  {
    if (!this.MayEvent(eventData))
      return;
    this.OnBeginDragged.Invoke();
  }

  public void OnDrag(PointerEventData eventData)
  {
    if (!this.MayEvent(eventData))
      return;
    this._onDragging.Invoke();
    Vector2 localPoint;
    if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(this._fillImage.rectTransform, eventData.position, eventData.pressEventCamera, out localPoint))
      return;
    float num = this.GetAngleFromFillOrigin(localPoint);
    if ((double) num > (double) this._maxAngle)
      num = (double) num - (double) this._maxAngle < 360.0 - (double) num ? this._maxAngle : 0.0f;
    this.NormalizedValue = num / this._maxAngle;
    this.UpdateVisuals();
  }

  public override void OnPointerUp(PointerEventData eventData)
  {
    if (!this.MayEvent(eventData))
      return;
    this.OnEndDragged.Invoke();
  }

  public void Rebuild(CanvasUpdate executing)
  {
  }

  public void LayoutComplete()
  {
  }

  public void GraphicUpdateComplete()
  {
  }

  private bool MayEvent(PointerEventData eventData)
  {
    return this.IsActive() && this.IsInteractable() && eventData.button == PointerEventData.InputButton.Left;
  }

  private void UpdateCachedReferences()
  {
    if (!(bool) (UnityEngine.Object) this._fillImage)
      return;
    this._fillImage.type = Image.Type.Filled;
    this._fillImage.fillMethod = Image.FillMethod.Radial360;
    this._fillImage.fillOrigin = (int) this._fillOrigin;
    this._fillImage.fillClockwise = this._clockwise;
  }

  private void UpdateVisuals()
  {
    float angle = this.NormalizedValue * this._maxAngle;
    if ((bool) (UnityEngine.Object) this._fillImage)
      this._fillImage.fillAmount = angle / 360f;
    if (!(bool) (UnityEngine.Object) this._handleRect)
      return;
    this._handleRect.transform.localPosition = (Vector3) this.GetPointFromFillOrigin(ref angle);
    if (!this._towardCenter)
      return;
    this._handleRect.transform.localEulerAngles = new Vector3(0.0f, 0.0f, angle);
  }

  private void UpdateValue(float value, bool sendCallback = true)
  {
    value = Mathf.Clamp(value, this._minValue, this._maxValue);
    if (this._wholeNumbers)
      value = Mathf.Round(value);
    if (this._value.Equals(value))
      return;
    this._value = value;
    this.UpdateVisuals();
    if (!sendCallback)
      return;
    this._onValueChanged.Invoke(this._value);
  }

  private float GetAngleFromFillOrigin(Vector2 point)
  {
    float num = Mathf.Atan2(point.y, point.x) * 57.29578f;
    float angleFromFillOrigin;
    switch (this._fillOrigin)
    {
      case Image.Origin360.Bottom:
        angleFromFillOrigin = this._clockwise ? 270f - num : 90f + num;
        break;
      case Image.Origin360.Right:
        angleFromFillOrigin = this._clockwise ? -num : num;
        break;
      case Image.Origin360.Top:
        angleFromFillOrigin = this._clockwise ? 90f - num : 270f + num;
        break;
      case Image.Origin360.Left:
        angleFromFillOrigin = this._clockwise ? 180f - num : 180f + num;
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
    if ((double) angleFromFillOrigin > 360.0)
      angleFromFillOrigin -= 360f;
    if ((double) angleFromFillOrigin < 0.0)
      angleFromFillOrigin += 360f;
    return angleFromFillOrigin;
  }

  private Vector2 GetPointFromFillOrigin(ref float angle)
  {
    switch (this._fillOrigin)
    {
      case Image.Origin360.Bottom:
        angle = this._clockwise ? 270f - angle : angle - 90f;
        break;
      case Image.Origin360.Right:
        angle = this._clockwise ? -angle : angle;
        break;
      case Image.Origin360.Top:
        angle = this._clockwise ? 90f - angle : 90f + angle;
        break;
      case Image.Origin360.Left:
        angle = this._clockwise ? 180f - angle : 180f + angle;
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
    float f = angle * ((float) Math.PI / 180f);
    return new Vector2(Mathf.Cos(f) * this._radius, Mathf.Sin(f) * this._radius);
  }

  private static bool SetStruct<T>(ref T setValue, T value) where T : struct
  {
    if (EqualityComparer<T>.Default.Equals(setValue, value))
      return false;
    setValue = value;
    return true;
  }

  private static bool SetClass<T>(ref T setValue, T value) where T : class
  {
    if ((object) setValue == null && (object) value == null || (object) setValue != null && setValue.Equals((object) value))
      return false;
    setValue = value;
    return true;
  }

  Transform ICanvasElement.transform => this.transform;

  [Serializable]
  public class DragEvent : UnityEvent
  {
  }

  [Serializable]
  public class DragValueEvent : UnityEvent<float>
  {
  }
}
