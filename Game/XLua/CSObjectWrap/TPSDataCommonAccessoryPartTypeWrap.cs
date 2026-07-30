// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataCommonAccessoryPartTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataCommonAccessoryPartTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (CommonAccessoryPartType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (CommonAccessoryPartType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (CommonAccessoryPartType), L, (lua_CSFunction) null, 10, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) CommonAccessoryPartType.Null);
    Utils.RegisterObject(L, translator, -4, "Cloak", (object) CommonAccessoryPartType.Cloak);
    Utils.RegisterObject(L, translator, -4, "Helmet", (object) CommonAccessoryPartType.Helmet);
    Utils.RegisterObject(L, translator, -4, "Circlet", (object) CommonAccessoryPartType.Circlet);
    Utils.RegisterObject(L, translator, -4, "Afterimage", (object) CommonAccessoryPartType.Afterimage);
    Utils.RegisterObject(L, translator, -4, "Suspension", (object) CommonAccessoryPartType.Suspension);
    Utils.RegisterObject(L, translator, -4, "Phantom", (object) CommonAccessoryPartType.Phantom);
    Utils.RegisterObject(L, translator, -4, "Wing", (object) CommonAccessoryPartType.Wing);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) CommonAccessoryPartType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataCommonAccessoryPartTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (CommonAccessoryPartType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataCommonAccessoryPartType(L, (CommonAccessoryPartType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataCommonAccessoryPartType(L, CommonAccessoryPartType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Cloak"))
        {
          objectTranslator.PushTPSDataCommonAccessoryPartType(L, CommonAccessoryPartType.Cloak);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Helmet"))
        {
          objectTranslator.PushTPSDataCommonAccessoryPartType(L, CommonAccessoryPartType.Helmet);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Circlet"))
        {
          objectTranslator.PushTPSDataCommonAccessoryPartType(L, CommonAccessoryPartType.Circlet);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Afterimage"))
        {
          objectTranslator.PushTPSDataCommonAccessoryPartType(L, CommonAccessoryPartType.Afterimage);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Suspension"))
        {
          objectTranslator.PushTPSDataCommonAccessoryPartType(L, CommonAccessoryPartType.Suspension);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Phantom"))
        {
          objectTranslator.PushTPSDataCommonAccessoryPartType(L, CommonAccessoryPartType.Phantom);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Wing"))
        {
          objectTranslator.PushTPSDataCommonAccessoryPartType(L, CommonAccessoryPartType.Wing);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.CommonAccessoryPartType!");
        objectTranslator.PushTPSDataCommonAccessoryPartType(L, CommonAccessoryPartType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.CommonAccessoryPartType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
