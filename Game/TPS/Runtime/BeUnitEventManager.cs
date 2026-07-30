// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BeUnitEventManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public class BeUnitEventManager : IDisposable
{
  private readonly BeUnit _owner;
  private readonly Dictionary<Type, List<Delegate>> _eventHandlers;

  public BeUnitEventManager(BeUnit owner)
  {
    this._owner = owner;
    this._eventHandlers = new Dictionary<Type, List<Delegate>>();
  }

  public void RegisterModifier<T>(ref Action<T> eventField, Action<T> handler)
  {
    if (handler == null)
      return;
    if (eventField == null)
      eventField = handler;
    else
      eventField += handler;
    Type key = typeof (T);
    List<Delegate> delegateList;
    if (!this._eventHandlers.TryGetValue(key, out delegateList))
    {
      delegateList = new List<Delegate>();
      this._eventHandlers[key] = delegateList;
    }
    delegateList.Add((Delegate) handler);
  }

  public void RegisterModifier<T1, T2>(ref ActionRef<T1, T2> eventField, ActionRef<T1, T2> handler)
  {
    if (handler == null)
      return;
    if (eventField == null)
      eventField = handler;
    else
      eventField += handler;
    Type key = typeof (ActionRef<T1, T2>);
    List<Delegate> delegateList;
    if (!this._eventHandlers.TryGetValue(key, out delegateList))
    {
      delegateList = new List<Delegate>();
      this._eventHandlers[key] = delegateList;
    }
    delegateList.Add((Delegate) handler);
  }

  public void UnregisterModifier<T>(ref Action<T> eventField, Action<T> handler)
  {
    if (handler == null || eventField == null)
      return;
    eventField -= handler;
    Type key = typeof (T);
    List<Delegate> delegateList;
    if (!this._eventHandlers.TryGetValue(key, out delegateList))
      return;
    delegateList.Remove((Delegate) handler);
    if (delegateList.Count != 0)
      return;
    this._eventHandlers.Remove(key);
  }

  public void UnregisterModifier<T1, T2>(
    ref ActionRef<T1, T2> eventField,
    ActionRef<T1, T2> handler)
  {
    if (handler == null || eventField == null)
      return;
    eventField -= handler;
    Type key = typeof (ActionRef<T1, T2>);
    List<Delegate> delegateList;
    if (!this._eventHandlers.TryGetValue(key, out delegateList))
      return;
    delegateList.Remove((Delegate) handler);
    if (delegateList.Count != 0)
      return;
    this._eventHandlers.Remove(key);
  }

  public void Clear() => this._eventHandlers.Clear();

  public void Dispose() => this.Clear();
}
