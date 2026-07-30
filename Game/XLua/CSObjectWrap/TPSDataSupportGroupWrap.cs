// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataSupportGroupWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataSupportGroupWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (SupportGroup), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (SupportGroup), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (SupportGroup), L, (lua_CSFunction) null, 5, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) SupportGroup.Null);
    Utils.RegisterObject(L, translator, -4, "Mecha", (object) SupportGroup.Mecha);
    Utils.RegisterObject(L, translator, -4, "Tower", (object) SupportGroup.Tower);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) SupportGroup.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataSupportGroupWrap.__CastFrom));
    Utils.EndClassRegister(typeof (SupportGroup), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataSupportGroup(L, (SupportGroup) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataSupportGroup(L, SupportGroup.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Mecha"))
        {
          objectTranslator.PushTPSDataSupportGroup(L, SupportGroup.Mecha);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Tower"))
        {
          objectTranslator.PushTPSDataSupportGroup(L, SupportGroup.Tower);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.SupportGroup!");
        objectTranslator.PushTPSDataSupportGroup(L, SupportGroup.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.SupportGroup! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
