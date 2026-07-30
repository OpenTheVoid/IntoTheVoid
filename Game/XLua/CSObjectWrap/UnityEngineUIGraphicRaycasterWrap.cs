// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineUIGraphicRaycasterWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineUIGraphicRaycasterWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (GraphicRaycaster);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 6, 3);
    Utils.RegisterFunc(L, -3, "Raycast", new lua_CSFunction(UnityEngineUIGraphicRaycasterWrap._m_Raycast));
    Utils.RegisterFunc(L, -2, "sortOrderPriority", new lua_CSFunction(UnityEngineUIGraphicRaycasterWrap._g_get_sortOrderPriority));
    Utils.RegisterFunc(L, -2, "renderOrderPriority", new lua_CSFunction(UnityEngineUIGraphicRaycasterWrap._g_get_renderOrderPriority));
    Utils.RegisterFunc(L, -2, "ignoreReversedGraphics", new lua_CSFunction(UnityEngineUIGraphicRaycasterWrap._g_get_ignoreReversedGraphics));
    Utils.RegisterFunc(L, -2, "blockingObjects", new lua_CSFunction(UnityEngineUIGraphicRaycasterWrap._g_get_blockingObjects));
    Utils.RegisterFunc(L, -2, "blockingMask", new lua_CSFunction(UnityEngineUIGraphicRaycasterWrap._g_get_blockingMask));
    Utils.RegisterFunc(L, -2, "eventCamera", new lua_CSFunction(UnityEngineUIGraphicRaycasterWrap._g_get_eventCamera));
    Utils.RegisterFunc(L, -1, "ignoreReversedGraphics", new lua_CSFunction(UnityEngineUIGraphicRaycasterWrap._s_set_ignoreReversedGraphics));
    Utils.RegisterFunc(L, -1, "blockingObjects", new lua_CSFunction(UnityEngineUIGraphicRaycasterWrap._s_set_blockingObjects));
    Utils.RegisterFunc(L, -1, "blockingMask", new lua_CSFunction(UnityEngineUIGraphicRaycasterWrap._s_set_blockingMask));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineUIGraphicRaycasterWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "UnityEngine.UI.GraphicRaycaster does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Raycast(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BaseRaycaster) objectTranslator.FastGetCSObj(L, 1)).Raycast((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)), (List<RaycastResult>) objectTranslator.GetObject(L, 3, typeof (List<RaycastResult>)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_sortOrderPriority(IntPtr L)
  {
    try
    {
      GraphicRaycaster csObj = (GraphicRaycaster) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.sortOrderPriority);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_renderOrderPriority(IntPtr L)
  {
    try
    {
      GraphicRaycaster csObj = (GraphicRaycaster) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.renderOrderPriority);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ignoreReversedGraphics(IntPtr L)
  {
    try
    {
      GraphicRaycaster csObj = (GraphicRaycaster) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.ignoreReversedGraphics);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_blockingObjects(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GraphicRaycaster csObj = (GraphicRaycaster) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.blockingObjects);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_blockingMask(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GraphicRaycaster csObj = (GraphicRaycaster) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.blockingMask);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_eventCamera(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GraphicRaycaster csObj = (GraphicRaycaster) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.eventCamera);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ignoreReversedGraphics(IntPtr L)
  {
    try
    {
      ((GraphicRaycaster) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ignoreReversedGraphics = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_blockingObjects(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GraphicRaycaster csObj = (GraphicRaycaster) objectTranslator.FastGetCSObj(L, 1);
      GraphicRaycaster.BlockingObjects v;
      objectTranslator.Get<GraphicRaycaster.BlockingObjects>(L, 2, out v);
      csObj.blockingObjects = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_blockingMask(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GraphicRaycaster csObj = (GraphicRaycaster) objectTranslator.FastGetCSObj(L, 1);
      LayerMask v;
      objectTranslator.Get<LayerMask>(L, 2, out v);
      csObj.blockingMask = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
