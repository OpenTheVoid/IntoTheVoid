// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataSkillCostWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataSkillCostWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (SkillCost), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (SkillCost), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (SkillCost), L, (lua_CSFunction) null, 18, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) SkillCost.Null);
    Utils.RegisterObject(L, translator, -4, "None", (object) SkillCost.None);
    Utils.RegisterObject(L, translator, -4, "Hp", (object) SkillCost.Hp);
    Utils.RegisterObject(L, translator, -4, "Energy", (object) SkillCost.Energy);
    Utils.RegisterObject(L, translator, -4, "Gold", (object) SkillCost.Gold);
    Utils.RegisterObject(L, translator, -4, "EnergyTELMT0", (object) SkillCost.EnergyTELMT0);
    Utils.RegisterObject(L, translator, -4, "EnergyTELMT1", (object) SkillCost.EnergyTELMT1);
    Utils.RegisterObject(L, translator, -4, "EnergyTELMT2", (object) SkillCost.EnergyTELMT2);
    Utils.RegisterObject(L, translator, -4, "EnergyTELMT3", (object) SkillCost.EnergyTELMT3);
    Utils.RegisterObject(L, translator, -4, "EnergyTELMT4", (object) SkillCost.EnergyTELMT4);
    Utils.RegisterObject(L, translator, -4, "EnergyTELMT5", (object) SkillCost.EnergyTELMT5);
    Utils.RegisterObject(L, translator, -4, "EnergyTELMT6", (object) SkillCost.EnergyTELMT6);
    Utils.RegisterObject(L, translator, -4, "CustomEnergy", (object) SkillCost.CustomEnergy);
    Utils.RegisterObject(L, translator, -4, "Ammo", (object) SkillCost.Ammo);
    Utils.RegisterObject(L, translator, -4, "Stamina", (object) SkillCost.Stamina);
    Utils.RegisterObject(L, translator, -4, "Fuel", (object) SkillCost.Fuel);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) SkillCost.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataSkillCostWrap.__CastFrom));
    Utils.EndClassRegister(typeof (SkillCost), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataSkillCost(L, (SkillCost) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataSkillCost(L, SkillCost.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "None"))
        {
          objectTranslator.PushTPSDataSkillCost(L, SkillCost.None);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Hp"))
        {
          objectTranslator.PushTPSDataSkillCost(L, SkillCost.Hp);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Energy"))
        {
          objectTranslator.PushTPSDataSkillCost(L, SkillCost.Energy);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Gold"))
        {
          objectTranslator.PushTPSDataSkillCost(L, SkillCost.Gold);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EnergyTELMT0"))
        {
          objectTranslator.PushTPSDataSkillCost(L, SkillCost.EnergyTELMT0);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EnergyTELMT1"))
        {
          objectTranslator.PushTPSDataSkillCost(L, SkillCost.EnergyTELMT1);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EnergyTELMT2"))
        {
          objectTranslator.PushTPSDataSkillCost(L, SkillCost.EnergyTELMT2);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EnergyTELMT3"))
        {
          objectTranslator.PushTPSDataSkillCost(L, SkillCost.EnergyTELMT3);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EnergyTELMT4"))
        {
          objectTranslator.PushTPSDataSkillCost(L, SkillCost.EnergyTELMT4);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EnergyTELMT5"))
        {
          objectTranslator.PushTPSDataSkillCost(L, SkillCost.EnergyTELMT5);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EnergyTELMT6"))
        {
          objectTranslator.PushTPSDataSkillCost(L, SkillCost.EnergyTELMT6);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "CustomEnergy"))
        {
          objectTranslator.PushTPSDataSkillCost(L, SkillCost.CustomEnergy);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Ammo"))
        {
          objectTranslator.PushTPSDataSkillCost(L, SkillCost.Ammo);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Stamina"))
        {
          objectTranslator.PushTPSDataSkillCost(L, SkillCost.Stamina);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Fuel"))
        {
          objectTranslator.PushTPSDataSkillCost(L, SkillCost.Fuel);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.SkillCost!");
        objectTranslator.PushTPSDataSkillCost(L, SkillCost.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.SkillCost! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
