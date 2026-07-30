// Decompiled with JetBrains decompiler
// Type: InputManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class InputManager
{
  public static bool InputUpdate;
  private static Dictionary<string, IInputDispatcher> s_dispatcher = new Dictionary<string, IInputDispatcher>();
  private static InputEventCallBack s_OnEventDispatch;
  private static string m_DispatcherName;
  private static IInputDispatcher dispatcher;

  public static InputEventCallBack OnEveryEventDispatch
  {
    get => InputManager.s_OnEventDispatch;
    set => InputManager.s_OnEventDispatch = value;
  }

  public static void Init() => InputOperationEventProxy.Init();

  public static InputDispatcher<T> LoadDispatcher<T>() where T : IInputEventBase
  {
    string key = typeof (T).ToString();
    if (InputManager.s_dispatcher.ContainsKey(key))
      return (InputDispatcher<T>) InputManager.s_dispatcher[key];
    InputDispatcher<T> inputDispatcher = new InputDispatcher<T>();
    inputDispatcher.m_OnAllEventDispatch = InputManager.s_OnEventDispatch;
    InputManager.s_dispatcher.Add(key, (IInputDispatcher) inputDispatcher);
    return inputDispatcher;
  }

  public static IInputDispatcher LoadDispatcher(string DispatcherName)
  {
    Type type = !InputManager.s_dispatcher.ContainsKey(DispatcherName) ? Type.GetType(DispatcherName) : throw new Exception(DispatcherName + " Dispatcher has exist!");
    if (type == (Type) null)
      throw new Exception(DispatcherName + " is not dont have class!");
    IInputDispatcher iinputDispatcher = !type.IsSubclassOf(typeof (IInputDispatcher)) ? (IInputDispatcher) Activator.CreateInstance(typeof (InputDispatcher<>).MakeGenericType(type)) : throw new Exception(DispatcherName + " is not IInputDispatcher subclass!");
    InputManager.s_dispatcher.Add(DispatcherName, iinputDispatcher);
    iinputDispatcher.m_OnAllEventDispatch = InputManager.s_OnEventDispatch;
    return iinputDispatcher;
  }

  public static void UnLoadDispatcher<T>() where T : IInputEventBase
  {
    string key = typeof (T).ToString();
    if (!InputManager.s_dispatcher.ContainsKey(key))
      return;
    InputManager.s_dispatcher.Remove(key);
  }

  public static IInputDispatcher GetDispatcher(string DispatcherName)
  {
    return InputManager.s_dispatcher.TryGetValue(DispatcherName, out InputManager.dispatcher) ? InputManager.dispatcher : InputManager.LoadDispatcher(DispatcherName);
  }

  public static InputDispatcher<T> GetDispatcher<T>() where T : IInputEventBase
  {
    InputManager.m_DispatcherName = typeof (T).Name;
    return InputManager.s_dispatcher.TryGetValue(InputManager.m_DispatcherName, out InputManager.dispatcher) ? (InputDispatcher<T>) InputManager.dispatcher : InputManager.LoadDispatcher<T>();
  }

  public static void RemoveDispatcher(string DispatcherName)
  {
    if (!InputManager.s_dispatcher.ContainsKey(DispatcherName))
      return;
    InputManager.s_dispatcher.Remove(DispatcherName);
  }

  public static void RemoveDispatcher<T>() where T : IInputEventBase
  {
    string key = typeof (T).ToString();
    if (!InputManager.s_dispatcher.ContainsKey(key))
      return;
    InputManager.s_dispatcher.Remove(key);
  }

  public static void Dispatch<T>(T inputEvent) where T : IInputEventBase
  {
    InputManager.GetDispatcher<T>().Dispatch(inputEvent);
  }

  public static void Dispatch(string eventName, IInputEventBase inputEvent)
  {
    InputManager.GetDispatcher(eventName).Dispatch(inputEvent);
  }

  public static void AddAllEventListener(string eventName, InputEventCallBack callback)
  {
    InputManager.GetDispatcher(eventName).m_OnAllEventDispatch += callback;
  }

  public static void AddAllEventListener<T>(InputEventHandle<T> callback) where T : IInputEventBase
  {
    InputManager.GetDispatcher<T>().OnEventDispatch += callback;
  }

  public static void AddListener(
    string eventName,
    string eventKey,
    InputEventHandle<IInputEventBase> callback)
  {
    InputManager.GetDispatcher(eventName).AddListener(eventKey, callback);
  }

  public static void AddListener<T>(string eventKey, InputEventHandle<T> callback) where T : IInputEventBase
  {
    InputManager.GetDispatcher<T>().AddListener(eventKey, callback);
  }

  public static void AddListener<T>(InputEventHandle<T> callback) where T : IInputEventBase
  {
    InputManager.GetDispatcher<T>().AddListener(typeof (T).Name, callback);
  }

  public static void RemoveAllEventListener<T>(InputEventHandle<T> callback) where T : IInputEventBase
  {
    InputManager.GetDispatcher<T>().OnEventDispatch -= callback;
  }

  public static void RemoveAllEventListener(string eventName, InputEventCallBack callback)
  {
    InputManager.GetDispatcher(eventName).m_OnAllEventDispatch -= callback;
  }

  public static void RemoveListener(
    string eventName,
    string eventKey,
    InputEventHandle<IInputEventBase> callback)
  {
    InputManager.GetDispatcher(eventName).RemoveListener(eventKey, callback);
  }

  public static void RemoveListener<T>(string eventKey, InputEventHandle<T> callback) where T : IInputEventBase
  {
    InputManager.GetDispatcher<T>().RemoveListener(eventKey, callback);
  }

  public static void RemoveListener<T>(InputEventHandle<T> callback) where T : IInputEventBase
  {
    InputManager.GetDispatcher<T>().RemoveListener(typeof (T).Name, callback);
  }
}
