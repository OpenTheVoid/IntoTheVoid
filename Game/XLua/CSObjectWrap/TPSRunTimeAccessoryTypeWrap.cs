// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSRunTimeAccessoryTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSRunTimeAccessoryTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (AccessoryType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (AccessoryType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (AccessoryType), L, (lua_CSFunction) null, 14, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Tail", (object) AccessoryType.Tail);
    Utils.RegisterObject(L, translator, -4, "Helmet", (object) AccessoryType.Helmet);
    Utils.RegisterObject(L, translator, -4, "Cloak", (object) AccessoryType.Cloak);
    Utils.RegisterObject(L, translator, -4, "Circlet", (object) AccessoryType.Circlet);
    Utils.RegisterObject(L, translator, -4, "Afterimage", (object) AccessoryType.Afterimage);
    Utils.RegisterObject(L, translator, -4, "Suspension", (object) AccessoryType.Suspension);
    Utils.RegisterObject(L, translator, -4, "Phantom", (object) AccessoryType.Phantom);
    Utils.RegisterObject(L, translator, -4, "Wing", (object) AccessoryType.Wing);
    Utils.RegisterObject(L, translator, -4, "Frame", (object) AccessoryType.Frame);
    Utils.RegisterObject(L, translator, -4, "CommonAcc", (object) AccessoryType.CommonAcc);
    Utils.RegisterObject(L, translator, -4, "All", (object) AccessoryType.All);
    Utils.RegisterObject(L, translator, -4, "AdvanceMat", (object) AccessoryType.All);
    Utils.RegisterObject(L, translator, -4, "usingCommonAcc", (object) AccessoryType.CommonAcc);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSRunTimeAccessoryTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (AccessoryType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSRunTimeAccessoryType(L, (AccessoryType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Tail"))
        {
          objectTranslator.PushTPSRunTimeAccessoryType(L, AccessoryType.Tail);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Helmet"))
        {
          objectTranslator.PushTPSRunTimeAccessoryType(L, AccessoryType.Helmet);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Cloak"))
        {
          objectTranslator.PushTPSRunTimeAccessoryType(L, AccessoryType.Cloak);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Circlet"))
        {
          objectTranslator.PushTPSRunTimeAccessoryType(L, AccessoryType.Circlet);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Afterimage"))
        {
          objectTranslator.PushTPSRunTimeAccessoryType(L, AccessoryType.Afterimage);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Suspension"))
        {
          objectTranslator.PushTPSRunTimeAccessoryType(L, AccessoryType.Suspension);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Phantom"))
        {
          objectTranslator.PushTPSRunTimeAccessoryType(L, AccessoryType.Phantom);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Wing"))
        {
          objectTranslator.PushTPSRunTimeAccessoryType(L, AccessoryType.Wing);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Frame"))
        {
          objectTranslator.PushTPSRunTimeAccessoryType(L, AccessoryType.Frame);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "CommonAcc"))
        {
          objectTranslator.PushTPSRunTimeAccessoryType(L, AccessoryType.CommonAcc);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "All"))
        {
          objectTranslator.PushTPSRunTimeAccessoryType(L, AccessoryType.All);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "AdvanceMat"))
        {
          objectTranslator.PushTPSRunTimeAccessoryType(L, AccessoryType.All);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "usingCommonAcc"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPS.RunTime.AccessoryType!");
        objectTranslator.PushTPSRunTimeAccessoryType(L, AccessoryType.CommonAcc);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPS.RunTime.AccessoryType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
