// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.InputManagerWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class InputManagerWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (InputManager);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(InputManagerWrap.__CreateInstance), 10, 2, 2);
    Utils.RegisterFunc(L, -4, "Init", new lua_CSFunction(InputManagerWrap._m_Init_xlua_st_));
    Utils.RegisterFunc(L, -4, "LoadDispatcher", new lua_CSFunction(InputManagerWrap._m_LoadDispatcher_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetDispatcher", new lua_CSFunction(InputManagerWrap._m_GetDispatcher_xlua_st_));
    Utils.RegisterFunc(L, -4, "RemoveDispatcher", new lua_CSFunction(InputManagerWrap._m_RemoveDispatcher_xlua_st_));
    Utils.RegisterFunc(L, -4, "Dispatch", new lua_CSFunction(InputManagerWrap._m_Dispatch_xlua_st_));
    Utils.RegisterFunc(L, -4, "AddAllEventListener", new lua_CSFunction(InputManagerWrap._m_AddAllEventListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "AddListener", new lua_CSFunction(InputManagerWrap._m_AddListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "RemoveAllEventListener", new lua_CSFunction(InputManagerWrap._m_RemoveAllEventListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "RemoveListener", new lua_CSFunction(InputManagerWrap._m_RemoveListener_xlua_st_));
    Utils.RegisterFunc(L, -2, "OnEveryEventDispatch", new lua_CSFunction(InputManagerWrap._g_get_OnEveryEventDispatch));
    Utils.RegisterFunc(L, -2, "InputUpdate", new lua_CSFunction(InputManagerWrap._g_get_InputUpdate));
    Utils.RegisterFunc(L, -1, "OnEveryEventDispatch", new lua_CSFunction(InputManagerWrap._s_set_OnEveryEventDispatch));
    Utils.RegisterFunc(L, -1, "InputUpdate", new lua_CSFunction(InputManagerWrap._s_set_InputUpdate));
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
        InputManager o = new InputManager();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to InputManager constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Init_xlua_st_(IntPtr L)
  {
    try
    {
      InputManager.Init();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LoadDispatcher_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      IInputDispatcher iinputDispatcher = InputManager.LoadDispatcher(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      IntPtr L1 = L;
      IInputDispatcher o = iinputDispatcher;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetDispatcher_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      IInputDispatcher dispatcher = InputManager.GetDispatcher(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      IntPtr L1 = L;
      IInputDispatcher o = dispatcher;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveDispatcher_xlua_st_(IntPtr L)
  {
    try
    {
      InputManager.RemoveDispatcher(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Dispatch_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && objectTranslator.Assignable<IInputEventBase>(L, 1))
      {
        InputManager.Dispatch<IInputEventBase>((IInputEventBase) objectTranslator.GetObject(L, 1, typeof (IInputEventBase)));
        return 0;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_8;
        }
        if (objectTranslator.Assignable<IInputEventBase>(L, 2))
        {
          InputManager.Dispatch(XLua.LuaDLL.Lua.lua_tostring(L, 1), (IInputEventBase) objectTranslator.GetObject(L, 2, typeof (IInputEventBase)));
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_8:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to InputManager.Dispatch!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddAllEventListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputManager.AddAllEventListener(XLua.LuaDLL.Lua.lua_tostring(L, 1), objectTranslator.GetDelegate<InputEventCallBack>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string eventName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
      string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      InputEventHandle<IInputEventBase> inputEventHandle = objectTranslator.GetDelegate<InputEventHandle<IInputEventBase>>(L, 3);
      string eventKey = str;
      InputEventHandle<IInputEventBase> callback = inputEventHandle;
      InputManager.AddListener(eventName, eventKey, callback);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveAllEventListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputManager.RemoveAllEventListener(XLua.LuaDLL.Lua.lua_tostring(L, 1), objectTranslator.GetDelegate<InputEventCallBack>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveListener_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string eventName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
      string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      InputEventHandle<IInputEventBase> inputEventHandle = objectTranslator.GetDelegate<InputEventHandle<IInputEventBase>>(L, 3);
      string eventKey = str;
      InputEventHandle<IInputEventBase> callback = inputEventHandle;
      InputManager.RemoveListener(eventName, eventKey, callback);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OnEveryEventDispatch(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) InputManager.OnEveryEventDispatch);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_InputUpdate(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, InputManager.InputUpdate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_OnEveryEventDispatch(IntPtr L)
  {
    try
    {
      InputManager.OnEveryEventDispatch = ObjectTranslatorPool.Instance.Find(L).GetDelegate<InputEventCallBack>(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_InputUpdate(IntPtr L)
  {
    try
    {
      InputManager.InputUpdate = XLua.LuaDLL.Lua.lua_toboolean(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
