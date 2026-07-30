// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.LuaExtensionWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Lua;
using TPS.RunTime.Attributes;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class LuaExtensionWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (LuaExtension);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(LuaExtensionWrap.__CreateInstance), 3, 0, 0);
    Utils.RegisterFunc(L, -4, "LuaTable2ItemData", new lua_CSFunction(LuaExtensionWrap._m_LuaTable2ItemData_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetTypeFromCache", new lua_CSFunction(LuaExtensionWrap._m_GetTypeFromCache_xlua_st_));
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "LuaExtension does not have a constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaTable2ItemData_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FriendCampUnitType val;
      objectTranslator.Get(L, 1, out val);
      LuaTable luaTable = (LuaTable) objectTranslator.GetObject(L, 2, typeof (LuaTable));
      ItemData o = LuaExtension.LuaTable2ItemData(val, luaTable);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTypeFromCache_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Type typeFromCache = LuaExtension.GetTypeFromCache(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      IntPtr L1 = L;
      Type o = typeFromCache;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
