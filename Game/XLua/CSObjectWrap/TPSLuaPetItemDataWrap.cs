// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaPetItemDataWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.Lua;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaPetItemDataWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (PetItemData);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 6, 6);
    Utils.RegisterFunc(L, -3, "CopyData", new lua_CSFunction(TPSLuaPetItemDataWrap._m_CopyData));
    Utils.RegisterFunc(L, -2, "PetID", new lua_CSFunction(TPSLuaPetItemDataWrap._g_get_PetID));
    Utils.RegisterFunc(L, -2, "EggID", new lua_CSFunction(TPSLuaPetItemDataWrap._g_get_EggID));
    Utils.RegisterFunc(L, -2, "Light", new lua_CSFunction(TPSLuaPetItemDataWrap._g_get_Light));
    Utils.RegisterFunc(L, -2, "Scale", new lua_CSFunction(TPSLuaPetItemDataWrap._g_get_Scale));
    Utils.RegisterFunc(L, -2, "Figure", new lua_CSFunction(TPSLuaPetItemDataWrap._g_get_Figure));
    Utils.RegisterFunc(L, -2, "Gene", new lua_CSFunction(TPSLuaPetItemDataWrap._g_get_Gene));
    Utils.RegisterFunc(L, -1, "PetID", new lua_CSFunction(TPSLuaPetItemDataWrap._s_set_PetID));
    Utils.RegisterFunc(L, -1, "EggID", new lua_CSFunction(TPSLuaPetItemDataWrap._s_set_EggID));
    Utils.RegisterFunc(L, -1, "Light", new lua_CSFunction(TPSLuaPetItemDataWrap._s_set_Light));
    Utils.RegisterFunc(L, -1, "Scale", new lua_CSFunction(TPSLuaPetItemDataWrap._s_set_Scale));
    Utils.RegisterFunc(L, -1, "Figure", new lua_CSFunction(TPSLuaPetItemDataWrap._s_set_Figure));
    Utils.RegisterFunc(L, -1, "Gene", new lua_CSFunction(TPSLuaPetItemDataWrap._s_set_Gene));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSLuaPetItemDataWrap.__CreateInstance), 1, 0, 0);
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
        PetItemData o = new PetItemData();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.PetItemData constructor!");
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
  private static int _g_get_PetID(IntPtr L)
  {
    try
    {
      PetItemData csObj = (PetItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.PetID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EggID(IntPtr L)
  {
    try
    {
      PetItemData csObj = (PetItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.EggID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Light(IntPtr L)
  {
    try
    {
      PetItemData csObj = (PetItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.Light);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Scale(IntPtr L)
  {
    try
    {
      PetItemData csObj = (PetItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Scale);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Figure(IntPtr L)
  {
    try
    {
      PetItemData csObj = (PetItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Figure);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Gene(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      PetItemData csObj = (PetItemData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Gene);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_PetID(IntPtr L)
  {
    try
    {
      ((PetItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PetID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_EggID(IntPtr L)
  {
    try
    {
      ((PetItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EggID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Light(IntPtr L)
  {
    try
    {
      ((PetItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Light = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Scale(IntPtr L)
  {
    try
    {
      ((PetItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Scale = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Figure(IntPtr L)
  {
    try
    {
      ((PetItemData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Figure = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Gene(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((PetItemData) objectTranslator.FastGetCSObj(L, 1)).Gene = (List<int>) objectTranslator.GetObject(L, 2, typeof (List<int>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
