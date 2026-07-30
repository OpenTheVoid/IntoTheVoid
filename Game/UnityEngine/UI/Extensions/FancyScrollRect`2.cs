// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.FancyScrollRect`2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine.UI.Extensions.EasingCore;

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (Scroller))]
public abstract class FancyScrollRect<TItemData, TContext> : FancyScrollView<TItemData, TContext> where TContext : class, IFancyScrollRectContext, new()
{
  [SerializeField]
  protected float reuseCellMarginCount;
  [SerializeField]
  protected float paddingHead;
  [SerializeField]
  protected float paddingTail;
  [SerializeField]
  protected float spacing;
  private Scroller cachedScroller;

  protected abstract float CellSize { get; }

  protected virtual bool Scrollable => (double) this.MaxScrollPosition > 0.0;

  protected Scroller Scroller
  {
    get => this.cachedScroller ?? (this.cachedScroller = this.GetComponent<Scroller>());
  }

  private float ScrollLength => (float) (1.0 / (double) Mathf.Max(this.cellInterval, 0.01f) - 1.0);

  private float ViewportLength => this.ScrollLength - this.reuseCellMarginCount * 2f;

  private float PaddingHeadLength
  {
    get
    {
      return (float) (((double) this.paddingHead - (double) this.spacing * 0.5) / ((double) this.CellSize + (double) this.spacing));
    }
  }

  private float MaxScrollPosition
  {
    get
    {
      return (float) ((double) this.ItemsSource.Count - (double) this.ScrollLength + (double) this.reuseCellMarginCount * 2.0 + ((double) this.paddingHead + (double) this.paddingTail - (double) this.spacing) / ((double) this.CellSize + (double) this.spacing));
    }
  }

  protected override void Initialize()
  {
    base.Initialize();
    this.Context.ScrollDirection = this.Scroller.ScrollDirection;
    this.Context.CalculateScrollSize = (Func<(float, float)>) (() =>
    {
      float num1 = this.CellSize + this.spacing;
      float num2 = num1 * this.reuseCellMarginCount;
      return ((float) ((double) this.Scroller.ViewportSize + (double) num1 + (double) num2 * 2.0), num2);
    });
    this.AdjustCellIntervalAndScrollOffset();
    this.Scroller.OnValueChanged(new Action<float>(this.OnScrollerValueChanged));
  }

  private void OnScrollerValueChanged(float p)
  {
    base.UpdatePosition(this.Scrollable ? this.ToFancyScrollViewPosition(p) : 0.0f);
    if (!(bool) (UnityEngine.Object) this.Scroller.Scrollbar)
      return;
    if ((double) p > (double) (this.ItemsSource.Count - 1))
    {
      this.ShrinkScrollbar(p - (float) (this.ItemsSource.Count - 1));
    }
    else
    {
      if ((double) p >= 0.0)
        return;
      this.ShrinkScrollbar(-p);
    }
  }

  private void ShrinkScrollbar(float offset)
  {
    this.UpdateScrollbarSize((this.ViewportLength - this.PaddingHeadLength) * (float) (1.0 - (double) this.ToFancyScrollViewPosition(offset) / ((double) this.ViewportLength - (double) this.PaddingHeadLength)));
  }

  protected override void Refresh()
  {
    this.AdjustCellIntervalAndScrollOffset();
    this.RefreshScroller();
    base.Refresh();
  }

  protected override void Relayout()
  {
    this.AdjustCellIntervalAndScrollOffset();
    this.RefreshScroller();
    base.Relayout();
  }

  protected void RefreshScroller()
  {
    this.Scroller.Draggable = this.Scrollable;
    this.Scroller.ScrollSensitivity = this.ToScrollerPosition(this.ViewportLength - this.PaddingHeadLength);
    this.Scroller.Position = this.ToScrollerPosition(this.currentPosition);
    if (!(bool) (UnityEngine.Object) this.Scroller.Scrollbar)
      return;
    this.Scroller.Scrollbar.gameObject.SetActive(this.Scrollable);
    this.UpdateScrollbarSize(this.ViewportLength);
  }

  protected override void UpdateContents(IList<TItemData> items)
  {
    this.AdjustCellIntervalAndScrollOffset();
    base.UpdateContents(items);
    this.Scroller.SetTotalCount(items.Count);
    this.RefreshScroller();
  }

  protected new void UpdatePosition(float position)
  {
    this.Scroller.Position = this.ToScrollerPosition(position);
  }

  protected virtual void JumpTo(int itemIndex, float alignment = 0.5f)
  {
    this.Scroller.Position = this.ToScrollerPosition((float) itemIndex, alignment);
  }

  protected virtual void ScrollTo(int index, float duration, float alignment = 0.5f, Action onComplete = null)
  {
    this.Scroller.ScrollTo(this.ToScrollerPosition((float) index, alignment), duration, onComplete);
  }

  protected virtual void ScrollTo(
    int index,
    float duration,
    Ease easing,
    float alignment = 0.5f,
    Action onComplete = null)
  {
    this.Scroller.ScrollTo(this.ToScrollerPosition((float) index, alignment), duration, easing, onComplete);
  }

  protected void UpdateScrollbarSize(float viewportLength)
  {
    float num = Mathf.Max((float) this.ItemsSource.Count + (float) (((double) this.paddingHead + (double) this.paddingTail - (double) this.spacing) / ((double) this.CellSize + (double) this.spacing)), 1f);
    this.Scroller.Scrollbar.size = this.Scrollable ? Mathf.Clamp01(viewportLength / num) : 1f;
  }

  protected float ToFancyScrollViewPosition(float position)
  {
    return position / (float) Mathf.Max(this.ItemsSource.Count - 1, 1) * this.MaxScrollPosition - this.PaddingHeadLength;
  }

  protected float ToScrollerPosition(float position)
  {
    return (position + this.PaddingHeadLength) / this.MaxScrollPosition * (float) Mathf.Max(this.ItemsSource.Count - 1, 1);
  }

  protected float ToScrollerPosition(float position, float alignment = 0.5f)
  {
    float num = (float) ((double) alignment * ((double) this.ScrollLength - (1.0 + (double) this.reuseCellMarginCount * 2.0)) + (1.0 - (double) alignment - 0.5) * (double) this.spacing / ((double) this.CellSize + (double) this.spacing));
    return this.ToScrollerPosition(Mathf.Clamp(position - num, 0.0f, this.MaxScrollPosition));
  }

  protected void AdjustCellIntervalAndScrollOffset()
  {
    this.cellInterval = (this.CellSize + this.spacing) / (this.Scroller.ViewportSize + (float) (((double) this.CellSize + (double) this.spacing) * (1.0 + (double) this.reuseCellMarginCount * 2.0)));
    this.scrollOffset = this.cellInterval * (1f + this.reuseCellMarginCount);
  }

  protected virtual void OnValidate()
  {
    this.AdjustCellIntervalAndScrollOffset();
    if (this.loop)
    {
      this.loop = false;
      Debug.LogError((object) "Loop is currently not supported in FancyScrollRect.");
    }
    if (this.Scroller.SnapEnabled)
    {
      this.Scroller.SnapEnabled = false;
      Debug.LogError((object) "Snap is currently not supported in FancyScrollRect.");
    }
    if (this.Scroller.MovementType != MovementType.Unrestricted)
      return;
    this.Scroller.MovementType = MovementType.Elastic;
    Debug.LogError((object) "MovementType.Unrestricted is currently not supported in FancyScrollRect.");
  }
}
