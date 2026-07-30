// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineUIMaskableGraphicWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineUIMaskableGraphicWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (MaskableGraphic);
    Utils.BeginObjectRegister(type, L, translator, 0, 6, 3, 3);
    Utils.RegisterFunc(L, -3, "GetModifiedMaterial", new lua_CSFunction(UnityEngineUIMaskableGraphicWrap._m_GetModifiedMaterial));
    Utils.RegisterFunc(L, -3, "Cull", new lua_CSFunction(UnityEngineUIMaskableGraphicWrap._m_Cull));
    Utils.RegisterFunc(L, -3, "SetClipRect", new lua_CSFunction(UnityEngineUIMaskableGraphicWrap._m_SetClipRect));
    Utils.RegisterFunc(L, -3, "SetClipSoftness", new lua_CSFunction(UnityEngineUIMaskableGraphicWrap._m_SetClipSoftness));
    Utils.RegisterFunc(L, -3, "RecalculateClipping", new lua_CSFunction(UnityEngineUIMaskableGraphicWrap._m_RecalculateClipping));
    Utils.RegisterFunc(L, -3, "RecalculateMasking", new lua_CSFunction(UnityEngineUIMaskableGraphicWrap._m_RecalculateMasking));
    Utils.RegisterFunc(L, -2, "onCullStateChanged", new lua_CSFunction(UnityEngineUIMaskableGraphicWrap._g_get_onCullStateChanged));
    Utils.RegisterFunc(L, -2, "maskable", new lua_CSFunction(UnityEngineUIMaskableGraphicWrap._g_get_maskable));
    Utils.RegisterFunc(L, -2, "isMaskingGraphic", new lua_CSFunction(UnityEngineUIMaskableGraphicWrap._g_get_isMaskingGraphic));
    Utils.RegisterFunc(L, -1, "onCullStateChanged", new lua_CSFunction(UnityEngineUIMaskableGraphicWrap._s_set_onCullStateChanged));
    Utils.RegisterFunc(L, -1, "maskable", new lua_CSFunction(UnityEngineUIMaskableGraphicWrap._s_set_maskable));
    Utils.RegisterFunc(L, -1, "isMaskingGraphic", new lua_CSFunction(UnityEngineUIMaskableGraphicWrap._s_set_isMaskingGraphic));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineUIMaskableGraphicWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "UnityEngine.UI.MaskableGraphic does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetModifiedMaterial(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material modifiedMaterial = ((MaskableGraphic) objectTranslator.FastGetCSObj(L, 1)).GetModifiedMaterial((Material) objectTranslator.GetObject(L, 2, typeof (Material)));
      objectTranslator.Push(L, (object) modifiedMaterial);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Cull(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MaskableGraphic csObj = (MaskableGraphic) objectTranslator.FastGetCSObj(L, 1);
      Rect v;
      objectTranslator.Get<Rect>(L, 2, out v);
      bool validRect = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
      csObj.Cull(v, validRect);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetClipRect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MaskableGraphic csObj = (MaskableGraphic) objectTranslator.FastGetCSObj(L, 1);
      Rect v;
      objectTranslator.Get<Rect>(L, 2, out v);
      bool validRect = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
      csObj.SetClipRect(v, validRect);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetClipSoftness(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MaskableGraphic csObj = (MaskableGraphic) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      csObj.SetClipSoftness(val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RecalculateClipping(IntPtr L)
  {
    try
    {
      ((MaskableGraphic) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RecalculateClipping();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RecalculateMasking(IntPtr L)
  {
    try
    {
      ((MaskableGraphic) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RecalculateMasking();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onCullStateChanged(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      MaskableGraphic csObj = (MaskableGraphic) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onCullStateChanged);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_maskable(IntPtr L)
  {
    try
    {
      MaskableGraphic csObj = (MaskableGraphic) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.maskable);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isMaskingGraphic(IntPtr L)
  {
    try
    {
      MaskableGraphic csObj = (MaskableGraphic) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isMaskingGraphic);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onCullStateChanged(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((MaskableGraphic) objectTranslator.FastGetCSObj(L, 1)).onCullStateChanged = (MaskableGraphic.CullStateChangedEvent) objectTranslator.GetObject(L, 2, typeof (MaskableGraphic.CullStateChangedEvent));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_maskable(IntPtr L)
  {
    try
    {
      ((MaskableGraphic) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).maskable = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_isMaskingGraphic(IntPtr L)
  {
    try
    {
      ((MaskableGraphic) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isMaskingGraphic = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
