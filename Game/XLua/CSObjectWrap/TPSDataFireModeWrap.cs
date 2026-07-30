// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataFireModeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataFireModeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (FireMode), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (FireMode), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (FireMode), L, (lua_CSFunction) null, 12, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) FireMode.Null);
    Utils.RegisterObject(L, translator, -4, "FullAutomatic", (object) FireMode.FullAutomatic);
    Utils.RegisterObject(L, translator, -4, "SemiAutomatic", (object) FireMode.SemiAutomatic);
    Utils.RegisterObject(L, translator, -4, "ChargeShot", (object) FireMode.ChargeShot);
    Utils.RegisterObject(L, translator, -4, "DoubleShot", (object) FireMode.DoubleShot);
    Utils.RegisterObject(L, translator, -4, "TripleShot", (object) FireMode.TripleShot);
    Utils.RegisterObject(L, translator, -4, "FourShot", (object) FireMode.FourShot);
    Utils.RegisterObject(L, translator, -4, "BoltAction", (object) FireMode.BoltAction);
    Utils.RegisterObject(L, translator, -4, "LeverAction", (object) FireMode.LeverAction);
    Utils.RegisterObject(L, translator, -4, "PumpAction", (object) FireMode.PumpAction);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) FireMode.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataFireModeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (FireMode), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataFireMode(L, (FireMode) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataFireMode(L, FireMode.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "FullAutomatic"))
        {
          objectTranslator.PushTPSDataFireMode(L, FireMode.FullAutomatic);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SemiAutomatic"))
        {
          objectTranslator.PushTPSDataFireMode(L, FireMode.SemiAutomatic);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ChargeShot"))
        {
          objectTranslator.PushTPSDataFireMode(L, FireMode.ChargeShot);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "DoubleShot"))
        {
          objectTranslator.PushTPSDataFireMode(L, FireMode.DoubleShot);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TripleShot"))
        {
          objectTranslator.PushTPSDataFireMode(L, FireMode.TripleShot);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "FourShot"))
        {
          objectTranslator.PushTPSDataFireMode(L, FireMode.FourShot);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "BoltAction"))
        {
          objectTranslator.PushTPSDataFireMode(L, FireMode.BoltAction);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LeverAction"))
        {
          objectTranslator.PushTPSDataFireMode(L, FireMode.LeverAction);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "PumpAction"))
        {
          objectTranslator.PushTPSDataFireMode(L, FireMode.PumpAction);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.FireMode!");
        objectTranslator.PushTPSDataFireMode(L, FireMode.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.FireMode! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
