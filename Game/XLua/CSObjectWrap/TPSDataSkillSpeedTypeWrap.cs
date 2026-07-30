// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataSkillSpeedTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataSkillSpeedTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (SkillSpeedType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (SkillSpeedType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (SkillSpeedType), L, (lua_CSFunction) null, 7, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) SkillSpeedType.Null);
    Utils.RegisterObject(L, translator, -4, "None", (object) SkillSpeedType.None);
    Utils.RegisterObject(L, translator, -4, "Cover", (object) SkillSpeedType.Cover);
    Utils.RegisterObject(L, translator, -4, "Multiply", (object) SkillSpeedType.Multiply);
    Utils.RegisterObject(L, translator, -4, "ZoomX", (object) SkillSpeedType.ZoomX);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) SkillSpeedType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataSkillSpeedTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (SkillSpeedType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataSkillSpeedType(L, (SkillSpeedType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataSkillSpeedType(L, SkillSpeedType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "None"))
        {
          objectTranslator.PushTPSDataSkillSpeedType(L, SkillSpeedType.None);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Cover"))
        {
          objectTranslator.PushTPSDataSkillSpeedType(L, SkillSpeedType.Cover);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Multiply"))
        {
          objectTranslator.PushTPSDataSkillSpeedType(L, SkillSpeedType.Multiply);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ZoomX"))
        {
          objectTranslator.PushTPSDataSkillSpeedType(L, SkillSpeedType.ZoomX);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.SkillSpeedType!");
        objectTranslator.PushTPSDataSkillSpeedType(L, SkillSpeedType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.SkillSpeedType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
