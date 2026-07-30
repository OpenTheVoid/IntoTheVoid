// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.OneTouchDrawLineComponentWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class OneTouchDrawLineComponentWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (OneTouchDrawLineComponent);
    Utils.BeginObjectRegister(type, L, translator, 0, 5, 4, 4);
    Utils.RegisterFunc(L, -3, "Init", new lua_CSFunction(OneTouchDrawLineComponentWrap._m_Init));
    Utils.RegisterFunc(L, -3, "Clear", new lua_CSFunction(OneTouchDrawLineComponentWrap._m_Clear));
    Utils.RegisterFunc(L, -3, "SetPoints", new lua_CSFunction(OneTouchDrawLineComponentWrap._m_SetPoints));
    Utils.RegisterFunc(L, -3, "Dispose", new lua_CSFunction(OneTouchDrawLineComponentWrap._m_Dispose));
    Utils.RegisterFunc(L, -3, "PlayImageLineAnim", new lua_CSFunction(OneTouchDrawLineComponentWrap._m_PlayImageLineAnim));
    Utils.RegisterFunc(L, -2, "line", new lua_CSFunction(OneTouchDrawLineComponentWrap._g_get_line));
    Utils.RegisterFunc(L, -2, "corner", new lua_CSFunction(OneTouchDrawLineComponentWrap._g_get_corner));
    Utils.RegisterFunc(L, -2, "head", new lua_CSFunction(OneTouchDrawLineComponentWrap._g_get_head));
    Utils.RegisterFunc(L, -2, "halfWidth", new lua_CSFunction(OneTouchDrawLineComponentWrap._g_get_halfWidth));
    Utils.RegisterFunc(L, -1, "line", new lua_CSFunction(OneTouchDrawLineComponentWrap._s_set_line));
    Utils.RegisterFunc(L, -1, "corner", new lua_CSFunction(OneTouchDrawLineComponentWrap._s_set_corner));
    Utils.RegisterFunc(L, -1, "head", new lua_CSFunction(OneTouchDrawLineComponentWrap._s_set_head));
    Utils.RegisterFunc(L, -1, "halfWidth", new lua_CSFunction(OneTouchDrawLineComponentWrap._s_set_halfWidth));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(OneTouchDrawLineComponentWrap.__CreateInstance), 1, 0, 0);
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
        OneTouchDrawLineComponent o = new OneTouchDrawLineComponent();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to OneTouchDrawLineComponent constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Init(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      OneTouchDrawLineComponent csObj = (OneTouchDrawLineComponent) objectTranslator.FastGetCSObj(L, 1);
      Color val;
      objectTranslator.Get(L, 2, out val);
      float halfWidth = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      csObj.Init(val, halfWidth);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clear(IntPtr L)
  {
    try
    {
      ((OneTouchDrawLineComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetPoints(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((OneTouchDrawLineComponent) objectTranslator.FastGetCSObj(L, 1)).SetPoints(objectTranslator.GetParams<float>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Dispose(IntPtr L)
  {
    try
    {
      ((OneTouchDrawLineComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PlayImageLineAnim(IntPtr L)
  {
    try
    {
      ((OneTouchDrawLineComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PlayImageLineAnim(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_line(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      OneTouchDrawLineComponent csObj = (OneTouchDrawLineComponent) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.line);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_corner(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      OneTouchDrawLineComponent csObj = (OneTouchDrawLineComponent) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.corner);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_head(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      OneTouchDrawLineComponent csObj = (OneTouchDrawLineComponent) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.head);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_halfWidth(IntPtr L)
  {
    try
    {
      OneTouchDrawLineComponent csObj = (OneTouchDrawLineComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.halfWidth);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_line(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((OneTouchDrawLineComponent) objectTranslator.FastGetCSObj(L, 1)).line = (Image) objectTranslator.GetObject(L, 2, typeof (Image));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_corner(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((OneTouchDrawLineComponent) objectTranslator.FastGetCSObj(L, 1)).corner = (Image) objectTranslator.GetObject(L, 2, typeof (Image));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_head(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((OneTouchDrawLineComponent) objectTranslator.FastGetCSObj(L, 1)).head = (Image) objectTranslator.GetObject(L, 2, typeof (Image));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_halfWidth(IntPtr L)
  {
    try
    {
      ((OneTouchDrawLineComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).halfWidth = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
