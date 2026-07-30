// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataResearchTagWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataResearchTagWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ResearchTag), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ResearchTag), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ResearchTag), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ResearchTag.Null);
    Utils.RegisterObject(L, translator, -4, "Character", (object) ResearchTag.Character);
    Utils.RegisterObject(L, translator, -4, "Weapon", (object) ResearchTag.Weapon);
    Utils.RegisterObject(L, translator, -4, "Furniture", (object) ResearchTag.Furniture);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ResearchTag.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataResearchTagWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ResearchTag), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataResearchTag(L, (ResearchTag) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataResearchTag(L, ResearchTag.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Character"))
        {
          objectTranslator.PushTPSDataResearchTag(L, ResearchTag.Character);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Weapon"))
        {
          objectTranslator.PushTPSDataResearchTag(L, ResearchTag.Weapon);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Furniture"))
        {
          objectTranslator.PushTPSDataResearchTag(L, ResearchTag.Furniture);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ResearchTag!");
        objectTranslator.PushTPSDataResearchTag(L, ResearchTag.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ResearchTag! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
