// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataRivenEquipTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataRivenEquipTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (RivenEquipType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (RivenEquipType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (RivenEquipType), L, (lua_CSFunction) null, 5, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) RivenEquipType.Null);
    Utils.RegisterObject(L, translator, -4, "WeaponRiven", (object) RivenEquipType.WeaponRiven);
    Utils.RegisterObject(L, translator, -4, "FrameRiven", (object) RivenEquipType.FrameRiven);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) RivenEquipType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataRivenEquipTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (RivenEquipType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataRivenEquipType(L, (RivenEquipType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataRivenEquipType(L, RivenEquipType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WeaponRiven"))
        {
          objectTranslator.PushTPSDataRivenEquipType(L, RivenEquipType.WeaponRiven);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "FrameRiven"))
        {
          objectTranslator.PushTPSDataRivenEquipType(L, RivenEquipType.FrameRiven);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.RivenEquipType!");
        objectTranslator.PushTPSDataRivenEquipType(L, RivenEquipType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.RivenEquipType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
