// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSRunTimeGameEventDamageSizeTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime.GameEvent;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSRunTimeGameEventDamageSizeTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (DamageSizeType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (DamageSizeType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (DamageSizeType), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Close", (object) DamageSizeType.Close);
    Utils.RegisterObject(L, translator, -4, "Small", (object) DamageSizeType.Small);
    Utils.RegisterObject(L, translator, -4, "Middle", (object) DamageSizeType.Middle);
    Utils.RegisterObject(L, translator, -4, "Big", (object) DamageSizeType.Big);
    Utils.RegisterObject(L, translator, -4, "Max", (object) DamageSizeType.Max);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSRunTimeGameEventDamageSizeTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (DamageSizeType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSRunTimeGameEventDamageSizeType(L, (DamageSizeType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Close"))
        {
          objectTranslator.PushTPSRunTimeGameEventDamageSizeType(L, DamageSizeType.Close);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Small"))
        {
          objectTranslator.PushTPSRunTimeGameEventDamageSizeType(L, DamageSizeType.Small);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Middle"))
        {
          objectTranslator.PushTPSRunTimeGameEventDamageSizeType(L, DamageSizeType.Middle);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Big"))
        {
          objectTranslator.PushTPSRunTimeGameEventDamageSizeType(L, DamageSizeType.Big);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Max"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPS.RunTime.GameEvent.DamageSizeType!");
        objectTranslator.PushTPSRunTimeGameEventDamageSizeType(L, DamageSizeType.Max);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPS.RunTime.GameEvent.DamageSizeType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
