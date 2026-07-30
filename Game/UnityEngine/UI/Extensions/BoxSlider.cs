// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.BoxSlider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Runtime.CompilerServices;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (RectTransform))]
[AddComponentMenu("UI/Extensions/BoxSlider")]
public class BoxSlider : 
  Selectable,
  IDragHandler,
  IEventSystemHandler,
  IInitializePotentialDragHandler,
  ICanvasElement
{
  [SerializeField]
  private RectTransform m_HandleRect;
  [Space(6f)]
  [SerializeField]
  private float m_MinValue;
  [SerializeField]
  private float m_MaxValue = 1f;
  [SerializeField]
  private bool m_WholeNumbers;
  [SerializeField]
  private float m_ValueX = 1f;
  [SerializeField]
  private float m_ValueY = 1f;
  [Space(6f)]
  [SerializeField]
  private BoxSlider.BoxSliderEvent m_OnValueChanged = new BoxSlider.BoxSliderEvent();
  private Transform m_HandleTransform;
  private RectTransform m_HandleContainerRect;
  private Vector2 m_Offset = Vector2.zero;
  private DrivenRectTransformTracker m_Tracker;

  public RectTransform HandleRect
  {
    get => this.m_HandleRect;
    set
    {
      if (!BoxSlider.SetClass<RectTransform>(ref this.m_HandleRect, value))
        return;
      this.UpdateCachedReferences();
      this.UpdateVisuals();
    }
  }

  public float MinValue
  {
    get => this.m_MinValue;
    set
    {
      if (!BoxSlider.SetStruct<float>(ref this.m_MinValue, value))
        return;
      this.SetX(this.m_ValueX);
      this.SetY(this.m_ValueY);
      this.UpdateVisuals();
    }
  }

  public float MaxValue
  {
    get => this.m_MaxValue;
    set
    {
      if (!BoxSlider.SetStruct<float>(ref this.m_MaxValue, value))
        return;
      this.SetX(this.m_ValueX);
      this.SetY(this.m_ValueY);
      this.UpdateVisuals();
    }
  }

  public bool WholeNumbers
  {
    get => this.m_WholeNumbers;
    set
    {
      if (!BoxSlider.SetStruct<bool>(ref this.m_WholeNumbers, value))
        return;
      this.SetX(this.m_ValueX);
      this.SetY(this.m_ValueY);
      this.UpdateVisuals();
    }
  }

  public float ValueX
  {
    get => this.WholeNumbers ? Mathf.Round(this.m_ValueX) : this.m_ValueX;
    set => this.SetX(value);
  }

  public float NormalizedValueX
  {
    get
    {
      return Mathf.Approximately(this.MinValue, this.MaxValue) ? 0.0f : Mathf.InverseLerp(this.MinValue, this.MaxValue, this.ValueX);
    }
    set => this.ValueX = Mathf.Lerp(this.MinValue, this.MaxValue, value);
  }

  public float ValueY
  {
    get => this.WholeNumbers ? Mathf.Round(this.m_ValueY) : this.m_ValueY;
    set => this.SetY(value);
  }

  public float NormalizedValueY
  {
    get
    {
      return Mathf.Approximately(this.MinValue, this.MaxValue) ? 0.0f : Mathf.InverseLerp(this.MinValue, this.MaxValue, this.ValueY);
    }
    set => this.ValueY = Mathf.Lerp(this.MinValue, this.MaxValue, value);
  }

  public BoxSlider.BoxSliderEvent OnValueChanged
  {
    get => this.m_OnValueChanged;
    set => this.m_OnValueChanged = value;
  }

  private float StepSize
  {
    get
    {
      return !this.WholeNumbers ? (float) (((double) this.MaxValue - (double) this.MinValue) * 0.10000000149011612) : 1f;
    }
  }

  protected BoxSlider()
  {
  }

  public virtual void Rebuild(CanvasUpdate executing)
  {
  }

  public void LayoutComplete()
  {
  }

  public void GraphicUpdateComplete()
  {
  }

  public static bool SetClass<T>(ref T currentValue, T newValue) where T : class
  {
    if ((object) currentValue == null && (object) newValue == null || (object) currentValue != null && currentValue.Equals((object) newValue))
      return false;
    currentValue = newValue;
    return true;
  }

  public static bool SetStruct<T>(ref T currentValue, T newValue) where T : struct
  {
    if (currentValue.Equals((object) newValue))
      return false;
    currentValue = newValue;
    return true;
  }

  protected override void OnEnable()
  {
    base.OnEnable();
    this.UpdateCachedReferences();
    this.SetX(this.m_ValueX, false);
    this.SetY(this.m_ValueY, false);
    this.UpdateVisuals();
  }

  protected override void OnDisable()
  {
    this.m_Tracker.Clear();
    base.OnDisable();
  }

  private void UpdateCachedReferences()
  {
    if ((bool) (UnityEngine.Object) this.m_HandleRect)
    {
      this.m_HandleTransform = this.m_HandleRect.transform;
      if (!((UnityEngine.Object) this.m_HandleTransform.parent != (UnityEngine.Object) null))
        return;
      this.m_HandleContainerRect = this.m_HandleTransform.parent.GetComponent<RectTransform>();
    }
    else
      this.m_HandleContainerRect = (RectTransform) null;
  }

  private void SetX(float input) => this.SetX(input, true);

  private void SetX(float input, bool sendCallback)
  {
    float f = Mathf.Clamp(input, this.MinValue, this.MaxValue);
    if (this.WholeNumbers)
      f = Mathf.Round(f);
    if ((double) this.m_ValueX == (double) f)
      return;
    this.m_ValueX = f;
    this.UpdateVisuals();
    if (!sendCallback)
      return;
    this.m_OnValueChanged.Invoke(f, this.ValueY);
  }

  private void SetY(float input) => this.SetY(input, true);

  private void SetY(float input, bool sendCallback)
  {
    float f = Mathf.Clamp(input, this.MinValue, this.MaxValue);
    if (this.WholeNumbers)
      f = Mathf.Round(f);
    if ((double) this.m_ValueY == (double) f)
      return;
    this.m_ValueY = f;
    this.UpdateVisuals();
    if (!sendCallback)
      return;
    this.m_OnValueChanged.Invoke(this.ValueX, f);
  }

  protected override void OnRectTransformDimensionsChange()
  {
    base.OnRectTransformDimensionsChange();
    this.UpdateVisuals();
  }

  private void UpdateVisuals()
  {
    this.m_Tracker.Clear();
    if (!((UnityEngine.Object) this.m_HandleContainerRect != (UnityEngine.Object) null))
      return;
    this.m_Tracker.Add((UnityEngine.Object) this, this.m_HandleRect, DrivenTransformProperties.Anchors);
    Vector2 zero = Vector2.zero;
    Vector2 one = Vector2.one;
    ref Vector2 local1 = ref zero;
    float normalizedValueX;
    one[0] = (normalizedValueX = this.NormalizedValueX);
    double num1 = (double) normalizedValueX;
    local1[0] = ((float) num1);
    ref Vector2 local2 = ref zero;
    float normalizedValueY;
    one[1] = (normalizedValueY = this.NormalizedValueY);
    double num2 = (double) normalizedValueY;
    local2[1] = ((float) num2);
    if (!Application.isPlaying)
      return;
    this.m_HandleRect.anchorMin = zero;
    this.m_HandleRect.anchorMax = one;
  }

  private void UpdateDrag(PointerEventData eventData, Camera cam)
  {
    RectTransform handleContainerRect = this.m_HandleContainerRect;
    if (!((UnityEngine.Object) handleContainerRect != (UnityEngine.Object) null))
      return;
    Vector2 vector2_1 = handleContainerRect.rect.size;
    Vector2 localPoint;
    if ((double) vector2_1[0] <= 0.0 || !RectTransformUtility.ScreenPointToLocalPointInRectangle(handleContainerRect, eventData.position, cam, out localPoint))
      return;
    Vector2 vector2_2 = localPoint - handleContainerRect.rect.position;
    vector2_1 = vector2_2 - this.m_Offset;
    double num1 = (double) vector2_1[0];
    vector2_1 = handleContainerRect.rect.size;
    double num2 = (double) vector2_1[0];
    this.NormalizedValueX = Mathf.Clamp01((float) (num1 / num2));
    vector2_1 = vector2_2 - this.m_Offset;
    double num3 = (double) vector2_1[1];
    vector2_1 = handleContainerRect.rect.size;
    double num4 = (double) vector2_1[1];
    this.NormalizedValueY = Mathf.Clamp01((float) (num3 / num4));
  }

  private bool CanDrag(PointerEventData eventData)
  {
    return this.IsActive() && this.IsInteractable() && eventData.button == PointerEventData.InputButton.Left;
  }

  public override void OnPointerDown(PointerEventData eventData)
  {
    if (!this.CanDrag(eventData))
      return;
    base.OnPointerDown(eventData);
    this.m_Offset = Vector2.zero;
    if ((UnityEngine.Object) this.m_HandleContainerRect != (UnityEngine.Object) null && RectTransformUtility.RectangleContainsScreenPoint(this.m_HandleRect, eventData.position, eventData.enterEventCamera))
    {
      Vector2 localPoint;
      if (RectTransformUtility.ScreenPointToLocalPointInRectangle(this.m_HandleRect, eventData.position, eventData.pressEventCamera, out localPoint))
        this.m_Offset = localPoint;
      this.m_Offset.y = -this.m_Offset.y;
    }
    else
      this.UpdateDrag(eventData, eventData.pressEventCamera);
  }

  public virtual void OnDrag(PointerEventData eventData)
  {
    if (!this.CanDrag(eventData))
      return;
    this.UpdateDrag(eventData, eventData.pressEventCamera);
  }

  public virtual void OnInitializePotentialDrag(PointerEventData eventData)
  {
    eventData.useDragThreshold = false;
  }

  Transform ICanvasElement.transform => this.transform;

  public enum Direction
  {
    LeftToRight,
    RightToLeft,
    BottomToTop,
    TopToBottom,
  }

  [Serializable]
  public class BoxSliderEvent : UnityEvent<float, float>
  {
  }

  private enum Axis
  {
    Horizontal,
    Vertical,
  }
}
