// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ShortcutManagerWrap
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

public class ShortcutManagerWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (ShortcutManager);
    Utils.BeginObjectRegister(type, L, translator, 0, 20, 1, 0);
    Utils.RegisterFunc(L, -3, "RegisterConfigurableShortcut", new lua_CSFunction(ShortcutManagerWrap._m_RegisterConfigurableShortcut));
    Utils.RegisterFunc(L, -3, "RegisterFixedShortcut", new lua_CSFunction(ShortcutManagerWrap._m_RegisterFixedShortcut));
    Utils.RegisterFunc(L, -3, "UnregisterConfigurableShortcut", new lua_CSFunction(ShortcutManagerWrap._m_UnregisterConfigurableShortcut));
    Utils.RegisterFunc(L, -3, "UnregisterConfigurableShortcutsByOwner", new lua_CSFunction(ShortcutManagerWrap._m_UnregisterConfigurableShortcutsByOwner));
    Utils.RegisterFunc(L, -3, "UnregisterFixedShortcut", new lua_CSFunction(ShortcutManagerWrap._m_UnregisterFixedShortcut));
    Utils.RegisterFunc(L, -3, "UpdateConfigurableShortcutKeyCode", new lua_CSFunction(ShortcutManagerWrap._m_UpdateConfigurableShortcutKeyCode));
    Utils.RegisterFunc(L, -3, "ReloadAllConfigurableShortcuts", new lua_CSFunction(ShortcutManagerWrap._m_ReloadAllConfigurableShortcuts));
    Utils.RegisterFunc(L, -3, "AddSystemLock", new lua_CSFunction(ShortcutManagerWrap._m_AddSystemLock));
    Utils.RegisterFunc(L, -3, "RemoveSystemLock", new lua_CSFunction(ShortcutManagerWrap._m_RemoveSystemLock));
    Utils.RegisterFunc(L, -3, "IsSystemLocked", new lua_CSFunction(ShortcutManagerWrap._m_IsSystemLocked));
    Utils.RegisterFunc(L, -3, "SetGuideEnter", new lua_CSFunction(ShortcutManagerWrap._m_SetGuideEnter));
    Utils.RegisterFunc(L, -3, "SetGuideExit", new lua_CSFunction(ShortcutManagerWrap._m_SetGuideExit));
    Utils.RegisterFunc(L, -3, "AddGuideAllowedShortcut", new lua_CSFunction(ShortcutManagerWrap._m_AddGuideAllowedShortcut));
    Utils.RegisterFunc(L, -3, "RemoveGuideAllowedShortcut", new lua_CSFunction(ShortcutManagerWrap._m_RemoveGuideAllowedShortcut));
    Utils.RegisterFunc(L, -3, "ClearGuideAllowedShortcuts", new lua_CSFunction(ShortcutManagerWrap._m_ClearGuideAllowedShortcuts));
    Utils.RegisterFunc(L, -3, "SetInputEnabled", new lua_CSFunction(ShortcutManagerWrap._m_SetInputEnabled));
    Utils.RegisterFunc(L, -3, "GetShortcutInfo", new lua_CSFunction(ShortcutManagerWrap._m_GetShortcutInfo));
    Utils.RegisterFunc(L, -3, "GetAllShortcuts", new lua_CSFunction(ShortcutManagerWrap._m_GetAllShortcuts));
    Utils.RegisterFunc(L, -3, "GetWindowNameContext", new lua_CSFunction(ShortcutManagerWrap._m_GetWindowNameContext));
    Utils.RegisterFunc(L, -3, "WindowNamesContext", new lua_CSFunction(ShortcutManagerWrap._m_WindowNamesContext));
    Utils.RegisterFunc(L, -2, "currentTopWindowID", new lua_CSFunction(ShortcutManagerWrap._g_get_currentTopWindowID));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ShortcutManagerWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        ShortcutManager o = new ShortcutManager();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to ShortcutManager constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RegisterConfigurableShortcut(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShortcutManager csObj = (ShortcutManager) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 8 && objectTranslator.Assignable<SkillConfig.CustomKeyboardType>(L, 2) && objectTranslator.Assignable<Action>(L, 3) && objectTranslator.Assignable<IShortcutContext>(L, 4) && objectTranslator.Assignable<int?>(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 8))
      {
        SkillConfig.CustomKeyboardType v1;
        objectTranslator.Get<SkillConfig.CustomKeyboardType>(L, 2, out v1);
        Action eventAction = objectTranslator.GetDelegate<Action>(L, 3);
        IShortcutContext context = (IShortcutContext) objectTranslator.GetObject(L, 4, typeof (IShortcutContext));
        int? v2;
        objectTranslator.Get<int?>(L, 5, out v2);
        bool isKeyUp = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        int priority = XLua.LuaDLL.Lua.xlua_tointeger(L, 7);
        int ownerId = XLua.LuaDLL.Lua.xlua_tointeger(L, 8);
        csObj.RegisterConfigurableShortcut(v1, eventAction, context, v2, isKeyUp, priority, ownerId);
        return 0;
      }
      if (num == 7 && objectTranslator.Assignable<SkillConfig.CustomKeyboardType>(L, 2) && objectTranslator.Assignable<Action>(L, 3) && objectTranslator.Assignable<IShortcutContext>(L, 4) && objectTranslator.Assignable<int?>(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7))
      {
        SkillConfig.CustomKeyboardType v3;
        objectTranslator.Get<SkillConfig.CustomKeyboardType>(L, 2, out v3);
        Action eventAction = objectTranslator.GetDelegate<Action>(L, 3);
        IShortcutContext context = (IShortcutContext) objectTranslator.GetObject(L, 4, typeof (IShortcutContext));
        int? v4;
        objectTranslator.Get<int?>(L, 5, out v4);
        bool isKeyUp = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        int priority = XLua.LuaDLL.Lua.xlua_tointeger(L, 7);
        csObj.RegisterConfigurableShortcut(v3, eventAction, context, v4, isKeyUp, priority);
        return 0;
      }
      if (num == 6 && objectTranslator.Assignable<SkillConfig.CustomKeyboardType>(L, 2) && objectTranslator.Assignable<Action>(L, 3) && objectTranslator.Assignable<IShortcutContext>(L, 4) && objectTranslator.Assignable<int?>(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        SkillConfig.CustomKeyboardType v5;
        objectTranslator.Get<SkillConfig.CustomKeyboardType>(L, 2, out v5);
        Action eventAction = objectTranslator.GetDelegate<Action>(L, 3);
        IShortcutContext context = (IShortcutContext) objectTranslator.GetObject(L, 4, typeof (IShortcutContext));
        int? v6;
        objectTranslator.Get<int?>(L, 5, out v6);
        bool isKeyUp = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        csObj.RegisterConfigurableShortcut(v5, eventAction, context, v6, isKeyUp);
        return 0;
      }
      if (num == 5 && objectTranslator.Assignable<SkillConfig.CustomKeyboardType>(L, 2) && objectTranslator.Assignable<Action>(L, 3) && objectTranslator.Assignable<IShortcutContext>(L, 4) && objectTranslator.Assignable<int?>(L, 5))
      {
        SkillConfig.CustomKeyboardType v7;
        objectTranslator.Get<SkillConfig.CustomKeyboardType>(L, 2, out v7);
        Action eventAction = objectTranslator.GetDelegate<Action>(L, 3);
        IShortcutContext context = (IShortcutContext) objectTranslator.GetObject(L, 4, typeof (IShortcutContext));
        int? v8;
        objectTranslator.Get<int?>(L, 5, out v8);
        csObj.RegisterConfigurableShortcut(v7, eventAction, context, v8);
        return 0;
      }
      if (num == 4 && objectTranslator.Assignable<SkillConfig.CustomKeyboardType>(L, 2) && objectTranslator.Assignable<Action>(L, 3) && objectTranslator.Assignable<IShortcutContext>(L, 4))
      {
        SkillConfig.CustomKeyboardType v;
        objectTranslator.Get<SkillConfig.CustomKeyboardType>(L, 2, out v);
        Action eventAction = objectTranslator.GetDelegate<Action>(L, 3);
        IShortcutContext context = (IShortcutContext) objectTranslator.GetObject(L, 4, typeof (IShortcutContext));
        csObj.RegisterConfigurableShortcut(v, eventAction, context);
        return 0;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<SkillConfig.CustomKeyboardType>(L, 2))
        {
          if (objectTranslator.Assignable<Action>(L, 3))
          {
            SkillConfig.CustomKeyboardType v;
            objectTranslator.Get<SkillConfig.CustomKeyboardType>(L, 2, out v);
            Action eventAction = objectTranslator.GetDelegate<Action>(L, 3);
            csObj.RegisterConfigurableShortcut(v, eventAction);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to ShortcutManager.RegisterConfigurableShortcut!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RegisterFixedShortcut(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShortcutManager csObj = (ShortcutManager) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 8 && objectTranslator.Assignable<KeyCode>(L, 2) && objectTranslator.Assignable<Action>(L, 3) && objectTranslator.Assignable<IShortcutContext>(L, 4) && objectTranslator.Assignable<KeyCode?>(L, 5) && objectTranslator.Assignable<int?>(L, 6) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 8))
      {
        KeyCode v1;
        objectTranslator.Get<KeyCode>(L, 2, out v1);
        Action eventAction = objectTranslator.GetDelegate<Action>(L, 3);
        IShortcutContext context = (IShortcutContext) objectTranslator.GetObject(L, 4, typeof (IShortcutContext));
        KeyCode? v2;
        objectTranslator.Get<KeyCode?>(L, 5, out v2);
        int? v3;
        objectTranslator.Get<int?>(L, 6, out v3);
        int priority = XLua.LuaDLL.Lua.xlua_tointeger(L, 7);
        bool isKeyUp = XLua.LuaDLL.Lua.lua_toboolean(L, 8);
        csObj.RegisterFixedShortcut(v1, eventAction, context, v2, v3, priority, isKeyUp);
        return 0;
      }
      if (num == 7 && objectTranslator.Assignable<KeyCode>(L, 2) && objectTranslator.Assignable<Action>(L, 3) && objectTranslator.Assignable<IShortcutContext>(L, 4) && objectTranslator.Assignable<KeyCode?>(L, 5) && objectTranslator.Assignable<int?>(L, 6) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7))
      {
        KeyCode v4;
        objectTranslator.Get<KeyCode>(L, 2, out v4);
        Action eventAction = objectTranslator.GetDelegate<Action>(L, 3);
        IShortcutContext context = (IShortcutContext) objectTranslator.GetObject(L, 4, typeof (IShortcutContext));
        KeyCode? v5;
        objectTranslator.Get<KeyCode?>(L, 5, out v5);
        int? v6;
        objectTranslator.Get<int?>(L, 6, out v6);
        int priority = XLua.LuaDLL.Lua.xlua_tointeger(L, 7);
        csObj.RegisterFixedShortcut(v4, eventAction, context, v5, v6, priority);
        return 0;
      }
      if (num == 6 && objectTranslator.Assignable<KeyCode>(L, 2) && objectTranslator.Assignable<Action>(L, 3) && objectTranslator.Assignable<IShortcutContext>(L, 4) && objectTranslator.Assignable<KeyCode?>(L, 5) && objectTranslator.Assignable<int?>(L, 6))
      {
        KeyCode v7;
        objectTranslator.Get<KeyCode>(L, 2, out v7);
        Action eventAction = objectTranslator.GetDelegate<Action>(L, 3);
        IShortcutContext context = (IShortcutContext) objectTranslator.GetObject(L, 4, typeof (IShortcutContext));
        KeyCode? v8;
        objectTranslator.Get<KeyCode?>(L, 5, out v8);
        int? v9;
        objectTranslator.Get<int?>(L, 6, out v9);
        csObj.RegisterFixedShortcut(v7, eventAction, context, v8, v9);
        return 0;
      }
      if (num == 5 && objectTranslator.Assignable<KeyCode>(L, 2) && objectTranslator.Assignable<Action>(L, 3) && objectTranslator.Assignable<IShortcutContext>(L, 4) && objectTranslator.Assignable<KeyCode?>(L, 5))
      {
        KeyCode v10;
        objectTranslator.Get<KeyCode>(L, 2, out v10);
        Action eventAction = objectTranslator.GetDelegate<Action>(L, 3);
        IShortcutContext context = (IShortcutContext) objectTranslator.GetObject(L, 4, typeof (IShortcutContext));
        KeyCode? v11;
        objectTranslator.Get<KeyCode?>(L, 5, out v11);
        csObj.RegisterFixedShortcut(v10, eventAction, context, v11);
        return 0;
      }
      if (num == 4 && objectTranslator.Assignable<KeyCode>(L, 2) && objectTranslator.Assignable<Action>(L, 3) && objectTranslator.Assignable<IShortcutContext>(L, 4))
      {
        KeyCode v;
        objectTranslator.Get<KeyCode>(L, 2, out v);
        Action eventAction = objectTranslator.GetDelegate<Action>(L, 3);
        IShortcutContext context = (IShortcutContext) objectTranslator.GetObject(L, 4, typeof (IShortcutContext));
        csObj.RegisterFixedShortcut(v, eventAction, context);
        return 0;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<KeyCode>(L, 2))
        {
          if (objectTranslator.Assignable<Action>(L, 3))
          {
            KeyCode v;
            objectTranslator.Get<KeyCode>(L, 2, out v);
            Action eventAction = objectTranslator.GetDelegate<Action>(L, 3);
            csObj.RegisterFixedShortcut(v, eventAction);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to ShortcutManager.RegisterFixedShortcut!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UnregisterConfigurableShortcut(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShortcutManager csObj = (ShortcutManager) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<SkillConfig.CustomKeyboardType>(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        SkillConfig.CustomKeyboardType v;
        objectTranslator.Get<SkillConfig.CustomKeyboardType>(L, 2, out v);
        bool isKeyUp = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        int ownerId = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        csObj.UnregisterConfigurableShortcut(v, isKeyUp, ownerId);
        return 0;
      }
      if (num == 3 && objectTranslator.Assignable<SkillConfig.CustomKeyboardType>(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        SkillConfig.CustomKeyboardType v;
        objectTranslator.Get<SkillConfig.CustomKeyboardType>(L, 2, out v);
        bool isKeyUp = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        csObj.UnregisterConfigurableShortcut(v, isKeyUp);
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<SkillConfig.CustomKeyboardType>(L, 2))
        {
          SkillConfig.CustomKeyboardType v;
          objectTranslator.Get<SkillConfig.CustomKeyboardType>(L, 2, out v);
          csObj.UnregisterConfigurableShortcut(v);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to ShortcutManager.UnregisterConfigurableShortcut!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UnregisterConfigurableShortcutsByOwner(IntPtr L)
  {
    try
    {
      ((ShortcutManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UnregisterConfigurableShortcutsByOwner(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UnregisterFixedShortcut(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShortcutManager csObj = (ShortcutManager) objectTranslator.FastGetCSObj(L, 1);
      KeyCode v;
      objectTranslator.Get<KeyCode>(L, 2, out v);
      Action eventAction = objectTranslator.GetDelegate<Action>(L, 3);
      csObj.UnregisterFixedShortcut(v, eventAction);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UpdateConfigurableShortcutKeyCode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShortcutManager csObj = (ShortcutManager) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<SkillConfig.CustomKeyboardType>(L, 2) && objectTranslator.Assignable<KeyCode?>(L, 3) && objectTranslator.Assignable<KeyCode?>(L, 4))
      {
        SkillConfig.CustomKeyboardType v1;
        objectTranslator.Get<SkillConfig.CustomKeyboardType>(L, 2, out v1);
        KeyCode? v2;
        objectTranslator.Get<KeyCode?>(L, 3, out v2);
        KeyCode? v3;
        objectTranslator.Get<KeyCode?>(L, 4, out v3);
        csObj.UpdateConfigurableShortcutKeyCode(v1, v2, v3);
        return 0;
      }
      if (num == 3 && objectTranslator.Assignable<SkillConfig.CustomKeyboardType>(L, 2) && objectTranslator.Assignable<KeyCode?>(L, 3))
      {
        SkillConfig.CustomKeyboardType v4;
        objectTranslator.Get<SkillConfig.CustomKeyboardType>(L, 2, out v4);
        KeyCode? v5;
        objectTranslator.Get<KeyCode?>(L, 3, out v5);
        csObj.UpdateConfigurableShortcutKeyCode(v4, v5);
        return 0;
      }
      if (num == 2 && objectTranslator.Assignable<SkillConfig.CustomKeyboardType>(L, 2))
      {
        SkillConfig.CustomKeyboardType v;
        objectTranslator.Get<SkillConfig.CustomKeyboardType>(L, 2, out v);
        csObj.UpdateConfigurableShortcutKeyCode(v);
        return 0;
      }
      if (num == 5 && objectTranslator.Assignable<SkillConfig.CustomKeyboardType>(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<KeyCode?>(L, 4) && objectTranslator.Assignable<KeyCode?>(L, 5))
      {
        SkillConfig.CustomKeyboardType v6;
        objectTranslator.Get<SkillConfig.CustomKeyboardType>(L, 2, out v6);
        bool isKeyUp = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        KeyCode? v7;
        objectTranslator.Get<KeyCode?>(L, 4, out v7);
        KeyCode? v8;
        objectTranslator.Get<KeyCode?>(L, 5, out v8);
        csObj.UpdateConfigurableShortcutKeyCode(v6, isKeyUp, v7, v8);
        return 0;
      }
      if (num == 4 && objectTranslator.Assignable<SkillConfig.CustomKeyboardType>(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<KeyCode?>(L, 4))
      {
        SkillConfig.CustomKeyboardType v9;
        objectTranslator.Get<SkillConfig.CustomKeyboardType>(L, 2, out v9);
        bool isKeyUp = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        KeyCode? v10;
        objectTranslator.Get<KeyCode?>(L, 4, out v10);
        csObj.UpdateConfigurableShortcutKeyCode(v9, isKeyUp, v10);
        return 0;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<SkillConfig.CustomKeyboardType>(L, 2))
        {
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            SkillConfig.CustomKeyboardType v;
            objectTranslator.Get<SkillConfig.CustomKeyboardType>(L, 2, out v);
            bool isKeyUp = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
            csObj.UpdateConfigurableShortcutKeyCode(v, isKeyUp);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to ShortcutManager.UpdateConfigurableShortcutKeyCode!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ReloadAllConfigurableShortcuts(IntPtr L)
  {
    try
    {
      ((ShortcutManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ReloadAllConfigurableShortcuts();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddSystemLock(IntPtr L)
  {
    try
    {
      ((ShortcutManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AddSystemLock(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveSystemLock(IntPtr L)
  {
    try
    {
      ((ShortcutManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveSystemLock(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsSystemLocked(IntPtr L)
  {
    try
    {
      bool stackPos = ((ShortcutManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsSystemLocked(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetGuideEnter(IntPtr L)
  {
    try
    {
      ((ShortcutManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetGuideEnter();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetGuideExit(IntPtr L)
  {
    try
    {
      ((ShortcutManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetGuideExit();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddGuideAllowedShortcut(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShortcutManager csObj = (ShortcutManager) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<ShortcutInfo>(L, 2))
      {
        ShortcutInfo shortcutInfo = (ShortcutInfo) objectTranslator.GetObject(L, 2, typeof (ShortcutInfo));
        csObj.AddGuideAllowedShortcut(shortcutInfo);
        return 0;
      }
      if (num == 2 && objectTranslator.Assignable<SkillConfig.CustomKeyboardType>(L, 2))
      {
        SkillConfig.CustomKeyboardType v;
        objectTranslator.Get<SkillConfig.CustomKeyboardType>(L, 2, out v);
        csObj.AddGuideAllowedShortcut(v);
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<KeyCode>(L, 2))
        {
          KeyCode v;
          objectTranslator.Get<KeyCode>(L, 2, out v);
          csObj.AddGuideAllowedShortcut(v);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to ShortcutManager.AddGuideAllowedShortcut!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveGuideAllowedShortcut(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ShortcutManager) objectTranslator.FastGetCSObj(L, 1)).RemoveGuideAllowedShortcut((ShortcutInfo) objectTranslator.GetObject(L, 2, typeof (ShortcutInfo)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClearGuideAllowedShortcuts(IntPtr L)
  {
    try
    {
      ((ShortcutManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearGuideAllowedShortcuts();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetInputEnabled(IntPtr L)
  {
    try
    {
      ((ShortcutManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetInputEnabled(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShortcutInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShortcutManager csObj = (ShortcutManager) objectTranslator.FastGetCSObj(L, 1);
      SkillConfig.CustomKeyboardType v;
      objectTranslator.Get<SkillConfig.CustomKeyboardType>(L, 2, out v);
      ShortcutInfo shortcutInfo = csObj.GetShortcutInfo(v);
      objectTranslator.Push(L, (object) shortcutInfo);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetAllShortcuts(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<ShortcutInfo> allShortcuts = ((ShortcutManager) objectTranslator.FastGetCSObj(L, 1)).GetAllShortcuts();
      objectTranslator.Push(L, (object) allShortcuts);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetWindowNameContext(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShortcutManager csObj = (ShortcutManager) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        int winID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int priority = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        IShortcutContext windowNameContext = csObj.GetWindowNameContext(winID, priority);
        objectTranslator.PushAny(L, (object) windowNameContext);
        return 1;
      }
      if (num == 2)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          int winID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
          IShortcutContext windowNameContext = csObj.GetWindowNameContext(winID);
          objectTranslator.PushAny(L, (object) windowNameContext);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to ShortcutManager.GetWindowNameContext!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WindowNamesContext(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShortcutManager csObj = (ShortcutManager) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<List<int>>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        List<int> windowNames = (List<int>) objectTranslator.GetObject(L, 2, typeof (List<int>));
        int priority = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        IShortcutContext o = csObj.WindowNamesContext(windowNames, priority);
        objectTranslator.PushAny(L, (object) o);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<List<int>>(L, 2))
        {
          List<int> windowNames = (List<int>) objectTranslator.GetObject(L, 2, typeof (List<int>));
          IShortcutContext o = csObj.WindowNamesContext(windowNames);
          objectTranslator.PushAny(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to ShortcutManager.WindowNamesContext!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_currentTopWindowID(IntPtr L)
  {
    try
    {
      ShortcutManager csObj = (ShortcutManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.currentTopWindowID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
