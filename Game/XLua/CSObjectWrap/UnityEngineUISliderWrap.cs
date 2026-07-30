// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineUISliderWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineUISliderWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Slider);
    XLua.Utils.BeginObjectRegister(type, L, translator, 0, 14, 9, 9);
    XLua.Utils.RegisterFunc(L, -3, "SetValueWithoutNotify", new lua_CSFunction(UnityEngineUISliderWrap._m_SetValueWithoutNotify));
    XLua.Utils.RegisterFunc(L, -3, "Rebuild", new lua_CSFunction(UnityEngineUISliderWrap._m_Rebuild));
    XLua.Utils.RegisterFunc(L, -3, "LayoutComplete", new lua_CSFunction(UnityEngineUISliderWrap._m_LayoutComplete));
    XLua.Utils.RegisterFunc(L, -3, "GraphicUpdateComplete", new lua_CSFunction(UnityEngineUISliderWrap._m_GraphicUpdateComplete));
    XLua.Utils.RegisterFunc(L, -3, "OnPointerDown", new lua_CSFunction(UnityEngineUISliderWrap._m_OnPointerDown));
    XLua.Utils.RegisterFunc(L, -3, "OnDrag", new lua_CSFunction(UnityEngineUISliderWrap._m_OnDrag));
    XLua.Utils.RegisterFunc(L, -3, "OnMove", new lua_CSFunction(UnityEngineUISliderWrap._m_OnMove));
    XLua.Utils.RegisterFunc(L, -3, "FindSelectableOnLeft", new lua_CSFunction(UnityEngineUISliderWrap._m_FindSelectableOnLeft));
    XLua.Utils.RegisterFunc(L, -3, "FindSelectableOnRight", new lua_CSFunction(UnityEngineUISliderWrap._m_FindSelectableOnRight));
    XLua.Utils.RegisterFunc(L, -3, "FindSelectableOnUp", new lua_CSFunction(UnityEngineUISliderWrap._m_FindSelectableOnUp));
    XLua.Utils.RegisterFunc(L, -3, "FindSelectableOnDown", new lua_CSFunction(UnityEngineUISliderWrap._m_FindSelectableOnDown));
    XLua.Utils.RegisterFunc(L, -3, "OnInitializePotentialDrag", new lua_CSFunction(UnityEngineUISliderWrap._m_OnInitializePotentialDrag));
    XLua.Utils.RegisterFunc(L, -3, "SetDirection", new lua_CSFunction(UnityEngineUISliderWrap._m_SetDirection));
    XLua.Utils.RegisterFunc(L, -3, "DOValue", new lua_CSFunction(UnityEngineUISliderWrap._m_DOValue));
    XLua.Utils.RegisterFunc(L, -2, "fillRect", new lua_CSFunction(UnityEngineUISliderWrap._g_get_fillRect));
    XLua.Utils.RegisterFunc(L, -2, "handleRect", new lua_CSFunction(UnityEngineUISliderWrap._g_get_handleRect));
    XLua.Utils.RegisterFunc(L, -2, "direction", new lua_CSFunction(UnityEngineUISliderWrap._g_get_direction));
    XLua.Utils.RegisterFunc(L, -2, "minValue", new lua_CSFunction(UnityEngineUISliderWrap._g_get_minValue));
    XLua.Utils.RegisterFunc(L, -2, "maxValue", new lua_CSFunction(UnityEngineUISliderWrap._g_get_maxValue));
    XLua.Utils.RegisterFunc(L, -2, "wholeNumbers", new lua_CSFunction(UnityEngineUISliderWrap._g_get_wholeNumbers));
    XLua.Utils.RegisterFunc(L, -2, "value", new lua_CSFunction(UnityEngineUISliderWrap._g_get_value));
    XLua.Utils.RegisterFunc(L, -2, "normalizedValue", new lua_CSFunction(UnityEngineUISliderWrap._g_get_normalizedValue));
    XLua.Utils.RegisterFunc(L, -2, "onValueChanged", new lua_CSFunction(UnityEngineUISliderWrap._g_get_onValueChanged));
    XLua.Utils.RegisterFunc(L, -1, "fillRect", new lua_CSFunction(UnityEngineUISliderWrap._s_set_fillRect));
    XLua.Utils.RegisterFunc(L, -1, "handleRect", new lua_CSFunction(UnityEngineUISliderWrap._s_set_handleRect));
    XLua.Utils.RegisterFunc(L, -1, "direction", new lua_CSFunction(UnityEngineUISliderWrap._s_set_direction));
    XLua.Utils.RegisterFunc(L, -1, "minValue", new lua_CSFunction(UnityEngineUISliderWrap._s_set_minValue));
    XLua.Utils.RegisterFunc(L, -1, "maxValue", new lua_CSFunction(UnityEngineUISliderWrap._s_set_maxValue));
    XLua.Utils.RegisterFunc(L, -1, "wholeNumbers", new lua_CSFunction(UnityEngineUISliderWrap._s_set_wholeNumbers));
    XLua.Utils.RegisterFunc(L, -1, "value", new lua_CSFunction(UnityEngineUISliderWrap._s_set_value));
    XLua.Utils.RegisterFunc(L, -1, "normalizedValue", new lua_CSFunction(UnityEngineUISliderWrap._s_set_normalizedValue));
    XLua.Utils.RegisterFunc(L, -1, "onValueChanged", new lua_CSFunction(UnityEngineUISliderWrap._s_set_onValueChanged));
    XLua.Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineUISliderWrap.__CreateInstance), 1, 0, 0);
    XLua.Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "UnityEngine.UI.Slider does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetValueWithoutNotify(IntPtr L)
  {
    try
    {
      ((Slider) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetValueWithoutNotify((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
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
      Slider csObj = (Slider) objectTranslator.FastGetCSObj(L, 1);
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
      ((Slider) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LayoutComplete();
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
      ((Slider) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GraphicUpdateComplete();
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
  private static int _m_OnDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Slider) objectTranslator.FastGetCSObj(L, 1)).OnDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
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
      ((Slider) objectTranslator.FastGetCSObj(L, 1)).OnInitializePotentialDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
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
      Slider csObj = (Slider) objectTranslator.FastGetCSObj(L, 1);
      Slider.Direction v;
      objectTranslator.Get<Slider.Direction>(L, 2, out v);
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
  private static int _m_DOValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Slider csObj = (Slider) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        TweenerCore<float, float, FloatOptions> o = csObj.DOValue(endValue, duration, snapping);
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
            TweenerCore<float, float, FloatOptions> o = csObj.DOValue(endValue, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.UI.Slider.DOValue!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fillRect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Slider csObj = (Slider) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.fillRect);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_handleRect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Slider csObj = (Slider) objectTranslator.FastGetCSObj(L, 1);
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
      Slider csObj = (Slider) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.direction);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_minValue(IntPtr L)
  {
    try
    {
      Slider csObj = (Slider) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.minValue);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_maxValue(IntPtr L)
  {
    try
    {
      Slider csObj = (Slider) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.maxValue);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_wholeNumbers(IntPtr L)
  {
    try
    {
      Slider csObj = (Slider) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.wholeNumbers);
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
      Slider csObj = (Slider) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.value);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_normalizedValue(IntPtr L)
  {
    try
    {
      Slider csObj = (Slider) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.normalizedValue);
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
      Slider csObj = (Slider) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onValueChanged);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_fillRect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Slider) objectTranslator.FastGetCSObj(L, 1)).fillRect = (RectTransform) objectTranslator.GetObject(L, 2, typeof (RectTransform));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_handleRect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Slider) objectTranslator.FastGetCSObj(L, 1)).handleRect = (RectTransform) objectTranslator.GetObject(L, 2, typeof (RectTransform));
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
      Slider csObj = (Slider) objectTranslator.FastGetCSObj(L, 1);
      Slider.Direction v;
      objectTranslator.Get<Slider.Direction>(L, 2, out v);
      csObj.direction = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_minValue(IntPtr L)
  {
    try
    {
      ((Slider) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).minValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_maxValue(IntPtr L)
  {
    try
    {
      ((Slider) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).maxValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_wholeNumbers(IntPtr L)
  {
    try
    {
      ((Slider) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).wholeNumbers = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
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
      ((Slider) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).value = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_normalizedValue(IntPtr L)
  {
    try
    {
      ((Slider) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).normalizedValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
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
      ((Slider) objectTranslator.FastGetCSObj(L, 1)).onValueChanged = (Slider.SliderEvent) objectTranslator.GetObject(L, 2, typeof (Slider.SliderEvent));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
