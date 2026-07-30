// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineUIMaskWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineUIMaskWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Mask);
    Utils.BeginObjectRegister(type, L, translator, 0, 3, 3, 1);
    Utils.RegisterFunc(L, -3, "MaskEnabled", new lua_CSFunction(UnityEngineUIMaskWrap._m_MaskEnabled));
    Utils.RegisterFunc(L, -3, "IsRaycastLocationValid", new lua_CSFunction(UnityEngineUIMaskWrap._m_IsRaycastLocationValid));
    Utils.RegisterFunc(L, -3, "GetModifiedMaterial", new lua_CSFunction(UnityEngineUIMaskWrap._m_GetModifiedMaterial));
    Utils.RegisterFunc(L, -2, "rectTransform", new lua_CSFunction(UnityEngineUIMaskWrap._g_get_rectTransform));
    Utils.RegisterFunc(L, -2, "showMaskGraphic", new lua_CSFunction(UnityEngineUIMaskWrap._g_get_showMaskGraphic));
    Utils.RegisterFunc(L, -2, "graphic", new lua_CSFunction(UnityEngineUIMaskWrap._g_get_graphic));
    Utils.RegisterFunc(L, -1, "showMaskGraphic", new lua_CSFunction(UnityEngineUIMaskWrap._s_set_showMaskGraphic));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineUIMaskWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "UnityEngine.UI.Mask does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_MaskEnabled(IntPtr L)
  {
    try
    {
      bool stackPos = ((Mask) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MaskEnabled();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsRaycastLocationValid(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Mask csObj = (Mask) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      Camera eventCamera = (Camera) objectTranslator.GetObject(L, 3, typeof (Camera));
      bool stackPos = csObj.IsRaycastLocationValid(val, eventCamera);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetModifiedMaterial(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material modifiedMaterial = ((Mask) objectTranslator.FastGetCSObj(L, 1)).GetModifiedMaterial((Material) objectTranslator.GetObject(L, 2, typeof (Material)));
      objectTranslator.Push(L, (object) modifiedMaterial);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_rectTransform(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Mask csObj = (Mask) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.rectTransform);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_showMaskGraphic(IntPtr L)
  {
    try
    {
      Mask csObj = (Mask) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.showMaskGraphic);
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
      Mask csObj = (Mask) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.graphic);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_showMaskGraphic(IntPtr L)
  {
    try
    {
      ((Mask) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).showMaskGraphic = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
