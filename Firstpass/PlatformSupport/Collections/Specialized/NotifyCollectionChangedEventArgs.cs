// Decompiled with JetBrains decompiler
// Type: PlatformSupport.Collections.Specialized.NotifyCollectionChangedEventArgs
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections;

#nullable disable
namespace PlatformSupport.Collections.Specialized;

public class NotifyCollectionChangedEventArgs : EventArgs
{
  private NotifyCollectionChangedAction _action;
  private IList _newItems;
  private IList _oldItems;
  private int _newStartingIndex = -1;
  private int _oldStartingIndex = -1;

  public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action)
  {
    if (action != NotifyCollectionChangedAction.Reset)
      throw new ArgumentException(nameof (action));
    this.InitializeAdd(action, (IList) null, -1);
  }

  public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, object changedItem)
  {
    if (action != NotifyCollectionChangedAction.Add && action != NotifyCollectionChangedAction.Remove && action != NotifyCollectionChangedAction.Reset)
      throw new ArgumentException(nameof (action));
    if (action == NotifyCollectionChangedAction.Reset)
    {
      if (changedItem != null)
        throw new ArgumentException(nameof (action));
      this.InitializeAdd(action, (IList) null, -1);
    }
    else
      this.InitializeAddOrRemove(action, (IList) new object[1]
      {
        changedItem
      }, -1);
  }

  public NotifyCollectionChangedEventArgs(
    NotifyCollectionChangedAction action,
    object changedItem,
    int index)
  {
    if (action != NotifyCollectionChangedAction.Add && action != NotifyCollectionChangedAction.Remove && action != NotifyCollectionChangedAction.Reset)
      throw new ArgumentException(nameof (action));
    if (action == NotifyCollectionChangedAction.Reset)
    {
      if (changedItem != null)
        throw new ArgumentException(nameof (action));
      if (index != -1)
        throw new ArgumentException(nameof (action));
      this.InitializeAdd(action, (IList) null, -1);
    }
    else
      this.InitializeAddOrRemove(action, (IList) new object[1]
      {
        changedItem
      }, index);
  }

  public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, IList changedItems)
  {
    if (action != NotifyCollectionChangedAction.Add && action != NotifyCollectionChangedAction.Remove && action != NotifyCollectionChangedAction.Reset)
      throw new ArgumentException(nameof (action));
    if (action == NotifyCollectionChangedAction.Reset)
    {
      if (changedItems != null)
        throw new ArgumentException(nameof (action));
      this.InitializeAdd(action, (IList) null, -1);
    }
    else
    {
      if (changedItems == null)
        throw new ArgumentNullException(nameof (changedItems));
      this.InitializeAddOrRemove(action, changedItems, -1);
    }
  }

  public NotifyCollectionChangedEventArgs(
    NotifyCollectionChangedAction action,
    IList changedItems,
    int startingIndex)
  {
    if (action != NotifyCollectionChangedAction.Add && action != NotifyCollectionChangedAction.Remove && action != NotifyCollectionChangedAction.Reset)
      throw new ArgumentException(nameof (action));
    if (action == NotifyCollectionChangedAction.Reset)
    {
      if (changedItems != null)
        throw new ArgumentException(nameof (action));
      if (startingIndex != -1)
        throw new ArgumentException(nameof (action));
      this.InitializeAdd(action, (IList) null, -1);
    }
    else
    {
      if (changedItems == null)
        throw new ArgumentNullException(nameof (changedItems));
      if (startingIndex < -1)
        throw new ArgumentException(nameof (startingIndex));
      this.InitializeAddOrRemove(action, changedItems, startingIndex);
    }
  }

  public NotifyCollectionChangedEventArgs(
    NotifyCollectionChangedAction action,
    object newItem,
    object oldItem)
  {
    if (action != NotifyCollectionChangedAction.Replace)
      throw new ArgumentException(nameof (action));
    this.InitializeMoveOrReplace(action, (IList) new object[1]
    {
      newItem
    }, (IList) new object[1]{ oldItem }, -1, -1);
  }

  public NotifyCollectionChangedEventArgs(
    NotifyCollectionChangedAction action,
    object newItem,
    object oldItem,
    int index)
  {
    if (action != NotifyCollectionChangedAction.Replace)
      throw new ArgumentException(nameof (action));
    this.InitializeMoveOrReplace(action, (IList) new object[1]
    {
      newItem
    }, (IList) new object[1]{ oldItem }, index, index);
  }

  public NotifyCollectionChangedEventArgs(
    NotifyCollectionChangedAction action,
    IList newItems,
    IList oldItems)
  {
    if (action != NotifyCollectionChangedAction.Replace)
      throw new ArgumentException(nameof (action));
    if (newItems == null)
      throw new ArgumentNullException(nameof (newItems));
    if (oldItems == null)
      throw new ArgumentNullException(nameof (oldItems));
    this.InitializeMoveOrReplace(action, newItems, oldItems, -1, -1);
  }

  public NotifyCollectionChangedEventArgs(
    NotifyCollectionChangedAction action,
    IList newItems,
    IList oldItems,
    int startingIndex)
  {
    if (action != NotifyCollectionChangedAction.Replace)
      throw new ArgumentException(nameof (action));
    if (newItems == null)
      throw new ArgumentNullException(nameof (newItems));
    if (oldItems == null)
      throw new ArgumentNullException(nameof (oldItems));
    this.InitializeMoveOrReplace(action, newItems, oldItems, startingIndex, startingIndex);
  }

  public NotifyCollectionChangedEventArgs(
    NotifyCollectionChangedAction action,
    object changedItem,
    int index,
    int oldIndex)
  {
    if (action != NotifyCollectionChangedAction.Move)
      throw new ArgumentException(nameof (action));
    if (index < 0)
      throw new ArgumentException(nameof (index));
    object[] objArray = new object[1]{ changedItem };
    this.InitializeMoveOrReplace(action, (IList) objArray, (IList) objArray, index, oldIndex);
  }

  public NotifyCollectionChangedEventArgs(
    NotifyCollectionChangedAction action,
    IList changedItems,
    int index,
    int oldIndex)
  {
    if (action != NotifyCollectionChangedAction.Move)
      throw new ArgumentException(nameof (action));
    if (index < 0)
      throw new ArgumentException(nameof (index));
    this.InitializeMoveOrReplace(action, changedItems, changedItems, index, oldIndex);
  }

  internal NotifyCollectionChangedEventArgs(
    NotifyCollectionChangedAction action,
    IList newItems,
    IList oldItems,
    int newIndex,
    int oldIndex)
  {
    this._action = action;
    this._newItems = newItems == null ? (IList) null : (IList) new ReadOnlyList(newItems);
    this._oldItems = oldItems == null ? (IList) null : (IList) new ReadOnlyList(oldItems);
    this._newStartingIndex = newIndex;
    this._oldStartingIndex = oldIndex;
  }

  private void InitializeAddOrRemove(
    NotifyCollectionChangedAction action,
    IList changedItems,
    int startingIndex)
  {
    if (action == NotifyCollectionChangedAction.Add)
    {
      this.InitializeAdd(action, changedItems, startingIndex);
    }
    else
    {
      if (action != NotifyCollectionChangedAction.Remove)
        return;
      this.InitializeRemove(action, changedItems, startingIndex);
    }
  }

  private void InitializeAdd(
    NotifyCollectionChangedAction action,
    IList newItems,
    int newStartingIndex)
  {
    this._action = action;
    this._newItems = newItems == null ? (IList) null : (IList) new ReadOnlyList(newItems);
    this._newStartingIndex = newStartingIndex;
  }

  private void InitializeRemove(
    NotifyCollectionChangedAction action,
    IList oldItems,
    int oldStartingIndex)
  {
    this._action = action;
    this._oldItems = oldItems == null ? (IList) null : (IList) new ReadOnlyList(oldItems);
    this._oldStartingIndex = oldStartingIndex;
  }

  private void InitializeMoveOrReplace(
    NotifyCollectionChangedAction action,
    IList newItems,
    IList oldItems,
    int startingIndex,
    int oldStartingIndex)
  {
    this.InitializeAdd(action, newItems, startingIndex);
    this.InitializeRemove(action, oldItems, oldStartingIndex);
  }

  public NotifyCollectionChangedAction Action => this._action;

  public IList NewItems => this._newItems;

  public IList OldItems => this._oldItems;

  public int NewStartingIndex => this._newStartingIndex;

  public int OldStartingIndex => this._oldStartingIndex;
}
