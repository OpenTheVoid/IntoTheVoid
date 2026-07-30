// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineUIImageWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System;
using TPSData;
using UnityEngine;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineUIImageWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Image);
    XLua.Utils.BeginObjectRegister(type, L, translator, 0, 21, 23, 13);
    XLua.Utils.RegisterFunc(L, -3, "DisableSpriteOptimizations", new lua_CSFunction(UnityEngineUIImageWrap._m_DisableSpriteOptimizations));
    XLua.Utils.RegisterFunc(L, -3, "OnBeforeSerialize", new lua_CSFunction(UnityEngineUIImageWrap._m_OnBeforeSerialize));
    XLua.Utils.RegisterFunc(L, -3, "OnAfterDeserialize", new lua_CSFunction(UnityEngineUIImageWrap._m_OnAfterDeserialize));
    XLua.Utils.RegisterFunc(L, -3, "SetNativeSize", new lua_CSFunction(UnityEngineUIImageWrap._m_SetNativeSize));
    XLua.Utils.RegisterFunc(L, -3, "CalculateLayoutInputHorizontal", new lua_CSFunction(UnityEngineUIImageWrap._m_CalculateLayoutInputHorizontal));
    XLua.Utils.RegisterFunc(L, -3, "CalculateLayoutInputVertical", new lua_CSFunction(UnityEngineUIImageWrap._m_CalculateLayoutInputVertical));
    XLua.Utils.RegisterFunc(L, -3, "IsRaycastLocationValid", new lua_CSFunction(UnityEngineUIImageWrap._m_IsRaycastLocationValid));
    XLua.Utils.RegisterFunc(L, -3, "BrandTypeToSprite", new lua_CSFunction(UnityEngineUIImageWrap._m_BrandTypeToSprite));
    XLua.Utils.RegisterFunc(L, -3, "ModTypeToSprite", new lua_CSFunction(UnityEngineUIImageWrap._m_ModTypeToSprite));
    XLua.Utils.RegisterFunc(L, -3, "ElementTypeToSprite", new lua_CSFunction(UnityEngineUIImageWrap._m_ElementTypeToSprite));
    XLua.Utils.RegisterFunc(L, -3, "PolarityTypeToSprite", new lua_CSFunction(UnityEngineUIImageWrap._m_PolarityTypeToSprite));
    XLua.Utils.RegisterFunc(L, -3, "ReleaseImgSprite", new lua_CSFunction(UnityEngineUIImageWrap._m_ReleaseImgSprite));
    XLua.Utils.RegisterFunc(L, -3, "SetSprite", new lua_CSFunction(UnityEngineUIImageWrap._m_SetSprite));
    XLua.Utils.RegisterFunc(L, -3, "SetSpriteNeedThrow", new lua_CSFunction(UnityEngineUIImageWrap._m_SetSpriteNeedThrow));
    XLua.Utils.RegisterFunc(L, -3, "SafeImgSetSprite", new lua_CSFunction(UnityEngineUIImageWrap._m_SafeImgSetSprite));
    XLua.Utils.RegisterFunc(L, -3, "RgbToColor", new lua_CSFunction(UnityEngineUIImageWrap._m_RgbToColor));
    XLua.Utils.RegisterFunc(L, -3, "DOColor", new lua_CSFunction(UnityEngineUIImageWrap._m_DOColor));
    XLua.Utils.RegisterFunc(L, -3, "DOFade", new lua_CSFunction(UnityEngineUIImageWrap._m_DOFade));
    XLua.Utils.RegisterFunc(L, -3, "DOFillAmount", new lua_CSFunction(UnityEngineUIImageWrap._m_DOFillAmount));
    XLua.Utils.RegisterFunc(L, -3, "DOGradientColor", new lua_CSFunction(UnityEngineUIImageWrap._m_DOGradientColor));
    XLua.Utils.RegisterFunc(L, -3, "DOBlendableColor", new lua_CSFunction(UnityEngineUIImageWrap._m_DOBlendableColor));
    XLua.Utils.RegisterFunc(L, -2, "sprite", new lua_CSFunction(UnityEngineUIImageWrap._g_get_sprite));
    XLua.Utils.RegisterFunc(L, -2, "overrideSprite", new lua_CSFunction(UnityEngineUIImageWrap._g_get_overrideSprite));
    XLua.Utils.RegisterFunc(L, -2, "type", new lua_CSFunction(UnityEngineUIImageWrap._g_get_type));
    XLua.Utils.RegisterFunc(L, -2, "preserveAspect", new lua_CSFunction(UnityEngineUIImageWrap._g_get_preserveAspect));
    XLua.Utils.RegisterFunc(L, -2, "fillCenter", new lua_CSFunction(UnityEngineUIImageWrap._g_get_fillCenter));
    XLua.Utils.RegisterFunc(L, -2, "fillMethod", new lua_CSFunction(UnityEngineUIImageWrap._g_get_fillMethod));
    XLua.Utils.RegisterFunc(L, -2, "fillAmount", new lua_CSFunction(UnityEngineUIImageWrap._g_get_fillAmount));
    XLua.Utils.RegisterFunc(L, -2, "fillClockwise", new lua_CSFunction(UnityEngineUIImageWrap._g_get_fillClockwise));
    XLua.Utils.RegisterFunc(L, -2, "fillOrigin", new lua_CSFunction(UnityEngineUIImageWrap._g_get_fillOrigin));
    XLua.Utils.RegisterFunc(L, -2, "alphaHitTestMinimumThreshold", new lua_CSFunction(UnityEngineUIImageWrap._g_get_alphaHitTestMinimumThreshold));
    XLua.Utils.RegisterFunc(L, -2, "useSpriteMesh", new lua_CSFunction(UnityEngineUIImageWrap._g_get_useSpriteMesh));
    XLua.Utils.RegisterFunc(L, -2, "mainTexture", new lua_CSFunction(UnityEngineUIImageWrap._g_get_mainTexture));
    XLua.Utils.RegisterFunc(L, -2, "hasBorder", new lua_CSFunction(UnityEngineUIImageWrap._g_get_hasBorder));
    XLua.Utils.RegisterFunc(L, -2, "pixelsPerUnitMultiplier", new lua_CSFunction(UnityEngineUIImageWrap._g_get_pixelsPerUnitMultiplier));
    XLua.Utils.RegisterFunc(L, -2, "pixelsPerUnit", new lua_CSFunction(UnityEngineUIImageWrap._g_get_pixelsPerUnit));
    XLua.Utils.RegisterFunc(L, -2, "material", new lua_CSFunction(UnityEngineUIImageWrap._g_get_material));
    XLua.Utils.RegisterFunc(L, -2, "minWidth", new lua_CSFunction(UnityEngineUIImageWrap._g_get_minWidth));
    XLua.Utils.RegisterFunc(L, -2, "preferredWidth", new lua_CSFunction(UnityEngineUIImageWrap._g_get_preferredWidth));
    XLua.Utils.RegisterFunc(L, -2, "flexibleWidth", new lua_CSFunction(UnityEngineUIImageWrap._g_get_flexibleWidth));
    XLua.Utils.RegisterFunc(L, -2, "minHeight", new lua_CSFunction(UnityEngineUIImageWrap._g_get_minHeight));
    XLua.Utils.RegisterFunc(L, -2, "preferredHeight", new lua_CSFunction(UnityEngineUIImageWrap._g_get_preferredHeight));
    XLua.Utils.RegisterFunc(L, -2, "flexibleHeight", new lua_CSFunction(UnityEngineUIImageWrap._g_get_flexibleHeight));
    XLua.Utils.RegisterFunc(L, -2, "layoutPriority", new lua_CSFunction(UnityEngineUIImageWrap._g_get_layoutPriority));
    XLua.Utils.RegisterFunc(L, -1, "sprite", new lua_CSFunction(UnityEngineUIImageWrap._s_set_sprite));
    XLua.Utils.RegisterFunc(L, -1, "overrideSprite", new lua_CSFunction(UnityEngineUIImageWrap._s_set_overrideSprite));
    XLua.Utils.RegisterFunc(L, -1, "type", new lua_CSFunction(UnityEngineUIImageWrap._s_set_type));
    XLua.Utils.RegisterFunc(L, -1, "preserveAspect", new lua_CSFunction(UnityEngineUIImageWrap._s_set_preserveAspect));
    XLua.Utils.RegisterFunc(L, -1, "fillCenter", new lua_CSFunction(UnityEngineUIImageWrap._s_set_fillCenter));
    XLua.Utils.RegisterFunc(L, -1, "fillMethod", new lua_CSFunction(UnityEngineUIImageWrap._s_set_fillMethod));
    XLua.Utils.RegisterFunc(L, -1, "fillAmount", new lua_CSFunction(UnityEngineUIImageWrap._s_set_fillAmount));
    XLua.Utils.RegisterFunc(L, -1, "fillClockwise", new lua_CSFunction(UnityEngineUIImageWrap._s_set_fillClockwise));
    XLua.Utils.RegisterFunc(L, -1, "fillOrigin", new lua_CSFunction(UnityEngineUIImageWrap._s_set_fillOrigin));
    XLua.Utils.RegisterFunc(L, -1, "alphaHitTestMinimumThreshold", new lua_CSFunction(UnityEngineUIImageWrap._s_set_alphaHitTestMinimumThreshold));
    XLua.Utils.RegisterFunc(L, -1, "useSpriteMesh", new lua_CSFunction(UnityEngineUIImageWrap._s_set_useSpriteMesh));
    XLua.Utils.RegisterFunc(L, -1, "pixelsPerUnitMultiplier", new lua_CSFunction(UnityEngineUIImageWrap._s_set_pixelsPerUnitMultiplier));
    XLua.Utils.RegisterFunc(L, -1, "material", new lua_CSFunction(UnityEngineUIImageWrap._s_set_material));
    XLua.Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineUIImageWrap.__CreateInstance), 1, 1, 0);
    XLua.Utils.RegisterFunc(L, -2, "defaultETC1GraphicMaterial", new lua_CSFunction(UnityEngineUIImageWrap._g_get_defaultETC1GraphicMaterial));
    XLua.Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "UnityEngine.UI.Image does not have a constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DisableSpriteOptimizations(IntPtr L)
  {
    try
    {
      ((Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DisableSpriteOptimizations();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnBeforeSerialize(IntPtr L)
  {
    try
    {
      ((Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnBeforeSerialize();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnAfterDeserialize(IntPtr L)
  {
    try
    {
      ((Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnAfterDeserialize();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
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

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalculateLayoutInputHorizontal(IntPtr L)
  {
    try
    {
      ((Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateLayoutInputHorizontal();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalculateLayoutInputVertical(IntPtr L)
  {
    try
    {
      ((Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateLayoutInputVertical();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsRaycastLocationValid(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Image csObj = (Image) objectTranslator.FastGetCSObj(L, 1);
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

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BrandTypeToSprite(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Image csObj = (Image) objectTranslator.FastGetCSObj(L, 1);
      BrandType val;
      objectTranslator.Get(L, 2, out val);
      csObj.BrandTypeToSprite(val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ModTypeToSprite(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Image csObj = (Image) objectTranslator.FastGetCSObj(L, 1);
      ModType val;
      objectTranslator.Get(L, 2, out val);
      csObj.ModTypeToSprite(val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ElementTypeToSprite(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Image csObj = (Image) objectTranslator.FastGetCSObj(L, 1);
      ElementFlag val;
      objectTranslator.Get(L, 2, out val);
      csObj.ElementTypeToSprite(val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PolarityTypeToSprite(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Image csObj = (Image) objectTranslator.FastGetCSObj(L, 1);
      PolarityType val;
      objectTranslator.Get(L, 2, out val);
      csObj.PolarityTypeToSprite(val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ReleaseImgSprite(IntPtr L)
  {
    try
    {
      ((Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ReleaseImgSprite();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetSprite(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Image csObj = (Image) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Action callBack = objectTranslator.GetDelegate<Action>(L, 3);
        csObj.SetSprite(resID, callBack);
        return 0;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        csObj.SetSprite(resID);
        return 0;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action>(L, 3))
      {
        string resPath = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Action callBack = objectTranslator.GetDelegate<Action>(L, 3);
        csObj.SetSprite(resPath, callBack);
        return 0;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_11;
        }
        string resPath = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        csObj.SetSprite(resPath);
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_11:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.UI.Image.SetSprite!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetSpriteNeedThrow(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Image csObj = (Image) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Action callBack = objectTranslator.GetDelegate<Action>(L, 3);
        csObj.SetSpriteNeedThrow(resID, callBack);
        return 0;
      }
      if (num == 2)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
          csObj.SetSpriteNeedThrow(resID);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.UI.Image.SetSpriteNeedThrow!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SafeImgSetSprite(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Image csObj = (Image) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Action callBack = objectTranslator.GetDelegate<Action>(L, 3);
        csObj.SafeImgSetSprite(resID, callBack);
        return 0;
      }
      if (num == 2)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
          csObj.SafeImgSetSprite(resID);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.UI.Image.SafeImgSetSprite!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RgbToColor(IntPtr L)
  {
    try
    {
      ((Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RgbToColor(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Image csObj = (Image) objectTranslator.FastGetCSObj(L, 1);
      Color val;
      objectTranslator.Get(L, 2, out val);
      float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      TweenerCore<Color, Color, ColorOptions> o = DOTweenModuleUI.DOColor(csObj, val, duration);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOFade(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Image csObj = (Image) objectTranslator.FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double endValue = (double) num1;
      double duration = (double) num2;
      TweenerCore<Color, Color, ColorOptions> o = DOTweenModuleUI.DOFade(csObj, (float) endValue, (float) duration);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOFillAmount(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Image csObj = (Image) objectTranslator.FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double endValue = (double) num1;
      double duration = (double) num2;
      TweenerCore<float, float, FloatOptions> o = csObj.DOFillAmount((float) endValue, (float) duration);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOGradientColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sequence o = ((Image) objectTranslator.FastGetCSObj(L, 1)).DOGradientColor((Gradient) objectTranslator.GetObject(L, 2, typeof (Gradient)), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOBlendableColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Image csObj = (Image) objectTranslator.FastGetCSObj(L, 1);
      Color val;
      objectTranslator.Get(L, 2, out val);
      float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      Tweener o = DOTweenModuleUI.DOBlendableColor(csObj, val, duration);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_sprite(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Image csObj = (Image) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.sprite);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_overrideSprite(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Image csObj = (Image) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.overrideSprite);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_type(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Image csObj = (Image) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.type);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_preserveAspect(IntPtr L)
  {
    try
    {
      Image csObj = (Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.preserveAspect);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fillCenter(IntPtr L)
  {
    try
    {
      Image csObj = (Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.fillCenter);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fillMethod(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Image csObj = (Image) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.fillMethod);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fillAmount(IntPtr L)
  {
    try
    {
      Image csObj = (Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.fillAmount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fillClockwise(IntPtr L)
  {
    try
    {
      Image csObj = (Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.fillClockwise);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fillOrigin(IntPtr L)
  {
    try
    {
      Image csObj = (Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.fillOrigin);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_alphaHitTestMinimumThreshold(IntPtr L)
  {
    try
    {
      Image csObj = (Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.alphaHitTestMinimumThreshold);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_useSpriteMesh(IntPtr L)
  {
    try
    {
      Image csObj = (Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.useSpriteMesh);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_defaultETC1GraphicMaterial(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) Image.defaultETC1GraphicMaterial);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_mainTexture(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Image csObj = (Image) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.mainTexture);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_hasBorder(IntPtr L)
  {
    try
    {
      Image csObj = (Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.hasBorder);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_pixelsPerUnitMultiplier(IntPtr L)
  {
    try
    {
      Image csObj = (Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.pixelsPerUnitMultiplier);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_pixelsPerUnit(IntPtr L)
  {
    try
    {
      Image csObj = (Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.pixelsPerUnit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_material(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Image csObj = (Image) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.material);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_minWidth(IntPtr L)
  {
    try
    {
      Image csObj = (Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.minWidth);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_preferredWidth(IntPtr L)
  {
    try
    {
      Image csObj = (Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.preferredWidth);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_flexibleWidth(IntPtr L)
  {
    try
    {
      Image csObj = (Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.flexibleWidth);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_minHeight(IntPtr L)
  {
    try
    {
      Image csObj = (Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.minHeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_preferredHeight(IntPtr L)
  {
    try
    {
      Image csObj = (Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.preferredHeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_flexibleHeight(IntPtr L)
  {
    try
    {
      Image csObj = (Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.flexibleHeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_layoutPriority(IntPtr L)
  {
    try
    {
      Image csObj = (Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.layoutPriority);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_sprite(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Image) objectTranslator.FastGetCSObj(L, 1)).sprite = (Sprite) objectTranslator.GetObject(L, 2, typeof (Sprite));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_overrideSprite(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Image) objectTranslator.FastGetCSObj(L, 1)).overrideSprite = (Sprite) objectTranslator.GetObject(L, 2, typeof (Sprite));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_type(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Image csObj = (Image) objectTranslator.FastGetCSObj(L, 1);
      Image.Type v;
      objectTranslator.Get<Image.Type>(L, 2, out v);
      csObj.type = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_preserveAspect(IntPtr L)
  {
    try
    {
      ((Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).preserveAspect = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_fillCenter(IntPtr L)
  {
    try
    {
      ((Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fillCenter = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_fillMethod(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Image csObj = (Image) objectTranslator.FastGetCSObj(L, 1);
      Image.FillMethod v;
      objectTranslator.Get<Image.FillMethod>(L, 2, out v);
      csObj.fillMethod = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_fillAmount(IntPtr L)
  {
    try
    {
      ((Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fillAmount = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_fillClockwise(IntPtr L)
  {
    try
    {
      ((Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fillClockwise = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_fillOrigin(IntPtr L)
  {
    try
    {
      ((Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fillOrigin = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_alphaHitTestMinimumThreshold(IntPtr L)
  {
    try
    {
      ((Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).alphaHitTestMinimumThreshold = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_useSpriteMesh(IntPtr L)
  {
    try
    {
      ((Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useSpriteMesh = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_pixelsPerUnitMultiplier(IntPtr L)
  {
    try
    {
      ((Image) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).pixelsPerUnitMultiplier = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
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
