// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataModSlotTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataModSlotTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ModSlotType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ModSlotType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ModSlotType), L, (lua_CSFunction) null, 9, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ModSlotType.Null);
    Utils.RegisterObject(L, translator, -4, "Normal", (object) ModSlotType.Normal);
    Utils.RegisterObject(L, translator, -4, "Aura", (object) ModSlotType.Aura);
    Utils.RegisterObject(L, translator, -4, "Exilus", (object) ModSlotType.Exilus);
    Utils.RegisterObject(L, translator, -4, "Arcane", (object) ModSlotType.Arcane);
    Utils.RegisterObject(L, translator, -4, "RogueRelic", (object) ModSlotType.RogueRelic);
    Utils.RegisterObject(L, translator, -4, "RogueMod", (object) ModSlotType.RogueMod);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ModSlotType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataModSlotTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ModSlotType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataModSlotType(L, (ModSlotType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataModSlotType(L, ModSlotType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Normal"))
        {
          objectTranslator.PushTPSDataModSlotType(L, ModSlotType.Normal);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Aura"))
        {
          objectTranslator.PushTPSDataModSlotType(L, ModSlotType.Aura);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Exilus"))
        {
          objectTranslator.PushTPSDataModSlotType(L, ModSlotType.Exilus);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Arcane"))
        {
          objectTranslator.PushTPSDataModSlotType(L, ModSlotType.Arcane);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RogueRelic"))
        {
          objectTranslator.PushTPSDataModSlotType(L, ModSlotType.RogueRelic);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RogueMod"))
        {
          objectTranslator.PushTPSDataModSlotType(L, ModSlotType.RogueMod);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ModSlotType!");
        objectTranslator.PushTPSDataModSlotType(L, ModSlotType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ModSlotType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
