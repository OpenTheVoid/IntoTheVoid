// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineResourcesWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineResourcesWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Resources);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineResourcesWrap.__CreateInstance), 10, 0, 0);
    Utils.RegisterFunc(L, -4, "FindObjectsOfTypeAll", new lua_CSFunction(UnityEngineResourcesWrap._m_FindObjectsOfTypeAll_xlua_st_));
    Utils.RegisterFunc(L, -4, "Load", new lua_CSFunction(UnityEngineResourcesWrap._m_Load_xlua_st_));
    Utils.RegisterFunc(L, -4, "LoadAsync", new lua_CSFunction(UnityEngineResourcesWrap._m_LoadAsync_xlua_st_));
    Utils.RegisterFunc(L, -4, "LoadAll", new lua_CSFunction(UnityEngineResourcesWrap._m_LoadAll_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetBuiltinResource", new lua_CSFunction(UnityEngineResourcesWrap._m_GetBuiltinResource_xlua_st_));
    Utils.RegisterFunc(L, -4, "UnloadAsset", new lua_CSFunction(UnityEngineResourcesWrap._m_UnloadAsset_xlua_st_));
    Utils.RegisterFunc(L, -4, "UnloadUnusedAssets", new lua_CSFunction(UnityEngineResourcesWrap._m_UnloadUnusedAssets_xlua_st_));
    Utils.RegisterFunc(L, -4, "InstanceIDToObject", new lua_CSFunction(UnityEngineResourcesWrap._m_InstanceIDToObject_xlua_st_));
    Utils.RegisterFunc(L, -4, "InstanceIDToObjectList", new lua_CSFunction(UnityEngineResourcesWrap._m_InstanceIDToObjectList_xlua_st_));
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        Resources o = new Resources();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Resources constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindObjectsOfTypeAll_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UnityEngine.Object[] objectsOfTypeAll = Resources.FindObjectsOfTypeAll((System.Type) objectTranslator.GetObject(L, 1, typeof (System.Type)));
      objectTranslator.Push(L, (object) objectsOfTypeAll);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Load_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        UnityEngine.Object o = Resources.Load(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_8;
        }
        if (objectTranslator.Assignable<System.Type>(L, 2))
        {
          UnityEngine.Object o = Resources.Load(XLua.LuaDLL.Lua.lua_tostring(L, 1), (System.Type) objectTranslator.GetObject(L, 2, typeof (System.Type)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_8:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Resources.Load!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LoadAsync_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        ResourceRequest o = Resources.LoadAsync(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_8;
        }
        if (objectTranslator.Assignable<System.Type>(L, 2))
        {
          ResourceRequest o = Resources.LoadAsync(XLua.LuaDLL.Lua.lua_tostring(L, 1), (System.Type) objectTranslator.GetObject(L, 2, typeof (System.Type)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_8:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Resources.LoadAsync!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LoadAll_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        UnityEngine.Object[] o = Resources.LoadAll(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_8;
        }
        if (objectTranslator.Assignable<System.Type>(L, 2))
        {
          UnityEngine.Object[] o = Resources.LoadAll(XLua.LuaDLL.Lua.lua_tostring(L, 1), (System.Type) objectTranslator.GetObject(L, 2, typeof (System.Type)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_8:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Resources.LoadAll!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetBuiltinResource_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UnityEngine.Object builtinResource = Resources.GetBuiltinResource((System.Type) objectTranslator.GetObject(L, 1, typeof (System.Type)), XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) builtinResource);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UnloadAsset_xlua_st_(IntPtr L)
  {
    try
    {
      Resources.UnloadAsset((UnityEngine.Object) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (UnityEngine.Object)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UnloadUnusedAssets_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AsyncOperation asyncOperation = Resources.UnloadUnusedAssets();
      IntPtr L1 = L;
      AsyncOperation o = asyncOperation;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InstanceIDToObject_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UnityEngine.Object @object = Resources.InstanceIDToObject(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      IntPtr L1 = L;
      UnityEngine.Object o = @object;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InstanceIDToObjectList_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      NativeArray<int> v;
      objectTranslator.Get<NativeArray<int>>(L, 1, out v);
      List<UnityEngine.Object> objects = (List<UnityEngine.Object>) objectTranslator.GetObject(L, 2, typeof (List<UnityEngine.Object>));
      Resources.InstanceIDToObjectList(v, objects);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
