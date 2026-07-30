// Decompiled with JetBrains decompiler
// Type: PixelCrushers.MessageSystem
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

public static class MessageSystem
{
  private static List<MessageSystem.ListenerInfo> s_listenerInfo = new List<MessageSystem.ListenerInfo>();
  private static Pool<MessageSystem.ListenerInfo> s_listenerInfoPool = new Pool<MessageSystem.ListenerInfo>();
  private static HashSet<GameObject> s_sendersToLog = new HashSet<GameObject>();
  private static HashSet<GameObject> s_listenersToLog = new HashSet<GameObject>();
  private static bool s_sendInEditMode = false;
  private static bool s_debug = false;
  private static int s_sendMessageDepth = 0;

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
  private static void InitStaticVariables()
  {
    MessageSystem.s_listenerInfo = new List<MessageSystem.ListenerInfo>();
    MessageSystem.s_listenerInfoPool = new Pool<MessageSystem.ListenerInfo>();
    MessageSystem.s_sendersToLog = new HashSet<GameObject>();
    MessageSystem.s_listenersToLog = new HashSet<GameObject>();
    MessageSystem.s_sendInEditMode = false;
    MessageSystem.s_debug = false;
    MessageSystem.s_sendMessageDepth = 0;
  }

  public static bool sendInEditMode
  {
    get => MessageSystem.s_sendInEditMode;
    set => MessageSystem.s_sendInEditMode = value;
  }

  public static bool debug
  {
    get => MessageSystem.s_debug && Debug.isDebugBuild;
    set => MessageSystem.s_debug = value;
  }

  private static List<MessageSystem.ListenerInfo> listenerInfo => MessageSystem.s_listenerInfo;

  private static Pool<MessageSystem.ListenerInfo> listenerInfoPool
  {
    get => MessageSystem.s_listenerInfoPool;
  }

  private static int sendMessageDepth
  {
    get => MessageSystem.s_sendMessageDepth;
    set => MessageSystem.s_sendMessageDepth = value;
  }

  public static bool IsListenerRegistered(
    IMessageHandler listener,
    string message,
    string parameter)
  {
    for (int index = 0; index < MessageSystem.listenerInfo.Count; ++index)
    {
      MessageSystem.ListenerInfo listenerInfo = MessageSystem.listenerInfo[index];
      if (listenerInfo.listener == listener && string.Equals(listenerInfo.message, message) && (string.Equals(listenerInfo.parameter, parameter) || string.IsNullOrEmpty(listenerInfo.parameter)))
        return true;
    }
    return false;
  }

  public static void AddListener(IMessageHandler listener, string message, string parameter)
  {
    if (MessageSystem.debug)
      Debug.Log((object) $"MessageSystem.AddListener(listener={listener?.ToString()}: {message},{parameter})");
    if (MessageSystem.IsListenerRegistered(listener, message, parameter))
      return;
    MessageSystem.ListenerInfo listenerInfo = MessageSystem.listenerInfoPool.Get();
    listenerInfo.Assign(listener, message, parameter);
    MessageSystem.listenerInfo.Add(listenerInfo);
  }

  public static void AddListener(
    IMessageHandler listener,
    StringField message,
    StringField parameter)
  {
    MessageSystem.AddListener(listener, StringField.GetStringValue(message), StringField.GetStringValue(parameter));
  }

  public static void AddListener(IMessageHandler listener, StringField message, string parameter)
  {
    MessageSystem.AddListener(listener, StringField.GetStringValue(message), parameter);
  }

  public static void AddListener(IMessageHandler listener, string message, StringField parameter)
  {
    MessageSystem.AddListener(listener, message, StringField.GetStringValue(parameter));
  }

  public static void RemoveListener(IMessageHandler listener, string message, string parameter)
  {
    if (MessageSystem.debug)
      Debug.Log((object) $"MessageSystem.RemoveListener(listener={listener?.ToString()}: {message},{parameter})");
    if (MessageSystem.listenerInfo.Count <= 0)
      return;
    for (int index = MessageSystem.listenerInfo.Count - 1; index >= 0; --index)
    {
      MessageSystem.ListenerInfo listenerInfo = MessageSystem.listenerInfo[index];
      if (listenerInfo.listener == listener && (string.Equals(listenerInfo.message, message) || string.IsNullOrEmpty(message)) && (string.Equals(listenerInfo.parameter, parameter) || string.IsNullOrEmpty(parameter)))
      {
        listenerInfo.removed = true;
        if (MessageSystem.sendMessageDepth == 0)
        {
          MessageSystem.listenerInfo.RemoveAt(index);
          listenerInfo.Clear();
          MessageSystem.listenerInfoPool.Release(listenerInfo);
        }
      }
    }
  }

  private static void RemoveMarkedListenerInfo()
  {
    List<MessageSystem.ListenerInfo> all = MessageSystem.listenerInfo.FindAll((Predicate<MessageSystem.ListenerInfo>) (x => x.removed));
    MessageSystem.listenerInfo.RemoveAll((Predicate<MessageSystem.ListenerInfo>) (x => x.removed));
    for (int index = 0; index < all.Count; ++index)
    {
      MessageSystem.ListenerInfo listenerInfo = all[index];
      listenerInfo.Clear();
      MessageSystem.listenerInfoPool.Release(listenerInfo);
    }
  }

  public static void RemoveListener(
    IMessageHandler listener,
    StringField message,
    StringField parameter)
  {
    MessageSystem.RemoveListener(listener, StringField.GetStringValue(message), StringField.GetStringValue(parameter));
  }

  public static void RemoveListener(
    IMessageHandler listener,
    StringField message,
    string parameter)
  {
    MessageSystem.RemoveListener(listener, StringField.GetStringValue(message), parameter);
  }

  public static void RemoveListener(
    IMessageHandler listener,
    string message,
    StringField parameter)
  {
    MessageSystem.RemoveListener(listener, message, StringField.GetStringValue(parameter));
  }

  public static void RemoveListener(IMessageHandler listener)
  {
    MessageSystem.RemoveListener(listener, string.Empty, string.Empty);
  }

  public static void LogWhenSendingMessages(GameObject sender)
  {
    if ((UnityEngine.Object) sender == (UnityEngine.Object) null)
      return;
    MessageSystem.s_sendersToLog.Add(sender);
  }

  public static void StopLoggingWhenSendingMessages(GameObject sender)
  {
    if ((UnityEngine.Object) sender == (UnityEngine.Object) null)
      return;
    MessageSystem.s_sendersToLog.Remove(sender);
  }

  public static void LogWhenReceivingMessages(GameObject listener)
  {
    if ((UnityEngine.Object) listener == (UnityEngine.Object) null)
      return;
    MessageSystem.s_listenersToLog.Add(listener);
  }

  public static void StopLoggingWhenReceivingMessages(GameObject listener)
  {
    if ((UnityEngine.Object) listener == (UnityEngine.Object) null)
      return;
    MessageSystem.s_listenersToLog.Add(listener);
  }

  private static bool ShouldLogSender(object sender)
  {
    if ((object) (sender as UnityEngine.Object) != null && sender as UnityEngine.Object == (UnityEngine.Object) null)
      return false;
    switch (sender)
    {
      case GameObject _ when MessageSystem.s_sendersToLog.Contains(sender as GameObject):
        return true;
      case Component _:
        return MessageSystem.s_sendersToLog.Contains((sender as Component).gameObject);
      default:
        return false;
    }
  }

  private static bool ShouldLogReceiver(IMessageHandler receiver)
  {
    return receiver is Component && (UnityEngine.Object) (receiver as Component) != (UnityEngine.Object) null && MessageSystem.s_listenersToLog.Contains((receiver as Component).gameObject);
  }

  public static void SendMessageWithTarget(
    object sender,
    object target,
    string message,
    string parameter,
    params object[] values)
  {
    if (!Application.isPlaying && !MessageSystem.sendInEditMode)
      return;
    if (MessageSystem.debug || MessageSystem.ShouldLogSender(sender))
      Debug.Log((object) $"MessageSystem.SendMessage(sender={sender?.ToString()}{(target == null ? string.Empty : " target=" + target?.ToString())}: {message},{parameter})");
    MessageArgs messageArgs = new MessageArgs(sender, target, message, parameter, values);
    try
    {
      ++MessageSystem.sendMessageDepth;
      for (int index = 0; index < MessageSystem.listenerInfo.Count; ++index)
      {
        MessageSystem.ListenerInfo listenerInfo = MessageSystem.listenerInfo[index];
        if (listenerInfo != null && !listenerInfo.removed)
        {
          if (listenerInfo.listener == null)
            listenerInfo.removed = true;
          else if (string.Equals(listenerInfo.message, message) && (string.Equals(listenerInfo.parameter, parameter) || string.IsNullOrEmpty(listenerInfo.parameter)))
          {
            try
            {
              if (MessageSystem.ShouldLogReceiver(listenerInfo.listener))
                Debug.Log((object) $"MessageSystem.SendMessage(sender={sender?.ToString()}{(target == null ? string.Empty : " target=" + target?.ToString())}: {message},{parameter})");
              listenerInfo.listener.OnMessage(messageArgs);
            }
            catch (Exception ex)
            {
              Debug.LogError((object) $"Message System exception sending '{message}'/'{parameter}' to {listenerInfo.listener?.ToString()}: {ex.Message}");
            }
          }
        }
      }
    }
    finally
    {
      --MessageSystem.sendMessageDepth;
      if (MessageSystem.sendMessageDepth == 0)
        MessageSystem.RemoveMarkedListenerInfo();
    }
  }

  public static void SendMessageWithTarget(
    object sender,
    object target,
    StringField message,
    string parameter,
    params object[] values)
  {
    MessageSystem.SendMessageWithTarget(sender, target, StringField.GetStringValue(message), parameter, values);
  }

  public static void SendMessageWithTarget(
    object sender,
    object target,
    StringField message,
    StringField parameter,
    params object[] values)
  {
    MessageSystem.SendMessageWithTarget(sender, target, StringField.GetStringValue(message), StringField.GetStringValue(parameter), values);
  }

  public static void SendMessageWithTarget(
    object sender,
    object target,
    string message,
    StringField parameter,
    params object[] values)
  {
    MessageSystem.SendMessageWithTarget(sender, target, message, StringField.GetStringValue(parameter), values);
  }

  public static void SendMessage(
    object sender,
    string message,
    string parameter,
    params object[] values)
  {
    MessageSystem.SendMessageWithTarget(sender, (object) null, message, parameter, values);
  }

  public static void SendMessage(
    object sender,
    StringField message,
    StringField parameter,
    params object[] values)
  {
    MessageSystem.SendMessageWithTarget(sender, (object) null, message.value, parameter.value, values);
  }

  public static void SendMessage(
    object sender,
    StringField message,
    string parameter,
    params object[] values)
  {
    MessageSystem.SendMessageWithTarget(sender, (object) null, message.value, parameter, values);
  }

  public static void SendMessage(
    object sender,
    string message,
    StringField parameter,
    params object[] values)
  {
    MessageSystem.SendMessageWithTarget(sender, (object) null, message, parameter.value, values);
  }

  public static void SendCompositeMessage(object sender, string message)
  {
    if (string.IsNullOrEmpty(message))
      return;
    string parameter = string.Empty;
    object obj = (object) null;
    if (message.Contains(":"))
    {
      int length1 = message.IndexOf(':');
      parameter = message.Substring(length1 + 1);
      message = message.Substring(0, length1);
      if (parameter.Contains(":"))
      {
        int length2 = parameter.IndexOf(':');
        string s = parameter.Substring(length2 + 1);
        parameter = parameter.Substring(0, length2);
        int result;
        obj = !int.TryParse(s, out result) ? (object) s : (object) result;
      }
    }
    if (obj == null)
      MessageSystem.SendMessage(sender, message, parameter);
    else
      MessageSystem.SendMessage(sender, message, parameter, obj);
  }

  public class ListenerInfo
  {
    public IMessageHandler listener;
    public string message;
    public string parameter;
    public bool removed;

    public ListenerInfo()
    {
    }

    public ListenerInfo(IMessageHandler listener, string message, string parameter)
    {
      this.listener = listener;
      this.message = message;
      this.parameter = parameter;
      this.removed = false;
    }

    public void Assign(IMessageHandler listener, string message, string parameter)
    {
      this.listener = listener;
      this.message = message;
      this.parameter = parameter;
      this.removed = false;
    }

    public void Clear()
    {
      this.listener = (IMessageHandler) null;
      this.message = (string) null;
      this.parameter = (string) null;
      this.removed = false;
    }
  }
}
