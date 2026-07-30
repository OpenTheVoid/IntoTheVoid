// Decompiled with JetBrains decompiler
// Type: XLua.MethodWrapsCache
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Reflection;
using XLuaBase;

#nullable disable
namespace XLua;

public class MethodWrapsCache
{
  private ObjectTranslator translator;
  private ObjectCheckers objCheckers;
  private ObjectCasters objCasters;
  private Dictionary<Type, lua_CSFunction> constructorCache = new Dictionary<Type, lua_CSFunction>();
  private Dictionary<Type, Dictionary<string, lua_CSFunction>> methodsCache = new Dictionary<Type, Dictionary<string, lua_CSFunction>>();
  private Dictionary<Type, lua_CSFunction> delegateCache = new Dictionary<Type, lua_CSFunction>();

  public MethodWrapsCache(
    ObjectTranslator translator,
    ObjectCheckers objCheckers,
    ObjectCasters objCasters)
  {
    this.translator = translator;
    this.objCheckers = objCheckers;
    this.objCasters = objCasters;
  }

  public lua_CSFunction GetConstructorWrap(Type type)
  {
    if (!this.constructorCache.ContainsKey(type))
    {
      ConstructorInfo[] constructors = type.GetConstructors();
      if (type.IsAbstract() || constructors == null || constructors.Length == 0)
      {
        if (!type.IsValueType())
          return (lua_CSFunction) null;
        this.constructorCache[type] = (lua_CSFunction) (L =>
        {
          this.translator.PushAny(L, Activator.CreateInstance(type));
          return 1;
        });
      }
      else
      {
        lua_CSFunction ctor = new lua_CSFunction(this._GenMethodWrap(type, ".ctor", (IEnumerable<MemberInfo>) constructors, true).Call);
        if (type.IsValueType())
        {
          bool flag = false;
          for (int index = 0; index < constructors.Length; ++index)
          {
            if (constructors[index].GetParameters().Length == 0)
            {
              flag = true;
              break;
            }
          }
          this.constructorCache[type] = !flag ? (lua_CSFunction) (L =>
          {
            if (XLua.LuaDLL.Lua.lua_gettop(L) != 1)
              return ctor(L);
            this.translator.PushAny(L, Activator.CreateInstance(type));
            return 1;
          }) : ctor;
        }
        else
          this.constructorCache[type] = ctor;
      }
    }
    return this.constructorCache[type];
  }

  public lua_CSFunction GetMethodWrap(Type type, string methodName)
  {
    if (!this.methodsCache.ContainsKey(type))
      this.methodsCache[type] = new Dictionary<string, lua_CSFunction>();
    Dictionary<string, lua_CSFunction> dictionary = this.methodsCache[type];
    if (!dictionary.ContainsKey(methodName))
    {
      MemberInfo[] member = type.GetMember(methodName, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
      if (member == null || member.Length == 0 || member[0].MemberType != MemberTypes.Method)
        return (lua_CSFunction) null;
      dictionary[methodName] = new lua_CSFunction(this._GenMethodWrap(type, methodName, (IEnumerable<MemberInfo>) member).Call);
    }
    return dictionary[methodName];
  }

  public lua_CSFunction GetMethodWrapInCache(Type type, string methodName)
  {
    if (!this.methodsCache.ContainsKey(type))
      this.methodsCache[type] = new Dictionary<string, lua_CSFunction>();
    Dictionary<string, lua_CSFunction> dictionary = this.methodsCache[type];
    return !dictionary.ContainsKey(methodName) ? (lua_CSFunction) null : dictionary[methodName];
  }

  public lua_CSFunction GetDelegateWrap(Type type)
  {
    if (!typeof (Delegate).IsAssignableFrom(type))
      return (lua_CSFunction) null;
    if (!this.delegateCache.ContainsKey(type))
      this.delegateCache[type] = new lua_CSFunction(this._GenMethodWrap(type, type.ToString(), (IEnumerable<MemberInfo>) new MethodBase[1]
      {
        (MethodBase) type.GetMethod("Invoke")
      }).Call);
    return this.delegateCache[type];
  }

  public lua_CSFunction GetEventWrap(Type type, string eventName)
  {
    if (!this.methodsCache.ContainsKey(type))
      this.methodsCache[type] = new Dictionary<string, lua_CSFunction>();
    Dictionary<string, lua_CSFunction> dictionary = this.methodsCache[type];
    if (!dictionary.ContainsKey(eventName))
    {
      EventInfo eventInfo = type.GetEvent(eventName, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
      if (eventInfo == (EventInfo) null)
        throw new Exception($"{type.Name} has no event named: {eventName}");
      int start_idx = 0;
      MethodInfo add = eventInfo.GetAddMethod(true);
      MethodInfo remove = eventInfo.GetRemoveMethod(true);
      if (add == (MethodInfo) null && remove == (MethodInfo) null)
        throw new Exception($"{type.Name}'s {eventName} has either add nor remove");
      bool is_static = add != (MethodInfo) null ? add.IsStatic : remove.IsStatic;
      if (!is_static)
        start_idx = 1;
      dictionary[eventName] = (lua_CSFunction) (L =>
      {
        object obj = (object) null;
        if (!is_static)
        {
          obj = this.translator.GetObject(L, 1, type);
          if (obj == null)
            return XLua.LuaDLL.Lua.luaL_error(L, "invalid #1, needed:" + type?.ToString());
        }
        try
        {
          object delegateBridge = this.translator.CreateDelegateBridge(L, eventInfo.EventHandlerType, start_idx + 2);
          if (delegateBridge == null)
            return XLua.LuaDLL.Lua.luaL_error(L, $"invalid #{(start_idx + 2).ToString()}, needed:{eventInfo.EventHandlerType?.ToString()}");
          switch (XLua.LuaDLL.Lua.lua_tostring(L, start_idx + 1))
          {
            case "+":
              if (add == (MethodInfo) null)
                return XLua.LuaDLL.Lua.luaL_error(L, "no add for event " + eventName);
              add.Invoke(obj, new object[1]
              {
                delegateBridge
              });
              break;
            case "-":
              if (remove == (MethodInfo) null)
                return XLua.LuaDLL.Lua.luaL_error(L, "no remove for event " + eventName);
              remove.Invoke(obj, new object[1]
              {
                delegateBridge
              });
              break;
            default:
              return XLua.LuaDLL.Lua.luaL_error(L, $"invalid #{(start_idx + 1).ToString()}, needed: '+' or '-'{eventInfo.EventHandlerType?.ToString()}");
          }
        }
        catch (Exception ex)
        {
          return XLua.LuaDLL.Lua.luaL_error(L, $"c# exception:{ex?.ToString()},stack:{ex.StackTrace}");
        }
        return 0;
      });
    }
    return dictionary[eventName];
  }

  public MethodWrap _GenMethodWrap(
    Type type,
    string methodName,
    IEnumerable<MemberInfo> methodBases,
    bool forceCheck = false)
  {
    List<OverloadMethodWrap> overloads = new List<OverloadMethodWrap>();
    foreach (MemberInfo methodBase in methodBases)
    {
      MethodBase method = methodBase as MethodBase;
      if (!(method == (MethodBase) null) && !method.IsGenericMethodDefinition)
      {
        OverloadMethodWrap overloadMethodWrap = new OverloadMethodWrap(this.translator, type, method);
        overloadMethodWrap.Init(this.objCheckers, this.objCasters);
        overloads.Add(overloadMethodWrap);
      }
    }
    return new MethodWrap(methodName, overloads, forceCheck);
  }

  private static bool tryMakeGenericMethod(ref MethodBase method)
  {
    try
    {
      if ((object) (method as MethodInfo) == null || !Utils.IsSupportedMethod(method as MethodInfo))
        return false;
      Type[] genericArguments = method.GetGenericArguments();
      Type[] typeArray = new Type[genericArguments.Length];
      for (int index = 0; index < genericArguments.Length; ++index)
      {
        Type[] parameterConstraints = genericArguments[index].GetGenericParameterConstraints();
        typeArray[index] = parameterConstraints[0];
      }
      method = (MethodBase) ((MethodInfo) method).MakeGenericMethod(typeArray);
      return true;
    }
    catch (Exception ex)
    {
      return false;
    }
  }
}
