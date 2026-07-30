// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.DragMoveComponentWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.EventSystems;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class DragMoveComponentWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (DragMoveComponent);
    Utils.BeginObjectRegister(type, L, translator, 0, 3, 5, 5);
    Utils.RegisterFunc(L, -3, "SetMoveLinkObj", new lua_CSFunction(DragMoveComponentWrap._m_SetMoveLinkObj));
    Utils.RegisterFunc(L, -3, "OnPointerDown", new lua_CSFunction(DragMoveComponentWrap._m_OnPointerDown));
    Utils.RegisterFunc(L, -3, "OnPointerUp", new lua_CSFunction(DragMoveComponentWrap._m_OnPointerUp));
    Utils.RegisterFunc(L, -2, "longPressTime", new lua_CSFunction(DragMoveComponentWrap._g_get_longPressTime));
    Utils.RegisterFunc(L, -2, "clickMoveSpd", new lua_CSFunction(DragMoveComponentWrap._g_get_clickMoveSpd));
    Utils.RegisterFunc(L, -2, "longPressMoveSpd", new lua_CSFunction(DragMoveComponentWrap._g_get_longPressMoveSpd));
    Utils.RegisterFunc(L, -2, "moveDir", new lua_CSFunction(DragMoveComponentWrap._g_get_moveDir));
    Utils.RegisterFunc(L, -2, "m_MoveEndEvent", new lua_CSFunction(DragMoveComponentWrap._g_get_m_MoveEndEvent));
    Utils.RegisterFunc(L, -1, "longPressTime", new lua_CSFunction(DragMoveComponentWrap._s_set_longPressTime));
    Utils.RegisterFunc(L, -1, "clickMoveSpd", new lua_CSFunction(DragMoveComponentWrap._s_set_clickMoveSpd));
    Utils.RegisterFunc(L, -1, "longPressMoveSpd", new lua_CSFunction(DragMoveComponentWrap._s_set_longPressMoveSpd));
    Utils.RegisterFunc(L, -1, "moveDir", new lua_CSFunction(DragMoveComponentWrap._s_set_moveDir));
    Utils.RegisterFunc(L, -1, "m_MoveEndEvent", new lua_CSFunction(DragMoveComponentWrap._s_set_m_MoveEndEvent));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(DragMoveComponentWrap.__CreateInstance), 1, 0, 0);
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
        DragMoveComponent o = new DragMoveComponent();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DragMoveComponent constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetMoveLinkObj(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragMoveComponent) objectTranslator.FastGetCSObj(L, 1)).SetMoveLinkObj((RectTransform) objectTranslator.GetObject(L, 2, typeof (RectTransform)));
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
      ((DragMoveComponent) objectTranslator.FastGetCSObj(L, 1)).OnPointerDown((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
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
      ((DragMoveComponent) objectTranslator.FastGetCSObj(L, 1)).OnPointerUp((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_longPressTime(IntPtr L)
  {
    try
    {
      DragMoveComponent csObj = (DragMoveComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.longPressTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_clickMoveSpd(IntPtr L)
  {
    try
    {
      DragMoveComponent csObj = (DragMoveComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.clickMoveSpd);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_longPressMoveSpd(IntPtr L)
  {
    try
    {
      DragMoveComponent csObj = (DragMoveComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.longPressMoveSpd);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_moveDir(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DragMoveComponent csObj = (DragMoveComponent) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector2(L, csObj.moveDir);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_m_MoveEndEvent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DragMoveComponent csObj = (DragMoveComponent) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.m_MoveEndEvent);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_longPressTime(IntPtr L)
  {
    try
    {
      ((DragMoveComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).longPressTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_clickMoveSpd(IntPtr L)
  {
    try
    {
      ((DragMoveComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).clickMoveSpd = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_longPressMoveSpd(IntPtr L)
  {
    try
    {
      ((DragMoveComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).longPressMoveSpd = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_moveDir(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DragMoveComponent csObj = (DragMoveComponent) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      csObj.moveDir = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_m_MoveEndEvent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DragMoveComponent) objectTranslator.FastGetCSObj(L, 1)).m_MoveEndEvent = objectTranslator.GetDelegate<InputUIEventMouseCallBack>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
