// Decompiled with JetBrains decompiler
// Type: GlobalEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class GlobalEvent
{
  private static readonly object enumLockObj = new object();
  private static Dictionary<Enum, EventHandle> mEventDic = new Dictionary<Enum, EventHandle>();
  private static Dictionary<Enum, List<EventHandle>> mUseOnceEventDic = new Dictionary<Enum, List<EventHandle>>(20);
  private static readonly object stringLockObj = new object();
  private static Dictionary<string, List<EventHandle>> m_stringEventDic = new Dictionary<string, List<EventHandle>>();
  private static Dictionary<string, List<EventHandle>> m_stringOnceEventDic = new Dictionary<string, List<EventHandle>>();
  private static Dictionary<System.Type, GlobalEvent.EventDispatcher> mTypeEventDic = new Dictionary<System.Type, GlobalEvent.EventDispatcher>();
  private static Dictionary<System.Type, GlobalEvent.EventDispatcher> mTypeUseOnceEventDic = new Dictionary<System.Type, GlobalEvent.EventDispatcher>();

  public static void AddEvent(Enum type, EventHandle handle, bool isUseOnce = false)
  {
    lock (GlobalEvent.enumLockObj)
    {
      if (isUseOnce)
      {
        if (GlobalEvent.mUseOnceEventDic.ContainsKey(type))
        {
          if (!GlobalEvent.mUseOnceEventDic[type].Contains(handle))
            GlobalEvent.mUseOnceEventDic[type].Add(handle);
          else
            Debug.LogWarning((object) $"already existing EventType: {type?.ToString()} handle: {handle?.ToString()}");
        }
        else
        {
          List<EventHandle> eventHandleList = IPool<EventHandle>.Get();
          eventHandleList.Add(handle);
          GlobalEvent.mUseOnceEventDic.Add(type, eventHandleList);
        }
      }
      else if (GlobalEvent.mEventDic.ContainsKey(type))
        GlobalEvent.mEventDic[type] += handle;
      else
        GlobalEvent.mEventDic.Add(type, handle);
    }
  }

  public static void RemoveEvent(Enum type, EventHandle handle)
  {
    lock (GlobalEvent.enumLockObj)
    {
      if (GlobalEvent.mUseOnceEventDic.ContainsKey(type) && GlobalEvent.mUseOnceEventDic[type].Contains(handle))
      {
        GlobalEvent.mUseOnceEventDic[type].Remove(handle);
        if (GlobalEvent.mUseOnceEventDic[type].Count == 0)
        {
          List<EventHandle> list = GlobalEvent.mUseOnceEventDic[type];
          GlobalEvent.mUseOnceEventDic.Remove(type);
          IPool<EventHandle>.Release(list);
        }
      }
      if (!GlobalEvent.mEventDic.ContainsKey(type))
        return;
      GlobalEvent.mEventDic[type] -= handle;
    }
  }

  public static void RemoveEvent(Enum type)
  {
    lock (GlobalEvent.enumLockObj)
    {
      if (GlobalEvent.mUseOnceEventDic.ContainsKey(type))
      {
        List<EventHandle> list = GlobalEvent.mUseOnceEventDic[type];
        GlobalEvent.mUseOnceEventDic.Remove(type);
        IPool<EventHandle>.Release(list);
      }
      if (!GlobalEvent.mEventDic.ContainsKey(type))
        return;
      GlobalEvent.mEventDic.Remove(type);
    }
  }

  public static void RemoveOnceEvent(Enum type)
  {
    lock (GlobalEvent.enumLockObj)
    {
      if (!GlobalEvent.mUseOnceEventDic.ContainsKey(type))
        return;
      List<EventHandle> list = GlobalEvent.mUseOnceEventDic[type];
      GlobalEvent.mUseOnceEventDic.Remove(type);
      IPool<EventHandle>.Release(list);
    }
  }

  public static void DispatchEvent(Enum type, params object[] args)
  {
    if (GlobalEvent.mEventDic.ContainsKey(type))
    {
      EventHandle eventHandle = GlobalEvent.mEventDic[type];
      if (eventHandle != null)
      {
        foreach (EventHandle invocation in eventHandle.GetInvocationList())
        {
          try
          {
            if (invocation != null)
              invocation(args);
          }
          catch (Exception ex)
          {
            Debug.LogError((object) ex.ToString());
          }
        }
      }
    }
    lock (GlobalEvent.enumLockObj)
    {
      if (!GlobalEvent.mUseOnceEventDic.ContainsKey(type))
        return;
      List<EventHandle> list1 = IPool<EventHandle>.Get();
      List<EventHandle> eventHandleList = GlobalEvent.mUseOnceEventDic[type];
      list1.Capacity = eventHandleList.Count;
      for (int index = 0; index < eventHandleList.Count; ++index)
      {
        if (eventHandleList[index] != null)
          list1.Add(eventHandleList[index]);
      }
      List<EventHandle> list2 = GlobalEvent.mUseOnceEventDic[type];
      GlobalEvent.mUseOnceEventDic.Remove(type);
      IPool<EventHandle>.Release(list2);
      for (int index = 0; index < list1.Count; ++index)
      {
        if (list1[index] != null)
        {
          foreach (EventHandle invocation in list1[index].GetInvocationList())
          {
            try
            {
              if (invocation != null)
                invocation(args);
            }
            catch (Exception ex)
            {
              Debug.LogError((object) ex.ToString());
            }
          }
        }
      }
      IPool<EventHandle>.Release(list1);
    }
  }

  public static void AddEvent(string eventKey, EventHandle handle, bool isUseOnce = false)
  {
    lock (GlobalEvent.stringLockObj)
    {
      if (isUseOnce)
      {
        if (GlobalEvent.m_stringOnceEventDic.ContainsKey(eventKey))
        {
          if (!GlobalEvent.m_stringOnceEventDic[eventKey].Contains(handle))
            GlobalEvent.m_stringOnceEventDic[eventKey].Add(handle);
          else
            Debug.LogWarning((object) $"already existing EventType: {eventKey} handle: {handle?.ToString()}");
        }
        else
        {
          List<EventHandle> eventHandleList = IPool<EventHandle>.Get();
          eventHandleList.Add(handle);
          GlobalEvent.m_stringOnceEventDic.Add(eventKey, eventHandleList);
        }
      }
      else if (GlobalEvent.m_stringEventDic.ContainsKey(eventKey))
      {
        if (!GlobalEvent.m_stringEventDic[eventKey].Contains(handle))
          GlobalEvent.m_stringEventDic[eventKey].Add(handle);
        else
          Debug.LogWarning((object) $"already existing EventType: {eventKey} handle: {handle?.ToString()}");
      }
      else
      {
        List<EventHandle> eventHandleList = IPool<EventHandle>.Get();
        eventHandleList.Add(handle);
        GlobalEvent.m_stringEventDic.Add(eventKey, eventHandleList);
      }
    }
  }

  public static void RemoveEvent(string eventKey, EventHandle handle)
  {
    lock (GlobalEvent.stringLockObj)
    {
      if (GlobalEvent.m_stringEventDic.ContainsKey(eventKey) && GlobalEvent.m_stringEventDic[eventKey].Contains(handle))
      {
        GlobalEvent.m_stringEventDic[eventKey].Remove(handle);
        if (GlobalEvent.m_stringEventDic[eventKey].Count == 0)
        {
          List<EventHandle> list = GlobalEvent.m_stringEventDic[eventKey];
          GlobalEvent.m_stringEventDic.Remove(eventKey);
          IPool<EventHandle>.Release(list);
        }
      }
      if (!GlobalEvent.m_stringOnceEventDic.ContainsKey(eventKey) || !GlobalEvent.m_stringOnceEventDic[eventKey].Contains(handle))
        return;
      GlobalEvent.m_stringOnceEventDic[eventKey].Remove(handle);
      if (GlobalEvent.m_stringOnceEventDic[eventKey].Count != 0)
        return;
      List<EventHandle> list1 = GlobalEvent.m_stringOnceEventDic[eventKey];
      GlobalEvent.m_stringOnceEventDic.Remove(eventKey);
      IPool<EventHandle>.Release(list1);
    }
  }

  public static void RemoveEvent(string eventKey)
  {
    lock (GlobalEvent.stringLockObj)
    {
      if (GlobalEvent.m_stringEventDic.ContainsKey(eventKey))
      {
        List<EventHandle> list = GlobalEvent.m_stringEventDic[eventKey];
        GlobalEvent.m_stringEventDic.Remove(eventKey);
        IPool<EventHandle>.Release(list);
      }
      if (!GlobalEvent.m_stringOnceEventDic.ContainsKey(eventKey))
        return;
      List<EventHandle> list1 = GlobalEvent.m_stringOnceEventDic[eventKey];
      GlobalEvent.m_stringOnceEventDic.Remove(eventKey);
      IPool<EventHandle>.Release(list1);
    }
  }

  public static void RemoveAllEvent()
  {
    lock (GlobalEvent.enumLockObj)
    {
      foreach (KeyValuePair<Enum, List<EventHandle>> keyValuePair in GlobalEvent.mUseOnceEventDic)
        IPool<EventHandle>.Release(keyValuePair.Value);
      GlobalEvent.mUseOnceEventDic.Clear();
      GlobalEvent.mEventDic.Clear();
    }
    lock (GlobalEvent.stringLockObj)
    {
      foreach (KeyValuePair<string, List<EventHandle>> keyValuePair in GlobalEvent.m_stringEventDic)
        IPool<EventHandle>.Release(keyValuePair.Value);
      GlobalEvent.m_stringEventDic.Clear();
      foreach (KeyValuePair<string, List<EventHandle>> keyValuePair in GlobalEvent.m_stringOnceEventDic)
        IPool<EventHandle>.Release(keyValuePair.Value);
      GlobalEvent.m_stringOnceEventDic.Clear();
    }
    GlobalEvent.mTypeEventDic.Clear();
    GlobalEvent.mTypeUseOnceEventDic.Clear();
  }

  public static void DispatchEvent(string eventKey, params object[] args)
  {
    lock (GlobalEvent.stringLockObj)
    {
      if (GlobalEvent.m_stringEventDic.ContainsKey(eventKey))
      {
        int count1 = GlobalEvent.m_stringEventDic[eventKey].Count;
        if (count1 > 0)
        {
          List<EventHandle> list = IPool<EventHandle>.Get();
          list.Capacity = count1;
          for (int index = 0; index < count1; ++index)
          {
            if (GlobalEvent.m_stringEventDic[eventKey][index] != null)
              list.Add(GlobalEvent.m_stringEventDic[eventKey][index]);
          }
          int count2 = list.Count;
          for (int index = 0; index < count2; ++index)
          {
            if (list[index] != null)
            {
              foreach (EventHandle invocation in list[index].GetInvocationList())
              {
                try
                {
                  if (invocation != null)
                    invocation(args);
                }
                catch (Exception ex)
                {
                  Debug.LogError((object) ex.ToString());
                }
              }
            }
          }
          IPool<EventHandle>.Release(list);
        }
      }
      if (!GlobalEvent.m_stringOnceEventDic.ContainsKey(eventKey))
        return;
      List<EventHandle> list1 = IPool<EventHandle>.Get();
      List<EventHandle> eventHandleList = GlobalEvent.m_stringOnceEventDic[eventKey];
      list1.Capacity = eventHandleList.Count;
      for (int index = 0; index < eventHandleList.Count; ++index)
      {
        if (eventHandleList[index] != null)
          list1.Add(eventHandleList[index]);
      }
      List<EventHandle> list2 = GlobalEvent.m_stringOnceEventDic[eventKey];
      GlobalEvent.m_stringOnceEventDic.Remove(eventKey);
      IPool<EventHandle>.Release(list2);
      for (int index = 0; index < list1.Count; ++index)
      {
        if (list1[index] != null)
        {
          foreach (EventHandle invocation in list1[index].GetInvocationList())
          {
            try
            {
              if (invocation != null)
                invocation(args);
            }
            catch (Exception ex)
            {
              Debug.LogError((object) ex.ToString());
            }
          }
        }
      }
      IPool<EventHandle>.Release(list1);
    }
  }

  public static void AddTypeEvent<T>(EventHandle<T> handle, bool isUseOnce = false)
  {
    GlobalEvent.GetEventDispatcher<T>(isUseOnce).m_CallBack += handle;
  }

  public static void RemoveTypeEvent<T>(EventHandle<T> handle, bool isUseOnce = false)
  {
    GlobalEvent.GetEventDispatcher<T>(isUseOnce).m_CallBack -= handle;
  }

  public static void RemoveTypeEvent<T>(bool isUseOnce = false)
  {
    GlobalEvent.GetEventDispatcher<T>(isUseOnce).m_CallBack = (EventHandle<T>) null;
  }

  public static void DispatchTypeEvent<T>(T e, params object[] args)
  {
    GlobalEvent.GetEventDispatcher<T>(false).Call(e, args);
    GlobalEvent.EventDispatcher<T> eventDispatcher = GlobalEvent.GetEventDispatcher<T>(true);
    if (eventDispatcher.m_CallBack == null)
      return;
    EventHandle<T> callBack = eventDispatcher.m_CallBack;
    eventDispatcher.m_CallBack = (EventHandle<T>) null;
    eventDispatcher.CallWithCallback(callBack, e, args);
  }

  private static GlobalEvent.EventDispatcher<T> GetEventDispatcher<T>(bool isOnce)
  {
    System.Type key = typeof (T);
    if (isOnce)
    {
      if (GlobalEvent.mTypeUseOnceEventDic.ContainsKey(key))
        return (GlobalEvent.EventDispatcher<T>) GlobalEvent.mTypeUseOnceEventDic[key];
      GlobalEvent.EventDispatcher<T> eventDispatcher = new GlobalEvent.EventDispatcher<T>();
      GlobalEvent.mTypeUseOnceEventDic.Add(key, (GlobalEvent.EventDispatcher) eventDispatcher);
      return eventDispatcher;
    }
    if (GlobalEvent.mTypeEventDic.ContainsKey(key))
      return (GlobalEvent.EventDispatcher<T>) GlobalEvent.mTypeEventDic[key];
    GlobalEvent.EventDispatcher<T> eventDispatcher1 = new GlobalEvent.EventDispatcher<T>();
    GlobalEvent.mTypeEventDic.Add(key, (GlobalEvent.EventDispatcher) eventDispatcher1);
    return eventDispatcher1;
  }

  private abstract class EventDispatcher
  {
  }

  private class EventDispatcher<T> : GlobalEvent.EventDispatcher
  {
    public EventHandle<T> m_CallBack;

    public void Call(T e, params object[] args)
    {
      if (this.m_CallBack == null)
        return;
      foreach (EventHandle<T> invocation in this.m_CallBack.GetInvocationList())
      {
        try
        {
          if (invocation != null)
            invocation(e, args);
        }
        catch (Exception ex)
        {
          Debug.LogError((object) ex.ToString());
        }
      }
    }

    public void CallWithCallback(EventHandle<T> callback, T e, params object[] args)
    {
      if (callback == null)
        return;
      foreach (EventHandle<T> invocation in callback.GetInvocationList())
      {
        try
        {
          if (invocation != null)
            invocation(e, args);
        }
        catch (Exception ex)
        {
          Debug.LogError((object) ex.ToString());
        }
      }
    }
  }
}
