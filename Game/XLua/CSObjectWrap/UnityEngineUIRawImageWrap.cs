// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineUIRawImageWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineUIRawImageWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (RawImage);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 3, 2);
    Utils.RegisterFunc(L, -3, "SetNativeSize", new lua_CSFunction(UnityEngineUIRawImageWrap._m_SetNativeSize));
    Utils.RegisterFunc(L, -2, "mainTexture", new lua_CSFunction(UnityEngineUIRawImageWrap._g_get_mainTexture));
    Utils.RegisterFunc(L, -2, "texture", new lua_CSFunction(UnityEngineUIRawImageWrap._g_get_texture));
    Utils.RegisterFunc(L, -2, "uvRect", new lua_CSFunction(UnityEngineUIRawImageWrap._g_get_uvRect));
    Utils.RegisterFunc(L, -1, "texture", new lua_CSFunction(UnityEngineUIRawImageWrap._s_set_texture));
    Utils.RegisterFunc(L, -1, "uvRect", new lua_CSFunction(UnityEngineUIRawImageWrap._s_set_uvRect));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineUIRawImageWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "UnityEngine.UI.RawImage does not have a constructor!");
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
  private static int _g_get_mainTexture(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RawImage csObj = (RawImage) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.mainTexture);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_texture(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RawImage csObj = (RawImage) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.texture);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_uvRect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RawImage csObj = (RawImage) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.uvRect);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_texture(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((RawImage) objectTranslator.FastGetCSObj(L, 1)).texture = (Texture) objectTranslator.GetObject(L, 2, typeof (Texture));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_uvRect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RawImage csObj = (RawImage) objectTranslator.FastGetCSObj(L, 1);
      Rect v;
      objectTranslator.Get<Rect>(L, 2, out v);
      csObj.uvRect = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
