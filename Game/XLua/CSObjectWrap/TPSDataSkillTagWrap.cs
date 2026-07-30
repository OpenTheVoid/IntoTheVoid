// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataSkillTagWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataSkillTagWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (SkillTag), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (SkillTag), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (SkillTag), L, (lua_CSFunction) null, 13, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) SkillTag.Null);
    Utils.RegisterObject(L, translator, -4, "SkillA", (object) SkillTag.SkillA);
    Utils.RegisterObject(L, translator, -4, "SkillR", (object) SkillTag.SkillR);
    Utils.RegisterObject(L, translator, -4, "SkillN", (object) SkillTag.SkillN);
    Utils.RegisterObject(L, translator, -4, "SkillQ", (object) SkillTag.SkillQ);
    Utils.RegisterObject(L, translator, -4, "SkillP", (object) SkillTag.SkillP);
    Utils.RegisterObject(L, translator, -4, "SkillT", (object) SkillTag.SkillT);
    Utils.RegisterObject(L, translator, -4, "SkillA5", (object) SkillTag.SkillA5);
    Utils.RegisterObject(L, translator, -4, "SkillA4", (object) SkillTag.SkillA4);
    Utils.RegisterObject(L, translator, -4, "SkillJ", (object) SkillTag.SkillJ);
    Utils.RegisterObject(L, translator, -4, "SkillFrameN", (object) SkillTag.SkillFrameN);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) SkillTag.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataSkillTagWrap.__CastFrom));
    Utils.EndClassRegister(typeof (SkillTag), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataSkillTag(L, (SkillTag) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataSkillTag(L, SkillTag.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SkillA"))
        {
          objectTranslator.PushTPSDataSkillTag(L, SkillTag.SkillA);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SkillR"))
        {
          objectTranslator.PushTPSDataSkillTag(L, SkillTag.SkillR);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SkillN"))
        {
          objectTranslator.PushTPSDataSkillTag(L, SkillTag.SkillN);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SkillQ"))
        {
          objectTranslator.PushTPSDataSkillTag(L, SkillTag.SkillQ);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SkillP"))
        {
          objectTranslator.PushTPSDataSkillTag(L, SkillTag.SkillP);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SkillT"))
        {
          objectTranslator.PushTPSDataSkillTag(L, SkillTag.SkillT);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SkillA5"))
        {
          objectTranslator.PushTPSDataSkillTag(L, SkillTag.SkillA5);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SkillA4"))
        {
          objectTranslator.PushTPSDataSkillTag(L, SkillTag.SkillA4);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SkillJ"))
        {
          objectTranslator.PushTPSDataSkillTag(L, SkillTag.SkillJ);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SkillFrameN"))
        {
          objectTranslator.PushTPSDataSkillTag(L, SkillTag.SkillFrameN);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.SkillTag!");
        objectTranslator.PushTPSDataSkillTag(L, SkillTag.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.SkillTag! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
