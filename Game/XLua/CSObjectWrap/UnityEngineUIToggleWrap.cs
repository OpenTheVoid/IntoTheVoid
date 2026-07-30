// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineUIToggleWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineUIToggleWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Toggle);
    Utils.BeginObjectRegister(type, L, translator, 0, 6, 5, 5);
    Utils.RegisterFunc(L, -3, "Rebuild", new lua_CSFunction(UnityEngineUIToggleWrap._m_Rebuild));
    Utils.RegisterFunc(L, -3, "LayoutComplete", new lua_CSFunction(UnityEngineUIToggleWrap._m_LayoutComplete));
    Utils.RegisterFunc(L, -3, "GraphicUpdateComplete", new lua_CSFunction(UnityEngineUIToggleWrap._m_GraphicUpdateComplete));
    Utils.RegisterFunc(L, -3, "SetIsOnWithoutNotify", new lua_CSFunction(UnityEngineUIToggleWrap._m_SetIsOnWithoutNotify));
    Utils.RegisterFunc(L, -3, "OnPointerClick", new lua_CSFunction(UnityEngineUIToggleWrap._m_OnPointerClick));
    Utils.RegisterFunc(L, -3, "OnSubmit", new lua_CSFunction(UnityEngineUIToggleWrap._m_OnSubmit));
    Utils.RegisterFunc(L, -2, "group", new lua_CSFunction(UnityEngineUIToggleWrap._g_get_group));
    Utils.RegisterFunc(L, -2, "isOn", new lua_CSFunction(UnityEngineUIToggleWrap._g_get_isOn));
    Utils.RegisterFunc(L, -2, "toggleTransition", new lua_CSFunction(UnityEngineUIToggleWrap._g_get_toggleTransition));
    Utils.RegisterFunc(L, -2, "graphic", new lua_CSFunction(UnityEngineUIToggleWrap._g_get_graphic));
    Utils.RegisterFunc(L, -2, "onValueChanged", new lua_CSFunction(UnityEngineUIToggleWrap._g_get_onValueChanged));
    Utils.RegisterFunc(L, -1, "group", new lua_CSFunction(UnityEngineUIToggleWrap._s_set_group));
    Utils.RegisterFunc(L, -1, "isOn", new lua_CSFunction(UnityEngineUIToggleWrap._s_set_isOn));
    Utils.RegisterFunc(L, -1, "toggleTransition", new lua_CSFunction(UnityEngineUIToggleWrap._s_set_toggleTransition));
    Utils.RegisterFunc(L, -1, "graphic", new lua_CSFunction(UnityEngineUIToggleWrap._s_set_graphic));
    Utils.RegisterFunc(L, -1, "onValueChanged", new lua_CSFunction(UnityEngineUIToggleWrap._s_set_onValueChanged));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineUIToggleWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "UnityEngine.UI.Toggle does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Rebuild(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Toggle csObj = (Toggle) objectTranslator.FastGetCSObj(L, 1);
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
      ((Toggle) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LayoutComplete();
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
      ((Toggle) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GraphicUpdateComplete();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetIsOnWithoutNotify(IntPtr L)
  {
    try
    {
      ((Toggle) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetIsOnWithoutNotify(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnPointerClick(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Toggle) objectTranslator.FastGetCSObj(L, 1)).OnPointerClick((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnSubmit(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Toggle) objectTranslator.FastGetCSObj(L, 1)).OnSubmit((BaseEventData) objectTranslator.GetObject(L, 2, typeof (BaseEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_group(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Toggle csObj = (Toggle) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.group);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isOn(IntPtr L)
  {
    try
    {
      Toggle csObj = (Toggle) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isOn);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_toggleTransition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Toggle csObj = (Toggle) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.toggleTransition);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_graphic(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Toggle csObj = (Toggle) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.graphic);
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
      Toggle csObj = (Toggle) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onValueChanged);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_group(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Toggle) objectTranslator.FastGetCSObj(L, 1)).group = (ToggleGroup) objectTranslator.GetObject(L, 2, typeof (ToggleGroup));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_isOn(IntPtr L)
  {
    try
    {
      ((Toggle) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isOn = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_toggleTransition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Toggle csObj = (Toggle) objectTranslator.FastGetCSObj(L, 1);
      Toggle.ToggleTransition v;
      objectTranslator.Get<Toggle.ToggleTransition>(L, 2, out v);
      csObj.toggleTransition = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_graphic(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Toggle) objectTranslator.FastGetCSObj(L, 1)).graphic = (Graphic) objectTranslator.GetObject(L, 2, typeof (Graphic));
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
      ((Toggle) objectTranslator.FastGetCSObj(L, 1)).onValueChanged = (Toggle.ToggleEvent) objectTranslator.GetObject(L, 2, typeof (Toggle.ToggleEvent));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
