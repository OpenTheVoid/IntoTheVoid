// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ScrollPositionController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

public class ScrollPositionController : 
  UIBehaviour,
  IBeginDragHandler,
  IEventSystemHandler,
  IEndDragHandler,
  IDragHandler
{
  [SerializeField]
  private RectTransform viewport;
  [SerializeField]
  private ScrollPositionController.ScrollDirection directionOfRecognize;
  [SerializeField]
  private ScrollPositionController.MovementType movementType = ScrollPositionController.MovementType.Elastic;
  [SerializeField]
  private float elasticity = 0.1f;
  [SerializeField]
  private float scrollSensitivity = 1f;
  [SerializeField]
  private bool inertia = true;
  [SerializeField]
  [Tooltip("Only used when inertia is enabled")]
  private float decelerationRate = 0.03f;
  [SerializeField]
  [Tooltip("Only used when inertia is enabled")]
  private ScrollPositionController.Snap snap = new ScrollPositionController.Snap()
  {
    Enable = true,
    VelocityThreshold = 0.5f,
    Duration = 0.3f
  };
  [SerializeField]
  private int dataCount;
  private readonly ScrollPositionController.AutoScrollState autoScrollState = new ScrollPositionController.AutoScrollState();
  private Action<float> onUpdatePosition;
  private Action<int> onItemSelected;
  private Vector2 pointerStartLocalPosition;
  private float dragStartScrollPosition;
  private float prevScrollPosition;
  private float currentScrollPosition;
  private bool dragging;
  private float velocity;

  public void OnUpdatePosition(Action<float> onUpdatePosition)
  {
    this.onUpdatePosition = onUpdatePosition;
  }

  public void OnItemSelected(Action<int> onItemSelected) => this.onItemSelected = onItemSelected;

  public void SetDataCount(int dataCount) => this.dataCount = dataCount;

  public void ScrollTo(int index, float duration)
  {
    this.autoScrollState.Reset();
    this.autoScrollState.Enable = true;
    this.autoScrollState.Duration = duration;
    this.autoScrollState.StartTime = Time.unscaledTime;
    this.autoScrollState.EndScrollPosition = (float) this.CalculateDestinationIndex(index);
    this.velocity = 0.0f;
    this.dragStartScrollPosition = this.currentScrollPosition;
    this.ItemSelected(Mathf.RoundToInt(this.GetCircularPosition(this.autoScrollState.EndScrollPosition, this.dataCount)));
  }

  public void JumpTo(int index)
  {
    this.autoScrollState.Reset();
    this.velocity = 0.0f;
    this.dragging = false;
    index = this.CalculateDestinationIndex(index);
    this.ItemSelected(index);
    this.UpdatePosition((float) index);
  }

  void IBeginDragHandler.OnBeginDrag(PointerEventData eventData)
  {
    if (eventData.button != PointerEventData.InputButton.Left)
      return;
    this.pointerStartLocalPosition = Vector2.zero;
    RectTransformUtility.ScreenPointToLocalPointInRectangle(this.viewport, eventData.position, eventData.pressEventCamera, out this.pointerStartLocalPosition);
    this.dragStartScrollPosition = this.currentScrollPosition;
    this.dragging = true;
    this.autoScrollState.Reset();
  }

  void IDragHandler.OnDrag(PointerEventData eventData)
  {
    Vector2 localPoint;
    if (eventData.button != PointerEventData.InputButton.Left || !this.dragging || !RectTransformUtility.ScreenPointToLocalPointInRectangle(this.viewport, eventData.position, eventData.pressEventCamera, out localPoint))
      return;
    Vector2 vector2 = localPoint - this.pointerStartLocalPosition;
    float position1 = (this.directionOfRecognize == ScrollPositionController.ScrollDirection.Horizontal ? -vector2.x : vector2.y) / this.GetViewportSize() * this.scrollSensitivity + this.dragStartScrollPosition;
    float offset = this.CalculateOffset(position1);
    float position2 = position1 + offset;
    if (this.movementType == ScrollPositionController.MovementType.Elastic && (double) offset != 0.0)
      position2 -= this.RubberDelta(offset, this.scrollSensitivity);
    this.UpdatePosition(position2);
  }

  void IEndDragHandler.OnEndDrag(PointerEventData eventData)
  {
    if (eventData.button != PointerEventData.InputButton.Left)
      return;
    this.dragging = false;
  }

  private float GetViewportSize()
  {
    return this.directionOfRecognize != ScrollPositionController.ScrollDirection.Horizontal ? this.viewport.rect.size.y : this.viewport.rect.size.x;
  }

  private float CalculateOffset(float position)
  {
    if (this.movementType == ScrollPositionController.MovementType.Unrestricted)
      return 0.0f;
    if ((double) position < 0.0)
      return -position;
    return (double) position > (double) (this.dataCount - 1) ? (float) (this.dataCount - 1) - position : 0.0f;
  }

  private void UpdatePosition(float position)
  {
    this.currentScrollPosition = position;
    if (this.onUpdatePosition == null)
      return;
    this.onUpdatePosition(this.currentScrollPosition);
  }

  private void ItemSelected(int index)
  {
    if (this.onItemSelected == null)
      return;
    this.onItemSelected(index);
  }

  private float RubberDelta(float overStretching, float viewSize)
  {
    return (float) (1.0 - 1.0 / ((double) Mathf.Abs(overStretching) * 0.550000011920929 / (double) viewSize + 1.0)) * viewSize * Mathf.Sign(overStretching);
  }

  private void Update()
  {
    float unscaledDeltaTime = Time.unscaledDeltaTime;
    float offset1 = this.CalculateOffset(this.currentScrollPosition);
    if (this.autoScrollState.Enable)
    {
      float num;
      if (this.autoScrollState.Elastic)
      {
        float velocity = this.velocity;
        num = Mathf.SmoothDamp(this.currentScrollPosition, this.currentScrollPosition + offset1, ref velocity, this.elasticity, float.PositiveInfinity, unscaledDeltaTime);
        this.velocity = velocity;
        if ((double) Mathf.Abs(this.velocity) < 0.0099999997764825821)
        {
          num = (float) Mathf.Clamp(Mathf.RoundToInt(num), 0, this.dataCount - 1);
          this.velocity = 0.0f;
          this.autoScrollState.Reset();
        }
      }
      else
      {
        float a = Mathf.Clamp01((Time.unscaledTime - this.autoScrollState.StartTime) / Mathf.Max(this.autoScrollState.Duration, float.Epsilon));
        num = Mathf.Lerp(this.dragStartScrollPosition, this.autoScrollState.EndScrollPosition, this.EaseInOutCubic(0.0f, 1f, a));
        if (Mathf.Approximately(a, 1f))
          this.autoScrollState.Reset();
      }
      this.UpdatePosition(num);
    }
    else if (!this.dragging && (!Mathf.Approximately(offset1, 0.0f) || !Mathf.Approximately(this.velocity, 0.0f)))
    {
      float currentScrollPosition = this.currentScrollPosition;
      if (this.movementType == ScrollPositionController.MovementType.Elastic && !Mathf.Approximately(offset1, 0.0f))
      {
        this.autoScrollState.Reset();
        this.autoScrollState.Enable = true;
        this.autoScrollState.Elastic = true;
        this.ItemSelected(Mathf.Clamp(Mathf.RoundToInt(currentScrollPosition), 0, this.dataCount - 1));
      }
      else if (this.inertia)
      {
        this.velocity *= Mathf.Pow(this.decelerationRate, unscaledDeltaTime);
        if ((double) Mathf.Abs(this.velocity) < 1.0 / 1000.0)
          this.velocity = 0.0f;
        currentScrollPosition += this.velocity * unscaledDeltaTime;
        if (this.snap.Enable && (double) Mathf.Abs(this.velocity) < (double) this.snap.VelocityThreshold)
          this.ScrollTo(Mathf.RoundToInt(this.currentScrollPosition), this.snap.Duration);
      }
      else
        this.velocity = 0.0f;
      if (!Mathf.Approximately(this.velocity, 0.0f))
      {
        if (this.movementType == ScrollPositionController.MovementType.Clamped)
        {
          float offset2 = this.CalculateOffset(currentScrollPosition);
          currentScrollPosition += offset2;
          if (Mathf.Approximately(currentScrollPosition, 0.0f) || Mathf.Approximately(currentScrollPosition, (float) this.dataCount - 1f))
          {
            this.velocity = 0.0f;
            this.ItemSelected(Mathf.RoundToInt(currentScrollPosition));
          }
        }
        this.UpdatePosition(currentScrollPosition);
      }
    }
    if (!this.autoScrollState.Enable && this.dragging && this.inertia)
      this.velocity = Mathf.Lerp(this.velocity, (this.currentScrollPosition - this.prevScrollPosition) / unscaledDeltaTime, unscaledDeltaTime * 10f);
    if ((double) this.currentScrollPosition == (double) this.prevScrollPosition)
      return;
    this.prevScrollPosition = this.currentScrollPosition;
  }

  private int CalculateDestinationIndex(int index)
  {
    return this.movementType != ScrollPositionController.MovementType.Unrestricted ? Mathf.Clamp(index, 0, this.dataCount - 1) : this.CalculateClosestIndex(index);
  }

  private int CalculateClosestIndex(int index)
  {
    float f = this.GetCircularPosition((float) index, this.dataCount) - this.GetCircularPosition(this.currentScrollPosition, this.dataCount);
    if ((double) Mathf.Abs(f) > (double) this.dataCount * 0.5)
      f = Mathf.Sign(-f) * ((float) this.dataCount - Mathf.Abs(f));
    return Mathf.RoundToInt(f + this.currentScrollPosition);
  }

  private float GetCircularPosition(float position, int length)
  {
    return (double) position >= 0.0 ? position % (float) length : (float) (length - 1) + (position + 1f) % (float) length;
  }

  private float EaseInOutCubic(float start, float end, float value)
  {
    value /= 0.5f;
    end -= start;
    if ((double) value < 1.0)
      return end * 0.5f * value * value * value + start;
    value -= 2f;
    return (float) ((double) end * 0.5 * ((double) value * (double) value * (double) value + 2.0)) + start;
  }

  private enum ScrollDirection
  {
    Vertical,
    Horizontal,
  }

  private enum MovementType
  {
    Unrestricted,
    Elastic,
    Clamped,
  }

  [Serializable]
  private struct Snap
  {
    public bool Enable;
    public float VelocityThreshold;
    public float Duration;
  }

  private class AutoScrollState
  {
    public bool Enable;
    public bool Elastic;
    public float Duration;
    public float StartTime;
    public float EndScrollPosition;

    public void Reset()
    {
      this.Enable = false;
      this.Elastic = false;
      this.Duration = 0.0f;
      this.StartTime = 0.0f;
      this.EndScrollPosition = 0.0f;
    }
  }
}
