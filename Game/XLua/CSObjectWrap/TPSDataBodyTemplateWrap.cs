// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataBodyTemplateWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataBodyTemplateWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (BodyTemplate), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (BodyTemplate), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (BodyTemplate), L, (lua_CSFunction) null, 10, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) BodyTemplate.Null);
    Utils.RegisterObject(L, translator, -4, "Bubble", (object) BodyTemplate.Bubble);
    Utils.RegisterObject(L, translator, -4, "Human", (object) BodyTemplate.Human);
    Utils.RegisterObject(L, translator, -4, "Blastoise", (object) BodyTemplate.Blastoise);
    Utils.RegisterObject(L, translator, -4, "Dog", (object) BodyTemplate.Dog);
    Utils.RegisterObject(L, translator, -4, "HumanVarietal", (object) BodyTemplate.HumanVarietal);
    Utils.RegisterObject(L, translator, -4, "Basics", (object) BodyTemplate.Basics);
    Utils.RegisterObject(L, translator, -4, "Centaur", (object) BodyTemplate.Centaur);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) BodyTemplate.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataBodyTemplateWrap.__CastFrom));
    Utils.EndClassRegister(typeof (BodyTemplate), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataBodyTemplate(L, (BodyTemplate) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataBodyTemplate(L, BodyTemplate.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Bubble"))
        {
          objectTranslator.PushTPSDataBodyTemplate(L, BodyTemplate.Bubble);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Human"))
        {
          objectTranslator.PushTPSDataBodyTemplate(L, BodyTemplate.Human);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Blastoise"))
        {
          objectTranslator.PushTPSDataBodyTemplate(L, BodyTemplate.Blastoise);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Dog"))
        {
          objectTranslator.PushTPSDataBodyTemplate(L, BodyTemplate.Dog);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "HumanVarietal"))
        {
          objectTranslator.PushTPSDataBodyTemplate(L, BodyTemplate.HumanVarietal);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Basics"))
        {
          objectTranslator.PushTPSDataBodyTemplate(L, BodyTemplate.Basics);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Centaur"))
        {
          objectTranslator.PushTPSDataBodyTemplate(L, BodyTemplate.Centaur);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.BodyTemplate!");
        objectTranslator.PushTPSDataBodyTemplate(L, BodyTemplate.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.BodyTemplate! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
