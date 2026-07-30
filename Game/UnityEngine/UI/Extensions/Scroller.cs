// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.Scroller
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI.Extensions.EasingCore;

#nullable disable
namespace UnityEngine.UI.Extensions;

public class Scroller : 
  UIBehaviour,
  IPointerUpHandler,
  IEventSystemHandler,
  IPointerDownHandler,
  IBeginDragHandler,
  IEndDragHandler,
  IDragHandler,
  IScrollHandler
{
  [SerializeField]
  private RectTransform viewport;
  [SerializeField]
  private ScrollDirection scrollDirection;
  [SerializeField]
  private MovementType movementType = MovementType.Elastic;
  [SerializeField]
  private float elasticity = 0.1f;
  [SerializeField]
  private float scrollSensitivity = 1f;
  [SerializeField]
  private bool inertia = true;
  [SerializeField]
  private float decelerationRate = 0.03f;
  [SerializeField]
  private Scroller.Snap snap = new Scroller.Snap()
  {
    Enable = true,
    VelocityThreshold = 0.5f,
    Duration = 0.3f,
    Easing = Ease.InOutCubic
  };
  [SerializeField]
  private bool draggable = true;
  [SerializeField]
  private Scrollbar scrollbar;
  private readonly Scroller.AutoScrollState autoScrollState = new Scroller.AutoScrollState();
  private Action<float> onValueChanged;
  private Action<int> onSelectionChanged;
  private Vector2 beginDragPointerPosition;
  private float scrollStartPosition;
  private float prevPosition;
  private float currentPosition;
  private int totalCount;
  private bool hold;
  private bool scrolling;
  private bool dragging;
  private float velocity;
  private static readonly EasingFunction DefaultEasingFunction = Easing.Get(Ease.OutCubic);

  public float ViewportSize
  {
    get
    {
      return this.scrollDirection != ScrollDirection.Horizontal ? this.viewport.rect.size.y : this.viewport.rect.size.x;
    }
  }

  public ScrollDirection ScrollDirection => this.scrollDirection;

  public MovementType MovementType
  {
    get => this.movementType;
    set => this.movementType = value;
  }

  public float Elasticity
  {
    get => this.elasticity;
    set => this.elasticity = value;
  }

  public float ScrollSensitivity
  {
    get => this.scrollSensitivity;
    set => this.scrollSensitivity = value;
  }

  public bool Inertia
  {
    get => this.inertia;
    set => this.inertia = value;
  }

  public float DecelerationRate
  {
    get => this.decelerationRate;
    set => this.decelerationRate = value;
  }

  public bool SnapEnabled
  {
    get => this.snap.Enable;
    set => this.snap.Enable = value;
  }

  public bool Draggable
  {
    get => this.draggable;
    set => this.draggable = value;
  }

  public Scrollbar Scrollbar => this.scrollbar;

  public float Position
  {
    get => this.currentPosition;
    set
    {
      this.autoScrollState.Reset();
      this.velocity = 0.0f;
      this.dragging = false;
      this.UpdatePosition(value);
    }
  }

  protected override void Start()
  {
    base.Start();
    if (!(bool) (UnityEngine.Object) this.scrollbar)
      return;
    this.scrollbar.onValueChanged.AddListener((UnityAction<float>) (x => this.UpdatePosition(x * ((float) this.totalCount - 1f), false)));
  }

  public void OnValueChanged(Action<float> callback) => this.onValueChanged = callback;

  public void OnSelectionChanged(Action<int> callback) => this.onSelectionChanged = callback;

  public void SetTotalCount(int totalCount) => this.totalCount = totalCount;

  public void ScrollTo(float position, float duration, Action onComplete = null)
  {
    this.ScrollTo(position, duration, Ease.OutCubic, onComplete);
  }

  public void ScrollTo(float position, float duration, Ease easing, Action onComplete = null)
  {
    this.ScrollTo(position, duration, Easing.Get(easing), onComplete);
  }

  public void ScrollTo(
    float position,
    float duration,
    EasingFunction easingFunction,
    Action onComplete = null)
  {
    if ((double) duration <= 0.0)
    {
      this.Position = this.CircularPosition(position, this.totalCount);
      if (onComplete == null)
        return;
      onComplete();
    }
    else
    {
      this.autoScrollState.Reset();
      this.autoScrollState.Enable = true;
      this.autoScrollState.Duration = duration;
      this.autoScrollState.EasingFunction = easingFunction ?? Scroller.DefaultEasingFunction;
      this.autoScrollState.StartTime = Time.unscaledTime;
      this.autoScrollState.EndPosition = this.currentPosition + this.CalculateMovementAmount(this.currentPosition, position);
      this.autoScrollState.OnComplete = onComplete;
      this.velocity = 0.0f;
      this.scrollStartPosition = this.currentPosition;
      this.UpdateSelection(Mathf.RoundToInt(this.CircularPosition(this.autoScrollState.EndPosition, this.totalCount)));
    }
  }

  public void JumpTo(int index)
  {
    if (index < 0 || index > this.totalCount - 1)
      throw new ArgumentOutOfRangeException(nameof (index));
    this.UpdateSelection(index);
    this.Position = (float) index;
  }

  public MovementDirection GetMovementDirection(int sourceIndex, int destIndex)
  {
    float movementAmount = this.CalculateMovementAmount((float) sourceIndex, (float) destIndex);
    return this.scrollDirection != ScrollDirection.Horizontal ? ((double) movementAmount <= 0.0 ? MovementDirection.Down : MovementDirection.Up) : ((double) movementAmount <= 0.0 ? MovementDirection.Right : MovementDirection.Left);
  }

  void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
  {
    if (!this.draggable || eventData.button != PointerEventData.InputButton.Left)
      return;
    this.hold = true;
    this.velocity = 0.0f;
    this.autoScrollState.Reset();
  }

  void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
  {
    if (!this.draggable || eventData.button != PointerEventData.InputButton.Left)
      return;
    if (this.hold && this.snap.Enable)
    {
      this.UpdateSelection(Mathf.Clamp(Mathf.RoundToInt(this.currentPosition), 0, this.totalCount - 1));
      this.ScrollTo((float) Mathf.RoundToInt(this.currentPosition), this.snap.Duration, this.snap.Easing);
    }
    this.hold = false;
  }

  void IScrollHandler.OnScroll(PointerEventData eventData)
  {
    if (!this.draggable)
      return;
    Vector2 scrollDelta = eventData.scrollDelta;
    scrollDelta.y *= -1f;
    float num = this.scrollDirection == ScrollDirection.Horizontal ? ((double) Mathf.Abs(scrollDelta.y) > (double) Mathf.Abs(scrollDelta.x) ? scrollDelta.y : scrollDelta.x) : ((double) Mathf.Abs(scrollDelta.x) > (double) Mathf.Abs(scrollDelta.y) ? scrollDelta.x : scrollDelta.y);
    if (eventData.IsScrolling())
      this.scrolling = true;
    float position = this.currentPosition + num / this.ViewportSize * this.scrollSensitivity;
    if (this.movementType == MovementType.Clamped)
      position += this.CalculateOffset(position);
    if (this.autoScrollState.Enable)
      this.autoScrollState.Reset();
    this.UpdatePosition(position);
  }

  void IBeginDragHandler.OnBeginDrag(PointerEventData eventData)
  {
    if (!this.draggable || eventData.button != PointerEventData.InputButton.Left)
      return;
    this.hold = false;
    RectTransformUtility.ScreenPointToLocalPointInRectangle(this.viewport, eventData.position, eventData.pressEventCamera, out this.beginDragPointerPosition);
    this.scrollStartPosition = this.currentPosition;
    this.dragging = true;
    this.autoScrollState.Reset();
  }

  void IDragHandler.OnDrag(PointerEventData eventData)
  {
    Vector2 localPoint;
    if (!this.draggable || eventData.button != PointerEventData.InputButton.Left || !this.dragging || !RectTransformUtility.ScreenPointToLocalPointInRectangle(this.viewport, eventData.position, eventData.pressEventCamera, out localPoint))
      return;
    Vector2 vector2 = localPoint - this.beginDragPointerPosition;
    float position1 = (this.scrollDirection == ScrollDirection.Horizontal ? -vector2.x : vector2.y) / this.ViewportSize * this.scrollSensitivity + this.scrollStartPosition;
    float offset = this.CalculateOffset(position1);
    float position2 = position1 + offset;
    if (this.movementType == MovementType.Elastic && (double) offset != 0.0)
      position2 -= this.RubberDelta(offset, this.scrollSensitivity);
    this.UpdatePosition(position2);
  }

  void IEndDragHandler.OnEndDrag(PointerEventData eventData)
  {
    if (!this.draggable || eventData.button != PointerEventData.InputButton.Left)
      return;
    this.dragging = false;
  }

  private float CalculateOffset(float position)
  {
    if (this.movementType == MovementType.Unrestricted)
      return 0.0f;
    if ((double) position < 0.0)
      return -position;
    return (double) position > (double) (this.totalCount - 1) ? (float) (this.totalCount - 1) - position : 0.0f;
  }

  private void UpdatePosition(float position, bool updateScrollbar = true)
  {
    Action<float> onValueChanged = this.onValueChanged;
    if (onValueChanged != null)
      onValueChanged(this.currentPosition = position);
    if (!((bool) (UnityEngine.Object) this.scrollbar & updateScrollbar))
      return;
    this.scrollbar.value = Mathf.Clamp01(position / Mathf.Max((float) this.totalCount - 1f, 0.0001f));
  }

  private void UpdateSelection(int index)
  {
    Action<int> selectionChanged = this.onSelectionChanged;
    if (selectionChanged == null)
      return;
    selectionChanged(index);
  }

  private float RubberDelta(float overStretching, float viewSize)
  {
    return (float) (1.0 - 1.0 / ((double) Mathf.Abs(overStretching) * 0.550000011920929 / (double) viewSize + 1.0)) * viewSize * Mathf.Sign(overStretching);
  }

  private void Update()
  {
    float unscaledDeltaTime = Time.unscaledDeltaTime;
    float offset1 = this.CalculateOffset(this.currentPosition);
    if (this.autoScrollState.Enable)
    {
      float num1;
      if (this.autoScrollState.Elastic)
      {
        num1 = Mathf.SmoothDamp(this.currentPosition, this.currentPosition + offset1, ref this.velocity, this.elasticity, float.PositiveInfinity, unscaledDeltaTime);
        if ((double) Mathf.Abs(this.velocity) < 0.0099999997764825821)
        {
          num1 = (float) Mathf.Clamp(Mathf.RoundToInt(num1), 0, this.totalCount - 1);
          this.velocity = 0.0f;
          this.autoScrollState.Complete();
        }
      }
      else
      {
        float num2 = Mathf.Clamp01((Time.unscaledTime - this.autoScrollState.StartTime) / Mathf.Max(this.autoScrollState.Duration, float.Epsilon));
        num1 = Mathf.LerpUnclamped(this.scrollStartPosition, this.autoScrollState.EndPosition, this.autoScrollState.EasingFunction(num2));
        if (Mathf.Approximately(num2, 1f))
          this.autoScrollState.Complete();
      }
      this.UpdatePosition(num1);
    }
    else if (!this.dragging && !this.scrolling && (!Mathf.Approximately(offset1, 0.0f) || !Mathf.Approximately(this.velocity, 0.0f)))
    {
      float currentPosition = this.currentPosition;
      if (this.movementType == MovementType.Elastic && !Mathf.Approximately(offset1, 0.0f))
      {
        this.autoScrollState.Reset();
        this.autoScrollState.Enable = true;
        this.autoScrollState.Elastic = true;
        this.UpdateSelection(Mathf.Clamp(Mathf.RoundToInt(currentPosition), 0, this.totalCount - 1));
      }
      else if (this.inertia)
      {
        this.velocity *= Mathf.Pow(this.decelerationRate, unscaledDeltaTime);
        if ((double) Mathf.Abs(this.velocity) < 1.0 / 1000.0)
          this.velocity = 0.0f;
        currentPosition += this.velocity * unscaledDeltaTime;
        if (this.snap.Enable && (double) Mathf.Abs(this.velocity) < (double) this.snap.VelocityThreshold)
          this.ScrollTo((float) Mathf.RoundToInt(this.currentPosition), this.snap.Duration, this.snap.Easing);
      }
      else
        this.velocity = 0.0f;
      if (!Mathf.Approximately(this.velocity, 0.0f))
      {
        if (this.movementType == MovementType.Clamped)
        {
          float offset2 = this.CalculateOffset(currentPosition);
          currentPosition += offset2;
          if (Mathf.Approximately(currentPosition, 0.0f) || Mathf.Approximately(currentPosition, (float) this.totalCount - 1f))
          {
            this.velocity = 0.0f;
            this.UpdateSelection(Mathf.RoundToInt(currentPosition));
          }
        }
        this.UpdatePosition(currentPosition);
      }
    }
    if (!this.autoScrollState.Enable && (this.dragging || this.scrolling) && this.inertia)
      this.velocity = Mathf.Lerp(this.velocity, (this.currentPosition - this.prevPosition) / unscaledDeltaTime, unscaledDeltaTime * 10f);
    this.prevPosition = this.currentPosition;
    this.scrolling = false;
  }

  private float CalculateMovementAmount(float sourcePosition, float destPosition)
  {
    if (this.movementType != MovementType.Unrestricted)
      return Mathf.Clamp(destPosition, 0.0f, (float) (this.totalCount - 1)) - sourcePosition;
    float f = this.CircularPosition(destPosition, this.totalCount) - this.CircularPosition(sourcePosition, this.totalCount);
    if ((double) Mathf.Abs(f) > (double) this.totalCount * 0.5)
      f = Mathf.Sign(-f) * ((float) this.totalCount - Mathf.Abs(f));
    return f;
  }

  private float CircularPosition(float p, int size)
  {
    if (size < 1)
      return 0.0f;
    return (double) p >= 0.0 ? p % (float) size : (float) (size - 1) + (p + 1f) % (float) size;
  }

  [Serializable]
  private class Snap
  {
    public bool Enable;
    public float VelocityThreshold;
    public float Duration;
    public Ease Easing;
  }

  private class AutoScrollState
  {
    public bool Enable;
    public bool Elastic;
    public float Duration;
    public EasingFunction EasingFunction;
    public float StartTime;
    public float EndPosition;
    public Action OnComplete;

    public void Reset()
    {
      this.Enable = false;
      this.Elastic = false;
      this.Duration = 0.0f;
      this.StartTime = 0.0f;
      this.EasingFunction = Scroller.DefaultEasingFunction;
      this.EndPosition = 0.0f;
      this.OnComplete = (Action) null;
    }

    public void Complete()
    {
      Action onComplete = this.OnComplete;
      if (onComplete != null)
        onComplete();
      this.Reset();
    }
  }
}
