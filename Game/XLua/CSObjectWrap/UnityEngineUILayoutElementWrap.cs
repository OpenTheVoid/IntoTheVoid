// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineUILayoutElementWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System;
using UnityEngine;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineUILayoutElementWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (LayoutElement);
    XLua.Utils.BeginObjectRegister(type, L, translator, 0, 5, 8, 8);
    XLua.Utils.RegisterFunc(L, -3, "CalculateLayoutInputHorizontal", new lua_CSFunction(UnityEngineUILayoutElementWrap._m_CalculateLayoutInputHorizontal));
    XLua.Utils.RegisterFunc(L, -3, "CalculateLayoutInputVertical", new lua_CSFunction(UnityEngineUILayoutElementWrap._m_CalculateLayoutInputVertical));
    XLua.Utils.RegisterFunc(L, -3, "DOFlexibleSize", new lua_CSFunction(UnityEngineUILayoutElementWrap._m_DOFlexibleSize));
    XLua.Utils.RegisterFunc(L, -3, "DOMinSize", new lua_CSFunction(UnityEngineUILayoutElementWrap._m_DOMinSize));
    XLua.Utils.RegisterFunc(L, -3, "DOPreferredSize", new lua_CSFunction(UnityEngineUILayoutElementWrap._m_DOPreferredSize));
    XLua.Utils.RegisterFunc(L, -2, "ignoreLayout", new lua_CSFunction(UnityEngineUILayoutElementWrap._g_get_ignoreLayout));
    XLua.Utils.RegisterFunc(L, -2, "minWidth", new lua_CSFunction(UnityEngineUILayoutElementWrap._g_get_minWidth));
    XLua.Utils.RegisterFunc(L, -2, "minHeight", new lua_CSFunction(UnityEngineUILayoutElementWrap._g_get_minHeight));
    XLua.Utils.RegisterFunc(L, -2, "preferredWidth", new lua_CSFunction(UnityEngineUILayoutElementWrap._g_get_preferredWidth));
    XLua.Utils.RegisterFunc(L, -2, "preferredHeight", new lua_CSFunction(UnityEngineUILayoutElementWrap._g_get_preferredHeight));
    XLua.Utils.RegisterFunc(L, -2, "flexibleWidth", new lua_CSFunction(UnityEngineUILayoutElementWrap._g_get_flexibleWidth));
    XLua.Utils.RegisterFunc(L, -2, "flexibleHeight", new lua_CSFunction(UnityEngineUILayoutElementWrap._g_get_flexibleHeight));
    XLua.Utils.RegisterFunc(L, -2, "layoutPriority", new lua_CSFunction(UnityEngineUILayoutElementWrap._g_get_layoutPriority));
    XLua.Utils.RegisterFunc(L, -1, "ignoreLayout", new lua_CSFunction(UnityEngineUILayoutElementWrap._s_set_ignoreLayout));
    XLua.Utils.RegisterFunc(L, -1, "minWidth", new lua_CSFunction(UnityEngineUILayoutElementWrap._s_set_minWidth));
    XLua.Utils.RegisterFunc(L, -1, "minHeight", new lua_CSFunction(UnityEngineUILayoutElementWrap._s_set_minHeight));
    XLua.Utils.RegisterFunc(L, -1, "preferredWidth", new lua_CSFunction(UnityEngineUILayoutElementWrap._s_set_preferredWidth));
    XLua.Utils.RegisterFunc(L, -1, "preferredHeight", new lua_CSFunction(UnityEngineUILayoutElementWrap._s_set_preferredHeight));
    XLua.Utils.RegisterFunc(L, -1, "flexibleWidth", new lua_CSFunction(UnityEngineUILayoutElementWrap._s_set_flexibleWidth));
    XLua.Utils.RegisterFunc(L, -1, "flexibleHeight", new lua_CSFunction(UnityEngineUILayoutElementWrap._s_set_flexibleHeight));
    XLua.Utils.RegisterFunc(L, -1, "layoutPriority", new lua_CSFunction(UnityEngineUILayoutElementWrap._s_set_layoutPriority));
    XLua.Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineUILayoutElementWrap.__CreateInstance), 1, 0, 0);
    XLua.Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "UnityEngine.UI.LayoutElement does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalculateLayoutInputHorizontal(IntPtr L)
  {
    try
    {
      ((LayoutElement) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateLayoutInputHorizontal();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalculateLayoutInputVertical(IntPtr L)
  {
    try
    {
      ((LayoutElement) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateLayoutInputVertical();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOFlexibleSize(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LayoutElement csObj = (LayoutElement) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<Vector2>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector2 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        TweenerCore<Vector2, Vector2, VectorOptions> o = csObj.DOFlexibleSize(val, duration, snapping);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<Vector2>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            Vector2 val;
            objectTranslator.Get(L, 2, out val);
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
            TweenerCore<Vector2, Vector2, VectorOptions> o = csObj.DOFlexibleSize(val, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.UI.LayoutElement.DOFlexibleSize!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOMinSize(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LayoutElement csObj = (LayoutElement) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<Vector2>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector2 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        TweenerCore<Vector2, Vector2, VectorOptions> o = csObj.DOMinSize(val, duration, snapping);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<Vector2>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            Vector2 val;
            objectTranslator.Get(L, 2, out val);
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
            TweenerCore<Vector2, Vector2, VectorOptions> o = csObj.DOMinSize(val, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.UI.LayoutElement.DOMinSize!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPreferredSize(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LayoutElement csObj = (LayoutElement) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<Vector2>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector2 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        TweenerCore<Vector2, Vector2, VectorOptions> o = csObj.DOPreferredSize(val, duration, snapping);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<Vector2>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            Vector2 val;
            objectTranslator.Get(L, 2, out val);
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
            TweenerCore<Vector2, Vector2, VectorOptions> o = csObj.DOPreferredSize(val, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.UI.LayoutElement.DOPreferredSize!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ignoreLayout(IntPtr L)
  {
    try
    {
      LayoutElement csObj = (LayoutElement) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.ignoreLayout);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_minWidth(IntPtr L)
  {
    try
    {
      LayoutElement csObj = (LayoutElement) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.minWidth);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_minHeight(IntPtr L)
  {
    try
    {
      LayoutElement csObj = (LayoutElement) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.minHeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_preferredWidth(IntPtr L)
  {
    try
    {
      LayoutElement csObj = (LayoutElement) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.preferredWidth);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_preferredHeight(IntPtr L)
  {
    try
    {
      LayoutElement csObj = (LayoutElement) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.preferredHeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_flexibleWidth(IntPtr L)
  {
    try
    {
      LayoutElement csObj = (LayoutElement) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.flexibleWidth);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_flexibleHeight(IntPtr L)
  {
    try
    {
      LayoutElement csObj = (LayoutElement) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.flexibleHeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_layoutPriority(IntPtr L)
  {
    try
    {
      LayoutElement csObj = (LayoutElement) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.layoutPriority);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ignoreLayout(IntPtr L)
  {
    try
    {
      ((LayoutElement) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ignoreLayout = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_minWidth(IntPtr L)
  {
    try
    {
      ((LayoutElement) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).minWidth = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_minHeight(IntPtr L)
  {
    try
    {
      ((LayoutElement) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).minHeight = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_preferredWidth(IntPtr L)
  {
    try
    {
      ((LayoutElement) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).preferredWidth = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_preferredHeight(IntPtr L)
  {
    try
    {
      ((LayoutElement) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).preferredHeight = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_flexibleWidth(IntPtr L)
  {
    try
    {
      ((LayoutElement) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).flexibleWidth = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_flexibleHeight(IntPtr L)
  {
    try
    {
      ((LayoutElement) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).flexibleHeight = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_layoutPriority(IntPtr L)
  {
    try
    {
      ((LayoutElement) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).layoutPriority = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
