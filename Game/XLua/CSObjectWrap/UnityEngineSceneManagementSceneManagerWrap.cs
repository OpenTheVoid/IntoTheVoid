// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineSceneManagementSceneManagerWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineSceneManagementSceneManagerWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (SceneManager);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineSceneManagementSceneManagerWrap.__CreateInstance), 16 /*0x10*/, 2, 0);
    Utils.RegisterFunc(L, -4, "GetActiveScene", new lua_CSFunction(UnityEngineSceneManagementSceneManagerWrap._m_GetActiveScene_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetActiveScene", new lua_CSFunction(UnityEngineSceneManagementSceneManagerWrap._m_SetActiveScene_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSceneByPath", new lua_CSFunction(UnityEngineSceneManagementSceneManagerWrap._m_GetSceneByPath_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSceneByName", new lua_CSFunction(UnityEngineSceneManagementSceneManagerWrap._m_GetSceneByName_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSceneByBuildIndex", new lua_CSFunction(UnityEngineSceneManagementSceneManagerWrap._m_GetSceneByBuildIndex_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSceneAt", new lua_CSFunction(UnityEngineSceneManagementSceneManagerWrap._m_GetSceneAt_xlua_st_));
    Utils.RegisterFunc(L, -4, "CreateScene", new lua_CSFunction(UnityEngineSceneManagementSceneManagerWrap._m_CreateScene_xlua_st_));
    Utils.RegisterFunc(L, -4, "MergeScenes", new lua_CSFunction(UnityEngineSceneManagementSceneManagerWrap._m_MergeScenes_xlua_st_));
    Utils.RegisterFunc(L, -4, "MoveGameObjectToScene", new lua_CSFunction(UnityEngineSceneManagementSceneManagerWrap._m_MoveGameObjectToScene_xlua_st_));
    Utils.RegisterFunc(L, -4, "LoadScene", new lua_CSFunction(UnityEngineSceneManagementSceneManagerWrap._m_LoadScene_xlua_st_));
    Utils.RegisterFunc(L, -4, "LoadSceneAsync", new lua_CSFunction(UnityEngineSceneManagementSceneManagerWrap._m_LoadSceneAsync_xlua_st_));
    Utils.RegisterFunc(L, -4, "UnloadSceneAsync", new lua_CSFunction(UnityEngineSceneManagementSceneManagerWrap._m_UnloadSceneAsync_xlua_st_));
    Utils.RegisterFunc(L, -4, "sceneLoaded", new lua_CSFunction(UnityEngineSceneManagementSceneManagerWrap._e_sceneLoaded));
    Utils.RegisterFunc(L, -4, "sceneUnloaded", new lua_CSFunction(UnityEngineSceneManagementSceneManagerWrap._e_sceneUnloaded));
    Utils.RegisterFunc(L, -4, "activeSceneChanged", new lua_CSFunction(UnityEngineSceneManagementSceneManagerWrap._e_activeSceneChanged));
    Utils.RegisterFunc(L, -2, "sceneCount", new lua_CSFunction(UnityEngineSceneManagementSceneManagerWrap._g_get_sceneCount));
    Utils.RegisterFunc(L, -2, "sceneCountInBuildSettings", new lua_CSFunction(UnityEngineSceneManagementSceneManagerWrap._g_get_sceneCountInBuildSettings));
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
        SceneManager o = new SceneManager();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.SceneManagement.SceneManager constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetActiveScene_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Scene activeScene = SceneManager.GetActiveScene();
      IntPtr L1 = L;
      // ISSUE: variable of a boxed type
      var o = (ValueType) activeScene;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetActiveScene_xlua_st_(IntPtr L)
  {
    try
    {
      Scene v;
      ObjectTranslatorPool.Instance.Find(L).Get<Scene>(L, 1, out v);
      bool stackPos = SceneManager.SetActiveScene(v);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSceneByPath_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Scene sceneByPath = SceneManager.GetSceneByPath(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      IntPtr L1 = L;
      // ISSUE: variable of a boxed type
      var o = (ValueType) sceneByPath;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSceneByName_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Scene sceneByName = SceneManager.GetSceneByName(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      IntPtr L1 = L;
      // ISSUE: variable of a boxed type
      var o = (ValueType) sceneByName;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSceneByBuildIndex_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Scene sceneByBuildIndex = SceneManager.GetSceneByBuildIndex(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      IntPtr L1 = L;
      // ISSUE: variable of a boxed type
      var o = (ValueType) sceneByBuildIndex;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSceneAt_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Scene sceneAt = SceneManager.GetSceneAt(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      IntPtr L1 = L;
      // ISSUE: variable of a boxed type
      var o = (ValueType) sceneAt;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CreateScene_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        Scene scene = SceneManager.CreateScene(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        objectTranslator.Push(L, (object) scene);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_8;
        }
        if (objectTranslator.Assignable<CreateSceneParameters>(L, 2))
        {
          string sceneName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
          CreateSceneParameters v;
          objectTranslator.Get<CreateSceneParameters>(L, 2, out v);
          CreateSceneParameters parameters = v;
          Scene scene = SceneManager.CreateScene(sceneName, parameters);
          objectTranslator.Push(L, (object) scene);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_8:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.SceneManagement.SceneManager.CreateScene!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_MergeScenes_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Scene v1;
      objectTranslator.Get<Scene>(L, 1, out v1);
      Scene v2;
      objectTranslator.Get<Scene>(L, 2, out v2);
      SceneManager.MergeScenes(v1, v2);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_MoveGameObjectToScene_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameObject go = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
      Scene v;
      objectTranslator.Get<Scene>(L, 2, out v);
      SceneManager.MoveGameObjectToScene(go, v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LoadScene_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        SceneManager.LoadScene(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        return 0;
      }
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        SceneManager.LoadScene(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        return 0;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<LoadSceneMode>(L, 2))
      {
        int sceneBuildIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        LoadSceneMode v;
        objectTranslator.Get<LoadSceneMode>(L, 2, out v);
        int mode = (int) v;
        SceneManager.LoadScene(sceneBuildIndex, (LoadSceneMode) mode);
        return 0;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<LoadSceneParameters>(L, 2))
      {
        int sceneBuildIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        LoadSceneParameters v;
        objectTranslator.Get<LoadSceneParameters>(L, 2, out v);
        LoadSceneParameters parameters = v;
        Scene o = SceneManager.LoadScene(sceneBuildIndex, parameters);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<LoadSceneMode>(L, 2))
      {
        string sceneName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
        LoadSceneMode v;
        objectTranslator.Get<LoadSceneMode>(L, 2, out v);
        int mode = (int) v;
        SceneManager.LoadScene(sceneName, (LoadSceneMode) mode);
        return 0;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_16;
        }
        if (objectTranslator.Assignable<LoadSceneParameters>(L, 2))
        {
          string sceneName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
          LoadSceneParameters v;
          objectTranslator.Get<LoadSceneParameters>(L, 2, out v);
          LoadSceneParameters parameters = v;
          Scene o = SceneManager.LoadScene(sceneName, parameters);
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_16:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.SceneManagement.SceneManager.LoadScene!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LoadSceneAsync_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        AsyncOperation o = SceneManager.LoadSceneAsync(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        AsyncOperation o = SceneManager.LoadSceneAsync(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<LoadSceneMode>(L, 2))
      {
        int sceneBuildIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        LoadSceneMode v;
        objectTranslator.Get<LoadSceneMode>(L, 2, out v);
        int mode = (int) v;
        AsyncOperation o = SceneManager.LoadSceneAsync(sceneBuildIndex, (LoadSceneMode) mode);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<LoadSceneParameters>(L, 2))
      {
        int sceneBuildIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        LoadSceneParameters v;
        objectTranslator.Get<LoadSceneParameters>(L, 2, out v);
        LoadSceneParameters parameters = v;
        AsyncOperation o = SceneManager.LoadSceneAsync(sceneBuildIndex, parameters);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<LoadSceneMode>(L, 2))
      {
        string sceneName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
        LoadSceneMode v;
        objectTranslator.Get<LoadSceneMode>(L, 2, out v);
        int mode = (int) v;
        AsyncOperation o = SceneManager.LoadSceneAsync(sceneName, (LoadSceneMode) mode);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_16;
        }
        if (objectTranslator.Assignable<LoadSceneParameters>(L, 2))
        {
          string sceneName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
          LoadSceneParameters v;
          objectTranslator.Get<LoadSceneParameters>(L, 2, out v);
          LoadSceneParameters parameters = v;
          AsyncOperation o = SceneManager.LoadSceneAsync(sceneName, parameters);
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_16:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.SceneManagement.SceneManager.LoadSceneAsync!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UnloadSceneAsync_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        AsyncOperation o = SceneManager.UnloadSceneAsync(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        AsyncOperation o = SceneManager.UnloadSceneAsync(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<Scene>(L, 1))
      {
        Scene v;
        objectTranslator.Get<Scene>(L, 1, out v);
        AsyncOperation o = SceneManager.UnloadSceneAsync(v);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<UnloadSceneOptions>(L, 2))
      {
        int sceneBuildIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        UnloadSceneOptions v;
        objectTranslator.Get<UnloadSceneOptions>(L, 2, out v);
        int options = (int) v;
        AsyncOperation o = SceneManager.UnloadSceneAsync(sceneBuildIndex, (UnloadSceneOptions) options);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<UnloadSceneOptions>(L, 2))
      {
        string sceneName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
        UnloadSceneOptions v;
        objectTranslator.Get<UnloadSceneOptions>(L, 2, out v);
        int options = (int) v;
        AsyncOperation o = SceneManager.UnloadSceneAsync(sceneName, (UnloadSceneOptions) options);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Scene>(L, 1))
        {
          if (objectTranslator.Assignable<UnloadSceneOptions>(L, 2))
          {
            Scene v1;
            objectTranslator.Get<Scene>(L, 1, out v1);
            UnloadSceneOptions v2;
            objectTranslator.Get<UnloadSceneOptions>(L, 2, out v2);
            AsyncOperation o = SceneManager.UnloadSceneAsync(v1, v2);
            objectTranslator.Push(L, (object) o);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_sceneCount(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.xlua_pushinteger(L, SceneManager.sceneCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_sceneCountInBuildSettings(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.xlua_pushinteger(L, SceneManager.sceneCountInBuildSettings);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _e_sceneLoaded(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      IntPtr L1 = L;
      UnityAction<Scene, LoadSceneMode> unityAction = objectTranslator.GetDelegate<UnityAction<Scene, LoadSceneMode>>(L1, 2);
      if (unityAction == null)
        return XLua.LuaDLL.Lua.luaL_error(L, "#2 need UnityEngine.Events.UnityAction<UnityEngine.SceneManagement.Scene, UnityEngine.SceneManagement.LoadSceneMode>!");
      if (num == 2 && XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "+"))
      {
        SceneManager.sceneLoaded += unityAction;
        return 0;
      }
      if (num == 2)
      {
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "-"))
        {
          SceneManager.sceneLoaded -= unityAction;
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.SceneManagement.SceneManager.sceneLoaded!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _e_sceneUnloaded(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      IntPtr L1 = L;
      UnityAction<Scene> unityAction = objectTranslator.GetDelegate<UnityAction<Scene>>(L1, 2);
      if (unityAction == null)
        return XLua.LuaDLL.Lua.luaL_error(L, "#2 need UnityEngine.Events.UnityAction<UnityEngine.SceneManagement.Scene>!");
      if (num == 2 && XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "+"))
      {
        SceneManager.sceneUnloaded += unityAction;
        return 0;
      }
      if (num == 2)
      {
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "-"))
        {
          SceneManager.sceneUnloaded -= unityAction;
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.SceneManagement.SceneManager.sceneUnloaded!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _e_activeSceneChanged(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      IntPtr L1 = L;
      UnityAction<Scene, Scene> unityAction = objectTranslator.GetDelegate<UnityAction<Scene, Scene>>(L1, 2);
      if (unityAction == null)
        return XLua.LuaDLL.Lua.luaL_error(L, "#2 need UnityEngine.Events.UnityAction<UnityEngine.SceneManagement.Scene, UnityEngine.SceneManagement.Scene>!");
      if (num == 2 && XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "+"))
      {
        SceneManager.activeSceneChanged += unityAction;
        return 0;
      }
      if (num == 2)
      {
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "-"))
        {
          SceneManager.activeSceneChanged -= unityAction;
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.SceneManagement.SceneManager.activeSceneChanged!");
  }
}
