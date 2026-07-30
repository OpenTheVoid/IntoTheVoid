// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineUITextWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System;
using UnityEngine;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineUITextWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Text);
    XLua.Utils.BeginObjectRegister(type, L, translator, 0, 8, 24, 13);
    XLua.Utils.RegisterFunc(L, -3, "FontTextureChanged", new lua_CSFunction(UnityEngineUITextWrap._m_FontTextureChanged));
    XLua.Utils.RegisterFunc(L, -3, "GetGenerationSettings", new lua_CSFunction(UnityEngineUITextWrap._m_GetGenerationSettings));
    XLua.Utils.RegisterFunc(L, -3, "CalculateLayoutInputHorizontal", new lua_CSFunction(UnityEngineUITextWrap._m_CalculateLayoutInputHorizontal));
    XLua.Utils.RegisterFunc(L, -3, "CalculateLayoutInputVertical", new lua_CSFunction(UnityEngineUITextWrap._m_CalculateLayoutInputVertical));
    XLua.Utils.RegisterFunc(L, -3, "DOColor", new lua_CSFunction(UnityEngineUITextWrap._m_DOColor));
    XLua.Utils.RegisterFunc(L, -3, "DOFade", new lua_CSFunction(UnityEngineUITextWrap._m_DOFade));
    XLua.Utils.RegisterFunc(L, -3, "DOText", new lua_CSFunction(UnityEngineUITextWrap._m_DOText));
    XLua.Utils.RegisterFunc(L, -3, "DOBlendableColor", new lua_CSFunction(UnityEngineUITextWrap._m_DOBlendableColor));
    XLua.Utils.RegisterFunc(L, -2, "cachedTextGenerator", new lua_CSFunction(UnityEngineUITextWrap._g_get_cachedTextGenerator));
    XLua.Utils.RegisterFunc(L, -2, "cachedTextGeneratorForLayout", new lua_CSFunction(UnityEngineUITextWrap._g_get_cachedTextGeneratorForLayout));
    XLua.Utils.RegisterFunc(L, -2, "mainTexture", new lua_CSFunction(UnityEngineUITextWrap._g_get_mainTexture));
    XLua.Utils.RegisterFunc(L, -2, "font", new lua_CSFunction(UnityEngineUITextWrap._g_get_font));
    XLua.Utils.RegisterFunc(L, -2, "text", new lua_CSFunction(UnityEngineUITextWrap._g_get_text));
    XLua.Utils.RegisterFunc(L, -2, "supportRichText", new lua_CSFunction(UnityEngineUITextWrap._g_get_supportRichText));
    XLua.Utils.RegisterFunc(L, -2, "resizeTextForBestFit", new lua_CSFunction(UnityEngineUITextWrap._g_get_resizeTextForBestFit));
    XLua.Utils.RegisterFunc(L, -2, "resizeTextMinSize", new lua_CSFunction(UnityEngineUITextWrap._g_get_resizeTextMinSize));
    XLua.Utils.RegisterFunc(L, -2, "resizeTextMaxSize", new lua_CSFunction(UnityEngineUITextWrap._g_get_resizeTextMaxSize));
    XLua.Utils.RegisterFunc(L, -2, "alignment", new lua_CSFunction(UnityEngineUITextWrap._g_get_alignment));
    XLua.Utils.RegisterFunc(L, -2, "alignByGeometry", new lua_CSFunction(UnityEngineUITextWrap._g_get_alignByGeometry));
    XLua.Utils.RegisterFunc(L, -2, "fontSize", new lua_CSFunction(UnityEngineUITextWrap._g_get_fontSize));
    XLua.Utils.RegisterFunc(L, -2, "horizontalOverflow", new lua_CSFunction(UnityEngineUITextWrap._g_get_horizontalOverflow));
    XLua.Utils.RegisterFunc(L, -2, "verticalOverflow", new lua_CSFunction(UnityEngineUITextWrap._g_get_verticalOverflow));
    XLua.Utils.RegisterFunc(L, -2, "lineSpacing", new lua_CSFunction(UnityEngineUITextWrap._g_get_lineSpacing));
    XLua.Utils.RegisterFunc(L, -2, "fontStyle", new lua_CSFunction(UnityEngineUITextWrap._g_get_fontStyle));
    XLua.Utils.RegisterFunc(L, -2, "pixelsPerUnit", new lua_CSFunction(UnityEngineUITextWrap._g_get_pixelsPerUnit));
    XLua.Utils.RegisterFunc(L, -2, "minWidth", new lua_CSFunction(UnityEngineUITextWrap._g_get_minWidth));
    XLua.Utils.RegisterFunc(L, -2, "preferredWidth", new lua_CSFunction(UnityEngineUITextWrap._g_get_preferredWidth));
    XLua.Utils.RegisterFunc(L, -2, "flexibleWidth", new lua_CSFunction(UnityEngineUITextWrap._g_get_flexibleWidth));
    XLua.Utils.RegisterFunc(L, -2, "minHeight", new lua_CSFunction(UnityEngineUITextWrap._g_get_minHeight));
    XLua.Utils.RegisterFunc(L, -2, "preferredHeight", new lua_CSFunction(UnityEngineUITextWrap._g_get_preferredHeight));
    XLua.Utils.RegisterFunc(L, -2, "flexibleHeight", new lua_CSFunction(UnityEngineUITextWrap._g_get_flexibleHeight));
    XLua.Utils.RegisterFunc(L, -2, "layoutPriority", new lua_CSFunction(UnityEngineUITextWrap._g_get_layoutPriority));
    XLua.Utils.RegisterFunc(L, -1, "font", new lua_CSFunction(UnityEngineUITextWrap._s_set_font));
    XLua.Utils.RegisterFunc(L, -1, "text", new lua_CSFunction(UnityEngineUITextWrap._s_set_text));
    XLua.Utils.RegisterFunc(L, -1, "supportRichText", new lua_CSFunction(UnityEngineUITextWrap._s_set_supportRichText));
    XLua.Utils.RegisterFunc(L, -1, "resizeTextForBestFit", new lua_CSFunction(UnityEngineUITextWrap._s_set_resizeTextForBestFit));
    XLua.Utils.RegisterFunc(L, -1, "resizeTextMinSize", new lua_CSFunction(UnityEngineUITextWrap._s_set_resizeTextMinSize));
    XLua.Utils.RegisterFunc(L, -1, "resizeTextMaxSize", new lua_CSFunction(UnityEngineUITextWrap._s_set_resizeTextMaxSize));
    XLua.Utils.RegisterFunc(L, -1, "alignment", new lua_CSFunction(UnityEngineUITextWrap._s_set_alignment));
    XLua.Utils.RegisterFunc(L, -1, "alignByGeometry", new lua_CSFunction(UnityEngineUITextWrap._s_set_alignByGeometry));
    XLua.Utils.RegisterFunc(L, -1, "fontSize", new lua_CSFunction(UnityEngineUITextWrap._s_set_fontSize));
    XLua.Utils.RegisterFunc(L, -1, "horizontalOverflow", new lua_CSFunction(UnityEngineUITextWrap._s_set_horizontalOverflow));
    XLua.Utils.RegisterFunc(L, -1, "verticalOverflow", new lua_CSFunction(UnityEngineUITextWrap._s_set_verticalOverflow));
    XLua.Utils.RegisterFunc(L, -1, "lineSpacing", new lua_CSFunction(UnityEngineUITextWrap._s_set_lineSpacing));
    XLua.Utils.RegisterFunc(L, -1, "fontStyle", new lua_CSFunction(UnityEngineUITextWrap._s_set_fontStyle));
    XLua.Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineUITextWrap.__CreateInstance), 2, 0, 0);
    XLua.Utils.RegisterFunc(L, -4, "GetTextAnchorPivot", new lua_CSFunction(UnityEngineUITextWrap._m_GetTextAnchorPivot_xlua_st_));
    XLua.Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "UnityEngine.UI.Text does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FontTextureChanged(IntPtr L)
  {
    try
    {
      ((Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FontTextureChanged();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetGenerationSettings(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Text csObj = (Text) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      TextGenerationSettings generationSettings = csObj.GetGenerationSettings(val);
      objectTranslator.Push(L, (object) generationSettings);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTextAnchorPivot_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TextAnchor v;
      objectTranslator.Get<TextAnchor>(L, 1, out v);
      Vector2 textAnchorPivot = Text.GetTextAnchorPivot(v);
      objectTranslator.PushUnityEngineVector2(L, textAnchorPivot);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalculateLayoutInputHorizontal(IntPtr L)
  {
    try
    {
      ((Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateLayoutInputHorizontal();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalculateLayoutInputVertical(IntPtr L)
  {
    try
    {
      ((Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateLayoutInputVertical();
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
      Text csObj = (Text) objectTranslator.FastGetCSObj(L, 1);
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

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOFade(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Text csObj = (Text) objectTranslator.FastGetCSObj(L, 1);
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

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOText(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Text csObj = (Text) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 6 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<ScrambleMode>(L, 5) && (XLua.LuaDLL.Lua.lua_isnil(L, 6) || XLua.LuaDLL.Lua.lua_type(L, 6) == LuaTypes.LUA_TSTRING))
      {
        string endValue = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool richTextEnabled = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        ScrambleMode val;
        objectTranslator.Get(L, 5, out val);
        string scrambleChars = XLua.LuaDLL.Lua.lua_tostring(L, 6);
        TweenerCore<string, string, StringOptions> o = csObj.DOText(endValue, duration, richTextEnabled, val, scrambleChars);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 5 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<ScrambleMode>(L, 5))
      {
        string endValue = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool richTextEnabled = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        ScrambleMode val;
        objectTranslator.Get(L, 5, out val);
        TweenerCore<string, string, StringOptions> o = csObj.DOText(endValue, duration, richTextEnabled, val);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        string endValue = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool richTextEnabled = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        TweenerCore<string, string, StringOptions> o = csObj.DOText(endValue, duration, richTextEnabled);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_12;
        }
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
        {
          string endValue = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
          TweenerCore<string, string, StringOptions> o = csObj.DOText(endValue, duration);
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_12:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.UI.Text.DOText!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOBlendableColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Text csObj = (Text) objectTranslator.FastGetCSObj(L, 1);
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

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_cachedTextGenerator(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Text csObj = (Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.cachedTextGenerator);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_cachedTextGeneratorForLayout(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Text csObj = (Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.cachedTextGeneratorForLayout);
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
      Text csObj = (Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.mainTexture);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_font(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Text csObj = (Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.font);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_text(IntPtr L)
  {
    try
    {
      Text csObj = (Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.text);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_supportRichText(IntPtr L)
  {
    try
    {
      Text csObj = (Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.supportRichText);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_resizeTextForBestFit(IntPtr L)
  {
    try
    {
      Text csObj = (Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.resizeTextForBestFit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_resizeTextMinSize(IntPtr L)
  {
    try
    {
      Text csObj = (Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.resizeTextMinSize);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_resizeTextMaxSize(IntPtr L)
  {
    try
    {
      Text csObj = (Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.resizeTextMaxSize);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_alignment(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Text csObj = (Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.alignment);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_alignByGeometry(IntPtr L)
  {
    try
    {
      Text csObj = (Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.alignByGeometry);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fontSize(IntPtr L)
  {
    try
    {
      Text csObj = (Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.fontSize);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_horizontalOverflow(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Text csObj = (Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.horizontalOverflow);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_verticalOverflow(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Text csObj = (Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.verticalOverflow);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_lineSpacing(IntPtr L)
  {
    try
    {
      Text csObj = (Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.lineSpacing);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fontStyle(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Text csObj = (Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.fontStyle);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_pixelsPerUnit(IntPtr L)
  {
    try
    {
      Text csObj = (Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.pixelsPerUnit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_minWidth(IntPtr L)
  {
    try
    {
      Text csObj = (Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.minWidth);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_preferredWidth(IntPtr L)
  {
    try
    {
      Text csObj = (Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.preferredWidth);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_flexibleWidth(IntPtr L)
  {
    try
    {
      Text csObj = (Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.flexibleWidth);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_minHeight(IntPtr L)
  {
    try
    {
      Text csObj = (Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.minHeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_preferredHeight(IntPtr L)
  {
    try
    {
      Text csObj = (Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.preferredHeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_flexibleHeight(IntPtr L)
  {
    try
    {
      Text csObj = (Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.flexibleHeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_layoutPriority(IntPtr L)
  {
    try
    {
      Text csObj = (Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.layoutPriority);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_font(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Text) objectTranslator.FastGetCSObj(L, 1)).font = (Font) objectTranslator.GetObject(L, 2, typeof (Font));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_text(IntPtr L)
  {
    try
    {
      ((Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).text = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_supportRichText(IntPtr L)
  {
    try
    {
      ((Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).supportRichText = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_resizeTextForBestFit(IntPtr L)
  {
    try
    {
      ((Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).resizeTextForBestFit = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_resizeTextMinSize(IntPtr L)
  {
    try
    {
      ((Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).resizeTextMinSize = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_resizeTextMaxSize(IntPtr L)
  {
    try
    {
      ((Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).resizeTextMaxSize = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_alignment(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Text csObj = (Text) objectTranslator.FastGetCSObj(L, 1);
      TextAnchor v;
      objectTranslator.Get<TextAnchor>(L, 2, out v);
      csObj.alignment = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_alignByGeometry(IntPtr L)
  {
    try
    {
      ((Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).alignByGeometry = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_fontSize(IntPtr L)
  {
    try
    {
      ((Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fontSize = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_horizontalOverflow(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Text csObj = (Text) objectTranslator.FastGetCSObj(L, 1);
      HorizontalWrapMode v;
      objectTranslator.Get<HorizontalWrapMode>(L, 2, out v);
      csObj.horizontalOverflow = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_verticalOverflow(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Text csObj = (Text) objectTranslator.FastGetCSObj(L, 1);
      VerticalWrapMode v;
      objectTranslator.Get<VerticalWrapMode>(L, 2, out v);
      csObj.verticalOverflow = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_lineSpacing(IntPtr L)
  {
    try
    {
      ((Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lineSpacing = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_fontStyle(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Text csObj = (Text) objectTranslator.FastGetCSObj(L, 1);
      FontStyle v;
      objectTranslator.Get<FontStyle>(L, 2, out v);
      csObj.fontStyle = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
