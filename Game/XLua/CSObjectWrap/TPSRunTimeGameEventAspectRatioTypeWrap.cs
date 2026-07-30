// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSRunTimeGameEventAspectRatioTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime.GameEvent;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSRunTimeGameEventAspectRatioTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (AspectRatioType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (AspectRatioType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (AspectRatioType), L, (lua_CSFunction) null, 7, 0, 0);
    Utils.RegisterObject(L, translator, -4, "FourToThree", (object) AspectRatioType.FourToThree);
    Utils.RegisterObject(L, translator, -4, "FiveToFour", (object) AspectRatioType.FiveToFour);
    Utils.RegisterObject(L, translator, -4, "SixteenToNine", (object) AspectRatioType.SixteenToNine);
    Utils.RegisterObject(L, translator, -4, "SixteenToTen", (object) AspectRatioType.SixteenToTen);
    Utils.RegisterObject(L, translator, -4, "TwoOneNine", (object) AspectRatioType.TwoOneNine);
    Utils.RegisterObject(L, translator, -4, "ThreeTwoNine", (object) AspectRatioType.ThreeTwoNine);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSRunTimeGameEventAspectRatioTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (AspectRatioType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSRunTimeGameEventAspectRatioType(L, (AspectRatioType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "FourToThree"))
        {
          objectTranslator.PushTPSRunTimeGameEventAspectRatioType(L, AspectRatioType.FourToThree);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "FiveToFour"))
        {
          objectTranslator.PushTPSRunTimeGameEventAspectRatioType(L, AspectRatioType.FiveToFour);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SixteenToNine"))
        {
          objectTranslator.PushTPSRunTimeGameEventAspectRatioType(L, AspectRatioType.SixteenToNine);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SixteenToTen"))
        {
          objectTranslator.PushTPSRunTimeGameEventAspectRatioType(L, AspectRatioType.SixteenToTen);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TwoOneNine"))
        {
          objectTranslator.PushTPSRunTimeGameEventAspectRatioType(L, AspectRatioType.TwoOneNine);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ThreeTwoNine"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPS.RunTime.GameEvent.AspectRatioType!");
        objectTranslator.PushTPSRunTimeGameEventAspectRatioType(L, AspectRatioType.ThreeTwoNine);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPS.RunTime.GameEvent.AspectRatioType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
