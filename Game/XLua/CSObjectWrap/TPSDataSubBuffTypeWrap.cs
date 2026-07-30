// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataSubBuffTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataSubBuffTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (SubBuffType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (SubBuffType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (SubBuffType), L, (lua_CSFunction) null, 19, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) SubBuffType.Null);
    Utils.RegisterObject(L, translator, -4, "Green", (object) SubBuffType.Green);
    Utils.RegisterObject(L, translator, -4, "White", (object) SubBuffType.White);
    Utils.RegisterObject(L, translator, -4, "Blue", (object) SubBuffType.Blue);
    Utils.RegisterObject(L, translator, -4, "Red", (object) SubBuffType.Red);
    Utils.RegisterObject(L, translator, -4, "Black", (object) SubBuffType.Black);
    Utils.RegisterObject(L, translator, -4, "Dmg0", (object) SubBuffType.Dmg0);
    Utils.RegisterObject(L, translator, -4, "Dmg1", (object) SubBuffType.Dmg1);
    Utils.RegisterObject(L, translator, -4, "Dmg2", (object) SubBuffType.Dmg2);
    Utils.RegisterObject(L, translator, -4, "Dmg3", (object) SubBuffType.Dmg3);
    Utils.RegisterObject(L, translator, -4, "Dmg4", (object) SubBuffType.Dmg4);
    Utils.RegisterObject(L, translator, -4, "Dmg5", (object) SubBuffType.Dmg5);
    Utils.RegisterObject(L, translator, -4, "Dmg6", (object) SubBuffType.Dmg6);
    Utils.RegisterObject(L, translator, -4, "ElemAnom", (object) SubBuffType.ElemAnom);
    Utils.RegisterObject(L, translator, -4, "SkillN", (object) SubBuffType.SkillN);
    Utils.RegisterObject(L, translator, -4, "RogueCT", (object) SubBuffType.RogueCT);
    Utils.RegisterObject(L, translator, -4, "MaNianMod", (object) SubBuffType.MaNianMod);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) SubBuffType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataSubBuffTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (SubBuffType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataSubBuffType(L, (SubBuffType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataSubBuffType(L, SubBuffType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Green"))
        {
          objectTranslator.PushTPSDataSubBuffType(L, SubBuffType.Green);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "White"))
        {
          objectTranslator.PushTPSDataSubBuffType(L, SubBuffType.White);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Blue"))
        {
          objectTranslator.PushTPSDataSubBuffType(L, SubBuffType.Blue);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Red"))
        {
          objectTranslator.PushTPSDataSubBuffType(L, SubBuffType.Red);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Black"))
        {
          objectTranslator.PushTPSDataSubBuffType(L, SubBuffType.Black);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Dmg0"))
        {
          objectTranslator.PushTPSDataSubBuffType(L, SubBuffType.Dmg0);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Dmg1"))
        {
          objectTranslator.PushTPSDataSubBuffType(L, SubBuffType.Dmg1);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Dmg2"))
        {
          objectTranslator.PushTPSDataSubBuffType(L, SubBuffType.Dmg2);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Dmg3"))
        {
          objectTranslator.PushTPSDataSubBuffType(L, SubBuffType.Dmg3);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Dmg4"))
        {
          objectTranslator.PushTPSDataSubBuffType(L, SubBuffType.Dmg4);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Dmg5"))
        {
          objectTranslator.PushTPSDataSubBuffType(L, SubBuffType.Dmg5);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Dmg6"))
        {
          objectTranslator.PushTPSDataSubBuffType(L, SubBuffType.Dmg6);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ElemAnom"))
        {
          objectTranslator.PushTPSDataSubBuffType(L, SubBuffType.ElemAnom);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SkillN"))
        {
          objectTranslator.PushTPSDataSubBuffType(L, SubBuffType.SkillN);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RogueCT"))
        {
          objectTranslator.PushTPSDataSubBuffType(L, SubBuffType.RogueCT);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaNianMod"))
        {
          objectTranslator.PushTPSDataSubBuffType(L, SubBuffType.MaNianMod);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.SubBuffType!");
        objectTranslator.PushTPSDataSubBuffType(L, SubBuffType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.SubBuffType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
