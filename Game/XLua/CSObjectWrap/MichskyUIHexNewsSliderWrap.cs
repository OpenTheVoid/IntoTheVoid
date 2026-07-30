// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.MichskyUIHexNewsSliderWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Michsky.UI.Hex;
using System;
using System.Collections.Generic;
using UnityEngine.Events;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class MichskyUIHexNewsSliderWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (NewsSlider);
    Utils.BeginObjectRegister(type, L, translator, 0, 6, 5, 5);
    Utils.RegisterFunc(L, -3, "AllowUpdate", new lua_CSFunction(MichskyUIHexNewsSliderWrap._m_AllowUpdate));
    Utils.RegisterFunc(L, -3, "CloseItem", new lua_CSFunction(MichskyUIHexNewsSliderWrap._m_CloseItem));
    Utils.RegisterFunc(L, -3, "ItemClickOpenWindow", new lua_CSFunction(MichskyUIHexNewsSliderWrap._m_ItemClickOpenWindow));
    Utils.RegisterFunc(L, -3, "InitItems", new lua_CSFunction(MichskyUIHexNewsSliderWrap._m_InitItems));
    Utils.RegisterFunc(L, -3, "GoPrevious", new lua_CSFunction(MichskyUIHexNewsSliderWrap._m_GoPrevious));
    Utils.RegisterFunc(L, -3, "GoNext", new lua_CSFunction(MichskyUIHexNewsSliderWrap._m_GoNext));
    Utils.RegisterFunc(L, -2, "items", new lua_CSFunction(MichskyUIHexNewsSliderWrap._g_get_items));
    Utils.RegisterFunc(L, -2, "allowUpdate", new lua_CSFunction(MichskyUIHexNewsSliderWrap._g_get_allowUpdate));
    Utils.RegisterFunc(L, -2, "useLocalization", new lua_CSFunction(MichskyUIHexNewsSliderWrap._g_get_useLocalization));
    Utils.RegisterFunc(L, -2, "sliderTimer", new lua_CSFunction(MichskyUIHexNewsSliderWrap._g_get_sliderTimer));
    Utils.RegisterFunc(L, -2, "itemClickEvent", new lua_CSFunction(MichskyUIHexNewsSliderWrap._g_get_itemClickEvent));
    Utils.RegisterFunc(L, -1, "items", new lua_CSFunction(MichskyUIHexNewsSliderWrap._s_set_items));
    Utils.RegisterFunc(L, -1, "allowUpdate", new lua_CSFunction(MichskyUIHexNewsSliderWrap._s_set_allowUpdate));
    Utils.RegisterFunc(L, -1, "useLocalization", new lua_CSFunction(MichskyUIHexNewsSliderWrap._s_set_useLocalization));
    Utils.RegisterFunc(L, -1, "sliderTimer", new lua_CSFunction(MichskyUIHexNewsSliderWrap._s_set_sliderTimer));
    Utils.RegisterFunc(L, -1, "itemClickEvent", new lua_CSFunction(MichskyUIHexNewsSliderWrap._s_set_itemClickEvent));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(MichskyUIHexNewsSliderWrap.__CreateInstance), 1, 0, 0);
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
        NewsSlider o = new NewsSlider();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Michsky.UI.Hex.NewsSlider constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AllowUpdate(IntPtr L)
  {
    try
    {
      ((NewsSlider) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AllowUpdate(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CloseItem(IntPtr L)
  {
    try
    {
      NewsSlider csObj = (NewsSlider) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int index = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        csObj.CloseItem(index);
        return 0;
      }
      if (num == 1)
      {
        csObj.CloseItem();
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Michsky.UI.Hex.NewsSlider.CloseItem!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ItemClickOpenWindow(IntPtr L)
  {
    try
    {
      ((NewsSlider) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ItemClickOpenWindow(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InitItems(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((NewsSlider) objectTranslator.FastGetCSObj(L, 1)).InitItems((List<NewsSlider.Item>) objectTranslator.GetObject(L, 2, typeof (List<NewsSlider.Item>)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GoPrevious(IntPtr L)
  {
    try
    {
      ((NewsSlider) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GoPrevious();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GoNext(IntPtr L)
  {
    try
    {
      ((NewsSlider) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GoNext();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_items(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      NewsSlider csObj = (NewsSlider) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.items);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_allowUpdate(IntPtr L)
  {
    try
    {
      NewsSlider csObj = (NewsSlider) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.allowUpdate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_useLocalization(IntPtr L)
  {
    try
    {
      NewsSlider csObj = (NewsSlider) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.useLocalization);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_sliderTimer(IntPtr L)
  {
    try
    {
      NewsSlider csObj = (NewsSlider) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.sliderTimer);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_itemClickEvent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      NewsSlider csObj = (NewsSlider) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.itemClickEvent);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_items(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((NewsSlider) objectTranslator.FastGetCSObj(L, 1)).items = (List<NewsSlider.Item>) objectTranslator.GetObject(L, 2, typeof (List<NewsSlider.Item>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_allowUpdate(IntPtr L)
  {
    try
    {
      ((NewsSlider) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).allowUpdate = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_useLocalization(IntPtr L)
  {
    try
    {
      ((NewsSlider) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useLocalization = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_sliderTimer(IntPtr L)
  {
    try
    {
      ((NewsSlider) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).sliderTimer = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_itemClickEvent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((NewsSlider) objectTranslator.FastGetCSObj(L, 1)).itemClickEvent = (UnityEvent<int>) objectTranslator.GetObject(L, 2, typeof (UnityEvent<int>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
