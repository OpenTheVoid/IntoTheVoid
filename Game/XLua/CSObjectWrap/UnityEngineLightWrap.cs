// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineLightWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System;
using UnityEngine;
using UnityEngine.Rendering;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineLightWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Light);
    XLua.Utils.BeginObjectRegister(type, L, translator, 0, 11, 32 /*0x20*/, 31 /*0x1F*/);
    XLua.Utils.RegisterFunc(L, -3, "Reset", new lua_CSFunction(UnityEngineLightWrap._m_Reset));
    XLua.Utils.RegisterFunc(L, -3, "AddCommandBuffer", new lua_CSFunction(UnityEngineLightWrap._m_AddCommandBuffer));
    XLua.Utils.RegisterFunc(L, -3, "AddCommandBufferAsync", new lua_CSFunction(UnityEngineLightWrap._m_AddCommandBufferAsync));
    XLua.Utils.RegisterFunc(L, -3, "RemoveCommandBuffer", new lua_CSFunction(UnityEngineLightWrap._m_RemoveCommandBuffer));
    XLua.Utils.RegisterFunc(L, -3, "RemoveCommandBuffers", new lua_CSFunction(UnityEngineLightWrap._m_RemoveCommandBuffers));
    XLua.Utils.RegisterFunc(L, -3, "RemoveAllCommandBuffers", new lua_CSFunction(UnityEngineLightWrap._m_RemoveAllCommandBuffers));
    XLua.Utils.RegisterFunc(L, -3, "GetCommandBuffers", new lua_CSFunction(UnityEngineLightWrap._m_GetCommandBuffers));
    XLua.Utils.RegisterFunc(L, -3, "DOColor", new lua_CSFunction(UnityEngineLightWrap._m_DOColor));
    XLua.Utils.RegisterFunc(L, -3, "DOIntensity", new lua_CSFunction(UnityEngineLightWrap._m_DOIntensity));
    XLua.Utils.RegisterFunc(L, -3, "DOShadowStrength", new lua_CSFunction(UnityEngineLightWrap._m_DOShadowStrength));
    XLua.Utils.RegisterFunc(L, -3, "DOBlendableColor", new lua_CSFunction(UnityEngineLightWrap._m_DOBlendableColor));
    XLua.Utils.RegisterFunc(L, -2, "type", new lua_CSFunction(UnityEngineLightWrap._g_get_type));
    XLua.Utils.RegisterFunc(L, -2, "shape", new lua_CSFunction(UnityEngineLightWrap._g_get_shape));
    XLua.Utils.RegisterFunc(L, -2, "spotAngle", new lua_CSFunction(UnityEngineLightWrap._g_get_spotAngle));
    XLua.Utils.RegisterFunc(L, -2, "innerSpotAngle", new lua_CSFunction(UnityEngineLightWrap._g_get_innerSpotAngle));
    XLua.Utils.RegisterFunc(L, -2, "color", new lua_CSFunction(UnityEngineLightWrap._g_get_color));
    XLua.Utils.RegisterFunc(L, -2, "colorTemperature", new lua_CSFunction(UnityEngineLightWrap._g_get_colorTemperature));
    XLua.Utils.RegisterFunc(L, -2, "useColorTemperature", new lua_CSFunction(UnityEngineLightWrap._g_get_useColorTemperature));
    XLua.Utils.RegisterFunc(L, -2, "intensity", new lua_CSFunction(UnityEngineLightWrap._g_get_intensity));
    XLua.Utils.RegisterFunc(L, -2, "bounceIntensity", new lua_CSFunction(UnityEngineLightWrap._g_get_bounceIntensity));
    XLua.Utils.RegisterFunc(L, -2, "useBoundingSphereOverride", new lua_CSFunction(UnityEngineLightWrap._g_get_useBoundingSphereOverride));
    XLua.Utils.RegisterFunc(L, -2, "boundingSphereOverride", new lua_CSFunction(UnityEngineLightWrap._g_get_boundingSphereOverride));
    XLua.Utils.RegisterFunc(L, -2, "useViewFrustumForShadowCasterCull", new lua_CSFunction(UnityEngineLightWrap._g_get_useViewFrustumForShadowCasterCull));
    XLua.Utils.RegisterFunc(L, -2, "shadowCustomResolution", new lua_CSFunction(UnityEngineLightWrap._g_get_shadowCustomResolution));
    XLua.Utils.RegisterFunc(L, -2, "shadowBias", new lua_CSFunction(UnityEngineLightWrap._g_get_shadowBias));
    XLua.Utils.RegisterFunc(L, -2, "shadowNormalBias", new lua_CSFunction(UnityEngineLightWrap._g_get_shadowNormalBias));
    XLua.Utils.RegisterFunc(L, -2, "shadowNearPlane", new lua_CSFunction(UnityEngineLightWrap._g_get_shadowNearPlane));
    XLua.Utils.RegisterFunc(L, -2, "useShadowMatrixOverride", new lua_CSFunction(UnityEngineLightWrap._g_get_useShadowMatrixOverride));
    XLua.Utils.RegisterFunc(L, -2, "shadowMatrixOverride", new lua_CSFunction(UnityEngineLightWrap._g_get_shadowMatrixOverride));
    XLua.Utils.RegisterFunc(L, -2, "range", new lua_CSFunction(UnityEngineLightWrap._g_get_range));
    XLua.Utils.RegisterFunc(L, -2, "flare", new lua_CSFunction(UnityEngineLightWrap._g_get_flare));
    XLua.Utils.RegisterFunc(L, -2, "bakingOutput", new lua_CSFunction(UnityEngineLightWrap._g_get_bakingOutput));
    XLua.Utils.RegisterFunc(L, -2, "cullingMask", new lua_CSFunction(UnityEngineLightWrap._g_get_cullingMask));
    XLua.Utils.RegisterFunc(L, -2, "renderingLayerMask", new lua_CSFunction(UnityEngineLightWrap._g_get_renderingLayerMask));
    XLua.Utils.RegisterFunc(L, -2, "lightShadowCasterMode", new lua_CSFunction(UnityEngineLightWrap._g_get_lightShadowCasterMode));
    XLua.Utils.RegisterFunc(L, -2, "shadows", new lua_CSFunction(UnityEngineLightWrap._g_get_shadows));
    XLua.Utils.RegisterFunc(L, -2, "shadowStrength", new lua_CSFunction(UnityEngineLightWrap._g_get_shadowStrength));
    XLua.Utils.RegisterFunc(L, -2, "shadowResolution", new lua_CSFunction(UnityEngineLightWrap._g_get_shadowResolution));
    XLua.Utils.RegisterFunc(L, -2, "layerShadowCullDistances", new lua_CSFunction(UnityEngineLightWrap._g_get_layerShadowCullDistances));
    XLua.Utils.RegisterFunc(L, -2, "cookieSize", new lua_CSFunction(UnityEngineLightWrap._g_get_cookieSize));
    XLua.Utils.RegisterFunc(L, -2, "cookie", new lua_CSFunction(UnityEngineLightWrap._g_get_cookie));
    XLua.Utils.RegisterFunc(L, -2, "renderMode", new lua_CSFunction(UnityEngineLightWrap._g_get_renderMode));
    XLua.Utils.RegisterFunc(L, -2, "commandBufferCount", new lua_CSFunction(UnityEngineLightWrap._g_get_commandBufferCount));
    XLua.Utils.RegisterFunc(L, -1, "type", new lua_CSFunction(UnityEngineLightWrap._s_set_type));
    XLua.Utils.RegisterFunc(L, -1, "shape", new lua_CSFunction(UnityEngineLightWrap._s_set_shape));
    XLua.Utils.RegisterFunc(L, -1, "spotAngle", new lua_CSFunction(UnityEngineLightWrap._s_set_spotAngle));
    XLua.Utils.RegisterFunc(L, -1, "innerSpotAngle", new lua_CSFunction(UnityEngineLightWrap._s_set_innerSpotAngle));
    XLua.Utils.RegisterFunc(L, -1, "color", new lua_CSFunction(UnityEngineLightWrap._s_set_color));
    XLua.Utils.RegisterFunc(L, -1, "colorTemperature", new lua_CSFunction(UnityEngineLightWrap._s_set_colorTemperature));
    XLua.Utils.RegisterFunc(L, -1, "useColorTemperature", new lua_CSFunction(UnityEngineLightWrap._s_set_useColorTemperature));
    XLua.Utils.RegisterFunc(L, -1, "intensity", new lua_CSFunction(UnityEngineLightWrap._s_set_intensity));
    XLua.Utils.RegisterFunc(L, -1, "bounceIntensity", new lua_CSFunction(UnityEngineLightWrap._s_set_bounceIntensity));
    XLua.Utils.RegisterFunc(L, -1, "useBoundingSphereOverride", new lua_CSFunction(UnityEngineLightWrap._s_set_useBoundingSphereOverride));
    XLua.Utils.RegisterFunc(L, -1, "boundingSphereOverride", new lua_CSFunction(UnityEngineLightWrap._s_set_boundingSphereOverride));
    XLua.Utils.RegisterFunc(L, -1, "useViewFrustumForShadowCasterCull", new lua_CSFunction(UnityEngineLightWrap._s_set_useViewFrustumForShadowCasterCull));
    XLua.Utils.RegisterFunc(L, -1, "shadowCustomResolution", new lua_CSFunction(UnityEngineLightWrap._s_set_shadowCustomResolution));
    XLua.Utils.RegisterFunc(L, -1, "shadowBias", new lua_CSFunction(UnityEngineLightWrap._s_set_shadowBias));
    XLua.Utils.RegisterFunc(L, -1, "shadowNormalBias", new lua_CSFunction(UnityEngineLightWrap._s_set_shadowNormalBias));
    XLua.Utils.RegisterFunc(L, -1, "shadowNearPlane", new lua_CSFunction(UnityEngineLightWrap._s_set_shadowNearPlane));
    XLua.Utils.RegisterFunc(L, -1, "useShadowMatrixOverride", new lua_CSFunction(UnityEngineLightWrap._s_set_useShadowMatrixOverride));
    XLua.Utils.RegisterFunc(L, -1, "shadowMatrixOverride", new lua_CSFunction(UnityEngineLightWrap._s_set_shadowMatrixOverride));
    XLua.Utils.RegisterFunc(L, -1, "range", new lua_CSFunction(UnityEngineLightWrap._s_set_range));
    XLua.Utils.RegisterFunc(L, -1, "flare", new lua_CSFunction(UnityEngineLightWrap._s_set_flare));
    XLua.Utils.RegisterFunc(L, -1, "bakingOutput", new lua_CSFunction(UnityEngineLightWrap._s_set_bakingOutput));
    XLua.Utils.RegisterFunc(L, -1, "cullingMask", new lua_CSFunction(UnityEngineLightWrap._s_set_cullingMask));
    XLua.Utils.RegisterFunc(L, -1, "renderingLayerMask", new lua_CSFunction(UnityEngineLightWrap._s_set_renderingLayerMask));
    XLua.Utils.RegisterFunc(L, -1, "lightShadowCasterMode", new lua_CSFunction(UnityEngineLightWrap._s_set_lightShadowCasterMode));
    XLua.Utils.RegisterFunc(L, -1, "shadows", new lua_CSFunction(UnityEngineLightWrap._s_set_shadows));
    XLua.Utils.RegisterFunc(L, -1, "shadowStrength", new lua_CSFunction(UnityEngineLightWrap._s_set_shadowStrength));
    XLua.Utils.RegisterFunc(L, -1, "shadowResolution", new lua_CSFunction(UnityEngineLightWrap._s_set_shadowResolution));
    XLua.Utils.RegisterFunc(L, -1, "layerShadowCullDistances", new lua_CSFunction(UnityEngineLightWrap._s_set_layerShadowCullDistances));
    XLua.Utils.RegisterFunc(L, -1, "cookieSize", new lua_CSFunction(UnityEngineLightWrap._s_set_cookieSize));
    XLua.Utils.RegisterFunc(L, -1, "cookie", new lua_CSFunction(UnityEngineLightWrap._s_set_cookie));
    XLua.Utils.RegisterFunc(L, -1, "renderMode", new lua_CSFunction(UnityEngineLightWrap._s_set_renderMode));
    XLua.Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineLightWrap.__CreateInstance), 2, 0, 0);
    XLua.Utils.RegisterFunc(L, -4, "GetLights", new lua_CSFunction(UnityEngineLightWrap._m_GetLights_xlua_st_));
    XLua.Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        Light o = new Light();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Light constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Reset(IntPtr L)
  {
    try
    {
      ((Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Reset();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddCommandBuffer(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<LightEvent>(L, 2) && objectTranslator.Assignable<CommandBuffer>(L, 3))
      {
        LightEvent v;
        objectTranslator.Get<LightEvent>(L, 2, out v);
        CommandBuffer buffer = (CommandBuffer) objectTranslator.GetObject(L, 3, typeof (CommandBuffer));
        csObj.AddCommandBuffer(v, buffer);
        return 0;
      }
      if (num == 4)
      {
        if (objectTranslator.Assignable<LightEvent>(L, 2))
        {
          if (objectTranslator.Assignable<CommandBuffer>(L, 3))
          {
            if (objectTranslator.Assignable<ShadowMapPass>(L, 4))
            {
              LightEvent v1;
              objectTranslator.Get<LightEvent>(L, 2, out v1);
              CommandBuffer buffer = (CommandBuffer) objectTranslator.GetObject(L, 3, typeof (CommandBuffer));
              ShadowMapPass v2;
              objectTranslator.Get<ShadowMapPass>(L, 4, out v2);
              csObj.AddCommandBuffer(v1, buffer, v2);
              return 0;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Light.AddCommandBuffer!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddCommandBufferAsync(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<LightEvent>(L, 2) && objectTranslator.Assignable<CommandBuffer>(L, 3) && objectTranslator.Assignable<ComputeQueueType>(L, 4))
      {
        LightEvent v1;
        objectTranslator.Get<LightEvent>(L, 2, out v1);
        CommandBuffer buffer = (CommandBuffer) objectTranslator.GetObject(L, 3, typeof (CommandBuffer));
        ComputeQueueType v2;
        objectTranslator.Get<ComputeQueueType>(L, 4, out v2);
        csObj.AddCommandBufferAsync(v1, buffer, v2);
        return 0;
      }
      if (num == 5)
      {
        if (objectTranslator.Assignable<LightEvent>(L, 2))
        {
          if (objectTranslator.Assignable<CommandBuffer>(L, 3))
          {
            if (objectTranslator.Assignable<ShadowMapPass>(L, 4))
            {
              if (objectTranslator.Assignable<ComputeQueueType>(L, 5))
              {
                LightEvent v3;
                objectTranslator.Get<LightEvent>(L, 2, out v3);
                CommandBuffer buffer = (CommandBuffer) objectTranslator.GetObject(L, 3, typeof (CommandBuffer));
                ShadowMapPass v4;
                objectTranslator.Get<ShadowMapPass>(L, 4, out v4);
                ComputeQueueType v5;
                objectTranslator.Get<ComputeQueueType>(L, 5, out v5);
                csObj.AddCommandBufferAsync(v3, buffer, v4, v5);
                return 0;
              }
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Light.AddCommandBufferAsync!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveCommandBuffer(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      LightEvent v;
      objectTranslator.Get<LightEvent>(L, 2, out v);
      CommandBuffer buffer = (CommandBuffer) objectTranslator.GetObject(L, 3, typeof (CommandBuffer));
      csObj.RemoveCommandBuffer(v, buffer);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveCommandBuffers(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      LightEvent v;
      objectTranslator.Get<LightEvent>(L, 2, out v);
      csObj.RemoveCommandBuffers(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveAllCommandBuffers(IntPtr L)
  {
    try
    {
      ((Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveAllCommandBuffers();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCommandBuffers(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      LightEvent v;
      objectTranslator.Get<LightEvent>(L, 2, out v);
      CommandBuffer[] commandBuffers = csObj.GetCommandBuffers(v);
      objectTranslator.Push(L, (object) commandBuffers);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetLights_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LightType v;
      objectTranslator.Get<LightType>(L, 1, out v);
      int layer = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      Light[] lights = Light.GetLights(v, layer);
      objectTranslator.Push(L, (object) lights);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      Color val;
      objectTranslator.Get(L, 2, out val);
      float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      TweenerCore<Color, Color, ColorOptions> o = ShortcutExtensions.DOColor(csObj, val, duration);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOIntensity(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double endValue = (double) num1;
      double duration = (double) num2;
      TweenerCore<float, float, FloatOptions> o = ShortcutExtensions.DOIntensity(csObj, (float) endValue, (float) duration);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOShadowStrength(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double endValue = (double) num1;
      double duration = (double) num2;
      TweenerCore<float, float, FloatOptions> o = ShortcutExtensions.DOShadowStrength(csObj, (float) endValue, (float) duration);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOBlendableColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      Color val;
      objectTranslator.Get(L, 2, out val);
      float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      Tweener o = ShortcutExtensions.DOBlendableColor(csObj, val, duration);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_type(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.type);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_shape(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.shape);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_spotAngle(IntPtr L)
  {
    try
    {
      Light csObj = (Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.spotAngle);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_innerSpotAngle(IntPtr L)
  {
    try
    {
      Light csObj = (Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.innerSpotAngle);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_color(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineColor(L, csObj.color);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_colorTemperature(IntPtr L)
  {
    try
    {
      Light csObj = (Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.colorTemperature);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_useColorTemperature(IntPtr L)
  {
    try
    {
      Light csObj = (Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.useColorTemperature);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_intensity(IntPtr L)
  {
    try
    {
      Light csObj = (Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.intensity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_bounceIntensity(IntPtr L)
  {
    try
    {
      Light csObj = (Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.bounceIntensity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_useBoundingSphereOverride(IntPtr L)
  {
    try
    {
      Light csObj = (Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.useBoundingSphereOverride);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_boundingSphereOverride(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector4(L, csObj.boundingSphereOverride);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_useViewFrustumForShadowCasterCull(IntPtr L)
  {
    try
    {
      Light csObj = (Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.useViewFrustumForShadowCasterCull);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_shadowCustomResolution(IntPtr L)
  {
    try
    {
      Light csObj = (Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.shadowCustomResolution);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_shadowBias(IntPtr L)
  {
    try
    {
      Light csObj = (Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.shadowBias);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_shadowNormalBias(IntPtr L)
  {
    try
    {
      Light csObj = (Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.shadowNormalBias);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_shadowNearPlane(IntPtr L)
  {
    try
    {
      Light csObj = (Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.shadowNearPlane);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_useShadowMatrixOverride(IntPtr L)
  {
    try
    {
      Light csObj = (Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.useShadowMatrixOverride);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_shadowMatrixOverride(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.shadowMatrixOverride);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_range(IntPtr L)
  {
    try
    {
      Light csObj = (Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.range);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_flare(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.flare);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_bakingOutput(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.bakingOutput);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_cullingMask(IntPtr L)
  {
    try
    {
      Light csObj = (Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.cullingMask);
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
      Light csObj = (Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.renderingLayerMask);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_lightShadowCasterMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.lightShadowCasterMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_shadows(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.shadows);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_shadowStrength(IntPtr L)
  {
    try
    {
      Light csObj = (Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.shadowStrength);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_shadowResolution(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.shadowResolution);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_layerShadowCullDistances(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.layerShadowCullDistances);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_cookieSize(IntPtr L)
  {
    try
    {
      Light csObj = (Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.cookieSize);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_cookie(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.cookie);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_renderMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.renderMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_commandBufferCount(IntPtr L)
  {
    try
    {
      Light csObj = (Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.commandBufferCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_type(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      LightType v;
      objectTranslator.Get<LightType>(L, 2, out v);
      csObj.type = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_shape(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      LightShape v;
      objectTranslator.Get<LightShape>(L, 2, out v);
      csObj.shape = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_spotAngle(IntPtr L)
  {
    try
    {
      ((Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).spotAngle = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_innerSpotAngle(IntPtr L)
  {
    try
    {
      ((Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).innerSpotAngle = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_color(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      Color val;
      objectTranslator.Get(L, 2, out val);
      csObj.color = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_colorTemperature(IntPtr L)
  {
    try
    {
      ((Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).colorTemperature = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_useColorTemperature(IntPtr L)
  {
    try
    {
      ((Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useColorTemperature = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_intensity(IntPtr L)
  {
    try
    {
      ((Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).intensity = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_bounceIntensity(IntPtr L)
  {
    try
    {
      ((Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).bounceIntensity = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_useBoundingSphereOverride(IntPtr L)
  {
    try
    {
      ((Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useBoundingSphereOverride = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_boundingSphereOverride(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      Vector4 val;
      objectTranslator.Get(L, 2, out val);
      csObj.boundingSphereOverride = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_useViewFrustumForShadowCasterCull(IntPtr L)
  {
    try
    {
      ((Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useViewFrustumForShadowCasterCull = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_shadowCustomResolution(IntPtr L)
  {
    try
    {
      ((Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).shadowCustomResolution = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_shadowBias(IntPtr L)
  {
    try
    {
      ((Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).shadowBias = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_shadowNormalBias(IntPtr L)
  {
    try
    {
      ((Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).shadowNormalBias = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_shadowNearPlane(IntPtr L)
  {
    try
    {
      ((Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).shadowNearPlane = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_useShadowMatrixOverride(IntPtr L)
  {
    try
    {
      ((Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useShadowMatrixOverride = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_shadowMatrixOverride(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      Matrix4x4 v;
      objectTranslator.Get<Matrix4x4>(L, 2, out v);
      csObj.shadowMatrixOverride = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_range(IntPtr L)
  {
    try
    {
      ((Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).range = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_flare(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Light) objectTranslator.FastGetCSObj(L, 1)).flare = (Flare) objectTranslator.GetObject(L, 2, typeof (Flare));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_bakingOutput(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      LightBakingOutput v;
      objectTranslator.Get<LightBakingOutput>(L, 2, out v);
      csObj.bakingOutput = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_cullingMask(IntPtr L)
  {
    try
    {
      ((Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).cullingMask = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).renderingLayerMask = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_lightShadowCasterMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      LightShadowCasterMode v;
      objectTranslator.Get<LightShadowCasterMode>(L, 2, out v);
      csObj.lightShadowCasterMode = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_shadows(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      LightShadows v;
      objectTranslator.Get<LightShadows>(L, 2, out v);
      csObj.shadows = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_shadowStrength(IntPtr L)
  {
    try
    {
      ((Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).shadowStrength = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_shadowResolution(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      LightShadowResolution v;
      objectTranslator.Get<LightShadowResolution>(L, 2, out v);
      csObj.shadowResolution = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_layerShadowCullDistances(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Light) objectTranslator.FastGetCSObj(L, 1)).layerShadowCullDistances = (float[]) objectTranslator.GetObject(L, 2, typeof (float[]));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_cookieSize(IntPtr L)
  {
    try
    {
      ((Light) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).cookieSize = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_cookie(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Light) objectTranslator.FastGetCSObj(L, 1)).cookie = (Texture) objectTranslator.GetObject(L, 2, typeof (Texture));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_renderMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Light csObj = (Light) objectTranslator.FastGetCSObj(L, 1);
      LightRenderMode v;
      objectTranslator.Get<LightRenderMode>(L, 2, out v);
      csObj.renderMode = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
