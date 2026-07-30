// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataEnmTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataEnmTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (EnmType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (EnmType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (EnmType), L, (lua_CSFunction) null, 7, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) EnmType.Null);
    Utils.RegisterObject(L, translator, -4, "Ordinary", (object) EnmType.Ordinary);
    Utils.RegisterObject(L, translator, -4, "Elite", (object) EnmType.Elite);
    Utils.RegisterObject(L, translator, -4, "Epic", (object) EnmType.Epic);
    Utils.RegisterObject(L, translator, -4, "Puny", (object) EnmType.Puny);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) EnmType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataEnmTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (EnmType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataEnmType(L, (EnmType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataEnmType(L, EnmType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Ordinary"))
        {
          objectTranslator.PushTPSDataEnmType(L, EnmType.Ordinary);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Elite"))
        {
          objectTranslator.PushTPSDataEnmType(L, EnmType.Elite);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Epic"))
        {
          objectTranslator.PushTPSDataEnmType(L, EnmType.Epic);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Puny"))
        {
          objectTranslator.PushTPSDataEnmType(L, EnmType.Puny);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.EnmType!");
        objectTranslator.PushTPSDataEnmType(L, EnmType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.EnmType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
