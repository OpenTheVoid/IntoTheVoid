// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataQuestionTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataQuestionTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (QuestionType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (QuestionType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (QuestionType), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) QuestionType.Null);
    Utils.RegisterObject(L, translator, -4, "single", (object) QuestionType.single);
    Utils.RegisterObject(L, translator, -4, "multi", (object) QuestionType.multi);
    Utils.RegisterObject(L, translator, -4, "input", (object) QuestionType.input);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) QuestionType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataQuestionTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (QuestionType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataQuestionType(L, (QuestionType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataQuestionType(L, QuestionType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "single"))
        {
          objectTranslator.PushTPSDataQuestionType(L, QuestionType.single);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "multi"))
        {
          objectTranslator.PushTPSDataQuestionType(L, QuestionType.multi);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "input"))
        {
          objectTranslator.PushTPSDataQuestionType(L, QuestionType.input);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.QuestionType!");
        objectTranslator.PushTPSDataQuestionType(L, QuestionType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.QuestionType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
