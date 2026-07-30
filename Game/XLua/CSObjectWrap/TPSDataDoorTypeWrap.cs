// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataDoorTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataDoorTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (DoorType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (DoorType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (DoorType), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) DoorType.Null);
    Utils.RegisterObject(L, translator, -4, "Red", (object) DoorType.Red);
    Utils.RegisterObject(L, translator, -4, "Blue", (object) DoorType.Blue);
    Utils.RegisterObject(L, translator, -4, "Yellow", (object) DoorType.Yellow);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) DoorType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataDoorTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (DoorType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataDoorType(L, (DoorType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataDoorType(L, DoorType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Red"))
        {
          objectTranslator.PushTPSDataDoorType(L, DoorType.Red);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Blue"))
        {
          objectTranslator.PushTPSDataDoorType(L, DoorType.Blue);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Yellow"))
        {
          objectTranslator.PushTPSDataDoorType(L, DoorType.Yellow);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.DoorType!");
        objectTranslator.PushTPSDataDoorType(L, DoorType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.DoorType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
