// Decompiled with JetBrains decompiler
// Type: SuperScrollView.GridItemGroup
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace SuperScrollView;

public class GridItemGroup
{
  private int mCount;
  private int mGroupIndex = -1;
  private LoopGridViewItem mFirst;
  private LoopGridViewItem mLast;

  public int Count => this.mCount;

  public LoopGridViewItem First => this.mFirst;

  public LoopGridViewItem Last => this.mLast;

  public int GroupIndex
  {
    get => this.mGroupIndex;
    set => this.mGroupIndex = value;
  }

  public LoopGridViewItem GetItemByColumn(int column)
  {
    for (LoopGridViewItem itemByColumn = this.mFirst; (Object) itemByColumn != (Object) null; itemByColumn = itemByColumn.NextItem)
    {
      if (itemByColumn.Column == column)
        return itemByColumn;
    }
    return (LoopGridViewItem) null;
  }

  public LoopGridViewItem GetItemByRow(int row)
  {
    for (LoopGridViewItem itemByRow = this.mFirst; (Object) itemByRow != (Object) null; itemByRow = itemByRow.NextItem)
    {
      if (itemByRow.Row == row)
        return itemByRow;
    }
    return (LoopGridViewItem) null;
  }

  public void ReplaceItem(LoopGridViewItem curItem, LoopGridViewItem newItem)
  {
    newItem.PrevItem = curItem.PrevItem;
    newItem.NextItem = curItem.NextItem;
    if ((Object) newItem.PrevItem != (Object) null)
      newItem.PrevItem.NextItem = newItem;
    if ((Object) newItem.NextItem != (Object) null)
      newItem.NextItem.PrevItem = newItem;
    if ((Object) this.mFirst == (Object) curItem)
      this.mFirst = newItem;
    if (!((Object) this.mLast == (Object) curItem))
      return;
    this.mLast = newItem;
  }

  public void AddFirst(LoopGridViewItem newItem)
  {
    newItem.PrevItem = (LoopGridViewItem) null;
    newItem.NextItem = (LoopGridViewItem) null;
    if ((Object) this.mFirst == (Object) null)
    {
      this.mFirst = newItem;
      this.mLast = newItem;
      this.mFirst.PrevItem = (LoopGridViewItem) null;
      this.mFirst.NextItem = (LoopGridViewItem) null;
      ++this.mCount;
    }
    else
    {
      this.mFirst.PrevItem = newItem;
      newItem.PrevItem = (LoopGridViewItem) null;
      newItem.NextItem = this.mFirst;
      this.mFirst = newItem;
      ++this.mCount;
    }
  }

  public void AddLast(LoopGridViewItem newItem)
  {
    newItem.PrevItem = (LoopGridViewItem) null;
    newItem.NextItem = (LoopGridViewItem) null;
    if ((Object) this.mFirst == (Object) null)
    {
      this.mFirst = newItem;
      this.mLast = newItem;
      this.mFirst.PrevItem = (LoopGridViewItem) null;
      this.mFirst.NextItem = (LoopGridViewItem) null;
      ++this.mCount;
    }
    else
    {
      this.mLast.NextItem = newItem;
      newItem.PrevItem = this.mLast;
      newItem.NextItem = (LoopGridViewItem) null;
      this.mLast = newItem;
      ++this.mCount;
    }
  }

  public LoopGridViewItem RemoveFirst()
  {
    LoopGridViewItem mFirst = this.mFirst;
    if ((Object) this.mFirst == (Object) null)
      return mFirst;
    if ((Object) this.mFirst == (Object) this.mLast)
    {
      this.mFirst = (LoopGridViewItem) null;
      this.mLast = (LoopGridViewItem) null;
      --this.mCount;
      return mFirst;
    }
    this.mFirst = this.mFirst.NextItem;
    this.mFirst.PrevItem = (LoopGridViewItem) null;
    --this.mCount;
    return mFirst;
  }

  public LoopGridViewItem RemoveLast()
  {
    LoopGridViewItem mLast = this.mLast;
    if ((Object) this.mFirst == (Object) null)
      return mLast;
    if ((Object) this.mFirst == (Object) this.mLast)
    {
      this.mFirst = (LoopGridViewItem) null;
      this.mLast = (LoopGridViewItem) null;
      --this.mCount;
      return mLast;
    }
    this.mLast = this.mLast.PrevItem;
    this.mLast.NextItem = (LoopGridViewItem) null;
    --this.mCount;
    return mLast;
  }

  public void Clear()
  {
    for (LoopGridViewItem loopGridViewItem = this.mFirst; (Object) loopGridViewItem != (Object) null; loopGridViewItem = loopGridViewItem.NextItem)
    {
      loopGridViewItem.PrevItem = (LoopGridViewItem) null;
      loopGridViewItem.NextItem = (LoopGridViewItem) null;
    }
    this.mFirst = (LoopGridViewItem) null;
    this.mLast = (LoopGridViewItem) null;
    this.mCount = 0;
  }
}
