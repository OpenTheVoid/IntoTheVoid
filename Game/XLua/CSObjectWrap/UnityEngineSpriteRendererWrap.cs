// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineSpriteRendererWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System;
using UnityEngine;
using UnityEngine.Events;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineSpriteRendererWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (SpriteRenderer);
    XLua.Utils.BeginObjectRegister(type, L, translator, 0, 6, 10, 10);
    XLua.Utils.RegisterFunc(L, -3, "RegisterSpriteChangeCallback", new lua_CSFunction(UnityEngineSpriteRendererWrap._m_RegisterSpriteChangeCallback));
    XLua.Utils.RegisterFunc(L, -3, "UnregisterSpriteChangeCallback", new lua_CSFunction(UnityEngineSpriteRendererWrap._m_UnregisterSpriteChangeCallback));
    XLua.Utils.RegisterFunc(L, -3, "DOColor", new lua_CSFunction(UnityEngineSpriteRendererWrap._m_DOColor));
    XLua.Utils.RegisterFunc(L, -3, "DOFade", new lua_CSFunction(UnityEngineSpriteRendererWrap._m_DOFade));
    XLua.Utils.RegisterFunc(L, -3, "DOGradientColor", new lua_CSFunction(UnityEngineSpriteRendererWrap._m_DOGradientColor));
    XLua.Utils.RegisterFunc(L, -3, "DOBlendableColor", new lua_CSFunction(UnityEngineSpriteRendererWrap._m_DOBlendableColor));
    XLua.Utils.RegisterFunc(L, -2, "sprite", new lua_CSFunction(UnityEngineSpriteRendererWrap._g_get_sprite));
    XLua.Utils.RegisterFunc(L, -2, "drawMode", new lua_CSFunction(UnityEngineSpriteRendererWrap._g_get_drawMode));
    XLua.Utils.RegisterFunc(L, -2, "size", new lua_CSFunction(UnityEngineSpriteRendererWrap._g_get_size));
    XLua.Utils.RegisterFunc(L, -2, "adaptiveModeThreshold", new lua_CSFunction(UnityEngineSpriteRendererWrap._g_get_adaptiveModeThreshold));
    XLua.Utils.RegisterFunc(L, -2, "tileMode", new lua_CSFunction(UnityEngineSpriteRendererWrap._g_get_tileMode));
    XLua.Utils.RegisterFunc(L, -2, "color", new lua_CSFunction(UnityEngineSpriteRendererWrap._g_get_color));
    XLua.Utils.RegisterFunc(L, -2, "maskInteraction", new lua_CSFunction(UnityEngineSpriteRendererWrap._g_get_maskInteraction));
    XLua.Utils.RegisterFunc(L, -2, "flipX", new lua_CSFunction(UnityEngineSpriteRendererWrap._g_get_flipX));
    XLua.Utils.RegisterFunc(L, -2, "flipY", new lua_CSFunction(UnityEngineSpriteRendererWrap._g_get_flipY));
    XLua.Utils.RegisterFunc(L, -2, "spriteSortPoint", new lua_CSFunction(UnityEngineSpriteRendererWrap._g_get_spriteSortPoint));
    XLua.Utils.RegisterFunc(L, -1, "sprite", new lua_CSFunction(UnityEngineSpriteRendererWrap._s_set_sprite));
    XLua.Utils.RegisterFunc(L, -1, "drawMode", new lua_CSFunction(UnityEngineSpriteRendererWrap._s_set_drawMode));
    XLua.Utils.RegisterFunc(L, -1, "size", new lua_CSFunction(UnityEngineSpriteRendererWrap._s_set_size));
    XLua.Utils.RegisterFunc(L, -1, "adaptiveModeThreshold", new lua_CSFunction(UnityEngineSpriteRendererWrap._s_set_adaptiveModeThreshold));
    XLua.Utils.RegisterFunc(L, -1, "tileMode", new lua_CSFunction(UnityEngineSpriteRendererWrap._s_set_tileMode));
    XLua.Utils.RegisterFunc(L, -1, "color", new lua_CSFunction(UnityEngineSpriteRendererWrap._s_set_color));
    XLua.Utils.RegisterFunc(L, -1, "maskInteraction", new lua_CSFunction(UnityEngineSpriteRendererWrap._s_set_maskInteraction));
    XLua.Utils.RegisterFunc(L, -1, "flipX", new lua_CSFunction(UnityEngineSpriteRendererWrap._s_set_flipX));
    XLua.Utils.RegisterFunc(L, -1, "flipY", new lua_CSFunction(UnityEngineSpriteRendererWrap._s_set_flipY));
    XLua.Utils.RegisterFunc(L, -1, "spriteSortPoint", new lua_CSFunction(UnityEngineSpriteRendererWrap._s_set_spriteSortPoint));
    XLua.Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineSpriteRendererWrap.__CreateInstance), 1, 0, 0);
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
        SpriteRenderer o = new SpriteRenderer();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.SpriteRenderer constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RegisterSpriteChangeCallback(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((SpriteRenderer) objectTranslator.FastGetCSObj(L, 1)).RegisterSpriteChangeCallback(objectTranslator.GetDelegate<UnityAction<SpriteRenderer>>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UnregisterSpriteChangeCallback(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((SpriteRenderer) objectTranslator.FastGetCSObj(L, 1)).UnregisterSpriteChangeCallback(objectTranslator.GetDelegate<UnityAction<SpriteRenderer>>(L, 2));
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
      SpriteRenderer csObj = (SpriteRenderer) objectTranslator.FastGetCSObj(L, 1);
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
      SpriteRenderer csObj = (SpriteRenderer) objectTranslator.FastGetCSObj(L, 1);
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
  private static int _m_DOGradientColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sequence o = ((SpriteRenderer) objectTranslator.FastGetCSObj(L, 1)).DOGradientColor((Gradient) objectTranslator.GetObject(L, 2, typeof (Gradient)), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3));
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
      SpriteRenderer csObj = (SpriteRenderer) objectTranslator.FastGetCSObj(L, 1);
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
  private static int _g_get_sprite(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SpriteRenderer csObj = (SpriteRenderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.sprite);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_drawMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SpriteRenderer csObj = (SpriteRenderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.drawMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_size(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SpriteRenderer csObj = (SpriteRenderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector2(L, csObj.size);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_adaptiveModeThreshold(IntPtr L)
  {
    try
    {
      SpriteRenderer csObj = (SpriteRenderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.adaptiveModeThreshold);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_tileMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SpriteRenderer csObj = (SpriteRenderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.tileMode);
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
      SpriteRenderer csObj = (SpriteRenderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineColor(L, csObj.color);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_maskInteraction(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SpriteRenderer csObj = (SpriteRenderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.maskInteraction);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_flipX(IntPtr L)
  {
    try
    {
      SpriteRenderer csObj = (SpriteRenderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.flipX);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_flipY(IntPtr L)
  {
    try
    {
      SpriteRenderer csObj = (SpriteRenderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.flipY);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_spriteSortPoint(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SpriteRenderer csObj = (SpriteRenderer) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.spriteSortPoint);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_sprite(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((SpriteRenderer) objectTranslator.FastGetCSObj(L, 1)).sprite = (Sprite) objectTranslator.GetObject(L, 2, typeof (Sprite));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_drawMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SpriteRenderer csObj = (SpriteRenderer) objectTranslator.FastGetCSObj(L, 1);
      SpriteDrawMode v;
      objectTranslator.Get<SpriteDrawMode>(L, 2, out v);
      csObj.drawMode = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_size(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SpriteRenderer csObj = (SpriteRenderer) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      csObj.size = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_adaptiveModeThreshold(IntPtr L)
  {
    try
    {
      ((SpriteRenderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).adaptiveModeThreshold = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_tileMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SpriteRenderer csObj = (SpriteRenderer) objectTranslator.FastGetCSObj(L, 1);
      SpriteTileMode v;
      objectTranslator.Get<SpriteTileMode>(L, 2, out v);
      csObj.tileMode = v;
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
      SpriteRenderer csObj = (SpriteRenderer) objectTranslator.FastGetCSObj(L, 1);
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
  private static int _s_set_maskInteraction(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SpriteRenderer csObj = (SpriteRenderer) objectTranslator.FastGetCSObj(L, 1);
      SpriteMaskInteraction v;
      objectTranslator.Get<SpriteMaskInteraction>(L, 2, out v);
      csObj.maskInteraction = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_flipX(IntPtr L)
  {
    try
    {
      ((SpriteRenderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).flipX = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_flipY(IntPtr L)
  {
    try
    {
      ((SpriteRenderer) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).flipY = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_spriteSortPoint(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SpriteRenderer csObj = (SpriteRenderer) objectTranslator.FastGetCSObj(L, 1);
      SpriteSortPoint v;
      objectTranslator.Get<SpriteSortPoint>(L, 2, out v);
      csObj.spriteSortPoint = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
