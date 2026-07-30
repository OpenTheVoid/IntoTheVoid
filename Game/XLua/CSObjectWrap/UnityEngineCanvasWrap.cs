// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineCanvasWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineCanvasWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Canvas);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 20, 14);
    Utils.RegisterFunc(L, -2, "renderMode", new lua_CSFunction(UnityEngineCanvasWrap._g_get_renderMode));
    Utils.RegisterFunc(L, -2, "isRootCanvas", new lua_CSFunction(UnityEngineCanvasWrap._g_get_isRootCanvas));
    Utils.RegisterFunc(L, -2, "pixelRect", new lua_CSFunction(UnityEngineCanvasWrap._g_get_pixelRect));
    Utils.RegisterFunc(L, -2, "scaleFactor", new lua_CSFunction(UnityEngineCanvasWrap._g_get_scaleFactor));
    Utils.RegisterFunc(L, -2, "referencePixelsPerUnit", new lua_CSFunction(UnityEngineCanvasWrap._g_get_referencePixelsPerUnit));
    Utils.RegisterFunc(L, -2, "overridePixelPerfect", new lua_CSFunction(UnityEngineCanvasWrap._g_get_overridePixelPerfect));
    Utils.RegisterFunc(L, -2, "pixelPerfect", new lua_CSFunction(UnityEngineCanvasWrap._g_get_pixelPerfect));
    Utils.RegisterFunc(L, -2, "planeDistance", new lua_CSFunction(UnityEngineCanvasWrap._g_get_planeDistance));
    Utils.RegisterFunc(L, -2, "renderOrder", new lua_CSFunction(UnityEngineCanvasWrap._g_get_renderOrder));
    Utils.RegisterFunc(L, -2, "overrideSorting", new lua_CSFunction(UnityEngineCanvasWrap._g_get_overrideSorting));
    Utils.RegisterFunc(L, -2, "sortingOrder", new lua_CSFunction(UnityEngineCanvasWrap._g_get_sortingOrder));
    Utils.RegisterFunc(L, -2, "targetDisplay", new lua_CSFunction(UnityEngineCanvasWrap._g_get_targetDisplay));
    Utils.RegisterFunc(L, -2, "sortingLayerID", new lua_CSFunction(UnityEngineCanvasWrap._g_get_sortingLayerID));
    Utils.RegisterFunc(L, -2, "cachedSortingLayerValue", new lua_CSFunction(UnityEngineCanvasWrap._g_get_cachedSortingLayerValue));
    Utils.RegisterFunc(L, -2, "additionalShaderChannels", new lua_CSFunction(UnityEngineCanvasWrap._g_get_additionalShaderChannels));
    Utils.RegisterFunc(L, -2, "sortingLayerName", new lua_CSFunction(UnityEngineCanvasWrap._g_get_sortingLayerName));
    Utils.RegisterFunc(L, -2, "rootCanvas", new lua_CSFunction(UnityEngineCanvasWrap._g_get_rootCanvas));
    Utils.RegisterFunc(L, -2, "renderingDisplaySize", new lua_CSFunction(UnityEngineCanvasWrap._g_get_renderingDisplaySize));
    Utils.RegisterFunc(L, -2, "worldCamera", new lua_CSFunction(UnityEngineCanvasWrap._g_get_worldCamera));
    Utils.RegisterFunc(L, -2, "normalizedSortingGridSize", new lua_CSFunction(UnityEngineCanvasWrap._g_get_normalizedSortingGridSize));
    Utils.RegisterFunc(L, -1, "renderMode", new lua_CSFunction(UnityEngineCanvasWrap._s_set_renderMode));
    Utils.RegisterFunc(L, -1, "scaleFactor", new lua_CSFunction(UnityEngineCanvasWrap._s_set_scaleFactor));
    Utils.RegisterFunc(L, -1, "referencePixelsPerUnit", new lua_CSFunction(UnityEngineCanvasWrap._s_set_referencePixelsPerUnit));
    Utils.RegisterFunc(L, -1, "overridePixelPerfect", new lua_CSFunction(UnityEngineCanvasWrap._s_set_overridePixelPerfect));
    Utils.RegisterFunc(L, -1, "pixelPerfect", new lua_CSFunction(UnityEngineCanvasWrap._s_set_pixelPerfect));
    Utils.RegisterFunc(L, -1, "planeDistance", new lua_CSFunction(UnityEngineCanvasWrap._s_set_planeDistance));
    Utils.RegisterFunc(L, -1, "overrideSorting", new lua_CSFunction(UnityEngineCanvasWrap._s_set_overrideSorting));
    Utils.RegisterFunc(L, -1, "sortingOrder", new lua_CSFunction(UnityEngineCanvasWrap._s_set_sortingOrder));
    Utils.RegisterFunc(L, -1, "targetDisplay", new lua_CSFunction(UnityEngineCanvasWrap._s_set_targetDisplay));
    Utils.RegisterFunc(L, -1, "sortingLayerID", new lua_CSFunction(UnityEngineCanvasWrap._s_set_sortingLayerID));
    Utils.RegisterFunc(L, -1, "additionalShaderChannels", new lua_CSFunction(UnityEngineCanvasWrap._s_set_additionalShaderChannels));
    Utils.RegisterFunc(L, -1, "sortingLayerName", new lua_CSFunction(UnityEngineCanvasWrap._s_set_sortingLayerName));
    Utils.RegisterFunc(L, -1, "worldCamera", new lua_CSFunction(UnityEngineCanvasWrap._s_set_worldCamera));
    Utils.RegisterFunc(L, -1, "normalizedSortingGridSize", new lua_CSFunction(UnityEngineCanvasWrap._s_set_normalizedSortingGridSize));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineCanvasWrap.__CreateInstance), 6, 0, 0);
    Utils.RegisterFunc(L, -4, "GetDefaultCanvasMaterial", new lua_CSFunction(UnityEngineCanvasWrap._m_GetDefaultCanvasMaterial_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetETC1SupportedCanvasMaterial", new lua_CSFunction(UnityEngineCanvasWrap._m_GetETC1SupportedCanvasMaterial_xlua_st_));
    Utils.RegisterFunc(L, -4, "ForceUpdateCanvases", new lua_CSFunction(UnityEngineCanvasWrap._m_ForceUpdateCanvases_xlua_st_));
    Utils.RegisterFunc(L, -4, "preWillRenderCanvases", new lua_CSFunction(UnityEngineCanvasWrap._e_preWillRenderCanvases));
    Utils.RegisterFunc(L, -4, "willRenderCanvases", new lua_CSFunction(UnityEngineCanvasWrap._e_willRenderCanvases));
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
        Canvas o = new Canvas();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Canvas constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetDefaultCanvasMaterial_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material defaultCanvasMaterial = Canvas.GetDefaultCanvasMaterial();
      IntPtr L1 = L;
      Material o = defaultCanvasMaterial;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetETC1SupportedCanvasMaterial_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material supportedCanvasMaterial = Canvas.GetETC1SupportedCanvasMaterial();
      IntPtr L1 = L;
      Material o = supportedCanvasMaterial;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ForceUpdateCanvases_xlua_st_(IntPtr L)
  {
    try
    {
      Canvas.ForceUpdateCanvases();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_renderMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Canvas csObj = (Canvas) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.renderMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isRootCanvas(IntPtr L)
  {
    try
    {
      Canvas csObj = (Canvas) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isRootCanvas);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_pixelRect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Canvas csObj = (Canvas) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.pixelRect);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_scaleFactor(IntPtr L)
  {
    try
    {
      Canvas csObj = (Canvas) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.scaleFactor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_referencePixelsPerUnit(IntPtr L)
  {
    try
    {
      Canvas csObj = (Canvas) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.referencePixelsPerUnit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_overridePixelPerfect(IntPtr L)
  {
    try
    {
      Canvas csObj = (Canvas) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.overridePixelPerfect);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_pixelPerfect(IntPtr L)
  {
    try
    {
      Canvas csObj = (Canvas) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.pixelPerfect);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_planeDistance(IntPtr L)
  {
    try
    {
      Canvas csObj = (Canvas) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.planeDistance);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_renderOrder(IntPtr L)
  {
    try
    {
      Canvas csObj = (Canvas) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.renderOrder);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_overrideSorting(IntPtr L)
  {
    try
    {
      Canvas csObj = (Canvas) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.overrideSorting);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_sortingOrder(IntPtr L)
  {
    try
    {
      Canvas csObj = (Canvas) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.sortingOrder);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_targetDisplay(IntPtr L)
  {
    try
    {
      Canvas csObj = (Canvas) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.targetDisplay);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_sortingLayerID(IntPtr L)
  {
    try
    {
      Canvas csObj = (Canvas) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.sortingLayerID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_cachedSortingLayerValue(IntPtr L)
  {
    try
    {
      Canvas csObj = (Canvas) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.cachedSortingLayerValue);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_additionalShaderChannels(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Canvas csObj = (Canvas) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.additionalShaderChannels);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_sortingLayerName(IntPtr L)
  {
    try
    {
      Canvas csObj = (Canvas) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.sortingLayerName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_rootCanvas(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Canvas csObj = (Canvas) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.rootCanvas);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_renderingDisplaySize(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Canvas csObj = (Canvas) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector2(L, csObj.renderingDisplaySize);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_worldCamera(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Canvas csObj = (Canvas) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.worldCamera);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_normalizedSortingGridSize(IntPtr L)
  {
    try
    {
      Canvas csObj = (Canvas) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.normalizedSortingGridSize);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_renderMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Canvas csObj = (Canvas) objectTranslator.FastGetCSObj(L, 1);
      RenderMode v;
      objectTranslator.Get<RenderMode>(L, 2, out v);
      csObj.renderMode = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_scaleFactor(IntPtr L)
  {
    try
    {
      ((Canvas) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).scaleFactor = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_referencePixelsPerUnit(IntPtr L)
  {
    try
    {
      ((Canvas) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).referencePixelsPerUnit = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_overridePixelPerfect(IntPtr L)
  {
    try
    {
      ((Canvas) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).overridePixelPerfect = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_pixelPerfect(IntPtr L)
  {
    try
    {
      ((Canvas) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).pixelPerfect = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_planeDistance(IntPtr L)
  {
    try
    {
      ((Canvas) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).planeDistance = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_overrideSorting(IntPtr L)
  {
    try
    {
      ((Canvas) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).overrideSorting = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_sortingOrder(IntPtr L)
  {
    try
    {
      ((Canvas) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).sortingOrder = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_targetDisplay(IntPtr L)
  {
    try
    {
      ((Canvas) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).targetDisplay = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_sortingLayerID(IntPtr L)
  {
    try
    {
      ((Canvas) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).sortingLayerID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_additionalShaderChannels(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Canvas csObj = (Canvas) objectTranslator.FastGetCSObj(L, 1);
      AdditionalCanvasShaderChannels v;
      objectTranslator.Get<AdditionalCanvasShaderChannels>(L, 2, out v);
      csObj.additionalShaderChannels = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_sortingLayerName(IntPtr L)
  {
    try
    {
      ((Canvas) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).sortingLayerName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_worldCamera(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Canvas) objectTranslator.FastGetCSObj(L, 1)).worldCamera = (Camera) objectTranslator.GetObject(L, 2, typeof (Camera));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_normalizedSortingGridSize(IntPtr L)
  {
    try
    {
      ((Canvas) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).normalizedSortingGridSize = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _e_preWillRenderCanvases(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      IntPtr L1 = L;
      Canvas.WillRenderCanvases willRenderCanvases = objectTranslator.GetDelegate<Canvas.WillRenderCanvases>(L1, 2);
      if (willRenderCanvases == null)
        return XLua.LuaDLL.Lua.luaL_error(L, "#2 need UnityEngine.Canvas.WillRenderCanvases!");
      if (num == 2 && XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "+"))
      {
        Canvas.preWillRenderCanvases += willRenderCanvases;
        return 0;
      }
      if (num == 2)
      {
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "-"))
        {
          Canvas.preWillRenderCanvases -= willRenderCanvases;
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Canvas.preWillRenderCanvases!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _e_willRenderCanvases(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      IntPtr L1 = L;
      Canvas.WillRenderCanvases willRenderCanvases = objectTranslator.GetDelegate<Canvas.WillRenderCanvases>(L1, 2);
      if (willRenderCanvases == null)
        return XLua.LuaDLL.Lua.luaL_error(L, "#2 need UnityEngine.Canvas.WillRenderCanvases!");
      if (num == 2 && XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "+"))
      {
        Canvas.willRenderCanvases += willRenderCanvases;
        return 0;
      }
      if (num == 2)
      {
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "-"))
        {
          Canvas.willRenderCanvases -= willRenderCanvases;
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Canvas.willRenderCanvases!");
  }
}
