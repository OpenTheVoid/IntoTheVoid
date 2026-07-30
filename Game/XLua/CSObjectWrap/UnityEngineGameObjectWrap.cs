// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineGameObjectWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineGameObjectWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (GameObject);
    Utils.BeginObjectRegister(type, L, translator, 0, 25, 9, 3);
    Utils.RegisterFunc(L, -3, "GetComponent", new lua_CSFunction(UnityEngineGameObjectWrap._m_GetComponent));
    Utils.RegisterFunc(L, -3, "GetComponentInChildren", new lua_CSFunction(UnityEngineGameObjectWrap._m_GetComponentInChildren));
    Utils.RegisterFunc(L, -3, "GetComponentInParent", new lua_CSFunction(UnityEngineGameObjectWrap._m_GetComponentInParent));
    Utils.RegisterFunc(L, -3, "GetComponents", new lua_CSFunction(UnityEngineGameObjectWrap._m_GetComponents));
    Utils.RegisterFunc(L, -3, "GetComponentsInChildren", new lua_CSFunction(UnityEngineGameObjectWrap._m_GetComponentsInChildren));
    Utils.RegisterFunc(L, -3, "GetComponentsInParent", new lua_CSFunction(UnityEngineGameObjectWrap._m_GetComponentsInParent));
    Utils.RegisterFunc(L, -3, "TryGetComponent", new lua_CSFunction(UnityEngineGameObjectWrap._m_TryGetComponent));
    Utils.RegisterFunc(L, -3, "SendMessageUpwards", new lua_CSFunction(UnityEngineGameObjectWrap._m_SendMessageUpwards));
    Utils.RegisterFunc(L, -3, "SendMessage", new lua_CSFunction(UnityEngineGameObjectWrap._m_SendMessage));
    Utils.RegisterFunc(L, -3, "BroadcastMessage", new lua_CSFunction(UnityEngineGameObjectWrap._m_BroadcastMessage));
    Utils.RegisterFunc(L, -3, "AddComponent", new lua_CSFunction(UnityEngineGameObjectWrap._m_AddComponent));
    Utils.RegisterFunc(L, -3, "SetActive", new lua_CSFunction(UnityEngineGameObjectWrap._m_SetActive));
    Utils.RegisterFunc(L, -3, "CompareTag", new lua_CSFunction(UnityEngineGameObjectWrap._m_CompareTag));
    Utils.RegisterFunc(L, -3, "SetLayer", new lua_CSFunction(UnityEngineGameObjectWrap._m_SetLayer));
    Utils.RegisterFunc(L, -3, "SetObjScale", new lua_CSFunction(UnityEngineGameObjectWrap._m_SetObjScale));
    Utils.RegisterFunc(L, -3, "ObjIsActive", new lua_CSFunction(UnityEngineGameObjectWrap._m_ObjIsActive));
    Utils.RegisterFunc(L, -3, "LuaInstantiate", new lua_CSFunction(UnityEngineGameObjectWrap._m_LuaInstantiate));
    Utils.RegisterFunc(L, -3, "CustomActive", new lua_CSFunction(UnityEngineGameObjectWrap._m_CustomActive));
    Utils.RegisterFunc(L, -3, "UIScaleActive", new lua_CSFunction(UnityEngineGameObjectWrap._m_UIScaleActive));
    Utils.RegisterFunc(L, -3, "UICustomActiveWithCache", new lua_CSFunction(UnityEngineGameObjectWrap._m_UICustomActiveWithCache));
    Utils.RegisterFunc(L, -3, "UICustomActive", new lua_CSFunction(UnityEngineGameObjectWrap._m_UICustomActive));
    Utils.RegisterFunc(L, -3, "UIActiveByCg", new lua_CSFunction(UnityEngineGameObjectWrap._m_UIActiveByCg));
    Utils.RegisterFunc(L, -3, "GetWheelPoseController", new lua_CSFunction(UnityEngineGameObjectWrap._m_GetWheelPoseController));
    Utils.RegisterFunc(L, -3, "GetStrComponent", new lua_CSFunction(UnityEngineGameObjectWrap._m_GetStrComponent));
    Utils.RegisterFunc(L, -3, "GetOrAddComponent", new lua_CSFunction(UnityEngineGameObjectWrap._m_GetOrAddComponent));
    Utils.RegisterFunc(L, -2, "transform", new lua_CSFunction(UnityEngineGameObjectWrap._g_get_transform));
    Utils.RegisterFunc(L, -2, "layer", new lua_CSFunction(UnityEngineGameObjectWrap._g_get_layer));
    Utils.RegisterFunc(L, -2, "activeSelf", new lua_CSFunction(UnityEngineGameObjectWrap._g_get_activeSelf));
    Utils.RegisterFunc(L, -2, "activeInHierarchy", new lua_CSFunction(UnityEngineGameObjectWrap._g_get_activeInHierarchy));
    Utils.RegisterFunc(L, -2, "isStatic", new lua_CSFunction(UnityEngineGameObjectWrap._g_get_isStatic));
    Utils.RegisterFunc(L, -2, "tag", new lua_CSFunction(UnityEngineGameObjectWrap._g_get_tag));
    Utils.RegisterFunc(L, -2, "scene", new lua_CSFunction(UnityEngineGameObjectWrap._g_get_scene));
    Utils.RegisterFunc(L, -2, "sceneCullingMask", new lua_CSFunction(UnityEngineGameObjectWrap._g_get_sceneCullingMask));
    Utils.RegisterFunc(L, -2, "gameObject", new lua_CSFunction(UnityEngineGameObjectWrap._g_get_gameObject));
    Utils.RegisterFunc(L, -1, "layer", new lua_CSFunction(UnityEngineGameObjectWrap._s_set_layer));
    Utils.RegisterFunc(L, -1, "isStatic", new lua_CSFunction(UnityEngineGameObjectWrap._s_set_isStatic));
    Utils.RegisterFunc(L, -1, "tag", new lua_CSFunction(UnityEngineGameObjectWrap._s_set_tag));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineGameObjectWrap.__CreateInstance), 6, 0, 0);
    Utils.RegisterFunc(L, -4, "CreatePrimitive", new lua_CSFunction(UnityEngineGameObjectWrap._m_CreatePrimitive_xlua_st_));
    Utils.RegisterFunc(L, -4, "FindWithTag", new lua_CSFunction(UnityEngineGameObjectWrap._m_FindWithTag_xlua_st_));
    Utils.RegisterFunc(L, -4, "FindGameObjectWithTag", new lua_CSFunction(UnityEngineGameObjectWrap._m_FindGameObjectWithTag_xlua_st_));
    Utils.RegisterFunc(L, -4, "FindGameObjectsWithTag", new lua_CSFunction(UnityEngineGameObjectWrap._m_FindGameObjectsWithTag_xlua_st_));
    Utils.RegisterFunc(L, -4, "Find", new lua_CSFunction(UnityEngineGameObjectWrap._m_Find_xlua_st_));
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        GameObject o = new GameObject(XLua.LuaDLL.Lua.lua_tostring(L, 2));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        GameObject o = new GameObject();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) >= 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_11;
        }
        if (LuaTypes.LUA_TNONE != XLua.LuaDLL.Lua.lua_type(L, 3))
        {
          if (!objectTranslator.Assignable<System.Type>(L, 3))
            goto label_11;
        }
        GameObject o = new GameObject(XLua.LuaDLL.Lua.lua_tostring(L, 2), objectTranslator.GetParams<System.Type>(L, 3));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_11:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.GameObject constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CreatePrimitive_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      PrimitiveType v;
      objectTranslator.Get<PrimitiveType>(L, 1, out v);
      GameObject primitive = GameObject.CreatePrimitive(v);
      objectTranslator.Push(L, (object) primitive);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetComponent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameObject csObj = (GameObject) objectTranslator.FastGetCSObj(L, 1);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.GameObject.GetComponent!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetComponentInChildren(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameObject csObj = (GameObject) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<System.Type>(L, 2))
      {
        System.Type type = (System.Type) objectTranslator.GetObject(L, 2, typeof (System.Type));
        Component componentInChildren = csObj.GetComponentInChildren(type);
        objectTranslator.Push(L, (object) componentInChildren);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<System.Type>(L, 2))
        {
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            System.Type type = (System.Type) objectTranslator.GetObject(L, 2, typeof (System.Type));
            bool includeInactive = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
            Component componentInChildren = csObj.GetComponentInChildren(type, includeInactive);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.GameObject.GetComponentInChildren!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetComponentInParent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameObject csObj = (GameObject) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<System.Type>(L, 2))
      {
        System.Type type = (System.Type) objectTranslator.GetObject(L, 2, typeof (System.Type));
        Component componentInParent = csObj.GetComponentInParent(type);
        objectTranslator.Push(L, (object) componentInParent);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<System.Type>(L, 2))
        {
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            System.Type type = (System.Type) objectTranslator.GetObject(L, 2, typeof (System.Type));
            bool includeInactive = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
            Component componentInParent = csObj.GetComponentInParent(type, includeInactive);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.GameObject.GetComponentInParent!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetComponents(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameObject csObj = (GameObject) objectTranslator.FastGetCSObj(L, 1);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.GameObject.GetComponents!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetComponentsInChildren(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameObject csObj = (GameObject) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<System.Type>(L, 2))
      {
        System.Type type = (System.Type) objectTranslator.GetObject(L, 2, typeof (System.Type));
        Component[] componentsInChildren = csObj.GetComponentsInChildren(type);
        objectTranslator.Push(L, (object) componentsInChildren);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<System.Type>(L, 2))
        {
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            System.Type type = (System.Type) objectTranslator.GetObject(L, 2, typeof (System.Type));
            bool includeInactive = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
            Component[] componentsInChildren = csObj.GetComponentsInChildren(type, includeInactive);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.GameObject.GetComponentsInChildren!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetComponentsInParent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameObject csObj = (GameObject) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<System.Type>(L, 2))
      {
        System.Type type = (System.Type) objectTranslator.GetObject(L, 2, typeof (System.Type));
        Component[] componentsInParent = csObj.GetComponentsInParent(type);
        objectTranslator.Push(L, (object) componentsInParent);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<System.Type>(L, 2))
        {
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            System.Type type = (System.Type) objectTranslator.GetObject(L, 2, typeof (System.Type));
            bool includeInactive = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
            Component[] componentsInParent = csObj.GetComponentsInParent(type, includeInactive);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.GameObject.GetComponentsInParent!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TryGetComponent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Component component1;
      bool component2 = ((GameObject) objectTranslator.FastGetCSObj(L, 1)).TryGetComponent((System.Type) objectTranslator.GetObject(L, 2, typeof (System.Type)), out component1);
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
  private static int _m_FindWithTag_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameObject withTag = GameObject.FindWithTag(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      IntPtr L1 = L;
      GameObject o = withTag;
      objectTranslator.Push(L1, (object) o);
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
      GameObject csObj = (GameObject) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string methodName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        csObj.SendMessageUpwards(methodName);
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
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 3))
      {
        string methodName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        object obj = objectTranslator.GetObject(L, 3, typeof (object));
        csObj.SendMessageUpwards(methodName, obj);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.GameObject.SendMessageUpwards!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SendMessage(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameObject csObj = (GameObject) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string methodName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        csObj.SendMessage(methodName);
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
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 3))
      {
        string methodName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        object obj = objectTranslator.GetObject(L, 3, typeof (object));
        csObj.SendMessage(methodName, obj);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.GameObject.SendMessage!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BroadcastMessage(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameObject csObj = (GameObject) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string methodName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        csObj.BroadcastMessage(methodName);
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
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 3))
      {
        string methodName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        object parameter = objectTranslator.GetObject(L, 3, typeof (object));
        csObj.BroadcastMessage(methodName, parameter);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.GameObject.BroadcastMessage!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddComponent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Component o = ((GameObject) objectTranslator.FastGetCSObj(L, 1)).AddComponent((System.Type) objectTranslator.GetObject(L, 2, typeof (System.Type)));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetActive(IntPtr L)
  {
    try
    {
      ((GameObject) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetActive(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CompareTag(IntPtr L)
  {
    try
    {
      bool stackPos = ((GameObject) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CompareTag(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindGameObjectWithTag_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameObject gameObjectWithTag = GameObject.FindGameObjectWithTag(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      IntPtr L1 = L;
      GameObject o = gameObjectWithTag;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindGameObjectsWithTag_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameObject[] gameObjectsWithTag = GameObject.FindGameObjectsWithTag(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      IntPtr L1 = L;
      GameObject[] o = gameObjectsWithTag;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Find_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameObject gameObject = GameObject.Find(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      IntPtr L1 = L;
      GameObject o = gameObject;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLayer(IntPtr L)
  {
    try
    {
      ((GameObject) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetLayer(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetObjScale(IntPtr L)
  {
    try
    {
      GameObject csObj = (GameObject) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      double x = (double) num1;
      double y = (double) num2;
      double z = (double) num3;
      csObj.SetObjScale((float) x, (float) y, (float) z);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ObjIsActive(IntPtr L)
  {
    try
    {
      bool stackPos = ((GameObject) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ObjIsActive();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaInstantiate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameObject csObj = (GameObject) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<GameObject>(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        GameObject parent = (GameObject) objectTranslator.GetObject(L, 2, typeof (GameObject));
        bool isActive = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        GameObject o = csObj.LuaInstantiate(parent, isActive);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<GameObject>(L, 2))
      {
        GameObject parent = (GameObject) objectTranslator.GetObject(L, 2, typeof (GameObject));
        GameObject o = csObj.LuaInstantiate(parent);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 1)
      {
        GameObject o = csObj.LuaInstantiate();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.GameObject.LuaInstantiate!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CustomActive(IntPtr L)
  {
    try
    {
      ((GameObject) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CustomActive(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UIScaleActive(IntPtr L)
  {
    try
    {
      ((GameObject) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UIScaleActive(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UICustomActiveWithCache(IntPtr L)
  {
    try
    {
      ((GameObject) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UICustomActiveWithCache(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UICustomActive(IntPtr L)
  {
    try
    {
      ((GameObject) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UICustomActive(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UIActiveByCg(IntPtr L)
  {
    try
    {
      ((GameObject) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UIActiveByCg(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetWheelPoseController(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WheelPoseController wheelPoseController = ((GameObject) objectTranslator.FastGetCSObj(L, 1)).GetWheelPoseController();
      objectTranslator.Push(L, (object) wheelPoseController);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetStrComponent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Component strComponent = ((GameObject) objectTranslator.FastGetCSObj(L, 1)).GetStrComponent(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) strComponent);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetOrAddComponent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Component orAddComponent = ((GameObject) objectTranslator.FastGetCSObj(L, 1)).GetOrAddComponent(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) orAddComponent);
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
      GameObject csObj = (GameObject) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.transform);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_layer(IntPtr L)
  {
    try
    {
      GameObject csObj = (GameObject) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.layer);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_activeSelf(IntPtr L)
  {
    try
    {
      GameObject csObj = (GameObject) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.activeSelf);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_activeInHierarchy(IntPtr L)
  {
    try
    {
      GameObject csObj = (GameObject) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.activeInHierarchy);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isStatic(IntPtr L)
  {
    try
    {
      GameObject csObj = (GameObject) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isStatic);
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
      GameObject csObj = (GameObject) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.tag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_scene(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameObject csObj = (GameObject) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.scene);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_sceneCullingMask(IntPtr L)
  {
    try
    {
      GameObject csObj = (GameObject) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushuint64(L, csObj.sceneCullingMask);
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
      GameObject csObj = (GameObject) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.gameObject);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_layer(IntPtr L)
  {
    try
    {
      ((GameObject) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).layer = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_isStatic(IntPtr L)
  {
    try
    {
      ((GameObject) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isStatic = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_tag(IntPtr L)
  {
    try
    {
      ((GameObject) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).tag = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
