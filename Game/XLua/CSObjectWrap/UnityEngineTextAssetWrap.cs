// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineTextAssetWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineTextAssetWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (TextAsset);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 3, 0);
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(UnityEngineTextAssetWrap._m_ToString));
    Utils.RegisterFunc(L, -2, "bytes", new lua_CSFunction(UnityEngineTextAssetWrap._g_get_bytes));
    Utils.RegisterFunc(L, -2, "text", new lua_CSFunction(UnityEngineTextAssetWrap._g_get_text));
    Utils.RegisterFunc(L, -2, "dataSize", new lua_CSFunction(UnityEngineTextAssetWrap._g_get_dataSize));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineTextAssetWrap.__CreateInstance), 1, 0, 0);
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
        TextAsset o = new TextAsset();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        TextAsset o = new TextAsset(XLua.LuaDLL.Lua.lua_tostring(L, 2));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.TextAsset constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToString(IntPtr L)
  {
    try
    {
      string str = ((TextAsset) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
      XLua.LuaDLL.Lua.lua_pushstring(L, str);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_bytes(IntPtr L)
  {
    try
    {
      TextAsset csObj = (TextAsset) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.bytes);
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
      TextAsset csObj = (TextAsset) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.text);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_dataSize(IntPtr L)
  {
    try
    {
      TextAsset csObj = (TextAsset) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.dataSize);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
