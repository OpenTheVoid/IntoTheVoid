// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineRendererWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineRendererWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Renderer);
    Utils.BeginObjectRegister(type, L, translator, 0, 8, 31 /*0x1F*/, 27);
    Utils.RegisterFunc(L, -3, "ResetBounds", new lua_CSFunction(UnityEngineRendererWrap._m_ResetBounds));
    Utils.RegisterFunc(L, -3, "ResetLocalBounds", new lua_CSFunction(UnityEngineRendererWrap._m_ResetLocalBounds));
    Utils.RegisterFunc(L, -3, "HasPropertyBlock", new lua_CSFunction(UnityEngineRendererWrap._m_HasPropertyBlock));
    Utils.RegisterFunc(L, -3, "SetPropertyBlock", new lua_CSFunction(UnityEngineRendererWrap._m_SetPropertyBlock));
    Utils.RegisterFunc(L, -3, "GetPropertyBlock", new lua_CSFunction(UnityEngineRendererWrap._m_GetPropertyBlock));
    Utils.RegisterFunc(L, -3, "GetMaterials", new lua_CSFunction(UnityEngineRendererWrap._m_GetMaterials));
    Utils.RegisterFunc(L, -3, "GetSharedMaterials", new lua_CSFunction(UnityEngineRendererWrap._m_GetSharedMaterials));
    Utils.RegisterFunc(L, -3, "GetClosestReflectionProbes", new lua_CSFunction(UnityEngineRendererWrap._m_GetClosestReflectionProbes));
    Utils.RegisterFunc(L, -2, "bounds", new lua_CSFunction(UnityEngineRendererWrap._g_get_bounds));
    Utils.RegisterFunc(L, -2, "localBounds", new lua_CSFunction(UnityEngineRendererWrap._g_get_localBounds));
    Utils.RegisterFunc(L, -2, "enabled", new lua_CSFunction(UnityEngineRendererWrap._g_get_enabled));
    Utils.RegisterFunc(L, -2, "isVisible", new lua_CSFunction(UnityEngineRendererWrap._g_get_isVisible));
    Utils.RegisterFunc(L, -2, "shadowCastingMode", new lua_CSFunction(UnityEngineRendererWrap._g_get_shadowCastingMode));
    Utils.RegisterFunc(L, -2, "receiveShadows", new lua_CSFunction(UnityEngineRendererWrap._g_get_receiveShadows));
    Utils.RegisterFunc(L, -2, "forceRenderingOff", new lua_CSFunction(UnityEngineRendererWrap._g_get_forceRenderingOff));
    Utils.RegisterFunc(L, -2, "staticShadowCaster", new lua_CSFunction(UnityEngineRendererWrap._g_get_staticShadowCaster));
    Utils.RegisterFunc(L, -2, "motionVectorGenerationMode", new lua_CSFunction(UnityEngineRendererWrap._g_get_motionVectorGenerationMode));
    Utils.RegisterFunc(L, -2, "lightProbeUsage", new lua_CSFunction(UnityEngineRendererWrap._g_get_lightProbeUsage));
    Utils.RegisterFunc(L, -2, "reflectionProbeUsage", new lua_CSFunction(UnityEngineRendererWrap._g_get_reflectionProbeUsage));
    Utils.RegisterFunc(L, -2, "renderingLayerMask", new lua_CSFunction(UnityEngineRendererWrap._g_get_renderingLayerMask));
    Utils.RegisterFunc(L, -2, "rendererPriority", new lua_CSFunction(UnityEngineRendererWrap._g_get_rendererPriority));
    Utils.RegisterFunc(L, -2, "rayTracingMode", new lua_CSFunction(UnityEngineRendererWrap._g_get_rayTracingMode));
    Utils.RegisterFunc(L, -2, "sortingLayerName", new lua_CSFunction(UnityEngineRendererWrap._g_get_sortingLayerName));
    Utils.RegisterFunc(L, -2, "sortingLayerID", new lua_CSFunction(UnityEngineRendererWrap._g_get_sortingLayerID));
    Utils.RegisterFunc(L, -2, "sortingOrder", new lua_CSFunction(UnityEngineRendererWrap._g_get_sortingOrder));
    Utils.RegisterFunc(L, -2, "allowOcclusionWhenDynamic", new lua_CSFunction(UnityEngineRendererWrap._g_get_allowOcclusionWhenDynamic));
    Utils.RegisterFunc(L, -2, "isPartOfStaticBatch", new lua_CSFunction(UnityEngineRendererWrap._g_get_isPartOfStaticBatch));
    Utils.RegisterFunc(L, -2, "worldToLocalMatrix", new lua_CSFunction(UnityEngineRendererWrap._g_get_worldToLocalMatrix));
    Utils.RegisterFunc(L, -2, "localToWorldMatrix", new lua_CSFunction(UnityEngineRendererWrap._g_get_localToWorldMatrix));
    Utils.RegisterFunc(L, -2, "lightProbeProxyVolumeOverride", new lua_CSFunction(UnityEngineRendererWrap._g_get_lightProbeProxyVolumeOverride));
    Utils.RegisterFunc(L, -2, "probeAnchor", new lua_CSFunction(UnityEngineRendererWrap._g_get_probeAnchor));
    Utils.RegisterFunc(L, -2, "lightmapIndex", new lua_CSFunction(UnityEngineRendererWrap._g_get_lightmapIndex));
    Utils.RegisterFunc(L, -2, "realtimeLightmapIndex", new lua_CSFunction(UnityEngineRendererWrap._g_get_realtimeLightmapIndex));
    Utils.RegisterFunc(L, -2, "lightmapScaleOffset", new lua_CSFunction(UnityEngineRendererWrap._g_get_lightmapScaleOffset));
    Utils.RegisterFunc(L, -2, "realtimeLightmapScaleOffset", new lua_CSFunction(UnityEngineRendererWrap._g_get_realtimeLightmapScaleOffset));
    Utils.RegisterFunc(L, -2, "materials", new lua_CSFunction(UnityEngineRendererWrap._g_get_materials));
    Utils.RegisterFunc(L, -2, "material", new lua_CSFunction(UnityEngineRendererWrap._g_get_material));
    Utils.RegisterFunc(L, -2, "sharedMaterial", new lua_CSFunction(UnityEngineRendererWrap._g_get_sharedMaterial));
    Utils.RegisterFunc(L, -2, "sharedMaterials", new lua_CSFunction(UnityEngineRendererWrap._g_get_sharedMaterials));
    Utils.RegisterFunc(L, -1, "bounds", new lua_CSFunction(UnityEngineRendererWrap._s_set_bounds));
    Utils.RegisterFunc(L, -1, "localBounds", new lua_CSFunction(UnityEngineRendererWrap._s_set_localBounds));
    Utils.RegisterFunc(L, -1, "enabled", new lua_CSFunction(UnityEngineRendererWrap._s_set_enabled));
    Utils.RegisterFunc(L, -1, "shadowCastingMode", new lua_CSFunction(UnityEngineRendererWrap._s_set_shadowCastingMode));
    Utils.RegisterFunc(L, -1, "receiveShadows", new lua_CSFunction(UnityEngineRendererWrap._s_set_receiveShadows));
    Utils.RegisterFunc(L, -1, "forceRenderingOff", new lua_CSFunction(UnityEngineRendererWrap._s_set_forceRenderingOff));
    Utils.RegisterFunc(L, -1, "staticShadowCaster", new lua_CSFunction(UnityEngineRendererWrap._s_set_staticShadowCaster));
    Utils.RegisterFunc(L, -1, "motionVectorGenerationMode", new lua_CSFunction(UnityEngineRendererWrap._s_set_motionVectorGenerationMode));
    Utils.RegisterFunc(L, -1, "lightProbeUsage", new lua_CSFunction(UnityEngineRendererWrap._s_set_lightProbeUsage));
    Utils.RegisterFunc(L, -1, "reflectionProbeUsage", new lua_CSFunction(UnityEngineRendererWrap._s_set_reflectionProbeUsage));
    Utils.RegisterFunc(L, -1, "renderingLayerMask", new lua_CSFunction(UnityEngineRendererWrap._s_set_renderingLayerMask));
    Utils.RegisterFunc(L, -1, "rendererPriority", new lua_CSFunction(UnityEngineRendererWrap._s_set_rendererPriority));
    Utils.RegisterFunc(L, -1, "rayTracingMode", new lua_CSFunction(UnityEngineRendererWrap._s_set_rayTracingMode));
    Utils.RegisterFunc(L, -1, "sortingLayerName", new lua_CSFunction(UnityEngineRendererWrap._s_set_sortingLayerName));
    Utils.RegisterFunc(L, -1, "sortingLayerID", new lua_CSFunction(UnityEngineRendererWrap._s_set_sortingLayerID));
    Utils.RegisterFunc(L, -1, "sortingOrder", new lua_CSFunction(UnityEngineRendererWrap._s_set_sortingOrder));
    Utils.RegisterFunc(L, -1, "allowOcclusionWhenDynamic", new lua_CSFunction(UnityEngineRendererWrap._s_set_allowOcclusionWhenDynamic));
    Utils.RegisterFunc(L, -1, "lightProbeProxyVolumeOverride", new lua_CSFunction(UnityEngineRendererWrap._s_set_lightProbeProxyVolumeOverride));
    Utils.RegisterFunc(L, -1, "probeAnchor", new lua_CSFunction(UnityEngineRendererWrap._s_set_probeAnchor));
    Utils.RegisterFunc(L, -1, "lightmapIndex", new lua_CSFunction(UnityEngineRendererWrap._s_set_lightmapIndex));
    Utils.RegisterFunc(L, -1, "realtimeLightmapIndex", new lua_CSFunction(UnityEngineRendererWrap._s_set_realtimeLightmapIndex));
    Utils.RegisterFunc(L, -1, "lightmapScaleOffset", new lua_CSFunction(UnityEngineRendererWrap._s_set_lightmapScaleOffset));
    Utils.RegisterFunc(L, -1, "realtimeLightmapScaleOffset", new lua_CSFunction(UnityEngineRendererWrap._s_set_realtimeLightmapScaleOffset));
    Utils.RegisterFunc(L, -1, "materials", new lua_CSFunction(UnityEngineRendererWrap._s_set_materials));
    Utils.RegisterFunc(L, -1, "material", new lua_CSFunction(UnityEngineRendererWrap._s_set_material));
    Utils.RegisterFunc(L, -1, "sharedMaterial", new lua_CSFunction(UnityEngineRendererWrap._s_set_sharedMaterial));
    Utils.RegisterFunc(L, -1, "sharedMaterials", new lua_CSFunction(UnityEngineRendererWrap._s_set_sharedMaterials));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineRendererWrap.__CreateInstance), 1, 0, 0);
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
        Renderer o = new Renderer();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Renderer constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ResetBounds(IntPtr L)
  {
    try
    {
      ((Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetBounds();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ResetLocalBounds(IntPtr L)
  {
    try
    {
      ((Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetLocalBounds();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HasPropertyBlock(IntPtr L)
  {
    try
    {
      bool stackPos = ((Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HasPropertyBlock();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetPropertyBlock(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<MaterialPropertyBlock>(L, 2))
      {
        MaterialPropertyBlock properties = (MaterialPropertyBlock) objectTranslator.GetObject(L, 2, typeof (MaterialPropertyBlock));
        csObj.SetPropertyBlock(properties);
        return 0;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<MaterialPropertyBlock>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            MaterialPropertyBlock properties = (MaterialPropertyBlock) objectTranslator.GetObject(L, 2, typeof (MaterialPropertyBlock));
            int materialIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
            csObj.SetPropertyBlock(properties, materialIndex);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Renderer.SetPropertyBlock!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPropertyBlock(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<MaterialPropertyBlock>(L, 2))
      {
        MaterialPropertyBlock properties = (MaterialPropertyBlock) objectTranslator.GetObject(L, 2, typeof (MaterialPropertyBlock));
        csObj.GetPropertyBlock(properties);
        return 0;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<MaterialPropertyBlock>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            MaterialPropertyBlock properties = (MaterialPropertyBlock) objectTranslator.GetObject(L, 2, typeof (MaterialPropertyBlock));
            int materialIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
            csObj.GetPropertyBlock(properties, materialIndex);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Renderer.GetPropertyBlock!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetMaterials(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Renderer) objectTranslator.FastGetCSObj(L, 1)).GetMaterials((List<Material>) objectTranslator.GetObject(L, 2, typeof (List<Material>)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSharedMaterials(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Renderer) objectTranslator.FastGetCSObj(L, 1)).GetSharedMaterials((List<Material>) objectTranslator.GetObject(L, 2, typeof (List<Material>)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetClosestReflectionProbes(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Renderer) objectTranslator.FastGetCSObj(L, 1)).GetClosestReflectionProbes((List<ReflectionProbeBlendInfo>) objectTranslator.GetObject(L, 2, typeof (List<ReflectionProbeBlendInfo>)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_bounds(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineBounds(L, csObj.bounds);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_localBounds(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineBounds(L, csObj.localBounds);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_enabled(IntPtr L)
  {
    try
    {
      Renderer csObj = (Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.enabled);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isVisible(IntPtr L)
  {
    try
    {
      Renderer csObj = (Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isVisible);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_shadowCastingMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.shadowCastingMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_receiveShadows(IntPtr L)
  {
    try
    {
      Renderer csObj = (Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.receiveShadows);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_forceRenderingOff(IntPtr L)
  {
    try
    {
      Renderer csObj = (Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.forceRenderingOff);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_staticShadowCaster(IntPtr L)
  {
    try
    {
      Renderer csObj = (Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.staticShadowCaster);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_motionVectorGenerationMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.motionVectorGenerationMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_lightProbeUsage(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.lightProbeUsage);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_reflectionProbeUsage(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.reflectionProbeUsage);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_renderingLayerMask(IntPtr L)
  {
    try
    {
      Renderer csObj = (Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushuint(L, csObj.renderingLayerMask);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_rendererPriority(IntPtr L)
  {
    try
    {
      Renderer csObj = (Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.rendererPriority);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_rayTracingMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.rayTracingMode);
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
      Renderer csObj = (Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.sortingLayerName);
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
      Renderer csObj = (Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.sortingLayerID);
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
      Renderer csObj = (Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.sortingOrder);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_allowOcclusionWhenDynamic(IntPtr L)
  {
    try
    {
      Renderer csObj = (Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.allowOcclusionWhenDynamic);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isPartOfStaticBatch(IntPtr L)
  {
    try
    {
      Renderer csObj = (Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isPartOfStaticBatch);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_worldToLocalMatrix(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.worldToLocalMatrix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_localToWorldMatrix(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.localToWorldMatrix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_lightProbeProxyVolumeOverride(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.lightProbeProxyVolumeOverride);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_probeAnchor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.probeAnchor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_lightmapIndex(IntPtr L)
  {
    try
    {
      Renderer csObj = (Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.lightmapIndex);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_realtimeLightmapIndex(IntPtr L)
  {
    try
    {
      Renderer csObj = (Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.realtimeLightmapIndex);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_lightmapScaleOffset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector4(L, csObj.lightmapScaleOffset);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_realtimeLightmapScaleOffset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector4(L, csObj.realtimeLightmapScaleOffset);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_materials(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.materials);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_material(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.material);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_sharedMaterial(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.sharedMaterial);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_sharedMaterials(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.sharedMaterials);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_bounds(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      Bounds val;
      objectTranslator.Get(L, 2, out val);
      csObj.bounds = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_localBounds(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      Bounds val;
      objectTranslator.Get(L, 2, out val);
      csObj.localBounds = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_enabled(IntPtr L)
  {
    try
    {
      ((Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).enabled = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_shadowCastingMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      ShadowCastingMode v;
      objectTranslator.Get<ShadowCastingMode>(L, 2, out v);
      csObj.shadowCastingMode = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_receiveShadows(IntPtr L)
  {
    try
    {
      ((Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).receiveShadows = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_forceRenderingOff(IntPtr L)
  {
    try
    {
      ((Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).forceRenderingOff = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_staticShadowCaster(IntPtr L)
  {
    try
    {
      ((Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).staticShadowCaster = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_motionVectorGenerationMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      MotionVectorGenerationMode v;
      objectTranslator.Get<MotionVectorGenerationMode>(L, 2, out v);
      csObj.motionVectorGenerationMode = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_lightProbeUsage(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      LightProbeUsage v;
      objectTranslator.Get<LightProbeUsage>(L, 2, out v);
      csObj.lightProbeUsage = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_reflectionProbeUsage(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      ReflectionProbeUsage v;
      objectTranslator.Get<ReflectionProbeUsage>(L, 2, out v);
      csObj.reflectionProbeUsage = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_renderingLayerMask(IntPtr L)
  {
    try
    {
      ((Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).renderingLayerMask = XLua.LuaDLL.Lua.xlua_touint(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_rendererPriority(IntPtr L)
  {
    try
    {
      ((Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).rendererPriority = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_rayTracingMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      RayTracingMode v;
      objectTranslator.Get<RayTracingMode>(L, 2, out v);
      csObj.rayTracingMode = v;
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
      ((Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).sortingLayerName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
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
      ((Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).sortingLayerID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).sortingOrder = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_allowOcclusionWhenDynamic(IntPtr L)
  {
    try
    {
      ((Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).allowOcclusionWhenDynamic = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_lightProbeProxyVolumeOverride(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Renderer) objectTranslator.FastGetCSObj(L, 1)).lightProbeProxyVolumeOverride = (GameObject) objectTranslator.GetObject(L, 2, typeof (GameObject));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_probeAnchor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Renderer) objectTranslator.FastGetCSObj(L, 1)).probeAnchor = (Transform) objectTranslator.GetObject(L, 2, typeof (Transform));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_lightmapIndex(IntPtr L)
  {
    try
    {
      ((Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lightmapIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_realtimeLightmapIndex(IntPtr L)
  {
    try
    {
      ((Renderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).realtimeLightmapIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_lightmapScaleOffset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      Vector4 val;
      objectTranslator.Get(L, 2, out val);
      csObj.lightmapScaleOffset = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_realtimeLightmapScaleOffset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Renderer csObj = (Renderer) objectTranslator.FastGetCSObj(L, 1);
      Vector4 val;
      objectTranslator.Get(L, 2, out val);
      csObj.realtimeLightmapScaleOffset = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_materials(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Renderer) objectTranslator.FastGetCSObj(L, 1)).materials = (Material[]) objectTranslator.GetObject(L, 2, typeof (Material[]));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_material(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Renderer) objectTranslator.FastGetCSObj(L, 1)).material = (Material) objectTranslator.GetObject(L, 2, typeof (Material));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_sharedMaterial(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Renderer) objectTranslator.FastGetCSObj(L, 1)).sharedMaterial = (Material) objectTranslator.GetObject(L, 2, typeof (Material));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_sharedMaterials(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Renderer) objectTranslator.FastGetCSObj(L, 1)).sharedMaterials = (Material[]) objectTranslator.GetObject(L, 2, typeof (Material[]));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
