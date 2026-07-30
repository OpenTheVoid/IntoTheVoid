// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineUIScrollbarWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineUIScrollbarWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Scrollbar);
    Utils.BeginObjectRegister(type, L, translator, 0, 15, 6, 6);
    Utils.RegisterFunc(L, -3, "SetValueWithoutNotify", new lua_CSFunction(UnityEngineUIScrollbarWrap._m_SetValueWithoutNotify));
    Utils.RegisterFunc(L, -3, "Rebuild", new lua_CSFunction(UnityEngineUIScrollbarWrap._m_Rebuild));
    Utils.RegisterFunc(L, -3, "LayoutComplete", new lua_CSFunction(UnityEngineUIScrollbarWrap._m_LayoutComplete));
    Utils.RegisterFunc(L, -3, "GraphicUpdateComplete", new lua_CSFunction(UnityEngineUIScrollbarWrap._m_GraphicUpdateComplete));
    Utils.RegisterFunc(L, -3, "OnBeginDrag", new lua_CSFunction(UnityEngineUIScrollbarWrap._m_OnBeginDrag));
    Utils.RegisterFunc(L, -3, "OnDrag", new lua_CSFunction(UnityEngineUIScrollbarWrap._m_OnDrag));
    Utils.RegisterFunc(L, -3, "OnPointerDown", new lua_CSFunction(UnityEngineUIScrollbarWrap._m_OnPointerDown));
    Utils.RegisterFunc(L, -3, "OnPointerUp", new lua_CSFunction(UnityEngineUIScrollbarWrap._m_OnPointerUp));
    Utils.RegisterFunc(L, -3, "OnMove", new lua_CSFunction(UnityEngineUIScrollbarWrap._m_OnMove));
    Utils.RegisterFunc(L, -3, "FindSelectableOnLeft", new lua_CSFunction(UnityEngineUIScrollbarWrap._m_FindSelectableOnLeft));
    Utils.RegisterFunc(L, -3, "FindSelectableOnRight", new lua_CSFunction(UnityEngineUIScrollbarWrap._m_FindSelectableOnRight));
    Utils.RegisterFunc(L, -3, "FindSelectableOnUp", new lua_CSFunction(UnityEngineUIScrollbarWrap._m_FindSelectableOnUp));
    Utils.RegisterFunc(L, -3, "FindSelectableOnDown", new lua_CSFunction(UnityEngineUIScrollbarWrap._m_FindSelectableOnDown));
    Utils.RegisterFunc(L, -3, "OnInitializePotentialDrag", new lua_CSFunction(UnityEngineUIScrollbarWrap._m_OnInitializePotentialDrag));
    Utils.RegisterFunc(L, -3, "SetDirection", new lua_CSFunction(UnityEngineUIScrollbarWrap._m_SetDirection));
    Utils.RegisterFunc(L, -2, "handleRect", new lua_CSFunction(UnityEngineUIScrollbarWrap._g_get_handleRect));
    Utils.RegisterFunc(L, -2, "direction", new lua_CSFunction(UnityEngineUIScrollbarWrap._g_get_direction));
    Utils.RegisterFunc(L, -2, "value", new lua_CSFunction(UnityEngineUIScrollbarWrap._g_get_value));
    Utils.RegisterFunc(L, -2, "size", new lua_CSFunction(UnityEngineUIScrollbarWrap._g_get_size));
    Utils.RegisterFunc(L, -2, "numberOfSteps", new lua_CSFunction(UnityEngineUIScrollbarWrap._g_get_numberOfSteps));
    Utils.RegisterFunc(L, -2, "onValueChanged", new lua_CSFunction(UnityEngineUIScrollbarWrap._g_get_onValueChanged));
    Utils.RegisterFunc(L, -1, "handleRect", new lua_CSFunction(UnityEngineUIScrollbarWrap._s_set_handleRect));
    Utils.RegisterFunc(L, -1, "direction", new lua_CSFunction(UnityEngineUIScrollbarWrap._s_set_direction));
    Utils.RegisterFunc(L, -1, "value", new lua_CSFunction(UnityEngineUIScrollbarWrap._s_set_value));
    Utils.RegisterFunc(L, -1, "size", new lua_CSFunction(UnityEngineUIScrollbarWrap._s_set_size));
    Utils.RegisterFunc(L, -1, "numberOfSteps", new lua_CSFunction(UnityEngineUIScrollbarWrap._s_set_numberOfSteps));
    Utils.RegisterFunc(L, -1, "onValueChanged", new lua_CSFunction(UnityEngineUIScrollbarWrap._s_set_onValueChanged));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineUIScrollbarWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "UnityEngine.UI.Scrollbar does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetValueWithoutNotify(IntPtr L)
  {
    try
    {
      ((Scrollbar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetValueWithoutNotify((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Rebuild(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Scrollbar csObj = (Scrollbar) objectTranslator.FastGetCSObj(L, 1);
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
      ((Scrollbar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LayoutComplete();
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
      ((Scrollbar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GraphicUpdateComplete();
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
      ((Scrollbar) objectTranslator.FastGetCSObj(L, 1)).OnBeginDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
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
      ((Scrollbar) objectTranslator.FastGetCSObj(L, 1)).OnDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnPointerDown(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Selectable) objectTranslator.FastGetCSObj(L, 1)).OnPointerDown((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnPointerUp(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Selectable) objectTranslator.FastGetCSObj(L, 1)).OnPointerUp((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnMove(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Selectable) objectTranslator.FastGetCSObj(L, 1)).OnMove((AxisEventData) objectTranslator.GetObject(L, 2, typeof (AxisEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindSelectableOnLeft(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Selectable selectableOnLeft = ((Selectable) objectTranslator.FastGetCSObj(L, 1)).FindSelectableOnLeft();
      objectTranslator.Push(L, (object) selectableOnLeft);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindSelectableOnRight(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Selectable selectableOnRight = ((Selectable) objectTranslator.FastGetCSObj(L, 1)).FindSelectableOnRight();
      objectTranslator.Push(L, (object) selectableOnRight);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindSelectableOnUp(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Selectable selectableOnUp = ((Selectable) objectTranslator.FastGetCSObj(L, 1)).FindSelectableOnUp();
      objectTranslator.Push(L, (object) selectableOnUp);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindSelectableOnDown(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Selectable selectableOnDown = ((Selectable) objectTranslator.FastGetCSObj(L, 1)).FindSelectableOnDown();
      objectTranslator.Push(L, (object) selectableOnDown);
      return 1;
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
      ((Scrollbar) objectTranslator.FastGetCSObj(L, 1)).OnInitializePotentialDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetDirection(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Scrollbar csObj = (Scrollbar) objectTranslator.FastGetCSObj(L, 1);
      Scrollbar.Direction v;
      objectTranslator.Get<Scrollbar.Direction>(L, 2, out v);
      bool includeRectLayouts = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
      csObj.SetDirection(v, includeRectLayouts);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_handleRect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Scrollbar csObj = (Scrollbar) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.handleRect);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_direction(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Scrollbar csObj = (Scrollbar) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.direction);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_value(IntPtr L)
  {
    try
    {
      Scrollbar csObj = (Scrollbar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.value);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_size(IntPtr L)
  {
    try
    {
      Scrollbar csObj = (Scrollbar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.size);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_numberOfSteps(IntPtr L)
  {
    try
    {
      Scrollbar csObj = (Scrollbar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.numberOfSteps);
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
      Scrollbar csObj = (Scrollbar) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onValueChanged);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_handleRect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Scrollbar) objectTranslator.FastGetCSObj(L, 1)).handleRect = (RectTransform) objectTranslator.GetObject(L, 2, typeof (RectTransform));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_direction(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Scrollbar csObj = (Scrollbar) objectTranslator.FastGetCSObj(L, 1);
      Scrollbar.Direction v;
      objectTranslator.Get<Scrollbar.Direction>(L, 2, out v);
      csObj.direction = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_value(IntPtr L)
  {
    try
    {
      ((Scrollbar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).value = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_size(IntPtr L)
  {
    try
    {
      ((Scrollbar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).size = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_numberOfSteps(IntPtr L)
  {
    try
    {
      ((Scrollbar) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).numberOfSteps = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((Scrollbar) objectTranslator.FastGetCSObj(L, 1)).onValueChanged = (Scrollbar.ScrollEvent) objectTranslator.GetObject(L, 2, typeof (Scrollbar.ScrollEvent));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
