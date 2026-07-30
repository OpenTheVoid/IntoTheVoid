// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventManager : Singleton<GameEventManager>
{
  private readonly Dictionary<BaseUnit, HashSet<IGameEvent>> m_GameEvents = new Dictionary<BaseUnit, HashSet<IGameEvent>>();
  private HashSet<IGameEvent> needRemoveSet = new HashSet<IGameEvent>();

  public static T AddGameEvent<T>(BaseUnit baseUnit) where T : IGameEvent, new()
  {
    T obj = new T();
    Singleton<GameEventManager>.instance._AddGameEvent(baseUnit, (IGameEvent) obj);
    return obj;
  }

  public static void AddGameEvent<T>(BaseUnit baseUnit, params object[] objs) where T : IGameEvent, new()
  {
    T obj = new T();
    Singleton<GameEventManager>.instance._AddGameEvent(baseUnit, (IGameEvent) obj);
  }

  public static void RemoveGameEvent<T>(BaseUnit baseUnit) where T : IGameEvent, new()
  {
    string tag = typeof (T).ToString();
    int num = tag.LastIndexOf('.');
    if (num != -1)
      tag = tag.Substring(num + 1);
    Singleton<GameEventManager>.instance.RemoveByTag(baseUnit, tag);
  }

  public static void RemoveGameEvent(BaseUnit baseUnit, string tag)
  {
    Singleton<GameEventManager>.instance.RemoveByTag(baseUnit, tag);
  }

  public static void AddGameEvent(BaseUnit baseUnit, IGameEvent iGameEvent)
  {
    Singleton<GameEventManager>.instance._AddGameEvent(baseUnit, iGameEvent);
  }

  public static void RemoveGameEvent(BaseUnit baseUnit, IGameEvent iGameEvent)
  {
    Singleton<GameEventManager>.instance._RemoveGameEvent(baseUnit, iGameEvent);
  }

  public static bool HasGameEvents(BaseUnit baseUnit, string tag)
  {
    return Singleton<GameEventManager>.instance._HasGameEvents(baseUnit, tag);
  }

  public static bool HasGameEvents<T>(BaseUnit baseUnit) where T : IGameEvent, new()
  {
    return Singleton<GameEventManager>.instance._HasGameEvents(baseUnit, typeof (T).ToString());
  }

  private void _AddGameEvent(BaseUnit baseUnit, IGameEvent iGameEvent)
  {
    if (baseUnit == null)
      return;
    HashSet<IGameEvent> igameEventSet;
    if (!this.m_GameEvents.TryGetValue(baseUnit, out igameEventSet))
    {
      igameEventSet = new HashSet<IGameEvent>();
      this.m_GameEvents[baseUnit] = igameEventSet;
    }
    if (!iGameEvent.AllowMultiple && GameEventManager.HasGameEvents(baseUnit, iGameEvent.GameEventTag))
      return;
    igameEventSet.Add(iGameEvent);
    iGameEvent.Init(baseUnit);
  }

  private void _RemoveGameEvent(BaseUnit baseUnit, IGameEvent iGameEvent)
  {
    HashSet<IGameEvent> igameEventSet;
    if (baseUnit == null || !this.m_GameEvents.TryGetValue(baseUnit, out igameEventSet))
      return;
    iGameEvent.UnInit();
    igameEventSet.Remove(iGameEvent);
  }

  public void RemoveByTag(BaseUnit baseUnit, string tag)
  {
    HashSet<IGameEvent> source;
    if (baseUnit == null || !this.m_GameEvents.TryGetValue(baseUnit, out source))
      return;
    this.needRemoveSet.Clear();
    foreach (IGameEvent igameEvent in source.Where<IGameEvent>((Func<IGameEvent, bool>) (x => x.GameEventTag == tag)))
      this.needRemoveSet.Add(igameEvent);
    foreach (IGameEvent needRemove in this.needRemoveSet)
    {
      needRemove.UnInit();
      source.Remove(needRemove);
    }
  }

  public void RemoveAll(BaseUnit baseUnit)
  {
    HashSet<IGameEvent> igameEventSet;
    if (baseUnit == null || !this.m_GameEvents.TryGetValue(baseUnit, out igameEventSet))
      return;
    foreach (IGameEvent igameEvent in igameEventSet)
      igameEvent.UnInit();
    igameEventSet.Clear();
    this.m_GameEvents.Remove(baseUnit);
  }

  public bool _HasGameEvents(BaseUnit baseUnit, string tag)
  {
    HashSet<IGameEvent> gameEvents = this.GetGameEvents(baseUnit);
    if (gameEvents == null)
      return false;
    foreach (IGameEvent igameEvent in gameEvents)
    {
      if (igameEvent.GameEventTag == tag)
        return true;
    }
    return false;
  }

  public HashSet<IGameEvent> GetGameEvents(BaseUnit baseUnit)
  {
    if (baseUnit == null)
      return (HashSet<IGameEvent>) null;
    HashSet<IGameEvent> igameEventSet;
    return !this.m_GameEvents.TryGetValue(baseUnit, out igameEventSet) ? (HashSet<IGameEvent>) null : igameEventSet;
  }

  public HashSet<IGameEvent> GetOrAddGameEvents(BaseUnit baseUnit)
  {
    if (baseUnit == null)
      return (HashSet<IGameEvent>) null;
    HashSet<IGameEvent> orAddGameEvents;
    if (!this.m_GameEvents.TryGetValue(baseUnit, out orAddGameEvents))
    {
      orAddGameEvents = new HashSet<IGameEvent>();
      this.m_GameEvents[baseUnit] = orAddGameEvents;
    }
    return orAddGameEvents;
  }

  public IGameEvent GetSpecifyGameEvents(BaseUnit baseUnit, string tag)
  {
    if (baseUnit == null)
      return (IGameEvent) null;
    HashSet<IGameEvent> igameEventSet;
    if (!this.m_GameEvents.TryGetValue(baseUnit, out igameEventSet))
      return (IGameEvent) null;
    foreach (IGameEvent specifyGameEvents in igameEventSet)
    {
      if (specifyGameEvents.GameEventTag == tag)
        return specifyGameEvents;
    }
    return (IGameEvent) null;
  }
}
