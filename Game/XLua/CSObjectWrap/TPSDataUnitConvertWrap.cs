// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataUnitConvertWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataUnitConvertWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (UnitConvert), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (UnitConvert), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (UnitConvert), L, (lua_CSFunction) null, 5, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) UnitConvert.Null);
    Utils.RegisterObject(L, translator, -4, "Multiply100Percent", (object) UnitConvert.Multiply100Percent);
    Utils.RegisterObject(L, translator, -4, "Divide1000", (object) UnitConvert.Divide1000);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) UnitConvert.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataUnitConvertWrap.__CastFrom));
    Utils.EndClassRegister(typeof (UnitConvert), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataUnitConvert(L, (UnitConvert) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataUnitConvert(L, UnitConvert.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Multiply100Percent"))
        {
          objectTranslator.PushTPSDataUnitConvert(L, UnitConvert.Multiply100Percent);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Divide1000"))
        {
          objectTranslator.PushTPSDataUnitConvert(L, UnitConvert.Divide1000);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.UnitConvert!");
        objectTranslator.PushTPSDataUnitConvert(L, UnitConvert.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.UnitConvert! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
