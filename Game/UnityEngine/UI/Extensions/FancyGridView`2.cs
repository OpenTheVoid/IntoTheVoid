// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.FancyGridView`2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI.Extensions.EasingCore;

#nullable disable
namespace UnityEngine.UI.Extensions;

public abstract class FancyGridView<TItemData, TContext> : FancyScrollRect<TItemData[], TContext> where TContext : class, IFancyGridViewContext, new()
{
  [SerializeField]
  protected float startAxisSpacing;
  [SerializeField]
  protected int startAxisCellCount = 4;
  [SerializeField]
  protected Vector2 cellSize = new Vector2(100f, 100f);
  private GameObject cellGroupTemplate;

  protected sealed override GameObject CellPrefab => this.cellGroupTemplate;

  protected override float CellSize
  {
    get
    {
      return this.Scroller.ScrollDirection != ScrollDirection.Horizontal ? this.cellSize.y : this.cellSize.x;
    }
  }

  public int DataCount { get; private set; }

  protected override void Initialize()
  {
    base.Initialize();
    this.Context.ScrollDirection = this.Scroller.ScrollDirection;
    this.Context.GetGroupCount = (Func<int>) (() => this.startAxisCellCount);
    this.Context.GetStartAxisSpacing = (Func<float>) (() => this.startAxisSpacing);
    this.Context.GetCellSize = (Func<float>) (() => this.Scroller.ScrollDirection != ScrollDirection.Horizontal ? this.cellSize.x : this.cellSize.y);
    this.SetupCellTemplate();
  }

  protected abstract void SetupCellTemplate();

  protected virtual void Setup<TGroup>(FancyCell<TItemData, TContext> cellTemplate) where TGroup : FancyCell<TItemData[], TContext>
  {
    this.Context.CellTemplate = cellTemplate.gameObject;
    this.cellGroupTemplate = new GameObject("Group").AddComponent<TGroup>().gameObject;
    this.cellGroupTemplate.transform.SetParent(this.cellContainer, false);
    this.cellGroupTemplate.SetActive(false);
  }

  public virtual void UpdateContents(IList<TItemData> items)
  {
    this.DataCount = items.Count;
    this.UpdateContents((IList<TItemData[]>) items.Select<TItemData, (TItemData, int)>((Func<TItemData, int, (TItemData, int)>) ((item, index) => (item, index))).GroupBy<(TItemData, int), int, TItemData>((Func<(TItemData, int), int>) (((TItemData item, int index) x) => x.index / this.startAxisCellCount), (Func<(TItemData, int), TItemData>) (((TItemData item, int index) x) => x.item)).Select<IGrouping<int, TItemData>, TItemData[]>((Func<IGrouping<int, TItemData>, TItemData[]>) (group => group.ToArray<TItemData>())).ToArray<TItemData[]>());
  }

  protected override void JumpTo(int itemIndex, float alignment = 0.5f)
  {
    base.JumpTo(itemIndex / this.startAxisCellCount, alignment);
  }

  protected override void ScrollTo(
    int itemIndex,
    float duration,
    float alignment = 0.5f,
    Action onComplete = null)
  {
    base.ScrollTo(itemIndex / this.startAxisCellCount, duration, alignment, onComplete);
  }

  protected override void ScrollTo(
    int itemIndex,
    float duration,
    Ease easing,
    float alignment = 0.5f,
    Action onComplete = null)
  {
    base.ScrollTo(itemIndex / this.startAxisCellCount, duration, easing, alignment, onComplete);
  }

  protected abstract class DefaultCellGroup : FancyCellGroup<TItemData, TContext>
  {
  }
}
