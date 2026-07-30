// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.DGTweeningLogBehaviourWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class DGTweeningLogBehaviourWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    XLua.Utils.BeginObjectRegister(typeof (LogBehaviour), L, translator, 0, 0, 0, 0);
    XLua.Utils.EndObjectRegister(typeof (LogBehaviour), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(typeof (LogBehaviour), L, (lua_CSFunction) null, 4, 0, 0);
    XLua.Utils.RegisterObject(L, translator, -4, "Default", (object) LogBehaviour.Default);
    XLua.Utils.RegisterObject(L, translator, -4, "Verbose", (object) LogBehaviour.Verbose);
    XLua.Utils.RegisterObject(L, translator, -4, "ErrorsOnly", (object) LogBehaviour.ErrorsOnly);
    XLua.Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(DGTweeningLogBehaviourWrap.__CastFrom));
    XLua.Utils.EndClassRegister(typeof (LogBehaviour), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushDGTweeningLogBehaviour(L, (LogBehaviour) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Default"))
        {
          objectTranslator.PushDGTweeningLogBehaviour(L, LogBehaviour.Default);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Verbose"))
        {
          objectTranslator.PushDGTweeningLogBehaviour(L, LogBehaviour.Verbose);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ErrorsOnly"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for DG.Tweening.LogBehaviour!");
        objectTranslator.PushDGTweeningLogBehaviour(L, LogBehaviour.ErrorsOnly);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for DG.Tweening.LogBehaviour! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
