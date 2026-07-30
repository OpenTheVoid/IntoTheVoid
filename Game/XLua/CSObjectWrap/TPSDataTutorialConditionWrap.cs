// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataTutorialConditionWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataTutorialConditionWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (TutorialCondition), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (TutorialCondition), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (TutorialCondition), L, (lua_CSFunction) null, 5, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) TutorialCondition.Null);
    Utils.RegisterObject(L, translator, -4, "AllFinish", (object) TutorialCondition.AllFinish);
    Utils.RegisterObject(L, translator, -4, "Restart", (object) TutorialCondition.Restart);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) TutorialCondition.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataTutorialConditionWrap.__CastFrom));
    Utils.EndClassRegister(typeof (TutorialCondition), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataTutorialCondition(L, (TutorialCondition) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataTutorialCondition(L, TutorialCondition.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AllFinish"))
        {
          objectTranslator.PushTPSDataTutorialCondition(L, TutorialCondition.AllFinish);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Restart"))
        {
          objectTranslator.PushTPSDataTutorialCondition(L, TutorialCondition.Restart);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.TutorialCondition!");
        objectTranslator.PushTPSDataTutorialCondition(L, TutorialCondition.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.TutorialCondition! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
