// Decompiled with JetBrains decompiler
// Type: IInputDispatcher
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
public abstract class IInputDispatcher
{
  public InputEventCallBack m_OnAllEventDispatch;

  public abstract void AddListener(string eventKey, InputEventHandle<IInputEventBase> callBack);

  public abstract void RemoveListener(string eventKey, InputEventHandle<IInputEventBase> callBack);

  public abstract void Dispatch(IInputEventBase inputEvent);

  protected void AllEventDispatch(string eventName, IInputEventBase inputEvent)
  {
    if (this.m_OnAllEventDispatch == null)
      return;
    try
    {
      this.m_OnAllEventDispatch(eventName, inputEvent);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"AllEventDispatch name: {eventName} key: {inputEvent.EventKey} Exception:{ex.ToString()}");
    }
  }
}
