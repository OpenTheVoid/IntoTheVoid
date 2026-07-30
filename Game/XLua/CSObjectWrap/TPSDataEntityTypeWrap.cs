// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataEntityTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataEntityTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (EntityType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (EntityType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (EntityType), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) EntityType.Null);
    Utils.RegisterObject(L, translator, -4, "Interactive", (object) EntityType.Interactive);
    Utils.RegisterObject(L, translator, -4, "Skill", (object) EntityType.Skill);
    Utils.RegisterObject(L, translator, -4, "Npc", (object) EntityType.Npc);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) EntityType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataEntityTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (EntityType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataEntityType(L, (EntityType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataEntityType(L, EntityType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Interactive"))
        {
          objectTranslator.PushTPSDataEntityType(L, EntityType.Interactive);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Skill"))
        {
          objectTranslator.PushTPSDataEntityType(L, EntityType.Skill);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Npc"))
        {
          objectTranslator.PushTPSDataEntityType(L, EntityType.Npc);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.EntityType!");
        objectTranslator.PushTPSDataEntityType(L, EntityType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.EntityType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
