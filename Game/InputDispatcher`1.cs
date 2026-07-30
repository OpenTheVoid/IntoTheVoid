// Decompiled with JetBrains decompiler
// Type: InputDispatcher`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class InputDispatcher<Event> : IInputDispatcher where Event : IInputEventBase
{
  protected Dictionary<string, InputEventHandle<Event>> m_Listeners = new Dictionary<string, InputEventHandle<Event>>();
  public InputEventHandle<Event> OnEventDispatch;
  private Dictionary<InputEventHandle<IInputEventBase>, InputEventHandle<Event>> m_ListenerHash = new Dictionary<InputEventHandle<IInputEventBase>, InputEventHandle<Event>>();
  private InputEventHandle<Event> m_handle;
  private string m_eventKey;

  public override void AddListener(string eventKey, InputEventHandle<IInputEventBase> callBack)
  {
    InputEventHandle<Event> callBack1 = (InputEventHandle<Event>) (inputEvent => callBack((IInputEventBase) inputEvent));
    this.m_ListenerHash.Add(callBack, callBack1);
    this.AddListener(eventKey, callBack1);
  }

  public InputEventHandle<Event> GetListener(string key)
  {
    return this.m_Listeners.ContainsKey(key) ? this.m_Listeners[key] : (InputEventHandle<Event>) null;
  }

  public override void RemoveListener(string eventKey, InputEventHandle<IInputEventBase> callBack)
  {
    InputEventHandle<Event> callBack1 = this.m_ListenerHash.ContainsKey(callBack) ? this.m_ListenerHash[callBack] : throw new Exception($"RemoveListener Exception: dont find Listener Hash ! eventKey: ->{eventKey}<-");
    this.m_ListenerHash.Remove(callBack);
    this.RemoveListener(eventKey, callBack1);
  }

  public override void Dispatch(IInputEventBase inputEvent) => this.Dispatch((Event) inputEvent);

  public void AddListener(string eventKey, InputEventHandle<Event> callBack)
  {
    if (!this.m_Listeners.ContainsKey(eventKey))
      this.m_Listeners.Add(eventKey, callBack);
    else
      this.m_Listeners[eventKey] += callBack;
  }

  public void RemoveListener(string eventKey, InputEventHandle<Event> callBack)
  {
    if (!this.m_Listeners.ContainsKey(eventKey))
      return;
    this.m_Listeners[eventKey] -= callBack;
  }

  public void Dispatch(Event inputEvent)
  {
    this.m_eventKey = inputEvent.EventKey;
    this.DispatchSingleEvent(inputEvent, this.OnEventDispatch);
    this.AllEventDispatch(this.m_eventKey, (IInputEventBase) inputEvent);
    if (!this.m_Listeners.TryGetValue(this.m_eventKey, out this.m_handle))
      return;
    this.DispatchSingleEvent(inputEvent, this.m_handle);
  }

  private void DispatchSingleEvent(Event inputEvent, InputEventHandle<Event> callBack)
  {
    if (callBack == null)
      return;
    try
    {
      callBack(inputEvent);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"DispatchSingleEvent Name: {typeof (Event).ToString()} key: {inputEvent.EventKey} Exception: {ex.ToString()}");
    }
  }
}
