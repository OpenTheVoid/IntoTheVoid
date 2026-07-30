// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataCommonAccessoryTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataCommonAccessoryTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (CommonAccessoryType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (CommonAccessoryType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (CommonAccessoryType), L, (lua_CSFunction) null, 11, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) CommonAccessoryType.Null);
    Utils.RegisterObject(L, translator, -4, "Cloak", (object) CommonAccessoryType.Cloak);
    Utils.RegisterObject(L, translator, -4, "Tail", (object) CommonAccessoryType.Tail);
    Utils.RegisterObject(L, translator, -4, "Helmet", (object) CommonAccessoryType.Helmet);
    Utils.RegisterObject(L, translator, -4, "Circlet", (object) CommonAccessoryType.Circlet);
    Utils.RegisterObject(L, translator, -4, "Afterimage", (object) CommonAccessoryType.Afterimage);
    Utils.RegisterObject(L, translator, -4, "Suspension", (object) CommonAccessoryType.Suspension);
    Utils.RegisterObject(L, translator, -4, "Phantom", (object) CommonAccessoryType.Phantom);
    Utils.RegisterObject(L, translator, -4, "Wing", (object) CommonAccessoryType.Wing);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) CommonAccessoryType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataCommonAccessoryTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (CommonAccessoryType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataCommonAccessoryType(L, (CommonAccessoryType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataCommonAccessoryType(L, CommonAccessoryType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Cloak"))
        {
          objectTranslator.PushTPSDataCommonAccessoryType(L, CommonAccessoryType.Cloak);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Tail"))
        {
          objectTranslator.PushTPSDataCommonAccessoryType(L, CommonAccessoryType.Tail);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Helmet"))
        {
          objectTranslator.PushTPSDataCommonAccessoryType(L, CommonAccessoryType.Helmet);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Circlet"))
        {
          objectTranslator.PushTPSDataCommonAccessoryType(L, CommonAccessoryType.Circlet);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Afterimage"))
        {
          objectTranslator.PushTPSDataCommonAccessoryType(L, CommonAccessoryType.Afterimage);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Suspension"))
        {
          objectTranslator.PushTPSDataCommonAccessoryType(L, CommonAccessoryType.Suspension);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Phantom"))
        {
          objectTranslator.PushTPSDataCommonAccessoryType(L, CommonAccessoryType.Phantom);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Wing"))
        {
          objectTranslator.PushTPSDataCommonAccessoryType(L, CommonAccessoryType.Wing);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.CommonAccessoryType!");
        objectTranslator.PushTPSDataCommonAccessoryType(L, CommonAccessoryType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.CommonAccessoryType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
