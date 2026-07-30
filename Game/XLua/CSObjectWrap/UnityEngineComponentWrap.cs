// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineComponentWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineComponentWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Component);
    XLua.Utils.BeginObjectRegister(type, L, translator, 0, 24, 3, 1);
    XLua.Utils.RegisterFunc(L, -3, "GetComponent", new lua_CSFunction(UnityEngineComponentWrap._m_GetComponent));
    XLua.Utils.RegisterFunc(L, -3, "TryGetComponent", new lua_CSFunction(UnityEngineComponentWrap._m_TryGetComponent));
    XLua.Utils.RegisterFunc(L, -3, "GetComponentInChildren", new lua_CSFunction(UnityEngineComponentWrap._m_GetComponentInChildren));
    XLua.Utils.RegisterFunc(L, -3, "GetComponentsInChildren", new lua_CSFunction(UnityEngineComponentWrap._m_GetComponentsInChildren));
    XLua.Utils.RegisterFunc(L, -3, "GetComponentInParent", new lua_CSFunction(UnityEngineComponentWrap._m_GetComponentInParent));
    XLua.Utils.RegisterFunc(L, -3, "GetComponentsInParent", new lua_CSFunction(UnityEngineComponentWrap._m_GetComponentsInParent));
    XLua.Utils.RegisterFunc(L, -3, "GetComponents", new lua_CSFunction(UnityEngineComponentWrap._m_GetComponents));
    XLua.Utils.RegisterFunc(L, -3, "CompareTag", new lua_CSFunction(UnityEngineComponentWrap._m_CompareTag));
    XLua.Utils.RegisterFunc(L, -3, "SendMessageUpwards", new lua_CSFunction(UnityEngineComponentWrap._m_SendMessageUpwards));
    XLua.Utils.RegisterFunc(L, -3, "SendMessage", new lua_CSFunction(UnityEngineComponentWrap._m_SendMessage));
    XLua.Utils.RegisterFunc(L, -3, "BroadcastMessage", new lua_CSFunction(UnityEngineComponentWrap._m_BroadcastMessage));
    XLua.Utils.RegisterFunc(L, -3, "GetStrComponent", new lua_CSFunction(UnityEngineComponentWrap._m_GetStrComponent));
    XLua.Utils.RegisterFunc(L, -3, "DOComplete", new lua_CSFunction(UnityEngineComponentWrap._m_DOComplete));
    XLua.Utils.RegisterFunc(L, -3, "DOKill", new lua_CSFunction(UnityEngineComponentWrap._m_DOKill));
    XLua.Utils.RegisterFunc(L, -3, "DOFlip", new lua_CSFunction(UnityEngineComponentWrap._m_DOFlip));
    XLua.Utils.RegisterFunc(L, -3, "DOGoto", new lua_CSFunction(UnityEngineComponentWrap._m_DOGoto));
    XLua.Utils.RegisterFunc(L, -3, "DOPause", new lua_CSFunction(UnityEngineComponentWrap._m_DOPause));
    XLua.Utils.RegisterFunc(L, -3, "DOPlay", new lua_CSFunction(UnityEngineComponentWrap._m_DOPlay));
    XLua.Utils.RegisterFunc(L, -3, "DOPlayBackwards", new lua_CSFunction(UnityEngineComponentWrap._m_DOPlayBackwards));
    XLua.Utils.RegisterFunc(L, -3, "DOPlayForward", new lua_CSFunction(UnityEngineComponentWrap._m_DOPlayForward));
    XLua.Utils.RegisterFunc(L, -3, "DORestart", new lua_CSFunction(UnityEngineComponentWrap._m_DORestart));
    XLua.Utils.RegisterFunc(L, -3, "DORewind", new lua_CSFunction(UnityEngineComponentWrap._m_DORewind));
    XLua.Utils.RegisterFunc(L, -3, "DOSmoothRewind", new lua_CSFunction(UnityEngineComponentWrap._m_DOSmoothRewind));
    XLua.Utils.RegisterFunc(L, -3, "DOTogglePause", new lua_CSFunction(UnityEngineComponentWrap._m_DOTogglePause));
    XLua.Utils.RegisterFunc(L, -2, "transform", new lua_CSFunction(UnityEngineComponentWrap._g_get_transform));
    XLua.Utils.RegisterFunc(L, -2, "gameObject", new lua_CSFunction(UnityEngineComponentWrap._g_get_gameObject));
    XLua.Utils.RegisterFunc(L, -2, "tag", new lua_CSFunction(UnityEngineComponentWrap._g_get_tag));
    XLua.Utils.RegisterFunc(L, -1, "tag", new lua_CSFunction(UnityEngineComponentWrap._s_set_tag));
    XLua.Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineComponentWrap.__CreateInstance), 1, 0, 0);
    XLua.Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        Component o = new Component();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Component constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetComponent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Component csObj = (Component) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<System.Type>(L, 2))
      {
        System.Type type = (System.Type) objectTranslator.GetObject(L, 2, typeof (System.Type));
        Component component = csObj.GetComponent(type);
        objectTranslator.Push(L, (object) component);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string type = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Component component = csObj.GetComponent(type);
        objectTranslator.Push(L, (object) component);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Component.GetComponent!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TryGetComponent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Component component1;
      bool component2 = ((Component) objectTranslator.FastGetCSObj(L, 1)).TryGetComponent((System.Type) objectTranslator.GetObject(L, 2, typeof (System.Type)), out component1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, component2);
      objectTranslator.Push(L, (object) component1);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetComponentInChildren(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Component csObj = (Component) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<System.Type>(L, 2))
      {
        System.Type t = (System.Type) objectTranslator.GetObject(L, 2, typeof (System.Type));
        Component componentInChildren = csObj.GetComponentInChildren(t);
        objectTranslator.Push(L, (object) componentInChildren);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<System.Type>(L, 2))
        {
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            System.Type t = (System.Type) objectTranslator.GetObject(L, 2, typeof (System.Type));
            bool includeInactive = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
            Component componentInChildren = csObj.GetComponentInChildren(t, includeInactive);
            objectTranslator.Push(L, (object) componentInChildren);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Component.GetComponentInChildren!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetComponentsInChildren(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Component csObj = (Component) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<System.Type>(L, 2))
      {
        System.Type t = (System.Type) objectTranslator.GetObject(L, 2, typeof (System.Type));
        Component[] componentsInChildren = csObj.GetComponentsInChildren(t);
        objectTranslator.Push(L, (object) componentsInChildren);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<System.Type>(L, 2))
        {
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            System.Type t = (System.Type) objectTranslator.GetObject(L, 2, typeof (System.Type));
            bool includeInactive = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
            Component[] componentsInChildren = csObj.GetComponentsInChildren(t, includeInactive);
            objectTranslator.Push(L, (object) componentsInChildren);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Component.GetComponentsInChildren!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetComponentInParent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Component csObj = (Component) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<System.Type>(L, 2))
      {
        System.Type t = (System.Type) objectTranslator.GetObject(L, 2, typeof (System.Type));
        Component componentInParent = csObj.GetComponentInParent(t);
        objectTranslator.Push(L, (object) componentInParent);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<System.Type>(L, 2))
        {
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            System.Type t = (System.Type) objectTranslator.GetObject(L, 2, typeof (System.Type));
            bool includeInactive = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
            Component componentInParent = csObj.GetComponentInParent(t, includeInactive);
            objectTranslator.Push(L, (object) componentInParent);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Component.GetComponentInParent!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetComponentsInParent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Component csObj = (Component) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<System.Type>(L, 2))
      {
        System.Type t = (System.Type) objectTranslator.GetObject(L, 2, typeof (System.Type));
        Component[] componentsInParent = csObj.GetComponentsInParent(t);
        objectTranslator.Push(L, (object) componentsInParent);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<System.Type>(L, 2))
        {
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            System.Type t = (System.Type) objectTranslator.GetObject(L, 2, typeof (System.Type));
            bool includeInactive = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
            Component[] componentsInParent = csObj.GetComponentsInParent(t, includeInactive);
            objectTranslator.Push(L, (object) componentsInParent);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Component.GetComponentsInParent!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetComponents(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Component csObj = (Component) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<System.Type>(L, 2))
      {
        System.Type type = (System.Type) objectTranslator.GetObject(L, 2, typeof (System.Type));
        Component[] components = csObj.GetComponents(type);
        objectTranslator.Push(L, (object) components);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<System.Type>(L, 2))
        {
          if (objectTranslator.Assignable<List<Component>>(L, 3))
          {
            System.Type type = (System.Type) objectTranslator.GetObject(L, 2, typeof (System.Type));
            List<Component> results = (List<Component>) objectTranslator.GetObject(L, 3, typeof (List<Component>));
            csObj.GetComponents(type, results);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Component.GetComponents!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CompareTag(IntPtr L)
  {
    try
    {
      bool stackPos = ((Component) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CompareTag(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SendMessageUpwards(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Component csObj = (Component) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string methodName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        csObj.SendMessageUpwards(methodName);
        return 0;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 3))
      {
        string methodName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        object obj = objectTranslator.GetObject(L, 3, typeof (object));
        csObj.SendMessageUpwards(methodName, obj);
        return 0;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<SendMessageOptions>(L, 3))
      {
        string methodName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        SendMessageOptions v;
        objectTranslator.Get<SendMessageOptions>(L, 3, out v);
        csObj.SendMessageUpwards(methodName, v);
        return 0;
      }
      if (num == 4)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_13;
        }
        if (objectTranslator.Assignable<object>(L, 3))
        {
          if (objectTranslator.Assignable<SendMessageOptions>(L, 4))
          {
            string methodName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
            object obj = objectTranslator.GetObject(L, 3, typeof (object));
            SendMessageOptions v;
            objectTranslator.Get<SendMessageOptions>(L, 4, out v);
            csObj.SendMessageUpwards(methodName, obj, v);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_13:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Component.SendMessageUpwards!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SendMessage(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Component csObj = (Component) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string methodName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        csObj.SendMessage(methodName);
        return 0;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 3))
      {
        string methodName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        object obj = objectTranslator.GetObject(L, 3, typeof (object));
        csObj.SendMessage(methodName, obj);
        return 0;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<SendMessageOptions>(L, 3))
      {
        string methodName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        SendMessageOptions v;
        objectTranslator.Get<SendMessageOptions>(L, 3, out v);
        csObj.SendMessage(methodName, v);
        return 0;
      }
      if (num == 4)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_13;
        }
        if (objectTranslator.Assignable<object>(L, 3))
        {
          if (objectTranslator.Assignable<SendMessageOptions>(L, 4))
          {
            string methodName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
            object obj = objectTranslator.GetObject(L, 3, typeof (object));
            SendMessageOptions v;
            objectTranslator.Get<SendMessageOptions>(L, 4, out v);
            csObj.SendMessage(methodName, obj, v);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_13:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Component.SendMessage!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BroadcastMessage(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Component csObj = (Component) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string methodName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        csObj.BroadcastMessage(methodName);
        return 0;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 3))
      {
        string methodName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        object parameter = objectTranslator.GetObject(L, 3, typeof (object));
        csObj.BroadcastMessage(methodName, parameter);
        return 0;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<SendMessageOptions>(L, 3))
      {
        string methodName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        SendMessageOptions v;
        objectTranslator.Get<SendMessageOptions>(L, 3, out v);
        csObj.BroadcastMessage(methodName, v);
        return 0;
      }
      if (num == 4)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_13;
        }
        if (objectTranslator.Assignable<object>(L, 3))
        {
          if (objectTranslator.Assignable<SendMessageOptions>(L, 4))
          {
            string methodName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
            object parameter = objectTranslator.GetObject(L, 3, typeof (object));
            SendMessageOptions v;
            objectTranslator.Get<SendMessageOptions>(L, 4, out v);
            csObj.BroadcastMessage(methodName, parameter, v);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_13:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Component.BroadcastMessage!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetStrComponent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Component strComponent = ((Component) objectTranslator.FastGetCSObj(L, 1)).GetStrComponent(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) strComponent);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOComplete(IntPtr L)
  {
    try
    {
      Component csObj = (Component) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool withCallbacks = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        int num2 = ShortcutExtensions.DOComplete(csObj, withCallbacks);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 1)
      {
        int num3 = ShortcutExtensions.DOComplete(csObj);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Component.DOComplete!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOKill(IntPtr L)
  {
    try
    {
      Component csObj = (Component) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool complete = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        int num2 = ShortcutExtensions.DOKill(csObj, complete);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 1)
      {
        int num3 = ShortcutExtensions.DOKill(csObj);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Component.DOKill!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOFlip(IntPtr L)
  {
    try
    {
      int num = ShortcutExtensions.DOFlip((Component) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOGoto(IntPtr L)
  {
    try
    {
      Component csObj = (Component) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        float to = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        bool andPlay = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        int num2 = ShortcutExtensions.DOGoto(csObj, to, andPlay);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 2)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          float to = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
          int num3 = ShortcutExtensions.DOGoto(csObj, to);
          XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Component.DOGoto!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPause(IntPtr L)
  {
    try
    {
      int num = ShortcutExtensions.DOPause((Component) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPlay(IntPtr L)
  {
    try
    {
      int num = ShortcutExtensions.DOPlay((Component) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPlayBackwards(IntPtr L)
  {
    try
    {
      int num = ShortcutExtensions.DOPlayBackwards((Component) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPlayForward(IntPtr L)
  {
    try
    {
      int num = ShortcutExtensions.DOPlayForward((Component) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DORestart(IntPtr L)
  {
    try
    {
      Component csObj = (Component) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool includeDelay = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        int num2 = ShortcutExtensions.DORestart(csObj, includeDelay);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 1)
      {
        int num3 = ShortcutExtensions.DORestart(csObj);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Component.DORestart!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DORewind(IntPtr L)
  {
    try
    {
      Component csObj = (Component) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool includeDelay = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        int num2 = ShortcutExtensions.DORewind(csObj, includeDelay);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 1)
      {
        int num3 = ShortcutExtensions.DORewind(csObj);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Component.DORewind!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOSmoothRewind(IntPtr L)
  {
    try
    {
      int num = ShortcutExtensions.DOSmoothRewind((Component) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOTogglePause(IntPtr L)
  {
    try
    {
      int num = ShortcutExtensions.DOTogglePause((Component) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_transform(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Component csObj = (Component) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.transform);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_gameObject(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Component csObj = (Component) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.gameObject);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_tag(IntPtr L)
  {
    try
    {
      Component csObj = (Component) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.tag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_tag(IntPtr L)
  {
    try
    {
      ((Component) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).tag = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
