// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UGUIToolWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UGUIToolWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (UGUITool);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UGUIToolWrap.__CreateInstance), 10, 9, 8);
    Utils.RegisterFunc(L, -4, "SetScreen", new lua_CSFunction(UGUIToolWrap._m_SetScreen_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsHitUI", new lua_CSFunction(UGUIToolWrap._m_IsHitUI_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsClickGameObject", new lua_CSFunction(UGUIToolWrap._m_IsClickGameObject_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetImageSprite", new lua_CSFunction(UGUIToolWrap._m_SetImageSprite_xlua_st_));
    Utils.RegisterFunc(L, -4, "ScreenOriginType", new lua_CSFunction(UGUIToolWrap._m_ScreenOriginType_xlua_st_));
    Utils.RegisterFunc(L, -4, "ScreenPointToLocalPoint", new lua_CSFunction(UGUIToolWrap._m_ScreenPointToLocalPoint_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetUGUIForScreenPos", new lua_CSFunction(UGUIToolWrap._m_GetUGUIForScreenPos_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetRTSize", new lua_CSFunction(UGUIToolWrap._m_GetRTSize_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetPlatformRTSize", new lua_CSFunction(UGUIToolWrap._m_GetPlatformRTSize_xlua_st_));
    Utils.RegisterFunc(L, -2, "adapterRoot", new lua_CSFunction(UGUIToolWrap._g_get_adapterRoot));
    Utils.RegisterFunc(L, -2, "PixelZoom", new lua_CSFunction(UGUIToolWrap._g_get_PixelZoom));
    Utils.RegisterFunc(L, -2, "SpecialAdaptRadio", new lua_CSFunction(UGUIToolWrap._g_get_SpecialAdaptRadio));
    Utils.RegisterFunc(L, -2, "SpecialAdaptRadioLeft", new lua_CSFunction(UGUIToolWrap._g_get_SpecialAdaptRadioLeft));
    Utils.RegisterFunc(L, -2, "SpecialAdaptRadioRight", new lua_CSFunction(UGUIToolWrap._g_get_SpecialAdaptRadioRight));
    Utils.RegisterFunc(L, -2, "SpecialGuildAdaptRadio", new lua_CSFunction(UGUIToolWrap._g_get_SpecialGuildAdaptRadio));
    Utils.RegisterFunc(L, -2, "ScreenOriginIsLeftDown", new lua_CSFunction(UGUIToolWrap._g_get_ScreenOriginIsLeftDown));
    Utils.RegisterFunc(L, -2, "canvasWidth", new lua_CSFunction(UGUIToolWrap._g_get_canvasWidth));
    Utils.RegisterFunc(L, -2, "canvasHeight", new lua_CSFunction(UGUIToolWrap._g_get_canvasHeight));
    Utils.RegisterFunc(L, -1, "PixelZoom", new lua_CSFunction(UGUIToolWrap._s_set_PixelZoom));
    Utils.RegisterFunc(L, -1, "SpecialAdaptRadio", new lua_CSFunction(UGUIToolWrap._s_set_SpecialAdaptRadio));
    Utils.RegisterFunc(L, -1, "SpecialAdaptRadioLeft", new lua_CSFunction(UGUIToolWrap._s_set_SpecialAdaptRadioLeft));
    Utils.RegisterFunc(L, -1, "SpecialAdaptRadioRight", new lua_CSFunction(UGUIToolWrap._s_set_SpecialAdaptRadioRight));
    Utils.RegisterFunc(L, -1, "SpecialGuildAdaptRadio", new lua_CSFunction(UGUIToolWrap._s_set_SpecialGuildAdaptRadio));
    Utils.RegisterFunc(L, -1, "ScreenOriginIsLeftDown", new lua_CSFunction(UGUIToolWrap._s_set_ScreenOriginIsLeftDown));
    Utils.RegisterFunc(L, -1, "canvasWidth", new lua_CSFunction(UGUIToolWrap._s_set_canvasWidth));
    Utils.RegisterFunc(L, -1, "canvasHeight", new lua_CSFunction(UGUIToolWrap._s_set_canvasHeight));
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
        UGUITool o = new UGUITool();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UGUITool constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetScreen_xlua_st_(IntPtr L)
  {
    try
    {
      UGUITool.SetScreen(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsHitUI_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = UGUITool.IsHitUI();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsClickGameObject_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = UGUITool.IsClickGameObject((GameObject) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (GameObject)));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetImageSprite_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 3 && objectTranslator.Assignable<Image>(L, 1) && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        Image img = (Image) objectTranslator.GetObject(L, 1, typeof (Image));
        string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        string name = str;
        int num2 = flag ? 1 : 0;
        UGUITool.SetImageSprite(img, name, num2 != 0);
        return 0;
      }
      if (num1 == 2)
      {
        if (objectTranslator.Assignable<Image>(L, 1))
        {
          if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
          {
            if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
              goto label_8;
          }
          UGUITool.SetImageSprite((Image) objectTranslator.GetObject(L, 1, typeof (Image)), XLua.LuaDLL.Lua.lua_tostring(L, 2));
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_8:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UGUITool.SetImageSprite!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ScreenOriginType_xlua_st_(IntPtr L)
  {
    try
    {
      UGUITool.ScreenOriginType();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ScreenPointToLocalPoint_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform root = (RectTransform) objectTranslator.GetObject(L, 1, typeof (RectTransform));
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      Camera camera = (Camera) objectTranslator.GetObject(L, 3, typeof (Camera));
      Vector2 finalPos;
      bool localPoint = UGUITool.ScreenPointToLocalPoint(root, val, camera, out finalPos);
      XLua.LuaDLL.Lua.lua_pushboolean(L, localPoint);
      objectTranslator.PushUnityEngineVector2(L, finalPos);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUGUIForScreenPos_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val;
      objectTranslator.Get(L, 1, out val);
      Vector2 uguiForScreenPos = UGUITool.GetUGUIForScreenPos(val);
      objectTranslator.PushUnityEngineVector2(L, uguiForScreenPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRTSize_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector2 rtSize = UGUITool.GetRTSize((RectTransform) objectTranslator.GetObject(L, 1, typeof (RectTransform)));
      objectTranslator.PushUnityEngineVector2(L, rtSize);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPlatformRTSize_xlua_st_(IntPtr L)
  {
    try
    {
      int w;
      int h;
      UGUITool.GetPlatformRTSize(out w, out h);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, w);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, h);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_adapterRoot(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) UGUITool.adapterRoot);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PixelZoom(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) UGUITool.PixelZoom);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SpecialAdaptRadio(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) UGUITool.SpecialAdaptRadio);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SpecialAdaptRadioLeft(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) UGUITool.SpecialAdaptRadioLeft);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SpecialAdaptRadioRight(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) UGUITool.SpecialAdaptRadioRight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SpecialGuildAdaptRadio(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) UGUITool.SpecialGuildAdaptRadio);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ScreenOriginIsLeftDown(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, UGUITool.ScreenOriginIsLeftDown);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_canvasWidth(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.xlua_pushinteger(L, UGUITool.canvasWidth);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_canvasHeight(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.xlua_pushinteger(L, UGUITool.canvasHeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_PixelZoom(IntPtr L)
  {
    try
    {
      UGUITool.PixelZoom = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SpecialAdaptRadio(IntPtr L)
  {
    try
    {
      UGUITool.SpecialAdaptRadio = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SpecialAdaptRadioLeft(IntPtr L)
  {
    try
    {
      UGUITool.SpecialAdaptRadioLeft = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SpecialAdaptRadioRight(IntPtr L)
  {
    try
    {
      UGUITool.SpecialAdaptRadioRight = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SpecialGuildAdaptRadio(IntPtr L)
  {
    try
    {
      UGUITool.SpecialGuildAdaptRadio = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ScreenOriginIsLeftDown(IntPtr L)
  {
    try
    {
      UGUITool.ScreenOriginIsLeftDown = XLua.LuaDLL.Lua.lua_toboolean(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_canvasWidth(IntPtr L)
  {
    try
    {
      UGUITool.canvasWidth = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_canvasHeight(IntPtr L)
  {
    try
    {
      UGUITool.canvasHeight = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
