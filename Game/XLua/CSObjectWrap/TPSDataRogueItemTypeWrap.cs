// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataRogueItemTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataRogueItemTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (RogueItemType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (RogueItemType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (RogueItemType), L, (lua_CSFunction) null, 8, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) RogueItemType.Null);
    Utils.RegisterObject(L, translator, -4, "Weapon", (object) RogueItemType.Weapon);
    Utils.RegisterObject(L, translator, -4, "Frame", (object) RogueItemType.Frame);
    Utils.RegisterObject(L, translator, -4, "Mecha", (object) RogueItemType.Mecha);
    Utils.RegisterObject(L, translator, -4, "Tower", (object) RogueItemType.Tower);
    Utils.RegisterObject(L, translator, -4, "Allide", (object) RogueItemType.Allide);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) RogueItemType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataRogueItemTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (RogueItemType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataRogueItemType(L, (RogueItemType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataRogueItemType(L, RogueItemType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Weapon"))
        {
          objectTranslator.PushTPSDataRogueItemType(L, RogueItemType.Weapon);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Frame"))
        {
          objectTranslator.PushTPSDataRogueItemType(L, RogueItemType.Frame);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Mecha"))
        {
          objectTranslator.PushTPSDataRogueItemType(L, RogueItemType.Mecha);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Tower"))
        {
          objectTranslator.PushTPSDataRogueItemType(L, RogueItemType.Tower);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Allide"))
        {
          objectTranslator.PushTPSDataRogueItemType(L, RogueItemType.Allide);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.RogueItemType!");
        objectTranslator.PushTPSDataRogueItemType(L, RogueItemType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.RogueItemType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
