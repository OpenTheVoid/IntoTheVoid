// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSRunTimeAttributesFriendCampUnitTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime.Attributes;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSRunTimeAttributesFriendCampUnitTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (FriendCampUnitType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (FriendCampUnitType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (FriendCampUnitType), L, (lua_CSFunction) null, 16 /*0x10*/, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) FriendCampUnitType.Null);
    Utils.RegisterObject(L, translator, -4, "NormalCharacter", (object) FriendCampUnitType.NormalCharacter);
    Utils.RegisterObject(L, translator, -4, "TempCharacter", (object) FriendCampUnitType.TempCharacter);
    Utils.RegisterObject(L, translator, -4, "TestCharacter", (object) FriendCampUnitType.TestCharacter);
    Utils.RegisterObject(L, translator, -4, "SystemPreviewCharacter", (object) FriendCampUnitType.SystemPreviewCharacter);
    Utils.RegisterObject(L, translator, -4, "MechaCharacter", (object) FriendCampUnitType.MechaCharacter);
    Utils.RegisterObject(L, translator, -4, "TempMechaCharacter", (object) FriendCampUnitType.TempMechaCharacter);
    Utils.RegisterObject(L, translator, -4, "TestMechaCharacter", (object) FriendCampUnitType.TestMechaCharacter);
    Utils.RegisterObject(L, translator, -4, "Allied", (object) FriendCampUnitType.Allied);
    Utils.RegisterObject(L, translator, -4, "TestAllied", (object) FriendCampUnitType.TestAllied);
    Utils.RegisterObject(L, translator, -4, "Tower", (object) FriendCampUnitType.Tower);
    Utils.RegisterObject(L, translator, -4, "SharedTower", (object) FriendCampUnitType.SharedTower);
    Utils.RegisterObject(L, translator, -4, "NetworkedPlayer", (object) FriendCampUnitType.NetworkedPlayer);
    Utils.RegisterObject(L, translator, -4, "SharedCharacter", (object) FriendCampUnitType.SharedCharacter);
    Utils.RegisterObject(L, translator, -4, "Pet", (object) FriendCampUnitType.Pet);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSRunTimeAttributesFriendCampUnitTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (FriendCampUnitType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSRunTimeAttributesFriendCampUnitType(L, (FriendCampUnitType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSRunTimeAttributesFriendCampUnitType(L, FriendCampUnitType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "NormalCharacter"))
        {
          objectTranslator.PushTPSRunTimeAttributesFriendCampUnitType(L, FriendCampUnitType.NormalCharacter);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TempCharacter"))
        {
          objectTranslator.PushTPSRunTimeAttributesFriendCampUnitType(L, FriendCampUnitType.TempCharacter);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TestCharacter"))
        {
          objectTranslator.PushTPSRunTimeAttributesFriendCampUnitType(L, FriendCampUnitType.TestCharacter);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SystemPreviewCharacter"))
        {
          objectTranslator.PushTPSRunTimeAttributesFriendCampUnitType(L, FriendCampUnitType.SystemPreviewCharacter);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MechaCharacter"))
        {
          objectTranslator.PushTPSRunTimeAttributesFriendCampUnitType(L, FriendCampUnitType.MechaCharacter);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TempMechaCharacter"))
        {
          objectTranslator.PushTPSRunTimeAttributesFriendCampUnitType(L, FriendCampUnitType.TempMechaCharacter);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TestMechaCharacter"))
        {
          objectTranslator.PushTPSRunTimeAttributesFriendCampUnitType(L, FriendCampUnitType.TestMechaCharacter);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Allied"))
        {
          objectTranslator.PushTPSRunTimeAttributesFriendCampUnitType(L, FriendCampUnitType.Allied);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TestAllied"))
        {
          objectTranslator.PushTPSRunTimeAttributesFriendCampUnitType(L, FriendCampUnitType.TestAllied);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Tower"))
        {
          objectTranslator.PushTPSRunTimeAttributesFriendCampUnitType(L, FriendCampUnitType.Tower);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SharedTower"))
        {
          objectTranslator.PushTPSRunTimeAttributesFriendCampUnitType(L, FriendCampUnitType.SharedTower);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "NetworkedPlayer"))
        {
          objectTranslator.PushTPSRunTimeAttributesFriendCampUnitType(L, FriendCampUnitType.NetworkedPlayer);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SharedCharacter"))
        {
          objectTranslator.PushTPSRunTimeAttributesFriendCampUnitType(L, FriendCampUnitType.SharedCharacter);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Pet"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPS.RunTime.Attributes.FriendCampUnitType!");
        objectTranslator.PushTPSRunTimeAttributesFriendCampUnitType(L, FriendCampUnitType.Pet);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPS.RunTime.Attributes.FriendCampUnitType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
