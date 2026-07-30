// Decompiled with JetBrains decompiler
// Type: InputOperationEventProxy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class InputOperationEventProxy : IInputProxyBase
{
  private static List<IInputOperationEventCreater> s_creates = new List<IInputOperationEventCreater>();

  public static void Init()
  {
    MonoEventManager.s_OnApplicationUpdate += new ApplicationVoidCallback(InputOperationEventProxy.Update);
  }

  public static IInputOperationEventCreater LoadEventCreater<T>() where T : IInputOperationEventCreater, new()
  {
    for (int index = 0; index < InputOperationEventProxy.s_creates.Count; ++index)
    {
      if (InputOperationEventProxy.s_creates[index] is T)
        throw new Exception(typeof (T).Name + " Creater has Exits!");
    }
    IInputOperationEventCreater operationEventCreater = (IInputOperationEventCreater) new T();
    InputOperationEventProxy.s_creates.Add(operationEventCreater);
    return operationEventCreater;
  }

  public static void UnLoadEventCreater<T>() where T : IInputOperationEventCreater, new()
  {
    for (int index = 0; index < InputOperationEventProxy.s_creates.Count; ++index)
    {
      if (InputOperationEventProxy.s_creates[index] is T)
        InputOperationEventProxy.s_creates.RemoveAt(index);
    }
  }

  public static void Update()
  {
    if (!IInputProxyBase.IsActive)
      return;
    for (int index = 0; index < InputOperationEventProxy.s_creates.Count; ++index)
    {
      try
      {
        InputOperationEventProxy.s_creates[index].EventTriggerLogic();
      }
      catch (Exception ex)
      {
        Debug.LogError((object) ex.ToString());
      }
    }
  }

  public static void DispatchInputOperationEvent(
    IInputOperationEventBase inputOperationEventBase,
    string eventName)
  {
    if (!IInputProxyBase.IsActive)
      return;
    InputManager.Dispatch(eventName, (IInputEventBase) inputOperationEventBase);
  }
}
