// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaShareItemDataWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.Lua;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaShareItemDataWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (ShareItemData);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 2, 2);
    Utils.RegisterFunc(L, -3, "CopyData", new lua_CSFunction(TPSLuaShareItemDataWrap._m_CopyData));
    Utils.RegisterFunc(L, -2, "PreLoadModInfoGroup", new lua_CSFunction(TPSLuaShareItemDataWrap._g_get_PreLoadModInfoGroup));
    Utils.RegisterFunc(L, -2, "PreCurrentAttributes", new lua_CSFunction(TPSLuaShareItemDataWrap._g_get_PreCurrentAttributes));
    Utils.RegisterFunc(L, -1, "PreLoadModInfoGroup", new lua_CSFunction(TPSLuaShareItemDataWrap._s_set_PreLoadModInfoGroup));
    Utils.RegisterFunc(L, -1, "PreCurrentAttributes", new lua_CSFunction(TPSLuaShareItemDataWrap._s_set_PreCurrentAttributes));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSLuaShareItemDataWrap.__CreateInstance), 1, 0, 0);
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
        ShareItemData o = new ShareItemData();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.ShareItemData constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CopyData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ItemData) objectTranslator.FastGetCSObj(L, 1)).CopyData((ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PreLoadModInfoGroup(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareItemData csObj = (ShareItemData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.PreLoadModInfoGroup);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PreCurrentAttributes(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareItemData csObj = (ShareItemData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.PreCurrentAttributes);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_PreLoadModInfoGroup(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ShareItemData) objectTranslator.FastGetCSObj(L, 1)).PreLoadModInfoGroup = (Dictionary<int, SimpleModData>) objectTranslator.GetObject(L, 2, typeof (Dictionary<int, SimpleModData>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_PreCurrentAttributes(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((ShareItemData) objectTranslator.FastGetCSObj(L, 1)).PreCurrentAttributes = (List<RivenAttribute>) objectTranslator.GetObject(L, 2, typeof (List<RivenAttribute>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
