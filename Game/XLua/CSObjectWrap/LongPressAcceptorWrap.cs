// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.LongPressAcceptorWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.EventSystems;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class LongPressAcceptorWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (LongPressAcceptor);
    Utils.BeginObjectRegister(type, L, translator, 0, 3, 6, 6);
    Utils.RegisterFunc(L, -3, "SetLongPressEvent", new lua_CSFunction(LongPressAcceptorWrap._m_SetLongPressEvent));
    Utils.RegisterFunc(L, -3, "OnPointerDown", new lua_CSFunction(LongPressAcceptorWrap._m_OnPointerDown));
    Utils.RegisterFunc(L, -3, "OnPointerUp", new lua_CSFunction(LongPressAcceptorWrap._m_OnPointerUp));
    Utils.RegisterFunc(L, -2, "LongPressTime", new lua_CSFunction(LongPressAcceptorWrap._g_get_LongPressTime));
    Utils.RegisterFunc(L, -2, "repeatedCheck", new lua_CSFunction(LongPressAcceptorWrap._g_get_repeatedCheck));
    Utils.RegisterFunc(L, -2, "addSpeedCheck", new lua_CSFunction(LongPressAcceptorWrap._g_get_addSpeedCheck));
    Utils.RegisterFunc(L, -2, "checkScrollView", new lua_CSFunction(LongPressAcceptorWrap._g_get_checkScrollView));
    Utils.RegisterFunc(L, -2, "scrollMinDistance", new lua_CSFunction(LongPressAcceptorWrap._g_get_scrollMinDistance));
    Utils.RegisterFunc(L, -2, "OnLongPress", new lua_CSFunction(LongPressAcceptorWrap._g_get_OnLongPress));
    Utils.RegisterFunc(L, -1, "LongPressTime", new lua_CSFunction(LongPressAcceptorWrap._s_set_LongPressTime));
    Utils.RegisterFunc(L, -1, "repeatedCheck", new lua_CSFunction(LongPressAcceptorWrap._s_set_repeatedCheck));
    Utils.RegisterFunc(L, -1, "addSpeedCheck", new lua_CSFunction(LongPressAcceptorWrap._s_set_addSpeedCheck));
    Utils.RegisterFunc(L, -1, "checkScrollView", new lua_CSFunction(LongPressAcceptorWrap._s_set_checkScrollView));
    Utils.RegisterFunc(L, -1, "scrollMinDistance", new lua_CSFunction(LongPressAcceptorWrap._s_set_scrollMinDistance));
    Utils.RegisterFunc(L, -1, "OnLongPress", new lua_CSFunction(LongPressAcceptorWrap._s_set_OnLongPress));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(LongPressAcceptorWrap.__CreateInstance), 1, 0, 0);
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
        LongPressAcceptor o = new LongPressAcceptor();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to LongPressAcceptor constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLongPressEvent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((LongPressAcceptor) objectTranslator.FastGetCSObj(L, 1)).SetLongPressEvent(objectTranslator.GetDelegate<InputUIEventLongPressCallBack>(L, 2), XLua.LuaDLL.Lua.lua_toboolean(L, 3));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnPointerDown(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((LongPressAcceptor) objectTranslator.FastGetCSObj(L, 1)).OnPointerDown((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnPointerUp(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((LongPressAcceptor) objectTranslator.FastGetCSObj(L, 1)).OnPointerUp((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LongPressTime(IntPtr L)
  {
    try
    {
      LongPressAcceptor csObj = (LongPressAcceptor) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.LongPressTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_repeatedCheck(IntPtr L)
  {
    try
    {
      LongPressAcceptor csObj = (LongPressAcceptor) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.repeatedCheck);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_addSpeedCheck(IntPtr L)
  {
    try
    {
      LongPressAcceptor csObj = (LongPressAcceptor) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.addSpeedCheck);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_checkScrollView(IntPtr L)
  {
    try
    {
      LongPressAcceptor csObj = (LongPressAcceptor) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.checkScrollView);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_scrollMinDistance(IntPtr L)
  {
    try
    {
      LongPressAcceptor csObj = (LongPressAcceptor) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.scrollMinDistance);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OnLongPress(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LongPressAcceptor csObj = (LongPressAcceptor) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.OnLongPress);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_LongPressTime(IntPtr L)
  {
    try
    {
      ((LongPressAcceptor) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LongPressTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_repeatedCheck(IntPtr L)
  {
    try
    {
      ((LongPressAcceptor) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).repeatedCheck = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_addSpeedCheck(IntPtr L)
  {
    try
    {
      ((LongPressAcceptor) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).addSpeedCheck = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_checkScrollView(IntPtr L)
  {
    try
    {
      ((LongPressAcceptor) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).checkScrollView = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_scrollMinDistance(IntPtr L)
  {
    try
    {
      ((LongPressAcceptor) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).scrollMinDistance = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_OnLongPress(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((LongPressAcceptor) objectTranslator.FastGetCSObj(L, 1)).OnLongPress = objectTranslator.GetDelegate<InputUIEventLongPressCallBack>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
