// Decompiled with JetBrains decompiler
// Type: TPS.Net.MsgDispatcherManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace TPS.Net;

public class MsgDispatcherManager : Singleton<MsgDispatcherManager>
{
  private Dictionary<System.Type, MethodInfo> methodMap;
  private Dictionary<System.Type, System.Type> processorTypeMap;
  private LRUCache<System.Type, object> processorCache;
  private TimeLRUCache<System.Type, ResExecutor> executorCache;
  private LRUCache<System.Type, IMessage> messageInstanceCache;
  private Dictionary<System.Type, List<HandlerWrapper>> dynamicHandlers;
  private readonly object handlerLock = new object();
  private bool isInitialized;
  private const int CacheSize = 20;
  private const float CleanupInterval = 60f;
  private static float lastCleanupTime;
  private Dictionary<System.Type, MessageHandler> fastHandlerCache;
  private readonly object fastHandlerLock = new object();

  public override void Init()
  {
    if (this.isInitialized)
      return;
    this.isInitialized = true;
    base.Init();
    this.methodMap = new Dictionary<System.Type, MethodInfo>(100);
    this.processorTypeMap = new Dictionary<System.Type, System.Type>(20);
    this.messageInstanceCache = new LRUCache<System.Type, IMessage>(20);
    this.processorCache = new LRUCache<System.Type, object>(40);
    this.executorCache = new TimeLRUCache<System.Type, ResExecutor>(20);
    this.dynamicHandlers = new Dictionary<System.Type, List<HandlerWrapper>>();
    this.fastHandlerCache = new Dictionary<System.Type, MessageHandler>();
    MsgDispatcherManager.lastCleanupTime = Time.realtimeSinceStartup;
    this.ScanProcessors();
  }

  private void ScanProcessors()
  {
    System.Type[] types = Assembly.GetExecutingAssembly().GetTypes();
    string str = "TPS.Net";
    for (int index = 0; index < types.Length; ++index)
    {
      System.Type processorType = types[index];
      if (processorType.Namespace != null && processorType.Namespace.StartsWith(str))
      {
        if (processorType.IsDefined(typeof (ResProcessor), false))
        {
          try
          {
            foreach (MethodInfo method in processorType.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
            {
              if (CustomAttributeExtensions.GetCustomAttribute<ResMethod>((MemberInfo) method) != null)
              {
                ParameterInfo[] parameters = method.GetParameters();
                if (parameters.Length == 0)
                {
                  LogManager.NetLogError($"Processor:{processorType.Name} 函数:{method.Name} 没有参数");
                }
                else
                {
                  System.Type parameterType = parameters[0].ParameterType;
                  if (this.methodMap.ContainsKey(parameterType))
                  {
                    LogManager.NetLogError($"Processor:{processorType.Name} 函数:{method.Name} 参数:{parameterType.Name} 重复注册处理器");
                  }
                  else
                  {
                    this.methodMap[parameterType] = method;
                    this.processorTypeMap[parameterType] = processorType;
                    if (method.IsDefined(typeof (NotReflect), false))
                      this.GetOrCreateFastHandler(parameterType, method, processorType);
                  }
                }
              }
            }
          }
          catch (Exception ex)
          {
            LogManager.NetLogError("MsgDispatcherManager 扫描处理器失败：" + ex.Message);
          }
        }
      }
    }
  }

  public bool RegisterDynamicHandler<T>(MessageHandler<T> handler) where T : IMessage
  {
    if (handler == null)
    {
      LogManager.NetLogError("[MsgDispatcherManager] 注册动态处理器时，处理器不能为空");
      return false;
    }
    System.Type key = typeof (T);
    lock (this.handlerLock)
    {
      List<HandlerWrapper> handlerWrapperList;
      if (!this.dynamicHandlers.TryGetValue(key, out handlerWrapperList))
      {
        handlerWrapperList = new List<HandlerWrapper>();
        this.dynamicHandlers[key] = handlerWrapperList;
      }
      HandlerWrapper handlerWrapper = new HandlerWrapper((MessageHandler) (message => handler((T) message)), (object) handler);
      handlerWrapperList.Add(handlerWrapper);
    }
    return true;
  }

  public bool RegisterDynamicHandler(System.Type messageType, MessageHandler handler)
  {
    if (messageType == (System.Type) null || handler == null)
    {
      LogManager.NetLogError("[MsgDispatcherManager] 注册动态处理器时，消息类型和处理器不能为空");
      return false;
    }
    if (!typeof (IMessage).IsAssignableFrom(messageType))
    {
      LogManager.NetLogError($"[MsgDispatcherManager] 消息类型 {messageType.Name} 必须实现 IMessage 接口");
      return false;
    }
    lock (this.handlerLock)
    {
      List<HandlerWrapper> handlerWrapperList;
      if (!this.dynamicHandlers.TryGetValue(messageType, out handlerWrapperList))
      {
        handlerWrapperList = new List<HandlerWrapper>();
        this.dynamicHandlers[messageType] = handlerWrapperList;
      }
      HandlerWrapper handlerWrapper = new HandlerWrapper(handler);
      handlerWrapperList.Add(handlerWrapper);
    }
    return true;
  }

  public bool UnregisterDynamicHandler<T>(MessageHandler<T> handler) where T : IMessage
  {
    if (handler == null)
    {
      LogManager.NetLogError("[MsgDispatcherManager] 注销动态处理器时，处理器不能为空");
      return false;
    }
    System.Type key = typeof (T);
    lock (this.handlerLock)
    {
      List<HandlerWrapper> handlerWrapperList;
      if (!this.dynamicHandlers.TryGetValue(key, out handlerWrapperList))
        return false;
      for (int index = handlerWrapperList.Count - 1; index >= 0; --index)
      {
        if (handlerWrapperList[index].Equals((object) handler))
        {
          handlerWrapperList.RemoveAt(index);
          if (handlerWrapperList.Count == 0)
            this.dynamicHandlers.Remove(key);
          return true;
        }
      }
    }
    return false;
  }

  public bool UnregisterDynamicHandler(System.Type messageType, MessageHandler handler)
  {
    if (messageType == (System.Type) null || handler == null)
    {
      LogManager.NetLogError("[MsgDispatcherManager] 注销动态处理器时，消息类型和处理器都不能为空");
      return false;
    }
    lock (this.handlerLock)
    {
      List<HandlerWrapper> handlerWrapperList;
      if (!this.dynamicHandlers.TryGetValue(messageType, out handlerWrapperList))
        return false;
      for (int index = handlerWrapperList.Count - 1; index >= 0; --index)
      {
        if (handlerWrapperList[index].Equals((object) handler))
        {
          handlerWrapperList.RemoveAt(index);
          if (handlerWrapperList.Count == 0)
            this.dynamicHandlers.Remove(messageType);
          return true;
        }
      }
    }
    return false;
  }

  public int UnregisterAllDynamicHandlers<T>() where T : IMessage
  {
    return this.UnregisterAllDynamicHandlers(typeof (T));
  }

  public int UnregisterAllDynamicHandlers(System.Type messageType)
  {
    if (messageType == (System.Type) null)
    {
      LogManager.NetLogError("[MsgDispatcherManager] 注销动态处理器时，消息类型不能为空");
      return 0;
    }
    lock (this.handlerLock)
    {
      List<HandlerWrapper> handlerWrapperList;
      if (!this.dynamicHandlers.TryGetValue(messageType, out handlerWrapperList))
        return 0;
      int count = handlerWrapperList.Count;
      this.dynamicHandlers.Remove(messageType);
      return count;
    }
  }

  public int ClearAllDynamicHandlers()
  {
    lock (this.handlerLock)
    {
      int num = 0;
      foreach (List<HandlerWrapper> handlerWrapperList in this.dynamicHandlers.Values)
        num += handlerWrapperList.Count;
      this.dynamicHandlers.Clear();
      return num;
    }
  }

  public int GetDynamicHandlerCount(System.Type messageType)
  {
    if (messageType == (System.Type) null)
      return 0;
    lock (this.handlerLock)
    {
      List<HandlerWrapper> handlerWrapperList;
      return this.dynamicHandlers.TryGetValue(messageType, out handlerWrapperList) ? handlerWrapperList.Count : 0;
    }
  }

  private ResExecutor GetOrCreateExecutor(System.Type messageType)
  {
    ResExecutor executor1 = this.executorCache.Get(messageType);
    if (executor1 != null)
      return executor1;
    MethodInfo method;
    System.Type type;
    if (!this.methodMap.TryGetValue(messageType, out method) || !this.processorTypeMap.TryGetValue(messageType, out type))
      return (ResExecutor) null;
    if (method.IsDefined(typeof (NotReflect), false) && this.GetOrCreateFastHandler(messageType, method, type) != null)
      return (ResExecutor) null;
    object instance = this.processorCache.Get(type);
    if (instance == null)
    {
      instance = Activator.CreateInstance(type);
      this.processorCache.Add(type, instance);
    }
    ResExecutor executor2 = ResExecutor.Create(method, instance);
    this.executorCache?.Add(messageType, executor2);
    return executor2;
  }

  private MessageHandler GetOrCreateFastHandler(
    System.Type messageType,
    MethodInfo method,
    System.Type processorType)
  {
    lock (this.fastHandlerLock)
    {
      MessageHandler fastHandler;
      this.fastHandlerCache.TryGetValue(messageType, out fastHandler);
      if (fastHandler != null)
        return fastHandler;
    }
    object instance = this.processorCache.Get(processorType);
    if (instance == null)
    {
      instance = Activator.CreateInstance(processorType);
      this.processorCache.Add(processorType, instance);
    }
    ParameterInfo[] parameters = method.GetParameters();
    if (parameters.Length == 0)
      return (MessageHandler) null;
    System.Type parameterType = parameters[0].ParameterType;
    try
    {
      Delegate @delegate = Delegate.CreateDelegate(typeof (Action<>).MakeGenericType(parameterType), instance, method);
      MessageHandler fastHandler = (MessageHandler) typeof (MsgDispatcherManager).GetMethod("Wrap", BindingFlags.Instance | BindingFlags.NonPublic).MakeGenericMethod(parameterType).Invoke((object) this, new object[1]
      {
        (object) @delegate
      });
      if (fastHandler != null)
      {
        lock (this.fastHandlerLock)
          this.fastHandlerCache.Add(messageType, fastHandler);
        return fastHandler;
      }
    }
    catch (Exception ex)
    {
      LogManager.NetLogError("[MsgDispatcherManager] 创建快速委托失败: " + ex.Message);
    }
    return (MessageHandler) null;
  }

  private MessageHandler Wrap<T>(Delegate typed)
  {
    Action<T> act = (Action<T>) typed;
    return (MessageHandler) (m =>
    {
      try
      {
        act((T) m);
      }
      catch (Exception ex)
      {
        LogManager.NetLogError("[MsgDispatcherManager] 快速委托执行异常: " + ex.Message);
      }
    });
  }

  public void ExecuteResponse<T>(T res) where T : IMessage<T>
  {
    if (!this.isInitialized)
      return;
    System.Type type = res.GetType();
    MessageHandler messageHandler;
    if (this.fastHandlerCache.TryGetValue(type, out messageHandler))
      messageHandler((IMessage) (object) res);
    else
      this.GetOrCreateExecutor(type)?.ExecuteMethod((object) res);
    this.ExecuteDynamicHandlers((IMessage) (object) res);
    float realtimeSinceStartup = Time.realtimeSinceStartup;
    if ((double) realtimeSinceStartup - (double) MsgDispatcherManager.lastCleanupTime <= 60.0)
      return;
    MsgDispatcherManager.lastCleanupTime = realtimeSinceStartup;
    this.executorCache?.RmvTimeOutItem();
  }

  public void ExecuteResponse(IMessage message)
  {
    if (!this.isInitialized)
      return;
    System.Type type = message.GetType();
    MessageHandler messageHandler;
    if (this.fastHandlerCache.TryGetValue(type, out messageHandler))
      messageHandler(message);
    else
      this.GetOrCreateExecutor(type)?.ExecuteMethod((object) message);
    this.ExecuteDynamicHandlers(message);
    float realtimeSinceStartup = Time.realtimeSinceStartup;
    if ((double) realtimeSinceStartup - (double) MsgDispatcherManager.lastCleanupTime <= 60.0)
      return;
    MsgDispatcherManager.lastCleanupTime = realtimeSinceStartup;
    this.executorCache?.RmvTimeOutItem();
  }

  private void ExecuteDynamicHandlers(IMessage message)
  {
    if (message == null)
      return;
    System.Type type = message.GetType();
    List<MessageHandler> messageHandlerList = (List<MessageHandler>) null;
    lock (this.handlerLock)
    {
      List<HandlerWrapper> handlerWrapperList;
      if (this.dynamicHandlers.TryGetValue(type, out handlerWrapperList))
      {
        if (handlerWrapperList.Count > 0)
        {
          messageHandlerList = new List<MessageHandler>();
          foreach (HandlerWrapper handlerWrapper in handlerWrapperList)
            messageHandlerList.Add(handlerWrapper.Handler);
        }
      }
    }
    if (messageHandlerList == null || messageHandlerList.Count <= 0)
      return;
    foreach (MessageHandler messageHandler in messageHandlerList)
    {
      try
      {
        if (messageHandler != null)
          messageHandler(message);
      }
      catch (Exception ex)
      {
        LogManager.NetLogError($"[MsgDispatcherManager] 执行动态处理器时发生异常，消息类型: {type.Name}, 异常: {ex.Message}");
      }
    }
  }

  public void RecResponse(NetWorkMessage msg)
  {
    if (!this.isInitialized || this.messageInstanceCache == null)
      return;
    string messageType = msg.m_MessageType;
    Contract contract = msg.contract;
    MessageParser messageParser = ProtocolAnalysisService.GetMessageParser(messageType);
    if (messageParser == null)
      return;
    IMessage from;
    try
    {
      from = messageParser.ParseFrom(contract.data);
    }
    catch (Exception ex)
    {
      LogManager.LogError($"解析失败: {ex}");
      return;
    }
    this.ExecuteResponse(from);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void LogNetMessage(NetWorkMessage e, IMessage iMessage)
  {
  }

  public void ReleaseTempCache()
  {
    this.messageInstanceCache?.Clear();
    this.processorCache?.Clear();
    this.executorCache?.Clear();
    this.fastHandlerCache?.Clear();
    lock (this.handlerLock)
    {
      if (this.dynamicHandlers == null)
        return;
      int num = 0;
      foreach (List<HandlerWrapper> handlerWrapperList in this.dynamicHandlers.Values)
        num += handlerWrapperList.Count;
      this.dynamicHandlers.Clear();
    }
  }

  public override void UnInit()
  {
    base.UnInit();
    this.methodMap?.Clear();
    this.processorTypeMap?.Clear();
    this.messageInstanceCache?.Clear();
    this.processorCache?.Clear();
    this.executorCache?.Clear();
    this.fastHandlerCache?.Clear();
    lock (this.handlerLock)
    {
      if (this.dynamicHandlers != null)
      {
        int num = 0;
        foreach (List<HandlerWrapper> handlerWrapperList in this.dynamicHandlers.Values)
          num += handlerWrapperList.Count;
        this.dynamicHandlers.Clear();
      }
    }
    this.methodMap = (Dictionary<System.Type, MethodInfo>) null;
    this.processorTypeMap = (Dictionary<System.Type, System.Type>) null;
    this.messageInstanceCache = (LRUCache<System.Type, IMessage>) null;
    this.processorCache = (LRUCache<System.Type, object>) null;
    this.executorCache = (TimeLRUCache<System.Type, ResExecutor>) null;
    this.fastHandlerCache = (Dictionary<System.Type, MessageHandler>) null;
    this.dynamicHandlers = (Dictionary<System.Type, List<HandlerWrapper>>) null;
    this.isInitialized = false;
  }
}
