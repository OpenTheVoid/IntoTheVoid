// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.RangeSlider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Runtime.CompilerServices;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Range Slider", 34)]
[ExecuteInEditMode]
[RequireComponent(typeof (RectTransform))]
public class RangeSlider : 
  Selectable,
  IDragHandler,
  IEventSystemHandler,
  IInitializePotentialDragHandler,
  ICanvasElement
{
  [SerializeField]
  private RectTransform m_FillRect;
  [SerializeField]
  private RectTransform m_LowHandleRect;
  [SerializeField]
  private RectTransform m_HighHandleRect;
  [Space]
  [SerializeField]
  private float m_MinValue;
  [SerializeField]
  private float m_MaxValue = 1f;
  [SerializeField]
  private bool m_WholeNumbers;
  [SerializeField]
  private float m_LowValue;
  [SerializeField]
  private float m_HighValue;
  [Space]
  [SerializeField]
  private RangeSlider.RangeSliderEvent m_OnValueChanged = new RangeSlider.RangeSliderEvent();
  private RangeSlider.InteractionState interactionState = RangeSlider.InteractionState.None;
  private Image m_FillImage;
  private Transform m_FillTransform;
  private RectTransform m_FillContainerRect;
  private Transform m_HighHandleTransform;
  private RectTransform m_HighHandleContainerRect;
  private Transform m_LowHandleTransform;
  private RectTransform m_LowHandleContainerRect;
  private Vector2 m_LowOffset = Vector2.zero;
  private Vector2 m_HighOffset = Vector2.zero;
  private DrivenRectTransformTracker m_Tracker;
  private bool m_DelayedUpdateVisuals;

  public RectTransform FillRect
  {
    get => this.m_FillRect;
    set
    {
      if (!RangeSlider.SetClass<RectTransform>(ref this.m_FillRect, value))
        return;
      this.UpdateCachedReferences();
      this.UpdateVisuals();
    }
  }

  public RectTransform LowHandleRect
  {
    get => this.m_LowHandleRect;
    set
    {
      if (!RangeSlider.SetClass<RectTransform>(ref this.m_LowHandleRect, value))
        return;
      this.UpdateCachedReferences();
      this.UpdateVisuals();
    }
  }

  public RectTransform HighHandleRect
  {
    get => this.m_HighHandleRect;
    set
    {
      if (!RangeSlider.SetClass<RectTransform>(ref this.m_HighHandleRect, value))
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
      if (!RangeSlider.SetStruct<float>(ref this.m_MinValue, value))
        return;
      this.SetLow(this.m_LowValue);
      this.SetHigh(this.m_HighValue);
      this.UpdateVisuals();
    }
  }

  public float MaxValue
  {
    get => this.m_MaxValue;
    set
    {
      if (!RangeSlider.SetStruct<float>(ref this.m_MaxValue, value))
        return;
      this.SetLow(this.m_LowValue);
      this.SetHigh(this.m_HighValue);
      this.UpdateVisuals();
    }
  }

  public bool WholeNumbers
  {
    get => this.m_WholeNumbers;
    set
    {
      if (!RangeSlider.SetStruct<bool>(ref this.m_WholeNumbers, value))
        return;
      this.SetLow(this.m_LowValue);
      this.SetHigh(this.m_HighValue);
      this.UpdateVisuals();
    }
  }

  public virtual float LowValue
  {
    get => this.WholeNumbers ? Mathf.Round(this.m_LowValue) : this.m_LowValue;
    set => this.SetLow(value);
  }

  public float NormalizedLowValue
  {
    get
    {
      return Mathf.Approximately(this.MinValue, this.MaxValue) ? 0.0f : Mathf.InverseLerp(this.MinValue, this.MaxValue, this.LowValue);
    }
    set => this.LowValue = Mathf.Lerp(this.MinValue, this.MaxValue, value);
  }

  public virtual float HighValue
  {
    get => this.WholeNumbers ? Mathf.Round(this.m_HighValue) : this.m_HighValue;
    set => this.SetHigh(value);
  }

  public float NormalizedHighValue
  {
    get
    {
      return Mathf.Approximately(this.MinValue, this.MaxValue) ? 0.0f : Mathf.InverseLerp(this.MinValue, this.MaxValue, this.HighValue);
    }
    set => this.HighValue = Mathf.Lerp(this.MinValue, this.MaxValue, value);
  }

  public virtual void SetValueWithoutNotify(float low, float high)
  {
    this.SetLow(low, false);
    this.SetHigh(high, false);
  }

  public RangeSlider.RangeSliderEvent OnValueChanged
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

  protected RangeSlider()
  {
  }

  public virtual void Rebuild(CanvasUpdate executing)
  {
  }

  public virtual void LayoutComplete()
  {
  }

  public virtual void GraphicUpdateComplete()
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
    this.SetLow(this.LowValue, false);
    this.SetHigh(this.HighValue, false);
    this.UpdateVisuals();
  }

  protected override void OnDisable()
  {
    this.m_Tracker.Clear();
    base.OnDisable();
  }

  protected virtual void Update()
  {
    if (!this.m_DelayedUpdateVisuals)
      return;
    this.m_DelayedUpdateVisuals = false;
    this.UpdateVisuals();
  }

  protected override void OnDidApplyAnimationProperties() => base.OnDidApplyAnimationProperties();

  private void UpdateCachedReferences()
  {
    if ((bool) (UnityEngine.Object) this.m_FillRect && (UnityEngine.Object) this.m_FillRect != (UnityEngine.Object) this.transform)
    {
      this.m_FillTransform = this.m_FillRect.transform;
      this.m_FillImage = this.m_FillRect.GetComponent<Image>();
      if ((UnityEngine.Object) this.m_FillTransform.parent != (UnityEngine.Object) null)
        this.m_FillContainerRect = this.m_FillTransform.parent.GetComponent<RectTransform>();
    }
    else
    {
      this.m_FillRect = (RectTransform) null;
      this.m_FillContainerRect = (RectTransform) null;
      this.m_FillImage = (Image) null;
    }
    if ((bool) (UnityEngine.Object) this.m_HighHandleRect && (UnityEngine.Object) this.m_HighHandleRect != (UnityEngine.Object) this.transform)
    {
      this.m_HighHandleTransform = this.m_HighHandleRect.transform;
      if ((UnityEngine.Object) this.m_HighHandleTransform.parent != (UnityEngine.Object) null)
        this.m_HighHandleContainerRect = this.m_HighHandleTransform.parent.GetComponent<RectTransform>();
    }
    else
    {
      this.m_HighHandleRect = (RectTransform) null;
      this.m_HighHandleContainerRect = (RectTransform) null;
    }
    if ((bool) (UnityEngine.Object) this.m_LowHandleRect && (UnityEngine.Object) this.m_LowHandleRect != (UnityEngine.Object) this.transform)
    {
      this.m_LowHandleTransform = this.m_LowHandleRect.transform;
      if (!((UnityEngine.Object) this.m_LowHandleTransform.parent != (UnityEngine.Object) null))
        return;
      this.m_LowHandleContainerRect = this.m_LowHandleTransform.parent.GetComponent<RectTransform>();
    }
    else
    {
      this.m_LowHandleRect = (RectTransform) null;
      this.m_LowHandleContainerRect = (RectTransform) null;
    }
  }

  private void SetLow(float input) => this.SetLow(input, true);

  protected virtual void SetLow(float input, bool sendCallback)
  {
    float f = Mathf.Clamp(input, this.MinValue, this.HighValue);
    if (this.WholeNumbers)
      f = Mathf.Round(f);
    if ((double) this.m_LowValue == (double) f)
      return;
    this.m_LowValue = f;
    this.UpdateVisuals();
    if (!sendCallback)
      return;
    UISystemProfilerApi.AddMarker("RangeSlider.lowValue", (UnityEngine.Object) this);
    this.m_OnValueChanged.Invoke(f, this.HighValue);
  }

  private void SetHigh(float input) => this.SetHigh(input, true);

  protected virtual void SetHigh(float input, bool sendCallback)
  {
    float f = Mathf.Clamp(input, this.LowValue, this.MaxValue);
    if (this.WholeNumbers)
      f = Mathf.Round(f);
    if ((double) this.m_HighValue == (double) f)
      return;
    this.m_HighValue = f;
    this.UpdateVisuals();
    if (!sendCallback)
      return;
    UISystemProfilerApi.AddMarker("RangeSlider.highValue", (UnityEngine.Object) this);
    this.m_OnValueChanged.Invoke(this.LowValue, f);
  }

  protected override void OnRectTransformDimensionsChange()
  {
    base.OnRectTransformDimensionsChange();
    if (!this.IsActive())
      return;
    this.UpdateVisuals();
  }

  private void UpdateVisuals()
  {
    this.m_Tracker.Clear();
    if ((UnityEngine.Object) this.m_FillContainerRect != (UnityEngine.Object) null)
    {
      this.m_Tracker.Add((UnityEngine.Object) this, this.m_FillRect, DrivenTransformProperties.Anchors);
      Vector2 zero = Vector2.zero;
      Vector2 one = Vector2.one;
      zero[0] = (this.NormalizedLowValue);
      one[0] = (this.NormalizedHighValue);
      this.m_FillRect.anchorMin = zero;
      this.m_FillRect.anchorMax = one;
    }
    if ((UnityEngine.Object) this.m_LowHandleContainerRect != (UnityEngine.Object) null)
    {
      this.m_Tracker.Add((UnityEngine.Object) this, this.m_LowHandleRect, DrivenTransformProperties.Anchors);
      Vector2 zero = Vector2.zero;
      Vector2 one = Vector2.one;
      ref Vector2 local = ref zero;
      float normalizedLowValue;
      one[0] = (normalizedLowValue = this.NormalizedLowValue);
      double num = (double) normalizedLowValue;
      local[0] = ((float) num);
      this.m_LowHandleRect.anchorMin = zero;
      this.m_LowHandleRect.anchorMax = one;
    }
    if (!((UnityEngine.Object) this.m_HighHandleContainerRect != (UnityEngine.Object) null))
      return;
    this.m_Tracker.Add((UnityEngine.Object) this, this.m_HighHandleRect, DrivenTransformProperties.Anchors);
    Vector2 zero1 = Vector2.zero;
    Vector2 one1 = Vector2.one;
    ref Vector2 local1 = ref zero1;
    float normalizedHighValue;
    one1[0] = (normalizedHighValue = this.NormalizedHighValue);
    double num1 = (double) normalizedHighValue;
    local1[0] = ((float) num1);
    this.m_HighHandleRect.anchorMin = zero1;
    this.m_HighHandleRect.anchorMax = one1;
  }

  private void UpdateDrag(PointerEventData eventData, Camera cam)
  {
    switch (this.interactionState)
    {
      case RangeSlider.InteractionState.Low:
        this.NormalizedLowValue = this.CalculateDrag(eventData, cam, this.m_LowHandleContainerRect, this.m_LowOffset);
        break;
      case RangeSlider.InteractionState.High:
        this.NormalizedHighValue = this.CalculateDrag(eventData, cam, this.m_HighHandleContainerRect, this.m_HighOffset);
        break;
      case RangeSlider.InteractionState.Bar:
        this.CalculateBarDrag(eventData, cam);
        break;
    }
  }

  private float CalculateDrag(
    PointerEventData eventData,
    Camera cam,
    RectTransform containerRect,
    Vector2 offset)
  {
    RectTransform rect1 = containerRect ?? this.m_FillContainerRect;
    if ((UnityEngine.Object) rect1 != (UnityEngine.Object) null)
    {
      Rect rect2 = rect1.rect;
      Vector2 vector2_1 = rect2.size;
      Vector2 localPoint;
      if ((double) vector2_1[0] > 0.0 && RectTransformUtility.ScreenPointToLocalPointInRectangle(rect1, eventData.position, cam, out localPoint))
      {
        Vector2 vector2_2 = localPoint;
        rect2 = rect1.rect;
        Vector2 position = rect2.position;
        vector2_1 = vector2_2 - position - offset;
        double num1 = (double) vector2_1[0];
        rect2 = rect1.rect;
        vector2_1 = rect2.size;
        double num2 = (double) vector2_1[0];
        return Mathf.Clamp01((float) (num1 / num2));
      }
    }
    return 0.0f;
  }

  private void CalculateBarDrag(PointerEventData eventData, Camera cam)
  {
    RectTransform fillContainerRect = this.m_FillContainerRect;
    if (!((UnityEngine.Object) fillContainerRect != (UnityEngine.Object) null))
      return;
    Vector2 size = fillContainerRect.rect.size;
    Vector2 localPoint;
    if ((double) size[0] <= 0.0 || !RectTransformUtility.ScreenPointToLocalPointInRectangle(fillContainerRect, eventData.position, cam, out localPoint))
      return;
    Vector2 vector2 = localPoint - fillContainerRect.rect.position;
    if ((double) this.NormalizedLowValue < 0.0 || (double) this.NormalizedHighValue > 1.0)
      return;
    float num1 = (float) (((double) this.NormalizedHighValue + (double) this.NormalizedLowValue) / 2.0);
    double num2 = (double) vector2[0];
    size = fillContainerRect.rect.size;
    double num3 = (double) size[0];
    float num4 = Mathf.Clamp01((float) (num2 / num3)) - num1;
    if ((double) this.NormalizedLowValue + (double) num4 < 0.0)
      num4 = -this.NormalizedLowValue;
    else if ((double) this.NormalizedHighValue + (double) num4 > 1.0)
      num4 = 1f - this.NormalizedHighValue;
    this.NormalizedLowValue += num4;
    this.NormalizedHighValue += num4;
  }

  private bool MayDrag(PointerEventData eventData)
  {
    return this.IsActive() && this.IsInteractable() && eventData.button == PointerEventData.InputButton.Left;
  }

  public override void OnPointerDown(PointerEventData eventData)
  {
    if (!this.MayDrag(eventData))
      return;
    this.m_LowOffset = this.m_HighOffset = Vector2.zero;
    if ((UnityEngine.Object) this.m_HighHandleRect != (UnityEngine.Object) null && RectTransformUtility.RectangleContainsScreenPoint(this.m_HighHandleRect, eventData.position, eventData.enterEventCamera))
    {
      Vector2 localPoint;
      if (RectTransformUtility.ScreenPointToLocalPointInRectangle(this.m_HighHandleRect, eventData.position, eventData.pressEventCamera, out localPoint))
        this.m_HighOffset = localPoint;
      this.interactionState = RangeSlider.InteractionState.High;
      if (this.transition == Selectable.Transition.ColorTint)
        this.targetGraphic = this.m_HighHandleRect.GetComponent<Graphic>();
    }
    else if ((UnityEngine.Object) this.m_LowHandleRect != (UnityEngine.Object) null && RectTransformUtility.RectangleContainsScreenPoint(this.m_LowHandleRect, eventData.position, eventData.enterEventCamera))
    {
      Vector2 localPoint;
      if (RectTransformUtility.ScreenPointToLocalPointInRectangle(this.m_LowHandleRect, eventData.position, eventData.pressEventCamera, out localPoint))
        this.m_LowOffset = localPoint;
      this.interactionState = RangeSlider.InteractionState.Low;
      if (this.transition == Selectable.Transition.ColorTint)
        this.targetGraphic = this.m_LowHandleRect.GetComponent<Graphic>();
    }
    else
    {
      this.UpdateDrag(eventData, eventData.pressEventCamera);
      this.interactionState = RangeSlider.InteractionState.Bar;
      if (this.transition == Selectable.Transition.ColorTint)
        this.targetGraphic = (Graphic) this.m_FillImage;
    }
    base.OnPointerDown(eventData);
  }

  public virtual void OnDrag(PointerEventData eventData)
  {
    if (!this.MayDrag(eventData))
      return;
    this.UpdateDrag(eventData, eventData.pressEventCamera);
  }

  public override void OnPointerUp(PointerEventData eventData)
  {
    base.OnPointerUp(eventData);
    this.interactionState = RangeSlider.InteractionState.None;
  }

  public override void OnMove(AxisEventData eventData)
  {
  }

  public virtual void OnInitializePotentialDrag(PointerEventData eventData)
  {
    eventData.useDragThreshold = false;
  }

  Transform ICanvasElement.transform => this.transform;

  [Serializable]
  public class RangeSliderEvent : UnityEvent<float, float>
  {
  }

  private enum InteractionState
  {
    Low,
    High,
    Bar,
    None,
  }
}
