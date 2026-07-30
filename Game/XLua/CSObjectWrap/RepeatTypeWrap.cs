// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.RepeatTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class RepeatTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (RepeatType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (RepeatType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (RepeatType), L, (lua_CSFunction) null, 4, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Once", (object) RepeatType.Once);
    Utils.RegisterObject(L, translator, -4, "Loop", (object) RepeatType.Loop);
    Utils.RegisterObject(L, translator, -4, "PingPang", (object) RepeatType.PingPang);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(RepeatTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (RepeatType), L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushRepeatType(L, (RepeatType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Once"))
        {
          objectTranslator.PushRepeatType(L, RepeatType.Once);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Loop"))
        {
          objectTranslator.PushRepeatType(L, RepeatType.Loop);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "PingPang"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for RepeatType!");
        objectTranslator.PushRepeatType(L, RepeatType.PingPang);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for RepeatType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
