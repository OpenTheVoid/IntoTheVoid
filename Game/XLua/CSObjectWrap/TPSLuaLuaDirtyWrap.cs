// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaLuaDirtyWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.Lua;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaLuaDirtyWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (LuaDirty), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (LuaDirty), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (LuaDirty), L, (lua_CSFunction) null, 8, 0, 0);
    Utils.RegisterObject(L, translator, -4, "None", (object) LuaDirty.None);
    Utils.RegisterObject(L, translator, -4, "Hp", (object) LuaDirty.Hp);
    Utils.RegisterObject(L, translator, -4, "Mp", (object) LuaDirty.Mp);
    Utils.RegisterObject(L, translator, -4, "Shield", (object) LuaDirty.Shield);
    Utils.RegisterObject(L, translator, -4, "Buff", (object) LuaDirty.Buff);
    Utils.RegisterObject(L, translator, -4, "Falter", (object) LuaDirty.Falter);
    Utils.RegisterObject(L, translator, -4, "Ammo", (object) LuaDirty.Ammo);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSLuaLuaDirtyWrap.__CastFrom));
    Utils.EndClassRegister(typeof (LuaDirty), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSLuaLuaDirty(L, (LuaDirty) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "None"))
        {
          objectTranslator.PushTPSLuaLuaDirty(L, LuaDirty.None);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Hp"))
        {
          objectTranslator.PushTPSLuaLuaDirty(L, LuaDirty.Hp);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Mp"))
        {
          objectTranslator.PushTPSLuaLuaDirty(L, LuaDirty.Mp);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Shield"))
        {
          objectTranslator.PushTPSLuaLuaDirty(L, LuaDirty.Shield);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Buff"))
        {
          objectTranslator.PushTPSLuaLuaDirty(L, LuaDirty.Buff);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Falter"))
        {
          objectTranslator.PushTPSLuaLuaDirty(L, LuaDirty.Falter);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Ammo"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPS.Lua.LuaDirty!");
        objectTranslator.PushTPSLuaLuaDirty(L, LuaDirty.Ammo);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPS.Lua.LuaDirty! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
