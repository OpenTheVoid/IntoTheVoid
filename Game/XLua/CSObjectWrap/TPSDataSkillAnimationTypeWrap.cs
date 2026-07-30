// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataSkillAnimationTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataSkillAnimationTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (SkillAnimationType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (SkillAnimationType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (SkillAnimationType), L, (lua_CSFunction) null, 13, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) SkillAnimationType.Null);
    Utils.RegisterObject(L, translator, -4, "Synchronize", (object) SkillAnimationType.Synchronize);
    Utils.RegisterObject(L, translator, -4, "Secondary", (object) SkillAnimationType.Secondary);
    Utils.RegisterObject(L, translator, -4, "Driven", (object) SkillAnimationType.Driven);
    Utils.RegisterObject(L, translator, -4, "Active", (object) SkillAnimationType.Active);
    Utils.RegisterObject(L, translator, -4, "Particular", (object) SkillAnimationType.Particular);
    Utils.RegisterObject(L, translator, -4, "HighActive", (object) SkillAnimationType.HighActive);
    Utils.RegisterObject(L, translator, -4, "Motility", (object) SkillAnimationType.Motility);
    Utils.RegisterObject(L, translator, -4, "Alteration", (object) SkillAnimationType.Alteration);
    Utils.RegisterObject(L, translator, -4, "HighMotility", (object) SkillAnimationType.HighMotility);
    Utils.RegisterObject(L, translator, -4, "LowMotility", (object) SkillAnimationType.LowMotility);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) SkillAnimationType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataSkillAnimationTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (SkillAnimationType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataSkillAnimationType(L, (SkillAnimationType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataSkillAnimationType(L, SkillAnimationType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Synchronize"))
        {
          objectTranslator.PushTPSDataSkillAnimationType(L, SkillAnimationType.Synchronize);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Secondary"))
        {
          objectTranslator.PushTPSDataSkillAnimationType(L, SkillAnimationType.Secondary);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Driven"))
        {
          objectTranslator.PushTPSDataSkillAnimationType(L, SkillAnimationType.Driven);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Active"))
        {
          objectTranslator.PushTPSDataSkillAnimationType(L, SkillAnimationType.Active);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Particular"))
        {
          objectTranslator.PushTPSDataSkillAnimationType(L, SkillAnimationType.Particular);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "HighActive"))
        {
          objectTranslator.PushTPSDataSkillAnimationType(L, SkillAnimationType.HighActive);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Motility"))
        {
          objectTranslator.PushTPSDataSkillAnimationType(L, SkillAnimationType.Motility);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Alteration"))
        {
          objectTranslator.PushTPSDataSkillAnimationType(L, SkillAnimationType.Alteration);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "HighMotility"))
        {
          objectTranslator.PushTPSDataSkillAnimationType(L, SkillAnimationType.HighMotility);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LowMotility"))
        {
          objectTranslator.PushTPSDataSkillAnimationType(L, SkillAnimationType.LowMotility);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.SkillAnimationType!");
        objectTranslator.PushTPSDataSkillAnimationType(L, SkillAnimationType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.SkillAnimationType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
