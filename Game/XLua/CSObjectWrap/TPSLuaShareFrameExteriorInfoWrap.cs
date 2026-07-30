// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaShareFrameExteriorInfoWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.Lua;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaShareFrameExteriorInfoWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (ShareFrameExteriorInfo);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 6, 6);
    Utils.RegisterFunc(L, -2, "id", new lua_CSFunction(TPSLuaShareFrameExteriorInfoWrap._g_get_id));
    Utils.RegisterFunc(L, -2, "frameSuitID", new lua_CSFunction(TPSLuaShareFrameExteriorInfoWrap._g_get_frameSuitID));
    Utils.RegisterFunc(L, -2, "Accessory", new lua_CSFunction(TPSLuaShareFrameExteriorInfoWrap._g_get_Accessory));
    Utils.RegisterFunc(L, -2, "ColorInfos", new lua_CSFunction(TPSLuaShareFrameExteriorInfoWrap._g_get_ColorInfos));
    Utils.RegisterFunc(L, -2, "AccessoryColorInfos", new lua_CSFunction(TPSLuaShareFrameExteriorInfoWrap._g_get_AccessoryColorInfos));
    Utils.RegisterFunc(L, -2, "displayText", new lua_CSFunction(TPSLuaShareFrameExteriorInfoWrap._g_get_displayText));
    Utils.RegisterFunc(L, -1, "id", new lua_CSFunction(TPSLuaShareFrameExteriorInfoWrap._s_set_id));
    Utils.RegisterFunc(L, -1, "frameSuitID", new lua_CSFunction(TPSLuaShareFrameExteriorInfoWrap._s_set_frameSuitID));
    Utils.RegisterFunc(L, -1, "Accessory", new lua_CSFunction(TPSLuaShareFrameExteriorInfoWrap._s_set_Accessory));
    Utils.RegisterFunc(L, -1, "ColorInfos", new lua_CSFunction(TPSLuaShareFrameExteriorInfoWrap._s_set_ColorInfos));
    Utils.RegisterFunc(L, -1, "AccessoryColorInfos", new lua_CSFunction(TPSLuaShareFrameExteriorInfoWrap._s_set_AccessoryColorInfos));
    Utils.RegisterFunc(L, -1, "displayText", new lua_CSFunction(TPSLuaShareFrameExteriorInfoWrap._s_set_displayText));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSLuaShareFrameExteriorInfoWrap.__CreateInstance), 1, 0, 0);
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
        objectTranslator.Push(L, (object) new ShareFrameExteriorInfo());
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.ShareFrameExteriorInfo constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_id(IntPtr L)
  {
    try
    {
      ShareFrameExteriorInfo v;
      ObjectTranslatorPool.Instance.Find(L).Get<ShareFrameExteriorInfo>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.id);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_frameSuitID(IntPtr L)
  {
    try
    {
      ShareFrameExteriorInfo v;
      ObjectTranslatorPool.Instance.Find(L).Get<ShareFrameExteriorInfo>(L, 1, out v);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, v.frameSuitID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Accessory(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareFrameExteriorInfo v;
      objectTranslator.Get<ShareFrameExteriorInfo>(L, 1, out v);
      objectTranslator.Push(L, (object) v.Accessory);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ColorInfos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareFrameExteriorInfo v;
      objectTranslator.Get<ShareFrameExteriorInfo>(L, 1, out v);
      objectTranslator.Push(L, (object) v.ColorInfos);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AccessoryColorInfos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareFrameExteriorInfo v;
      objectTranslator.Get<ShareFrameExteriorInfo>(L, 1, out v);
      objectTranslator.Push(L, (object) v.AccessoryColorInfos);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_displayText(IntPtr L)
  {
    try
    {
      ShareFrameExteriorInfo v;
      ObjectTranslatorPool.Instance.Find(L).Get<ShareFrameExteriorInfo>(L, 1, out v);
      XLua.LuaDLL.Lua.lua_pushstring(L, v.displayText);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_id(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareFrameExteriorInfo v;
      objectTranslator.Get<ShareFrameExteriorInfo>(L, 1, out v);
      v.id = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_frameSuitID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareFrameExteriorInfo v;
      objectTranslator.Get<ShareFrameExteriorInfo>(L, 1, out v);
      v.frameSuitID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Accessory(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareFrameExteriorInfo v;
      objectTranslator.Get<ShareFrameExteriorInfo>(L, 1, out v);
      v.Accessory = (Dictionary<int, int>) objectTranslator.GetObject(L, 2, typeof (Dictionary<int, int>));
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ColorInfos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareFrameExteriorInfo v;
      objectTranslator.Get<ShareFrameExteriorInfo>(L, 1, out v);
      v.ColorInfos = (Dictionary<int, ShareAccessoryItem>) objectTranslator.GetObject(L, 2, typeof (Dictionary<int, ShareAccessoryItem>));
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_AccessoryColorInfos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareFrameExteriorInfo v;
      objectTranslator.Get<ShareFrameExteriorInfo>(L, 1, out v);
      v.AccessoryColorInfos = (Dictionary<int, Dictionary<int, ShareAccessoryItem>>) objectTranslator.GetObject(L, 2, typeof (Dictionary<int, Dictionary<int, ShareAccessoryItem>>));
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_displayText(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareFrameExteriorInfo v;
      objectTranslator.Get<ShareFrameExteriorInfo>(L, 1, out v);
      v.displayText = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      objectTranslator.Update(L, 1, (object) v);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
