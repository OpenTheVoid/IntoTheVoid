// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataPlayerAttributeTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataPlayerAttributeTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (PlayerAttributeType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (PlayerAttributeType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (PlayerAttributeType), L, (lua_CSFunction) null, 5, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) PlayerAttributeType.Null);
    Utils.RegisterObject(L, translator, -4, "MaxPlayPoint", (object) PlayerAttributeType.MaxPlayPoint);
    Utils.RegisterObject(L, translator, -4, "MaxModLevel", (object) PlayerAttributeType.MaxModLevel);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) PlayerAttributeType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataPlayerAttributeTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (PlayerAttributeType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataPlayerAttributeType(L, (PlayerAttributeType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataPlayerAttributeType(L, PlayerAttributeType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxPlayPoint"))
        {
          objectTranslator.PushTPSDataPlayerAttributeType(L, PlayerAttributeType.MaxPlayPoint);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxModLevel"))
        {
          objectTranslator.PushTPSDataPlayerAttributeType(L, PlayerAttributeType.MaxModLevel);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.PlayerAttributeType!");
        objectTranslator.PushTPSDataPlayerAttributeType(L, PlayerAttributeType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.PlayerAttributeType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
