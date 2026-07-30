// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.FancyScrollView`2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace UnityEngine.UI.Extensions;

public abstract class FancyScrollView<TItemData, TContext> : MonoBehaviour where TContext : class, new()
{
  [SerializeField]
  [Range(0.01f, 1f)]
  protected float cellInterval = 0.2f;
  [SerializeField]
  [Range(0.0f, 1f)]
  protected float scrollOffset = 0.5f;
  [SerializeField]
  protected bool loop;
  [SerializeField]
  protected Transform cellContainer;
  private readonly IList<FancyCell<TItemData, TContext>> pool = (IList<FancyCell<TItemData, TContext>>) new List<FancyCell<TItemData, TContext>>();
  protected bool initialized;
  protected float currentPosition;

  protected abstract GameObject CellPrefab { get; }

  protected IList<TItemData> ItemsSource { get; set; } = (IList<TItemData>) new List<TItemData>();

  protected TContext Context { get; } = new TContext();

  protected virtual void Initialize()
  {
  }

  protected virtual void UpdateContents(IList<TItemData> itemsSource)
  {
    this.ItemsSource = itemsSource;
    this.Refresh();
  }

  protected virtual void Relayout() => this.UpdatePosition(this.currentPosition, false);

  protected virtual void Refresh() => this.UpdatePosition(this.currentPosition, true);

  protected virtual void UpdatePosition(float position) => this.UpdatePosition(position, false);

  private void UpdatePosition(float position, bool forceRefresh)
  {
    if (!this.initialized)
    {
      this.Initialize();
      this.initialized = true;
    }
    this.currentPosition = position;
    float f = position - this.scrollOffset / this.cellInterval;
    int firstIndex = Mathf.CeilToInt(f);
    float firstPosition = (Mathf.Ceil(f) - f) * this.cellInterval;
    if ((double) firstPosition + (double) this.pool.Count * (double) this.cellInterval < 1.0)
      this.ResizePool(firstPosition);
    this.UpdateCells(firstPosition, firstIndex, forceRefresh);
  }

  private void ResizePool(float firstPosition)
  {
    int num = Mathf.CeilToInt((1f - firstPosition) / this.cellInterval) - this.pool.Count;
    for (int index = 0; index < num; ++index)
    {
      FancyCell<TItemData, TContext> component = Object.Instantiate<GameObject>(this.CellPrefab, this.cellContainer).GetComponent<FancyCell<TItemData, TContext>>();
      if ((Object) component == (Object) null)
        throw new MissingComponentException($"FancyCell<{typeof (TItemData).FullName}, {typeof (TContext).FullName}> component not found in {this.CellPrefab.name}.");
      component.SetContext(this.Context);
      component.Initialize();
      component.SetVisible(false);
      this.pool.Add(component);
    }
  }

  private void UpdateCells(float firstPosition, int firstIndex, bool forceRefresh)
  {
    for (int index = 0; index < this.pool.Count; ++index)
    {
      int num = firstIndex + index;
      float position = firstPosition + (float) index * this.cellInterval;
      FancyCell<TItemData, TContext> fancyCell = this.pool[this.CircularIndex(num, this.pool.Count)];
      if (this.loop)
        num = this.CircularIndex(num, this.ItemsSource.Count);
      if (num < 0 || num >= this.ItemsSource.Count || (double) position > 1.0)
      {
        fancyCell.SetVisible(false);
      }
      else
      {
        if (forceRefresh || fancyCell.Index != num || !fancyCell.IsVisible)
        {
          fancyCell.Index = num;
          fancyCell.SetVisible(true);
          fancyCell.UpdateContent(this.ItemsSource[num]);
        }
        fancyCell.UpdatePosition(position);
      }
    }
  }

  private int CircularIndex(int i, int size)
  {
    if (size < 1)
      return 0;
    return i >= 0 ? i % size : size - 1 + (i + 1) % size;
  }
}
