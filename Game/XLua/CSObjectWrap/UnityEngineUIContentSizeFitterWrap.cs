// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineUIContentSizeFitterWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineUIContentSizeFitterWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (ContentSizeFitter);
    Utils.BeginObjectRegister(type, L, translator, 0, 2, 2, 2);
    Utils.RegisterFunc(L, -3, "SetLayoutHorizontal", new lua_CSFunction(UnityEngineUIContentSizeFitterWrap._m_SetLayoutHorizontal));
    Utils.RegisterFunc(L, -3, "SetLayoutVertical", new lua_CSFunction(UnityEngineUIContentSizeFitterWrap._m_SetLayoutVertical));
    Utils.RegisterFunc(L, -2, "horizontalFit", new lua_CSFunction(UnityEngineUIContentSizeFitterWrap._g_get_horizontalFit));
    Utils.RegisterFunc(L, -2, "verticalFit", new lua_CSFunction(UnityEngineUIContentSizeFitterWrap._g_get_verticalFit));
    Utils.RegisterFunc(L, -1, "horizontalFit", new lua_CSFunction(UnityEngineUIContentSizeFitterWrap._s_set_horizontalFit));
    Utils.RegisterFunc(L, -1, "verticalFit", new lua_CSFunction(UnityEngineUIContentSizeFitterWrap._s_set_verticalFit));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineUIContentSizeFitterWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "UnityEngine.UI.ContentSizeFitter does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLayoutHorizontal(IntPtr L)
  {
    try
    {
      ((ContentSizeFitter) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetLayoutHorizontal();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLayoutVertical(IntPtr L)
  {
    try
    {
      ((ContentSizeFitter) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetLayoutVertical();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_horizontalFit(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ContentSizeFitter csObj = (ContentSizeFitter) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.horizontalFit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_verticalFit(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ContentSizeFitter csObj = (ContentSizeFitter) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.verticalFit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_horizontalFit(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ContentSizeFitter csObj = (ContentSizeFitter) objectTranslator.FastGetCSObj(L, 1);
      ContentSizeFitter.FitMode v;
      objectTranslator.Get<ContentSizeFitter.FitMode>(L, 2, out v);
      csObj.horizontalFit = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_verticalFit(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ContentSizeFitter csObj = (ContentSizeFitter) objectTranslator.FastGetCSObj(L, 1);
      ContentSizeFitter.FitMode v;
      objectTranslator.Get<ContentSizeFitter.FitMode>(L, 2, out v);
      csObj.verticalFit = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
