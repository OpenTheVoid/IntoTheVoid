// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineUIGraphicWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineUIGraphicWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Graphic);
    XLua.Utils.BeginObjectRegister(type, L, translator, 0, 24, 11, 4);
    XLua.Utils.RegisterFunc(L, -3, "SetAllDirty", new lua_CSFunction(UnityEngineUIGraphicWrap._m_SetAllDirty));
    XLua.Utils.RegisterFunc(L, -3, "SetLayoutDirty", new lua_CSFunction(UnityEngineUIGraphicWrap._m_SetLayoutDirty));
    XLua.Utils.RegisterFunc(L, -3, "SetVerticesDirty", new lua_CSFunction(UnityEngineUIGraphicWrap._m_SetVerticesDirty));
    XLua.Utils.RegisterFunc(L, -3, "SetMaterialDirty", new lua_CSFunction(UnityEngineUIGraphicWrap._m_SetMaterialDirty));
    XLua.Utils.RegisterFunc(L, -3, "SetRaycastDirty", new lua_CSFunction(UnityEngineUIGraphicWrap._m_SetRaycastDirty));
    XLua.Utils.RegisterFunc(L, -3, "OnCullingChanged", new lua_CSFunction(UnityEngineUIGraphicWrap._m_OnCullingChanged));
    XLua.Utils.RegisterFunc(L, -3, "Rebuild", new lua_CSFunction(UnityEngineUIGraphicWrap._m_Rebuild));
    XLua.Utils.RegisterFunc(L, -3, "LayoutComplete", new lua_CSFunction(UnityEngineUIGraphicWrap._m_LayoutComplete));
    XLua.Utils.RegisterFunc(L, -3, "GraphicUpdateComplete", new lua_CSFunction(UnityEngineUIGraphicWrap._m_GraphicUpdateComplete));
    XLua.Utils.RegisterFunc(L, -3, "SetNativeSize", new lua_CSFunction(UnityEngineUIGraphicWrap._m_SetNativeSize));
    XLua.Utils.RegisterFunc(L, -3, "Raycast", new lua_CSFunction(UnityEngineUIGraphicWrap._m_Raycast));
    XLua.Utils.RegisterFunc(L, -3, "PixelAdjustPoint", new lua_CSFunction(UnityEngineUIGraphicWrap._m_PixelAdjustPoint));
    XLua.Utils.RegisterFunc(L, -3, "GetPixelAdjustedRect", new lua_CSFunction(UnityEngineUIGraphicWrap._m_GetPixelAdjustedRect));
    XLua.Utils.RegisterFunc(L, -3, "CrossFadeColor", new lua_CSFunction(UnityEngineUIGraphicWrap._m_CrossFadeColor));
    XLua.Utils.RegisterFunc(L, -3, "CrossFadeAlpha", new lua_CSFunction(UnityEngineUIGraphicWrap._m_CrossFadeAlpha));
    XLua.Utils.RegisterFunc(L, -3, "RegisterDirtyLayoutCallback", new lua_CSFunction(UnityEngineUIGraphicWrap._m_RegisterDirtyLayoutCallback));
    XLua.Utils.RegisterFunc(L, -3, "UnregisterDirtyLayoutCallback", new lua_CSFunction(UnityEngineUIGraphicWrap._m_UnregisterDirtyLayoutCallback));
    XLua.Utils.RegisterFunc(L, -3, "RegisterDirtyVerticesCallback", new lua_CSFunction(UnityEngineUIGraphicWrap._m_RegisterDirtyVerticesCallback));
    XLua.Utils.RegisterFunc(L, -3, "UnregisterDirtyVerticesCallback", new lua_CSFunction(UnityEngineUIGraphicWrap._m_UnregisterDirtyVerticesCallback));
    XLua.Utils.RegisterFunc(L, -3, "RegisterDirtyMaterialCallback", new lua_CSFunction(UnityEngineUIGraphicWrap._m_RegisterDirtyMaterialCallback));
    XLua.Utils.RegisterFunc(L, -3, "UnregisterDirtyMaterialCallback", new lua_CSFunction(UnityEngineUIGraphicWrap._m_UnregisterDirtyMaterialCallback));
    XLua.Utils.RegisterFunc(L, -3, "DOColor", new lua_CSFunction(UnityEngineUIGraphicWrap._m_DOColor));
    XLua.Utils.RegisterFunc(L, -3, "DOFade", new lua_CSFunction(UnityEngineUIGraphicWrap._m_DOFade));
    XLua.Utils.RegisterFunc(L, -3, "DOBlendableColor", new lua_CSFunction(UnityEngineUIGraphicWrap._m_DOBlendableColor));
    XLua.Utils.RegisterFunc(L, -2, "color", new lua_CSFunction(UnityEngineUIGraphicWrap._g_get_color));
    XLua.Utils.RegisterFunc(L, -2, "raycastTarget", new lua_CSFunction(UnityEngineUIGraphicWrap._g_get_raycastTarget));
    XLua.Utils.RegisterFunc(L, -2, "raycastPadding", new lua_CSFunction(UnityEngineUIGraphicWrap._g_get_raycastPadding));
    XLua.Utils.RegisterFunc(L, -2, "depth", new lua_CSFunction(UnityEngineUIGraphicWrap._g_get_depth));
    XLua.Utils.RegisterFunc(L, -2, "rectTransform", new lua_CSFunction(UnityEngineUIGraphicWrap._g_get_rectTransform));
    XLua.Utils.RegisterFunc(L, -2, "canvas", new lua_CSFunction(UnityEngineUIGraphicWrap._g_get_canvas));
    XLua.Utils.RegisterFunc(L, -2, "canvasRenderer", new lua_CSFunction(UnityEngineUIGraphicWrap._g_get_canvasRenderer));
    XLua.Utils.RegisterFunc(L, -2, "defaultMaterial", new lua_CSFunction(UnityEngineUIGraphicWrap._g_get_defaultMaterial));
    XLua.Utils.RegisterFunc(L, -2, "material", new lua_CSFunction(UnityEngineUIGraphicWrap._g_get_material));
    XLua.Utils.RegisterFunc(L, -2, "materialForRendering", new lua_CSFunction(UnityEngineUIGraphicWrap._g_get_materialForRendering));
    XLua.Utils.RegisterFunc(L, -2, "mainTexture", new lua_CSFunction(UnityEngineUIGraphicWrap._g_get_mainTexture));
    XLua.Utils.RegisterFunc(L, -1, "color", new lua_CSFunction(UnityEngineUIGraphicWrap._s_set_color));
    XLua.Utils.RegisterFunc(L, -1, "raycastTarget", new lua_CSFunction(UnityEngineUIGraphicWrap._s_set_raycastTarget));
    XLua.Utils.RegisterFunc(L, -1, "raycastPadding", new lua_CSFunction(UnityEngineUIGraphicWrap._s_set_raycastPadding));
    XLua.Utils.RegisterFunc(L, -1, "material", new lua_CSFunction(UnityEngineUIGraphicWrap._s_set_material));
    XLua.Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineUIGraphicWrap.__CreateInstance), 1, 1, 0);
    XLua.Utils.RegisterFunc(L, -2, "defaultGraphicMaterial", new lua_CSFunction(UnityEngineUIGraphicWrap._g_get_defaultGraphicMaterial));
    XLua.Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "UnityEngine.UI.Graphic does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAllDirty(IntPtr L)
  {
    try
    {
      ((Graphic) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetAllDirty();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLayoutDirty(IntPtr L)
  {
    try
    {
      ((Graphic) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetLayoutDirty();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetVerticesDirty(IntPtr L)
  {
    try
    {
      ((Graphic) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetVerticesDirty();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetMaterialDirty(IntPtr L)
  {
    try
    {
      ((Graphic) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetMaterialDirty();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetRaycastDirty(IntPtr L)
  {
    try
    {
      ((Graphic) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetRaycastDirty();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnCullingChanged(IntPtr L)
  {
    try
    {
      ((Graphic) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnCullingChanged();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Rebuild(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Graphic csObj = (Graphic) objectTranslator.FastGetCSObj(L, 1);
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
      ((Graphic) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LayoutComplete();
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
      ((Graphic) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GraphicUpdateComplete();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetNativeSize(IntPtr L)
  {
    try
    {
      ((Graphic) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetNativeSize();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Raycast(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Graphic csObj = (Graphic) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      Camera eventCamera = (Camera) objectTranslator.GetObject(L, 3, typeof (Camera));
      bool stackPos = csObj.Raycast(val, eventCamera);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PixelAdjustPoint(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Graphic csObj = (Graphic) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val1;
      objectTranslator.Get(L, 2, out val1);
      Vector2 val2 = csObj.PixelAdjustPoint(val1);
      objectTranslator.PushUnityEngineVector2(L, val2);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPixelAdjustedRect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Rect pixelAdjustedRect = ((Graphic) objectTranslator.FastGetCSObj(L, 1)).GetPixelAdjustedRect();
      objectTranslator.Push(L, (object) pixelAdjustedRect);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CrossFadeColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Graphic csObj = (Graphic) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 5 && objectTranslator.Assignable<Color>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        Color val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool ignoreTimeScale = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        bool useAlpha = XLua.LuaDLL.Lua.lua_toboolean(L, 5);
        csObj.CrossFadeColor(val, duration, ignoreTimeScale, useAlpha);
        return 0;
      }
      if (num == 6)
      {
        if (objectTranslator.Assignable<Color>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 5))
              {
                if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6))
                {
                  Color val;
                  objectTranslator.Get(L, 2, out val);
                  float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
                  bool ignoreTimeScale = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
                  bool useAlpha = XLua.LuaDLL.Lua.lua_toboolean(L, 5);
                  bool useRGB = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
                  csObj.CrossFadeColor(val, duration, ignoreTimeScale, useAlpha, useRGB);
                  return 0;
                }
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.UI.Graphic.CrossFadeColor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CrossFadeAlpha(IntPtr L)
  {
    try
    {
      Graphic csObj = (Graphic) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
      double alpha = (double) num1;
      double duration = (double) num2;
      int num3 = flag ? 1 : 0;
      csObj.CrossFadeAlpha((float) alpha, (float) duration, num3 != 0);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RegisterDirtyLayoutCallback(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Graphic) objectTranslator.FastGetCSObj(L, 1)).RegisterDirtyLayoutCallback(objectTranslator.GetDelegate<UnityAction>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UnregisterDirtyLayoutCallback(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Graphic) objectTranslator.FastGetCSObj(L, 1)).UnregisterDirtyLayoutCallback(objectTranslator.GetDelegate<UnityAction>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RegisterDirtyVerticesCallback(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Graphic) objectTranslator.FastGetCSObj(L, 1)).RegisterDirtyVerticesCallback(objectTranslator.GetDelegate<UnityAction>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UnregisterDirtyVerticesCallback(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Graphic) objectTranslator.FastGetCSObj(L, 1)).UnregisterDirtyVerticesCallback(objectTranslator.GetDelegate<UnityAction>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RegisterDirtyMaterialCallback(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Graphic) objectTranslator.FastGetCSObj(L, 1)).RegisterDirtyMaterialCallback(objectTranslator.GetDelegate<UnityAction>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UnregisterDirtyMaterialCallback(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Graphic) objectTranslator.FastGetCSObj(L, 1)).UnregisterDirtyMaterialCallback(objectTranslator.GetDelegate<UnityAction>(L, 2));
      return 0;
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
      Graphic csObj = (Graphic) objectTranslator.FastGetCSObj(L, 1);
      Color val;
      objectTranslator.Get(L, 2, out val);
      float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      TweenerCore<Color, Color, ColorOptions> o = csObj.DOColor(val, duration);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOFade(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Graphic csObj = (Graphic) objectTranslator.FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double endValue = (double) num1;
      double duration = (double) num2;
      TweenerCore<Color, Color, ColorOptions> o = csObj.DOFade((float) endValue, (float) duration);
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
      Graphic csObj = (Graphic) objectTranslator.FastGetCSObj(L, 1);
      Color val;
      objectTranslator.Get(L, 2, out val);
      float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      Tweener o = csObj.DOBlendableColor(val, duration);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_defaultGraphicMaterial(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Graphic.defaultGraphicMaterial);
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
      Graphic csObj = (Graphic) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineColor(L, csObj.color);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_raycastTarget(IntPtr L)
  {
    try
    {
      Graphic csObj = (Graphic) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.raycastTarget);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_raycastPadding(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Graphic csObj = (Graphic) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector4(L, csObj.raycastPadding);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_depth(IntPtr L)
  {
    try
    {
      Graphic csObj = (Graphic) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.depth);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_rectTransform(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Graphic csObj = (Graphic) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.rectTransform);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_canvas(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Graphic csObj = (Graphic) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.canvas);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_canvasRenderer(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Graphic csObj = (Graphic) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.canvasRenderer);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_defaultMaterial(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Graphic csObj = (Graphic) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.defaultMaterial);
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
      Graphic csObj = (Graphic) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.material);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_materialForRendering(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Graphic csObj = (Graphic) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.materialForRendering);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_mainTexture(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Graphic csObj = (Graphic) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.mainTexture);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_color(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Graphic csObj = (Graphic) objectTranslator.FastGetCSObj(L, 1);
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
  private static int _s_set_raycastTarget(IntPtr L)
  {
    try
    {
      ((Graphic) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).raycastTarget = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_raycastPadding(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Graphic csObj = (Graphic) objectTranslator.FastGetCSObj(L, 1);
      Vector4 val;
      objectTranslator.Get(L, 2, out val);
      csObj.raycastPadding = val;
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
      ((Graphic) objectTranslator.FastGetCSObj(L, 1)).material = (Material) objectTranslator.GetObject(L, 2, typeof (Material));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
