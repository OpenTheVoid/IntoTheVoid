// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataCardgroupWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataCardgroupWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (Cardgroup), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (Cardgroup), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (Cardgroup), L, (lua_CSFunction) null, 6, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) Cardgroup.Null);
    Utils.RegisterObject(L, translator, -4, "CharCard", (object) Cardgroup.CharCard);
    Utils.RegisterObject(L, translator, -4, "DroneCard", (object) Cardgroup.DroneCard);
    Utils.RegisterObject(L, translator, -4, "CommonCard", (object) Cardgroup.CommonCard);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) Cardgroup.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataCardgroupWrap.__CastFrom));
    Utils.EndClassRegister(typeof (Cardgroup), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataCardgroup(L, (Cardgroup) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataCardgroup(L, Cardgroup.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "CharCard"))
        {
          objectTranslator.PushTPSDataCardgroup(L, Cardgroup.CharCard);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "DroneCard"))
        {
          objectTranslator.PushTPSDataCardgroup(L, Cardgroup.DroneCard);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "CommonCard"))
        {
          objectTranslator.PushTPSDataCardgroup(L, Cardgroup.CommonCard);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.Cardgroup!");
        objectTranslator.PushTPSDataCardgroup(L, Cardgroup.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.Cardgroup! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
