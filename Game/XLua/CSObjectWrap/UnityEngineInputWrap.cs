// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineInputWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineInputWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Input);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineInputWrap.__CreateInstance), 16 /*0x10*/, 26, 6);
    Utils.RegisterFunc(L, -4, "GetAxis", new lua_CSFunction(UnityEngineInputWrap._m_GetAxis_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetAxisRaw", new lua_CSFunction(UnityEngineInputWrap._m_GetAxisRaw_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetButton", new lua_CSFunction(UnityEngineInputWrap._m_GetButton_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetButtonDown", new lua_CSFunction(UnityEngineInputWrap._m_GetButtonDown_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetButtonUp", new lua_CSFunction(UnityEngineInputWrap._m_GetButtonUp_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetMouseButton", new lua_CSFunction(UnityEngineInputWrap._m_GetMouseButton_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetMouseButtonDown", new lua_CSFunction(UnityEngineInputWrap._m_GetMouseButtonDown_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetMouseButtonUp", new lua_CSFunction(UnityEngineInputWrap._m_GetMouseButtonUp_xlua_st_));
    Utils.RegisterFunc(L, -4, "ResetInputAxes", new lua_CSFunction(UnityEngineInputWrap._m_ResetInputAxes_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetJoystickNames", new lua_CSFunction(UnityEngineInputWrap._m_GetJoystickNames_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetTouch", new lua_CSFunction(UnityEngineInputWrap._m_GetTouch_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetAccelerationEvent", new lua_CSFunction(UnityEngineInputWrap._m_GetAccelerationEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetKey", new lua_CSFunction(UnityEngineInputWrap._m_GetKey_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetKeyUp", new lua_CSFunction(UnityEngineInputWrap._m_GetKeyUp_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetKeyDown", new lua_CSFunction(UnityEngineInputWrap._m_GetKeyDown_xlua_st_));
    Utils.RegisterFunc(L, -2, "simulateMouseWithTouches", new lua_CSFunction(UnityEngineInputWrap._g_get_simulateMouseWithTouches));
    Utils.RegisterFunc(L, -2, "anyKey", new lua_CSFunction(UnityEngineInputWrap._g_get_anyKey));
    Utils.RegisterFunc(L, -2, "anyKeyDown", new lua_CSFunction(UnityEngineInputWrap._g_get_anyKeyDown));
    Utils.RegisterFunc(L, -2, "inputString", new lua_CSFunction(UnityEngineInputWrap._g_get_inputString));
    Utils.RegisterFunc(L, -2, "mousePosition", new lua_CSFunction(UnityEngineInputWrap._g_get_mousePosition));
    Utils.RegisterFunc(L, -2, "mouseScrollDelta", new lua_CSFunction(UnityEngineInputWrap._g_get_mouseScrollDelta));
    Utils.RegisterFunc(L, -2, "imeCompositionMode", new lua_CSFunction(UnityEngineInputWrap._g_get_imeCompositionMode));
    Utils.RegisterFunc(L, -2, "compositionString", new lua_CSFunction(UnityEngineInputWrap._g_get_compositionString));
    Utils.RegisterFunc(L, -2, "imeIsSelected", new lua_CSFunction(UnityEngineInputWrap._g_get_imeIsSelected));
    Utils.RegisterFunc(L, -2, "compositionCursorPos", new lua_CSFunction(UnityEngineInputWrap._g_get_compositionCursorPos));
    Utils.RegisterFunc(L, -2, "mousePresent", new lua_CSFunction(UnityEngineInputWrap._g_get_mousePresent));
    Utils.RegisterFunc(L, -2, "touchCount", new lua_CSFunction(UnityEngineInputWrap._g_get_touchCount));
    Utils.RegisterFunc(L, -2, "touchPressureSupported", new lua_CSFunction(UnityEngineInputWrap._g_get_touchPressureSupported));
    Utils.RegisterFunc(L, -2, "stylusTouchSupported", new lua_CSFunction(UnityEngineInputWrap._g_get_stylusTouchSupported));
    Utils.RegisterFunc(L, -2, "touchSupported", new lua_CSFunction(UnityEngineInputWrap._g_get_touchSupported));
    Utils.RegisterFunc(L, -2, "multiTouchEnabled", new lua_CSFunction(UnityEngineInputWrap._g_get_multiTouchEnabled));
    Utils.RegisterFunc(L, -2, "deviceOrientation", new lua_CSFunction(UnityEngineInputWrap._g_get_deviceOrientation));
    Utils.RegisterFunc(L, -2, "acceleration", new lua_CSFunction(UnityEngineInputWrap._g_get_acceleration));
    Utils.RegisterFunc(L, -2, "compensateSensors", new lua_CSFunction(UnityEngineInputWrap._g_get_compensateSensors));
    Utils.RegisterFunc(L, -2, "accelerationEventCount", new lua_CSFunction(UnityEngineInputWrap._g_get_accelerationEventCount));
    Utils.RegisterFunc(L, -2, "backButtonLeavesApp", new lua_CSFunction(UnityEngineInputWrap._g_get_backButtonLeavesApp));
    Utils.RegisterFunc(L, -2, "location", new lua_CSFunction(UnityEngineInputWrap._g_get_location));
    Utils.RegisterFunc(L, -2, "compass", new lua_CSFunction(UnityEngineInputWrap._g_get_compass));
    Utils.RegisterFunc(L, -2, "gyro", new lua_CSFunction(UnityEngineInputWrap._g_get_gyro));
    Utils.RegisterFunc(L, -2, "touches", new lua_CSFunction(UnityEngineInputWrap._g_get_touches));
    Utils.RegisterFunc(L, -2, "accelerationEvents", new lua_CSFunction(UnityEngineInputWrap._g_get_accelerationEvents));
    Utils.RegisterFunc(L, -1, "simulateMouseWithTouches", new lua_CSFunction(UnityEngineInputWrap._s_set_simulateMouseWithTouches));
    Utils.RegisterFunc(L, -1, "imeCompositionMode", new lua_CSFunction(UnityEngineInputWrap._s_set_imeCompositionMode));
    Utils.RegisterFunc(L, -1, "compositionCursorPos", new lua_CSFunction(UnityEngineInputWrap._s_set_compositionCursorPos));
    Utils.RegisterFunc(L, -1, "multiTouchEnabled", new lua_CSFunction(UnityEngineInputWrap._s_set_multiTouchEnabled));
    Utils.RegisterFunc(L, -1, "compensateSensors", new lua_CSFunction(UnityEngineInputWrap._s_set_compensateSensors));
    Utils.RegisterFunc(L, -1, "backButtonLeavesApp", new lua_CSFunction(UnityEngineInputWrap._s_set_backButtonLeavesApp));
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
        Input o = new Input();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Input constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetAxis_xlua_st_(IntPtr L)
  {
    try
    {
      float axis = Input.GetAxis(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) axis);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetAxisRaw_xlua_st_(IntPtr L)
  {
    try
    {
      float axisRaw = Input.GetAxisRaw(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) axisRaw);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetButton_xlua_st_(IntPtr L)
  {
    try
    {
      bool button = Input.GetButton(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      XLua.LuaDLL.Lua.lua_pushboolean(L, button);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetButtonDown_xlua_st_(IntPtr L)
  {
    try
    {
      bool buttonDown = Input.GetButtonDown(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      XLua.LuaDLL.Lua.lua_pushboolean(L, buttonDown);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetButtonUp_xlua_st_(IntPtr L)
  {
    try
    {
      bool buttonUp = Input.GetButtonUp(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      XLua.LuaDLL.Lua.lua_pushboolean(L, buttonUp);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetMouseButton_xlua_st_(IntPtr L)
  {
    try
    {
      bool mouseButton = Input.GetMouseButton(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      XLua.LuaDLL.Lua.lua_pushboolean(L, mouseButton);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetMouseButtonDown_xlua_st_(IntPtr L)
  {
    try
    {
      bool mouseButtonDown = Input.GetMouseButtonDown(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      XLua.LuaDLL.Lua.lua_pushboolean(L, mouseButtonDown);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetMouseButtonUp_xlua_st_(IntPtr L)
  {
    try
    {
      bool mouseButtonUp = Input.GetMouseButtonUp(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      XLua.LuaDLL.Lua.lua_pushboolean(L, mouseButtonUp);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ResetInputAxes_xlua_st_(IntPtr L)
  {
    try
    {
      Input.ResetInputAxes();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetJoystickNames_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string[] joystickNames = Input.GetJoystickNames();
      IntPtr L1 = L;
      string[] o = joystickNames;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTouch_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Touch touch = Input.GetTouch(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      IntPtr L1 = L;
      // ISSUE: variable of a boxed type
      var o = (ValueType) touch;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetAccelerationEvent_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AccelerationEvent accelerationEvent = Input.GetAccelerationEvent(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      IntPtr L1 = L;
      // ISSUE: variable of a boxed type
      var o = (ValueType) accelerationEvent;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetKey_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && objectTranslator.Assignable<KeyCode>(L, 1))
      {
        KeyCode v;
        objectTranslator.Get<KeyCode>(L, 1, out v);
        bool key = Input.GetKey(v);
        XLua.LuaDLL.Lua.lua_pushboolean(L, key);
        return 1;
      }
      if (num == 1)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        bool key = Input.GetKey(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        XLua.LuaDLL.Lua.lua_pushboolean(L, key);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Input.GetKey!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetKeyUp_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && objectTranslator.Assignable<KeyCode>(L, 1))
      {
        KeyCode v;
        objectTranslator.Get<KeyCode>(L, 1, out v);
        bool keyUp = Input.GetKeyUp(v);
        XLua.LuaDLL.Lua.lua_pushboolean(L, keyUp);
        return 1;
      }
      if (num == 1)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        bool keyUp = Input.GetKeyUp(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        XLua.LuaDLL.Lua.lua_pushboolean(L, keyUp);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Input.GetKeyUp!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetKeyDown_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && objectTranslator.Assignable<KeyCode>(L, 1))
      {
        KeyCode v;
        objectTranslator.Get<KeyCode>(L, 1, out v);
        bool keyDown = Input.GetKeyDown(v);
        XLua.LuaDLL.Lua.lua_pushboolean(L, keyDown);
        return 1;
      }
      if (num == 1)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        bool keyDown = Input.GetKeyDown(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        XLua.LuaDLL.Lua.lua_pushboolean(L, keyDown);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Input.GetKeyDown!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_simulateMouseWithTouches(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, Input.simulateMouseWithTouches);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_anyKey(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, Input.anyKey);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_anyKeyDown(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, Input.anyKeyDown);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_inputString(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushstring(L, Input.inputString);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_mousePosition(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineVector3(L, Input.mousePosition);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_mouseScrollDelta(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineVector2(L, Input.mouseScrollDelta);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_imeCompositionMode(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Input.imeCompositionMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_compositionString(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushstring(L, Input.compositionString);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_imeIsSelected(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, Input.imeIsSelected);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_compositionCursorPos(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineVector2(L, Input.compositionCursorPos);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_mousePresent(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, Input.mousePresent);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_touchCount(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.xlua_pushinteger(L, Input.touchCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_touchPressureSupported(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, Input.touchPressureSupported);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_stylusTouchSupported(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, Input.stylusTouchSupported);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_touchSupported(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, Input.touchSupported);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_multiTouchEnabled(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, Input.multiTouchEnabled);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_deviceOrientation(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Input.deviceOrientation);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_acceleration(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushUnityEngineVector3(L, Input.acceleration);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_compensateSensors(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, Input.compensateSensors);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_accelerationEventCount(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.xlua_pushinteger(L, Input.accelerationEventCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_backButtonLeavesApp(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, Input.backButtonLeavesApp);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_location(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Input.location);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_compass(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Input.compass);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_gyro(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Input.gyro);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_touches(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Input.touches);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_accelerationEvents(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Input.accelerationEvents);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_simulateMouseWithTouches(IntPtr L)
  {
    try
    {
      Input.simulateMouseWithTouches = XLua.LuaDLL.Lua.lua_toboolean(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_imeCompositionMode(IntPtr L)
  {
    try
    {
      IMECompositionMode v;
      ObjectTranslatorPool.Instance.Find(L).Get<IMECompositionMode>(L, 1, out v);
      Input.imeCompositionMode = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_compositionCursorPos(IntPtr L)
  {
    try
    {
      Vector2 val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      Input.compositionCursorPos = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_multiTouchEnabled(IntPtr L)
  {
    try
    {
      Input.multiTouchEnabled = XLua.LuaDLL.Lua.lua_toboolean(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_compensateSensors(IntPtr L)
  {
    try
    {
      Input.compensateSensors = XLua.LuaDLL.Lua.lua_toboolean(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_backButtonLeavesApp(IntPtr L)
  {
    try
    {
      Input.backButtonLeavesApp = XLua.LuaDLL.Lua.lua_toboolean(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
