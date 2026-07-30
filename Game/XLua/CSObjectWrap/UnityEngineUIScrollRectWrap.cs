// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineUIScrollRectWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineUIScrollRectWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (ScrollRect);
    XLua.Utils.BeginObjectRegister(type, L, translator, 0, 17, 27, 20);
    XLua.Utils.RegisterFunc(L, -3, "Rebuild", new lua_CSFunction(UnityEngineUIScrollRectWrap._m_Rebuild));
    XLua.Utils.RegisterFunc(L, -3, "LayoutComplete", new lua_CSFunction(UnityEngineUIScrollRectWrap._m_LayoutComplete));
    XLua.Utils.RegisterFunc(L, -3, "GraphicUpdateComplete", new lua_CSFunction(UnityEngineUIScrollRectWrap._m_GraphicUpdateComplete));
    XLua.Utils.RegisterFunc(L, -3, "IsActive", new lua_CSFunction(UnityEngineUIScrollRectWrap._m_IsActive));
    XLua.Utils.RegisterFunc(L, -3, "StopMovement", new lua_CSFunction(UnityEngineUIScrollRectWrap._m_StopMovement));
    XLua.Utils.RegisterFunc(L, -3, "OnScroll", new lua_CSFunction(UnityEngineUIScrollRectWrap._m_OnScroll));
    XLua.Utils.RegisterFunc(L, -3, "OnInitializePotentialDrag", new lua_CSFunction(UnityEngineUIScrollRectWrap._m_OnInitializePotentialDrag));
    XLua.Utils.RegisterFunc(L, -3, "OnBeginDrag", new lua_CSFunction(UnityEngineUIScrollRectWrap._m_OnBeginDrag));
    XLua.Utils.RegisterFunc(L, -3, "OnEndDrag", new lua_CSFunction(UnityEngineUIScrollRectWrap._m_OnEndDrag));
    XLua.Utils.RegisterFunc(L, -3, "OnDrag", new lua_CSFunction(UnityEngineUIScrollRectWrap._m_OnDrag));
    XLua.Utils.RegisterFunc(L, -3, "CalculateLayoutInputHorizontal", new lua_CSFunction(UnityEngineUIScrollRectWrap._m_CalculateLayoutInputHorizontal));
    XLua.Utils.RegisterFunc(L, -3, "CalculateLayoutInputVertical", new lua_CSFunction(UnityEngineUIScrollRectWrap._m_CalculateLayoutInputVertical));
    XLua.Utils.RegisterFunc(L, -3, "SetLayoutHorizontal", new lua_CSFunction(UnityEngineUIScrollRectWrap._m_SetLayoutHorizontal));
    XLua.Utils.RegisterFunc(L, -3, "SetLayoutVertical", new lua_CSFunction(UnityEngineUIScrollRectWrap._m_SetLayoutVertical));
    XLua.Utils.RegisterFunc(L, -3, "DONormalizedPos", new lua_CSFunction(UnityEngineUIScrollRectWrap._m_DONormalizedPos));
    XLua.Utils.RegisterFunc(L, -3, "DOHorizontalNormalizedPos", new lua_CSFunction(UnityEngineUIScrollRectWrap._m_DOHorizontalNormalizedPos));
    XLua.Utils.RegisterFunc(L, -3, "DOVerticalNormalizedPos", new lua_CSFunction(UnityEngineUIScrollRectWrap._m_DOVerticalNormalizedPos));
    XLua.Utils.RegisterFunc(L, -2, "content", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_content));
    XLua.Utils.RegisterFunc(L, -2, "horizontal", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_horizontal));
    XLua.Utils.RegisterFunc(L, -2, "vertical", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_vertical));
    XLua.Utils.RegisterFunc(L, -2, "movementType", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_movementType));
    XLua.Utils.RegisterFunc(L, -2, "elasticity", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_elasticity));
    XLua.Utils.RegisterFunc(L, -2, "inertia", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_inertia));
    XLua.Utils.RegisterFunc(L, -2, "decelerationRate", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_decelerationRate));
    XLua.Utils.RegisterFunc(L, -2, "scrollSensitivity", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_scrollSensitivity));
    XLua.Utils.RegisterFunc(L, -2, "viewport", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_viewport));
    XLua.Utils.RegisterFunc(L, -2, "horizontalScrollbar", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_horizontalScrollbar));
    XLua.Utils.RegisterFunc(L, -2, "verticalScrollbar", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_verticalScrollbar));
    XLua.Utils.RegisterFunc(L, -2, "horizontalScrollbarVisibility", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_horizontalScrollbarVisibility));
    XLua.Utils.RegisterFunc(L, -2, "verticalScrollbarVisibility", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_verticalScrollbarVisibility));
    XLua.Utils.RegisterFunc(L, -2, "horizontalScrollbarSpacing", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_horizontalScrollbarSpacing));
    XLua.Utils.RegisterFunc(L, -2, "verticalScrollbarSpacing", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_verticalScrollbarSpacing));
    XLua.Utils.RegisterFunc(L, -2, "onValueChanged", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_onValueChanged));
    XLua.Utils.RegisterFunc(L, -2, "velocity", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_velocity));
    XLua.Utils.RegisterFunc(L, -2, "normalizedPosition", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_normalizedPosition));
    XLua.Utils.RegisterFunc(L, -2, "horizontalNormalizedPosition", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_horizontalNormalizedPosition));
    XLua.Utils.RegisterFunc(L, -2, "verticalNormalizedPosition", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_verticalNormalizedPosition));
    XLua.Utils.RegisterFunc(L, -2, "minWidth", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_minWidth));
    XLua.Utils.RegisterFunc(L, -2, "preferredWidth", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_preferredWidth));
    XLua.Utils.RegisterFunc(L, -2, "flexibleWidth", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_flexibleWidth));
    XLua.Utils.RegisterFunc(L, -2, "minHeight", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_minHeight));
    XLua.Utils.RegisterFunc(L, -2, "preferredHeight", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_preferredHeight));
    XLua.Utils.RegisterFunc(L, -2, "flexibleHeight", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_flexibleHeight));
    XLua.Utils.RegisterFunc(L, -2, "layoutPriority", new lua_CSFunction(UnityEngineUIScrollRectWrap._g_get_layoutPriority));
    XLua.Utils.RegisterFunc(L, -1, "content", new lua_CSFunction(UnityEngineUIScrollRectWrap._s_set_content));
    XLua.Utils.RegisterFunc(L, -1, "horizontal", new lua_CSFunction(UnityEngineUIScrollRectWrap._s_set_horizontal));
    XLua.Utils.RegisterFunc(L, -1, "vertical", new lua_CSFunction(UnityEngineUIScrollRectWrap._s_set_vertical));
    XLua.Utils.RegisterFunc(L, -1, "movementType", new lua_CSFunction(UnityEngineUIScrollRectWrap._s_set_movementType));
    XLua.Utils.RegisterFunc(L, -1, "elasticity", new lua_CSFunction(UnityEngineUIScrollRectWrap._s_set_elasticity));
    XLua.Utils.RegisterFunc(L, -1, "inertia", new lua_CSFunction(UnityEngineUIScrollRectWrap._s_set_inertia));
    XLua.Utils.RegisterFunc(L, -1, "decelerationRate", new lua_CSFunction(UnityEngineUIScrollRectWrap._s_set_decelerationRate));
    XLua.Utils.RegisterFunc(L, -1, "scrollSensitivity", new lua_CSFunction(UnityEngineUIScrollRectWrap._s_set_scrollSensitivity));
    XLua.Utils.RegisterFunc(L, -1, "viewport", new lua_CSFunction(UnityEngineUIScrollRectWrap._s_set_viewport));
    XLua.Utils.RegisterFunc(L, -1, "horizontalScrollbar", new lua_CSFunction(UnityEngineUIScrollRectWrap._s_set_horizontalScrollbar));
    XLua.Utils.RegisterFunc(L, -1, "verticalScrollbar", new lua_CSFunction(UnityEngineUIScrollRectWrap._s_set_verticalScrollbar));
    XLua.Utils.RegisterFunc(L, -1, "horizontalScrollbarVisibility", new lua_CSFunction(UnityEngineUIScrollRectWrap._s_set_horizontalScrollbarVisibility));
    XLua.Utils.RegisterFunc(L, -1, "verticalScrollbarVisibility", new lua_CSFunction(UnityEngineUIScrollRectWrap._s_set_verticalScrollbarVisibility));
    XLua.Utils.RegisterFunc(L, -1, "horizontalScrollbarSpacing", new lua_CSFunction(UnityEngineUIScrollRectWrap._s_set_horizontalScrollbarSpacing));
    XLua.Utils.RegisterFunc(L, -1, "verticalScrollbarSpacing", new lua_CSFunction(UnityEngineUIScrollRectWrap._s_set_verticalScrollbarSpacing));
    XLua.Utils.RegisterFunc(L, -1, "onValueChanged", new lua_CSFunction(UnityEngineUIScrollRectWrap._s_set_onValueChanged));
    XLua.Utils.RegisterFunc(L, -1, "velocity", new lua_CSFunction(UnityEngineUIScrollRectWrap._s_set_velocity));
    XLua.Utils.RegisterFunc(L, -1, "normalizedPosition", new lua_CSFunction(UnityEngineUIScrollRectWrap._s_set_normalizedPosition));
    XLua.Utils.RegisterFunc(L, -1, "horizontalNormalizedPosition", new lua_CSFunction(UnityEngineUIScrollRectWrap._s_set_horizontalNormalizedPosition));
    XLua.Utils.RegisterFunc(L, -1, "verticalNormalizedPosition", new lua_CSFunction(UnityEngineUIScrollRectWrap._s_set_verticalNormalizedPosition));
    XLua.Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineUIScrollRectWrap.__CreateInstance), 1, 0, 0);
    XLua.Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "UnityEngine.UI.ScrollRect does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Rebuild(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ScrollRect csObj = (ScrollRect) objectTranslator.FastGetCSObj(L, 1);
      CanvasUpdate v;
      objectTranslator.Get<CanvasUpdate>(L, 2, out v);
      csObj.Rebuild(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LayoutComplete(IntPtr L)
  {
    try
    {
      ((ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LayoutComplete();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GraphicUpdateComplete(IntPtr L)
  {
    try
    {
      ((ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GraphicUpdateComplete();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsActive(IntPtr L)
  {
    try
    {
      bool stackPos = ((UIBehaviour) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsActive();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StopMovement(IntPtr L)
  {
    try
    {
      ((ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StopMovement();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnScroll(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ScrollRect) objectTranslator.FastGetCSObj(L, 1)).OnScroll((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnInitializePotentialDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ScrollRect) objectTranslator.FastGetCSObj(L, 1)).OnInitializePotentialDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnBeginDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ScrollRect) objectTranslator.FastGetCSObj(L, 1)).OnBeginDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnEndDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ScrollRect) objectTranslator.FastGetCSObj(L, 1)).OnEndDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ScrollRect) objectTranslator.FastGetCSObj(L, 1)).OnDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalculateLayoutInputHorizontal(IntPtr L)
  {
    try
    {
      ((ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateLayoutInputHorizontal();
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
      ((ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateLayoutInputVertical();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLayoutHorizontal(IntPtr L)
  {
    try
    {
      ((ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetLayoutHorizontal();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLayoutVertical(IntPtr L)
  {
    try
    {
      ((ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetLayoutVertical();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DONormalizedPos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ScrollRect csObj = (ScrollRect) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<Vector2>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector2 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        Tweener o = csObj.DONormalizedPos(val, duration, snapping);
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
            Tweener o = csObj.DONormalizedPos(val, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.UI.ScrollRect.DONormalizedPos!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOHorizontalNormalizedPos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ScrollRect csObj = (ScrollRect) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        Tweener o = csObj.DOHorizontalNormalizedPos(endValue, duration, snapping);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
            Tweener o = csObj.DOHorizontalNormalizedPos(endValue, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.UI.ScrollRect.DOHorizontalNormalizedPos!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOVerticalNormalizedPos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ScrollRect csObj = (ScrollRect) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        Tweener o = csObj.DOVerticalNormalizedPos(endValue, duration, snapping);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
            Tweener o = csObj.DOVerticalNormalizedPos(endValue, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.UI.ScrollRect.DOVerticalNormalizedPos!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_content(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ScrollRect csObj = (ScrollRect) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.content);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_horizontal(IntPtr L)
  {
    try
    {
      ScrollRect csObj = (ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.horizontal);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_vertical(IntPtr L)
  {
    try
    {
      ScrollRect csObj = (ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.vertical);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_movementType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ScrollRect csObj = (ScrollRect) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.movementType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_elasticity(IntPtr L)
  {
    try
    {
      ScrollRect csObj = (ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.elasticity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_inertia(IntPtr L)
  {
    try
    {
      ScrollRect csObj = (ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.inertia);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_decelerationRate(IntPtr L)
  {
    try
    {
      ScrollRect csObj = (ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.decelerationRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_scrollSensitivity(IntPtr L)
  {
    try
    {
      ScrollRect csObj = (ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.scrollSensitivity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_viewport(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ScrollRect csObj = (ScrollRect) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.viewport);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_horizontalScrollbar(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ScrollRect csObj = (ScrollRect) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.horizontalScrollbar);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_verticalScrollbar(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ScrollRect csObj = (ScrollRect) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.verticalScrollbar);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_horizontalScrollbarVisibility(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ScrollRect csObj = (ScrollRect) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.horizontalScrollbarVisibility);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_verticalScrollbarVisibility(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ScrollRect csObj = (ScrollRect) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.verticalScrollbarVisibility);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_horizontalScrollbarSpacing(IntPtr L)
  {
    try
    {
      ScrollRect csObj = (ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.horizontalScrollbarSpacing);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_verticalScrollbarSpacing(IntPtr L)
  {
    try
    {
      ScrollRect csObj = (ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.verticalScrollbarSpacing);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onValueChanged(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ScrollRect csObj = (ScrollRect) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onValueChanged);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_velocity(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ScrollRect csObj = (ScrollRect) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector2(L, csObj.velocity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_normalizedPosition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ScrollRect csObj = (ScrollRect) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector2(L, csObj.normalizedPosition);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_horizontalNormalizedPosition(IntPtr L)
  {
    try
    {
      ScrollRect csObj = (ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.horizontalNormalizedPosition);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_verticalNormalizedPosition(IntPtr L)
  {
    try
    {
      ScrollRect csObj = (ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.verticalNormalizedPosition);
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
      ScrollRect csObj = (ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.minWidth);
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
      ScrollRect csObj = (ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.preferredWidth);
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
      ScrollRect csObj = (ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.flexibleWidth);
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
      ScrollRect csObj = (ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.minHeight);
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
      ScrollRect csObj = (ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.preferredHeight);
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
      ScrollRect csObj = (ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      ScrollRect csObj = (ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.layoutPriority);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_content(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ScrollRect) objectTranslator.FastGetCSObj(L, 1)).content = (RectTransform) objectTranslator.GetObject(L, 2, typeof (RectTransform));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_horizontal(IntPtr L)
  {
    try
    {
      ((ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).horizontal = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_vertical(IntPtr L)
  {
    try
    {
      ((ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).vertical = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_movementType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ScrollRect csObj = (ScrollRect) objectTranslator.FastGetCSObj(L, 1);
      ScrollRect.MovementType v;
      objectTranslator.Get<ScrollRect.MovementType>(L, 2, out v);
      csObj.movementType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_elasticity(IntPtr L)
  {
    try
    {
      ((ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).elasticity = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_inertia(IntPtr L)
  {
    try
    {
      ((ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).inertia = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_decelerationRate(IntPtr L)
  {
    try
    {
      ((ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).decelerationRate = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_scrollSensitivity(IntPtr L)
  {
    try
    {
      ((ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).scrollSensitivity = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_viewport(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ScrollRect) objectTranslator.FastGetCSObj(L, 1)).viewport = (RectTransform) objectTranslator.GetObject(L, 2, typeof (RectTransform));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_horizontalScrollbar(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ScrollRect) objectTranslator.FastGetCSObj(L, 1)).horizontalScrollbar = (Scrollbar) objectTranslator.GetObject(L, 2, typeof (Scrollbar));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_verticalScrollbar(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ScrollRect) objectTranslator.FastGetCSObj(L, 1)).verticalScrollbar = (Scrollbar) objectTranslator.GetObject(L, 2, typeof (Scrollbar));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_horizontalScrollbarVisibility(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ScrollRect csObj = (ScrollRect) objectTranslator.FastGetCSObj(L, 1);
      ScrollRect.ScrollbarVisibility v;
      objectTranslator.Get<ScrollRect.ScrollbarVisibility>(L, 2, out v);
      csObj.horizontalScrollbarVisibility = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_verticalScrollbarVisibility(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ScrollRect csObj = (ScrollRect) objectTranslator.FastGetCSObj(L, 1);
      ScrollRect.ScrollbarVisibility v;
      objectTranslator.Get<ScrollRect.ScrollbarVisibility>(L, 2, out v);
      csObj.verticalScrollbarVisibility = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_horizontalScrollbarSpacing(IntPtr L)
  {
    try
    {
      ((ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).horizontalScrollbarSpacing = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_verticalScrollbarSpacing(IntPtr L)
  {
    try
    {
      ((ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).verticalScrollbarSpacing = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onValueChanged(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ScrollRect) objectTranslator.FastGetCSObj(L, 1)).onValueChanged = (ScrollRect.ScrollRectEvent) objectTranslator.GetObject(L, 2, typeof (ScrollRect.ScrollRectEvent));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_velocity(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ScrollRect csObj = (ScrollRect) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      csObj.velocity = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_normalizedPosition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ScrollRect csObj = (ScrollRect) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      csObj.normalizedPosition = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_horizontalNormalizedPosition(IntPtr L)
  {
    try
    {
      ((ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).horizontalNormalizedPosition = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_verticalNormalizedPosition(IntPtr L)
  {
    try
    {
      ((ScrollRect) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).verticalNormalizedPosition = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
