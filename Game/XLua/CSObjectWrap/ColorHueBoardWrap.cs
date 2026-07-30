// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ColorHueBoardWrap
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

public class ColorHueBoardWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (ColorHueBoard);
    Utils.BeginObjectRegister(type, L, translator, 0, 11, 2, 2);
    Utils.RegisterFunc(L, -3, "AddColorChangedHander", new lua_CSFunction(ColorHueBoardWrap._m_AddColorChangedHander));
    Utils.RegisterFunc(L, -3, "ClearColorChangedHander", new lua_CSFunction(ColorHueBoardWrap._m_ClearColorChangedHander));
    Utils.RegisterFunc(L, -3, "InitDefaultClr", new lua_CSFunction(ColorHueBoardWrap._m_InitDefaultClr));
    Utils.RegisterFunc(L, -3, "SetColorPanel", new lua_CSFunction(ColorHueBoardWrap._m_SetColorPanel));
    Utils.RegisterFunc(L, -3, "SetColorSlider", new lua_CSFunction(ColorHueBoardWrap._m_SetColorSlider));
    Utils.RegisterFunc(L, -3, "CalcArrayPixelColor", new lua_CSFunction(ColorHueBoardWrap._m_CalcArrayPixelColor));
    Utils.RegisterFunc(L, -3, "CalcArrayPixelValueColor", new lua_CSFunction(ColorHueBoardWrap._m_CalcArrayPixelValueColor));
    Utils.RegisterFunc(L, -3, "GetColorByPosition", new lua_CSFunction(ColorHueBoardWrap._m_GetColorByPosition));
    Utils.RegisterFunc(L, -3, "GetClampPosition", new lua_CSFunction(ColorHueBoardWrap._m_GetClampPosition));
    Utils.RegisterFunc(L, -3, "OnPointerClick", new lua_CSFunction(ColorHueBoardWrap._m_OnPointerClick));
    Utils.RegisterFunc(L, -3, "OnDrag", new lua_CSFunction(ColorHueBoardWrap._m_OnDrag));
    Utils.RegisterFunc(L, -2, "circleRect", new lua_CSFunction(ColorHueBoardWrap._g_get_circleRect));
    Utils.RegisterFunc(L, -2, "valueSlider", new lua_CSFunction(ColorHueBoardWrap._g_get_valueSlider));
    Utils.RegisterFunc(L, -1, "circleRect", new lua_CSFunction(ColorHueBoardWrap._s_set_circleRect));
    Utils.RegisterFunc(L, -1, "valueSlider", new lua_CSFunction(ColorHueBoardWrap._s_set_valueSlider));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ColorHueBoardWrap.__CreateInstance), 1, 0, 0);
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
        ColorHueBoard o = new ColorHueBoard();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to ColorHueBoard constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddColorChangedHander(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ColorHueBoard) objectTranslator.FastGetCSObj(L, 1)).AddColorChangedHander(objectTranslator.GetDelegate<Action<Color>>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClearColorChangedHander(IntPtr L)
  {
    try
    {
      ((ColorHueBoard) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearColorChangedHander();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InitDefaultClr(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ColorHueBoard csObj = (ColorHueBoard) objectTranslator.FastGetCSObj(L, 1);
      Color val;
      objectTranslator.Get(L, 2, out val);
      csObj.InitDefaultClr(val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetColorPanel(IntPtr L)
  {
    try
    {
      ((ColorHueBoard) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetColorPanel();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetColorSlider(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ColorHueBoard csObj = (ColorHueBoard) objectTranslator.FastGetCSObj(L, 1);
      Color val;
      objectTranslator.Get(L, 2, out val);
      csObj.SetColorSlider(val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalcArrayPixelColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Color[] o = ((ColorHueBoard) objectTranslator.FastGetCSObj(L, 1)).CalcArrayPixelColor();
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalcArrayPixelValueColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ColorHueBoard csObj = (ColorHueBoard) objectTranslator.FastGetCSObj(L, 1);
      Color val;
      objectTranslator.Get(L, 2, out val);
      Color[] o = csObj.CalcArrayPixelValueColor(val);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetColorByPosition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ColorHueBoard csObj = (ColorHueBoard) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      Color colorByPosition = csObj.GetColorByPosition(val);
      objectTranslator.PushUnityEngineColor(L, colorByPosition);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetClampPosition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ColorHueBoard csObj = (ColorHueBoard) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      Vector2 clampPosition = csObj.GetClampPosition(val);
      objectTranslator.PushUnityEngineVector2(L, clampPosition);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnPointerClick(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ColorHueBoard) objectTranslator.FastGetCSObj(L, 1)).OnPointerClick((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ColorHueBoard) objectTranslator.FastGetCSObj(L, 1)).OnDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_circleRect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ColorHueBoard csObj = (ColorHueBoard) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.circleRect);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_valueSlider(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ColorHueBoard csObj = (ColorHueBoard) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.valueSlider);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_circleRect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ColorHueBoard) objectTranslator.FastGetCSObj(L, 1)).circleRect = (RectTransform) objectTranslator.GetObject(L, 2, typeof (RectTransform));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_valueSlider(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ColorHueBoard) objectTranslator.FastGetCSObj(L, 1)).valueSlider = (Slider) objectTranslator.GetObject(L, 2, typeof (Slider));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
